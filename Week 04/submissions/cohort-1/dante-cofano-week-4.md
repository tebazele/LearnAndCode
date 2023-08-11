Week 4  - Dante Cofano      
_________________________

Introduction

Code reviews are an effective tool for improving code in a way that would be difficult to do otherwise. By getting other people who may be more experienced coders, more familiar with the codebase, or just a fresh set of eyes to look at code you wrote, they can allow errors to be caught, optimizations to be performed, and ensure standards are met so the code can be the best possible.

Changes Made

These are changes that were reccomended to me by my mentor with regards to one of the methods that I worked on. We are just finalizing the script right now so these are basically the finishing optimizations to this code.

Old Version

This original code was repeated four times, once for each data field of languages, offsite skills, certifications and levels. This is the segment for languages but the other three were essentially identical but with different variables.

if($languagestoupdate.Count -gt 0)
    {
        $updatedLanguages = Invoke-RestMethod -Uri $currentUserURI -Method Post -Headers $tokenHeader -Body $languagestoupdateBody -ContentType application/json
        if($null -eq $updatedLanguages.data)
            {
                $updatedUserLanguageSkills += [PSCustomObject]@{Employee=$user.display_name;Skills=$updatedLanguages.value}
            }
        elseif($null -ne $updatedLanguages.data)
            {
                $updatedUserLanguageSkills += [PSCustomObject]@{Employee=$user.display_name;Skills=$updatedLanguages.data.value}
            }
        $updatedLanguages = $null
        Start-Sleep 1
    }
if($languagestoupdate.Count -eq 0)
    {
        $updatedLanguages = Invoke-RestMethod -Uri $currentUserURI -Method Post -Headers $tokenHeader -Body $nolanguagestoupdateBody -ContentType application/json
        if($null -eq $updatedLanguages.data)
            {
                $updatedUserLanguageSkills += [PSCustomObject]@{Employee=$user.display_name;Skills="[None]"}
            }
        elseif($null -ne $updatedLanguages.data)
            {
                $updatedUserLanguageSkills += [PSCustomObject]@{Employee=$user.display_name;Skills="[None]"}
            }
        $updatedLanguages = $null
        Start-Sleep 1
    }

Suggestions

-The code should be put into a function so it is not repeated
-The hardcoded sleeps for 1 second each are inefficient. Created a function that sleeps only when needed (This is used elsewhere in the code as well).
-Most of the second if branch is irrelevant; there is no need to make a post to maintain the state of the field if there are no skills to update for that user. (This drastically improves the run time.) Also the code in both of the if statements within the branch are the same as well.
-The post should be in a try-catch in case of malformed data that causes an error. The catch block records errors for later output.

New Version

function Update-UserSkills{
    param($skillsToUpdate, $updateBody)
    $updatedUserSkill = @()
    if($skillsToUpdate.Count -gt 0)
    {
        try{
            $response = Invoke-WebRequest -Uri $currentUserURI -Method Post -Headers $tokenHeader -Body $updateBody -ContentType application/json
            Limit-Rate -response $response
            $updatedSkills = $response.content | ConvertFrom-Json
        }
        catch{
            $err = Write-ErrorResponse
            $msg = "Error when updating user skills for user URI " + $currentUserURI
            $errorList += [PSCustomObject]@{Error =  $err; message = $msg}
        }

        if($null -eq $updatedSkills.data)
            {
                $updatedUserSkill = [PSCustomObject]@{Employee=$user.display_name;Skills=$updatedSkills.value}
            }
        elseif($null -ne $updatedSkills.data)
            {
                $updatedUserSkill = [PSCustomObject]@{Employee=$user.display_name;Skills=$updatedSkills.data.value}
            }
        $updatedSkills = $null
    } else {
        $updatedUserSkill = [PSCustomObject]@{Employee=$user.display_name;Skills="[None]"}
    }
    return $updatedUserSkill
}

function Limit-Rate{
    param($response)
    $rateData = ($response.Headers.'X-RateLimit-Data').Replace("{","").replace("}","").replace(":","").replace(" ","").replace(">","").split(",")
    $rateData = $rateData.split("=")
    $rateData = @{$rateData[0] = $rateData[1]
    $rateData[2] = $rateData[3]
    $rateData[4] = $rateData[5]}
    if([int]$rateData.count -gt ($rateData.limit))
        {
            Start-Sleep -Seconds $rateData.period
        }
}

Reflection

Within the process of having my code reviewed, out of the things that ended up being changed, they fell into two categories. There were things that I was legitimately unaware of, and things that I honestly should have seen with some personal review without outside help. For the first set of things, now that I know, for example, how to use the headers in an API response to limit the rate, I can use this in future code that I write. For the other things, it is a reminder to slow down a little and be more careful when coding, as certain things would become far more obvious by looking at the overall picture of what I'm doing as opposed to just the immediate part I'm working on. Because of my general inexperience, it was easy to take feedback and implement it without pushback. Sometimes I needed a little more clarification than the inital comments in order to implement the solution, which emphasizes the importance of clear communication between the coder and the reviewer. But given that both sides are willing to cooperate and keep their ego out of the process, code reviews should nearly always result in a better end result than if they were not used.
