using DapperTut.Database;
using DapperTut.Middlewares;
using DapperTut.Repositories;
using DapperTut.Services;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Add the connection factory
    builder.Services.AddSingleton<ISqlServerConnectionFactory>(_ => new SqlServerConnectionFactory(
        builder.Configuration.GetConnectionString("DevDB")!)
    );

    // Add repositories
    builder.Services.AddScoped<IPartsRepository, PartsRepository>();

    // Add services
    builder.Services.AddScoped<IPartsService, PartsService>();

    // Add controllers
    builder.Services.AddControllers().AddNewtonsoftJson();
}


var app = builder.Build();
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseMiddleware<ExceptionMiddleware>();

    // Map controllers
    app.MapControllers();

    app.Run();
}