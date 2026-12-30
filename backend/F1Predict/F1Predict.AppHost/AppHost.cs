var builder = DistributedApplication.CreateBuilder(args);

var pgUser = builder.AddParameter("pg-user", "f1");

var pgPassword = builder.AddParameter("pg-password", secret: true);
var pgAdminPassword = builder.AddParameter("pgadmin-password", secret: true);

var postgres = builder.AddPostgres("postgres", userName: pgUser, password: pgPassword)
    .WithLifetime(ContainerLifetime.Persistent) 
    .WithDataVolume()                          
    .WithHostPort(5433)                        
    .WithPgAdmin(pgAdmin => pgAdmin
        .WithHostPort(5050)
        .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@f1predict.dev")
        .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", pgAdminPassword))
    .WithRepl();

var db = postgres.AddDatabase("Default", "f1predict");

builder.AddProject<Projects.F1Predict_Api>("api")
    .WithReference(db)
    .WaitFor(db)
    .WithEnvironment("Database__AutoMigrate", "true");

builder.Build().Run();