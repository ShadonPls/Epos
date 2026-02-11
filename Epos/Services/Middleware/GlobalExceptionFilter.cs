using Epos.Data;
using Epos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;
    private readonly AppDbContext _dbContext;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, AppDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Произошла ошибка: {Message}", context.Exception.Message);

        // Записываем в таблицу error_logs
        var errorLog = new ErrorLog(
            level: "error",
            message: context.Exception.Message,
            stackTrace: context.Exception.StackTrace
        );

        _dbContext.ErrorLogs.Add(errorLog);
        _dbContext.SaveChanges();

        var response = context.Exception switch
        {
            UnauthorizedAccessException => new { message = "Ошибка авторизации" },
            KeyNotFoundException => new { message = "Запись не найдена" },
            InvalidOperationException => new { message = context.Exception.Message },
            _ => new { message = "Произошла внутренняя ошибка сервера" }
        };

        context.Result = new ObjectResult(response)
        {
            StatusCode = context.Exception switch
            {
                UnauthorizedAccessException => 401,
                KeyNotFoundException => 404,
                InvalidOperationException => 409, // Conflict
                _ => 500
            }
        };

        context.ExceptionHandled = true;
    }
}
