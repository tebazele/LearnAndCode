## **Weekly Assignment**

1. Review your codebase and identify areas where naming can be improved.
2. Refactor your code to apply best practices for meaningful names.
3. Document the changes you made and their impact on your code in a brief report.
4. Be prepared to share the changes you made and their impact on your code with your peers during your weekly meeting.

## **Submission**

I actually work on a project where there are several examples of reusable function types that we use if we need to change functionality at the specific page level. Because of how this works from an inheritence perspective, we have to be very specific and spot on with how we name the functions.

Here's one example:

<cffunction name="GenerateEditControl_CorrectiveAction">
	<cfargument name="selectedValue" />
		
	<cfset local = GetGenericEditInputVariables() /> 
	<cfset var CssClassLabel =""/>
	<cfset isLabelCSS = hasLabelAtEnd(DataDictionaryData.CSS_Classes)>
	<cfset variables.InputType = "text" /> 
	<cfset variables.CssClasses = variables.CssClasses & " ptedit-text" />				
	<cfset variables.requiredBool = "false" />

	<cfif isLabelCSS>
		<cfset CssClassLabel = replace(DataDictionaryData.CSS_Classes, '-label',  "")/> 
	</cfif>
		
	<cfif DataDictionaryData.IsRequired>
		<cfset variables.requiredBool = "true" />
		<cfset variables.validationFlags = variables.validationFlags & " required='required'" /> 			
	</cfif>

	<cfsavecontent variable="variables.formCtrl">
		<cfoutput>
			<li>
				<label class="ptedit-left-label" id="leftlabel_#variables.InputID#"><span class ="#cssClassLabel#">#variables.LeftLabel#</span></label>
				<input type="#variables.InputType#" step="any" class="#variables.CssClasses#" 
						name="#variables.InputName#" id="#variables.InputID#" 
						value="#selectedValue#" #variables.validationFlags# 
						data-parsley-errors-container="###variables.InputID# ~ .ptedit-error-message" />
				<span class="ptedit-error-message"></span>
				<label id="rightlabel_#InputID#" class='ptedit-right-label'>#DataDictionaryData.Added_Description#</label>
			</li>
		</cfoutput>
	</cfsavecontent>

	<cfreturn variables.formCtrl />
</cffunction>

The above example is used for updating the input/labels/etc. for a specific datapoint on a form. GenerateEditControl_ tell us exactly what we're doing, and what follows the underscore (in this case, CorrectiveAction) is the datapoint to which we're referring.

Another example is one that we use to actually adjust the way that column looks on the table:

<cffunction name="GenerateTableCell_AverageBagWeight">
	<cfargument name="TableData" type="query" />
	<cfset local.cellData = FormatCellData(TableData) />
	<cfset ProcessSpecs = GetProcessSpecs('AverageBagWeight', TableData.ProductCode) />

	<cfif ProcessSpecs.UCL NEQ "" AND ProcessSpecs.LCL NEQ "" AND TableData.AverageBagWeight GT ProcessSpecs.UCL OR TableData.AverageBagWeight LT ProcessSpecs.LCL>
		<cfset local.cellData.css = "class='ptedit-warning ptdisplay-cell-red'" />
	<cfelse>
		<cfset local.cellData.css = "" />
	</cfif>

	<cfsavecontent variable="local.cellData">
		<cfoutput>				
			<td #local.cellData.css#>#local.cellData.value#</td>
		</cfoutput>
	</cfsavecontent>

	<cfreturn local.cellData />
</cffunction>

Again, GenerateTableCell_ tells us exactly what this function does, and AverageBagWeight tells us which datapoint we're looking to make these visual changes to in the table.

We have a lot of these with Factory Systems, especially in MMS. Everything is really database driven, and because of this, names are really important. The only times I run into bad naming conventions are usually within functions in reference to temporary variables.