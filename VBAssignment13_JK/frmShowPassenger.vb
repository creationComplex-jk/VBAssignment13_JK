Imports System.Data.SQLite

Public Class frmShowPassenger
    Private Sub frmShowPassenger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lstPassengers.Items.Add("ID, First Name, Last Name, Address, City, State, Zip, Phone Number, Email")
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strPassengerQuery As String =
                "
                SELECT (intPassengerID || ', ' || strFirstName || ', ' || strLastName || ', ' || strAddress || ', ' || strCity || ', ' || intStateID || ', ' || strZip || ', ' || strPhoneNumber || ', ' || strEmail) AS CustomerData
                FROM TPassengers
                "
            Using command As New SQLiteCommand(strPassengerQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                lstPassengers.DataSource = dataTable
                lstPassengers.DisplayMember = "CustomerData"
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class