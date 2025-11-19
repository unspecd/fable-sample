open System
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http
open Fable.Remoting.Server
open Fable.Remoting.AspNetCore
open Shared;

[<EntryPoint>]
let main args =
  let errorHandler (ex: Exception) (routeInfo: RouteInfo<HttpContext>) : ErrorResult =
    printfn "XXX: error at %s on method %s" routeInfo.path routeInfo.methodName
    printfn "%s" ex.Message
    printfn "%s" ex.StackTrace
    Propagate (sprintf "%s" ex.Message)

  let server: Server =
     { hello = fun () -> async { return "Hello, world!" } }

  let builder = WebApplication.CreateBuilder args
  let app = builder.Build()

  let webApp =
    Remoting.createApi ()
    |> Remoting.withErrorHandler errorHandler
    |> Remoting.fromValue server
  app.UseRemoting webApp

  app.Run()
  0
