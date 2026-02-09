// For more information see https://aka.ms/fsharp-console-apps
open System
open System.Linq

let disemvowel (str: string) =
    let vowels = ['a'; 'i'; 'e'; 'o'; 'u']

    let newString = str.ToLower()

    newString 
    |> Seq.filter (fun x -> not (List.contains x vowels)) 
    |> Seq.toArray
    |> String

let newDisemvowel (str: string) =
    match str with 
    | "" -> ""
    | _ -> 
        [for v in str do if not (Seq.contains v ['a'; 'i'; 'e'; 'o'; 'u'; 'A'; 'I'; 'E'; 'O'; 'U']) then yield v]
        |> List.map string 
        |> List.reduce (+)

[<EntryPoint>]
let main args =
    printfn "Remove the vowels from a sentence"

    let str: string = "This website is for losers LOL!"
    let result = newDisemvowel str
    printfn "%s" result

    let str2 = "No offense but,\nYour writing is among the worst I've ever read"
    let result2 = newDisemvowel str2
    printfn "%s" result2

    let str3 = ""
    let result3 = newDisemvowel str3
    Console.ReadKey() |> ignore
    0
