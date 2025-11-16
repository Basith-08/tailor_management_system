<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ActivityLogger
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ActivityLogger))
        Panel3 = New Panel()
        Panel4 = New Panel()
        ButtonDashboard = New Button()
        Label2 = New Label()
        DataGridActivityLog = New DataGridView()
        Panel3.SuspendLayout()
        CType(DataGridActivityLog, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel3
        ' 
        Panel3.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Panel3.BackColor = SystemColors.Info
        Panel3.BackgroundImageLayout = ImageLayout.None
        Panel3.Controls.Add(Panel4)
        Panel3.Controls.Add(ButtonDashboard)
        Panel3.Controls.Add(Label2)
        Panel3.Location = New Point(2, 2)
        Panel3.Margin = New Padding(3, 2, 3, 2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(798, 52)
        Panel3.TabIndex = 4
        ' 
        ' Panel4
        ' 
        Panel4.BackgroundImage = CType(resources.GetObject("Panel4.BackgroundImage"), Image)
        Panel4.BackgroundImageLayout = ImageLayout.Stretch
        Panel4.Location = New Point(3, 2)
        Panel4.Margin = New Padding(3, 2, 3, 2)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(46, 48)
        Panel4.TabIndex = 4
        ' 
        ' ButtonDashboard
        ' 
        ButtonDashboard.Font = New Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonDashboard.Location = New Point(707, 2)
        ButtonDashboard.Margin = New Padding(3, 2, 3, 2)
        ButtonDashboard.Name = "ButtonDashboard"
        ButtonDashboard.Size = New Size(88, 48)
        ButtonDashboard.TabIndex = 3
        ButtonDashboard.Text = "Dashboard"
        ButtonDashboard.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Pixel)
        Label2.Location = New Point(213, 7)
        Label2.Name = "Label2"
        Label2.Size = New Size(351, 38)
        Label2.TabIndex = 1
        Label2.Text = "Tailor Management System"
        ' 
        ' DataGridActivityLog
        ' 
        DataGridActivityLog.AllowUserToAddRows = False
        DataGridActivityLog.AllowUserToDeleteRows = False
        DataGridActivityLog.AllowUserToOrderColumns = True
        DataGridActivityLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridActivityLog.Location = New Point(5, 57)
        DataGridActivityLog.Name = "DataGridActivityLog"
        DataGridActivityLog.ReadOnly = True
        DataGridActivityLog.Size = New Size(792, 391)
        DataGridActivityLog.TabIndex = 5
        ' 
        ' ActivityLogger
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridActivityLog)
        Controls.Add(Panel3)
        Name = "ActivityLogger"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Activity"
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(DataGridActivityLog, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents ButtonDashboard As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents DataGridActivityLog As DataGridView
End Class
