module Database

open Domain

let tryFindStudent (id: int) (students: Student list) : Student option =
    students |> List.tryFind (fun s -> s.Id = id)

let addStudent (student: Student) (students: Student list) : Result<Student list, string> =
    match tryFindStudent student.Id students with
    | Some existing -> Error(sprintf "ID %d is already used by %s." student.Id existing.Name)
    | None -> Ok(students @ [ student ])

let editStudent (updated: Student) (students: Student list) : Result<Student list, string> =
    match tryFindStudent updated.Id students with
    | None -> Error(sprintf "There is no student with ID %d. (Select a row first; the ID cannot be changed.)" updated.Id)
    | Some _ ->
        students
        |> List.map (fun s ->
            if s.Id = updated.Id then
                { s with Name = updated.Name; Grades = updated.Grades }
            else
                s)
        |> Ok

let removeStudent (id: int) (students: Student list) : Result<Student list, string> =
    match tryFindStudent id students with
    | None -> Error(sprintf "There is no student with ID %d." id)
    | Some _ -> Ok(students |> List.filter (fun s -> s.Id <> id))

let applyChange (role: Role) (change: Student list -> Result<Student list, string>) (students: Student list) =
    if Auth.canEdit role then
        change students
    else
        Error "Access denied: viewers have read-only access."

let sampleStudents: Student list =
    [ { Id = 1; Name = "Mohamed Hassan"; Grades = [ 85.0; 90.0; 78.0 ] }
      { Id = 2; Name = "Sara Mahmoud"; Grades = [ 95.0; 98.0; 92.0 ] }
      { Id = 3; Name = "Omar Khaled"; Grades = [ 45.0; 38.0; 52.0 ] }
      { Id = 4; Name = "Mona Ali"; Grades = [ 70.0; 65.0; 80.0 ] }
      { Id = 5; Name = "Youssef Ibrahim"; Grades = [ 60.0; 55.0; 48.0 ] }
      { Id = 6; Name = "Nour Adel"; Grades = [ 88.0; 76.0; 91.0 ] }
      { Id = 7; Name = "Karim Samir"; Grades = [ 30.0; 42.0; 47.0 ] }
      { Id = 8; Name = "Laila Fathy"; Grades = [ 77.0; 82.0; 74.0 ] } ]
