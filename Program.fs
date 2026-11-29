module Program

open System
open System.Windows.Forms

let rec run () =
    match LoginForm.show () with
    | Some role ->
        let loggedOut = MainForm.show role
        if loggedOut then run ()
    | None -> ()

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    run ()
    0
