<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangingColor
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BlueRadioButton = New System.Windows.Forms.RadioButton()
        Me.BeigeRadioButton = New System.Windows.Forms.RadioButton()
        Me.YellowRadioButton = New System.Windows.Forms.RadioButton()
        Me.GrayRadioButton = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.WhiteRadioButton = New System.Windows.Forms.RadioButton()
        Me.BlackRadioButton = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GrayRadioButton)
        Me.GroupBox1.Controls.Add(Me.YellowRadioButton)
        Me.GroupBox1.Controls.Add(Me.BeigeRadioButton)
        Me.GroupBox1.Controls.Add(Me.BlueRadioButton)
        Me.GroupBox1.Location = New System.Drawing.Point(126, 87)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 158)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Select From Color"
        '
        'BlueRadioButton
        '
        Me.BlueRadioButton.AutoSize = True
        Me.BlueRadioButton.Location = New System.Drawing.Point(6, 19)
        Me.BlueRadioButton.Name = "BlueRadioButton"
        Me.BlueRadioButton.Size = New System.Drawing.Size(46, 17)
        Me.BlueRadioButton.TabIndex = 0
        Me.BlueRadioButton.TabStop = True
        Me.BlueRadioButton.Text = "Blue"
        Me.BlueRadioButton.UseVisualStyleBackColor = True
        '
        'BeigeRadioButton
        '
        Me.BeigeRadioButton.AutoSize = True
        Me.BeigeRadioButton.Location = New System.Drawing.Point(6, 55)
        Me.BeigeRadioButton.Name = "BeigeRadioButton"
        Me.BeigeRadioButton.Size = New System.Drawing.Size(52, 17)
        Me.BeigeRadioButton.TabIndex = 1
        Me.BeigeRadioButton.TabStop = True
        Me.BeigeRadioButton.Text = "Beige"
        Me.BeigeRadioButton.UseVisualStyleBackColor = True
        '
        'YellowRadioButton
        '
        Me.YellowRadioButton.AutoSize = True
        Me.YellowRadioButton.Location = New System.Drawing.Point(6, 92)
        Me.YellowRadioButton.Name = "YellowRadioButton"
        Me.YellowRadioButton.Size = New System.Drawing.Size(56, 17)
        Me.YellowRadioButton.TabIndex = 2
        Me.YellowRadioButton.TabStop = True
        Me.YellowRadioButton.Text = "Yellow"
        Me.YellowRadioButton.UseVisualStyleBackColor = True
        '
        'GrayRadioButton
        '
        Me.GrayRadioButton.AutoSize = True
        Me.GrayRadioButton.Location = New System.Drawing.Point(6, 125)
        Me.GrayRadioButton.Name = "GrayRadioButton"
        Me.GrayRadioButton.Size = New System.Drawing.Size(47, 17)
        Me.GrayRadioButton.TabIndex = 3
        Me.GrayRadioButton.TabStop = True
        Me.GrayRadioButton.Text = "Gray"
        Me.GrayRadioButton.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.WhiteRadioButton)
        Me.GroupBox2.Controls.Add(Me.BlackRadioButton)
        Me.GroupBox2.Location = New System.Drawing.Point(126, 328)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 101)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Select Text Color"
        '
        'WhiteRadioButton
        '
        Me.WhiteRadioButton.AutoSize = True
        Me.WhiteRadioButton.Location = New System.Drawing.Point(6, 55)
        Me.WhiteRadioButton.Name = "WhiteRadioButton"
        Me.WhiteRadioButton.Size = New System.Drawing.Size(53, 17)
        Me.WhiteRadioButton.TabIndex = 1
        Me.WhiteRadioButton.TabStop = True
        Me.WhiteRadioButton.Text = "White"
        Me.WhiteRadioButton.UseVisualStyleBackColor = True
        '
        'BlackRadioButton
        '
        Me.BlackRadioButton.AutoSize = True
        Me.BlackRadioButton.Location = New System.Drawing.Point(6, 19)
        Me.BlackRadioButton.Name = "BlackRadioButton"
        Me.BlackRadioButton.Size = New System.Drawing.Size(52, 17)
        Me.BlackRadioButton.TabIndex = 0
        Me.BlackRadioButton.TabStop = True
        Me.BlackRadioButton.Text = "Black"
        Me.BlackRadioButton.UseVisualStyleBackColor = True
        '
        'ChangingColor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(676, 597)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "ChangingColor"
        Me.Text = "Changing Color - Jhonatan Giron"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents BlueRadioButton As RadioButton
    Friend WithEvents GrayRadioButton As RadioButton
    Friend WithEvents YellowRadioButton As RadioButton
    Friend WithEvents BeigeRadioButton As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents WhiteRadioButton As RadioButton
    Friend WithEvents BlackRadioButton As RadioButton
End Class
