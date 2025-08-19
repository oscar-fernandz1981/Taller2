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
        LNya = New Label()
        LDni = New Label()
        LApellido = New Label()
        LNombre = New Label()
        TNombre = New TextBox()
        TDni = New TextBox()
        TApellido = New TextBox()
        BGuardar = New Button()
        BEliminar = New Button()
        SuspendLayout()
        ' 
        ' LModificar
        ' 
        LModificar.AutoSize = True
        LModificar.ForeColor = Color.Red
        LModificar.Location = New Point(372, 44)
        LModificar.Name = "LModificar"
        LModificar.Size = New Size(58, 15)
        LModificar.TabIndex = 0
        LModificar.Text = "Modificar"
        ' 
        ' LNya
        ' 
        LNya.AutoSize = True
        LNya.Location = New Point(239, 44)
        LNya.Name = "LNya"
        LNya.Size = New Size(107, 15)
        LNya.TabIndex = 1
        LNya.Text = "Nombre y Apellido"
        ' 
        ' LDni
        ' 
        LDni.AutoSize = True
        LDni.Location = New Point(239, 162)
        LDni.Name = "LDni"
        LDni.Size = New Size(27, 15)
        LDni.TabIndex = 2
        LDni.Text = "DNI"
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(239, 122)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(51, 15)
        LApellido.TabIndex = 3
        LApellido.Text = "Apellido"
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(239, 79)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(51, 15)
        LNombre.TabIndex = 4
        LNombre.Text = "Nombre"
        ' 
        ' TNombre
        ' 
        TNombre.Location = New Point(326, 79)
        TNombre.Margin = New Padding(3, 2, 3, 2)
        TNombre.Name = "TNombre"
        TNombre.Size = New Size(110, 23)
        TNombre.TabIndex = 5
        ' 
        ' TDni
        ' 
        TDni.Location = New Point(326, 162)
        TDni.Margin = New Padding(3, 2, 3, 2)
        TDni.Name = "TDni"
        TDni.Size = New Size(110, 23)
        TDni.TabIndex = 7
        ' 
        ' TApellido
        ' 
        TApellido.Location = New Point(326, 122)
        TApellido.Margin = New Padding(3, 2, 3, 2)
        TApellido.Name = "TApellido"
        TApellido.Size = New Size(110, 23)
        TApellido.TabIndex = 6
        ' 
        ' BGuardar
        ' 
        BGuardar.Location = New Point(239, 219)
        BGuardar.Margin = New Padding(3, 2, 3, 2)
        BGuardar.Name = "BGuardar"
        BGuardar.Size = New Size(82, 22)
        BGuardar.TabIndex = 8
        BGuardar.Text = "Guardar"
        BGuardar.UseVisualStyleBackColor = True
        ' 
        ' BEliminar
        ' 
        BEliminar.Location = New Point(372, 219)
        BEliminar.Margin = New Padding(3, 2, 3, 2)
        BEliminar.Name = "BEliminar"
        BEliminar.Size = New Size(82, 22)
        BEliminar.TabIndex = 9
        BEliminar.Text = "Eliminar"
        BEliminar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 338)
        Controls.Add(BEliminar)
        Controls.Add(BGuardar)
        Controls.Add(TApellido)
        Controls.Add(TDni)
        Controls.Add(TNombre)
        Controls.Add(LNombre)
        Controls.Add(LApellido)
        Controls.Add(LDni)
        Controls.Add(LNya)
        Controls.Add(LModificar)
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        Text = "Pqueño formulario"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LModificar As Label
    Friend WithEvents LNya As Label
    Friend WithEvents LDni As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents TNombre As TextBox
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents BGuardar As Button
    Friend WithEvents BEliminar As Button
End Class
