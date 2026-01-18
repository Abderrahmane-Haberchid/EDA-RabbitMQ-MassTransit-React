using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var missionService = builder.AddProject<MissionService_Api>("missionService");
var notificationService = builder.AddProject<NotificationService>("notificationService");

var apiGateway = builder.AddProject<ApiGateway>("apiGateway")
    .WithReference(missionService)
    .WithReference(notificationService);


builder.Build().Run();