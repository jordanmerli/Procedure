Imports System.Data.OleDb
Imports System.IO

Public Class EditAttach
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\Database1.accdb"

    Sub CaricoAllegati()
        Using conn As New OleDbConnection(connString)
            Try
                DataGridView1.Rows.Clear()

                ' Controlla se la colonna esiste già
                If DataGridView1.Columns("Apri") Is Nothing Then
                    Dim btnColumn As New DataGridViewButtonColumn()
                    btnColumn.HeaderText = "Apri"
                    btnColumn.Name = "Apri"
                    btnColumn.Text = " Apri Allegato "
                    btnColumn.UseColumnTextForButtonValue = True

                    ' Aggiungi la colonna "Apri" come prima colonna
                    DataGridView1.Columns.Insert(0, btnColumn)
                End If

                conn.Open()
                Dim cmd As New OleDbCommand("SELECT * FROM [Allegati] WHERE [IdRecord] Like @IdRecord", conn)
                cmd.Parameters.AddWithValue("@IdRecord", "%" & Label9.Text & "%")

                Using dr As OleDbDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        ' Aggiungi anche il percorso nella riga per poter aprire il file
                        DataGridView1.Rows.Add("", dr.Item("IdAllegato"), dr.Item("IdRecord"), dr.Item("DescrizioneAllegato"), dr.Item("Percorso"))
                    End While
                End Using
            Catch ex As Exception
                MsgBox("Errore durante il caricamento degli allegati: " & ex.Message)
            End Try
        End Using
        DataGridView1.Columns("IdAllegato").Visible = False
        DataGridView1.Columns("IdRecord").Visible = False
        DataGridView1.Columns("Percorso").Visible = False
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        ' Verifica se il pulsante è stato cliccato
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = DataGridView1.Columns("Apri").Index Then
            ' Ottieni il percorso dell'allegato
            Dim cellValue As Object = DataGridView1.Rows(e.RowIndex).Cells("Percorso").Value

            ' Controlla se il valore della cella non è null
            If cellValue IsNot Nothing Then
                Dim percorso As String = cellValue.ToString()

                ' Controlla se il file esiste prima di tentare di aprirlo
                If File.Exists(percorso) Then
                    Try
                        Process.Start(percorso) ' Apre il file con il programma predefinito
                    Catch ex As Exception
                        MsgBox("Errore nell'aprire il file: " & ex.Message)
                    End Try
                Else
                    MsgBox("Il file non esiste: " & percorso)
                End If
            Else
                MsgBox("Nessun percorso disponibile per questo allegato.")
            End If
        End If
    End Sub

    Private Sub EditAttach_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        Timer1.Interval = 1
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        CaricoAllegati()
        Timer1.Stop()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Tutti i file (*.*)|*.*|File PDF (*.pdf)|*.pdf|Documenti Word (*.doc;*.docx)|*.doc;*.docx|Fogli Excel (*.xls;*.xlsx)|*.xls;*.xlsx|File Video (*.svg)|*.svg|File Immagine (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|File di testo (*.txt)|*.txt"
            If ofd.ShowDialog() = DialogResult.OK Then
                Dim percorso As String = ofd.FileName
                Dim descrizione As String = Path.GetFileName(percorso)

                Dim destinazione As String = Path.Combine(Application.StartupPath, "Allegati", descrizione)

                If Not Directory.Exists(Path.GetDirectoryName(destinazione)) Then
                    Directory.CreateDirectory(Path.GetDirectoryName(destinazione))
                End If

                ' Controlla se il file esiste già
                If File.Exists(destinazione) Then
                    Dim risposta As DialogResult = MessageBox.Show("Il file esiste già. Vuoi sovrascriverlo?", "Conferma Sovrascrittura", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If risposta = DialogResult.No Then
                        Exit Sub ' Esci se l'utente non vuole sovrascrivere
                    End If
                End If

                ' Copia il file e sovrascrivi se necessario
                File.Copy(percorso, destinazione, True)

                ' Salva i dettagli nel database
                Using conn As New OleDbConnection(connString)
                    Try
                        conn.Open()

                        ' Verifica se l'allegato esiste già
                        Dim checkCmd As New OleDbCommand("SELECT COUNT(*) FROM Allegati WHERE IdRecord = ? AND DescrizioneAllegato = ?", conn)
                        checkCmd.Parameters.AddWithValue("@IdRecord", Label9.Text)
                        checkCmd.Parameters.AddWithValue("@DescrizioneAllegato", descrizione)

                        Dim exists As Integer = CInt(checkCmd.ExecuteScalar())

                        If exists > 0 Then
                            ' Aggiorna l'allegato esistente
                            Dim updateCmd As New OleDbCommand("UPDATE Allegati SET Percorso = ? WHERE IdRecord = ? AND DescrizioneAllegato = ?", conn)
                            updateCmd.Parameters.AddWithValue("@Percorso", destinazione)
                            updateCmd.Parameters.AddWithValue("@IdRecord", Label9.Text)
                            updateCmd.Parameters.AddWithValue("@DescrizioneAllegato", descrizione)
                            updateCmd.ExecuteNonQuery()
                            MsgBox("Allegato aggiornato con successo!")
                        Else
                            ' Inserisci un nuovo allegato
                            Dim insertCmd As New OleDbCommand("INSERT INTO Allegati (IdRecord, DescrizioneAllegato, Percorso) VALUES (?, ?, ?)", conn)
                            insertCmd.Parameters.AddWithValue("@IdRecord", Label9.Text)
                            insertCmd.Parameters.AddWithValue("@DescrizioneAllegato", descrizione)
                            insertCmd.Parameters.AddWithValue("@Percorso", destinazione)
                            insertCmd.ExecuteNonQuery()
                            MsgBox("File caricato con successo!")
                        End If
                    Catch ex As Exception
                        MsgBox("Errore durante il caricamento: " & ex.Message)
                    End Try
                End Using

                ' Ricarica gli allegati
                CaricoAllegati()
            End If
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Verifica se una riga è selezionata
        If DataGridView1.SelectedRows.Count > 0 Then
            ' Ottieni la riga selezionata
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)

            ' Recupera il percorso del file dall'allegato selezionato
            Dim percorso As String = selectedRow.Cells("Percorso").Value.ToString()
            Dim idAllegato As Integer = CInt(selectedRow.Cells("IdAllegato").Value)

            ' Chiedi conferma all'utente prima di eliminare
            Dim risposta As DialogResult = MessageBox.Show("Sei sicuro di voler eliminare l'allegato?", "Conferma Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If risposta = DialogResult.Yes Then
                Try
                    ' Elimina il file dal percorso
                    If File.Exists(percorso) Then
                        File.Delete(percorso)
                    End If

                    ' Rimuovi il record dal database
                    Using conn As New OleDbConnection(connString)
                        conn.Open()
                        Dim cmd As New OleDbCommand("DELETE FROM Allegati WHERE IdAllegato = ?", conn)
                        cmd.Parameters.AddWithValue("@IdAllegato", idAllegato)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Aggiorna la DataGridView
                    CaricoAllegati()
                    MsgBox("Allegato eliminato con successo!")
                Catch ex As Exception
                    MsgBox("Errore durante l'eliminazione: " & ex.Message)
                End Try
            End If
        Else
            MsgBox("Seleziona un allegato da eliminare.")
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Definisci il percorso della cartella in cui sono salvati gli allegati
        Dim cartellaAllegati As String = Path.Combine(Application.StartupPath, "Allegati")

        ' Mostra un messaggio di avviso all'utente
        Dim risposta As DialogResult = MessageBox.Show("Non rimuovere o modificare nulla senza passare tramite questo form. Vuoi aprire la cartella degli allegati?",
                                                        "Avviso",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning)

        If risposta = DialogResult.Yes Then
            ' Verifica se la cartella esiste
            If Directory.Exists(cartellaAllegati) Then
                Try
                    ' Apri la cartella
                    Process.Start(cartellaAllegati)
                Catch ex As Exception
                    MsgBox("Errore nell'aprire la cartella: " & ex.Message)
                End Try
            Else
                MsgBox("La cartella degli allegati non esiste.")
            End If
        End If
    End Sub
End Class
