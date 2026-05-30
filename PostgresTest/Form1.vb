Imports System.Data
Imports System.IO
Imports System.Text
Imports Npgsql

Public Class Form1

    ' PostgreSQL接続文字列
    Private connString As String =
    "Host=localhost;" &
    "Port=5432;" &
    "Username=postgres;" &
    "Password=postgres;" &
    "Database=testdb"

    ' フォーム起動時
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadData()

    End Sub

    ' データ読み込み
    Private Sub LoadData(Optional searchName As String = "")

        Try

            Using conn As New NpgsqlConnection(connString)

                conn.Open()

                Dim sql As String =
                    "SELECT * FROM users " &
                    "WHERE name ILIKE @name " &
                    "ORDER BY id"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@name", "%" & searchName & "%")

                    Dim da As New NpgsqlDataAdapter(cmd)

                    Dim dt As New DataTable()

                    da.Fill(dt)

                    DataGridView1.DataSource = dt

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    ' 検索ボタン
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        LoadData(TextBox1.Text)

    End Sub

    ' CSV出力ボタン
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Try

            Dim savePath As String =
                Path.Combine(Application.StartupPath, "users.csv")

            Using sw As New StreamWriter(
                savePath,
                False,
                Encoding.UTF8)

                ' ヘッダー
                Dim header As String = ""

                For i As Integer = 0 To DataGridView1.Columns.Count - 1

                    header &= DataGridView1.Columns(i).HeaderText

                    If i < DataGridView1.Columns.Count - 1 Then
                        header &= ","
                    End If

                Next

                sw.WriteLine(header)

                ' データ
                For Each row As DataGridViewRow In DataGridView1.Rows

                    If Not row.IsNewRow Then

                        Dim line As String = ""

                        For i As Integer = 0 To DataGridView1.Columns.Count - 1

                            line &= row.Cells(i).Value.ToString()

                            If i < DataGridView1.Columns.Count - 1 Then
                                line &= ","
                            End If

                        Next

                        sw.WriteLine(line)

                    End If

                Next

            End Using

            MessageBox.Show("CSV出力完了")

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        LoadData(TextBox1.Text)

    End Sub



End Class
