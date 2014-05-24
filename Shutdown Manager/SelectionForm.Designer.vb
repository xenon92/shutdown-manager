<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SelectionForm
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SelectionForm))
        Me.rbhibernate = New System.Windows.Forms.RadioButton()
        Me.rbrestart = New System.Windows.Forms.RadioButton()
        Me.rbshutdown = New System.Windows.Forms.RadioButton()
        Me.rblock = New System.Windows.Forms.RadioButton()
        Me.rblogoff = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        Me.NumericUpDown2 = New System.Windows.Forms.NumericUpDown()
        Me.exitPictureBox = New System.Windows.Forms.PictureBox()
        Me.acceptPictureBox = New System.Windows.Forms.PictureBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.rbsleep = New System.Windows.Forms.RadioButton()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.exitPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.acceptPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rbhibernate
        '
        Me.rbhibernate.AutoSize = True
        Me.rbhibernate.BackColor = System.Drawing.Color.Transparent
        Me.rbhibernate.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbhibernate.ForeColor = System.Drawing.Color.White
        Me.rbhibernate.Location = New System.Drawing.Point(46, 28)
        Me.rbhibernate.Name = "rbhibernate"
        Me.rbhibernate.Size = New System.Drawing.Size(195, 40)
        Me.rbhibernate.TabIndex = 1
        Me.rbhibernate.Text = "Hibernate"
        Me.rbhibernate.UseVisualStyleBackColor = False
        '
        'rbrestart
        '
        Me.rbrestart.AutoSize = True
        Me.rbrestart.BackColor = System.Drawing.Color.Transparent
        Me.rbrestart.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbrestart.ForeColor = System.Drawing.Color.White
        Me.rbrestart.Location = New System.Drawing.Point(46, 180)
        Me.rbrestart.Name = "rbrestart"
        Me.rbrestart.Size = New System.Drawing.Size(161, 40)
        Me.rbrestart.TabIndex = 3
        Me.rbrestart.Text = "Restart"
        Me.rbrestart.UseVisualStyleBackColor = False
        '
        'rbshutdown
        '
        Me.rbshutdown.AutoSize = True
        Me.rbshutdown.BackColor = System.Drawing.Color.Transparent
        Me.rbshutdown.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbshutdown.ForeColor = System.Drawing.Color.White
        Me.rbshutdown.Location = New System.Drawing.Point(311, 180)
        Me.rbshutdown.Name = "rbshutdown"
        Me.rbshutdown.Size = New System.Drawing.Size(202, 40)
        Me.rbshutdown.TabIndex = 7
        Me.rbshutdown.Text = "Shutdown"
        Me.rbshutdown.UseVisualStyleBackColor = False
        '
        'rblock
        '
        Me.rblock.AutoSize = True
        Me.rblock.BackColor = System.Drawing.Color.Transparent
        Me.rblock.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rblock.ForeColor = System.Drawing.Color.White
        Me.rblock.Location = New System.Drawing.Point(46, 104)
        Me.rblock.Name = "rblock"
        Me.rblock.Size = New System.Drawing.Size(107, 40)
        Me.rblock.TabIndex = 8
        Me.rblock.Text = "Lock"
        Me.rblock.UseVisualStyleBackColor = False
        '
        'rblogoff
        '
        Me.rblogoff.AutoSize = True
        Me.rblogoff.BackColor = System.Drawing.Color.Transparent
        Me.rblogoff.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rblogoff.ForeColor = System.Drawing.Color.White
        Me.rblogoff.Location = New System.Drawing.Point(311, 104)
        Me.rblogoff.Name = "rblogoff"
        Me.rblogoff.Size = New System.Drawing.Size(148, 40)
        Me.rblogoff.TabIndex = 9
        Me.rblogoff.Text = "Log Off"
        Me.rblogoff.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Showcard Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(115, 266)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 30)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Timer :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(502, 311)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(167, 16)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "By Shubhang Rathore ©  2011"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(12, 311)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(31, 16)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "v2.2"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(247, 246)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 17)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "Hours"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(322, 246)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(54, 17)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Minutes"
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Font = New System.Drawing.Font("Comic Sans MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumericUpDown1.Location = New System.Drawing.Point(246, 268)
        Me.NumericUpDown1.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(43, 28)
        Me.NumericUpDown1.TabIndex = 19
        Me.NumericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'NumericUpDown2
        '
        Me.NumericUpDown2.Font = New System.Drawing.Font("Comic Sans MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumericUpDown2.Location = New System.Drawing.Point(328, 268)
        Me.NumericUpDown2.Maximum = New Decimal(New Integer() {59, 0, 0, 0})
        Me.NumericUpDown2.Name = "NumericUpDown2"
        Me.NumericUpDown2.Size = New System.Drawing.Size(43, 28)
        Me.NumericUpDown2.TabIndex = 20
        Me.NumericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumericUpDown2.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'exitPictureBox
        '
        Me.exitPictureBox.BackColor = System.Drawing.Color.Transparent
        Me.exitPictureBox.BackgroundImage = CType(resources.GetObject("exitPictureBox.BackgroundImage"), System.Drawing.Image)
        Me.exitPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.exitPictureBox.Cursor = System.Windows.Forms.Cursors.Hand
        Me.exitPictureBox.Location = New System.Drawing.Point(536, 186)
        Me.exitPictureBox.Name = "exitPictureBox"
        Me.exitPictureBox.Size = New System.Drawing.Size(117, 71)
        Me.exitPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.exitPictureBox.TabIndex = 11
        Me.exitPictureBox.TabStop = False
        '
        'acceptPictureBox
        '
        Me.acceptPictureBox.BackColor = System.Drawing.Color.Transparent
        Me.acceptPictureBox.BackgroundImage = CType(resources.GetObject("acceptPictureBox.BackgroundImage"), System.Drawing.Image)
        Me.acceptPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.acceptPictureBox.Cursor = System.Windows.Forms.Cursors.Hand
        Me.acceptPictureBox.Location = New System.Drawing.Point(536, 79)
        Me.acceptPictureBox.Name = "acceptPictureBox"
        Me.acceptPictureBox.Size = New System.Drawing.Size(117, 71)
        Me.acceptPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.acceptPictureBox.TabIndex = 22
        Me.acceptPictureBox.TabStop = False
        '
        'rbsleep
        '
        Me.rbsleep.AutoSize = True
        Me.rbsleep.BackColor = System.Drawing.Color.Transparent
        Me.rbsleep.Checked = True
        Me.rbsleep.Font = New System.Drawing.Font("Showcard Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbsleep.ForeColor = System.Drawing.Color.White
        Me.rbsleep.Location = New System.Drawing.Point(311, 28)
        Me.rbsleep.Name = "rbsleep"
        Me.rbsleep.Size = New System.Drawing.Size(115, 40)
        Me.rbsleep.TabIndex = 23
        Me.rbsleep.TabStop = True
        Me.rbsleep.Text = "Sleep"
        Me.rbsleep.UseVisualStyleBackColor = False
        '
        'SelectionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(681, 336)
        Me.Controls.Add(Me.rbsleep)
        Me.Controls.Add(Me.acceptPictureBox)
        Me.Controls.Add(Me.NumericUpDown2)
        Me.Controls.Add(Me.NumericUpDown1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.exitPictureBox)
        Me.Controls.Add(Me.rblogoff)
        Me.Controls.Add(Me.rblock)
        Me.Controls.Add(Me.rbshutdown)
        Me.Controls.Add(Me.rbrestart)
        Me.Controls.Add(Me.rbhibernate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "SelectionForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Shutdown Manager"
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericUpDown2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.exitPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.acceptPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents rbhibernate As System.Windows.Forms.RadioButton
    Friend WithEvents rbrestart As System.Windows.Forms.RadioButton
    Friend WithEvents rbshutdown As System.Windows.Forms.RadioButton
    Friend WithEvents rblock As System.Windows.Forms.RadioButton
    Friend WithEvents rblogoff As System.Windows.Forms.RadioButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents NumericUpDown1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumericUpDown2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents exitPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents acceptPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents rbsleep As System.Windows.Forms.RadioButton

End Class
