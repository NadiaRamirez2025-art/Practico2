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
        LNya = New Label()
        LModificar = New Label()
        LDni = New Label()
        LApellido = New Label()
        LNombre = New Label()
        TEliminar = New Button()
        TGuardar = New Button()
        TDni = New TextBox()
        TApellido = New TextBox()
        TNombre = New TextBox()
        SuspendLayout()
        ' 
        ' LNya
        ' 
        LNya.AutoSize = True
        LNya.Location = New Point(61, 48)
        LNya.Name = "LNya"
        LNya.Size = New Size(113, 15)
        LNya.TabIndex = 0
        LNya.Text = "Nombre y Apellido: "
        ' 
        ' LModificar
        ' 
        LModificar.AutoSize = True
        LModificar.ForeColor = Color.Red
        LModificar.Location = New Point(301, 48)
        LModificar.Name = "LModificar"
        LModificar.Size = New Size(58, 15)
        LModificar.TabIndex = 1
        LModificar.Text = "Modificar"
        ' 
        ' LDni
        ' 
        LDni.AutoSize = True
        LDni.Location = New Point(61, 138)
        LDni.Name = "LDni"
        LDni.Size = New Size(27, 15)
        LDni.TabIndex = 2
        LDni.Text = "DNI"
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(61, 189)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(51, 15)
        LApellido.TabIndex = 3
        LApellido.Text = "Apellido"
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(61, 239)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(51, 15)
        LNombre.TabIndex = 4
        LNombre.Text = "Nombre"
        ' 
        ' TEliminar
        ' 
        TEliminar.Location = New Point(259, 305)
        TEliminar.Name = "TEliminar"
        TEliminar.Size = New Size(100, 31)
        TEliminar.TabIndex = 5
        TEliminar.Text = "Eliminar"
        TEliminar.UseVisualStyleBackColor = True
        ' 
        ' TGuardar
        ' 
        TGuardar.Location = New Point(61, 305)
        TGuardar.Name = "TGuardar"
        TGuardar.Size = New Size(100, 31)
        TGuardar.TabIndex = 6
        TGuardar.Text = "Guardar"
        TGuardar.UseVisualStyleBackColor = True
        ' 
        ' TDni
        ' 
        TDni.Location = New Point(145, 130)
        TDni.MaxLength = 8
        TDni.Name = "TDni"
        TDni.Size = New Size(214, 23)
        TDni.TabIndex = 7
        ' 
        ' TApellido
        ' 
        TApellido.Location = New Point(145, 181)
        TApellido.Name = "TApellido"
        TApellido.Size = New Size(214, 23)
        TApellido.TabIndex = 8
        ' 
        ' TNombre
        ' 
        TNombre.Location = New Point(145, 236)
        TNombre.Name = "TNombre"
        TNombre.Size = New Size(214, 23)
        TNombre.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(419, 450)
        Controls.Add(TNombre)
        Controls.Add(TApellido)
        Controls.Add(TDni)
        Controls.Add(TGuardar)
        Controls.Add(TEliminar)
        Controls.Add(LNombre)
        Controls.Add(LApellido)
        Controls.Add(LDni)
        Controls.Add(LModificar)
        Controls.Add(LNya)
        Name = "Form1"
        Text = "Pequeño  Formulario"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LNya As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents LDni As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents TEliminar As Button
    Friend WithEvents TGuardar As Button
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TNombre As TextBox

End Class
