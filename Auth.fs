module Auth

open Domain

let login (username: string) (password: string) : Role option =
    match username.Trim().ToLower(), password with
    | "admin", "admin123" -> Some Admin
    | "viewer", "viewer123" -> Some Viewer
    | _ -> None

let canEdit (role: Role) : bool =
    match role with
    | Admin -> true
    | Viewer -> false
