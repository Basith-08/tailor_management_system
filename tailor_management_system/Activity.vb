Imports System.Data.SQLite
Imports System.IO
Imports System.Drawing

Public Class ActivityLogger

    ' =========================================================
    '  EVENT FORM
    ' =========================================================

    Private Sub ActivityLogger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Saat form dibuka, coba load data log
        LoadActivityLog()
        SetupDataGridActivityLog()
        ' MessageBox.Show("CurrentUser di Dashboard: " & AppSession.CurrentUser)
    End Sub

    Private Sub ButtonDashboard_Click(sender As Object, e As EventArgs) Handles ButtonDashboard.Click
        Dim frm As New Dashboard()
        frm.Show()
        Me.Hide()
    End Sub

    ' =========================================================
    '  LOAD DATA KE DATAGRID
    ' =========================================================

    Public Sub LoadActivityLog()
        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String = "
                    SELECT 
                        log_id AS id,
                        timestamp,
                        username,
                        action,
                        description
                    FROM activity_log
                    ORDER BY timestamp DESC;
                "

                Using da As New SQLiteDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DataGridActivityLog.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat activity log: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetupDataGridActivityLog()
        With DataGridActivityLog
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .RowHeadersVisible = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
        End With

        ' Atur header dan visibility kolom
        If DataGridActivityLog.Columns.Contains("id") Then
            DataGridActivityLog.Columns("id").HeaderText = "ID"
            DataGridActivityLog.Columns("id").Visible = False   ' biasanya ID tidak perlu ditampilkan
        End If

        If DataGridActivityLog.Columns.Contains("timestamp") Then
            DataGridActivityLog.Columns("timestamp").HeaderText = "Waktu"
            DataGridActivityLog.Columns("timestamp").FillWeight = 25
        End If

        If DataGridActivityLog.Columns.Contains("username") Then
            DataGridActivityLog.Columns("username").HeaderText = "Pengguna"
            DataGridActivityLog.Columns("username").FillWeight = 20
        End If

        If DataGridActivityLog.Columns.Contains("action") Then
            DataGridActivityLog.Columns("action").HeaderText = "Aksi"
            DataGridActivityLog.Columns("action").FillWeight = 20
        End If

        If DataGridActivityLog.Columns.Contains("description") Then
            DataGridActivityLog.Columns("description").HeaderText = "Keterangan"
            DataGridActivityLog.Columns("description").FillWeight = 35
        End If
    End Sub

    ' Klik baris untuk lihat detail (opsional)
    Private Sub DataGridActivityLog_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridActivityLog.CellContentClick
        If e.RowIndex < 0 OrElse DataGridActivityLog.Rows.Count = 0 Then Exit Sub

        Dim row = DataGridActivityLog.Rows(e.RowIndex)

        Dim waktu As String = If(row.Cells("timestamp").Value, "").ToString()
        Dim user As String = If(row.Cells("username").Value, "").ToString()
        Dim aksi As String = If(row.Cells("action").Value, "").ToString()
        Dim keterangan As String = If(row.Cells("description").Value, "").ToString()

        Dim info As String =
            "Waktu      : " & waktu & Environment.NewLine &
            "Pengguna   : " & user & Environment.NewLine &
            "Aksi       : " & aksi & Environment.NewLine &
            "Keterangan : " & keterangan

        MessageBox.Show(info, "Detail Log", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' =========================================================
    '  LOGGER STATIC (BISA DIPANGGIL DARI FORM LAIN)
    ' =========================================================

    Public Shared Sub Log(username As String, action As String, description As String)
        WriteToDatabase(username, action, description)
        WriteToCSV(username, action, description)

        ' Kalau form ActivityLogger sedang terbuka, auto-refresh datanya
        For Each f As Form In Application.OpenForms
            If TypeOf f Is ActivityLogger Then
                DirectCast(f, ActivityLogger).LoadActivityLog()
                Exit For
            End If
        Next
    End Sub

    Private Shared Sub WriteToDatabase(username As String, action As String, description As String)
        Using conn = DatabaseHelper.GetConnection()
            conn.Open()

            Dim sql As String = "
                INSERT INTO activity_log (username, action, description, timestamp)
                VALUES (@u, @a, @d, @t);
            "

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@u", username)
                cmd.Parameters.AddWithValue("@a", action)
                cmd.Parameters.AddWithValue("@d", description)
                cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Shared Sub WriteToCSV(username As String, action As String, description As String)
        Dim logFolderPath As String = "logs"
        Dim logFilePath As String = Path.Combine(logFolderPath, "activity_log.csv")

        ' Pastikan folder ada
        If Not Directory.Exists(logFolderPath) Then
            Directory.CreateDirectory(logFolderPath)
        End If

        ' Kalau file belum ada, tulis header dulu
        If Not File.Exists(logFilePath) Then
            File.WriteAllText(logFilePath, "Timestamp,Username,Action,Description" & Environment.NewLine)
        End If

        ' Tambah baris baru
        Dim line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{username},{action},{description}"
        File.AppendAllText(logFilePath, line & Environment.NewLine)
    End Sub

End Class
