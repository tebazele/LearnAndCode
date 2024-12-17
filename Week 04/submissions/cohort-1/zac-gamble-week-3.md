During this current sprint I was working on a tool that populates a drop down element (ddl) if items exist in the "ProviderNpiTaxSpecList". However, if the list was empty the drop down was still visible and would display an empty box when clicked. Considering that, I wanted to hide the label, select, and button elements if nothing populated for a better user experience.
Here is a mockup of my initial approach:
_____________________________________________________________________

Private Sub FillddlProviderScoreCard()
    Dim ddlProviderScoreCardNeedsUpdating As Boolean = True
    If ProviderNpiTaxSpecList IsNot Nothing AndAlso ProviderNpiTaxSpecList.Count > 0 Then
        ddlProviderScoreCard.Visible = True
        lblProviderScoreCard.Visible = True
        btnProviderScoreCard.Visible = True
        For Each item As ProviderNpiTaxSpec In ProviderNpiTaxSpecList
            Dim listItem As ListItem = New ListItem(item.ProviderName, item.ProviderNpiTaxSpecId)
            ddlProviderScoreCard.Items.Add(listItem)
            Next
    Else
        ddlProviderScoreCard.Visible = False
        lblProviderScoreCard.Visible = False
        btnProviderScoreCard.Visible = False
    End If
End Sub
_____________________________________________________________________
Remembering what I read in Chapter 3, I abstracted the show/hide behaviour into its own function. 
_____________________________________________________________________

Private Sub FillddlProviderScoreCard()
    Dim ddlProviderScoreCardNeedsUpdating As Boolean = True
    If ProviderNpiTaxSpecList IsNot Nothing AndAlso ProviderNpiTaxSpecList.Count > 0 Then
        IsProviderScoreCardSearchVisible(True)
        For Each item As ProviderNpiTaxSpec In ProviderNpiTaxSpecList
            Dim listItem As ListItem = New ListItem(item.ProviderName, item.ProviderNpiTaxSpecId)
            ddlProviderScoreCard.Items.Add(listItem)
            Next
    Else
        IsProviderScoreCardSearchVisible(False)
    End If
End Sub

Private Sub IsProviderScoreCardSearchVisible(trueOrFalse As Boolean)
    If trueOrFalse = False Then
        ddlProviderScoreCard.Visible = False
        lblProviderScoreCard.Visible = False
        btnProviderScoreCard.Visible = False
    Else
        ddlProviderScoreCard.Visible = True
        lblProviderScoreCard.Visible = True
        btnProviderScoreCard.Visible = True
    End If
End Sub
_____________________________________________________________________
The original function was doing two things, building the list of select items and showing/hiding the list. After a small refactor its only job now is to build the list. A separate function does the work of conditional rendering. 