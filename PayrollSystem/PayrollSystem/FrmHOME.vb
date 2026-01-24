
Imports System.Threading
Public Class FrmHOME


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If tcCanvas.SelectedTab.Text = "Dashboard" Then
            btnClose.Visible = False
        Else
            tcCanvas.TabPages.Remove(tcCanvas.SelectedTab)
        End If

        If tcCanvas.TabPages.Count = 1 Then
            btnClose.Visible = False
        End If
    End Sub

    Private Sub IsTabPageExisting(tabName As String, TabSelected As TabPage)
        Dim tabexist As Boolean

        For Each tab As TabPage In tcCanvas.TabPages
            If tab.Text = tabName Then
                tcCanvas.SelectedTab = tab
                tabexist = True
                Exit For
            End If
        Next

        If tabexist = False Then
            tcCanvas.TabPages.Add(TabSelected)
            tcCanvas.SelectedTab = TabSelected

        End If
    End Sub
    Private Sub ConnectionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConnectionToolStripMenuItem.Click

        IsTabPageExisting("Connection", TabConnection)
        btnClose.Visible = True
        txtServerHost.Text = My.Settings.ServerHost
        txtPassword.Text = My.Settings.ServerPassword
    End Sub
    Private Sub EmployeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EmployeeToolStripMenuItem.Click
        IsTabPageExisting("Employee", TabEmployee)
        btnClose.Visible = True

        Dim Cols() As String = GetTableColumn("Employees")

        With cmbCols
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With
        btnGo.PerformClick()

    End Sub

    Private Sub DataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataToolStripMenuItem.Click
        'IsTabPageExisting("Data")
        btnClose.Visible = True
    End Sub

    Private Sub tcCanvas_Selected(sender As Object, e As TabControlEventArgs) Handles tcCanvas.Selected
        If tcCanvas.SelectedTab.Text = "Dashboard" Then
            btnClose.Visible = False
        Else
            btnClose.Visible = True
        End If
    End Sub

    Private Sub SetupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SetupToolStripMenuItem.Click
        IsTabPageExisting("Setup", TabSetup)
        btnClose.Visible = True
    End Sub

    Private Sub DashboardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DashboardToolStripMenuItem.Click

        'IsTabPageExisting("Dashboard Config")
        btnClose.Visible = True
    End Sub
    Dim dateTimeThread As New Thread(AddressOf UpdateDateTime)
    Private Sub FrmHOME_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dateTimeThread.IsBackground = True
        dateTimeThread.Start()
        TimeStatusLabel.Text = DateTime.Now.ToLongDateString
        txtLogs.Text = ""
        tcCanvas.TabPages.Remove(TabConnection)
        tcCanvas.TabPages.Remove(TabSetup)
        tcCanvas.TabPages.Remove(TabEmployee)
        tcCanvas.TabPages.Remove(TabFileRequest)
        Call Dashboard()
        lblTotalEmp.Text = TotalEmp
        lblTotalHeadCount.Text = TotalHC
        lblTotalAbsent.Text = TotalAbsent
    End Sub

    Private Sub CenterPanel()
        ' Get the parent container's size
        Dim parentWidth As Integer = Me.ClientSize.Width
        Dim parentHeight As Integer = Me.ClientSize.Height

        ' Calculate the new position for the panel
        Dim PanelConX As Integer = (parentWidth - PanelCon.Width) / 2
        Dim PanelConY As Integer = (parentHeight - PanelCon.Height) / 4

        Dim PanelSetupX As Integer = (parentWidth - PanelSetup.Width) / 2
        Dim PanelSetupY As Integer = (parentHeight - PanelSetup.Height) / 4

        ' Set the panel's new location
        PanelCon.Location = New Point(PanelConX, PanelConY)
        PanelSetup.Location = New Point(PanelSetupX, PanelSetupY)
    End Sub

    Private Sub FrmHOME_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        CenterPanel()
    End Sub



    Private Sub UpdateDateTime()
        While True
            Invoke(Sub()
                       TimeLabel.Text = DateTime.Now.ToString("hh:mm:ss tt")
                       Call Dashboard()
                       lblTotalEmp.Text = TotalEmp
                       lblTotalHeadCount.Text = TotalHC
                       lblTotalAbsent.Text = TotalAbsent
                   End Sub)
            Application.DoEvents()
            Thread.Sleep(1000)
        End While
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtPassword.Text <> "" And txtServerHost.Text <> "" Then
            My.Settings.ServerHost = txtServerHost.Text
            My.Settings.ServerPassword = txtPassword.Text

            SucStatusStrip("Connection Credentials Successfully Save!")
        Else
            ErrStatusStrip("Please fill the blank field")
        End If


    End Sub

    Private Sub SucStatusStrip(Mensahe As String)
        Dim ctr As Integer
        While ctr < 3
            Invoke(Sub()
                       StatusLabel.Text = Mensahe
                       StatusStrip.BackColor = Color.LightGreen
                   End Sub)
            Application.DoEvents()
            Thread.Sleep(1000)
            ctr += 1
        End While
        StatusLabel.Text = ""
        StatusStrip.BackColor = Color.White
    End Sub
    Private Sub ErrStatusStrip(Mensahe As String)
        Dim ctr As Integer
        While ctr < 3
            Invoke(Sub()
                       StatusLabel.Text = Mensahe
                       StatusStrip.BackColor = Color.Red
                   End Sub)
            Application.DoEvents()
            Thread.Sleep(1000)
            ctr += 1
        End While
        StatusLabel.Text = ""
        StatusStrip.BackColor = Color.White
    End Sub

    Private Sub DTRToolStripMenuItem_Click(sender As Object, e As EventArgs)
        FrmFP_Biometrics.Show()
    End Sub

    Private Sub lvEmployee_DoubleClick(sender As Object, e As EventArgs) Handles lvEmployee.DoubleClick
        If lvEmployee.SelectedItems.Count > 0 Then
            Dim lv As ListViewItem = lvEmployee.SelectedItems(0)
            EmpID = lv.SubItems(1).Text
            Dim Cols() As String = GetTableColumn("Employees")
            Dim DataCols As List(Of String) = Cols.ToList()
            Dim filter As String = $" WHERE EmployeeCode = {EmpID}"
            Dim dtRec As DataTable = GetRecords("Employees", DataCols, filter)
            For Each row As DataRow In dtRec.Rows
                FrmEmployeeProfile.txtEmpCode.Text = row(1).ToString()
                FrmEmployeeProfile.txtFirstName.Text = row(2).ToString()
                FrmEmployeeProfile.txtLastName.Text = row(3).ToString()
                FrmEmployeeProfile.txtMiddleName.Text = row(4).ToString()
                FrmEmployeeProfile.txtBirthDate.Text = row(5).ToString()
                FrmEmployeeProfile.cmbGender.Text = row(6).ToString()
                FrmEmployeeProfile.txtAddress.Text = row(7).ToString()
                FrmEmployeeProfile.txtContact.Text = row(8).ToString()
                FrmEmployeeProfile.txtEmail.Text = row(9).ToString()
                FrmEmployeeProfile.txtHiredate.Text = row(10).ToString()
                FrmEmployeeProfile.cmbEmployeeStatus.Text = row(11).ToString()
                FrmEmployeeProfile.cmbDepartment.Text = row(12).ToString
                FrmEmployeeProfile.cmbPosition.Text = row(13).ToString
                FrmEmployeeProfile.cmbSalaryGrade.Text = row(14).ToString
                If row(15).ToString = "Y" Then FrmEmployeeProfile.cbActive.Checked = True

            Next
            FrmEmployeeProfile.Show()

        End If

    End Sub

    Private Sub cmbOperation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOperation.SelectedIndexChanged
        If cmbOperation.SelectedItem = "Between" Then
            txtVal2.Visible = True
        Else
            txtVal2.Visible = False
        End If
    End Sub

    Private Sub btnAddNewEmp_Click(sender As Object, e As EventArgs) Handles btnAddNewEmp.Click
        FrmAddEmployee.Show()
    End Sub

    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        Dim operation As String
        Dim filter As String = ""
        Select Case cmbOperation.Text
            Case "Equals"
                operation = $" = '{txtVal1.Text}' "
            Case "Less Than"
                operation = $" < '{txtVal1.Text}' "
            Case "Greater Than"
                operation = $" > '{txtVal1.Text}' "
            Case "Not Equal"
                operation = $" <> '{txtVal1.Text}' "
            Case "Contains"
                operation = $" LIKE '%{txtVal1.Text}%' "
            Case "Between"
                operation = $" BETWEEN '{txtVal1.Text}' AND '{txtVal2.Text}'"
            Case Else
                operation = ""
        End Select
        filter = $" WHERE {cmbCols.Text}  {operation}"
        If cmbCols.Text = "" Or cmbOperation.Text = "" Then
            filter = ""
        End If

        Dim Cols() As String = GetTableColumn("Employees")
        Dim DataCols As List(Of String) = Cols.ToList()

        Dim dtRec As DataTable = GetRecords("Employees", DataCols, Filter)
        LoadDataToListView(dtRec, lvEmployee)
        lblFound.Text = "Records Found: (" + lvEmployee.Items.Count.ToString + ")"
    End Sub


    Private Sub DTRStripMenuItem1_Click(sender As Object, e As EventArgs) Handles DTRStripMenuItem1.Click
        FrmFP_Biometrics.Show()
    End Sub

    Private Sub lblTotalHeadCount_Click(sender As Object, e As EventArgs) Handles lblTotalHeadCount.Click
        FrmAttendance.Close()
        FrmAttendance.Show()
    End Sub

    Private Sub FileStripMenuItem_Click(sender As Object, e As EventArgs) Handles FileStripMenuItem.Click
        IsTabPageExisting("File Request", TabFileRequest)
        btnClose.Visible = True
        If AdminToolStripMenuItem.Text <> "Admin" Then
            TabFR.TabPages.Remove(TabAdmin)
        End If
    End Sub
    Private Sub FrmHOME_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Stop background thread gracefully
        If dateTimeThread IsNot Nothing AndAlso dateTimeThread.IsAlive Then
            dateTimeThread.Abort() ' or better: signal it to stop
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class
