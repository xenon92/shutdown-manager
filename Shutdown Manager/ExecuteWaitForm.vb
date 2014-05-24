

Public Class ExecuteWaitForm

    Declare Function LockWorkStation Lib "user32.dll" () As Long


    Private Sub exitPictureBoxClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exitPictureBox.Click
        Application.Exit()
    End Sub

    Private Sub executeWaitFormLoad(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NotifyIcon1.Visible = False
        ToolTip1.SetToolTip(buttonDoItNow, "Perform the operation now!")
        ToolTip1.SetToolTip(exitPictureBox, "Cancel timer and Exit")
        ToolTip1.SetToolTip(buttonBack, "Go to main window")
        ToolTip1.SetToolTip(ProgressBar1, "Progress")
        ToolTip1.SetToolTip(buttonMinimizeToTray, "Minimize to system tray")


        If SelectionForm.radioButtonHibernate.Checked Then
            Label1.Text = "Hibernating in"

        ElseIf SelectionForm.radioButtonShutdown.Checked Then
            Label1.Text = "Shutting down in"

        ElseIf SelectionForm.radioButtonLock.Checked Then
            Label1.Text = "Locking in"

        ElseIf SelectionForm.radioButtonLogoff.Checked Then
            Label1.Text = "Logging off in"

        ElseIf SelectionForm.radioButtonRestart.Checked Then
            Label1.Text = "Restarting in"
        ElseIf SelectionForm.radioButtonSleep.Checked Then
            Label1.Text = "Sleeping in"

        End If



        ProgressBar1.Maximum = (SelectionForm.NumericUpDown1.Value * 60 * 60) + (SelectionForm.NumericUpDown2.Value * 60)



        Timer1.Start()

        Label2.Text = (SelectionForm.NumericUpDown1.Value * 60) + (SelectionForm.NumericUpDown2.Value) + 1


    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        If ProgressBar1.Value Mod 60 = 0 Then
            Label2.Text = Val(Label2.Text) - 1
        End If


        ProgressBar1.Increment(1)


        If ProgressBar1.Value = ProgressBar1.Maximum Then
            Timer1.Stop()

            If SelectionForm.radioButtonLogoff.Checked Then
                Shell("shutdown -l")
            ElseIf SelectionForm.radioButtonHibernate.Checked Then
                Shell("shutdown -h")
            ElseIf SelectionForm.radioButtonShutdown.Checked Then
                Shell("shutdown -s")
            ElseIf SelectionForm.radioButtonLock.Checked Then
                LockWorkStation()
            ElseIf SelectionForm.radioButtonRestart.Checked Then
                Shell("shutdown -r")
            ElseIf SelectionForm.radioButtonSleep.Checked Then
                Application.SetSuspendState(PowerState.Suspend, True, True)

            End If


            Application.Exit()

        End If

    End Sub


    Private Sub executeWaitFormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub


    Private Sub buttonDoItNowClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles buttonDoItNow.Click
        If SelectionForm.radioButtonLogoff.Checked Then
            Shell("shutdown -l")
        ElseIf SelectionForm.radioButtonHibernate.Checked Then
            Shell("shutdown -h")
        ElseIf SelectionForm.radioButtonShutdown.Checked Then
            Shell("shutdown -s")
        ElseIf SelectionForm.radioButtonLock.Checked Then
            LockWorkStation()
        ElseIf SelectionForm.radioButtonRestart.Checked Then
            Shell("shutdown -r")
        ElseIf SelectionForm.radioButtonSleep.Checked Then
            'Application.SetSuspendState(PowerState.Suspend, True, True)
            ' BOOLEAN WINAPI SetSuspendState(__in  BOOLEAN Hibernate,_in  BOOLEAN ForceCritical,_in  BOOLEAN DisableWakeEvent);

            Application.SetSuspendState(PowerState.Suspend, True, True)
        End If

        Application.Exit()

    End Sub

    Private Sub buttonBackClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles buttonBack.Click
        SelectionForm.Show()
        Me.Dispose()
    End Sub

    Private Sub buttonMinimizeToTrayClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles buttonMinimizeToTray.Click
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
        If SelectionForm.radioButtonLogoff.Checked Then
            Shell("shutdown -l")
        ElseIf SelectionForm.radioButtonHibernate.Checked Then
            Shell("shutdown -h")
        ElseIf SelectionForm.radioButtonShutdown.Checked Then
            Shell("shutdown -s")
        ElseIf SelectionForm.radioButtonLock.Checked Then
            LockWorkStation()
        ElseIf SelectionForm.radioButtonRestart.Checked Then
            Shell("shutdown -r")
        ElseIf SelectionForm.radioButtonSleep.Checked Then
            Application.SetSuspendState(PowerState.Suspend, True, True)
        End If

        Application.Exit()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub


End Class