<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Label1 = New Label()
        ActivityLog = New Button()
        Panel1 = New Panel()
        Panel2 = New Panel()
        SplitContainer1 = New SplitContainer()
        ButtonHapusPesanan = New Button()
        ButtonEditPesanan = New Button()
        ButtonTambahPesanan = New Button()
        ButtonCariPesanan = New Button()
        FieldCariPesanan = New TextBox()
        DataGridViewLisPesanan = New DataGridView()
        ButtonUpdateStatusPesanan = New Button()
        Panel1.SuspendLayout()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        CType(DataGridViewLisPesanan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Pixel)
        Label1.Location = New Point(213, 8)
        Label1.Name = "Label1"
        Label1.Size = New Size(351, 38)
        Label1.TabIndex = 0
        Label1.Text = "Tailor Management System"
        ' 
        ' ActivityLog
        ' 
        ActivityLog.Font = New Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel)
        ActivityLog.Location = New Point(707, 2)
        ActivityLog.Margin = New Padding(3, 2, 3, 2)
        ActivityLog.Name = "ActivityLog"
        ActivityLog.Size = New Size(88, 48)
        ActivityLog.TabIndex = 2
        ActivityLog.Text = "Activity " & vbCrLf & "Log"
        ActivityLog.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Panel1.BackColor = SystemColors.Info
        Panel1.BackgroundImageLayout = ImageLayout.None
        Panel1.Controls.Add(ActivityLog)
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(1, 1)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(798, 52)
        Panel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.BackgroundImage = CType(resources.GetObject("Panel2.BackgroundImage"), Image)
        Panel2.BackgroundImageLayout = ImageLayout.Stretch
        Panel2.Location = New Point(3, 4)
        Panel2.Margin = New Padding(3, 2, 3, 2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(46, 48)
        Panel2.TabIndex = 1
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Location = New Point(4, 56)
        SplitContainer1.Name = "SplitContainer1"
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.BackColor = SystemColors.Info
        SplitContainer1.Panel1.Controls.Add(ButtonUpdateStatusPesanan)
        SplitContainer1.Panel1.Controls.Add(ButtonHapusPesanan)
        SplitContainer1.Panel1.Controls.Add(ButtonEditPesanan)
        SplitContainer1.Panel1.Controls.Add(ButtonTambahPesanan)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.BackColor = SystemColors.Info
        SplitContainer1.Panel2.Controls.Add(ButtonCariPesanan)
        SplitContainer1.Panel2.Controls.Add(FieldCariPesanan)
        SplitContainer1.Panel2.Controls.Add(DataGridViewLisPesanan)
        SplitContainer1.Size = New Size(795, 396)
        SplitContainer1.SplitterDistance = 153
        SplitContainer1.TabIndex = 1
        ' 
        ' ButtonHapusPesanan
        ' 
        ButtonHapusPesanan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonHapusPesanan.Location = New Point(8, 117)
        ButtonHapusPesanan.Name = "ButtonHapusPesanan"
        ButtonHapusPesanan.Size = New Size(138, 33)
        ButtonHapusPesanan.TabIndex = 3
        ButtonHapusPesanan.Text = "Hapus Pesanan"
        ButtonHapusPesanan.UseVisualStyleBackColor = True
        ' 
        ' ButtonEditPesanan
        ' 
        ButtonEditPesanan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonEditPesanan.Location = New Point(8, 63)
        ButtonEditPesanan.Name = "ButtonEditPesanan"
        ButtonEditPesanan.Size = New Size(138, 33)
        ButtonEditPesanan.TabIndex = 2
        ButtonEditPesanan.Text = "Edit Pesanan"
        ButtonEditPesanan.UseVisualStyleBackColor = True
        ' 
        ' ButtonTambahPesanan
        ' 
        ButtonTambahPesanan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonTambahPesanan.Location = New Point(8, 12)
        ButtonTambahPesanan.Name = "ButtonTambahPesanan"
        ButtonTambahPesanan.Size = New Size(138, 33)
        ButtonTambahPesanan.TabIndex = 1
        ButtonTambahPesanan.Text = "Tambah Pesanan"
        ButtonTambahPesanan.UseVisualStyleBackColor = True
        ' 
        ' ButtonCariPesanan
        ' 
        ButtonCariPesanan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonCariPesanan.Location = New Point(514, 3)
        ButtonCariPesanan.Name = "ButtonCariPesanan"
        ButtonCariPesanan.Size = New Size(112, 34)
        ButtonCariPesanan.TabIndex = 2
        ButtonCariPesanan.Text = "Cari Pesanan"
        ButtonCariPesanan.UseVisualStyleBackColor = True
        ' 
        ' FieldCariPesanan
        ' 
        FieldCariPesanan.Location = New Point(3, 3)
        FieldCariPesanan.Multiline = True
        FieldCariPesanan.Name = "FieldCariPesanan"
        FieldCariPesanan.Size = New Size(450, 34)
        FieldCariPesanan.TabIndex = 1
        ' 
        ' DataGridViewLisPesanan
        ' 
        DataGridViewLisPesanan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewLisPesanan.Location = New Point(3, 41)
        DataGridViewLisPesanan.Name = "DataGridViewLisPesanan"
        DataGridViewLisPesanan.Size = New Size(632, 352)
        DataGridViewLisPesanan.TabIndex = 0
        ' 
        ' ButtonUpdateStatusPesanan
        ' 
        ButtonUpdateStatusPesanan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel)
        ButtonUpdateStatusPesanan.Location = New Point(8, 167)
        ButtonUpdateStatusPesanan.Name = "ButtonUpdateStatusPesanan"
        ButtonUpdateStatusPesanan.Size = New Size(138, 33)
        ButtonUpdateStatusPesanan.TabIndex = 4
        ButtonUpdateStatusPesanan.Text = "Update Status Pesanan"
        ButtonUpdateStatusPesanan.UseVisualStyleBackColor = True
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(799, 450)
        Controls.Add(SplitContainer1)
        Controls.Add(Panel1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel2.ResumeLayout(False)
        SplitContainer1.Panel2.PerformLayout()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        CType(DataGridViewLisPesanan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ActivityLog As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents DataGridViewLisPesanan As DataGridView
    Friend WithEvents ButtonTambahPesanan As Button
    Friend WithEvents FieldCariPesanan As TextBox
    Friend WithEvents ButtonCariPesanan As Button
    Friend WithEvents ButtonEditPesanan As Button
    Friend WithEvents ButtonHapusPesanan As Button
    Friend WithEvents ButtonUpdateStatusPesanan As Button
End Class
