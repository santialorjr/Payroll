Public Class FrmAddEmployee
    Dim EmployeeCode As String
    Dim FirstName As String
    Dim LastName As String
    Dim MiddleName As String
    Dim BirthDate As Date
    Dim Gender As String
    Dim Address As String
    Dim ContactNo As String
    Dim Email As String
    Dim HireDate As Date
    Dim EmploymentStatus As String
    Dim DepartmentID As Integer
    Dim PositionID As Integer
    Dim SalaryGradeID As Integer
    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        Dim currentDate As Date = Date.Now
        Dim EmployeeCode As String = currentDate.ToString("yy")
        EmployeeCode += "00" + cmbDepartment.Text + "00"
        EmployeeCode += GetEmpCode()
        Dim FirstName As String = txtFirstName.Text
        Dim LastName As String = txtLastName.Text
        Dim MiddleName As String = txtMiddleName.Text
        Dim BirthDate As Date = txtBirthDate.Value
        Dim Gender As String = cmbGender.Text
        Dim Address As String = txtAddress.Text
        Dim ContactNo As String = txtContact.Text
        Dim Email As String = txtEmail.Text
        Dim HireDate As Date = txtHiredate.Value
        Dim EmploymentStatus As String = cmbEmployeeStatus.Text

        qryFilter = $" WHERE DepartmentName = '{cmbDepartment.Text}'"
        Dim Cols() As String = GetDefaultVal("Departments", "DepartmentID", qryFilter)

        Dim DepartmentID As Integer = Cols(0)

        qryFilter = $" WHERE PositionName = '{cmbPosition.Text}'"
        Cols = GetDefaultVal("Positions", "PositionID", qryFilter)
        Dim PositionID As Integer = Cols(0)

        qryFilter = $" WHERE GradeName = '{cmbSalaryGrade.Text}'"
        Cols = GetDefaultVal("SalaryGrades", "SalaryGradeID", qryFilter)
        Dim SalaryGradeID As Integer = Cols(0)


        Dim Active As String
        If cbActive.Checked = True Then
            Active = "Y"
        Else
            Active = "N"
        End If
        Dim DataCols As List(Of String) = GetColumnsExceptFirst("Employees", "dbo")
        Dim dataRows As New List(Of List(Of Object)) From {
             New List(Of Object) From {EmployeeCode, FirstName, LastName, MiddleName, BirthDate, Gender, Address, ContactNo, Email, HireDate, EmploymentStatus, DepartmentID, PositionID, SalaryGradeID, Active}}
        '   New List(Of Object)(DataCols.Cast(Of Object)())}


        Dim inserted As Integer = InsertDynamicData("Employees", DataCols, dataRows)
        MessageBox.Show($"({inserted}) rows inserted.")


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub FrmAddEmployee_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim Cols() As String = GetDefaultVal("SalaryGrades", "GradeName", "")
        With cmbSalaryGrade
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With

        Cols = GetDefaultVal("Departments", "DepartmentName", "")
        With cmbDepartment
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With

        Cols = GetDefaultVal("Positions", "PositionName", "")
        With cmbPosition
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With

        Cols = GetDefaultVal("EmploymentStatus", "EmploymentStatus", "")
        With cmbEmployeeStatus
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With

    End Sub
End Class