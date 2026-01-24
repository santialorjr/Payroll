Public Class FrmEmployeeProfile
    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        FrmFP_Enrollment.lblEmpID.Text += txtEmpCode.Text
        FrmFP_Enrollment.lblEmpName.Text += txtFirstName.Text + " " + txtLastName.Text
        FrmFP_Enrollment.lblDateHired.Text += txtHiredate.Text
        FrmFP_Enrollment.lblEmpStatus.Text += cmbEmployeeStatus.Text
        FrmFP_Enrollment.lblPosition.Text += cmbPosition.Text
        FrmFP_Enrollment.Show()
    End Sub
End Class