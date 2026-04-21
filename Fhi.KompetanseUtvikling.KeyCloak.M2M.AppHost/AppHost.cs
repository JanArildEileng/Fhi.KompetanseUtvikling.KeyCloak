var builder = DistributedApplication.CreateBuilder(args);


var keycloakImportPath = @"C:\KompetanseUtvikling\Fhi.KompetanseUtvikling.KeyCloak\Fhi.KompetanseUtvikling.KeyCloak.M2M\realm";


var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "latest")
    .WithHttpEndpoint(targetPort: 8080, name: "http") // Aspire velger en tilfeldig ledig port på hosten    
    .WithBindMount(keycloakImportPath, "/opt/keycloak/data/import", isReadOnly: true)
    .WithLifetime(ContainerLifetime.Persistent)
     .WithArgs("start-dev", "--import-realm")
     // .WithArgs("start-dev")      
     .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin");




var resourceserverApi = builder.AddProject<Projects.KeyCloak_M2M_ResourceServer>("Server-m2m-resourceserver")
     .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"))
    .WaitFor(keycloak);

Console.WriteLine("OAUTH2SERVER_URL:" + keycloak.GetEndpoint("http"));


builder.AddProject<Projects.KeyCloak_M2M_ClientApp>("Client-M2M")
     .WithEnvironment("RESOURCE_URL", resourceserverApi.GetEndpoint("https"))
     .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"));


var secureApi =builder.AddProject<Projects.KeyCloak_SecureApi>("Server-SecureApi")
      .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"));


builder.AddProject<Projects.KeyCloak_SwaggerClient>("Client-Swagger")
     .WithEnvironment("SECUREAPI_URL", secureApi.GetEndpoint("https"))
     .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"));



builder.AddProject<Projects.KeyCloak_OpenIdConnentClient>("Client-Openidconnent")
   .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"));


builder.AddProject<Projects.KeyCloak_BlazorApp>("Client-Blazorapp")
         .WithEnvironment("SECUREAPI_URL", secureApi.GetEndpoint("https"))
         .WithEnvironment("OAUTH2SERVER_URL", keycloak.GetEndpoint("http"));


builder.Build().Run();
