Imports System.ComponentModel
Imports System.Data.OleDb

Public Class EditDB
    ' Connessione al database
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\Database1.accdb")
    Dim cmd As New OleDbCommand()
    Dim dr As OleDbDataReader
    Dim i As Integer

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Al caricamento del form provo a connettermi al database
        Try
            conn.Open()
            'MessageBox.Show("Connesso al database", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Errore di connessione: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
        CaricoDati()
    End Sub

    Sub CaricoDati()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            ' Carico i dati dal database ordinati per NomeProcedura
            Dim cmd As New OleDb.OleDbCommand("SELECT * FROM [Procedure] ORDER BY [NomeProcedura] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                ' Aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("IDProcedura"), dr.Item("NomeProcedura"), dr.Item("NoteOperative"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try

        ' Nascondo le colonne ID e NoteOperative nella DataGridView
        DataGridView1.Columns("ID").Visible = False
        DataGridView1.Columns("Note").Visible = False
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Assicurati di essere su una riga valida e non sull'intestazione
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            IDText.Text = row.Cells("ID").Value.ToString()
            TextBox1.Text = row.Cells("NomeProcedura").Value.ToString()
            Button3.Enabled = True
            Button4.Enabled = True

            ' Carico il testo in formato RTF dal database
            Dim NoteOperativeID = CInt(row.Cells("ID").Value)
            Dim cmd As New OleDbCommand("SELECT NoteOperative FROM [Procedure] WHERE IDProcedura = @ID", conn)
            cmd.Parameters.AddWithValue("@ID", NoteOperativeID)

            Try
                conn.Open()
                Dim NoteOperative As Object = cmd.ExecuteScalar()
                If NoteOperative IsNot Nothing AndAlso NoteOperative.ToString().StartsWith("{\rtf") Then
                    ' Carica il testo solo se è in formato RTF
                    RichTextBox1.Rtf = NoteOperative.ToString()
                Else
                    RichTextBox1.Text = NoteOperative.ToString()
                    'MessageBox.Show("Il campo NoteOperative non contiene testo formattato RTF.")
                    'RichTextBox1.Clear()
                End If
            Catch ex As Exception
                MsgBox("Errore nel caricamento delle note operative: " & ex.Message)
            Finally
                conn.Close()
            End Try
        Else
            Button3.Enabled = False
            Button4.Enabled = False
        End If
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Salva()
    End Sub

    Sub Salva()
        Try
            conn.Open()
            ' Salva il testo in formato RTF nel database
            Dim cmd As New OleDb.OleDbCommand("UPDATE [Procedure] SET `NomeProcedura` = @NomeProcedura, `NoteOperative` = @NoteOperative WHERE IDProcedura = @ID", conn)
            cmd.Parameters.AddWithValue("@NomeProcedura", TextBox1.Text)
            cmd.Parameters.AddWithValue("@NoteOperative", RichTextBox1.Rtf) ' Usa il testo in formato RTF
            cmd.Parameters.AddWithValue("@ID", CInt(IDText.Text)) ' Assicurati che ID sia un intero

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MsgBox("Dati aggiornati!", vbInformation, "Aggiorna")
                DataGridView1.ClearSelection()
                IDText.Text = "ID"
                TextBox1.Text = ""
                RichTextBox1.Clear()
            Else
                MsgBox("Errore nel salvataggio", vbCritical, "Errore")
            End If
        Catch ex As Exception
            MsgBox("Errore: " & ex.Message)
        Finally
            conn.Close()
        End Try
        CaricoDati()
    End Sub

    Private Sub Form2_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Main.DataGridView1.ClearSelection()
        Main.RichTextBox1.Clear()
        Main.CaricoDati()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If RichTextBox1.SelectionFont IsNot Nothing Then
            Dim currentfont As Font = RichTextBox1.SelectionFont
            Dim newfontstyle As FontStyle

            If currentfont.Bold Then
                newfontstyle = currentfont.Style And Not FontStyle.Bold
            Else
                newfontstyle = currentfont.Style Or FontStyle.Bold
            End If

            RichTextBox1.SelectionFont = New Font(currentfont, newfontstyle)
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If RichTextBox1.SelectionFont IsNot Nothing Then
            Dim currentfont As Font = RichTextBox1.SelectionFont
            Dim newfontstyle As FontStyle

            If currentfont.Italic Then
                newfontstyle = currentfont.Style And Not FontStyle.Italic
            Else
                newfontstyle = currentfont.Style Or FontStyle.Italic
            End If

            RichTextBox1.SelectionFont = New Font(currentfont, newfontstyle)
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim colorDialog As New ColorDialog()

        If colorDialog.ShowDialog() = DialogResult.OK Then
            RichTextBox1.SelectionColor = colorDialog.Color
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If RichTextBox1.SelectionFont IsNot Nothing Then
            Dim currentfont As Font = RichTextBox1.SelectionFont
            Dim newfontstyle As FontStyle

            If currentfont.Underline Then
                newfontstyle = currentfont.Style And Not FontStyle.Underline
            Else
                newfontstyle = currentfont.Style Or FontStyle.Underline
            End If

            RichTextBox1.SelectionFont = New Font(currentfont, newfontstyle)
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim FontDialog As New FontDialog

        If FontDialog.ShowDialog() = DialogResult.OK Then
            RichTextBox1.SelectionFont = FontDialog.Font
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        EditRef.Show()
        EditRef.Label8.Text = TextBox1.Text
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        EditAttach.Show()
        EditAttach.Label9.Text = TextBox1.Text
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Searchtext_TextChanged(sender As Object, e As EventArgs) Handles Searchtext.TextChanged
        'quando digito qualcosa nella casella di ricerca richiamo la funzione Cerca
        Cerca()
    End Sub

    Sub Cerca()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'quando digito qualcosa nella casella di ricerca, cerco la procedura relativa
            Dim cmd As New OleDb.OleDbCommand("Select * from [Procedure] WHERE `NomeProcedura` Like '%" & Searchtext.Text & "%' ORDER BY [NomeProcedura] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("IDProcedura"), dr.Item("NomeProcedura"), dr.Item("NoteOperative"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub
End Class
