'--- Example Class Before Refactor

Partial Class providers_AccountMaintenance_Maintenance
    Inherits System.Web.UI.Page

    Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
                'initialize
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
                'authenticate user and load page
    End Sub

    Private Sub CheckTokenForOfficeAdministratorRole()
        'authenticate user
    End Sub

    Protected Function BuildUserTable(ProviderUsers As List(Of ProviderUser)) As String
        'do stuff
    End Function

    Protected Function BuildProviderDictionary(Providers As List(Of Provider)) As Dictionary(Of String, List(Of Provider))
        'do stuff
    End Function

    Protected Function BuildLinkedProviders(ProviderGroups As Dictionary(Of String, List(Of Provider))) As String
                'do stuff
    End Function

    Protected Sub cmdAddUsers_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdAddUsers.Click
        Response.Redirect("Maintenance_AddUser.aspx")
    End Sub

    Protected Sub cmdModifyContact_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdModifyContact.Click
        Response.Redirect("Maintenance_EditContact.aspx")
    End Sub

    Protected Sub cmdShowProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdShowProviders.Click
        'show stuff
    End Sub

    Protected Sub cmdHideProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdHideProviders.Click
                'hide stuff
    End Sub

    Protected Sub cmdAddProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdAddProviders.Click
        Response.Redirect("Maintenance_AddProviders.aspx")
    End Sub

    Protected Sub cmdRemoveProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdRemoveProviders.Click
        Response.Redirect("Maintenance_RemoveProviders.aspx")
    End Sub

End Class


--- After Refactor
I split the class into two partial codebehinds, one for initial setup and a secondary class to handle events.

'--- Main Codebehind file:

Partial Public Class providers_AccountMaintenance_Maintenance
    Inherits System.Web.UI.Page

    Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
                'initialize
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
                'authenticate user and load page
    End Sub

    Private Sub CheckTokenForOfficeAdministratorRole()
        'authenticate JWT
    End Function

    Protected Function BuildUserTable(ProviderUsers As List(Of ProviderUser)) As String
        'do stuff
    End Function

    Protected Function BuildProviderDictionary(Providers As List(Of Provider)) As Dictionary(Of String, List(Of Provider))
        'do stuff
    End Function

    Protected Function BuildLinkedProviders(ProviderGroups As Dictionary(Of String, List(Of Provider))) As String
        'do stuff
    End Function
End Class

'---Secondary codebehind file specifically for event handling methods:

Partial Public Class providers_AccountMaintenance_Maintenance

    Protected Sub cmdAddUsers_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdAddUsers.Click
        Redirect("Maintenance_AddUser.aspx")
    End Sub

    Protected Sub cmdModifyContact_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdModifyContact.Click
        'Redirect("Maintenance_EditUser.aspx")
    End Sub

    Protected Sub cmdShowProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdShowProviders.Click
                'show stuff
    End Sub

    Protected Sub cmdHideProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdHideProviders.Click
        'hide stuff
    End Sub

    Protected Sub cmdAddProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdAddProviders.Click
        Response.Redirect("Maintenance_AddProviders.aspx")
    End Sub

    Protected Sub cmdRemoveProviders_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdRemoveProviders.Click
        Response.Redirect("Maintenance_RemoveProviders.aspx")
    End Sub

End Class

Each class now has fewer methods and responsibilities, and better conforms to the idea of "separation of concerns".

I would like to take this further. 
Dive more into systems, dependency injection, factories etc.. 
Unfortunately I haven't had the time/bandwidth to be more thorough with chapter 11 systems content this week.

One concept from the book that really stood out to me is:
"Would you rather have a toolbox with one big drawer you throw everything into, or a series of smaller drawers with your tools organized by their type and purpose?" 
What a great analogy! Applying this idea to how we build class files and organize our systems in code is a guiding star for good design.
________________________________________
