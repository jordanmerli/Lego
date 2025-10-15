Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Data.OleDb
Imports System.Reflection.Emit

Public Class Form2
    Dim conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Amadei.accdb")
    Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & System.Windows.Forms.Application.StartupPath & "\Amadei.accdb"
    Dim dr As OleDbDataReader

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

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = " "
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        DateTimePicker1.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DateTimePicker1.Value = DateTime.Today
        CaricoDati2()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Ottieni i valori dal form
        Dim dataValore As Date = DateTimePicker1.Value ' Supponendo che ci sia un DateTimePicker
        Dim valore As String = TextBox4.Text ' Supponendo che il valore sia in un TextBox
        Dim idCollezione As Integer = CInt(Form1.Label11.Text) ' L'id presente nella Label11

        Using connection As New OleDbConnection(connectionString)
            connection.Open()

            ' Recupera l'ultimo ID dal database
            Dim ultimoId As Integer = 0
            Dim queryUltimoId As String = "SELECT MAX(ID) FROM StoricoValori"
            Using command As New OleDbCommand(queryUltimoId, connection)
                Dim result = command.ExecuteScalar()
                If Not IsDBNull(result) AndAlso result IsNot Nothing Then
                    ultimoId = Convert.ToInt32(result)
                End If
            End Using

            ' Incrementa l'ID per il nuovo record
            Dim nuovoId As Integer = ultimoId + 1

            ' Inserisci il nuovo record nel database
            Dim queryInserimento As String = "INSERT INTO StoricoValori (ID, IDCollezione, DataValore, Valore) VALUES (@Id, @IdCollezione, @Data, @Valore)"
            Using command As New OleDbCommand(queryInserimento, connection)
                command.Parameters.AddWithValue("@Id", nuovoId)
                command.Parameters.AddWithValue("@IdCollezione", idCollezione)
                command.Parameters.AddWithValue("@Data", dataValore)
                command.Parameters.AddWithValue("@Valore", valore)

                ' Esegui il comando
                command.ExecuteNonQuery()
            End Using
        End Using

        ' Notifica il successo dell'operazione
        MessageBox.Show("Dati salvati con successo!")
        CaricoDati2()
    End Sub

    Sub CaricoDati2()
        Try
            DataGridView2.Rows.Clear()
            conn.Open()
            'carico i tutti i dati dal database e li ordine in ordine alfabetico per NomeProcudera
            Dim query As String = "SELECT * FROM [StoricoValori] WHERE [IDCollezione] = @IdCollezione ORDER BY [DataValore] DESC"
            Dim cmd As New OleDb.OleDbCommand(query, conn)

            ' Aggiungi il parametro alla query
            cmd.Parameters.AddWithValue("@IdCollezione", CInt(Form1.Label11.Text))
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            ' Verifica che ci sia una riga selezionata
            If DataGridView2.SelectedRows.Count > 0 Then
                ' Ottieni l'ID del record selezionato
                Dim idSelezionato As Integer = CInt(DataGridView2.SelectedRows(0).Cells("IDMercato").Value)

                ' Chiedi conferma prima di eliminare
                Dim risultato = MessageBox.Show("Sei sicuro di voler eliminare il record selezionato?", "Conferma Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If risultato = DialogResult.Yes Then
                    ' Esegui la connessione al database
                    conn.Open()
                    Dim query As String = "DELETE FROM [StoricoValori] WHERE ID = @Id"
                    Dim cmd As New OleDb.OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", idSelezionato)

                    ' Esegui il comando
                    cmd.ExecuteNonQuery()

                    ' Rimuovi la riga dalla DataGridView

                    'DataGridView2.Rows.Remove(DataGridView2.SelectedRows(0))

                    'MessageBox.Show("Record eliminato con successo!", "Eliminazione", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("Seleziona un record prima di procedere.", "Nessun record selezionato", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Errore durante l'eliminazione: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Chiudi la connessione al database
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
        CaricoDati2()
    End Sub
End Class