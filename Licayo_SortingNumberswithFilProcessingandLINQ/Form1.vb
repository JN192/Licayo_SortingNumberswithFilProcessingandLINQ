Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class Form1
    Private Const filePath As String = "numbers.txt"


    Private Sub btnAddNumber_Click(sender As Object, e As EventArgs) Handles btnAddNumber.Click
        Dim input As String = txtNumberInput.Text.Trim()
        Dim number As Integer


        If Integer.TryParse(input, number) Then
            Try

                Using writer As New StreamWriter(filePath, True)
                    writer.WriteLine(number)
                End Using

                lblStatus.Text = $"Status: Added {number} to file."
                txtNumberInput.Clear()
                txtNumberInput.Focus()

            Catch ex As Exception
                MessageBox.Show($"Error writing to file: {ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                lblStatus.Text = "Status: File write error!"
            End Try
        Else
            MessageBox.Show("Please enter a valid whole number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNumberInput.Focus()
        End If
    End Sub


    Private Sub btnProcessSortDisplay_Click(sender As Object, e As EventArgs) Handles btnProcessSortDisplay.Click
        If Not File.Exists(filePath) Then
            MessageBox.Show("The file 'numbers.txt' does not exist yet. Please add some numbers first.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Console.WriteLine("")
        Console.WriteLine("Processing Numbers from File")

        Try

            Dim lines As String() = File.ReadAllLines(filePath)


            Dim numbers As New List(Of Integer)

            For Each line In lines
                Dim num As Integer

                If Integer.TryParse(line.Trim(), num) Then
                    numbers.Add(num)
                End If
            Next


            Dim sortedNumbers = numbers.OrderBy(Function(n) n)

            Console.WriteLine($"🔍 **Successfully read and sorted {sortedNumbers.Count()} numbers.**")
            Console.WriteLine("📋 **Sorted Numbers (Ascending Order):**")


            For Each number As Integer In sortedNumbers
                Console.WriteLine(number)
            Next

            lblStatus.Text = "Status: Processing complete. Check the Console output."

        Catch ex As Exception
            MessageBox.Show($"An error occurred during file reading or processing: {ex.Message}", "Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "Status: Processing error!"
        End Try

        Console.WriteLine("")
    End Sub

End Class