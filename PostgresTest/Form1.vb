Imports System.Data
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports Npgsql

Public Class Form1
    Private lastNgCount As Integer = 0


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
                    "AND created_at >= CURRENT_DATE "

                If CheckBox1.Checked Then

                    sql &= "AND status = 'NG' "

                End If

                sql &= "ORDER BY created_at DESC"

                Using cmd As New NpgsqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@name", "%" & searchName & "%")

                    Dim da As New NpgsqlDataAdapter(cmd)

                    Dim dt As New DataTable()

                    da.Fill(dt)

                    DataGridView1.DataSource = dt

                    ' DataGridView設定
                    DataGridView1.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill

                    DataGridView1.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect

                    DataGridView1.MultiSelect = False

                    DataGridView1.ReadOnly = True

                    DataGridView1.AllowUserToAddRows = False

                    Label1.Text = "件数: " & dt.Rows.Count.ToString()

                    Dim ngCount As Integer = 0

                    For Each row As DataGridViewRow In DataGridView1.Rows

                        If row.IsNewRow Then
                            Continue For
                        End If

                        Dim status As String = row.Cells("status").Value.ToString()

                        If status = "NG" Then
                            ngCount += 1
                        End If

                    Next

                    Label2.Text = "NG件数: " & ngCount.ToString()

                    ' NG増加時に音を鳴らす
                    If ngCount > lastNgCount Then

                        Beep()

                    End If

                    lastNgCount = ngCount


                    ' 行色変更
                    For Each row As DataGridViewRow In DataGridView1.Rows

                        If row.IsNewRow Then
                            Continue For
                        End If

                        Dim status As String =
                        row.Cells("status").Value.ToString()

                        If status = "NG" Then

                            row.DefaultCellStyle.BackColor = Color.Red
                            row.DefaultCellStyle.ForeColor = Color.White
                        End If

                    Next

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

    ' タイマー
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        LoadData(TextBox1.Text)

    End Sub

    ' 行ダブルクリック
    Private Sub DataGridView1_CellDoubleClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles DataGridView1.CellDoubleClick

        Try

            ' 行番号チェック
            If e.RowIndex < 0 Then
                Exit Sub
            End If

            ' 選択行取得
            Dim row As DataGridViewRow =
                DataGridView1.Rows(e.RowIndex)

            ' 値取得
            Dim id As String =
                row.Cells("id").Value.ToString()

            Dim name As String =
                row.Cells("name").Value.ToString()

            ' 表示
            MessageBox.Show(
                "ID: " & id &
                vbCrLf &
                "NAME: " & name
            )

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

        LoadData(TextBox1.Text)

    End Sub
End Class
