Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            Dim name As String = TextBox1.Text

            Dim quantity As Integer = TextBox2.Text

            Dim order As String = ComboBox1.SelectedItem.ToString()

            Select Case order
                Case "Espresso - 120 php"

                    Dim subTotal As Integer = 120 * quantity
                    Dim discount As Double = 0.1
                    Label7.Text = "Order of " & name
                    Label2.Text = "Sub Total: " & subTotal.ToString()
                    If (CheckBox1.Checked) Then
                        Label5.Text = "Discount Amount: " & (subTotal * discount).ToString()
                    End If
                    Label6.Text = "Final Total: " & (subTotal - discount).ToString()

                Case "Latte - 150 php"
                    Dim subTotal As Integer = 120 * quantity
                    Dim discount As Double = 0.1
                    Label7.Text = "Order of " & name
                    Label2.Text = "Sub Total: " & subTotal.ToString()
                    If (CheckBox1.Checked) Then
                        Label5.Text = "Discount Amount: " & (subTotal * discount).ToString()
                    End If
                    Label6.Text = "Final Total: " & (subTotal - discount).ToString()

                Case "Cappuccino - 160 php "
                    Dim subTotal As Integer = 160 * quantity
                    Dim discount As Double = 0.1
                    Label7.Text = "Order of " & name
                    Label2.Text = "Sub Total: " & subTotal.ToString()
                    If (CheckBox1.Checked) Then
                        Label5.Text = "Discount Amount: " & (subTotal * discount).ToString()
                    End If
                    Label6.Text = "Final Total: " & (subTotal - discount).ToString()

                Case "Americano - 130 php"
                    Dim subTotal As Integer = 130 * quantity
                    Dim discount As Double = 0.1
                    Label7.Text = "Order of " & name
                    Label2.Text = "Sub Total: " & subTotal.ToString()
                    If (CheckBox1.Checked) Then
                        Label5.Text = "Discount Amount: " & (subTotal * discount).ToString()
                    End If
                    Label6.Text = "Final Total: " & (subTotal - discount).ToString()

                Case "Mocha - 170 php"
                    Dim subTotal As Integer = 170 * quantity
                    Dim discount As Double = 0.1
                    Label7.Text = "Order of " & name
                    Label2.Text = "Sub Total: " & subTotal.ToString()
                    If (CheckBox1.Checked) Then
                        Label5.Text = "Discount Amount: " & (subTotal * discount).ToString()
                    End If
                    Label6.Text = "Final Total: " & (subTotal - discount).ToString()
            End Select

        Catch ex As FormatException
            Label2.Text = "Invalid Input. Please enter a number"
        End Try
    End Sub
End Class
