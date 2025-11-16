<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainPage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainPage))
        CreateDB = New Button()
        CreateTableUsers = New Button()
        CreateTablePesananJahit = New Button()
        CreateTableActivityLog = New Button()
        Form = New TabControl()
        FormLogin = New TabPage()
        Panel1 = New Panel()
        LabelPassword = New Label()
        LabelUsername = New Label()
        TextBoxPassword = New MaskedTextBox()
        ButtonLogin = New Button()
        TextBoxUsername = New TextBox()
        Label1 = New Label()
        FormDatabase = New TabPage()
        CreateAccount = New Button()
        Form.SuspendLayout()
        FormLogin.SuspendLayout()
        Panel1.SuspendLayout()
        FormDatabase.SuspendLayout()
        SuspendLayout()
        ' 
        ' CreateDB
        ' 
        CreateDB.Location = New Point(34, 49)
        CreateDB.Name = "CreateDB"
        CreateDB.Size = New Size(98, 23)
        CreateDB.TabIndex = 0
        CreateDB.Text = "Create File DB"
        CreateDB.UseVisualStyleBackColor = True
        ' 
        ' CreateTableUsers
        ' 
        CreateTableUsers.Location = New Point(152, 49)
        CreateTableUsers.Name = "CreateTableUsers"
        CreateTableUsers.Size = New Size(98, 23)
        CreateTableUsers.TabIndex = 1
        CreateTableUsers.Text = "Create Tabel Users"
        CreateTableUsers.UseVisualStyleBackColor = True
        ' 
        ' CreateTablePesananJahit
        ' 
        CreateTablePesananJahit.Location = New Point(271, 49)
        CreateTablePesananJahit.Name = "CreateTablePesananJahit"
        CreateTablePesananJahit.Size = New Size(153, 23)
        CreateTablePesananJahit.TabIndex = 2
        CreateTablePesananJahit.Text = "Create Table Pesanan Jahit"
        CreateTablePesananJahit.UseVisualStyleBackColor = True
        ' 
        ' CreateTableActivityLog
        ' 
        CreateTableActivityLog.Location = New Point(450, 49)
        CreateTableActivityLog.Name = "CreateTableActivityLog"
        CreateTableActivityLog.Size = New Size(155, 23)
        CreateTableActivityLog.TabIndex = 3
        CreateTableActivityLog.Text = "Create Table Activity Log"
        CreateTableActivityLog.UseVisualStyleBackColor = True
        ' 
        ' Form
        ' 
        Form.Controls.Add(FormLogin)
        Form.Controls.Add(FormDatabase)
        Form.Location = New Point(1, 1)
        Form.Name = "Form"
        Form.SelectedIndex = 0
        Form.Size = New Size(802, 448)
        Form.TabIndex = 5
        ' 
        ' FormLogin
        ' 
        FormLogin.BackgroundImage = CType(resources.GetObject("FormLogin.BackgroundImage"), Image)
        FormLogin.BackgroundImageLayout = ImageLayout.Stretch
        FormLogin.Controls.Add(Panel1)
        FormLogin.Location = New Point(4, 24)
        FormLogin.Name = "FormLogin"
        FormLogin.Padding = New Padding(3)
        FormLogin.Size = New Size(794, 420)
        FormLogin.TabIndex = 0
        FormLogin.Text = "Form Login"
        FormLogin.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.AppWorkspace
        Panel1.BorderStyle = BorderStyle.Fixed3D
        Panel1.Controls.Add(LabelPassword)
        Panel1.Controls.Add(LabelUsername)
        Panel1.Controls.Add(TextBoxPassword)
        Panel1.Controls.Add(ButtonLogin)
        Panel1.Controls.Add(TextBoxUsername)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(256, 95)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(304, 210)
        Panel1.TabIndex = 0
        ' 
        ' LabelPassword
        ' 
        LabelPassword.AutoSize = True
        LabelPassword.Font = New Font("Segoe UI", 12F)
        LabelPassword.Location = New Point(19, 93)
        LabelPassword.Name = "LabelPassword"
        LabelPassword.Size = New Size(76, 21)
        LabelPassword.TabIndex = 6
        LabelPassword.Text = "Password"
        ' 
        ' LabelUsername
        ' 
        LabelUsername.AutoSize = True
        LabelUsername.Font = New Font("Segoe UI", 12F)
        LabelUsername.Location = New Point(19, 55)
        LabelUsername.Name = "LabelUsername"
        LabelUsername.Size = New Size(81, 21)
        LabelUsername.TabIndex = 5
        LabelUsername.Text = "Username"
        ' 
        ' TextBoxPassword
        ' 
        TextBoxPassword.Location = New Point(116, 93)
        TextBoxPassword.Name = "TextBoxPassword"
        TextBoxPassword.Size = New Size(149, 23)
        TextBoxPassword.TabIndex = 4
        ' 
        ' ButtonLogin
        ' 
        ButtonLogin.Font = New Font("Segoe UI", 12F)
        ButtonLogin.Location = New Point(116, 145)
        ButtonLogin.Name = "ButtonLogin"
        ButtonLogin.Size = New Size(63, 32)
        ButtonLogin.TabIndex = 3
        ButtonLogin.Text = "Login"
        ButtonLogin.UseVisualStyleBackColor = True
        ' 
        ' TextBoxUsername
        ' 
        TextBoxUsername.Location = New Point(116, 55)
        TextBoxUsername.Name = "TextBoxUsername"
        TextBoxUsername.Size = New Size(149, 23)
        TextBoxUsername.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label1.Location = New Point(116, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(63, 25)
        Label1.TabIndex = 0
        Label1.Text = "Login"
        ' 
        ' FormDatabase
        ' 
        FormDatabase.Controls.Add(CreateAccount)
        FormDatabase.Controls.Add(CreateDB)
        FormDatabase.Controls.Add(CreateTablePesananJahit)
        FormDatabase.Controls.Add(CreateTableActivityLog)
        FormDatabase.Controls.Add(CreateTableUsers)
        FormDatabase.Location = New Point(4, 24)
        FormDatabase.Name = "FormDatabase"
        FormDatabase.Padding = New Padding(3)
        FormDatabase.Size = New Size(794, 420)
        FormDatabase.TabIndex = 1
        FormDatabase.Text = "Form Database"
        FormDatabase.UseVisualStyleBackColor = True
        ' 
        ' CreateAccount
        ' 
        CreateAccount.Location = New Point(34, 100)
        CreateAccount.Name = "CreateAccount"
        CreateAccount.Size = New Size(98, 23)
        CreateAccount.TabIndex = 4
        CreateAccount.Text = "Create Account"
        CreateAccount.UseVisualStyleBackColor = True
        ' 
        ' MainPage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Form)
        Name = "MainPage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MainPage"
        Form.ResumeLayout(False)
        FormLogin.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        FormDatabase.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents CreateDB As Button
    Friend WithEvents CreateTableUsers As Button
    Friend WithEvents CreateTablePesananJahit As Button
    Friend WithEvents CreateTableActivityLog As Button
    Friend WithEvents Form As TabControl
    Friend WithEvents FormDatabase As TabPage
    Friend WithEvents FormLogin As TabPage
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBoxUsername As TextBox
    Friend WithEvents ButtonLogin As Button
    Friend WithEvents TextBoxPassword As MaskedTextBox
    Friend WithEvents LabelPassword As Label
    Friend WithEvents LabelUsername As Label
    Friend WithEvents CreateAccount As Button
End Class
