Public Class SelectionForm

    Private Sub exitPictureBoxClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exitPictureBox.Click
        Application.Exit()
    End Sub


    Private Sub acceptPictureBoxClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles acceptPictureBox.Click
        If NumericUpDown1.Value = 0 And NumericUpDown2.Value = 0 Then
            MsgBox("Choose minimum time as 1 minute")

        Else

            ExecuteWaitForm.Show()
            Me.Hide()

        End If
    End Sub


    Private Sub selectionFormLoad(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ToolTip1.SetToolTip(radioButtonHibernate, "Hibernate system")
        ToolTip1.SetToolTip(radioButtonRestart, "Restart system")
        ToolTip1.SetToolTip(radioButtonLock, "Switch user\Lock system")
        ToolTip1.SetToolTip(radioButtonLogoff, "Log off")
        ToolTip1.SetToolTip(radioButtonShutdown, "Shutdown system")
        ToolTip1.SetToolTip(acceptPictureBox, "Accept")
        ToolTip1.SetToolTip(exitPictureBox, "Exit")
    End Sub

End Class
