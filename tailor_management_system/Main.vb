Imports System.Data.SQLite
Imports System.IO

Public Class MainPage

    ' =========================
    ' EVENT: FORM LOAD
    ' =========================
    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Sembunyikan password saat diketik
        TextBoxPassword.UseSystemPasswordChar = True
    End Sub

    ' =========================
    ' BUTTON: BUAT DATABASE
    ' =========================
    Private Sub CreateDB_Click(sender As Object, e As EventArgs) Handles CreateDB.Click
        Try
            ' Jika file sudah ada, tidak perlu membuat lagi
            If IO.File.Exists("Tailor.db") Then
                Dim fullPathExisting As String = IO.Path.GetFullPath("Tailor.db")
                MessageBox.Show("Database sudah ada di:" & vbCrLf & fullPathExisting,
                                "Info",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                Return
            End If

            ' Membuat file database
            SQLiteConnection.CreateFile("Tailor.db")

            ' Menampilkan lokasi file tersimpan
            Dim fullPath As String = IO.Path.GetFullPath("Tailor.db")
            MessageBox.Show("Database berhasil dibuat di:" & vbCrLf & fullPath,
                            "Sukses",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Gagal membuat database: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' METHOD UMUM: BUAT TABLE
    ' =========================
    Private Sub CreateTable(query As String, tableName As String)
        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Using command As New SQLiteCommand(query, conn)
                    command.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Tabel '" & tableName & "' berhasil dibuat!",
                            "Sukses",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Gagal membuat tabel '" & tableName & "': " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' BUTTON: BUAT TABLE USERS
    ' =========================
    Private Sub CreateTableUsers_Click(sender As Object, e As EventArgs) Handles CreateTableUsers.Click
        Dim sql As String =
            "CREATE TABLE IF NOT EXISTS users (
                user_id   INTEGER PRIMARY KEY AUTOINCREMENT,
                username  TEXT NOT NULL,
                password  TEXT NOT NULL
            );"

        CreateTable(sql, "users")
    End Sub

    ' =========================
    ' BUTTON: BUAT TABLE PESANAN_JAHIT
    ' =========================
    Private Sub CreateTablePesananJahit_Click(sender As Object, e As EventArgs) Handles CreateTablePesananJahit.Click
        Dim sql As String =
            "CREATE TABLE IF NOT EXISTS pesanan_jahit (
                id             INTEGER PRIMARY KEY AUTOINCREMENT,
                nama_pelanggan TEXT,
                jenis_jahitan  TEXT,
                layanan        TEXT,
                harga          INTEGER,
                tanggal_masuk  TEXT,
                tanggal_ambil  TEXT,
                catatan        TEXT,
                status         TEXT
            );"

        CreateTable(sql, "pesanan_jahit")
    End Sub

    Private Sub CreateAccount_Click(sender As Object, e As EventArgs) Handles CreateAccount.Click
        Try
            Using con As SQLiteConnection = DatabaseHelper.GetConnection()
                con.Open()

                ' Cek apakah akun dummy sudah ada
                Dim sqlCheck As String = "SELECT COUNT(*) FROM Users WHERE Username = @u;"
                Dim count As Integer

                Using cmdCheck As New SQLiteCommand(sqlCheck, con)
                    cmdCheck.Parameters.AddWithValue("@u", "dummy1")
                    count = CInt(cmdCheck.ExecuteScalar())
                End Using

                If count = 0 Then
                    ' Insert akun dummy
                    Dim sqlInsert As String = "INSERT INTO Users (Username, Password) VALUES (@u, @p);"

                    Using cmdInsert As New SQLiteCommand(sqlInsert, con)
                        cmdInsert.Parameters.AddWithValue("@u", "basith")
                        cmdInsert.Parameters.AddWithValue("@p", "12345")
                        cmdInsert.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Akun dummy berhasil dibuat." & vbCrLf &
                                    "Username: basith" & vbCrLf &
                                    "Password: 12345",
                                    "Sukses",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Akun dummy sudah ada, silakan langsung login." & vbCrLf &
                                    "Username: basith" & vbCrLf &
                                    "Password: 12345",
                                    "Info",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal membuat akun dummy: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' BUTTON: BUAT TABLE ACTIVITY_LOG
    ' =========================
    Private Sub CreateTableActivityLog_Click(sender As Object, e As EventArgs) Handles CreateTableActivityLog.Click
        Dim sql As String =
            "CREATE TABLE IF NOT EXISTS activity_log (
                log_id      INTEGER PRIMARY KEY AUTOINCREMENT,
                username    TEXT,
                action      TEXT,
                description TEXT,
                timestamp   TEXT
            );"

        CreateTable(sql, "activity_log")
    End Sub

    ' =========================
    ' BUTTON: LOGIN
    ' =========================
    Private Sub ButtonLogin_Click(sender As Object, e As EventArgs) Handles ButtonLogin.Click
        ' Validasi input
        If String.IsNullOrWhiteSpace(TextBoxUsername.Text) OrElse
           String.IsNullOrWhiteSpace(TextBoxPassword.Text) Then

            MsgBox("Data tidak boleh ada yang kosong!",
                   MsgBoxStyle.Exclamation,
                   "Peringatan")

            TextBoxUsername.Text = ""
            TextBoxPassword.Text = ""
            TextBoxUsername.Focus()
            Exit Sub
        End If

        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String =
                    "SELECT COUNT(*) 
                     FROM users 
                     WHERE username = @username AND password = @password"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", TextBoxUsername.Text)
                    cmd.Parameters.AddWithValue("@password", TextBoxPassword.Text)

                    Dim jumlah As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If jumlah > 0 Then
                        MsgBox("Login berhasil",
                               MsgBoxStyle.Information,
                               "Sukses")

                        AppSession.CurrentUser = TextBoxUsername.Text

                        ' TODO: kalau mau log aktivitas login:
                        ActivityLogger.Log(AppSession.CurrentUser, "LOGIN", "Pengguna login ke aplikasi")

                        ' KIRIM USERNAME KE DASHBOARD DI SINI
                        Dim frm As New Dashboard()
                        frm.Show()
                        Me.Hide()
                    Else
                        MsgBox("Username atau password tidak sesuai",
                               MsgBoxStyle.Critical,
                               "Gagal")

                        TextBoxPassword.Text = ""
                        TextBoxPassword.Focus()
                    End If
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat login: " & ex.Message,
                   MsgBoxStyle.Critical,
                   "Error")
        End Try
    End Sub

End Class
