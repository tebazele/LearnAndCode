Week 3 - Dante Cofano
_________________________

Introduction

In this week's readings, we focused on improving functions and organizational structure involving them. Functions with descriptive names and clear purposes (and separation of those purposes) can make code far easier to read and modify, while ignoring these principles can result in it being much harder to maintain the code.

Changes Made

The Update-Skills function is lengthy, and can be split down into multiple functions in a couple places


function Update-Skills{
        param ($skillsBody, $skillsList)

        $customFieldIDsUpdateNeeded = $false
        $skillsJSON = $skillsBody | ConvertTo-Json

        if($smartsheetCustomFieldsData.name -notcontains $skillsBody.name)
            {
                try{
                Invoke-RestMethod -Uri 'https://api.rm.smartsheet.com/api/v1/custom_fields' -Method Post -Headers $tokenHeader -Body $skillsJSON -ContentType application/json
                $customFieldIDsUpdateNeeded = $true
                }
                catch{
                $err = Write-ErrorResponse
                $msg = "Error when updating overall skills and creating new custom field"
                $errorList += [PSCustomObject]@{Error =  $err; message = $msg}
                }
            }
        elseif($smartsheetCustomFieldsData.name -contains $skillsBody.name)
            {
                $missingOption = @()
                foreach($option in $skillsList)
                    {
                        if(($smartsheetCustomFieldsData | Where-Object name -eq $skillsBody.name | Select-Object -ExpandProperty options) -notcontains $option)
                            {
                                $missingOption += $option
                            }
                    }
                if($missingOption -gt 0)
                    {
                        $newSkillsList = @{
                            "options" = $skillsList} | ConvertTo-Json
                        try
                        {
                        $newSkillsURI = [string]::Format('https://api.rm.smartsheet.com/api/v1/custom_fields/{0}',($smartsheetCustomFieldsData | Where-Object name -eq $skillsBody.name | Select-Object -ExpandProperty id))
                        Invoke-RestMethod -Uri $newSkillsURI -Method Put -Headers $tokenHeader -Body $newSkillsList -ContentType application/json
                        }
                        catch
                        {
                            $err = Write-ErrorResponse
                            $msg = "Error when updating overall skills and using existing custom field"
                            $errorList += [PSCustomObject]@{Error =  $err; message = $msg}
                        }
                    }
            }
            return $customFieldIDsUpdateNeeded
    } 

The first split that can be made is that the function takes two different course of actions depending on whether the custom field that the skills are being posted to already exists or not. The second split exists within the second branch, where we can separate out the creation of the list of missing options, and the following action that is taken if there *are* missing options. In practice, this takes one large function and turns it into four smaller ones.

function Update-Skills{
        param ($skillsBody, $skillsList)

        $customFieldIDsUpdateNeeded = $false
        $skillsJSON = $skillsBody | ConvertTo-Json

        if($smartsheetCustomFieldsData.name -notcontains $skillsBody.name)
            {
		$customFieldIDsUpdateNeeded = Update-NewSkillsField $skillsJSON
            }
        elseif($smartsheetCustomFieldsData.name -contains $skillsBody.name)
            {
                $missingOption = @()
                $missingOption = Add-MissingOption $skillsList
                if($missingOption -gt 0)
                    {
                        Update-ExistingSkillsField $skillsList
                    }
            }
            return $customFieldIDsUpdateNeeded
    } 


function Update-NewSkillsField
{
	param ($skillsJSON)
                try{
                Invoke-RestMethod -Uri 'https://api.rm.smartsheet.com/api/v1/custom_fields' -Method Post -Headers $tokenHeader -Body $skillsJSON -ContentType application/json
                $customFieldIDsUpdateNeeded = $true
                }
                catch{
                $err = Write-ErrorResponse
                $msg = "Error when updating overall skills and creating new custom field"
                $errorList += [PSCustomObject]@{Error =  $err; message = $msg}
                }
	return $customFieldIDsUpdateNeeded
}



function Add-MissingOption
{
	param ($skillsList)
	$missingOption = @()
		foreach($option in $skillsList)
                    {
                        if(($smartsheetCustomFieldsData | Where-Object name -eq $skillsBody.name | Select-Object -ExpandProperty options) -notcontains $option)
                            {
                                $missingOption += $option
                            }
                    }
	$return $missingOption
}




function Update-ExistingSkillsField
{
	param ($skillsList)
		$newSkillsList = @{
                            "options" = $skillsList} | ConvertTo-Json
                        try
                        {
                        $newSkillsURI = [string]::Format('https://api.rm.smartsheet.com/api/v1/custom_fields/{0}',($smartsheetCustomFieldsData | Where-Object name -eq $skillsBody.name | Select-Object -ExpandProperty id))
                        Invoke-RestMethod -Uri $newSkillsURI -Method Put -Headers $tokenHeader -Body $newSkillsList -ContentType application/json
                        }
                        catch
                        {
                            $err = Write-ErrorResponse
                            $msg = "Error when updating overall skills and using existing custom field"
                            $errorList += [PSCustomObject]@{Error =  $err; message = $msg}
                        }
}


Reflection
Before this week, the main use for functions in the script was to avoid repeating large chunks of code, as there are multiple operations that need to be performed several times. However, the concepts of maintaining a consistent level of abstraction or increasing readability weren't considered that much, and especially that of making sure functions only do one task for organizational purposes. Short functions are easier to understand, and naming them well can help write a sort of story when their calls are read so the overall process the code is accomplishing is clear