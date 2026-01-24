<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmFP_Enrollment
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
        Me.lblPrompt = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.lblRetryCount = New System.Windows.Forms.Label()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.lblEmpID = New System.Windows.Forms.Label()
        Me.lblEmpName = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblPosition = New System.Windows.Forms.Label()
        Me.lblDateHired = New System.Windows.Forms.Label()
        Me.lblEmpStatus = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.progressEnrollment = New System.Windows.Forms.ProgressBar()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.TSSlblStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.PicID = New System.Windows.Forms.PictureBox()
        Me.SaveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.picFingerprint = New System.Windows.Forms.PictureBox()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.PicID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFingerprint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPrompt
        '
        Me.lblPrompt.AutoSize = True
        Me.lblPrompt.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrompt.Location = New System.Drawing.Point(7, 33)
        Me.lblPrompt.Name = "lblPrompt"
        Me.lblPrompt.Size = New System.Drawing.Size(54, 17)
        Me.lblPrompt.TabIndex = 1
        Me.lblPrompt.Text = "Prompt"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.White
        Me.MenuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SaveToolStripMenuItem, Me.DeleteToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 1, 0, 1)
        Me.MenuStrip1.ShowItemToolTips = True
        Me.MenuStrip1.Size = New System.Drawing.Size(741, 26)
        Me.MenuStrip1.TabIndex = 2
        '
        'lblRetryCount
        '
        Me.lblRetryCount.AutoSize = True
        Me.lblRetryCount.Location = New System.Drawing.Point(7, 274)
        Me.lblRetryCount.Name = "lblRetryCount"
        Me.lblRetryCount.Size = New System.Drawing.Size(137, 13)
        Me.lblRetryCount.TabIndex = 3
        Me.lblRetryCount.Text = "Scans needed: | Attempts:  "
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(649, 48)
        Me.Button5.Margin = New System.Windows.Forms.Padding(2, 1, 2, 1)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(86, 21)
        Me.Button5.TabIndex = 353
        Me.Button5.Text = "Browse"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(528, 48)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2, 1, 2, 1)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(104, 21)
        Me.Button1.TabIndex = 354
        Me.Button1.Text = "Take a Picture"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'lblEmpID
        '
        Me.lblEmpID.AutoSize = True
        Me.lblEmpID.Location = New System.Drawing.Point(221, 60)
        Me.lblEmpID.Name = "lblEmpID"
        Me.lblEmpID.Size = New System.Drawing.Size(87, 13)
        Me.lblEmpID.TabIndex = 355
        Me.lblEmpID.Text = "Employee Code: "
        '
        'lblEmpName
        '
        Me.lblEmpName.AutoSize = True
        Me.lblEmpName.Location = New System.Drawing.Point(221, 83)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(90, 13)
        Me.lblEmpName.TabIndex = 356
        Me.lblEmpName.Text = "Employee Name: "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(218, 169)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 17)
        Me.Label4.TabIndex = 357
        Me.Label4.Text = "Status"
        '
        'lblPosition
        '
        Me.lblPosition.AutoSize = True
        Me.lblPosition.Location = New System.Drawing.Point(221, 105)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(50, 13)
        Me.lblPosition.TabIndex = 358
        Me.lblPosition.Text = "Position: "
        '
        'lblDateHired
        '
        Me.lblDateHired.AutoSize = True
        Me.lblDateHired.Location = New System.Drawing.Point(221, 127)
        Me.lblDateHired.Name = "lblDateHired"
        Me.lblDateHired.Size = New System.Drawing.Size(64, 13)
        Me.lblDateHired.TabIndex = 359
        Me.lblDateHired.Text = "Date Hired: "
        '
        'lblEmpStatus
        '
        Me.lblEmpStatus.AutoSize = True
        Me.lblEmpStatus.Location = New System.Drawing.Point(221, 146)
        Me.lblEmpStatus.Name = "lblEmpStatus"
        Me.lblEmpStatus.Size = New System.Drawing.Size(92, 13)
        Me.lblEmpStatus.TabIndex = 360
        Me.lblEmpStatus.Text = "Employee Status: "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(525, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 17)
        Me.Label2.TabIndex = 361
        Me.Label2.Text = "Biometrics Picture"
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(220, 184)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtStatus.Multiline = True
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtStatus.Size = New System.Drawing.Size(303, 88)
        Me.txtStatus.TabIndex = 362
        '
        'progressEnrollment
        '
        Me.progressEnrollment.Location = New System.Drawing.Point(10, 49)
        Me.progressEnrollment.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.progressEnrollment.Name = "progressEnrollment"
        Me.progressEnrollment.Size = New System.Drawing.Size(205, 10)
        Me.progressEnrollment.TabIndex = 363
        '
        'StatusStrip1
        '
        Me.StatusStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TSSlblStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 297)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Padding = New System.Windows.Forms.Padding(1, 0, 10, 0)
        Me.StatusStrip1.Size = New System.Drawing.Size(741, 22)
        Me.StatusStrip1.TabIndex = 364
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'TSSlblStatus
        '
        Me.TSSlblStatus.Name = "TSSlblStatus"
        Me.TSSlblStatus.Size = New System.Drawing.Size(10, 17)
        Me.TSSlblStatus.Text = ":"
        '
        'PicID
        '
        Me.PicID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicID.Image = Global.PayrollSystem.My.Resources.Resources.DefaultID
        Me.PicID.Location = New System.Drawing.Point(528, 73)
        Me.PicID.Name = "PicID"
        Me.PicID.Size = New System.Drawing.Size(206, 199)
        Me.PicID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicID.TabIndex = 5
        Me.PicID.TabStop = False
        '
        'SaveToolStripMenuItem
        '
        Me.SaveToolStripMenuItem.Image = Global.PayrollSystem.My.Resources.Resources.Save
        Me.SaveToolStripMenuItem.Name = "SaveToolStripMenuItem"
        Me.SaveToolStripMenuItem.Size = New System.Drawing.Size(63, 24)
        Me.SaveToolStripMenuItem.Text = "Save"
        Me.SaveToolStripMenuItem.ToolTipText = "Save"
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Image = Global.PayrollSystem.My.Resources.Resources.delete
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(72, 24)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        Me.DeleteToolStripMenuItem.ToolTipText = "Delete"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.Image = Global.PayrollSystem.My.Resources.Resources.Help
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(69, 24)
        Me.HelpToolStripMenuItem.Text = "Help?"
        Me.HelpToolStripMenuItem.ToolTipText = "Help"
        '
        'picFingerprint
        '
        Me.picFingerprint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFingerprint.Image = Global.PayrollSystem.My.Resources.Resources.FPScan
        Me.picFingerprint.Location = New System.Drawing.Point(10, 60)
        Me.picFingerprint.Name = "picFingerprint"
        Me.picFingerprint.Size = New System.Drawing.Size(206, 211)
        Me.picFingerprint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picFingerprint.TabIndex = 0
        Me.picFingerprint.TabStop = False
        '
        'FrmFP_Enrollment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(741, 319)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.progressEnrollment)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblEmpStatus)
        Me.Controls.Add(Me.lblDateHired)
        Me.Controls.Add(Me.lblPosition)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblEmpName)
        Me.Controls.Add(Me.lblEmpID)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.PicID)
        Me.Controls.Add(Me.lblRetryCount)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.lblPrompt)
        Me.Controls.Add(Me.picFingerprint)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Name = "FrmFP_Enrollment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Biometrics Enrollment"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.PicID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFingerprint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picFingerprint As PictureBox
    Friend WithEvents lblPrompt As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SaveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblRetryCount As Label
    Friend WithEvents PicID As PictureBox
    Friend WithEvents Button5 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents lblEmpID As Label
    Friend WithEvents lblEmpName As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblPosition As Label
    Friend WithEvents lblDateHired As Label
    Friend WithEvents lblEmpStatus As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents progressEnrollment As ProgressBar
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents TSSlblStatus As ToolStripStatusLabel
End Class
