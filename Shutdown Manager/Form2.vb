

Public Class Form2

    Declare Function LockWorkStation Lib "user32.dll" () As Long


    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click
        Application.Exit()
    End Sub

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NotifyIcon1.Visible = False
        ToolTip1.SetToolTip(Button1, "Perform The Operation Now!")
        ToolTip1.SetToolTip(PictureBox1, "Cancel the Countdown")
        ToolTip1.SetToolTip(Button2, "Go to the Main window")
        ToolTip1.SetToolTip(ProgressBar1, "Progress")
        ToolTip1.SetToolTip(Button3, "Minimize to System Tray")


        If Form1.rbhibernate.Checked Then
            Label1.Text = "Hibernating in"

        ElseIf Form1.rbshutdown.Checked Then
            Label1.Text = "Shutting Down in"

        ElseIf Form1.rblock.Checked Then
            Label1.Text = "Locking in"

        ElseIf Form1.rblogoff.Checked Then
            Label1.Text = "Logging Off in"

        ElseIf Form1.rbrestart.Checked Then
            Label1.Text = "Restarting in"
        ElseIf Form1.rbsleep.Checked Then
            Label1.Text = "Sleeping in"

        End If



        ProgressBar1.Maximum = (Form1.NumericUpDown1.Value * 60 * 60) + (Form1.NumericUpDown2.Value * 60)



        Timer1.Start()

        Label2.Text = (Form1.NumericUpDown1.Value * 60) + (Form1.NumericUpDown2.Value) + 1


    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick



        If ProgressBar1.Value Mod 60 = 0 Then
            Label2.Text = Val(Label2.Text) - 1
        End If


        ProgressBar1.Increment(1)


        If ProgressBar1.Value = ProgressBar1.Maximum Then
            Timer1.Stop()

            If Form1.rblogoff.Checked Then
                Shell("shutdown -l")
            ElseIf Form1.rbhibernate.Checked Then
                Shell("shutdown -h")
            ElseIf Form1.rbshutdown.Checked Then
                Shell("shutdown -s")
            ElseIf Form1.rblock.Checked Then
                LockWorkStation()
            ElseIf Form1.rbrestart.Checked Then
                Shell("shutdown -r")
            ElseIf Form1.rbsleep.Checked Then
                Application.SetSuspendState(PowerState.Suspend, True, True)

            End If


            Application.Exit()

        End If








    End Sub


    Private Sub Form_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub
      



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Form1.rblogoff.Checked Then
            Shell("shutdown -l")
        ElseIf Form1.rbhibernate.Checked Then
            Shell("shutdown -h")
        ElseIf Form1.rbshutdown.Checked Then
            Shell("shutdown -s")
        ElseIf Form1.rblock.Checked Then
            LockWorkStation()
        ElseIf Form1.rbrestart.Checked Then
            Shell("shutdown -r")
        ElseIf Form1.rbsleep.Checked Then
            'Application.SetSuspendState(PowerState.Suspend, True, True)
            ' BOOLEAN WINAPI SetSuspendState(__in  BOOLEAN Hibernate,_in  BOOLEAN ForceCritical,_in  BOOLEAN DisableWakeEvent);

            Application.SetSuspendState(PowerState.Suspend, True, True)
        End If

        Application.Exit()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Form1.Show()
        Me.Dispose()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Hide()
        NotifyIcon1.Visible = True


    End Sub

    Private Sub NotifyIcon1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NotifyIcon1.DoubleClick
        Me.Show()
        NotifyIcon1.Visible = False
    End Sub



    Private Sub RestoreToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RestoreToolStripMenuItem.Click
        Me.Show()
        NotifyIcon1.Visible = False
    End Sub

    Private Sub DoItNowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DoItNowToolStripMenuItem.Click
        If Form1.rblogoff.Checked Then
            Shell("shutdown -l")
        ElseIf Form1.rbhibernate.Checked Then
            Shell("shutdown -h")
        ElseIf Form1.rbshutdown.Checked Then
            Shell("shutdown -s")
        ElseIf Form1.rblock.Checked Then
            LockWorkStation()
        ElseIf Form1.rbrestart.Checked Then
            Shell("shutdown -r")
        ElseIf Form1.rbsleep.Checked Then
            Application.SetSuspendState(PowerState.Suspend, True, True)
        End If

        Application.Exit()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

  
End Class