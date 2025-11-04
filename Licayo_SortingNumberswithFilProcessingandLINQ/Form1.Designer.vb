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
        Me.txtNumberInput = New System.Windows.Forms.TextBox()
        Me.btnAddNumber = New System.Windows.Forms.Button()
        Me.btnProcessSortDisplay = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtNumberInput
        '
        Me.txtNumberInput.Location = New System.Drawing.Point(234, 132)
        Me.txtNumberInput.Name = "txtNumberInput"
        Me.txtNumberInput.Size = New System.Drawing.Size(100, 20)
        Me.txtNumberInput.TabIndex = 0
        '
        'btnAddNumber
        '
        Me.btnAddNumber.Location = New System.Drawing.Point(243, 158)
        Me.btnAddNumber.Name = "btnAddNumber"
        Me.btnAddNumber.Size = New System.Drawing.Size(75, 23)
        Me.btnAddNumber.TabIndex = 1
        Me.btnAddNumber.Text = "Add Number"
        Me.btnAddNumber.UseVisualStyleBackColor = True
        '
        'btnProcessSortDisplay
        '
        Me.btnProcessSortDisplay.Location = New System.Drawing.Point(243, 187)
        Me.btnProcessSortDisplay.Name = "btnProcessSortDisplay"
        Me.btnProcessSortDisplay.Size = New System.Drawing.Size(75, 23)
        Me.btnProcessSortDisplay.TabIndex = 2
        Me.btnProcessSortDisplay.Text = "Process"
        Me.btnProcessSortDisplay.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(262, 213)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(37, 13)
        Me.lblStatus.TabIndex = 3
        Me.lblStatus.Text = "Status"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnProcessSortDisplay)
        Me.Controls.Add(Me.btnAddNumber)
        Me.Controls.Add(Me.txtNumberInput)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtNumberInput As TextBox
    Friend WithEvents btnAddNumber As Button
    Friend WithEvents btnProcessSortDisplay As Button
    Friend WithEvents lblStatus As Label
End Class
