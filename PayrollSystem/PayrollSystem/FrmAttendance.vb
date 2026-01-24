Public Class FrmAttendance
    Dim filter As String = ""
    Dim operation As String
    Private Sub FrmDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbCols.Text = "Date"
        cmbOperation.Text = "Contains"
        txtVal1.Text = Date.Now.ToShortDateString

        btnGo.PerformClick()
        Dim Cols() As String = GetTableColumn("VW_Attendance")
        With cmbCols
            For i As Integer = 0 To Cols.Length - 1
                .Items.Add(Cols(i))
            Next
        End With
    End Sub

    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click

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
        Dim Cols() As String = GetTableColumn("VW_Attendance")
        Dim DataCols As List(Of String) = Cols.ToList()
        Dim dtRec As DataTable = GetRecords("VW_Attendance", DataCols, filter)
        LoadDataToListView(dtRec, lvAttendance)
        lblFound.Text = "Records Found: (" + lvAttendance.Items.Count.ToString + ")"
    End Sub

    Private Sub cmbOperation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOperation.SelectedIndexChanged



        If cmbOperation.SelectedItem = "Between" Then
            txtVal2.Visible = True
        Else
            txtVal2.Visible = False
        End If
    End Sub

    Private Sub cmbCols_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCols.SelectedIndexChanged
        If cmbCols.Text = "Date" Then
            txtVal1.Clear()
            txtVal2.Clear()
            txtVal1.Mask = "00/00/0000"
            txtVal1.ValidatingType = GetType(Date)
            txtVal1.ReadOnly = False
            txtVal2.Mask = "00/00/0000"
            txtVal2.ValidatingType = GetType(Date)
            txtVal2.ReadOnly = False
        Else
            txtVal1.Clear()
            txtVal2.Clear()
            txtVal1.Mask = ""
            txtVal1.ValidatingType = GetType(String)
            txtVal2.Mask = ""
            txtVal2.ValidatingType = GetType(String)
        End If
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        cmbCols.Text = ""
        cmbOperation.Text = ""
        txtVal1.Clear()
        txtVal2.Clear()
        txtVal2.Visible = False
        txtVal1.Mask = ""
        txtVal2.Mask = ""
    End Sub

    Private Sub txtVal1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVal1.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnGo.PerformClick()
            e.SuppressKeyPress = True   ' Prevents beep sound
        End If

    End Sub

    Private Sub txtVal2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVal2.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnGo.PerformClick()
            e.SuppressKeyPress = True   ' Prevents beep sound
        End If
    End Sub
End Class