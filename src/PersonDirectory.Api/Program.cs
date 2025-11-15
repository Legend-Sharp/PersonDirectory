using FluentValidation;
using MediatR;
using PersonDirectory.Application.Services;
using PersonDirectory.Application.Interfaces;
using PersonDirectory.Infrastructure.Persistence;
using PersonDirectory.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using PersonDirectory.Api.Middleware;
using PersonDirectory.Application.Behaviors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PersonDirectoryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PersonDirectoryConnection")));

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PersonDirectoryDbContext>());

builder.Services.AddScoped<IPersonService, PersonService>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(IPersonService).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(IPersonService).Assembly);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PersonDirectoryDbContext>();

    await db.Database.MigrateAsync();
    await DbSeed.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<LocalizationMiddleware>();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();