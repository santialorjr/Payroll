<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmFP_Biometrics
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblEmpID = New System.Windows.Forms.Label()
        Me.lblEmpName = New System.Windows.Forms.Label()
        Me.lblPosition = New System.Windows.Forms.Label()
        Me.lblDigitalClock = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lblDate = New System.Windows.Forms.Label()
        Me.lblGreet = New System.Windows.Forms.Label()
        Me.PicID = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        CType(Me.PicID, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblEmpID
        '
        Me.lblEmpID.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmpID.ForeColor = System.Drawing.Color.Black
        Me.lblEmpID.Location = New System.Drawing.Point(8, 279)
        Me.lblEmpID.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblEmpID.Name = "lblEmpID"
        Me.lblEmpID.Size = New System.Drawing.Size(300, 30)
        Me.lblEmpID.TabIndex = 356
        Me.lblEmpID.Text = "Employee ID:"
        Me.lblEmpID.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblEmpName
        '
        Me.lblEmpName.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmpName.ForeColor = System.Drawing.Color.Black
        Me.lblEmpName.Location = New System.Drawing.Point(8, 309)
        Me.lblEmpName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(300, 37)
        Me.lblEmpName.TabIndex = 357
        Me.lblEmpName.Text = "Employee Name:"
        Me.lblEmpName.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblPosition
        '
        Me.lblPosition.ForeColor = System.Drawing.Color.Black
        Me.lblPosition.Location = New System.Drawing.Point(12, 344)
        Me.lblPosition.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(296, 19)
        Me.lblPosition.TabIndex = 359
        Me.lblPosition.Text = "Position:"
        Me.lblPosition.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblDigitalClock
        '
        Me.lblDigitalClock.Font = New System.Drawing.Font("Consolas", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDigitalClock.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblDigitalClock.Location = New System.Drawing.Point(0, 417)
        Me.lblDigitalClock.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDigitalClock.Name = "lblDigitalClock"
        Me.lblDigitalClock.Size = New System.Drawing.Size(316, 46)
        Me.lblDigitalClock.TabIndex = 360
        Me.lblDigitalClock.Text = "CLOCK"
        Me.lblDigitalClock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'lblDate
        '
        Me.lblDate.Font = New System.Drawing.Font("Consolas", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDate.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblDate.Location = New System.Drawing.Point(2, 371)
        Me.lblDate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(316, 46)
        Me.lblDate.TabIndex = 361
        Me.lblDate.Text = "Date"
        Me.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblGreet
        '
        Me.lblGreet.Font = New System.Drawing.Font("Consolas", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGreet.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblGreet.Location = New System.Drawing.Point(2, 220)
        Me.lblGreet.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGreet.Name = "lblGreet"
        Me.lblGreet.Size = New System.Drawing.Size(316, 59)
        Me.lblGreet.TabIndex = 362
        Me.lblGreet.Text = ":D"
        Me.lblGreet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PicID
        '
        Me.PicID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicID.Image = Global.PayrollSystem.My.Resources.Resources.FPScan
        Me.PicID.Location = New System.Drawing.Point(35, 15)
        Me.PicID.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.PicID.Name = "PicID"
        Me.PicID.Size = New System.Drawing.Size(245, 201)
        Me.PicID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicID.TabIndex = 6
        Me.PicID.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtStatus)
        Me.Panel1.Location = New System.Drawing.Point(11, 225)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(293, 152)
        Me.Panel1.TabIndex = 363
        '
        'txtStatus
        '
        Me.txtStatus.BackColor = System.Drawing.Color.White
        Me.txtStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.Black
        Me.txtStatus.Location = New System.Drawing.Point(3, 19)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ReadOnly = True
        Me.txtStatus.Size = New System.Drawing.Size(287, 130)
        Me.txtStatus.TabIndex = 363
        Me.txtStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'FrmFP_Biometrics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(316, 464)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblGreet)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.lblDigitalClock)
        Me.Controls.Add(Me.lblPosition)
        Me.Controls.Add(Me.lblEmpName)
        Me.Controls.Add(Me.PicID)
        Me.Controls.Add(Me.lblEmpID)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.2!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmFP_Biometrics"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Biometrics"
        Me.TopMost = True
        CType(Me.PicID, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PicID As PictureBox
    Friend WithEvents lblEmpID As Label
    Friend WithEvents lblEmpName As Label
    Friend WithEvents lblPosition As Label
    Friend WithEvents lblDigitalClock As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lblDate As Label
    Friend WithEvents lblGreet As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtStatus As TextBox
End Class
