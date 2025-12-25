<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.grp1 = New System.Windows.Forms.GroupBox()
        Me.grp2 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.list = New System.Windows.Forms.ListBox()
        Me.res = New System.Windows.Forms.Label()
        Me.commander = New System.Windows.Forms.Button()
        Me.annuler = New System.Windows.Forms.Button()
        Me.rpizza = New System.Windows.Forms.RadioButton()
        Me.rburger = New System.Windows.Forms.RadioButton()
        Me.rpates = New System.Windows.Forms.RadioButton()
        Me.chfrommage = New System.Windows.Forms.CheckBox()
        Me.chfrite = New System.Windows.Forms.CheckBox()
        Me.chdessert = New System.Windows.Forms.CheckBox()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grp1.SuspendLayout()
        Me.grp2.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grp1
        '
        Me.grp1.Controls.Add(Me.rpates)
        Me.grp1.Controls.Add(Me.rburger)
        Me.grp1.Controls.Add(Me.rpizza)
        Me.grp1.Location = New System.Drawing.Point(57, 34)
        Me.grp1.Name = "grp1"
        Me.grp1.Size = New System.Drawing.Size(200, 148)
        Me.grp1.TabIndex = 0
        Me.grp1.TabStop = False
        Me.grp1.Text = "CHOIX DU PLAT"
        '
        'grp2
        '
        Me.grp2.Controls.Add(Me.chdessert)
        Me.grp2.Controls.Add(Me.chfrite)
        Me.grp2.Controls.Add(Me.chfrommage)
        Me.grp2.Location = New System.Drawing.Point(57, 225)
        Me.grp2.Name = "grp2"
        Me.grp2.Size = New System.Drawing.Size(200, 150)
        Me.grp2.TabIndex = 1
        Me.grp2.TabStop = False
        Me.grp2.Text = "SUPPLEMENT"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(429, 106)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "boisson"
        '
        'list
        '
        Me.list.FormattingEnabled = True
        Me.list.ItemHeight = 16
        Me.list.Location = New System.Drawing.Point(512, 102)
        Me.list.Name = "list"
        Me.list.Size = New System.Drawing.Size(120, 20)
        Me.list.TabIndex = 3
        '
        'res
        '
        Me.res.AutoSize = True
        Me.res.Location = New System.Drawing.Point(429, 192)
        Me.res.Name = "res"
        Me.res.Size = New System.Drawing.Size(0, 16)
        Me.res.TabIndex = 4
        '
        'commander
        '
        Me.commander.Location = New System.Drawing.Point(394, 322)
        Me.commander.Name = "commander"
        Me.commander.Size = New System.Drawing.Size(75, 23)
        Me.commander.TabIndex = 5
        Me.commander.Text = "commander"
        Me.commander.UseVisualStyleBackColor = True
        '
        'annuler
        '
        Me.annuler.Location = New System.Drawing.Point(567, 320)
        Me.annuler.Name = "annuler"
        Me.annuler.Size = New System.Drawing.Size(75, 25)
        Me.annuler.TabIndex = 6
        Me.annuler.Text = "annuler"
        Me.annuler.UseVisualStyleBackColor = True
        '
        'rpizza
        '
        Me.rpizza.AutoSize = True
        Me.rpizza.Location = New System.Drawing.Point(28, 41)
        Me.rpizza.Name = "rpizza"
        Me.rpizza.Size = New System.Drawing.Size(59, 20)
        Me.rpizza.TabIndex = 0
        Me.rpizza.TabStop = True
        Me.rpizza.Text = "pizza"
        Me.rpizza.UseVisualStyleBackColor = True
        '
        'rburger
        '
        Me.rburger.AutoSize = True
        Me.rburger.Location = New System.Drawing.Point(28, 72)
        Me.rburger.Name = "rburger"
        Me.rburger.Size = New System.Drawing.Size(67, 20)
        Me.rburger.TabIndex = 1
        Me.rburger.TabStop = True
        Me.rburger.Text = "burger"
        Me.rburger.UseVisualStyleBackColor = True
        '
        'rpates
        '
        Me.rpates.AutoSize = True
        Me.rpates.Location = New System.Drawing.Point(28, 105)
        Me.rpates.Name = "rpates"
        Me.rpates.Size = New System.Drawing.Size(62, 20)
        Me.rpates.TabIndex = 2
        Me.rpates.TabStop = True
        Me.rpates.Text = "pates"
        Me.rpates.UseVisualStyleBackColor = True
        '
        'chfrommage
        '
        Me.chfrommage.AutoSize = True
        Me.chfrommage.Location = New System.Drawing.Point(28, 35)
        Me.chfrommage.Name = "chfrommage"
        Me.chfrommage.Size = New System.Drawing.Size(90, 20)
        Me.chfrommage.TabIndex = 0
        Me.chfrommage.Text = "frommage"
        Me.chfrommage.UseVisualStyleBackColor = True
        '
        'chfrite
        '
        Me.chfrite.AutoSize = True
        Me.chfrite.Location = New System.Drawing.Point(28, 74)
        Me.chfrite.Name = "chfrite"
        Me.chfrite.Size = New System.Drawing.Size(50, 20)
        Me.chfrite.TabIndex = 1
        Me.chfrite.Text = "frite"
        Me.chfrite.UseVisualStyleBackColor = True
        '
        'chdessert
        '
        Me.chdessert.AutoSize = True
        Me.chdessert.Location = New System.Drawing.Point(28, 109)
        Me.chdessert.Name = "chdessert"
        Me.chdessert.Size = New System.Drawing.Size(74, 20)
        Me.chdessert.TabIndex = 2
        Me.chdessert.Text = "dessert"
        Me.chdessert.UseVisualStyleBackColor = True
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.annuler)
        Me.Controls.Add(Me.commander)
        Me.Controls.Add(Me.res)
        Me.Controls.Add(Me.list)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.grp2)
        Me.Controls.Add(Me.grp1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.grp1.ResumeLayout(False)
        Me.grp1.PerformLayout()
        Me.grp2.ResumeLayout(False)
        Me.grp2.PerformLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grp1 As GroupBox
    Friend WithEvents grp2 As GroupBox
    Friend WithEvents rpates As RadioButton
    Friend WithEvents rburger As RadioButton
    Friend WithEvents rpizza As RadioButton
    Friend WithEvents chfrommage As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents list As ListBox
    Friend WithEvents res As Label
    Friend WithEvents commander As Button
    Friend WithEvents annuler As Button
    Friend WithEvents chdessert As CheckBox
    Friend WithEvents chfrite As CheckBox
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
