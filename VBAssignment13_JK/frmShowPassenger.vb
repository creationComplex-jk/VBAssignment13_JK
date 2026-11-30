Imports System.Data.SQLite

Public Class frmShowPassenger
    Private Sub frmShowPassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPassengerQuery As String =
                "
                SELECT (intPassengerID || ', ' || strFirstName || ', ' || strLastName || ', ' || strAddress || ', ' || strCity || ', ' || strState || ', ' || strZip || ', ' || strPhoneNumber || ', ' || strEmail) AS CustomerData
                FROM TPassengers JOIN TStates
                ON TPassengers.intStateID = TStates.intStateID
                "
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                lstPassengers.DataSource = dataTable
                lstPassengers.DisplayMember += "CustomerData"
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class