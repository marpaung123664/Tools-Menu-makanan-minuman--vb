Public Class Form1
    Dim Total, Harga
    Private Sub Btnexit_Click(sender As Object, e As EventArgs) Handles Btnexit.Click
        End
    End Sub
    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        txtnomeja.Text = ""
        txtnopesanan.Text = ""
        txttotal.Text = ""
        TxtCash.Text = ""
        TxtTransfer.Text = ""
        txtcashTransfer.Text = ""
        txtkembalian.Text = ""

        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        CheckBox4.Checked = False
        CheckBox5.Checked = False
        CheckBox6.Checked = False
        CheckBox7.Checked = False

        GBPay.Enabled = False
        GBFood.Enabled = False
        GBDrink.Enabled = False
        BtnClear.Enabled = False
        Total = 0
        Harga = 0
    End Sub
    Private Sub BtnProses_Click(sender As Object, e As EventArgs) Handles BtnProses.Click
        Total = 0
        GBFood.Enabled = False
        GBDrink.Enabled = False
        BtnClear.Enabled = False
        If CheckBox1.Checked = True Then
            Total = Total + 15000
        End If
        If CheckBox2.Checked = True Then
            Total = Total + 25000
        End If
        If CheckBox3.Checked = True Then
            Total = Total + 20000
        End If
        If CheckBox4.Checked = True Then
            Total = Total + 12000
        End If
        If CheckBox5.Checked = True Then
            Total = Total + 10000
        End If
        If CheckBox6.Checked = True Then
            Total = Total + 25000
        End If
        If CheckBox7.Checked = True Then
            Total = Total + 5000
        End If
        GBPay.Enabled = True
        CheckBox5.Enabled = False
        BtnClear.Enabled = True

        Harga = Total
        txttotal.Text = Harga.ToString()
    End Sub
    Private Sub txtnopesanan_TextChanged(sender As Object, e As EventArgs) Handles txtnopesanan.TextChanged
        If txtnopesanan.Text.Trim() = "" Then
            GBFood.Enabled = False
            GBDrink.Enabled = False
            GBPay.Enabled = False
            CheckBox5.Enabled = False
        Else
            GBFood.Enabled = True
            GBDrink.Enabled = True
            GBPay.Enabled = False
            CheckBox5.Enabled = True
        End If
    End Sub
    Private Sub txtnomeja_TextChanged(sender As Object, e As EventArgs) Handles txtnomeja.TextChanged
        GBFood.Enabled = False
        GBDrink.Enabled = False
        GBPay.Enabled = False
        txtnopesanan.Enabled = True

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GBPay.Enabled = False
        GBFood.Enabled = False
        GBDrink.Enabled = False
        BtnClear.Enabled = False
        txtnopesanan.Enabled = False
        CheckBox5.Enabled = False
    End Sub
    Private Sub TxtCash_TextChanged(sender As Object, e As EventArgs) Handles TxtCash.TextChanged
        Dim bayar As Integer
        Integer.TryParse(TxtCash.Text, bayar)
        txtkembalian.Text = (bayar - Harga).ToString()
    End Sub
    Private Sub TxtTransfer_TextChanged(sender As Object, e As EventArgs) Handles TxtTransfer.TextChanged
        Dim bayar As Integer
        Integer.TryParse(TxtTransfer.Text, bayar)
        txtkembalian.Text = (bayar - Harga).ToString()
    End Sub
    Private Sub txttransfercas_TextChanged(sender As Object, e As EventArgs) Handles txtcashTransfer.TextChanged
        Dim bayar1, bayar2 As Integer
        Integer.TryParse(TxtCash.Text, bayar1)
        Integer.TryParse(TxtTransfer.Text, bayar2)
        txtkembalian.Text = ((bayar1 + bayar2) - Harga).ToString()
    End Sub
End Class