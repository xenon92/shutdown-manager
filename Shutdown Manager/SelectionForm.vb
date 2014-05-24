Public Class SelectionForm

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Application.Exit()
    End Sub


    Private Sub PictureBox1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click
        If NumericUpDown1.Value = 0 And NumericUpDown2.Value = 0 Then
            MsgBox("Choose Minimum time as 1 Minute")

        Else

            ExecuteWaitForm.Show()
            Me.Hide()

        End If
    End Sub


    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ToolTip1.SetToolTip(rbhibernate, "Hibernate The System")
        ToolTip1.SetToolTip(rbrestart, "Restart The System")
        ToolTip1.SetToolTip(rblock, "Switch User\Lock The System")
        ToolTip1.SetToolTip(rblogoff, "Log Off")
        ToolTip1.SetToolTip(rbshutdown, "Shutdown The System")
        ToolTip1.SetToolTip(PictureBox1, "Okay")
        ToolTip1.SetToolTip(PictureBox2, "Exit")
    End Sub


End Class
