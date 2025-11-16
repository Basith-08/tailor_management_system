Imports System.Data
Imports System.Data.SQLite

Public Class Dashboard

    ' =========================
    ' EVENT: FORM LOAD
    ' =========================
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDataPesanan()
        ' Contoh kalau kamu punya label nama user:
        '  MessageBox.Show("CurrentUser di Dashboard: " & AppSession.CurrentUser)
    End Sub

    ' =========================
    ' MENU/BUTTON: ACTIVITY LOG
    ' =========================
    Private Sub ActivityLog_Click(sender As Object, e As EventArgs) Handles ActivityLog.Click
        ' Saran: ActivityLogger = class helper, bukan Form.
        ' Jadi buat form baru: ActivityLogForm, lalu pakai ini:
        Dim frm As New ActivityLogger
        frm.Show()
        Me.Hide()
    End Sub

    ' =========================
    ' DATA GRID: LIST PESANAN
    ' =========================
    Private Sub DataGridViewLisPesanan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewLisPesanan.CellContentClick
        ' Dipakai kalau ada tombol di dalam kolom DataGridView
    End Sub

    ' =========================
    ' PENCARIAN PESANAN
    ' =========================
    Private Sub FieldCariPesanan_TextChanged(sender As Object, e As EventArgs) Handles FieldCariPesanan.TextChanged
        LoadDataPesanan(FieldCariPesanan.Text)
    End Sub

    Private Sub ButtonCariPesanan_Click(sender As Object, e As EventArgs) Handles ButtonCariPesanan.Click
        LoadDataPesanan(FieldCariPesanan.Text)
    End Sub

    ' =========================
    ' BUTTON: TAMBAH PESANAN
    ' =========================
    Private Sub ButtonTambahPesanan_Click(sender As Object, e As EventArgs) Handles ButtonTambahPesanan.Click
        Dim nama As String = InputBox("Nama pelanggan:", "Tambah Pesanan")
        If String.IsNullOrWhiteSpace(nama) Then Exit Sub

        Dim jenisJahitan As String = InputBox("Jenis jahitan:", "Tambah Pesanan")
        If String.IsNullOrWhiteSpace(jenisJahitan) Then Exit Sub

        Dim layanan As String = InputBox("Layanan (mis: Reguler/Express):", "Tambah Pesanan")
        If String.IsNullOrWhiteSpace(layanan) Then Exit Sub

        Dim hargaStr As String = InputBox("Harga (angka):", "Tambah Pesanan")
        Dim harga As Integer
        If Not Integer.TryParse(hargaStr, harga) Then
            MessageBox.Show("Harga harus berupa angka.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim tglMasuk As String = InputBox("Tanggal masuk (YYYY-MM-DD):", "Tambah Pesanan", Date.Today.ToString("yyyy-MM-dd"))
        If String.IsNullOrWhiteSpace(tglMasuk) Then Exit Sub

        Dim tglAmbil As String = InputBox("Tanggal ambil (YYYY-MM-DD):", "Tambah Pesanan")
        If String.IsNullOrWhiteSpace(tglAmbil) Then Exit Sub

        Dim catatan As String = InputBox("Catatan:", "Tambah Pesanan")

        Dim status As String = InputBox("Status (Pending/Proses/Selesai):", "Tambah Pesanan", "Pending")
        If String.IsNullOrWhiteSpace(status) Then Exit Sub

        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String =
                    "INSERT INTO pesanan_jahit " &
                    "(nama_pelanggan, jenis_jahitan, layanan, harga, tanggal_masuk, tanggal_ambil, catatan, status) " &
                    "VALUES " &
                    "(@nama, @jenis, @layanan, @harga, @tglMasuk, @tglAmbil, @catatan, @status);"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nama", nama)
                    cmd.Parameters.AddWithValue("@jenis", jenisJahitan)
                    cmd.Parameters.AddWithValue("@layanan", layanan)
                    cmd.Parameters.AddWithValue("@harga", harga)
                    cmd.Parameters.AddWithValue("@tglMasuk", tglMasuk)
                    cmd.Parameters.AddWithValue("@tglAmbil", tglAmbil)
                    cmd.Parameters.AddWithValue("@catatan", catatan)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ActivityLogger.Log(
                If(String.IsNullOrEmpty(AppSession.CurrentUser), "UNKNOWN", AppSession.CurrentUser),
                "CREATE_ORDER",
                $"Menambah pesanan untuk {nama}"
            )

            LoadDataPesanan()

        Catch ex As Exception
            MessageBox.Show("Gagal menambah pesanan: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' BUTTON: EDIT PESANAN
    ' =========================
    Private Sub ButtonEditPesanan_Click(sender As Object, e As EventArgs) Handles ButtonEditPesanan.Click
        If DataGridViewLisPesanan.CurrentRow Is Nothing Then
            MessageBox.Show("Silakan pilih pesanan yang ingin diedit.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim row As DataGridViewRow = DataGridViewLisPesanan.CurrentRow
        Dim id As Integer = CInt(row.Cells("id").Value)

        Dim namaLama As String = row.Cells("nama_pelanggan").Value.ToString()
        Dim jenisLama As String = row.Cells("jenis_jahitan").Value.ToString()
        Dim layananLama As String = row.Cells("layanan").Value.ToString()
        Dim hargaLama As Integer = CInt(row.Cells("harga").Value)
        Dim tglMasukLama As String = row.Cells("tanggal_masuk").Value.ToString()
        Dim tglAmbilLama As String = row.Cells("tanggal_ambil").Value.ToString()
        Dim catatanLama As String = row.Cells("catatan").Value.ToString()
        Dim statusLama As String = row.Cells("status").Value.ToString()

        Dim namaBaru As String = InputBox("Nama pelanggan:", "Edit Pesanan", namaLama)
        If String.IsNullOrWhiteSpace(namaBaru) Then Exit Sub

        Dim jenisBaru As String = InputBox("Jenis jahitan:", "Edit Pesanan", jenisLama)
        If String.IsNullOrWhiteSpace(jenisBaru) Then Exit Sub

        Dim layananBaru As String = InputBox("Layanan:", "Edit Pesanan", layananLama)
        If String.IsNullOrWhiteSpace(layananBaru) Then Exit Sub

        Dim hargaStr As String = InputBox("Harga (angka):", "Edit Pesanan", hargaLama.ToString())
        Dim hargaBaru As Integer
        If Not Integer.TryParse(hargaStr, hargaBaru) Then
            MessageBox.Show("Harga harus berupa angka.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim tglMasukBaru As String = InputBox("Tanggal masuk (YYYY-MM-DD):", "Edit Pesanan", tglMasukLama)
        If String.IsNullOrWhiteSpace(tglMasukBaru) Then Exit Sub

        Dim tglAmbilBaru As String = InputBox("Tanggal ambil (YYYY-MM-DD):", "Edit Pesanan", tglAmbilLama)
        If String.IsNullOrWhiteSpace(tglAmbilBaru) Then Exit Sub

        Dim catatanBaru As String = InputBox("Catatan:", "Edit Pesanan", catatanLama)

        Dim statusBaru As String = InputBox("Status (Pending/Proses/Selesai):", "Edit Pesanan", statusLama)
        If String.IsNullOrWhiteSpace(statusBaru) Then Exit Sub

        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String =
                    "UPDATE pesanan_jahit SET " &
                    "nama_pelanggan = @nama, " &
                    "jenis_jahitan  = @jenis, " &
                    "layanan        = @layanan, " &
                    "harga          = @harga, " &
                    "tanggal_masuk  = @tglMasuk, " &
                    "tanggal_ambil  = @tglAmbil, " &
                    "catatan        = @catatan, " &
                    "status         = @status " &
                    "WHERE id       = @id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nama", namaBaru)
                    cmd.Parameters.AddWithValue("@jenis", jenisBaru)
                    cmd.Parameters.AddWithValue("@layanan", layananBaru)
                    cmd.Parameters.AddWithValue("@harga", hargaBaru)
                    cmd.Parameters.AddWithValue("@tglMasuk", tglMasukBaru)
                    cmd.Parameters.AddWithValue("@tglAmbil", tglAmbilBaru)
                    cmd.Parameters.AddWithValue("@catatan", catatanBaru)
                    cmd.Parameters.AddWithValue("@status", statusBaru)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ActivityLogger.Log(
                If(String.IsNullOrEmpty(AppSession.CurrentUser), "UNKNOWN", AppSession.CurrentUser),
                "UPDATE_ORDER",
                $"Mengubah pesanan ID {id} ({namaLama} → {namaBaru})"
            )

            LoadDataPesanan()

        Catch ex As Exception
            MessageBox.Show("Gagal mengedit pesanan: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' BUTTON: HAPUS PESANAN
    ' =========================
    Private Sub ButtonHapusPesanan_Click(sender As Object, e As EventArgs) Handles ButtonHapusPesanan.Click
        If DataGridViewLisPesanan.CurrentRow Is Nothing Then
            MessageBox.Show("Silakan pilih pesanan yang ingin dihapus.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim row As DataGridViewRow = DataGridViewLisPesanan.CurrentRow
        Dim id As Integer = CInt(row.Cells("id").Value)
        Dim nama As String = row.Cells("nama_pelanggan").Value.ToString()

        Dim result = MessageBox.Show(
            $"Apakah kamu yakin akan menghapus data pesanan milik '{nama}'?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If result <> DialogResult.Yes Then Exit Sub

        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String = "DELETE FROM pesanan_jahit WHERE id = @id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ActivityLogger.Log(
                If(String.IsNullOrEmpty(AppSession.CurrentUser), "UNKNOWN", AppSession.CurrentUser),
                "DELETE_ORDER",
                $"Menghapus pesanan ID {id} milik {nama}"
            )

            LoadDataPesanan()

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus pesanan: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' BUTTON: UPDATE STATUS PESANAN
    ' =========================
    Private Sub ButtonUpdateStatusPesanan_Click(sender As Object, e As EventArgs) Handles ButtonUpdateStatusPesanan.Click
        If DataGridViewLisPesanan.CurrentRow Is Nothing Then
            MessageBox.Show("Silakan pilih pesanan yang ingin diubah statusnya.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim row As DataGridViewRow = DataGridViewLisPesanan.CurrentRow
        Dim id As Integer = CInt(row.Cells("id").Value)
        Dim nama As String = row.Cells("nama_pelanggan").Value.ToString()
        Dim statusLama As String = row.Cells("status").Value.ToString()

        Dim statusBaru As String = InputBox(
            "Masukkan status baru (Pending/Proses/Selesai):",
            "Update Status Pesanan",
            statusLama
        )

        If String.IsNullOrWhiteSpace(statusBaru) Then Exit Sub

        ' Validasi manual (tanpa LINQ .Any biar tidak perlu Imports System.Linq)
        Dim isValid As Boolean =
            statusBaru.Equals("Pending", StringComparison.OrdinalIgnoreCase) OrElse
            statusBaru.Equals("Proses", StringComparison.OrdinalIgnoreCase) OrElse
            statusBaru.Equals("Selesai", StringComparison.OrdinalIgnoreCase)

        If Not isValid Then
            MessageBox.Show("Status tidak valid. Gunakan: Pending, Proses, atau Selesai.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String =
                    "UPDATE pesanan_jahit " &
                    "SET status = @status " &
                    "WHERE id = @id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@status", statusBaru)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ActivityLogger.Log(
                If(String.IsNullOrEmpty(AppSession.CurrentUser), "UNKNOWN", AppSession.CurrentUser),
                "UPDATE_STATUS",
                $"Mengubah status pesanan ID {id} ({nama}) dari {statusLama} menjadi {statusBaru}"
            )

            LoadDataPesanan()

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah status pesanan: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' METHOD: LOAD DATA PESANAN
    ' =========================
    Private Sub LoadDataPesanan(Optional keyword As String = "")
        Try
            Using conn = DatabaseHelper.GetConnection()
                conn.Open()

                Dim sql As String =
                    "SELECT id, " &
                    "       nama_pelanggan, " &
                    "       jenis_jahitan, " &
                    "       layanan, " &
                    "       harga, " &
                    "       tanggal_masuk, " &
                    "       tanggal_ambil, " &
                    "       catatan, " &
                    "       status " &
                    "FROM pesanan_jahit"

                If Not String.IsNullOrWhiteSpace(keyword) Then
                    sql &= " WHERE nama_pelanggan LIKE @kw " &
                           "OR jenis_jahitan LIKE @kw " &
                           "OR layanan LIKE @kw " &
                           "OR status LIKE @kw " &
                           "OR catatan LIKE @kw"
                End If

                Using cmd As New SQLiteCommand(sql, conn)
                    If Not String.IsNullOrWhiteSpace(keyword) Then
                        cmd.Parameters.AddWithValue("@kw", "%" & keyword & "%")
                    End If

                    Dim da As New SQLiteDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    DataGridViewLisPesanan.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pesanan: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
