Imports System.Data.Sql
Imports System.Data.OleDb
Imports System.Windows.Forms.VisualStyles
Imports System.Reflection.Emit

Public Class Form1
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Amadei.accdb")
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Amadei.accdb"
    Dim dr As OleDbDataReader

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conn.Open()
            Label1.ForeColor = Color.Green
            Label1.Text = "DB Connesso"

        Catch ex As Exception
            Label1.ForeColor = Color.Red
            Label1.Text = "DB Disconnesso"
        End Try
        conn.Close()
        CaricoDati()
        Calcola()
        DateTimePicker1.Value = DateTime.Today
        DateTimePicker2.Checked = False
        DataGridView1.Columns("Paese").Visible = False
    End Sub

    Sub Calcola()
        Dim SommaAcquisti As Double = 0#
        For Each row As DataGridViewRow In DataGridView1.Rows
            SommaAcquisti += row.Cells(6).Value
        Next
        Label21.Text = SommaAcquisti.ToString("€ ###,###,###.00")

        Dim SommaVendite As Double = 0#
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells(8).Value IsNot Nothing Then
                Dim valore As String = row.Cells(8).Value.ToString().Trim()
                If String.IsNullOrEmpty(valore) Then
                    SommaVendite += 0
                Else
                    valore = valore.Replace("€", "").Replace(".", "").Trim()

                    Dim valoreNumerico As Double
                    If Double.TryParse(valore, valoreNumerico) Then
                        SommaVendite += valoreNumerico
                    Else
                        SommaVendite += 0
                    End If
                End If
            Else
                SommaVendite += 0
            End If
        Next
        Label20.Text = SommaVendite.ToString("€ ###,###,###.00")

        Dim SommaGuadagni As Double = 0#

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells(9).Value IsNot Nothing Then
                Dim valore As String = row.Cells(9).Value.ToString().Trim()
                If String.IsNullOrEmpty(valore) Then
                    SommaGuadagni += 0
                Else
                    valore = valore.Replace("€", "").Replace(" ", "").Replace(".", "")
                    Dim valoreNumerico As Double
                    If Double.TryParse(valore, valoreNumerico) Then
                        SommaGuadagni += valoreNumerico
                    Else
                        SommaGuadagni += 0
                    End If
                End If
            Else
                SommaGuadagni += 0
            End If
        Next
        Label19.Text = SommaGuadagni.ToString("€ ###,###,###.00")
    End Sub

    Sub CaricoDati()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim cmd As New OleDb.OleDbCommand("Select * from [Collezioni] ORDER BY [ID] ASC", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        DateTimePicker1.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub DateTimePicker2_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker2.ValueChanged
        DateTimePicker2.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = " "
    End Sub

    Private Sub TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox3.KeyPress
        ' Controlla se il carattere digitato è un punto (.)
        If e.KeyChar = "."c Then
            ' Sostituisci il punto con una virgola
            e.KeyChar = ","c
        End If

        ' Permetti solo numeri, la virgola, e il tasto backspace
        If Not (Char.IsDigit(e.KeyChar) OrElse e.KeyChar = ","c OrElse e.KeyChar = ChrW(Keys.Back)) Then
            e.Handled = True
        End If
        ' Permetti solo caratteri numerici, il punto decimale e il backspace
        If Not (Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "." OrElse e.KeyChar = "," OrElse e.KeyChar = ChrW(Keys.Back)) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBox3_Leave(sender As Object, e As EventArgs) Handles TextBox3.Leave
        Try
            ' Rimuovi eventuali spazi o caratteri non numerici
            Dim inputTesto As String = TextBox3.Text.Trim()

            ' Controlla se il valore è un numero valido
            If Decimal.TryParse(inputTesto, Globalization.NumberStyles.Currency, Globalization.CultureInfo.CurrentCulture, Nothing) Then
                ' Converte il valore e lo formatta come valuta
                Dim valore As Decimal = Convert.ToDecimal(inputTesto)
                TextBox3.Text = valore.ToString("€ #,##0.00") ' Formatta come valuta
            Else
                ' Input non valido, svuota il controllo
                TextBox3.Text = ""
            End If
        Catch ex As Exception
            ' Gestisci eventuali errori inaspettati
            TextBox3.Text = ""
        End Try
        CalcolaGuadagno()
    End Sub

    Private Sub TextBox4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox4.KeyPress
        ' Controlla se il carattere digitato è un punto (.)
        If e.KeyChar = "."c Then
            ' Sostituisci il punto con una virgola
            e.KeyChar = ","c
        End If

        ' Permetti solo numeri, la virgola, e il tasto backspace
        If Not (Char.IsDigit(e.KeyChar) OrElse e.KeyChar = ","c OrElse e.KeyChar = ChrW(Keys.Back)) Then
            e.Handled = True
        End If
        ' Permetti solo caratteri numerici, il punto decimale e il backspace
        If Not (Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "." OrElse e.KeyChar = "," OrElse e.KeyChar = ChrW(Keys.Back)) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBox4_Leave(sender As Object, e As EventArgs) Handles TextBox4.Leave
        Try
            ' Rimuovi eventuali spazi o caratteri non numerici
            Dim inputTesto As String = TextBox4.Text.Trim()

            ' Controlla se il valore è un numero valido
            If Decimal.TryParse(inputTesto, Globalization.NumberStyles.Currency, Globalization.CultureInfo.CurrentCulture, Nothing) Then
                ' Converte il valore e lo formatta come valuta
                Dim valore As Decimal = Convert.ToDecimal(inputTesto)
                TextBox4.Text = valore.ToString("€ #,##0.00") ' Formatta come valuta
            Else
                ' Input non valido, svuota il controllo
                TextBox4.Text = ""
            End If
        Catch ex As Exception
            ' Gestisci eventuali errori inaspettati
            TextBox4.Text = ""
        End Try
    End Sub
    Sub CalcolaGuadagno()
        If TextBox3.Text <> "" AndAlso TextBox4.Text <> "" Then
            TextBox5.Text = TextBox3.Text - TextBox4.Text
            ' Cambia il colore in base alla differenza
            If TextBox5.Text > 0 Then
                TextBox5.BackColor = Color.LightGreen
            ElseIf TextBox5.Text < 0 Then
                TextBox5.BackColor = Color.LightCoral
            Else
                TextBox5.BackColor = Color.LightYellow
            End If
        End If

        Try
            ' Rimuovi eventuali spazi o caratteri non numerici
            Dim inputTesto As String = TextBox5.Text.Trim()

            ' Controlla se il valore è un numero valido
            If Decimal.TryParse(inputTesto, Globalization.NumberStyles.Currency, Globalization.CultureInfo.CurrentCulture, Nothing) Then
                ' Converte il valore e lo formatta come valuta
                Dim valore As Decimal = Convert.ToDecimal(inputTesto)
                TextBox5.Text = valore.ToString("€ #,##0.00") ' Formatta come valuta
            Else
                ' Input non valido, svuota il controllo
                TextBox5.Text = ""
            End If
        Catch ex As Exception
            ' Gestisci eventuali errori inaspettati
            TextBox5.Text = ""
        End Try
    End Sub

    Private Sub PictureBox11_Click(sender As Object, e As EventArgs) Handles PictureBox11.Click
        CalcolaGuadagno()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        conn.Open()

        Dim queryGetLastID As String = "SELECT MAX(ID) FROM Collezioni"
        Dim queryInsert As String = "INSERT INTO Collezioni (ID, Tipo, Classificazione, Nominativo, Paese, DataAcquisto, PrezzoAcquisto, DataVendita, PrezzoVendita, LinkCollezione, Guadagno) VALUES (@ID, @Tipo, @Classificazione, @Nominativo, @Paese, @DataAcquisto, @PrezzoAcquisto, @DataVendita, @PrezzoVendita, @LinkCollezione, @Guadagno)"

        ' Variabile per memorizzare l'ID da inserire
        Dim newID As Integer

        ' Preparazione della connessione
        Using connection As New OleDb.OleDbConnection(connString)
            ' Passo 1: Ottieni l'ultimo ID dal database
            Using commandGetLastID As New OleDb.OleDbCommand(queryGetLastID, connection)
                Try
                    connection.Open()
                    Dim lastID As Object = commandGetLastID.ExecuteScalar()

                    ' Se l'ID non esiste (prima riga della tabella), inizializza l'ID a 1
                    If IsDBNull(lastID) Then
                        newID = 1
                    Else
                        ' Incrementa l'ultimo ID di 1
                        newID = Convert.ToInt32(lastID) + 1
                    End If

                    ' Imposta l'ID nel Label11
                    Label11.Text = newID.ToString()
                Catch ex As Exception
                    MessageBox.Show("Errore nel recupero dell'ultimo ID: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End Try
            End Using

            ' Passo 2: Inserisci i nuovi dati con l'ID incrementato
            Using commandInsert As New OleDb.OleDbCommand(queryInsert, connection)
                Try
                    ' Aggiungi i parametri alla query
                    commandInsert.Parameters.AddWithValue("@ID", newID)
                    commandInsert.Parameters.AddWithValue("@Tipo", TextBox8.Text)
                    commandInsert.Parameters.AddWithValue("@Classificazione", TextBox1.Text)
                    commandInsert.Parameters.AddWithValue("@Nominativo", TextBox2.Text)
                    commandInsert.Parameters.AddWithValue("@Paese", TextBox7.Text)
                    commandInsert.Parameters.AddWithValue("@DataAcquisto", DateTimePicker1.Value)
                    commandInsert.Parameters.AddWithValue("@PrezzoAcquisto", TextBox4.Text)
                    If DateTimePicker2.Checked Then
                        commandInsert.Parameters.AddWithValue("@DataVendita", DateTimePicker2.Value)
                    Else
                        commandInsert.Parameters.AddWithValue("@DataVendita", DBNull.Value)
                    End If
                    'commandInsert.Parameters.AddWithValue("@DataVendita", DateTimePicker2.Value)
                    commandInsert.Parameters.AddWithValue("@PrezzoVendita", TextBox3.Text)
                    commandInsert.Parameters.AddWithValue("@LinkCollezione", TextBox6.Text)
                    commandInsert.Parameters.AddWithValue("@Guadagno", TextBox5.Text)

                    ' Esegui l'inserimento
                    commandInsert.ExecuteNonQuery()
                    MessageBox.Show("Dati salvati con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    ' Gestione errori
                    MessageBox.Show("Errore durante il salvataggio: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
        conn.Close()
        CaricoDati()
        SvuotaCampi()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Label11.Text = If(row.Cells("ID").Value?.ToString(), "")
            TextBox8.Text = If(row.Cells("Tipo").Value?.ToString(), "")
            TextBox1.Text = If(row.Cells("Classificazione").Value?.ToString(), "")
            TextBox2.Text = If(row.Cells("Nominativo").Value?.ToString(), "")
            TextBox7.Text = If(row.Cells("Paese").Value?.ToString(), "")
            DateTimePicker1.Value = If(row.Cells("DataAcquisto").Value?.ToString(), "")
            TextBox4.Text = If(row.Cells("PrezzoAcquisto").Value?.ToString(), "")
            If IsDBNull(row.Cells("DataVendita").Value) OrElse String.IsNullOrEmpty(row.Cells("DataVendita").Value?.ToString()) Then
                DateTimePicker2.Checked = False
            Else
                DateTimePicker2.Value = Convert.ToDateTime(row.Cells("DataVendita").Value)
                DateTimePicker2.Checked = True
            End If
            TextBox3.Text = If(row.Cells("PrezzoVendita").Value?.ToString(), "")
            TextBox6.Text = If(row.Cells("LinkCollezione").Value?.ToString(), "")
            TextBox5.Text = If(row.Cells("Guadagno").Value?.ToString(), "")
            PictureBox13.Visible = False
            Button1.Visible = False
            PictureBox16.Visible = True
            Button3.Visible = True
        End If

        ' Controlla che sia la colonna del pulsante
        If e.ColumnIndex = DataGridView1.Columns("Web").Index AndAlso e.RowIndex >= 0 Then
            ' Recupera il link dalla colonna specificata
            Dim link As String = DataGridView1.Rows(e.RowIndex).Cells("LinkCollezione").Value?.ToString()

            If Not String.IsNullOrEmpty(link) Then
                Try
                    ' Apri il link nel browser predefinito
                    Process.Start(New ProcessStartInfo(link) With {
                        .UseShellExecute = True
                    })
                Catch ex As Exception
                    MessageBox.Show("Errore nell'aprire il link: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Else
                MessageBox.Show("Il link non è valido o è vuoto.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If

        Button5.Enabled = True
        CaricoDatiMercato()
        TextBox5.BackColor = Color.White
        If TextBox5.Text IsNot "" Then
            If TextBox5.Text > 0 Then
                TextBox5.BackColor = Color.LightGreen
            ElseIf TextBox5.Text < 0 Then
                TextBox5.BackColor = Color.LightCoral
            Else
                TextBox5.BackColor = Color.LightYellow
            End If
        End If
    End Sub

    Sub CaricoDatiMercato()
        Try
            DataGridView2.Rows.Clear()
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim query As String = "SELECT * FROM [StoricoValori] WHERE [IDCollezione] = @IdCollezione ORDER BY [DataValore] DESC"
            Dim cmd As New OleDb.OleDbCommand(query, conn)

            ' Aggiungi il parametro alla query
            cmd.Parameters.AddWithValue("@IdCollezione", CInt(Label11.Text))
            dr = cmd.ExecuteReader
            While dr.Read
                'aggiungo i dati alla tabella
                DataGridView2.Rows.Add(dr.Item("ID"), dr.Item("IDCollezione"), dr.Item("DataValore"), dr.Item("Valore"))
                DataGridView2.Columns("IDMercato").Visible = False
                DataGridView2.Columns("IDCollezione").Visible = False
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim queryUpdate As String = "UPDATE Collezioni SET Tipo = @Tipo, Classificazione = @Classificazione, Nominativo = @Nominativo, Paese = @Paese, DataAcquisto = @DataAcquisto, PrezzoAcquisto = @PrezzoAcquisto, DataVendita = @DataVendita, PrezzoVendita = @PrezzoVendita, LinkCollezione = @LinkCollezione, Guadagno = @Guadagno WHERE ID = @ID"

        Using connection As New OleDb.OleDbConnection(connString)
            Try
                connection.Open() ' Apri la connessione al database

                Using command As New OleDb.OleDbCommand(queryUpdate, connection)
                    ' Aggiungi i parametri alla query
                    command.Parameters.AddWithValue("@Tipo", TextBox8.Text)
                    command.Parameters.AddWithValue("@Classificazione", TextBox1.Text)
                    command.Parameters.AddWithValue("@Nominativo", TextBox2.Text)
                    command.Parameters.AddWithValue("@Paese", TextBox7.Text)
                    command.Parameters.AddWithValue("@DataAcquisto", DateTimePicker1.Value)
                    command.Parameters.AddWithValue("@PrezzoAcquisto", TextBox4.Text)

                    ' Gestione del campo DataVendita
                    If DateTimePicker2.Checked Then
                        command.Parameters.AddWithValue("@DataVendita", DateTimePicker2.Value)
                    Else
                        command.Parameters.AddWithValue("@DataVendita", DBNull.Value)
                    End If

                    command.Parameters.AddWithValue("@PrezzoVendita", TextBox3.Text)
                    command.Parameters.AddWithValue("@LinkCollezione", TextBox6.Text)
                    command.Parameters.AddWithValue("@Guadagno", TextBox5.Text)
                    command.Parameters.AddWithValue("@ID", Label11.Text)

                    ' Esegui l'aggiornamento
                    command.ExecuteNonQuery()

                    MessageBox.Show("Dati aggiornati con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            Catch ex As Exception
                ' Gestione errori
                MessageBox.Show("Errore durante l'aggiornamento: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                ' Chiudi la connessione
                If connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
            End Try
        End Using
        CaricoDati()
        SvuotaCampi()
        Calcola()
    End Sub

    Sub SvuotaCampi()
        Label11.Text = ""
        TextBox8.Text = ""
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox7.Text = ""
        DateTimePicker1.Value = DateTime.Today
        TextBox4.Text = ""
        DateTimePicker2.Checked = False
        TextBox3.Text = ""
        TextBox6.Text = ""
        TextBox5.Text = ""
        PictureBox13.Visible = True
        Button1.Visible = True
        PictureBox16.Visible = False
        Button3.Visible = False
        Button5.Enabled = False
        TextBox5.BackColor = Color.White
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If String.IsNullOrEmpty(Label11.Text) OrElse Not Integer.TryParse(Label11.Text, New Integer()) Then
            MessageBox.Show("ID non valido! Seleziona una riga valida per eliminare.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim queryDelete As String = "DELETE FROM Collezioni WHERE ID = @ID"

        Using connection As New OleDb.OleDbConnection(connString)
            Try
                connection.Open() ' Apri la connessione al database

                Using command As New OleDb.OleDbCommand(queryDelete, connection)
                    ' Aggiungi il parametro ID alla query
                    command.Parameters.AddWithValue("@ID", Label11.Text)

                    ' Conferma eliminazione
                    Dim risposta As DialogResult = MessageBox.Show("Sei sicuro di voler eliminare questa riga?", "Conferma eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If risposta = DialogResult.Yes Then
                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        If rowsAffected > 0 Then
                            MessageBox.Show("Riga eliminata con successo!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            CaricoDati() ' Aggiorna la DataGridView
                        Else
                            MessageBox.Show("Nessuna riga trovata con l'ID specificato.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End If
                End Using
            Catch ex As Exception
                ' Gestione errori
                MessageBox.Show("Errore durante l'eliminazione: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If connection.State = ConnectionState.Open Then
                    connection.Close() ' Chiudi la connessione
                End If
            End Try
        End Using
        CaricoDati()
        Calcola()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SvuotaCampi()
        Calcola()
    End Sub

    Sub Cerca()
        Try
            DataGridView1.Rows.Clear()
            conn.Open()
            Dim cmd As New OleDb.OleDbCommand("Select * from Collezioni WHERE `Tipo` Like '%" & TextBox9.Text & "%' or `Classificazione` like '%" & TextBox9.Text & "%' or `Nominativo` like '%" & TextBox9.Text & "%'", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
    End Sub

    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs) Handles TextBox9.TextChanged
        Cerca()
        Calcola()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form2.Show()
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        For Each row As DataGridViewRow In DataGridView1.Rows
            ' Controlla se la cella non è vuota o DBNull
            If row.Cells(9).Value IsNot Nothing AndAlso Not IsDBNull(row.Cells(9).Value) Then
                Dim valore As Decimal
                ' Prova a convertire il valore in formato valuta
                If Decimal.TryParse(row.Cells(9).Value.ToString(), Globalization.NumberStyles.Currency, Globalization.CultureInfo.CurrentCulture, valore) Then
                    ' Controlla se il valore è negativo
                    If valore < 0 Then
                        row.DefaultCellStyle.BackColor = Color.LightCoral
                    ElseIf valore > 0 Then
                        row.DefaultCellStyle.BackColor = Color.LightGreen
                    Else
                        ' Ripristina il colore predefinito per le righe con valore positivo o zero
                        row.DefaultCellStyle.BackColor = DataGridView1.DefaultCellStyle.BackColor
                    End If
                End If
            End If
        Next
    End Sub

    Dim isButtonPressed As Boolean = False
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click

        isButtonPressed = Not isButtonPressed

        If isButtonPressed Then
            Button8.Font = New Font(Button8.Font, FontStyle.Bold)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()
                Dim cmd As New OleDb.OleDbCommand("Select * from Collezioni WHERE `DataVendita` is NULL", conn)
                dr = cmd.ExecuteReader
                While dr.Read
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()
            Button6.Enabled = False
            Button7.Enabled = False
        Else
            Button8.Font = New Font(Button8.Font, FontStyle.Regular)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()
                Dim cmd As New OleDb.OleDbCommand("Select * from Collezioni", conn)
                dr = cmd.ExecuteReader
                While dr.Read
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()
            Button6.Enabled = True
            Button7.Enabled = True
        End If
        Calcola()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Impostiamo un flag per sapere se il pulsante è premuto
        isButtonPressed = Not isButtonPressed

        If isButtonPressed Then
            Button6.Font = New Font(Button6.Font, FontStyle.Bold)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()

                ' Query che seleziona i record dove la colonna 'Guadagno' non contiene il carattere '-'
                Dim cmd As New OleDb.OleDbCommand("SELECT * FROM Collezioni WHERE Guadagno LIKE '%-%'", conn)
                dr = cmd.ExecuteReader()

                While dr.Read()
                    ' Aggiungi i dati alla DataGridView
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()

            ' Disabilita gli altri pulsanti quando Button6 è premuto
            Button8.Enabled = False
            Button7.Enabled = False
        Else
            Button6.Font = New Font(Button6.Font, FontStyle.Regular)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()

                ' Query che seleziona tutti i record dalla tabella
                Dim cmd As New OleDb.OleDbCommand("SELECT * FROM Collezioni", conn)
                dr = cmd.ExecuteReader()

                While dr.Read()
                    ' Aggiungi i dati alla DataGridView
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()

            ' Abilita gli altri pulsanti quando Button6 non è premuto
            Button8.Enabled = True
            Button7.Enabled = True
        End If
        Calcola()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        ' Impostiamo un flag per sapere se il pulsante è premuto
        isButtonPressed = Not isButtonPressed

        If isButtonPressed Then
            Button7.Font = New Font(Button7.Font, FontStyle.Bold)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()

                ' Query che seleziona i record dove:
                ' - DataVendita non è NULL
                ' - Guadagno contiene il carattere '-'
                Dim cmd As New OleDb.OleDbCommand("SELECT * FROM Collezioni WHERE DataVendita IS NOT NULL AND Guadagno NOT LIKE '%-%'", conn)
                dr = cmd.ExecuteReader()

                While dr.Read()
                    ' Aggiungi i dati alla DataGridView
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()

            ' Disabilita gli altri pulsanti quando Button7 è premuto
            Button6.Enabled = False
            Button8.Enabled = False
        Else
            Button7.Font = New Font(Button7.Font, FontStyle.Regular)
            Try
                DataGridView1.Rows.Clear()
                conn.Open()

                ' Query che seleziona tutti i record dalla tabella
                Dim cmd As New OleDb.OleDbCommand("SELECT * FROM Collezioni", conn)
                dr = cmd.ExecuteReader()

                While dr.Read()
                    ' Aggiungi i dati alla DataGridView
                    DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
                End While
                dr.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            conn.Close()

            ' Abilita gli altri pulsanti quando Button7 non è premuto
            Button6.Enabled = True
            Button8.Enabled = True
        End If
        Calcola()
    End Sub

    Private Sub CaricaDati(filtro As String)
        Try
            DataGridView1.Rows.Clear()
            conn.Open()

            ' Query dinamica con filtro
            Dim query As String
            If filtro = "-" Then
                query = "SELECT * FROM Collezioni"
            Else
                query = "SELECT * FROM Collezioni WHERE Tipo LIKE @Filtro"
            End If

            Dim cmd As New OleDb.OleDbCommand(query, conn)

            ' Aggiungi il parametro solo se necessario
            If filtro <> "-" Then cmd.Parameters.AddWithValue("@Filtro", filtro)

            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(dr.Item("ID"), dr.Item("Tipo"), dr.Item("Classificazione"), dr.Item("Nominativo"), dr.Item("Paese"), dr.Item("DataAcquisto"), dr.Item("PrezzoAcquisto"), dr.Item("DataVendita"), dr.Item("PrezzoVendita"), dr.Item("Guadagno"), dr.Item("LinkCollezione"))
            End While
            dr.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

End Class
