module Domain

type Student =
    { Id: int
      Name: string
      Grades: float list }

type Role =
    | Admin
    | Viewer 

type GradeStatus =
    | Pass
    | Fail

type ClassStatistics =
    { StudentCount: int
      ClassAverage: float
      PassCount: int
      FailCount: int
      PassRate: float
      FailRate: float
      HighestGrade: string * float
      LowestGrade: string * float
      HighestAverage: string * float
      LowestAverage: string * float
      LetterCounts: (string * int) list }

let passMark = 50.0
