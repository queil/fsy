open System.Net.Http
open System.Text.Json
open System.Text.RegularExpressions

printfn "%s %b %s" (JsonSerializer.Serialize {| a = 1 |}) (Regex("^a").IsMatch "abc") typeof<HttpClient>.Name
