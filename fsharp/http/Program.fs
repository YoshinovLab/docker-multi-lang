open System
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.AspNetCore.Http
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting

let configureServices (services: IServiceCollection) =
    services.AddRouting() |> ignore

let configureApp (app: IApplicationBuilder) =
    app.UseRouting() |> ignore
    app.UseEndpoints(fun endpoints ->
        endpoints.MapGet("/", fun context ->
            context.Response.WriteAsync("Hello, World from F# HTTP Server!")
        ) |> ignore
    ) |> ignore

[<EntryPoint>]
let main args =
    printfn "F# HTTP Server starting on :5000"
    
    Host.CreateDefaultBuilder(args)
        .ConfigureWebHostDefaults(fun webBuilder ->
            webBuilder
                .UseUrls("http://0.0.0.0:5000")
                .ConfigureServices(configureServices)
                .Configure(configureApp)
            |> ignore
        )
        .Build()
        .Run()
    
    0
