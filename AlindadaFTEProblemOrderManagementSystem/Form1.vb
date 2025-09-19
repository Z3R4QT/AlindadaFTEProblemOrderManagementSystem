Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim customer As String = txtName.Text
        Dim beverage As String = ComboBox1.Text
        Dim qty As Integer = NumericUpDown1.Value
        Dim price As Decimal = 50
        Dim subtotal As Decimal = qty * price

        Dim discount As Decimal = 0
        If CheckBox1.Checked Then
            discount = subtotal * 0.1D
        End If

        Dim total As Decimal = subtotal - discount

        Label1.Text = "Customer: " & customer
        Label2.Text = "Beverage: " & beverage
        Label5.Text = "Quantity: " & qty
        Label3.Text = "Subtotal: ₱" & subtotal.ToString()
        Label3.Text = "Discount: ₱" & discount.ToString()
        Label6.Text = "Total: ₱" & total.ToString()
    End Sub
End Class
