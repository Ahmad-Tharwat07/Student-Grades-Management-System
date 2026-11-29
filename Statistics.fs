module Statistics

open System
open Domain

let average (grades: float list) : float =
    match grades with
    | [] -> 0.0 
    | _ ->
        let total = List.fold (fun sum grade -> sum + grade) 0.0 grades
        total / float grades.Length

let studentAverage (student: Student) : float = average student.Grades

let letterGrade (avg: float) : string =
    match avg with
    | a when a >= 85.0 -> "A"
    | a when a >= 75.0 -> "B"
    | a when a >= 65.0 -> "C"
    | a when a >= passMark -> "D"
    | _ -> "F"

let gradeStatus (avg: float) : GradeStatus =
    match avg with
    | a when a >= passMark -> Pass
    | _ -> Fail

let studentLetter: Student -> string = studentAverage >> letterGrade
let studentStatus: Student -> GradeStatus = studentAverage >> gradeStatus

let hasStatus (status: GradeStatus) (student: Student) : bool = studentStatus student = status

let percent (part: int) (total: int) : float =
    if total = 0 then 0.0 else float part * 100.0 / float total

let allGrades (students: Student list) : (string * float) list =
    students
    |> List.collect (fun s -> s.Grades |> List.map (fun grade -> (s.Name, grade)))

let averages (students: Student list) : (string * float) list =
    students |> List.map (fun s -> (s.Name, studentAverage s))

let classStatistics (students: Student list) : ClassStatistics option =
    match students with
    | [] -> None
    | _ ->
        let passed = students |> List.filter (hasStatus Pass) |> List.length
        let failed = students |> List.filter (hasStatus Fail) |> List.length
        let grades = allGrades students
        let studentAverages = averages students

        Some
            { StudentCount = students.Length
              ClassAverage = studentAverages |> List.map snd |> average
              PassCount = passed
              FailCount = failed
              PassRate = percent passed students.Length
              FailRate = percent failed students.Length
              HighestGrade = grades |> List.maxBy snd
              LowestGrade = grades |> List.minBy snd
              HighestAverage = studentAverages |> List.maxBy snd
              LowestAverage = studentAverages |> List.minBy snd
              LetterCounts = students |> List.countBy studentLetter |> List.sortBy fst }

let buildReport (students: Student list) : string =
    match classStatistics students with
    | None -> "No students yet."
    | Some stats ->
        let (highName, highGrade) = stats.HighestGrade
        let (lowName, lowGrade) = stats.LowestGrade
        let (bestName, bestAverage) = stats.HighestAverage
        let (weakName, weakAverage) = stats.LowestAverage

        let summary =
            [ "CLASS REPORT"
              "================================"
              sprintf "Students        : %d" stats.StudentCount
              sprintf "Class average   : %.2f" stats.ClassAverage
              sprintf "Passed          : %d  (%.1f%%)" stats.PassCount stats.PassRate
              sprintf "Failed          : %d  (%.1f%%)" stats.FailCount stats.FailRate
              ""
              "HIGHEST AND LOWEST"
              "--------------------------------"
              sprintf "Highest grade   : %.1f  %s" highGrade highName
              sprintf "Lowest grade    : %.1f  %s" lowGrade lowName
              sprintf "Highest average : %.2f  %s" bestAverage bestName
              sprintf "Lowest average  : %.2f  %s" weakAverage weakName
              ""
              "GRADE DISTRIBUTION"
              "--------------------------------" ]

        let distribution =
            stats.LetterCounts
            |> List.map (fun (letter, count) -> sprintf "%s : %d student(s)" letter count)

        let scale = [ ""; "A >= 85, B >= 75, C >= 65,"; "D >= 50 (pass), F < 50 (fail)" ]

        String.concat Environment.NewLine (summary @ distribution @ scale)
