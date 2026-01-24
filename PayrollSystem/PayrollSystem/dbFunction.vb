Imports DPFP
Imports DPFP.Verification
Imports DPFP.Capture
Imports System.IO
Imports System.Data.SqlClient
Module dbFunction
    Private Verificator As New Verification()
    Public Sub LoadDataToListView(dt As DataTable, lv As ListView)
        ' Set view mode
        lv.View = View.Details
        lv.FullRowSelect = True
        lv.GridLines = True

        ' Clear existing content
        lv.Columns.Clear()
        lv.Items.Clear()

        ' Add columns from DataTable
        For Each col As DataColumn In dt.Columns
            lv.Columns.Add(col.ColumnName)
        Next

        ' Add rows from DataTable
        For Each row As DataRow In dt.Rows
            Dim item As New ListViewItem(row(0).ToString())
            For i As Integer = 1 To dt.Columns.Count - 1
                item.SubItems.Add(row(i).ToString())
            Next
            lv.Items.Add(item)
        Next

        ' Optional: Auto-resize columns
        lv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)
    End Sub


    Public Function GetTableColumn(TblName As String)
        Dim Cols As New List(Of String)
        query = GetColumns
        Try
            Using conn As New SqlConnection(ConStr)
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Table", TblName)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Cols.Add(reader("COLUMN_NAME").ToString())
                        End While
                    End Using
                End Using
            End Using
            Return Cols.ToArray()
        Catch ex As Exception
            MsgBox("GetTableColumn" & ex.ToString)
        Finally
            'con.Close()
        End Try
    End Function

    Public Function InsertDynamicData(tableName As String, columns As List(Of String), rows As List(Of List(Of Object))) As Integer
        Dim connString As String = ConStr
        Dim rowsInserted As Integer = 0

        Dim colNames As String = String.Join(", ", columns)
        Dim paramNames As String = String.Join(", ", columns.Select(Function(c, i) "@p" & i))
        'MsgBox(colNames & vbNewLine & vbNewLine & paramNames)
        Dim sql As String = $"INSERT INTO {tableName} ({colNames}) VALUES ({paramNames})"
        'MsgBox(sql)
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand(sql, conn)

                    For i As Integer = 0 To columns.Count - 1
                        cmd.Parameters.Add(New SqlParameter("@p" & i, DBNull.Value))
                    Next

                    For Each row In rows
                        For i As Integer = 0 To columns.Count - 1
                            cmd.Parameters(i).Value = If(row(i), DBNull.Value)
                        Next
                        rowsInserted += cmd.ExecuteNonQuery()
                    Next
                End Using
            End Using

            Return rowsInserted

        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Function

    Public Function GetColumnsExceptFirst(tableName As String, schemaName As String) As List(Of String)
        Dim connString As String = ConStr
        Dim columns As New List(Of String)

        Dim query As String = "
        SELECT COLUMN_NAME
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @TableName AND TABLE_SCHEMA = @SchemaName
        ORDER BY ORDINAL_POSITION "

        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@TableName", tableName)
                cmd.Parameters.AddWithValue("@SchemaName", schemaName)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    Dim skipFirst As Boolean = True
                    While reader.Read()
                        If skipFirst Then
                            skipFirst = False
                            Continue While
                        End If
                        columns.Add(reader("COLUMN_NAME").ToString())
                    End While
                End Using
            End Using
        End Using

        Return columns
    End Function

    Public Function GetRecords(tableName As String, columns As List(Of String), filter As String) As DataTable
        Dim connString As String = ConStr
        Dim colNames As String = String.Join(", ", columns)
        Dim query As String = $"SELECT {colNames} FROM {tableName} "
        If tableName = "Employees" Then
            query = GetEmployeeRecords
        End If
        If Not String.IsNullOrWhiteSpace(filter) Then
            query += filter
        End If
        FrmHOME.txtQuery.Text = query
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Public Function GetEmpCode()
        Dim connString As String = ConStr
        Dim EmpCode As String = 0
        Dim query As String = "Select Max(EmployeeID)+1 as EmpCode FROM Employees "

        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read = True Then
                        EmpCode = reader("EmpCode").ToString()
                    End If
                End Using
            End Using
        End Using

        Return EmpCode
    End Function

    Public BioEmpName As String
    Public BioPosition As String
    Public Biopic As New PictureBox
    Public BioEmpID As String
    Public Function VerifyFingerprintAgainstAll(features As FeatureSet) As String

        Try
            Using con As New SqlConnection(ConStr)
                con.Open()
                query = FPVerification
                Dim cmd As New SqlCommand(query, con)
                Dim EmpCode As String = ""
                reader = cmd.ExecuteReader()

                While reader.Read()
                    If Not reader.IsDBNull(reader.GetOrdinal("FPID")) Then

                        Dim bytes As Byte() = DirectCast(reader("FPID"), Byte())

                        Using ms As New MemoryStream(bytes)
                            Dim storedTemplate As New Template(ms)
                            Dim result As New Verification.Result()
                            Verificator.Verify(features, storedTemplate, result)

                            If result.Verified Then

                                BioEmpName = reader("EmpName").ToString()
                                BioEmpID = reader("EmployeeID").ToString()
                                BioPosition = reader("PositionName").ToString()
                                Dim imageData As Byte() = CType(reader("PicID"), Byte())
                                If imageData IsNot Nothing Then
                                    Using MemoS As New MemoryStream(imageData)
                                        Biopic.Image = Image.FromStream(MemoS)
                                    End Using
                                End If
                                EmpCode = reader("EmpID").ToString()
                                Return EmpCode

                            End If
                        End Using

                    End If
                End While
            End Using
        Catch ex As Exception
            Return Nothing ' No match found
            MsgBox(ex.Message)
        End Try

    End Function

    Public Function ExtractFeatures(sample As Sample, purpose As Processing.DataPurpose) As FeatureSet
        Dim extractor As New Processing.FeatureExtraction()
        Dim feedback As CaptureFeedback = CaptureFeedback.None
        Dim features As New FeatureSet()
        extractor.CreateFeatureSet(sample, purpose, feedback, features)

        If feedback = CaptureFeedback.Good Then
            Return features
        Else
            Return Nothing
        End If
    End Function
    Public TotalEmp As String
    Public TotalHC As String
    Public TotalAbsent As String


    Public Sub Dashboard()
        Dim connString As String = ConStr
        Dim EmpCode As String = 0
        Dim query As String = GetDashBoard

        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read = True Then
                        TotalEmp = reader("TotalEmployees").ToString()
                        TotalHC = reader("TotalHeadCount").ToString()
                        TotalAbsent = reader("TotalAbsent").ToString()
                    End If
                End Using
            End Using
        End Using

    End Sub
    Public Function UpsertDynamicData(tableName As String, columns As List(Of String), rows As List(Of List(Of Object)), UpdateSet As String, Filter As String) As Integer
        Dim connString As String = ConStr
        Dim rowsInserted As Integer = 0

        ' Build dynamic SQL
        Dim colNames As String = String.Join(", ", columns)
        Dim paramNames As String = String.Join(", ", columns.Select(Function(c, i) "@p" & i))
        'MsgBox(colNames & vbNewLine & vbNewLine & paramNames)
        'Dim sql As String = $"INSERT INTO {tableName} ({colNames}) VALUES ({paramNames})"
        Dim sql As String = $"IF EXISTS (SELECT 1 FROM {tableName} {Filter})
                                 UPDATE {tableName} SET {UpdateSet} {Filter};
                             ELSE
                                 INSERT INTO {tableName} ({colNames}) VALUES ({paramNames});"
        'MsgBox(sql)

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand(sql, conn)
                    ' Add parameters once
                    For i As Integer = 0 To columns.Count - 1
                        cmd.Parameters.Add(New SqlParameter("@p" & i, DBNull.Value))
                    Next

                    ' Loop through each row of values
                    For Each row In rows
                        For i As Integer = 0 To columns.Count - 1
                            cmd.Parameters(i).Value = If(row(i), DBNull.Value)
                        Next
                        rowsInserted += cmd.ExecuteNonQuery()
                    Next
                End Using
            End Using

            Return rowsInserted

        Catch ex As Exception
            MsgBox(ex.ToString)

        End Try
    End Function
    Public Function GetDefaultVal(TblName As String, ColName As String, QryFilter As String)
        Dim DefVal As New List(Of String)
        'query = QryGetDefaultVal
        Dim query As String = $"SELECT {ColName} FROM {TblName} "
        If QryFilter <> "" Then
            query += QryFilter
        End If

        'MsgBox(query)
        Try
            Using conn As New SqlConnection(ConStr)
                conn.Open()
                Using cmd As New SqlCommand(query, conn)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            DefVal.Add(reader(ColName).ToString())
                        End While
                    End Using
                End Using
            End Using
            Return DefVal.ToArray()
        Catch ex As Exception
            MsgBox("GetDefaultVal" & ex.ToString)
        Finally
            'con.Close()
        End Try
    End Function

End Module
