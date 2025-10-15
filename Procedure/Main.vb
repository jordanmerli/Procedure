Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.IO
Imports System.Reflection.Emit
Imports System.Runtime.ConstrainedExecution
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Xml

Public Class Main
    'specifico il percorso del database
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\Database1.accdb")
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\Database1.accdb"
    Dim dr As OleDbDataReader

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'al caricamento iniziale del form provo a connettermi al database e restituisco la stringa Connesso oppure Disconnesso
        Try
            conn.Open()
            Label6.ForeColor = Color.Green
            Label6.Text = "DB Connesso"

        Catch ex As Exception
            Label6.ForeColor = Color.Red
            Label6.Text = "DB Disconnesso"
        End Try
        conn.Close()
        'richiamo la funzione per caricare i dati
        CaricoDati()
    End Sub

    Sub CaricoDati()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [Procedure] ORDER BY [NomeProcedura] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("IDProcedura"), dr.Item("NomeProcedura"), dr.Item("NoteOperative"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        'nascondo la colonna ID
        DataGridView1.Columns("ID").Visible = False
        'nascondo la colonna NoteOperative perchè la voglio mostrare nella Textbox2 e basta
        DataGridView1.Columns("Note").Visible = False
        conn.Close()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles Searchtext.TextChanged
        'quando digito qualcosa nella casella di ricerca richiamo la funzione Cerca
        Cerca()
    End Sub

    Sub Cerca()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'quando digito qualcosa nella casella di ricerca, cerco la procedura relativa
            Dim cmd As New OleDb.OleDbCommand("Select * from [Procedure] WHERE `NomeProcedura` Like '%" & Searchtext.Text & "%' or `NoteOperative` Like '%" & Searchtext.Text & "%' ORDER BY [NomeProcedura] ASC", conn)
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

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        'mi assicuro di essere in una riga valida e non nell'intestazione
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            'ottengo il valore della colonna Note e lo visualizzo nella Textbox2
            ''RichTextBox1.Text = row.Cells("Note").Value.ToString()
            'rinomino la Label8,9 e 10 con lo stesso nome della procedura cliccata
            Label8.Text = row.Cells("NomeProcedura").Value.ToString()
            Label9.Text = row.Cells("NomeProcedura").Value.ToString()
            Label10.Text = row.Cells("NomeProcedura").Value.ToString()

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

        End If
        CaricoReferenti()
        CaricoAllegati()
    End Sub
    Sub CaricoReferenti()
        Try
            DataGridView2.Rows.Clear()
            conn.Open()
            'cerco nella tabella Referenti i referenti abbinati alla Procedura cliccata
            Dim cmd As New OleDb.OleDbCommand("Select * FROM [Referenti] WHERE `idProcedura` Like '%" & Label8.Text & "%'", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView2.Rows.Add(dr.Item("idReferente"), dr.Item("Referente"), dr.Item("Telefono"), dr.Item("idProcedura"), dr.Item("Note"), dr.Item("Mail"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        'nascondo la colonna idProcedura perchè mi serviva solo per abbinare i referenti giusti
        DataGridView2.Columns("idProcedura").Visible = False
        'nascondo la colonna idReferente
        DataGridView2.Columns("idReferente").Visible = False
        conn.Close()
    End Sub

    Sub CaricoAllegati()
        Using conn As New OleDbConnection(connString)
            Try
                DataGridView4.Rows.Clear()

                ' Controlla se la colonna icona esiste già
                If DataGridView4.Columns("Icona") Is Nothing Then
                    Dim iconColumn As New DataGridViewImageColumn()
                    iconColumn.HeaderText = "Icona"
                    iconColumn.Name = "Icona"
                    DataGridView4.Columns.Insert(0, iconColumn) ' Inserisci la colonna icona come prima colonna
                End If

                ' Controlla se la colonna "Apri" esiste già
                If DataGridView4.Columns("Apri") Is Nothing Then
                    Dim btnColumn As New DataGridViewButtonColumn()
                    btnColumn.HeaderText = "Apri"
                    btnColumn.Name = "Apri"
                    btnColumn.Text = " Apri Allegato "
                    btnColumn.UseColumnTextForButtonValue = True

                    ' Aggiungi la colonna "Apri" come seconda colonna
                    DataGridView4.Columns.Insert(1, btnColumn)
                End If

                conn.Open()
                Dim cmd As New OleDbCommand("SELECT * FROM [Allegati] WHERE [IdRecord] Like @IdRecord", conn)
                cmd.Parameters.AddWithValue("@IdRecord", "%" & Label9.Text & "%")

                Using dr As OleDbDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        ' Recupera il percorso e l'estensione del file
                        Dim percorso As String = dr.Item("Percorso").ToString()
                        Dim estensione As String = Path.GetExtension(percorso).ToLower()

                        ' Determina l'icona in base all'estensione del file
                        Dim icona As Image = Nothing
                        Select Case estensione
                            Case ".pdf"
                                icona = My.Resources.pdf ' Assicurati di avere un'icona PDF nelle risorse
                            Case ".doc", ".docx"
                                icona = My.Resources.doc ' Assicurati di avere un'icona Word nelle risorse
                            Case ".xls", ".xlsx"
                                icona = My.Resources.xls ' Assicurati di avere un'icona Excel nelle risorse
                            Case ".png", ".jpg", ".jpeg"
                                icona = My.Resources.image ' Assicurati di avere un'icona Immagine nelle risorse
                            Case ".svg"
                                icona = My.Resources.svg ' Assicurati di avere un'icona Video nelle risorse
                            Case Else
                                icona = My.Resources.blank ' Icona per file sconosciuti
                        End Select

                        ' Ridimensiona l'icona per adattarla alla cella
                        Dim iconaRidimensionata As Image = RidimensionaImmagine(icona, 25, 25) ' Modifica le dimensioni a tuo piacimento

                        ' Aggiungi i dati alla DataGridView
                        DataGridView4.Rows.Add(iconaRidimensionata, "", dr.Item("IdAllegato"), dr.Item("IdRecord"), dr.Item("DescrizioneAllegato"), dr.Item("Percorso"))
                    End While
                End Using
            Catch ex As Exception
                MsgBox("Errore durante il caricamento degli allegati: " & ex.Message)
            End Try
        End Using
        DataGridView4.Columns("IdAllegato").Visible = False
        DataGridView4.Columns("IdRecord").Visible = False
        DataGridView4.Columns("Percorso").Visible = False
    End Sub

    Private Function RidimensionaImmagine(ByVal img As Image, ByVal larghezza As Integer, ByVal altezza As Integer) As Image
        Dim bmp As New Bitmap(larghezza, altezza)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.DrawImage(img, 0, 0, larghezza, altezza)
        End Using
        Return bmp
    End Function


    Private Sub DataGridView4_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView4.CellClick
        ' Verifica se il pulsante è stato cliccato
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = DataGridView4.Columns("Apri").Index Then
            ' Ottieni il percorso dell'allegato
            Dim cellValue As Object = DataGridView4.Rows(e.RowIndex).Cells("Percorso").Value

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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        EditDB.Show()
    End Sub
End Class
