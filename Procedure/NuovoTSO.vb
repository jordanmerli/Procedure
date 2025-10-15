Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Windows.Forms
Imports System.IO
Imports System.Diagnostics
Imports TemplateEngine.Docx
Imports DocumentFormat.OpenXml.Drawing

'Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class NuovoTSO
    'specifico il percorso del database
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Database1.accdb")
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Database1.accdb"
    Dim dr As OleDbDataReader

    Private Sub NuovoTSO_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        CaricoDati()
        CaricaDatiComboBox()
        Label21.Text = ""
        Label83.Text = ""
    End Sub

    Sub CaricoDati()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [tblAnagrafica] ORDER BY [Cognome] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("idAnagrafe"), dr.Item("Cognome"), dr.Item("Nome"), dr.Item("ComuneNascita"), dr.Item("DataNascita"), dr.Item("ComuneRes"), dr.Item("Indirizzo"), dr.Item("Domiciliato"), dr.Item("Nazionalità"), dr.Item("ComunicazioneArmi"), dr.Item("PgNComunicazione"), dr.Item("Note"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        DataGridView1.Columns("idAnagrafe").Visible = False
        DataGridView1.Columns("ComuneRes").Visible = False
        DataGridView1.Columns("Indirizzo").Visible = False
        DataGridView1.Columns("Domiciliato").Visible = False
        DataGridView1.Columns("Nazionalità").Visible = False
        DataGridView1.Columns("ComunicazioneArmi").Visible = False
        DataGridView1.Columns("PgNComunicazione").Visible = False
        DataGridView1.Columns("Note").Visible = False
        conn.Close()
    End Sub

    Private Sub ResetControl(ctrl As Control) 'Resetto tutti gli elementi all'interno delle groupbox. La utilizzo quando cambio paziente dalla DataGridView1
        If TypeOf ctrl Is TextBox Then
            CType(ctrl, TextBox).Clear()
        ElseIf TypeOf ctrl Is ComboBox Then
            CType(ctrl, ComboBox).SelectedIndex = -1
        ElseIf TypeOf ctrl Is System.Windows.Forms.CheckBox Then
            CType(ctrl, System.Windows.Forms.CheckBox).Checked = False
        ElseIf TypeOf ctrl Is MaskedTextBox Then
            CType(ctrl, MaskedTextBox).Clear()
        End If

        GroupBoxCessazione.Visible = False
        GroupBoxTSO.Visible = False
        GroupBoxTSOE.Visible = False
        GroupBoxASO.Visible = False
        GroupBoxProroga.Visible = False
        GroupBoxTrasferimento.Visible = False
    End Sub

    Sub CaricoDatiPratiche()
        Try
            DataGridView2.Rows.Clear()
            conn.Open()

            Dim cmd As New OleDb.OleDbCommand("Select * from [tblPratica] WHERE [Paziente] = @id ORDER BY [id] ASC", conn)
            cmd.Parameters.AddWithValue("@id", Label83.Text)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView2.Rows.Add(dr.Item("id"), dr.Item("Prot"), dr.Item("Tipo"), dr.Item("MedicoProp"), dr.Item("DataProposta"), dr.Item("OraProposta"), dr.Item("MedicoConv"), dr.Item("DataConvalida"), dr.Item("OraConvalida"), dr.Item("Ospedale"), dr.Item("DataEsecuzione"), dr.Item("OraEsecuzione"), dr.Item("Paziente"), dr.Item("DataScadenza"), dr.Item("Concluso"), dr.Item("TsoProrCessRif"), dr.Item("DataNotifica"), dr.Item("DataTsoPror"), dr.Item("RgConvalida"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        DataGridView2.Columns("Paziente").Visible = False

        ' Itera attraverso tutti i controlli nella GroupBox
        For Each ctrl As Control In GroupBoxTSO.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each ctrl As Control In GroupBoxASO.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each ctrl As Control In GroupBoxTSOE.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each ctrl As Control In GroupBoxCessazione.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each ctrl As Control In GroupBoxTrasferimento.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each ctrl As Control In GroupBoxProroga.Controls
            ResetControl(ctrl)
            ComboBox3.SelectedIndex = -1
            TextBox16.Text = ""
            TextBox17.Text = ""
        Next

        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("OraProposta").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("OraProposta").Value, DateTime)
                row.Cells("OraProposta").Value = dataOra.ToString("HH:mm")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("OraConvalida").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("OraConvalida").Value, DateTime)
                row.Cells("OraConvalida").Value = dataOra.ToString("HH:mm")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("OraEsecuzione").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("OraEsecuzione").Value, DateTime)
                row.Cells("OraEsecuzione").Value = dataOra.ToString("HH:mm")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataProposta").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataProposta").Value, DateTime)
                row.Cells("DataProposta").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataConvalida").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataConvalida").Value, DateTime)
                row.Cells("DataConvalida").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataEsecuzione").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataEsecuzione").Value, DateTime)
                row.Cells("DataEsecuzione").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataScadenza").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataScadenza").Value, DateTime)
                row.Cells("DataScadenza").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataNotifica").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataNotifica").Value, DateTime)
                row.Cells("DataNotifica").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next
        For Each row As DataGridViewRow In DataGridView2.Rows
            If Not IsDBNull(row.Cells("DataTsoPror").Value) Then
                Dim dataOra As DateTime = CType(row.Cells("DataTsoPror").Value, DateTime)
                row.Cells("DataTsoPror").Value = dataOra.ToString("dd/MM/yyyy")
            End If
        Next

        conn.Close()
    End Sub

    Private Sub CaricaDatiComboBox()
        ' Crea la connessione

        'carico i dati da mostrare nella sezione anagrafica
        Try
            ComboBox1.Text = ""
            ComboBox2.Text = ""
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [tblComune] ORDER BY [NomeComune] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                ComboBox1.Items.Add(dr("NomeComune").ToString())
                ComboBox2.Items.Add(dr("NomeComune").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Errore durante il caricamento dei dati: " & ex.Message)
        End Try
        conn.Close()

        'carico i dati dei tipi di trattamenti
        Try
            ComboBox3.Text = ""
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [tblTipo] ORDER BY [id] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                ComboBox3.Items.Add(dr("TipoPratica").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Errore durante il caricamento dei dati: " & ex.Message)
        End Try
        conn.Close()

        'carico i dati dei medici salvati
        Try
            MedicoPropTSO.Text = ""
            MedicoConvTSO.Text = ""
            MedicoPropASO.Text = ""
            MedicoPropTSOE.Text = ""
            MedicoPropProroga.Text = ""
            MedicoPropCess.Text = ""
            MedicoPropTrasf.Text = ""
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [tblMedico] ORDER BY [Medico] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                MedicoPropTSO.Items.Add(dr("Medico").ToString())
                MedicoConvTSO.Items.Add(dr("Medico").ToString())
                MedicoPropASO.Items.Add(dr("Medico").ToString())
                MedicoPropTSOE.Items.Add(dr("Medico").ToString())
                MedicoPropProroga.Items.Add(dr("Medico").ToString())
                MedicoPropCess.Items.Add(dr("Medico").ToString())
                MedicoPropTrasf.Items.Add(dr("Medico").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Errore durante il caricamento dei dati: " & ex.Message)
        End Try
        conn.Close()

        TextBox13.Text = "M. Bufalini S.P.D.C.M."
        TextBox11.Text = "M. Bufalini S.P.D.C.M."
        TextBox15.Text = "M. Bufalini S.P.D.C.M."
        TextBox19.Text = "M. Bufalini S.P.D.C.M."
        TextBox12.Text = "M. Bufalini S.P.D.C.M."
        TextBox18.Text = "M. Bufalini S.P.D.C.M."

    End Sub

    Sub AggiungiPaziente()
        Try
            Using conn As New OleDb.OleDbConnection(connString)
                conn.Open()

                ' Controlla se esiste già un idAnagrafe nella TextBox4 (modifica record esistente)
                If Not String.IsNullOrEmpty(TextBox4.Text) Then
                    Dim idAnagrafe As Integer
                    If Integer.TryParse(TextBox4.Text, idAnagrafe) Then
                        Dim result As DialogResult = MessageBox.Show("Il record esiste già. Vuoi sovrascriverlo?", "Conferma Sovrascrittura", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If result = DialogResult.Yes Then
                            ' Comando UPDATE per sovrascrivere il record esistente
                            Dim updateCmd As New OleDb.OleDbCommand("UPDATE [tblAnagrafica] SET `Cognome` = @Cognome, `Nome` = @Nome, `ComuneNascita` = @ComuneNascita, `DataNascita` = @DataNascita, `ComuneRes` = @ComuneRes, `Indirizzo` = @Indirizzo, `Domiciliato` = @Domiciliato, `Nazionalità` = @Nazionalità, `ComunicazioneArmi` = @ComunicazioneArmi, `PgNComunicazione` = @PgNComunicazione, `Note` = @Note WHERE `idAnagrafe` = @idAnagrafe", conn)
                            updateCmd.Parameters.AddWithValue("@Cognome", TextBox2.Text)
                            updateCmd.Parameters.AddWithValue("@Nome", TextBox3.Text)
                            updateCmd.Parameters.AddWithValue("@ComuneNascita", ComboBox1.Text)
                            updateCmd.Parameters.AddWithValue("@DataNascita", MaskedTextBox1.Text)
                            updateCmd.Parameters.AddWithValue("@ComuneRes", ComboBox2.Text)
                            updateCmd.Parameters.AddWithValue("@Indirizzo", TextBox5.Text)
                            updateCmd.Parameters.AddWithValue("@Domiciliato", TextBox6.Text)
                            updateCmd.Parameters.AddWithValue("@Nazionalità", TextBox7.Text)
                            updateCmd.Parameters.AddWithValue("@ComunicazioneArmi", CheckBox1.Checked)
                            updateCmd.Parameters.AddWithValue("@PgNComunicazione", TextBox8.Text)
                            updateCmd.Parameters.AddWithValue("@Note", TextBox9.Text)
                            updateCmd.Parameters.AddWithValue("@idAnagrafe", idAnagrafe)

                            Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                            If rowsAffected > 0 Then
                                MsgBox("Record aggiornato con successo!", vbInformation, "Aggiornamento")
                            Else
                                MsgBox("Errore durante l'aggiornamento del record", vbCritical, "Errore")
                            End If
                        End If
                    Else
                        MsgBox("ID non valido.", vbCritical, "Errore")
                    End If
                Else
                    ' Se l'ID è vuoto, procedi con l'inserimento di un nuovo paziente
                    ' Controlla se esiste già un paziente con stesso cognome, nome e data di nascita
                    Dim checkQuery As String = "SELECT COUNT(*) FROM [tblAnagrafica] WHERE `Cognome` = @Cognome AND `Nome` = @Nome AND `DataNascita` = @DataNascita"
                    Dim checkCmd As New OleDb.OleDbCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Cognome", TextBox2.Text)
                    checkCmd.Parameters.AddWithValue("@Nome", TextBox3.Text)
                    checkCmd.Parameters.AddWithValue("@DataNascita", MaskedTextBox1.Text)

                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Il paziente esiste già nel database!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If

                    ' Recupera il valore massimo di idAnagrafe e lo incrementa di 1
                    Dim maxIdCmd As New OleDb.OleDbCommand("SELECT MAX(idAnagrafe) FROM [tblAnagrafica]", conn)
                    Dim maxId As Object = maxIdCmd.ExecuteScalar()
                    Dim newIdAnagrafe As Integer = If(IsDBNull(maxId), 1, CInt(maxId) + 1)

                    ' Comando INSERT per aggiungere il nuovo paziente
                    Dim insertCmd As New OleDb.OleDbCommand("INSERT INTO [tblAnagrafica] (`idAnagrafe`, `Cognome`, `Nome`, `ComuneNascita`, `DataNascita`, `ComuneRes`, `Indirizzo`, `Domiciliato`, `Nazionalità`, `ComunicazioneArmi`, `PgNComunicazione`, `Note`) VALUES (@idAnagrafe, @Cognome, @Nome, @ComuneNascita, @DataNascita, @ComuneRes, @Indirizzo, @Domiciliato, @Nazionalità, @ComunicazioneArmi, @PgNComunicazione, @Note)", conn)
                    insertCmd.Parameters.AddWithValue("@idAnagrafe", newIdAnagrafe)
                    insertCmd.Parameters.AddWithValue("@Cognome", TextBox2.Text)
                    insertCmd.Parameters.AddWithValue("@Nome", TextBox3.Text)
                    insertCmd.Parameters.AddWithValue("@ComuneNascita", ComboBox1.Text)
                    insertCmd.Parameters.AddWithValue("@DataNascita", MaskedTextBox1.Text)
                    insertCmd.Parameters.AddWithValue("@ComuneRes", ComboBox2.Text)
                    insertCmd.Parameters.AddWithValue("@Indirizzo", TextBox5.Text)
                    insertCmd.Parameters.AddWithValue("@Domiciliato", TextBox6.Text)
                    insertCmd.Parameters.AddWithValue("@Nazionalità", TextBox7.Text)
                    insertCmd.Parameters.AddWithValue("@ComunicazioneArmi", CheckBox1.Checked)
                    insertCmd.Parameters.AddWithValue("@PgNComunicazione", TextBox8.Text)
                    insertCmd.Parameters.AddWithValue("@Note", TextBox9.Text)

                    Dim i As Integer = insertCmd.ExecuteNonQuery()
                    If i > 0 Then
                        MsgBox("Paziente aggiunto con successo!", vbInformation, "Aggiungi")
                    Else
                        MsgBox("Errore durante l'aggiunta del paziente", vbCritical, "Errore")
                    End If
                End If
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Cerca()
    End Sub

    Sub Cerca()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'quando digito qualcosa nella casella di ricerca, cerco la procedura relativa
            Dim cmd As New OleDb.OleDbCommand("Select * from [tblAnagrafica] WHERE `Cognome` Like '%" & TextBox1.Text & "%' or `Nome` Like '%" & TextBox1.Text & "%' ORDER BY [Cognome] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("idAnagrafe"), dr.Item("Cognome"), dr.Item("Nome"), dr.Item("ComuneNascita"), dr.Item("DataNascita"), dr.Item("ComuneRes"), dr.Item("Indirizzo"), dr.Item("Domiciliato"), dr.Item("Nazionalità"), dr.Item("ComunicazioneArmi"), dr.Item("PgNComunicazione"), dr.Item("Note"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        AggiungiPaziente()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        'mi assicuro di essere in una riga valida e non nell'intestazione
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            TextBox4.Text = If(row.Cells("idAnagrafe").Value?.ToString(), "")
            TextBox2.Text = If(row.Cells("Cognome").Value?.ToString(), "")
            TextBox3.Text = If(row.Cells("Nome").Value?.ToString(), "")
            ComboBox1.Text = If(row.Cells("ComuneNascita").Value?.ToString(), "")
            MaskedTextBox1.Text = If(row.Cells("DataNascita").Value?.ToString(), "")
            ComboBox2.Text = If(row.Cells("ComuneRes").Value?.ToString(), "")  ' Verifica presenza di valore
            TextBox5.Text = If(row.Cells("Indirizzo").Value?.ToString(), "")
            TextBox6.Text = If(row.Cells("Domiciliato").Value?.ToString(), "")
            TextBox7.Text = If(row.Cells("Nazionalità").Value?.ToString(), "")

            ' Verifica se il valore è booleano e assegna a Checked
            Dim comunicazioneArmi As Boolean
            Boolean.TryParse(row.Cells("ComunicazioneArmi").Value?.ToString(), comunicazioneArmi)
            CheckBox1.Checked = comunicazioneArmi

            TextBox8.Text = If(row.Cells("PgNComunicazione").Value?.ToString(), "")
            TextBox9.Text = If(row.Cells("Note").Value?.ToString(), "")

            'inserisco il paziente nel riquadro dei trattamenti
            Label21.Text = TextBox2.Text & " " & TextBox3.Text
            Label83.Text = TextBox4.Text
            CaricoDatiPratiche()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TextBox4.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        ComboBox1.Text = ""
        MaskedTextBox1.Text = ""
        ComboBox2.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        CheckBox1.Checked = False
        TextBox8.Text = ""
        TextBox9.Text = ""
        Label21.Text = ""
        Label83.Text = ""
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged

        Button3.Visible = True
        Button10.Visible = False
        TextBox16.Text = ""

        Select Case ComboBox3.SelectedIndex
            Case 0
                ' TSO
                'MessageBox.Show("Hai selezionato l'indice 0")
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                GroupBoxTSO.Visible = True
                GroupBoxTSOE.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxCessazione.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTrasferimento.Visible = False
            Case 1
                ' ASO
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                GroupBoxASO.Visible = True
                GroupBoxTSO.Visible = False
                GroupBoxTSOE.Visible = False
                GroupBoxCessazione.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTrasferimento.Visible = False
            Case 2
                ' TSOE
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                GroupBoxTSO.Visible = False
                GroupBoxTSOE.Visible = True
                GroupBoxCessazione.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTrasferimento.Visible = False
            Case 3
                ' CESSAZIONE
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                GroupBoxCessazione.Visible = True
                GroupBoxTSO.Visible = False
                GroupBoxTSOE.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTrasferimento.Visible = False
            Case 4
                ' PROROGA
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                GroupBoxCessazione.Visible = False
                GroupBoxTSO.Visible = False
                GroupBoxTSOE.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxProroga.Visible = True
                GroupBoxTrasferimento.Visible = False
            Case 5
                ' TRASFERIMENTO
                For Each ctrl As Control In GroupBoxTSO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxASO.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTSOE.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxCessazione.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxTrasferimento.Controls
                    ResetControl(ctrl)
                Next

                For Each ctrl As Control In GroupBoxProroga.Controls
                    ResetControl(ctrl)
                Next

                MessageBox.Show("Ricorda di Cambiare L'ospedale di Destinazione")
                GroupBoxCessazione.Visible = False
                GroupBoxTSO.Visible = False
                GroupBoxTSOE.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTrasferimento.Visible = True
            Case Else
                ' Azione per valori fuori dall'intervallo 0–5
        End Select
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        AggiungiPratica()
    End Sub

    Sub AggiungiPratica()


        Try
            conn.Open()
            ' Recupera l'ultimo ID salvato nella tabella tblPratica
            Dim maxIdCmd As New OleDb.OleDbCommand("SELECT MAX(ID) FROM [tblPratica]", conn)
            Dim maxId As Object = maxIdCmd.ExecuteScalar()
            Dim newIdAnagrafe As Integer = If(IsDBNull(maxId), 1, CInt(maxId) + 1)

            'Dim ultimoId As Integer ' = 0
            'Dim cmdUltimoId As New OleDbCommand("SELECT MAX(ID) FROM [tblPratica]", conn)
            'Dim result = cmdUltimoId.ExecuteScalar()
            'If Not IsDBNull(result) Then
            'ultimoId = Convert.ToInt32(result)
            'End If

            ' Incrementa l'ID per il nuovo record
            'Dim nuovoId As Integer = ultimoId + 1

            Select Case ComboBox3.SelectedIndex
                Case 0 ' TSO
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "1")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataPropTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraPropTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", MedicoConvTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DataConvTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", OraConvTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox13.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataEsecTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraEsecTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadTSO.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoTSO.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DBNull.Value) 'DataNotTSO.Text
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", If(String.IsNullOrWhiteSpace(RgConvTSO.Text), DBNull.Value, RgConvTSO.Text))
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

                Case 1 ' ASO
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "2")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataCertASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraCertASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", "")
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox11.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataValASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraValASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadASO.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoASO.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", "")
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", RgConvASO.Text)
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

                Case 2 ' TSOE
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "3")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataPropTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraPropTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", "")
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox15.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataEsecTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraEsecTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoTSOE.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", "")
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DataNotTSOE.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", RgConvTSOE.Text)
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

                Case 3 ' Cessazione
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "4")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataCertCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraCertCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", "")
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox19.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoCess.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", TSOCessato.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DataNotCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DataTSOdaCess.Text)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", RgConvCess.Text)
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

                Case 4 ' Proroga
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "5")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataCertProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraCertProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", "")
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox12.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataDecProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraDecProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoProroga.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", TSOProrogato.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DataNotProroga.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DataTSOProrogato.Text)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", RgConvProroga.Text)
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

                Case 5 ' Trasferimento
                    Dim cmdInserimento As New OleDbCommand("INSERT INTO [tblPratica] (`id`, `Prot`, `Tipo`, `MedicoProp`, `DataProposta`, `OraProposta`, `MedicoConv`, `DataConvalida`, `OraConvalida`, `Ospedale`, `DataEsecuzione`, `OraEsecuzione`, `Paziente`, `DataScadenza`, `Concluso`, `TsoProrCessRif`, `DataNotifica`, `DataTsoPror`, `RgConvalida`) VALUES (@ID, @Prot, @Tipo, @MedicoProp, @DataProposta, @OraProposta, @MedicoConv, @DataConvalida, @OraConvalida, @Ospedale, @DataEsecuzione, @OraEsecuzione, @Paziente, @DataScadenza, @Concluso, @TsoProrCessRif, @DataNotifica, @DataTsoPror, @RgConvalida)", conn)
                    cmdInserimento.Parameters.AddWithValue("@ID", newIdAnagrafe)
                    cmdInserimento.Parameters.AddWithValue("@Prot", TextBox17.Text)
                    cmdInserimento.Parameters.AddWithValue("@Tipo", "6")
                    cmdInserimento.Parameters.AddWithValue("@MedicoProp", MedicoPropTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataProposta", DataRichTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraProposta", OraRichTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@MedicoConv", "")
                    cmdInserimento.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                    cmdInserimento.Parameters.AddWithValue("@Ospedale", TextBox18.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataEsecuzione", DataTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@OraEsecuzione", OraTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@Paziente", Label83.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataScadenza", DataScadTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@Concluso", If(CheckConclusoTrasf.Checked, True, False))
                    cmdInserimento.Parameters.AddWithValue("@TsoProrCessRif", TSOdaTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataNotifica", DataNotTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@DataTsoPror", DataTSOdaTrasf.Text)
                    cmdInserimento.Parameters.AddWithValue("@RgConvalida", RgConvTrasf.Text)
                    TextBox16.Text = newIdAnagrafe.ToString()
                    cmdInserimento.ExecuteNonQuery()

            End Select

            MessageBox.Show("Dati salvati con successo!")

        Catch ex As Exception
            MessageBox.Show("Errore durante il salvataggio: " & ex.Message)
            TextBox16.Text = ""
        Finally

        End Try
        conn.Close()
    End Sub

    Private Sub DataCertASO_DoubleClick(sender As Object, e As EventArgs) Handles DataCertASO.DoubleClick
        If DataCertASO.Text <> "" Then
            DataCertASO.Text = Today
        End If
    End Sub

    Private Sub DataCertCess_DoubleClick(sender As Object, e As EventArgs) Handles DataCertCess.DoubleClick
        If DataCertCess.Text <> "" Then
            DataCertCess.Text = Today
        End If
    End Sub

    Private Sub DataCertProroga_DoubleClick(sender As Object, e As EventArgs) Handles DataCertProroga.DoubleClick
        If DataCertProroga.Text <> "" Then
            DataCertProroga.Text = Today
        End If
    End Sub

    Private Sub DataCess_DoubleClick(sender As Object, e As EventArgs) Handles DataCess.DoubleClick
        If DataCess.Text <> "" Then
            DataCess.Text = Today
        End If
    End Sub

    Private Sub DataConvTSO_DoubleClick(sender As Object, e As EventArgs) Handles DataConvTSO.DoubleClick
        If DataConvTSO.Text <> "" Then
            DataConvTSO.Text = Today
        End If
    End Sub

    Private Sub DataDecProroga_DoubleClick(sender As Object, e As EventArgs) Handles DataDecProroga.DoubleClick
        If DataDecProroga.Text <> "" Then
            DataDecProroga.Text = Today
        End If
    End Sub

    Private Sub DataEsecTSO_DoubleClick(sender As Object, e As EventArgs) Handles DataEsecTSO.DoubleClick
        If DataEsecTSO.Text <> "" Then
            DataEsecTSO.Text = Today
        End If
    End Sub

    Private Sub DataEsecTSOE_DoubleClick(sender As Object, e As EventArgs) Handles DataEsecTSOE.DoubleClick
        If DataEsecTSOE.Text <> "" Then
            DataEsecTSOE.Text = Today
        End If
    End Sub

    Private Sub DataNotASO_DoubleClick(sender As Object, e As EventArgs) Handles DataNotASO.DoubleClick
        If DataNotASO.Text <> "" Then
            DataNotASO.Text = Today
        End If
    End Sub

    Private Sub DataNotCess_DoubleClick(sender As Object, e As EventArgs) Handles DataNotCess.DoubleClick
        If DataNotCess.Text <> "" Then
            DataNotCess.Text = Today
        End If
    End Sub

    Private Sub DataNotProroga_DoubleClick(sender As Object, e As EventArgs) Handles DataNotProroga.DoubleClick
        If DataNotProroga.Text <> "" Then
            DataNotProroga.Text = Today
        End If
    End Sub

    Private Sub DataNotTrasf_DoubleClick(sender As Object, e As EventArgs) Handles DataNotTrasf.DoubleClick
        If DataNotTrasf.Text <> "" Then
            DataNotTrasf.Text = Today
        End If
    End Sub

    Private Sub DataNotTSO_DoubleClick(sender As Object, e As EventArgs) Handles DataNotTSO.DoubleClick
        If DataNotTSO.Text <> "" Then
            DataNotTSO.Text = Today
        End If
    End Sub

    Private Sub DataNotTSOE_DoubleClick(sender As Object, e As EventArgs) Handles DataNotTSOE.DoubleClick
        If DataNotTSOE.Text <> "" Then
            DataNotTSOE.Text = Today
        End If
    End Sub

    Private Sub DataPropTSO_DoubleClick(sender As Object, e As EventArgs) Handles DataPropTSO.DoubleClick
        If DataPropTSO.Text <> "" Then
            DataPropTSO.Text = Today
        End If
    End Sub

    Private Sub DataPropTSOE_DoubleClick(sender As Object, e As EventArgs) Handles DataPropTSOE.DoubleClick
        If DataPropTSOE.Text <> "" Then
            DataPropTSOE.Text = Today
        End If
    End Sub

    Private Sub DataRichTrasf_DoubleClick(sender As Object, e As EventArgs) Handles DataRichTrasf.DoubleClick
        If DataRichTrasf.Text <> "" Then
            DataRichTrasf.Text = Today
        End If
    End Sub

    Private Sub DataTrasf_DoubleClick(sender As Object, e As EventArgs) Handles DataTrasf.DoubleClick
        If DataTrasf.Text <> "" Then
            DataTrasf.Text = Today
        End If
    End Sub

    Private Sub DataConvTSO_Leave(sender As Object, e As EventArgs) Handles DataConvTSO.Leave
        If Not String.IsNullOrEmpty(DataConvTSO.Text) Then
            Dim dataOriginale As DateTime
            If DateTime.TryParse(DataConvTSO.Text, dataOriginale) Then
                ' Aggiungi 7 giorni alla data originale
                Dim dataModificata As DateTime = dataOriginale.AddDays(7)

                ' Assegna il risultato a una TextBox o utilizzalo nel codice
                DataScadTSO.Text = dataModificata.ToString("dd/MM/yyyy") ' Formatta come preferisci
            Else
                MessageBox.Show("Il valore inserito non è una data valida.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("Il campo DataConvTSO è vuoto.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub DataCertASO_Leave(sender As Object, e As EventArgs) Handles DataCertASO.Leave
        If Not String.IsNullOrEmpty(DataConvTSO.Text) Then
            Dim dataOriginale As DateTime
            If DateTime.TryParse(DataCertASO.Text, dataOriginale) Then
                ' Aggiungi 7 giorni alla data originale
                Dim dataModificata As DateTime = dataOriginale.AddDays(2)

                ' Assegna il risultato a una TextBox o utilizzalo nel codice
                DataScadASO.Text = dataModificata.ToString("dd/MM/yyyy") ' Formatta come preferisci
            Else
                MessageBox.Show("Il valore inserito non è una data valida.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("Il campo DataCertASO è vuoto.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        DataValASO.Text = DataCertASO.Text
    End Sub

    Private Sub OraCertASO_Leave(sender As Object, e As EventArgs) Handles OraCertASO.Leave
        If OraCertASO.Text <> "" Then
            OraValASO.Text = OraCertASO.Text
        Else
            OraValASO.Text = ""
        End If
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView2.Rows(e.RowIndex)

            If row.Cells("Tipo").Value IsNot Nothing Then

                Button3.Visible = False
                Button10.Visible = True

                Dim tipo As String = row.Cells("Tipo").Value.ToString()

                If tipo = "1" Then 'TSO

                    GroupBoxTSO.Visible = True
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = False

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 0
                    MedicoPropTSO.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataPropTSO.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraPropTSO.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    MedicoConvTSO.Text = If(row.Cells("MedicoConv").Value?.ToString(), "")
                    DataConvTSO.Text = If(row.Cells("DataConvalida").Value?.ToString(), "")
                    OraConvTSO.Text = If(row.Cells("OraConvalida").Value?.ToString(), "")
                    TextBox13.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataEsecTSO.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraEsecTSO.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadTSO.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoTSO.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    DataNotTSO.Text = If(row.Cells("DataNotifica").Value?.ToString(), "")
                    RgConvTSO.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")

                ElseIf tipo = "2" Then 'ASO

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = True
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = False

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 1
                    MedicoPropASO.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataCertASO.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraCertASO.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    TextBox11.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataValASO.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraValASO.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadASO.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoASO.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    RgConvASO.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")

                ElseIf tipo = "3" Then 'TSOE

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = True

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 2
                    MedicoPropTSOE.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataPropTSOE.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraPropTSOE.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    TextBox15.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataEsecTSOE.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraEsecTSOE.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadTSOE.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoTSOE.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    DataNotTSOE.Text = If(row.Cells("DataNotifica").Value?.ToString(), "")
                    RgConvTSOE.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")

                ElseIf tipo = "4" Then 'Cessazione

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = True
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = False

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 3
                    MedicoPropCess.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataCertCess.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraCertCess.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    TextBox19.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataCess.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraCess.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadCess.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoCess.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    DataNotCess.Text = If(row.Cells("DataNotifica").Value?.ToString(), "")
                    RgConvCess.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")
                    TSOCessato.Text = If(row.Cells("TsoProrCessRif").Value?.ToString(), "")
                    DataTSOdaCess.Text = If(row.Cells("DataTsoPror").Value?.ToString(), "")

                ElseIf tipo = "5" Then 'Proroga

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = True
                    GroupBoxTSOE.Visible = False

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 4
                    MedicoPropProroga.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataCertProroga.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraCertProroga.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    TextBox12.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataDecProroga.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraDecProroga.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadProroga.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoProroga.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    DataNotProroga.Text = If(row.Cells("DataNotifica").Value?.ToString(), "")
                    RgConvProroga.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")
                    TSOProrogato.Text = If(row.Cells("TsoProrCessRif").Value?.ToString(), "")
                    DataTSOProrogato.Text = If(row.Cells("DataTsoPror").Value?.ToString(), "")

                ElseIf tipo = "6" Then 'Trasferimento

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = True
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = False

                    TextBox16.Text = If(row.Cells("id").Value?.ToString(), "")
                    TextBox17.Text = If(row.Cells("Prot").Value?.ToString(), "")
                    ComboBox3.SelectedIndex = 5
                    MedicoPropTrasf.Text = If(row.Cells("MedicoProp").Value?.ToString(), "")
                    DataRichTrasf.Text = If(row.Cells("DataProposta").Value?.ToString(), "")
                    OraRichTrasf.Text = If(row.Cells("OraProposta").Value?.ToString(), "")
                    TextBox18.Text = If(row.Cells("Ospedale").Value?.ToString(), "")
                    DataTrasf.Text = If(row.Cells("DataEsecuzione").Value?.ToString(), "")
                    OraTrasf.Text = If(row.Cells("OraEsecuzione").Value?.ToString(), "")
                    Label83.Text = If(row.Cells("Paziente").Value?.ToString(), "")
                    DataScadTrasf.Text = If(row.Cells("DataScadenza").Value?.ToString(), "")
                    CheckConclusoTrasf.Checked = If(row.Cells("Concluso").Value IsNot Nothing, CBool(row.Cells("Concluso").Value), False)
                    DataNotTrasf.Text = If(row.Cells("DataNotifica").Value?.ToString(), "")
                    RgConvTrasf.Text = If(row.Cells("RgConvalida").Value?.ToString(), "")
                    TSOdaTrasf.Text = If(row.Cells("TsoProrCessRif").Value?.ToString(), "")
                    DataTSOdaTrasf.Text = If(row.Cells("DataTsoPror").Value?.ToString(), "")

                Else ' Se il valore non è né "1" né "2", nascondi entrambe (opzionale)

                    GroupBoxTSO.Visible = False
                    GroupBoxASO.Visible = False
                    GroupBoxCessazione.Visible = False
                    GroupBoxTrasferimento.Visible = False
                    GroupBoxProroga.Visible = False
                    GroupBoxTSOE.Visible = False

                End If
            Else
                ' Se il valore è Nothing, nascondi entrambe (opzionale)
                GroupBoxTSO.Visible = False
                GroupBoxASO.Visible = False
                GroupBoxCessazione.Visible = False
                GroupBoxTrasferimento.Visible = False
                GroupBoxProroga.Visible = False
                GroupBoxTSOE.Visible = False

            End If

        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        AggiornaPratica()
    End Sub

    Sub AggiornaPratica()

        Try
            conn.Open()

            'Dim ultimoId As Integer ' = 0
            'Dim cmdUltimoId As New OleDbCommand("SELECT MAX(ID) FROM [tblPratica]", conn)
            'Dim result = cmdUltimoId.ExecuteScalar()
            'If Not IsDBNull(result) Then
            'ultimoId = Convert.ToInt32(result)
            'End If

            ' Incrementa l'ID per il nuovo record
            'Dim nuovoId As Integer = ultimoId + 1

            Select Case ComboBox3.SelectedIndex
                Case 0 ' TSO

                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "1")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataPropTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraPropTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", MedicoConvTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DataConvTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", OraConvTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox13.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataEsecTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraEsecTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoTSO.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DataNotTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvTSO.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Assumendo che TextBox16 contenga l'ID

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


                Case 1 ' ASO
                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "2")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropASO.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataCertASO.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraCertASO.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", "")
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox11.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataValASO.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraValASO.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadASO.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoASO.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvASO.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Usa l'ID dalla TextBox16

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


                Case 2 ' TSOE
                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "3")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataPropTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraPropTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", "")
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox15.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataEsecTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraEsecTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoTSOE.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", "")
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DataNotTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvTSOE.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Assumendo che TextBox16 contenga l'ID

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


                Case 3 ' Cessazione
                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "4")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropCess.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataCertCess.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraCertCess.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", "")
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox19.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataCess.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraCess.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadCess.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoCess.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", TSOCessato.Text)
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DataNotCess.Text)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DataTSOdaCess.Text)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvCess.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Assumendo che TextBox16 contenga l'ID

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


                Case 4 ' Proroga
                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "5")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataCertProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraCertProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", "")
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox12.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataDecProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraDecProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoProroga.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", TSOProrogato.Text)
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DataNotProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DataTSOProrogato.Text)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvProroga.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Assumendo che TextBox16 contenga l'ID

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


                Case 5 ' Trasferimento
                    Try
                        ' Apri la connessione, se non già aperta
                        If conn.State = ConnectionState.Closed Then
                            conn.Open()
                        End If

                        ' Creazione del comando per l'aggiornamento
                        Dim cmdModifica As New OleDbCommand("UPDATE [tblPratica] SET `Prot` = @Prot, `Tipo` = @Tipo, `MedicoProp` = @MedicoProp, `DataProposta` = @DataProposta, `OraProposta` = @OraProposta, `MedicoConv` = @MedicoConv, `DataConvalida` = @DataConvalida, `OraConvalida` = @OraConvalida, `Ospedale` = @Ospedale, `DataEsecuzione` = @DataEsecuzione, `OraEsecuzione` = @OraEsecuzione, `Paziente` = @Paziente, `DataScadenza` = @DataScadenza, `Concluso` = @Concluso, `TsoProrCessRif` = @TsoProrCessRif, `DataNotifica` = @DataNotifica, `DataTsoPror` = @DataTsoPror, `RgConvalida` = @RgConvalida WHERE `id` = @ID", conn)

                        ' Aggiunta dei parametri
                        cmdModifica.Parameters.AddWithValue("@Prot", TextBox17.Text)
                        cmdModifica.Parameters.AddWithValue("@Tipo", "6")
                        cmdModifica.Parameters.AddWithValue("@MedicoProp", MedicoPropTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@DataProposta", DataRichTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@OraProposta", OraRichTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@MedicoConv", "")
                        cmdModifica.Parameters.AddWithValue("@DataConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@OraConvalida", DBNull.Value)
                        cmdModifica.Parameters.AddWithValue("@Ospedale", TextBox18.Text)
                        cmdModifica.Parameters.AddWithValue("@DataEsecuzione", DataTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@OraEsecuzione", OraTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@Paziente", Label83.Text)
                        cmdModifica.Parameters.AddWithValue("@DataScadenza", DataScadTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@Concluso", If(CheckConclusoTrasf.Checked, True, False))
                        cmdModifica.Parameters.AddWithValue("@TsoProrCessRif", TSOdaTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@DataNotifica", DataNotTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@DataTsoPror", DataTSOdaTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@RgConvalida", RgConvTrasf.Text)
                        cmdModifica.Parameters.AddWithValue("@ID", TextBox16.Text) ' Assumendo che TextBox16 contenga l'ID

                        ' Esecuzione del comando
                        cmdModifica.ExecuteNonQuery()

                        ' Messaggio di conferma
                        MessageBox.Show("Modifica effettuata con successo.", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Gestione degli errori
                        MessageBox.Show("Errore durante la modifica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        ' Chiudi la connessione, se necessario
                        If conn.State = ConnectionState.Open Then
                            conn.Close()
                        End If
                    End Try


            End Select

            MessageBox.Show("Dati salvati con successo!")

        Catch ex As Exception
            MessageBox.Show("Errore durante il salvataggio: " & ex.Message)
            TextBox16.Text = ""
        Finally

        End Try
        conn.Close()
    End Sub

    Public Sub GeneraDocumento(fileModello As String, fileOutput As String, dati As Dictionary(Of String, String))
        ' Copia il file modello nel file di output
        File.Copy(fileModello, fileOutput, True)

        ' Crea il processore per il documento
        Using outputDocument As New TemplateProcessor(fileOutput)
            ' Configura il processore per rimuovere i controlli di contenuto
            outputDocument.SetRemoveContentControls(True)

            ' Prepara i dati per i segnaposto
            Dim values As New Content()
            For Each kvp In dati
                values.Fields.Add(New FieldContent(kvp.Key, kvp.Value))
            Next

            ' Popola il documento con i dati
            outputDocument.FillContent(values)
            outputDocument.SaveChanges()
        End Using

    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Select Case ComboBox3.SelectedIndex

            Case 0 'TSO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSO_Cesena.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"DataProposta", DataPropTSO.Text},
                    {"MedicoProp", MedicoPropTSO.Text},
                    {"DataProp", DataPropTSO.Text},
                    {"Ore", OraPropTSO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text},
                    {"DataConvalida", DataConvTSO.Text},
                    {"OraConvalida", OraConvTSO.Text},
                    {"MedicoConv", MedicoConvTSO.Text},
                    {"Ospedale", TextBox13.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 1 'ASO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\ASO_Cesena.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_ASO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertASO.Text},
                    {"Medico", MedicoPropASO.Text},
                    {"DataProp", DataCertASO.Text},
                    {"OraProp", OraCertASO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 2 ' TSOE
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOE.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOE.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data2", DataPropTSOE.Text},
                    {"Medico", MedicoPropTSOE.Text},
                    {"Proposta", DataPropTSOE.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 3 ' Cessazione
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOC_Cesena.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOC.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertCess.Text},
                    {"Cognome", Label21.Text},
                    {"ProtRif", TSOCessato.Text},
                    {"DataRif", DataTSOdaCess.Text},
                    {"Residenza", ComboBox2.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 4 ' Proroga
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOP.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOP.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertProroga.Text},
                    {"ProtTSO", TSOProrogato.Text},
                    {"DataTSO", DataTSOProrogato.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Decorrenza", DataDecProroga.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 5 ' Trasferimento
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOT.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOT.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataRichTrasf.Text},
                    {"Cognome", Label21.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text},
                    {"Ospedale", TextBox18.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

        End Select

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        Select Case ComboBox3.SelectedIndex

            Case 0 'TSO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSO_Montiano.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"DataProposta", DataPropTSO.Text},
                    {"MedicoProp", MedicoPropTSO.Text},
                    {"DataProp", DataPropTSO.Text},
                    {"Ore", OraPropTSO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text},
                    {"DataConvalida", DataConvTSO.Text},
                    {"OraConvalida", OraConvTSO.Text},
                    {"MedicoConv", MedicoConvTSO.Text},
                    {"Ospedale", TextBox13.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 1 'ASO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\ASO_Montiano.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_ASO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertASO.Text},
                    {"Medico", MedicoPropASO.Text},
                    {"DataProp", DataCertASO.Text},
                    {"OraProp", OraCertASO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 2 ' TSOE
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOE.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOE.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data2", DataPropTSOE.Text},
                    {"Medico", MedicoPropTSOE.Text},
                    {"Proposta", DataPropTSOE.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 3 ' Cessazione
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOC_Montiano.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOC.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertCess.Text},
                    {"Cognome", Label21.Text},
                    {"ProtRif", TSOCessato.Text},
                    {"DataRif", DataTSOdaCess.Text},
                    {"Residenza", ComboBox2.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 4 ' Proroga
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOP.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOP.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertProroga.Text},
                    {"ProtTSO", TSOProrogato.Text},
                    {"DataTSO", DataTSOProrogato.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Decorrenza", DataDecProroga.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 5 ' Trasferimento
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOT.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOT.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataRichTrasf.Text},
                    {"Cognome", Label21.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text},
                    {"Ospedale", TextBox18.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text},
                    {"Cognome", Label21.Text},
                    {"Ospedale", TextBox18.Text},
                    {"Ospedale", TextBox18.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

        End Select

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Select Case ComboBox3.SelectedIndex

            Case 0 'TSO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSO_MercatoSaraceno.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"DataProposta", DataPropTSO.Text},
                    {"MedicoProp", MedicoPropTSO.Text},
                    {"DataProp", DataPropTSO.Text},
                    {"Ore", OraPropTSO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text},
                    {"DataConvalida", DataConvTSO.Text},
                    {"OraConvalida", OraConvTSO.Text},
                    {"MedicoConv", MedicoConvTSO.Text},
                    {"Ospedale", TextBox13.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 1 'ASO
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\ASO_MercatoSaraceno.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_ASO.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertASO.Text},
                    {"Medico", MedicoPropASO.Text},
                    {"DataProp", DataCertASO.Text},
                    {"OraProp", OraCertASO.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 2 ' TSOE
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOE.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOE.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data2", DataPropTSOE.Text},
                    {"Medico", MedicoPropTSOE.Text},
                    {"Proposta", DataPropTSOE.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"Nazionalità", TextBox7.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 3 ' Cessazione
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOC_MercatoSaraceno.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOC.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertCess.Text},
                    {"Cognome", Label21.Text},
                    {"ProtRif", TSOCessato.Text},
                    {"DataRif", DataTSOdaCess.Text},
                    {"Residenza", ComboBox2.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 4 ' Proroga
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOP.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOP.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataCertProroga.Text},
                    {"ProtTSO", TSOProrogato.Text},
                    {"DataTSO", DataTSOProrogato.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Decorrenza", DataDecProroga.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case 5 ' Trasferimento
                Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\TSOT.docx" ' File modello con segnaposto
                Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_TSOT.docx" ' File generato

                ' Dati per sostituire i segnaposto
                Dim dati As New Dictionary(Of String, String) From {
                    {"Protocollo", TextBox17.Text},
                    {"Data", DataRichTrasf.Text},
                    {"Cognome", Label21.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text},
                    {"Ospedale", TextBox18.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text},
                    {"Cognome", Label21.Text},
                    {"Ospedale", TextBox18.Text},
                    {"Ospedale", TextBox18.Text},
                    {"Cognome", Label21.Text},
                    {"Nascita", ComboBox1.Text},
                    {"DataNascita", MaskedTextBox1.Text},
                    {"Residenza", ComboBox2.Text},
                    {"Indirizzo", TextBox5.Text},
                    {"Domicilio", TextBox6.Text},
                    {"ProtTSO", TSOdaTrasf.Text},
                    {"DataTSO", DataTSOdaTrasf.Text}
                }

                ' Genera il documento
                GeneraDocumento(fileModello, fileOutput, dati)
                MessageBox.Show("Documento generato con successo: " & fileOutput)

                ' Aprire il file in Word
                Try
                    Process.Start(fileOutput)
                Catch ex As Exception
                    MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

        End Select

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\Sindaco.docx" ' File modello con segnaposto
        Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_Sindaco.docx" ' File generato

        ' Dati per sostituire i segnaposto
        Dim dati As New Dictionary(Of String, String) From {
            {"ProtocolloTSO", TextBox17.Text},
            {"Cognome", Label21.Text},
            {"Residenza", ComboBox2.Text},
            {"DataProp", DataPropTSO.Text},
            {"Nascita", ComboBox1.Text},
            {"DataNascita", MaskedTextBox1.Text},
            {"Indirizzo", TextBox5.Text},
            {"Domicilio", TextBox6.Text}
        }

        ' Genera il documento
        GeneraDocumento(fileModello, fileOutput, dati)
        MessageBox.Show("Documento generato con successo: " & fileOutput)

        ' Aprire il file in Word
        Try
            Process.Start(fileOutput)
        Catch ex As Exception
            MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\Armi.docx" ' File modello con segnaposto
        Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_Armi.docx" ' File generato

        ' Dati per sostituire i segnaposto
        Dim dati As New Dictionary(Of String, String) From {
            {"Protocollo", TextBox17.Text},
            {"Cognome", Label21.Text},
            {"Nazionalità", TextBox7.Text},
            {"DataProp", DataPropTSO.Text},
            {"Residenza", ComboBox2.Text},
            {"Nascita", ComboBox1.Text},
            {"DataNascita", MaskedTextBox1.Text},
            {"Indirizzo", TextBox5.Text}
        }

        ' Genera il documento
        GeneraDocumento(fileModello, fileOutput, dati)
        MessageBox.Show("Documento generato con successo: " & fileOutput)

        ' Aprire il file in Word
        Try
            Process.Start(fileOutput)
        Catch ex As Exception
            MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim fileModello = System.Windows.Forms.Application.StartupPath & "\Stampe\Straniero.docx" ' File modello con segnaposto
        Dim fileOutput = System.Windows.Forms.Application.StartupPath & "\Output\" & TextBox16.Text & "_Straniero.docx" ' File generato

        ' Dati per sostituire i segnaposto
        Dim dati As New Dictionary(Of String, String) From {
            {"Protocollo", TextBox17.Text},
            {"Cognome", Label21.Text},
            {"Nazionalità", TextBox7.Text},
            {"DataProp", DataPropTSO.Text},
            {"Residenza", ComboBox2.Text},
            {"Nascita", ComboBox1.Text},
            {"DataNascita", MaskedTextBox1.Text},
            {"Indirizzo", TextBox5.Text}
        }

        ' Genera il documento
        GeneraDocumento(fileModello, fileOutput, dati)
        MessageBox.Show("Documento generato con successo: " & fileOutput)

        ' Aprire il file in Word
        Try
            Process.Start(fileOutput)
        Catch ex As Exception
            MessageBox.Show("Impossibile aprire il file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class