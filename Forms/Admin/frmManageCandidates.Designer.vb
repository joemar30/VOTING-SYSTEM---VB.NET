<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmManageCandidates
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.cmbElection = New System.Windows.Forms.ComboBox()
        Me.cmbPosition = New System.Windows.Forms.ComboBox()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.txtGrade = New System.Windows.Forms.TextBox()
        Me.txtSection = New System.Windows.Forms.TextBox()
        Me.txtPartyList = New System.Windows.Forms.TextBox()
        Me.txtPlatform = New System.Windows.Forms.TextBox()
        Me.picCandidate = New System.Windows.Forms.PictureBox()
        Me.btnUploadPhoto = New System.Windows.Forms.Button()
        Me.btnAddCandidate = New System.Windows.Forms.Button()
        Me.txtPhotoPath = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.LabelParty = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        CType(Me.picCandidate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.SteelBlue
        Me.pnlHeader.Controls.Add(Me.lblFormTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(800, 50)
        Me.pnlHeader.TabIndex = 21
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.White
        Me.lblFormTitle.Location = New System.Drawing.Point(60, 12)
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Text = "Manage Candidates"
        '
        '
        'cmbElection
        '
        Me.cmbElection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbElection.FormattingEnabled = True
        Me.cmbElection.Location = New System.Drawing.Point(100, 90)
        Me.cmbElection.Name = "cmbElection"
        Me.cmbElection.Size = New System.Drawing.Size(200, 21)
        Me.cmbElection.TabIndex = 0
        '
        'cmbPosition
        '
        Me.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPosition.FormattingEnabled = True
        Me.cmbPosition.Location = New System.Drawing.Point(100, 125)
        Me.cmbPosition.Name = "cmbPosition"
        Me.cmbPosition.Size = New System.Drawing.Size(200, 21)
        Me.cmbPosition.TabIndex = 1
        '
        'txtFullName
        '
        Me.txtFullName.Location = New System.Drawing.Point(100, 160)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(200, 20)
        Me.txtFullName.TabIndex = 2
        '
        'txtGrade
        '
        Me.txtGrade.Location = New System.Drawing.Point(100, 195)
        Me.txtGrade.Name = "txtGrade"
        Me.txtGrade.Size = New System.Drawing.Size(200, 20)
        Me.txtGrade.TabIndex = 3
        '
        'txtSection
        '
        Me.txtSection.Location = New System.Drawing.Point(100, 230)
        Me.txtSection.Name = "txtSection"
        Me.txtSection.Size = New System.Drawing.Size(200, 20)
        Me.txtSection.TabIndex = 4
        '
        'txtPartyList
        '
        Me.txtPartyList.Location = New System.Drawing.Point(100, 265)
        Me.txtPartyList.Name = "txtPartyList"
        Me.txtPartyList.Size = New System.Drawing.Size(200, 20)
        Me.txtPartyList.TabIndex = 5
        '
        'txtPlatform
        '
        Me.txtPlatform.Location = New System.Drawing.Point(100, 300)
        Me.txtPlatform.Multiline = True
        Me.txtPlatform.Name = "txtPlatform"
        Me.txtPlatform.Size = New System.Drawing.Size(200, 60)
        Me.txtPlatform.TabIndex = 6
        '
        'picCandidate
        '
        Me.picCandidate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picCandidate.Location = New System.Drawing.Point(320, 90)
        Me.picCandidate.Name = "picCandidate"
        Me.picCandidate.Size = New System.Drawing.Size(120, 120)
        Me.picCandidate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picCandidate.TabIndex = 7
        Me.picCandidate.TabStop = False
        '
        'btnUploadPhoto
        '
        Me.btnUploadPhoto.Location = New System.Drawing.Point(320, 220)
        Me.btnUploadPhoto.Name = "btnUploadPhoto"
        Me.btnUploadPhoto.Size = New System.Drawing.Size(120, 30)
        Me.btnUploadPhoto.TabIndex = 8
        Me.btnUploadPhoto.Text = "Upload Photo"
        Me.btnUploadPhoto.UseVisualStyleBackColor = True
        '
        'btnAddCandidate
        '
        Me.btnAddCandidate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddCandidate.Location = New System.Drawing.Point(100, 380)
        Me.btnAddCandidate.Name = "btnAddCandidate"
        Me.btnAddCandidate.Size = New System.Drawing.Size(200, 40)
        Me.btnAddCandidate.TabIndex = 9
        Me.btnAddCandidate.Text = "Save Candidate"
        Me.btnAddCandidate.UseVisualStyleBackColor = True
        '
        'txtPhotoPath
        '
        Me.txtPhotoPath.Location = New System.Drawing.Point(20, 360)
        Me.txtPhotoPath.Name = "txtPhotoPath"
        Me.txtPhotoPath.ReadOnly = True
        Me.txtPhotoPath.Size = New System.Drawing.Size(420, 20)
        Me.txtPhotoPath.TabIndex = 10
        Me.txtPhotoPath.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(20, 93)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Election:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(20, 128)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Position:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 163)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Full Name:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(20, 198)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(39, 13)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Grade:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(20, 233)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 13)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Section:"
        '
        'LabelParty
        '
        Me.LabelParty.AutoSize = True
        Me.LabelParty.Location = New System.Drawing.Point(20, 268)
        Me.LabelParty.Name = "LabelParty"
        Me.LabelParty.Size = New System.Drawing.Size(53, 13)
        Me.LabelParty.TabIndex = 16
        Me.LabelParty.Text = "Party List:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(20, 303)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 13)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Platform:"
        '
        'frmManageCandidates
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(460, 470)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.LabelParty)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtPhotoPath)
        Me.Controls.Add(Me.btnAddCandidate)
        Me.Controls.Add(Me.btnUploadPhoto)
        Me.Controls.Add(Me.picCandidate)
        Me.Controls.Add(Me.txtPlatform)
        Me.Controls.Add(Me.txtPartyList)
        Me.Controls.Add(Me.txtSection)
        Me.Controls.Add(Me.txtGrade)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.cmbPosition)
        Me.Controls.Add(Me.cmbElection)
        Me.Name = "frmManageCandidates"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Manage Candidates"
        CType(Me.picCandidate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents cmbElection As System.Windows.Forms.ComboBox
    Friend WithEvents cmbPosition As System.Windows.Forms.ComboBox
    Friend WithEvents txtFullName As System.Windows.Forms.TextBox
    Friend WithEvents txtGrade As System.Windows.Forms.TextBox
    Friend WithEvents txtSection As System.Windows.Forms.TextBox
    Friend WithEvents txtPartyList As System.Windows.Forms.TextBox
    Friend WithEvents txtPlatform As System.Windows.Forms.TextBox
    Friend WithEvents picCandidate As System.Windows.Forms.PictureBox
    Friend WithEvents btnUploadPhoto As System.Windows.Forms.Button
    Friend WithEvents btnAddCandidate As System.Windows.Forms.Button
    Friend WithEvents txtPhotoPath As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents LabelParty As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
End Class
