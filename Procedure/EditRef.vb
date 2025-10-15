Imports System.Data.OleDb

Public Class EditRef
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\Database1.accdb"

    Sub CaricoReferenti()
        Using conn As New OleDb.OleDbConnection(connString)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()
                ' Cerco nella tabella Referenti i referenti abbinati alla Procedura cliccata
                Dim cmd As New OleDb.OleDbCommand("Select * FROM [Referenti] WHERE [idProcedura] Like '%" & Label8.Text & "%'", conn)
                Using dr As OleDbDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        ' Aggiungo i dati alla DataGridView
                        DataGridView1.Rows.Add(dr.Item("idReferente"), dr.Item("Referente"), dr.Item("Telefono"), dr.Item("idProcedura"), dr.Item("Note"), dr.Item("Mail"))
                    End While
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Using

        ' Nascondo la colonna idProcedura e idReferente
        DataGridView1.Columns("idProcedura").Visible = False
    End Sub

    Private Sub EditRef_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        Timer1.Interval = 1
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        CaricoReferenti()
        Timer1.Stop()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Quando clicco una riga, mi popola le textbox con i relativi valori
        If e.RowIndex >= 0 Then
            IdReferenteText.Text = DataGridView1.CurrentRow.Cells(0).Value.ToString()
            txtReferente.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString()
            txtTelefono.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString()
            Label8.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString()
            txtNote.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString()
            txtMail.Text = DataGridView1.CurrentRow.Cells(5).Value.ToString()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Aggiorna()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        AggiungiReferente()
    End Sub

    Sub AggiungiReferente()
        Try
            Using conn As New OleDb.OleDbConnection(connString)
                conn.Open()

                ' Recupera il valore massimo di idReferente e lo incrementa di 1
                Dim maxIdCmd As New OleDb.OleDbCommand("SELECT MAX(idReferente) FROM [Referenti]", conn)
                Dim maxId As Object = maxIdCmd.ExecuteScalar()
                Dim newIdReferente As Integer = If(IsDBNull(maxId), 1, CInt(maxId) + 1)

                ' Prepara il comando INSERT per aggiungere il nuovo referente
                Dim cmd As New OleDb.OleDbCommand("INSERT INTO [Referenti] (`idReferente`, `Referente`, `Telefono`, `idProcedura`, `Note`, `Mail`) VALUES (@idReferente, @Referente, @Telefono, @idProcedura, @Note, @Mail)", conn)
                cmd.Parameters.AddWithValue("@idReferente", newIdReferente)
                cmd.Parameters.AddWithValue("@Referente", txtReferente.Text)
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
                cmd.Parameters.AddWithValue("@idProcedura", Label8.Text)
                cmd.Parameters.AddWithValue("@Note", txtNote.Text)
                cmd.Parameters.AddWithValue("@Mail", txtMail.Text)

                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MsgBox("Referente aggiunto con successo!", vbInformation, "Aggiungi")
                Else
                    MsgBox("Errore durante l'aggiunta del referente", vbCritical, "Errore")
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        CaricoReferenti()
    End Sub

    Sub Aggiorna()
        ' Invio la query per modificare i dati sul database
        Try
            Using conn As New OleDb.OleDbConnection(connString)
                conn.Open()
                Dim cmd As New OleDb.OleDbCommand("UPDATE [Referenti] SET `idProcedura`=@idProcedura, `Referente`=@Referente, `Telefono`=@Telefono, `Note`=@Note, `Mail`=@Mail WHERE `idReferente`=@idReferente", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@idProcedura", Label8.Text)
                cmd.Parameters.AddWithValue("@Referente", txtReferente.Text)
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
                cmd.Parameters.AddWithValue("@Note", txtNote.Text)
                cmd.Parameters.AddWithValue("@Mail", txtMail.Text)
                cmd.Parameters.AddWithValue("@idReferente", IdReferenteText.Text) ' Assicurati che questo sia corretto

                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MsgBox("Dati aggiornati!", vbInformation, "Aggiorna")
                Else
                    MsgBox("Errore nel salvataggio", vbCritical, "Errore")
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        CaricoReferenti()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Check if there is a selected record
        If String.IsNullOrEmpty(IdReferenteText.Text) Then
            MsgBox("Seleziona un referente da eliminare.", vbExclamation, "Attenzione")
            Return
        End If

        ' Ask for confirmation before deleting
        Dim result As DialogResult = MessageBox.Show("Sei sicuro di voler eliminare il referente selezionato?", "Conferma Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.Yes Then
            Try
                Using conn As New OleDb.OleDbConnection(connString)
                    conn.Open()
                    ' Prepare the DELETE command
                    Dim cmd As New OleDb.OleDbCommand("DELETE FROM [Referenti] WHERE `idReferente` = @idReferente", conn)
                    cmd.Parameters.AddWithValue("@idReferente", IdReferenteText.Text)

                    Dim i As Integer = cmd.ExecuteNonQuery()
                    If i > 0 Then
                        MsgBox("Referente eliminato con successo!", vbInformation, "Elimina")
                    Else
                        MsgBox("Errore durante l'eliminazione del referente", vbCritical, "Errore")
                    End If
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            CaricoReferenti() ' Refresh the DataGridView after deletion
        End If
    End Sub

End Class
