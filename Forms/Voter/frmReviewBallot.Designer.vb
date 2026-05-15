<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmReviewBallot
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.dgvReview = New System.Windows.Forms.DataGridView()
        Me.btnFinalSubmit = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        CType(Me.dgvReview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Review Your Selections"
        '
        'lblHint
        '
        Me.lblHint.AutoSize = True
        Me.lblHint.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblHint.Location = New System.Drawing.Point(22, 55)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.TabIndex = 1
        Me.lblHint.Text = "Please double-check your votes before final submission. This action cannot be undone."
        '
        'dgvReview
        '
        Me.dgvReview.AllowUserToAddRows = False
        Me.dgvReview.AllowUserToDeleteRows = False
        Me.dgvReview.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvReview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReview.Location = New System.Drawing.Point(20, 85)
        Me.dgvReview.Name = "dgvReview"
        Me.dgvReview.ReadOnly = True
        Me.dgvReview.RowHeadersVisible = False
        Me.dgvReview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReview.Size = New System.Drawing.Size(744, 380)
        Me.dgvReview.TabIndex = 2
        '
        'btnFinalSubmit
        '
        Me.btnFinalSubmit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFinalSubmit.BackColor = System.Drawing.SystemColors.Control
        Me.btnFinalSubmit.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnFinalSubmit.Location = New System.Drawing.Point(564, 485)
        Me.btnFinalSubmit.Name = "btnFinalSubmit"
        Me.btnFinalSubmit.Size = New System.Drawing.Size(200, 45)
        Me.btnFinalSubmit.TabIndex = 3
        Me.btnFinalSubmit.Text = "Confirm and Submit"
        Me.btnFinalSubmit.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnBack.Location = New System.Drawing.Point(20, 485)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(150, 45)
        Me.btnBack.TabIndex = 4
        Me.btnBack.Text = "Back to Edit"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'frmReviewBallot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 550)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnFinalSubmit)
        Me.Controls.Add(Me.dgvReview)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "frmReviewBallot"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Review Ballot"
        CType(Me.dgvReview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents dgvReview As System.Windows.Forms.DataGridView
    Friend WithEvents btnFinalSubmit As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
End Class
