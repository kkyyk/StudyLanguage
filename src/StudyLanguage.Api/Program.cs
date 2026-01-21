using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Enrichers.CorrelationId;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Infrastructure.Data;
using StudyLanguage.Infrastructure.Repositories;
using StudyLanguage.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== Serilog 配置 =====
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithCorrelationId()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");
});

// ===== 資料庫配置 =====
var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (databaseProvider == "SqlServer")
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(connectionString));
}

// ===== 服務註冊 =====
builder.Services.AddScoped<ILearningRecordRepository, LearningRecordRepository>();
builder.Services.AddScoped<ILearningRecordService, LearningRecordService>();
builder.Services.AddScoped<IBatchImportService, BatchImportService>();
builder.Services.AddSingleton<IRecordParser, RecordParser>();

// ===== API 控制器 =====
builder.Services.AddControllers();

// ===== Swagger/OpenAPI =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "外文自主學習紀錄系統 API", 
        Version = "v1",
        Description = "StudyLanguage - 外文學習紀錄管理 RESTful API",
        Contact = new() 
        { 
            Name = "StudyLanguage" 
        }
    });
    
    // T083: 啟用 XML 註解（如果存在）
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// ===== CORS 配置 =====
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ===== Middleware 管線 =====

// Serilog Request Logging
app.UseSerilogRequestLogging();

// T083: Swagger 在所有環境啟用（可透過環境變數控制）
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "StudyLanguage API v1");
    c.RoutePrefix = "swagger"; // Swagger UI 位於 /swagger
});

// HTTPS Redirection
app.UseHttpsRedirection();

// 靜態檔案服務
app.UseStaticFiles();

// CORS
app.UseCors();

// Authorization
app.UseAuthorization();

// API Controllers
app.MapControllers();

// 預設頁面
app.MapFallbackToFile("index.html");

app.Run();

// Make Program accessible to integration tests
public partial class Program { }
