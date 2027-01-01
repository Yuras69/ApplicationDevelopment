using GradeManager.Core.Data;
using GradeManager.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GradeManager.Core;

public static class ServiceRegistration
{
    /// <summary>
    /// Registers everything the application needs. They are singletons because a desktop
    /// application has one user, and the sign-in state must be shared by every screen.
    /// </summary>
    public static IServiceCollection AddGradeManager(this IServiceCollection services, string dataFolder)
    {
        Directory.CreateDirectory(dataFolder);

        services.AddLogging(logging =>
        {
            logging.AddProvider(new FileLoggerProvider(Path.Combine(dataFolder, "logs")));
            logging.AddFilter<FileLoggerProvider>("Microsoft", LogLevel.Warning);
        });

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(new Database(Path.Combine(dataFolder, "grades.db")));

        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<ISettingRepository, SettingRepository>();
        services.AddSingleton<IProgrammeRepository, ProgrammeRepository>();
        services.AddSingleton<IStudentRepository, StudentRepository>();
        services.AddSingleton<ISubjectRepository, SubjectRepository>();

        services.AddSingleton<AuthService>();
        services.AddSingleton<ProgrammeService>();
        services.AddSingleton<StudentService>();
        services.AddSingleton<SubjectService>();
        services.AddSingleton<PreferenceService>();
        services.AddSingleton<NotificationService>();
        services.AddSingleton<SampleDataService>();
        return services;
    }
}
