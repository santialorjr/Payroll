Imports DPFP
Imports DPFP.Verification
Imports DPFP.Capture
Imports System.IO
Imports System.Data.SqlClient
Public Class FrmFP_Biometrics
    Implements DPFP.Capture.EventHandler

    Private Capturer As DPFP.Capture.Capture
    Private Verificator As New Verification()
    Private Template As Template
    Private WithEvents idleTimer As New Timer With {.Interval = 5000}

    Private Sub idleTimer_Tick(sender As Object, e As EventArgs) Handles idleTimer.Tick
        idleTimer.Stop()
        Panel1.Visible = True
        PicID.Image = My.Resources.FPScan
        txtStatus.Text = ("Place your finger on the scanner." & Environment.NewLine)
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim phTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time")
        Dim phTime As DateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, phTimeZone)
        lblDigitalClock.Text = phTime.ToString("hh:mm:ss tt")
        lblDate.Text = phTime.ToString("dddd, MMMM dd  yyyy")

    End Sub

    Private Sub FrmDTR_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim phTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time")
        Dim phTime As DateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, phTimeZone)
        lblDigitalClock.Text = phTime.ToString("hh:mm:ss tt")
        lblDate.Text = phTime.ToString("dddd, MMMM dd  yyyy")


        Try
            Capturer = New DPFP.Capture.Capture()
            If Capturer IsNot Nothing Then
                Capturer.EventHandler = Me ' 
                Capturer.StartCapture()
                txtStatus.Text = ("Place your finger on the scanner." & Environment.NewLine)
            Else
                txtStatus.Text = ("Fingerprint reader not detected.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error initializing capture: " & ex.Message)
        End Try
    End Sub

    Private Sub OnComplete(Capture As Object, ReaderSerialNumber As String, Sample As Sample) _
        Implements DPFP.Capture.EventHandler.OnComplete

        Dim features As FeatureSet = ExtractFeatures(Sample, Processing.DataPurpose.Verification)
        If features Is Nothing Then
            MessageBox.Show("Poor quality fingerprint. Please try again.")
            Return
        End If

        Dim matchedID As String = VerifyFingerprintAgainstAll(features)

        If matchedID IsNot Nothing Then
            Invoke(Sub()
                       lblEmpID.Text = matchedID
                       lblEmpName.Text = BioEmpName
                       lblPosition.Text = BioPosition
                       Panel1.Visible = False
                       lblGreet.Text = "Thank You!"
                       PicID.Image = Biopic.Image
                       idleTimer.Start()
                   End Sub)
            'MessageBox.Show("Fingerprint matched with: " & matchedName)
            'Insert in EmployeeLogs
            Dim phTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time")
            Dim phTime As DateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, phTimeZone)


            Dim DataCols As List(Of String) = GetColumnsExceptFirst("EmployeeLogs", "dbo")
            Dim dataRows As New List(Of List(Of Object)) From {
                 New List(Of Object) From {matchedID, phTime.ToShortDateString(), phTime.ToShortTimeString}}
            Dim inserted As Integer = InsertDynamicData("EmployeeLogs", DataCols, dataRows)

            'Upsert in Attendance
            Dim timeNow As String = phTime.ToString("HH:mm:ss")
            Dim dtCols As List(Of String) = GetColumnsExceptFirst("Attendance", "dbo")
            Dim dtRows As New List(Of List(Of Object)) From {
                 New List(Of Object) From {BioEmpID, phTime.ToShortDateString(), timeNow, timeNow, 0}}
            Dim Filter As String = $" WHERE EmployeeID = {BioEmpID} AND AttendanceDate = '{phTime.ToShortDateString()}'"
            Dim UpdateSet As String = $" TimeOut = '{timeNow}', HoursWorked = DATEDIFF(MINUTE, TimeIn, '{timeNow}') / 60.0"


            Dim Upsert As Integer = UpsertDynamicData("Attendance", dtCols, dtRows, UpdateSet, Filter)


        Else
            'MsgBox("No match found")
            UpdateStatusText("Please Try Again")
        End If

    End Sub

    'Private Function ExtractFeatures(sample As Sample, purpose As Processing.DataPurpose) As FeatureSet
    '    Dim extractor As New Processing.FeatureExtraction()
    '    Dim feedback As CaptureFeedback = CaptureFeedback.None
    '    Dim features As New FeatureSet()
    '    extractor.CreateFeatureSet(sample, purpose, feedback, features)

    '    If feedback = CaptureFeedback.Good Then
    '        Return features
    '    Else
    '        Return Nothing
    '    End If
    'End Function

    'Public EmpName As String
    'Public Position As String
    'Public pic As New PictureBox
    'Private Function VerifyFingerprintAgainstAll(features As FeatureSet) As String

    '    Try
    '        Using con As New SqlConnection(ConStr)
    '            con.Open()
    '            query = FPVerification
    '            Dim cmd As New SqlCommand(query, con)
    '            Dim empid As String = ""
    '            reader = cmd.ExecuteReader()

    '            While reader.Read()
    '                If Not reader.IsDBNull(reader.GetOrdinal("FPID")) Then

    '                    Dim bytes As Byte() = DirectCast(reader("FPID"), Byte())

    '                    Using ms As New MemoryStream(bytes)
    '                        Dim storedTemplate As New Template(ms)
    '                        Dim result As New Verification.Result()
    '                        Verificator.Verify(features, storedTemplate, result)

    '                        If result.Verified Then

    '                            EmpName = reader("EmpName").ToString()
    '                            Position = reader("PositionName").ToString()
    '                            Dim imageData As Byte() = CType(reader("PicID"), Byte())
    '                            If imageData IsNot Nothing Then
    '                                Using MemoS As New MemoryStream(imageData)
    '                                    pic.Image = Image.FromStream(MemoS)
    '                                End Using
    '                            End If
    '                            empid = reader("EmpID").ToString()
    '                            Return empid

    '                        End If
    '                    End Using

    '                End If
    '            End While
    '        End Using
    '    Catch ex As Exception
    '        Return Nothing ' No match found
    '        MsgBox(ex.Message)
    '    End Try

    'End Function
    Private Sub UpdateStatusText(message As String)
        If txtStatus.InvokeRequired Then
            txtStatus.Invoke(New Action(Of String)(AddressOf UpdateStatusText), message)
        Else
            txtStatus.AppendText(message & Environment.NewLine)
        End If
    End Sub
    ' Other unused capture events (required by interface)
    Public Sub OnFingerTouch(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerTouch
    End Sub

    Public Sub OnFingerGone(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerGone
    End Sub

    Public Sub OnReaderConnect(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderConnect
    End Sub

    Public Sub OnReaderDisconnect(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderDisconnect
    End Sub

    Public Sub OnSampleQuality(Capture As Object, ReaderSerialNumber As String, Feedback As CaptureFeedback) Implements DPFP.Capture.EventHandler.OnSampleQuality
    End Sub

    Private Sub FrmDTR_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If Capturer IsNot Nothing Then
                Capturer.Dispose()
                Capturer = Nothing
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing scanner: " & ex.Message)
        End Try

    End Sub
End Class