Imports DPFP
Imports DPFP.Capture
Imports System.IO
Imports System.Data.SqlClient

Public Class FrmFP_Enrollment
    Implements DPFP.Capture.EventHandler

    Private Capturer As Capture
    Private Template As DPFP.Template
    Private EnrollmentProcessor As New DPFP.Processing.Enrollment()
    Private RetryCount As Integer = 0
    Private MaxRetries As Integer = 10 ' Optional limit to avoid infinite attempts


    Private Sub FingerprintCaptureForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Capturer = New Capture()
            If Capturer IsNot Nothing Then
                Capturer.EventHandler = Me
                Capturer.StartCapture()
                lblPrompt.Text = "Place your finger on the scanner..."
            Else
                lblPrompt.Text = "Failed to initialize fingerprint reader."
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Sub OnComplete(Capture As Object, ReaderSerialNumber As String, Sample As Sample) Implements EventHandler.OnComplete

        Dim features As FeatureSet = ExtractFeatures(Sample, Processing.DataPurpose.Verification)

        UpdateStatusText("The fingerprint was captured.")
        DisplayImage(Sample)
        Dim matchedID As String = VerifyFingerprintAgainstAll(features)
        If matchedID IsNot Nothing Then
            UpdateStatusText("⚠️ Sorry Finger Print was already registered.")
            Exit Sub
        Else
            ExtractTemplate(Sample)
        End If

    End Sub

    Public Sub OnFingerTouch(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnFingerTouch
        UpdateStatusText("The fingerprint detected.")
    End Sub

    Public Sub OnFingerGone(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnFingerGone
        UpdateStatusText("The fingerprint reader was removed.")
    End Sub

    Public Sub OnReaderConnect(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnReaderConnect
        UpdateStatusText("The fingerprint reader was connected.")
    End Sub

    Public Sub OnReaderDisconnect(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnReaderDisconnect
        UpdateStatusText("The fingerprint reader was disconnected.")
    End Sub

    Public Sub OnSampleQuality(Capture As Object, ReaderSerialNumber As String, Feedback As CaptureFeedback) Implements EventHandler.OnSampleQuality
        UpdateStatusText("Sample quality: " & Feedback.ToString())
    End Sub
    Private Sub UpdateStatusText(message As String)
        If txtStatus.InvokeRequired Then
            txtStatus.Invoke(New Action(Of String)(AddressOf UpdateStatusText), message)
        Else
            txtStatus.AppendText(message & Environment.NewLine)
        End If
    End Sub
    Private Sub UpdateProgressBar(value As Integer)
        If progressEnrollment.InvokeRequired Then
            progressEnrollment.Invoke(New Action(Of Integer)(AddressOf UpdateProgressBar), value)
        Else
            progressEnrollment.Value = value
        End If
    End Sub
    Private Sub UpdateRetryLabel(text As String)
        If lblRetryCount.InvokeRequired Then
            lblRetryCount.Invoke(New Action(Of String)(AddressOf UpdateRetryLabel), text)
        Else
            lblRetryCount.Text = text
        End If
    End Sub


    Private Sub DisplayImage(ByVal Sample As DPFP.Sample)
        Dim convertor As New DPFP.Capture.SampleConversion()
        Dim bitmap As Bitmap = Nothing
        convertor.ConvertToPicture(Sample, bitmap)
        picFingerprint.Image = bitmap
    End Sub

    Private Sub ExtractTemplate(sample As DPFP.Sample)
        Try
            Dim extractor As New DPFP.Processing.FeatureExtraction()
            Dim feedback As DPFP.Capture.CaptureFeedback
            Dim features As New DPFP.FeatureSet()

            extractor.CreateFeatureSet(sample, DPFP.Processing.DataPurpose.Enrollment, feedback, features)




            If feedback = DPFP.Capture.CaptureFeedback.Good Then
                EnrollmentProcessor.AddFeatures(features)
                RetryCount += 1

                UpdateProgressBar(progressEnrollment.Maximum - (EnrollmentProcessor.FeaturesNeeded * 20))
                UpdateRetryLabel("Scans needed: " & EnrollmentProcessor.FeaturesNeeded & " | Attempts: " & RetryCount)

                If EnrollmentProcessor.Template IsNot Nothing Then
                    Template = EnrollmentProcessor.Template
                    UpdateStatusText("✅ Fingerprint template created successfully.")
                    Capturer.StopCapture()
                Else
                    UpdateStatusText("📌 Sample accepted. Please scan again.")
                End If
            Else
                RetryCount += 1
                UpdateRetryLabel("Scans needed: " & EnrollmentProcessor.FeaturesNeeded & " | Attempts: " & RetryCount)
                UpdateStatusText("⚠️ Poor fingerprint quality. Try again.")
            End If

            If RetryCount >= MaxRetries Then
                UpdateStatusText("❌ Maximum retry limit reached. Enrollment failed.")
                Capturer.StopCapture()
            End If
        Catch ex As Exception
            UpdateStatusText("📌 Sample accepted. Please scan again (" & EnrollmentProcessor.FeaturesNeeded & " more needed).")
        End Try
    End Sub



    ' Optional: Save template to file
    Private Sub SaveTemplate(template As DPFP.Template)
        Using fs As New FileStream("fingerprint.tpl", FileMode.Create)
            template.Serialize(fs)
        End Using
    End Sub


    Private Sub SaveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click

        Try
            ' Serialize the template to a byte array
            Dim templateBytes As Byte()
            Using ms As New MemoryStream()
                Template.Serialize(ms)
                templateBytes = ms.ToArray()
            End Using

            ' Convert image to byte array
            Dim imageBytes As Byte()
            Using ms As New MemoryStream()
                PicID.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                imageBytes = ms.ToArray()
            End Using


            ' Save to SQL Server

            Using conn As New SqlConnection(ConStr)
                conn.Open()
                query = FPEnroll
                Dim cmd As New SqlCommand(FPEnroll, conn)
                cmd.Parameters.AddWithValue("@EmpID", EmpID)
                cmd.Parameters.AddWithValue("@FPID", templateBytes)
                cmd.Parameters.AddWithValue("@photo", imageBytes)

                cmd.ExecuteNonQuery()
            End Using

            TSSlblStatus.Text = ("Saved successfully.")
            StatusStrip1.BackColor = Color.LightBlue

        Catch ex As Exception
            TSSlblStatus.Text = ("Error saving " & ex.Message)
            StatusStrip1.BackColor = Color.Red
        End Try

    End Sub

    Private Sub FrmFP_Enrollment_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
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