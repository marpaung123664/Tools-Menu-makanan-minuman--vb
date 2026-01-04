<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtnopesanan = New TextBox()
        txtnomeja = New TextBox()
        GBFood = New GroupBox()
        CheckBox4 = New CheckBox()
        CheckBox3 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox1 = New CheckBox()
        GBPay = New GroupBox()
        txtkembalian = New TextBox()
        txtcashTransfer = New TextBox()
        TxtCash = New TextBox()
        TxtTransfer = New TextBox()
        txttotal = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        RBtransfer = New RadioButton()
        Rbcashtransfer = New RadioButton()
        RBcash = New RadioButton()
        GBDrink = New GroupBox()
        CheckBox6 = New CheckBox()
        CheckBox7 = New CheckBox()
        CheckBox5 = New CheckBox()
        BtnClear = New Button()
        Btnexit = New Button()
        BtnProses = New Button()
        GBFood.SuspendLayout()
        GBPay.SuspendLayout()
        GBDrink.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 12F)
        Label1.Location = New Point(58, 48)
        Label1.Name = "Label1"
        Label1.Size = New Size(108, 27)
        Label1.TabIndex = 0
        Label1.Text = "No Meja :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 12F)
        Label2.Location = New Point(58, 117)
        Label2.Name = "Label2"
        Label2.Size = New Size(139, 27)
        Label2.TabIndex = 1
        Label2.Text = "No.Pesanan :"
        ' 
        ' txtnopesanan
        ' 
        txtnopesanan.Font = New Font("Times New Roman", 12F)
        txtnopesanan.Location = New Point(207, 111)
        txtnopesanan.Name = "txtnopesanan"
        txtnopesanan.Size = New Size(150, 35)
        txtnopesanan.TabIndex = 2
        ' 
        ' txtnomeja
        ' 
        txtnomeja.Font = New Font("Times New Roman", 12F)
        txtnomeja.Location = New Point(207, 42)
        txtnomeja.Name = "txtnomeja"
        txtnomeja.Size = New Size(150, 35)
        txtnomeja.TabIndex = 3
        ' 
        ' GBFood
        ' 
        GBFood.Controls.Add(CheckBox4)
        GBFood.Controls.Add(CheckBox3)
        GBFood.Controls.Add(CheckBox2)
        GBFood.Controls.Add(CheckBox1)
        GBFood.Font = New Font("Times New Roman", 12F)
        GBFood.Location = New Point(58, 190)
        GBFood.Name = "GBFood"
        GBFood.Size = New Size(300, 172)
        GBFood.TabIndex = 4
        GBFood.TabStop = False
        GBFood.Text = "Makanan"
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Location = New Point(10, 136)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(121, 31)
        CheckBox4.TabIndex = 3
        CheckBox4.Text = "Sate 12k"
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(10, 104)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(209, 31)
        CheckBox3.TabIndex = 2
        CheckBox3.Text = "Ayam Penyet 20k"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(10, 75)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(200, 31)
        CheckBox2.TabIndex = 1
        CheckBox2.Text = "Nasi Goreng 25k"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(10, 44)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(179, 31)
        CheckBox1.TabIndex = 0
        CheckBox1.Text = "Mie Ayam 15k"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' GBPay
        ' 
        GBPay.Controls.Add(txtkembalian)
        GBPay.Controls.Add(txtcashTransfer)
        GBPay.Controls.Add(TxtCash)
        GBPay.Controls.Add(TxtTransfer)
        GBPay.Controls.Add(txttotal)
        GBPay.Controls.Add(Label4)
        GBPay.Controls.Add(Label3)
        GBPay.Controls.Add(RBtransfer)
        GBPay.Controls.Add(Rbcashtransfer)
        GBPay.Controls.Add(RBcash)
        GBPay.Font = New Font("Times New Roman", 12F)
        GBPay.Location = New Point(732, 147)
        GBPay.Name = "GBPay"
        GBPay.Size = New Size(417, 399)
        GBPay.TabIndex = 5
        GBPay.TabStop = False
        GBPay.Text = "Bayar"
        ' 
        ' txtkembalian
        ' 
        txtkembalian.Location = New Point(211, 297)
        txtkembalian.Name = "txtkembalian"
        txtkembalian.Size = New Size(150, 35)
        txtkembalian.TabIndex = 9
        ' 
        ' txtcashTransfer
        ' 
        txtcashTransfer.Location = New Point(211, 243)
        txtcashTransfer.Name = "txtcashTransfer"
        txtcashTransfer.Size = New Size(150, 35)
        txtcashTransfer.TabIndex = 8
        ' 
        ' TxtCash
        ' 
        TxtCash.Location = New Point(211, 117)
        TxtCash.Name = "TxtCash"
        TxtCash.Size = New Size(150, 35)
        TxtCash.TabIndex = 7
        ' 
        ' TxtTransfer
        ' 
        TxtTransfer.Location = New Point(211, 183)
        TxtTransfer.Name = "TxtTransfer"
        TxtTransfer.Size = New Size(150, 35)
        TxtTransfer.TabIndex = 6
        ' 
        ' txttotal
        ' 
        txttotal.Location = New Point(211, 61)
        txttotal.Name = "txttotal"
        txttotal.Size = New Size(150, 35)
        txttotal.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 62)
        Label4.Name = "Label4"
        Label4.Size = New Size(146, 27)
        Label4.TabIndex = 4
        Label4.Text = "Total Pesanan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 305)
        Label3.Name = "Label3"
        Label3.Size = New Size(116, 27)
        Label3.TabIndex = 3
        Label3.Text = "Kembalian"
        ' 
        ' RBtransfer
        ' 
        RBtransfer.AutoSize = True
        RBtransfer.Location = New Point(6, 184)
        RBtransfer.Name = "RBtransfer"
        RBtransfer.Size = New Size(117, 31)
        RBtransfer.TabIndex = 2
        RBtransfer.TabStop = True
        RBtransfer.Text = "Transfer"
        RBtransfer.UseVisualStyleBackColor = True
        ' 
        ' Rbcashtransfer
        ' 
        Rbcashtransfer.AutoSize = True
        Rbcashtransfer.Location = New Point(6, 243)
        Rbcashtransfer.Name = "Rbcashtransfer"
        Rbcashtransfer.Size = New Size(191, 31)
        Rbcashtransfer.TabIndex = 1
        Rbcashtransfer.TabStop = True
        Rbcashtransfer.Text = "Cash + Transfer"
        Rbcashtransfer.UseVisualStyleBackColor = True
        ' 
        ' RBcash
        ' 
        RBcash.AutoSize = True
        RBcash.Location = New Point(6, 118)
        RBcash.Name = "RBcash"
        RBcash.Size = New Size(85, 31)
        RBcash.TabIndex = 0
        RBcash.TabStop = True
        RBcash.Text = "Cash"
        RBcash.UseVisualStyleBackColor = True
        ' 
        ' GBDrink
        ' 
        GBDrink.Controls.Add(CheckBox6)
        GBDrink.Controls.Add(CheckBox7)
        GBDrink.Font = New Font("Times New Roman", 12F)
        GBDrink.Location = New Point(379, 200)
        GBDrink.Name = "GBDrink"
        GBDrink.Size = New Size(300, 172)
        GBDrink.TabIndex = 5
        GBDrink.TabStop = False
        GBDrink.Text = "Minuman"
        ' 
        ' CheckBox6
        ' 
        CheckBox6.AutoSize = True
        CheckBox6.Location = New Point(6, 83)
        CheckBox6.Name = "CheckBox6"
        CheckBox6.Size = New Size(168, 31)
        CheckBox6.TabIndex = 5
        CheckBox6.Text = "Kopi Teh 25k"
        CheckBox6.UseVisualStyleBackColor = True
        ' 
        ' CheckBox7
        ' 
        CheckBox7.AutoSize = True
        CheckBox7.Location = New Point(6, 120)
        CheckBox7.Name = "CheckBox7"
        CheckBox7.Size = New Size(120, 31)
        CheckBox7.TabIndex = 6
        CheckBox7.Text = "Aqua 5k"
        CheckBox7.UseVisualStyleBackColor = True
        ' 
        ' CheckBox5
        ' 
        CheckBox5.AutoSize = True
        CheckBox5.Font = New Font("Times New Roman", 12F)
        CheckBox5.Location = New Point(385, 244)
        CheckBox5.Name = "CheckBox5"
        CheckBox5.Size = New Size(129, 31)
        CheckBox5.TabIndex = 4
        CheckBox5.Text = "Juice 10k"
        CheckBox5.UseVisualStyleBackColor = True
        ' 
        ' BtnClear
        ' 
        BtnClear.AccessibleRole = AccessibleRole.None
        BtnClear.Location = New Point(68, 465)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(112, 34)
        BtnClear.TabIndex = 6
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = True
        ' 
        ' Btnexit
        ' 
        Btnexit.Location = New Point(454, 465)
        Btnexit.Name = "Btnexit"
        Btnexit.Size = New Size(112, 34)
        Btnexit.TabIndex = 7
        Btnexit.Text = "Exit"
        Btnexit.UseVisualStyleBackColor = True
        ' 
        ' BtnProses
        ' 
        BtnProses.Location = New Point(263, 465)
        BtnProses.Name = "BtnProses"
        BtnProses.Size = New Size(112, 34)
        BtnProses.TabIndex = 8
        BtnProses.Text = "Proses"
        BtnProses.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1161, 687)
        Controls.Add(BtnProses)
        Controls.Add(Btnexit)
        Controls.Add(BtnClear)
        Controls.Add(CheckBox5)
        Controls.Add(GBPay)
        Controls.Add(GBDrink)
        Controls.Add(GBFood)
        Controls.Add(txtnomeja)
        Controls.Add(txtnopesanan)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        GBFood.ResumeLayout(False)
        GBFood.PerformLayout()
        GBPay.ResumeLayout(False)
        GBPay.PerformLayout()
        GBDrink.ResumeLayout(False)
        GBDrink.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtnopesanan As TextBox
    Friend WithEvents txtnomeja As TextBox
    Friend WithEvents GBFood As GroupBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents GBPay As GroupBox
    Friend WithEvents GBDrink As GroupBox
    Friend WithEvents CheckBox6 As CheckBox
    Friend WithEvents CheckBox7 As CheckBox
    Friend WithEvents CheckBox5 As CheckBox
    Friend WithEvents txtkembalian As TextBox
    Friend WithEvents txtcashTransfer As TextBox
    Friend WithEvents TxtCash As TextBox
    Friend WithEvents TxtTransfer As TextBox
    Friend WithEvents txttotal As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents RBtransfer As RadioButton
    Friend WithEvents Rbcashtransfer As RadioButton
    Friend WithEvents RBcash As RadioButton
    Friend WithEvents BtnClear As Button
    Friend WithEvents Btnexit As Button
    Friend WithEvents BtnProses As Button

End Class
