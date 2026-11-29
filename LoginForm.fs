module LoginForm

open System.Drawing
open System.Windows.Forms
open Domain

let show () : Role option =
    use form =
        new Form(
            Text = "Login - Student Grades System",
            ClientSize = Size(420, 270),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterScreen,
            Font = new Font("Segoe UI", 10.0f)
        )

    let title =
        new Label(
            Text = "Student Grades System",
            Font = new Font("Segoe UI", 16.0f, FontStyle.Bold),
            AutoSize = true,
            Location = Point(28, 20)
        )

    let userLabel = new Label(Text = "Username", AutoSize = true, Location = Point(30, 82))
    let userBox = new TextBox(Location = Point(125, 79), Width = 255)
    let passLabel = new Label(Text = "Password", AutoSize = true, Location = Point(30, 122))
    let passBox = new TextBox(Location = Point(125, 119), Width = 255, UseSystemPasswordChar = true)
    let loginButton = new Button(Text = "Login", Location = Point(125, 162), Size = Size(255, 36))

    let hint =
        new Label(
            Text = "Try:  admin / admin123    or    viewer / viewer123",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = Point(30, 225)
        )

    loginButton.Click.Add(fun _ ->
        match Auth.login userBox.Text passBox.Text with
        | Some _ -> form.DialogResult <- DialogResult.OK
        | None ->
            MessageBox.Show("Wrong username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore)

    form.AcceptButton <- loginButton
    form.Controls.AddRange(title, userLabel, userBox, passLabel, passBox, loginButton, hint)

    match form.ShowDialog() with
    | DialogResult.OK -> Auth.login userBox.Text passBox.Text
    | _ -> None
