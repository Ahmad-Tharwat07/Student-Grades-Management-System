module MainForm

open System.Drawing
open System.Windows.Forms
open Domain

let private makeLabel (text: string) (x: int) (y: int) =
    new Label(Text = text, AutoSize = true, Location = Point(x, y))

let private makeTextBox (x: int) (y: int) (width: int) =
    new TextBox(Location = Point(x, y), Width = width)

let private makeButton (text: string) (x: int) (y: int) =
    new Button(Text = text, Location = Point(x, y), Size = Size(85, 30))

let private showError (message: string) =
    MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    |> ignore

let private roleDescription (role: Role) : string =
    match role with
    | Admin -> "Logged in as ADMIN"
    | Viewer -> "Logged in as VIEWER  -  read-only"

let show (role: Role) : bool =
    use form =
        new Form(
            Text = "Student Grades Management System",
            Size = Size(1000, 620),
            MinimumSize = Size(1000, 450),
            StartPosition = FormStartPosition.CenterScreen,
            Font = new Font("Segoe UI", 10.0f)
        )

    let header =
        new Panel(Dock = DockStyle.Top, Height = 48, Padding = Padding(10, 8, 10, 8), BackColor = Color.FromArgb(31, 78, 121))

    let roleLabel =
        new Label(
            Text = roleDescription role,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11.0f, FontStyle.Bold)
        )

    let logoutButton = new Button(Text = "Logout", Dock = DockStyle.Right, Width = 90, BackColor = Color.White)
    header.Controls.Add(roleLabel)
    header.Controls.Add(logoutButton)

    let grid =
        new DataGridView(
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        )

    [ "Id", "ID", 45
      "Name", "Name", 150
      "Grades", "Grades", 140
      "Average", "Average", 70
      "Letter", "Letter", 55
      "Status", "Status", 60 ]
    |> List.iter (fun (name, title, width) ->
        let column = grid.Columns[grid.Columns.Add(name, title)]
        column.FillWeight <- float32 width
        column.SortMode <- DataGridViewColumnSortMode.NotSortable)

    let reportBox =
        new TextBox(
            Multiline = true,
            ReadOnly = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White,
            Font = new Font("Consolas", 10.0f)
        )

    let reportGroup =
        new GroupBox(Text = "Class statistics", Dock = DockStyle.Right, Width = 360, Padding = Padding(8))

    reportGroup.Controls.Add(reportBox)

    let editor = new Panel(Dock = DockStyle.Bottom, Height = 78, BackColor = Color.WhiteSmoke)
    let idBox = makeTextBox 12 34 70
    let nameBox = makeTextBox 95 34 200
    let gradesBox = makeTextBox 308 34 230
    let addButton = makeButton "Add" 555 32
    let editButton = makeButton "Edit" 645 32
    let removeButton = makeButton "Remove" 735 32
    let clearButton = makeButton "Clear" 825 32

    let tip =
        new Label(
            Text = "Tip: click a row to load it, then Edit or Remove.",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 9.0f),
            Location = Point(553, 10)
        )

    editor.Controls.AddRange(
        makeLabel "Student ID" 10 10,
        makeLabel "Name" 93 10,
        makeLabel "Grades (comma separated, 0 - 100)" 306 10,
        tip,
        idBox,
        nameBox,
        gradesBox,
        addButton,
        editButton,
        removeButton,
        clearButton
    )

    editor.Visible <- Auth.canEdit role

    form.Controls.AddRange(grid, reportGroup, editor, header)

    let currentStudents =
        match Storage.loadStudents Storage.dataFile with
        | Ok students -> ref students
        | Error message ->
            showError message
            ref []

    let addRow (s: Student) =
        let avg = Statistics.studentAverage s
        let status = Statistics.gradeStatus avg

        let rowIndex =
            grid.Rows.Add(
                [| box s.Id
                   box s.Name
                   box (Validation.formatGrades s.Grades)
                   box (sprintf "%.2f" avg)
                   box (Statistics.letterGrade avg)
                   box (string status) |]
            )

        let row = grid.Rows[rowIndex]
        row.Tag <- s

        row.DefaultCellStyle.BackColor <-
            match status with
            | Pass -> Color.White
            | Fail -> Color.MistyRose

    let refreshView () =
        grid.Rows.Clear()
        currentStudents.Value |> List.sortBy (fun s -> s.Id) |> List.iter addRow
        grid.ClearSelection()
        reportBox.Text <- Statistics.buildReport currentStudents.Value

    let clearEditor () =
        idBox.Clear()
        nameBox.Clear()
        gradesBox.Clear()
        grid.ClearSelection()

    let perform (change: Student list -> Result<Student list, string>) =
        match Database.applyChange role change currentStudents.Value with
        | Ok newList ->
            currentStudents.Value <- newList
            refreshView ()
            clearEditor ()

            match Storage.saveStudents Storage.dataFile newList with
            | Ok() -> ()
            | Error message -> showError message
        | Error message -> showError message

    grid.SelectionChanged.Add(fun _ ->
        if grid.SelectedRows.Count = 1 then
            match grid.SelectedRows[0].Tag with
            | :? Student as s ->
                idBox.Text <- string s.Id
                nameBox.Text <- s.Name
                gradesBox.Text <- Validation.formatGrades s.Grades
            | _ -> ())

    addButton.Click.Add(fun _ ->
        match Validation.validateStudent idBox.Text nameBox.Text gradesBox.Text with
        | Ok student -> perform (Database.addStudent student)
        | Error message -> showError message)

    editButton.Click.Add(fun _ ->
        match Validation.validateStudent idBox.Text nameBox.Text gradesBox.Text with
        | Ok student -> perform (Database.editStudent student)
        | Error message -> showError message)

    removeButton.Click.Add(fun _ ->
        match Validation.parseId idBox.Text with
        | Ok id ->
            let answer =
                MessageBox.Show(
                    sprintf "Remove the student with ID %d?" id,
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )

            if answer = DialogResult.Yes then
                perform (Database.removeStudent id)
        | Error message -> showError message)

    clearButton.Click.Add(fun _ -> clearEditor ())

    logoutButton.Click.Add(fun _ -> form.DialogResult <- DialogResult.OK)

    form.Shown.Add(fun _ -> clearEditor ())

    refreshView ()

    form.ShowDialog() = DialogResult.OK
