I have read chapter 6 of Clean Code and the supporting materials linked in the overview.

My key takeaway is that "data structures" expose their data but have no significant behavior on their own.
Objects are the opposite. They expose functionality but hide their data.

I feel that I'm missing some of the essence of this weeks topic but I mocked up an example of how I interpreted this might work.

Before refactoring, the dreaded "hybrid" class that describes/manages state and has methods:

Public Class Provider

    Private _firstName As String
    Private _lastName As String
    Private _specialty As String
    Private _licenseNumber As String
    Private _patients As List(Of String) = New List(Of String)()

    Public Sub New(ByVal firstName As String, ByVal lastName As String, ByVal specialty As String, ByVal licenseNumber As String)
        _firstName = firstName
        _lastName = lastName
        _specialty = specialty
        _licenseNumber = licenseNumber
    End Sub

    'methods that get or modify data from the previously created definition of a Provider type data structure
    Public Function GetFullName() As String
        Return _firstName & " " & _lastName
    End Function

    Public Sub AssignPatient(ByVal patientName As String)
        _patients.Add(patientName)
    End Sub

    Public Function GetPatients() As List(Of String)
        Return _patients
    End Function

    Public Function DisplayInfo() As String
        Return "Dr. " & GetFullName() & " - Specialty: " & _specialty & ", License: " & _licenseNumber
    End Function

End Class

---

Now considering the idea of separating the structure of data from the operations performed on it:

Public Class ProviderData

    Public Property FirstName As String
    Public Property LastName As String
    Public Property Specialty As String
    Public Property LicenseNumber As String
    Public Property Patients As List(Of String)

    Public Sub New(ByVal firstName As String, ByVal lastName As String, ByVal specialty As String, ByVal licenseNumber As String)
        Me.FirstName = firstName
        Me.LastName = lastName
        Me.Specialty = specialty
        Me.LicenseNumber = licenseNumber
        Me.Patients = New List(Of String)()
    End Sub

End Class

Public Class ProviderOperations

    Private providerData As ProviderData

    Public Sub New(ByVal data As ProviderData)
        Me.providerData = data
    End Sub

    Public Function GetFullName() As String
        Return providerData.FirstName & " " & providerData.LastName
    End Function

    Public Sub AssignPatient(ByVal patientName As String)
        providerData.Patients.Add(patientName)
    End Sub

    Public Function GetPatients() As List(Of String)
        Return providerData.Patients
    End Function

    Public Function DisplayInfo() As String
        Return "Dr. " & GetFullName() & " - Specialty: " & providerData.Specialty & ", License: " & providerData.LicenseNumber
    End Function

End Class

All I'm really doing here is separating the getters & setters (and any other possible methods) from the class properties. I'm not sure if that satisfies the requirement. I'm hoping we can go over a more concrete example in the meeting so the concepts "click" for me.
