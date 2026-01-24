<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAttendance
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.btnGo = New System.Windows.Forms.Button()
        Me.cmbOperation = New System.Windows.Forms.ComboBox()
        Me.cmbCols = New System.Windows.Forms.ComboBox()
        Me.lblFound = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.lvAttendance = New System.Windows.Forms.ListView()
        Me.txtVal1 = New System.Windows.Forms.MaskedTextBox()
        Me.txtVal2 = New System.Windows.Forms.MaskedTextBox()
        Me.SuspendLayout()
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Location = New System.Drawing.Point(579, 4)
        Me.btnClearFilter.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(85, 20)
        Me.btnClearFilter.TabIndex = 365
        Me.btnClearFilter.Text = "Clear Filter"
        Me.btnClearFilter.UseVisualStyleBackColor = True
        '
        'btnGo
        '
        Me.btnGo.Location = New System.Drawing.Point(492, 4)
        Me.btnGo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGo.Name = "btnGo"
        Me.btnGo.Size = New System.Drawing.Size(85, 20)
        Me.btnGo.TabIndex = 362
        Me.btnGo.Text = "Go"
        Me.btnGo.UseVisualStyleBackColor = True
        '
        'cmbOperation
        '
        Me.cmbOperation.FormattingEnabled = True
        Me.cmbOperation.Items.AddRange(New Object() {"Equals", "Less Than", "Greater Than", "Not Equal", "Contains", "Between"})
        Me.cmbOperation.Location = New System.Drawing.Point(190, 5)
        Me.cmbOperation.Name = "cmbOperation"
        Me.cmbOperation.Size = New System.Drawing.Size(108, 21)
        Me.cmbOperation.TabIndex = 360
        '
        'cmbCols
        '
        Me.cmbCols.FormattingEnabled = True
        Me.cmbCols.Location = New System.Drawing.Point(37, 5)
        Me.cmbCols.Name = "cmbCols"
        Me.cmbCols.Size = New System.Drawing.Size(148, 21)
        Me.cmbCols.TabIndex = 359
        '
        'lblFound
        '
        Me.lblFound.AutoSize = True
        Me.lblFound.Location = New System.Drawing.Point(4, 45)
        Me.lblFound.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFound.Name = "lblFound"
        Me.lblFound.Size = New System.Drawing.Size(83, 13)
        Me.lblFound.TabIndex = 358
        Me.lblFound.Text = "Records Found:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(0, 5)
        Me.Label25.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(32, 13)
        Me.Label25.TabIndex = 357
        Me.Label25.Text = "Filter:"
        '
        'lvAttendance
        '
        Me.lvAttendance.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvAttendance.BackColor = System.Drawing.Color.LightGray
        Me.lvAttendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvAttendance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.lvAttendance.ForeColor = System.Drawing.Color.Black
        Me.lvAttendance.FullRowSelect = True
        Me.lvAttendance.GridLines = True
        Me.lvAttendance.HideSelection = False
        Me.lvAttendance.Location = New System.Drawing.Point(3, 61)
        Me.lvAttendance.Name = "lvAttendance"
        Me.lvAttendance.Size = New System.Drawing.Size(810, 404)
        Me.lvAttendance.TabIndex = 356
        Me.lvAttendance.UseCompatibleStateImageBehavior = False
        Me.lvAttendance.View = System.Windows.Forms.View.Details
        '
        'txtVal1
        '
        Me.txtVal1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVal1.Location = New System.Drawing.Point(302, 6)
        Me.txtVal1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtVal1.Name = "txtVal1"
        Me.txtVal1.Size = New System.Drawing.Size(185, 20)
        Me.txtVal1.TabIndex = 366
        '
        'txtVal2
        '
        Me.txtVal2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVal2.Location = New System.Drawing.Point(302, 28)
        Me.txtVal2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtVal2.Name = "txtVal2"
        Me.txtVal2.Size = New System.Drawing.Size(185, 20)
        Me.txtVal2.TabIndex = 367
        '
        'FrmAttendance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(813, 466)
        Me.Controls.Add(Me.txtVal2)
        Me.Controls.Add(Me.txtVal1)
        Me.Controls.Add(Me.btnClearFilter)
        Me.Controls.Add(Me.btnGo)
        Me.Controls.Add(Me.cmbOperation)
        Me.Controls.Add(Me.cmbCols)
        Me.Controls.Add(Me.lblFound)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.lvAttendance)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "FrmAttendance"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Attendance"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnClearFilter As Button
    Friend WithEvents btnGo As Button
    Friend WithEvents cmbOperation As ComboBox
    Friend WithEvents cmbCols As ComboBox
    Friend WithEvents lblFound As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents lvAttendance As ListView
    Friend WithEvents txtVal1 As MaskedTextBox
    Friend WithEvents txtVal2 As MaskedTextBox
End Class
