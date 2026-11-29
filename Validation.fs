module Validation

open System
open System.Globalization
open Domain

let parseId (text: string) : Result<int, string> =
    match Int32.TryParse(text.Trim()) with
    | true, id when id > 0 -> Ok id
    | _ -> Error "Student ID must be a positive whole number (for example 7)."

let parseName (text: string) : Result<string, string> =
    match text.Trim() with
    | "" -> Error "Name cannot be empty."
    | name when name.Contains("|") -> Error "Name cannot contain the '|' character."
    | name -> Ok name

let parseGrade (text: string) : Result<float, string> =
    match Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture) with
    | true, grade when grade >= 0.0 && grade <= 100.0 -> Ok grade
    | true, _ -> Error(sprintf "Grade %s is out of range. Grades must be between 0 and 100." text)
    | false, _ -> Error(sprintf "'%s' is not a valid number." text)

let parseGrades (text: string) : Result<float list, string> =
    let pieces =
        text.Split(',')
        |> Array.toList
        |> List.map (fun piece -> piece.Trim())
        |> List.filter (fun piece -> piece <> "")

    match pieces with
    | [] -> Error "Enter at least one grade, separated by commas (for example 85, 90, 78)."
    | _ ->
        List.fold
            (fun result piece ->
                match result, parseGrade piece with
                | Ok grades, Ok grade -> Ok(grades @ [ grade ])
                | Error message, _ -> Error message
                | _, Error message -> Error message)
            (Ok [])
            pieces

let formatGrades (grades: float list) : string =
    grades |> List.map string |> String.concat ", "

let validateStudent (idText: string) (nameText: string) (gradesText: string) : Result<Student, string> =
    match parseId idText, parseName nameText, parseGrades gradesText with
    | Ok id, Ok name, Ok grades -> Ok { Id = id; Name = name; Grades = grades }
    | Error message, _, _
    | _, Error message, _
    | _, _, Error message -> Error message
