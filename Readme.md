


### PAQUETES NUGET NECESARIOS

### Aplicacion -> Application.UseCases
```bash
    dotnet add package AutoMapper --version 12.0.1
    dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
    dotnet add package MediatR --version 12.1.1
    dotnet add package MediatR.Extensions.Microsoft.DependencyInjection --version 12.1.1
    dotnet add package FluentValidation.DependencyInjectionExtensions --version 12.1.0
    dotnet add package BCrypt.Net-Next --version 4.0.3
```

### Infrastructure -> Infrastructure.Authentication
```bash
    dotnet add package Microsoft.Extensions.Options.ConfigurationExtensions
```

### Infrastructure -> Infrastructure.Persistence
```bash
    dotnet add package Dapper --version 12.1.0
    dotnet add package Microsoft.Extensions.Configuration --version 10.0.0
    dotnet add package Microsoft.Data.Sqlclient
    dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.0

```


### SERVICES  -> Services ->Api
```bash
    dotnet add package Scalar.AspNetCore
     dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.11
```

### Applicacion -> Application.Interfaces
```bash
    # dotnet add package Microsoft.AspNetCore.Http.Features --version 6.0.0-preview.4.21253.5
    <ItemGroup>
        <FrameworkReference Include="Microsoft.AspNetCore.App" />
    </ItemGroup>
```
<!-- ### Infrastructure -> Infrastructure.Infrastructure
```bash
    dotnet add package Microsoft.AspNetCore.Http.Abstractions --version 2.3.0
    dotnet add package Microsoft.AspNetCore.Hosting.Abstractions --version 2.3.0

``` -->
// "ClinicalConnection": "Server=localhost,1433;Database=db_clinica;User Id=SA;Password=a6tmr6xt2003@dev;TrustServerCertificate=True"
