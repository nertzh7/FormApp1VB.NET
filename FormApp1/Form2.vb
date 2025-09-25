Public Class Form2
    Private welcomeMsg As String
    Public Sub New(welcomeMsg As String)
        InitializeComponent()
        Me.welcomeMsg = welcomeMsg
    End Sub
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = welcomeMsg
    End Sub

    Private Sub CheckedListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CheckedListBox1.SelectedIndexChanged

    End Sub
End Class