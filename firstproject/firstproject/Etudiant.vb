Imports System.DirectoryServices.ActiveDirectory

Module Etudiant
    Public Structure Etudiants
        Dim nom As String
        Dim note As Double
    End Structure
    Public ListeEtudiants As New List(Of Etudiants)
    Function ajouter(E As Etudiants)
        If Not existe(E.nom) Then
            ListeEtudiants.Add(E)
            MessageBox.Show("Ajout avec succes" & ListeEtudiants.Count())
        Else
            MessageBox.Show("l'etudiant existe deja ", "Erreur")
        End If


    End Function
    Function existe(ch As String)
        Dim test As Boolean = False
        For Each et As Etudiants In ListeEtudiants
            If et.nom = ch Then
                test = True
            End If
        Next
        Return test

    End Function




End Module
