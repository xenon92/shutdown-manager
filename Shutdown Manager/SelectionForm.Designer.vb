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
        Me.radioButtonHibernate = New System.Windows.Forms.RadioButton()
        Me.radioButtonRestart = New System.Windows.Forms.RadioButton()
        Me.radioButtonShutdown = New System.Windows.Forms.RadioButton()
        Me.radioButtonLock = New System.Windows.Forms.RadioButton()
        Me.radioButtonLogoff = New System.Windows.Forms.RadioButton()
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
        Me.radioButtonSleep = New System.Windows.Forms.RadioButton()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.exitPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.acceptPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'radioButtonHibernate
        '
        Me.radioButtonHibernate.AutoSize = True
        Me.radioButtonHibernate.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonHibernate.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonHibernate.ForeColor = System.Drawing.Color.White
        Me.radioButtonHibernate.Location = New System.Drawing.Point(46, 28)
        Me.radioButtonHibernate.Name = "radioButtonHibernate"
        Me.radioButtonHibernate.Size = New System.Drawing.Size(153, 38)
        Me.radioButtonHibernate.TabIndex = 1
        Me.radioButtonHibernate.Text = "Hibernate"
        Me.radioButtonHibernate.UseVisualStyleBackColor = False
        '
        'radioButtonRestart
        '
        Me.radioButtonRestart.AutoSize = True
        Me.radioButtonRestart.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonRestart.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonRestart.ForeColor = System.Drawing.Color.White
        Me.radioButtonRestart.Location = New System.Drawing.Point(46, 180)
        Me.radioButtonRestart.Name = "radioButtonRestart"
        Me.radioButtonRestart.Size = New System.Drawing.Size(120, 38)
        Me.radioButtonRestart.TabIndex = 3
        Me.radioButtonRestart.Text = "Restart"
        Me.radioButtonRestart.UseVisualStyleBackColor = False
        '
        'radioButtonShutdown
        '
        Me.radioButtonShutdown.AutoSize = True
        Me.radioButtonShutdown.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonShutdown.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonShutdown.ForeColor = System.Drawing.Color.White
        Me.radioButtonShutdown.Location = New System.Drawing.Point(311, 180)
        Me.radioButtonShutdown.Name = "radioButtonShutdown"
        Me.radioButtonShutdown.Size = New System.Drawing.Size(154, 38)
        Me.radioButtonShutdown.TabIndex = 7
        Me.radioButtonShutdown.Text = "Shutdown"
        Me.radioButtonShutdown.UseVisualStyleBackColor = False
        '
        'radioButtonLock
        '
        Me.radioButtonLock.AutoSize = True
        Me.radioButtonLock.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonLock.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonLock.ForeColor = System.Drawing.Color.White
        Me.radioButtonLock.Location = New System.Drawing.Point(46, 104)
        Me.radioButtonLock.Name = "radioButtonLock"
        Me.radioButtonLock.Size = New System.Drawing.Size(89, 38)
        Me.radioButtonLock.TabIndex = 8
        Me.radioButtonLock.Text = "Lock"
        Me.radioButtonLock.UseVisualStyleBackColor = False
        '
        'radioButtonLogoff
        '
        Me.radioButtonLogoff.AutoSize = True
        Me.radioButtonLogoff.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonLogoff.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonLogoff.ForeColor = System.Drawing.Color.White
        Me.radioButtonLogoff.Location = New System.Drawing.Point(311, 104)
        Me.radioButtonLogoff.Name = "radioButtonLogoff"
        Me.radioButtonLogoff.Size = New System.Drawing.Size(116, 38)
        Me.radioButtonLogoff.TabIndex = 9
        Me.radioButtonLogoff.Text = "Log off"
        Me.radioButtonLogoff.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Chaparral Pro", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(115, 266)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 28)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Timer :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(502, 311)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(171, 13)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "© 2011, 2014  Shubhang Rathore"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(12, 311)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(29, 13)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "v2.2"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(247, 246)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 14)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "Hours"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(322, 246)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 14)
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
        'radioButtonSleep
        '
        Me.radioButtonSleep.AutoSize = True
        Me.radioButtonSleep.BackColor = System.Drawing.Color.Transparent
        Me.radioButtonSleep.Checked = True
        Me.radioButtonSleep.Font = New System.Drawing.Font("Chaparral Pro", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonSleep.ForeColor = System.Drawing.Color.White
        Me.radioButtonSleep.Location = New System.Drawing.Point(311, 28)
        Me.radioButtonSleep.Name = "radioButtonSleep"
        Me.radioButtonSleep.Size = New System.Drawing.Size(95, 38)
        Me.radioButtonSleep.TabIndex = 23
        Me.radioButtonSleep.TabStop = True
        Me.radioButtonSleep.Text = "Sleep"
        Me.radioButtonSleep.UseVisualStyleBackColor = False
        '
        'SelectionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(681, 336)
        Me.Controls.Add(Me.radioButtonSleep)
        Me.Controls.Add(Me.acceptPictureBox)
        Me.Controls.Add(Me.NumericUpDown2)
        Me.Controls.Add(Me.NumericUpDown1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.exitPictureBox)
        Me.Controls.Add(Me.radioButtonLogoff)
        Me.Controls.Add(Me.radioButtonLock)
        Me.Controls.Add(Me.radioButtonShutdown)
        Me.Controls.Add(Me.radioButtonRestart)
        Me.Controls.Add(Me.radioButtonHibernate)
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
    Friend WithEvents radioButtonHibernate As System.Windows.Forms.RadioButton
    Friend WithEvents radioButtonRestart As System.Windows.Forms.RadioButton
    Friend WithEvents radioButtonShutdown As System.Windows.Forms.RadioButton
    Friend WithEvents radioButtonLock As System.Windows.Forms.RadioButton
    Friend WithEvents radioButtonLogoff As System.Windows.Forms.RadioButton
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
    Friend WithEvents radioButtonSleep As System.Windows.Forms.RadioButton

End Class
