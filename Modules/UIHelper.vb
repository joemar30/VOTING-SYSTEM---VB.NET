Public Module UIHelper
    ' Colors
    Public ReadOnly PrimaryColor As Color = Color.FromArgb(44, 62, 80) ' Dark Blue
    Public ReadOnly AccentColor As Color = Color.FromArgb(52, 152, 219) ' Bright Blue
    Public ReadOnly SuccessColor As Color = Color.FromArgb(46, 204, 113) ' Green
    Public ReadOnly DangerColor As Color = Color.FromArgb(231, 76, 60) ' Red
    Public ReadOnly BgColor As Color = Color.FromArgb(236, 240, 241) ' Light Gray
    Public ReadOnly CardBgColor As Color = Color.White

    ''' <summary>Applies standard styling and responsiveness to a form.</summary>
    Public Sub StyleForm(f As Form)
        f.BackColor = BgColor
        f.Font = New Font("Segoe UI", 9.0!)
        
        For Each ctrl As Control In f.Controls
            StyleControl(ctrl)
        Next
    End Sub

    ''' <summary>Recursively styles controls and applies basic responsiveness.</summary>
    Public Sub StyleControl(ctrl As Control)
        If TypeOf ctrl Is Button Then
            Dim btn = CType(ctrl, Button)
            If btn.Text.Contains("←") Or btn.Text.ToLower().Contains("back") Then
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                btn.BackColor = Color.Transparent
                btn.ForeColor = PrimaryColor
                btn.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
                btn.Cursor = Cursors.Hand
            ElseIf btn.Text.ToLower().Contains("delete") Or btn.Text.ToLower().Contains("cancel") Or btn.Text.ToLower().Contains("logout") Then
                btn.FlatStyle = FlatStyle.Flat
                btn.BackColor = DangerColor
                btn.ForeColor = Color.White
                btn.FlatAppearance.BorderSize = 0
                btn.Cursor = Cursors.Hand
            Else
                btn.FlatStyle = FlatStyle.Flat
                btn.BackColor = AccentColor
                btn.ForeColor = Color.White
                btn.FlatAppearance.BorderSize = 0
                btn.Cursor = Cursors.Hand
            End If

        ElseIf TypeOf ctrl Is ComboBox Then
            ' Ensure all dropdowns have a clean white background and readable dark text
            Dim cmb = CType(ctrl, ComboBox)
            cmb.BackColor = Color.White
            cmb.ForeColor = Color.FromArgb(30, 30, 30)
            cmb.FlatStyle = FlatStyle.Flat

        ElseIf TypeOf ctrl Is TextBox Then
            Dim txt = CType(ctrl, TextBox)
            txt.BackColor = Color.White
            txt.ForeColor = Color.FromArgb(30, 30, 30)
            txt.BorderStyle = BorderStyle.FixedSingle

        ElseIf TypeOf ctrl Is DataGridView Then
            Dim dgv = CType(ctrl, DataGridView)
            dgv.BackgroundColor = CardBgColor
            dgv.BorderStyle = BorderStyle.None
            dgv.EnableHeadersVisualStyles = False
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgv.GridColor = Color.LightGray
            dgv.RowHeadersVisible = False
            dgv.AllowUserToAddRows = False
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ElseIf TypeOf ctrl Is Panel OrElse
               TypeOf ctrl Is GroupBox OrElse
               TypeOf ctrl Is TabPage OrElse
               TypeOf ctrl Is UserControl Then
            If TypeOf ctrl Is Panel AndAlso
               ctrl.Tag IsNot Nothing AndAlso ctrl.Tag.ToString() = "card" Then
                StyleCard(ctrl)
            End If
            ' Recurse into all container types
            For Each child As Control In ctrl.Controls
                StyleControl(child)
            Next
        End If
    End Sub

    ''' <summary>Styles a panel as a "card" with a border and white background.</summary>
    Public Sub StyleCard(pnl As Panel)
        pnl.BackColor = CardBgColor
        pnl.BorderStyle = BorderStyle.None
        ' In WinForms we simulate shadow with a slightly darker border or padding
        ' For simplicity, we'll just use a clean border
        pnl.Padding = New Padding(15)
    End Sub

    ''' <summary>Helps make a control responsive by setting anchors or dock.</summary>
    Public Sub ApplyResponsiveLayout(ctrl As Control, layoutType As String)
        Select Case layoutType.ToLower()
            Case "fill"
                ctrl.Dock = DockStyle.Fill
            Case "top"
                ctrl.Dock = DockStyle.Top
            Case "bottom"
                ctrl.Dock = DockStyle.Bottom
            Case "left"
                ctrl.Dock = DockStyle.Left
            Case "right"
                ctrl.Dock = DockStyle.Right
            Case "center"
                ctrl.Anchor = AnchorStyles.None ' Note: usually requires parent centering logic
            Case "all-anchors"
                ctrl.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        End Select
    End Sub
End Module
