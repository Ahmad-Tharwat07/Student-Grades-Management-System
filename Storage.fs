module Storage

open System.IO
open Domain

let dataFile = "students.txt"

let private toLine (s: Student) : string =
    sprintf "%d|%s|%s" s.Id s.Name (Validation.formatGrades s.Grades)

let private fromLine (line: string) : Student option =
    match line.Split('|') with
    | [| idText; nameText; gradesText |] ->
        match Validation.validateStudent idText nameText gradesText with
        | Ok student -> Some student
        | Error _ -> None
    | _ -> None

let saveStudents (path: string) (students: Student list) : Result<unit, string> =
    try
        File.WriteAllLines(path, students |> List.map toLine)
        Ok()
    with
    | ex -> Error("Could not save the data file: " + ex.Message)

let loadStudents (path: string) : Result<Student list, string> =
    if File.Exists path then
        try
            File.ReadAllLines path
            |> Array.toList
            |> List.choose fromLine
            |> Ok
        with
        | ex -> Error("Could not read the data file: " + ex.Message)
    else
        match saveStudents path Database.sampleStudents with
        | Ok() -> Ok Database.sampleStudents
        | Error message -> Error message
