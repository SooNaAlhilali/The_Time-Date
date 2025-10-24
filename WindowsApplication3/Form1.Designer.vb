<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ClockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateStringToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.MonthdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.YeardateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.WeekdaydateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TimeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TimeStringToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateStringToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MinutedateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SeconddateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NowToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClockToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(327, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ClockToolStripMenuItem
        '
        Me.ClockToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DateToolStripMenuItem, Me.TimeToolStripMenuItem, Me.NowToolStripMenuItem})
        Me.ClockToolStripMenuItem.Name = "ClockToolStripMenuItem"
        Me.ClockToolStripMenuItem.Size = New System.Drawing.Size(49, 20)
        Me.ClockToolStripMenuItem.Text = "&Clock"
        '
        'DateToolStripMenuItem
        '
        Me.DateToolStripMenuItem.BackColor = System.Drawing.Color.Tan
        Me.DateToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DateStringToolStripMenuItem1, Me.MonthdateToolStripMenuItem, Me.YeardateToolStripMenuItem, Me.WeekdaydateToolStripMenuItem})
        Me.DateToolStripMenuItem.Name = "DateToolStripMenuItem"
        Me.DateToolStripMenuItem.Size = New System.Drawing.Size(100, 22)
        Me.DateToolStripMenuItem.Text = "&Date"
        '
        'DateStringToolStripMenuItem1
        '
        Me.DateStringToolStripMenuItem1.BackColor = System.Drawing.Color.Bisque
        Me.DateStringToolStripMenuItem1.MergeAction = System.Windows.Forms.MergeAction.Insert
        Me.DateStringToolStripMenuItem1.Name = "DateStringToolStripMenuItem1"
        Me.DateStringToolStripMenuItem1.Size = New System.Drawing.Size(153, 22)
        Me.DateStringToolStripMenuItem1.Text = "&DateString"
        '
        'MonthdateToolStripMenuItem
        '
        Me.MonthdateToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.MonthdateToolStripMenuItem.Name = "MonthdateToolStripMenuItem"
        Me.MonthdateToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.MonthdateToolStripMenuItem.Text = "&Month(date)"
        '
        'YeardateToolStripMenuItem
        '
        Me.YeardateToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.YeardateToolStripMenuItem.Name = "YeardateToolStripMenuItem"
        Me.YeardateToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.YeardateToolStripMenuItem.Text = "&Year(date)"
        '
        'WeekdaydateToolStripMenuItem
        '
        Me.WeekdaydateToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.WeekdaydateToolStripMenuItem.Name = "WeekdaydateToolStripMenuItem"
        Me.WeekdaydateToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.WeekdaydateToolStripMenuItem.Text = "&Weekday(date)"
        '
        'TimeToolStripMenuItem
        '
        Me.TimeToolStripMenuItem.BackColor = System.Drawing.Color.Tan
        Me.TimeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TimeStringToolStripMenuItem, Me.DateStringToolStripMenuItem, Me.MinutedateToolStripMenuItem, Me.SeconddateToolStripMenuItem})
        Me.TimeToolStripMenuItem.Name = "TimeToolStripMenuItem"
        Me.TimeToolStripMenuItem.Size = New System.Drawing.Size(100, 22)
        Me.TimeToolStripMenuItem.Text = "&Time"
        '
        'TimeStringToolStripMenuItem
        '
        Me.TimeStringToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.TimeStringToolStripMenuItem.Name = "TimeStringToolStripMenuItem"
        Me.TimeStringToolStripMenuItem.Size = New System.Drawing.Size(144, 22)
        Me.TimeStringToolStripMenuItem.Text = "&TimeString"
        '
        'DateStringToolStripMenuItem
        '
        Me.DateStringToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.DateStringToolStripMenuItem.Name = "DateStringToolStripMenuItem"
        Me.DateStringToolStripMenuItem.Size = New System.Drawing.Size(144, 22)
        Me.DateStringToolStripMenuItem.Text = "&Hour(date)"
        '
        'MinutedateToolStripMenuItem
        '
        Me.MinutedateToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.MinutedateToolStripMenuItem.Name = "MinutedateToolStripMenuItem"
        Me.MinutedateToolStripMenuItem.Size = New System.Drawing.Size(144, 22)
        Me.MinutedateToolStripMenuItem.Text = "&Minute(date)"
        '
        'SeconddateToolStripMenuItem
        '
        Me.SeconddateToolStripMenuItem.BackColor = System.Drawing.Color.Bisque
        Me.SeconddateToolStripMenuItem.Name = "SeconddateToolStripMenuItem"
        Me.SeconddateToolStripMenuItem.Size = New System.Drawing.Size(144, 22)
        Me.SeconddateToolStripMenuItem.Text = "&Second(date)"
        '
        'NowToolStripMenuItem
        '
        Me.NowToolStripMenuItem.BackColor = System.Drawing.Color.Tan
        Me.NowToolStripMenuItem.Name = "NowToolStripMenuItem"
        Me.NowToolStripMenuItem.Size = New System.Drawing.Size(100, 22)
        Me.NowToolStripMenuItem.Text = "Now"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Bisque
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Traditional Arabic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(22, 196)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(293, 72)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Label1"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.BurlyWood
        Me.ClientSize = New System.Drawing.Size(327, 321)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "The-Time&Date"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ClockToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DateStringToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents MonthdateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents YeardateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WeekdaydateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TimeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TimeStringToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DateStringToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MinutedateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SeconddateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
End Class
