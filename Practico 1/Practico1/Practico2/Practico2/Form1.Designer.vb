<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        LModificar = New Label()
        LNombre = New Label()
        LApellido = New Label()
        LNya = New Label()
        LDni = New Label()
        TNombre = New TextBox()
        TDni = New TextBox()
        TApellido = New TextBox()
        BGuardar = New Button()
        BModificar = New Button()
        SuspendLayout()
        ' 
        ' LModificar
        ' 
        LModificar.AutoSize = True
        LModificar.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        LModificar.Location = New Point(277, 53)
        LModificar.Name = "LModificar"
        LModificar.Size = New Size(58, 15)
        LModificar.TabIndex = 0
        LModificar.Text = "Modificar"
        LModificar.TextAlign = ContentAlignment.TopCenter
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(277, 96)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(51, 15)
        LNombre.TabIndex = 1
        LNombre.Text = "Nombre"
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(277, 127)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(51, 15)
        LApellido.TabIndex = 2
        LApellido.Text = "Apellido"
        ' 
        ' LNya
        ' 
        LNya.AutoSize = True
        LNya.Location = New Point(277, 212)
        LNya.Name = "LNya"
        LNya.Size = New Size(107, 15)
        LNya.TabIndex = 3
        LNya.Text = "Nombre y Apellido"
        LNya.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LDni
        ' 
        LDni.AutoSize = True
        LDni.Location = New Point(277, 160)
        LDni.Name = "LDni"
        LDni.Size = New Size(27, 15)
        LDni.TabIndex = 4
        LDni.Text = "DNI"
        ' 
        ' TNombre
        ' 
        TNombre.Location = New Point(371, 96)
        TNombre.Name = "TNombre"
        TNombre.Size = New Size(100, 23)
        TNombre.TabIndex = 5
        ' 
        ' TDni
        ' 
        TDni.Location = New Point(371, 163)
        TDni.Name = "TDni"
        TDni.Size = New Size(100, 23)
        TDni.TabIndex = 7
        ' 
        ' TApellido
        ' 
        TApellido.Location = New Point(371, 130)
        TApellido.Name = "TApellido"
        TApellido.Size = New Size(100, 23)
        TApellido.TabIndex = 8
        ' 
        ' BGuardar
        ' 
        BGuardar.Location = New Point(277, 273)
        BGuardar.Name = "BGuardar"
        BGuardar.Size = New Size(75, 23)
        BGuardar.TabIndex = 9
        BGuardar.Text = "Guardar"
        BGuardar.UseVisualStyleBackColor = True
        ' 
        ' BModificar
        ' 
        BModificar.Location = New Point(371, 273)
        BModificar.Name = "BModificar"
        BModificar.Size = New Size(75, 23)
        BModificar.TabIndex = 10
        BModificar.Text = "Modificar"
        BModificar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BModificar)
        Controls.Add(BGuardar)
        Controls.Add(TApellido)
        Controls.Add(TDni)
        Controls.Add(TNombre)
        Controls.Add(LDni)
        Controls.Add(LNya)
        Controls.Add(LApellido)
        Controls.Add(LNombre)
        Controls.Add(LModificar)
        Name = "Form1"
        Text = "Pequeño Formulario"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LModificar As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNya As Label
    Friend WithEvents LDni As Label
    Friend WithEvents TNombre As TextBox
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents BGuardar As Button
    Friend WithEvents BModificar As Button
End Class
