Public Class Form1



    Private Sub DateStringToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles DateStringToolStripMenuItem1.Click
        Label1.Text = DateString
        Timer1.Stop()
    End Sub

    Private Sub MonthdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MonthdateToolStripMenuItem.Click

        Label1.Text = MonthName(Month(Date.Now))
        Timer1.Stop()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Stop()



    End Sub

    Private Sub YeardateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles YeardateToolStripMenuItem.Click
        Label1.Text = (Year(Date.Now))
        Timer1.Stop()


    End Sub

    Private Sub WeekdaydateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WeekdaydateToolStripMenuItem.Click
        Label1.Text = WeekdayName(Weekday(Date.Now))
        Timer1.Stop()
    End Sub

    Private Sub TimeStringToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TimeStringToolStripMenuItem.Click
         
        Label1.Text = TimeString
        Timer1.Start()


    End Sub

    Private Sub DateStringToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DateStringToolStripMenuItem.Click
        Label1.Text = Hour(Date.Now)
        Timer1.Stop()
    End Sub

    Private Sub MinutedateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MinutedateToolStripMenuItem.Click
        Label1.Text = Minute(Date.Now)
        Timer1.Stop()
    End Sub

    Private Sub SeconddateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SeconddateToolStripMenuItem.Click
        Label1.Text = Second(Date.Now)
        Timer1.Stop()
    End Sub

    Private Sub NowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NowToolStripMenuItem.Click
        Label1.Text = DateTime.Now
        Timer1.Stop()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Text = TimeString

    End Sub
End Class
