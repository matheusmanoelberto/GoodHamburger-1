using GoodHamburger.Api.Middleware;
using Microsoft.AspNetCore.Builder;

namespace GoodHamburger.Api.Configuration;

public static class Configuration
{
    public static WebApplication UseApiConfiguration(this WebApplication app)
    {
        app.UseMiddleware<ErrorHandlerMiddleware>();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "GoodHamburger API v1");
            options.RoutePrefix = "swagger";
        });

        app.UseHttpsRedirection();
        app.UseCors("DefaultCors");
        app.MapControllers();

        return app;
    }
}
