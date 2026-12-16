using FluentValidation;
using Serilog;
using Tails.API.Middleware;
using Tails.API.BackgroundServices;
using Tails.Application.Options;
using Tails.Application.Pets;
using Tails.Application.Species;
using Tails.Application.Volunteers;
using Tails.Infrastructure;
using Tails.Infrastructure.Files;
using Tails.Infrastructure.Repositories;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.Configure<SoftDeleteOptions>(
        builder.Configuration.GetSection(SoftDeleteOptions.SectionName));
    builder.Services.Configure<PetPhotosOptions>(
        builder.Configuration.GetSection(PetPhotosOptions.SectionName));

    builder.Services.AddMinioFileStorage(builder.Configuration);
    builder.Services.AddDbContext<ApplicationDbContext>();
    builder.Services.AddScoped<IVolunteersRepository, VolunteersRepository>();
    builder.Services.AddScoped<ISpeciesRepository, SpeciesRepository>();
    builder.Services.AddScoped<CreatePetHandler>();
    builder.Services.AddScoped<UploadPetPhotosHandler>();
    builder.Services.AddScoped<DeletePetPhotosHandler>();
    builder.Services.AddScoped<MovePetPositionHandler>();
    builder.Services.AddScoped<MovePetToStartHandler>();
    builder.Services.AddScoped<MovePetToEndHandler>();
    builder.Services.AddScoped<IPetPhotosRepository, PetPhotosRepository>();
    builder.Services.AddScoped<CleanUnusedPetPhotosHandler>();
    builder.Services.AddHostedService<UnusedPetPhotosCleanupBackgroundService>();
    builder.Services.AddScoped<ISoftDeleteCleanupRepository, SoftDeleteCleanupRepository>();
    builder.Services.AddScoped<UpdateVolunteerMainInfoHandler>();
    builder.Services.AddScoped<UpdateVolunteerSocialNetworksHandler>();
    builder.Services.AddScoped<UpdateVolunteerRequisitesHandler>();
    builder.Services.AddScoped<DeleteVolunteerHandler>();
    builder.Services.AddScoped<HardDeleteVolunteerHandler>();
    builder.Services.AddScoped<ExpiredSoftDeleteCleanupHandler>();
    builder.Services.AddHostedService<SoftDeletedEntitiesCleanupBackgroundService>();
    builder.Services.AddValidatorsFromAssemblyContaining<Program>();

    var app = builder.Build();

    app.UseExceptionMiddleware();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}