<%@ Page Title="Employee Reimbursement Declaration" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="RHDetail.aspx.cs" Inherits="EmployeeDigitalZone.RHDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .panel-primary {
            border-color: #9E9E9E !important;
        }

        input[type="text"], input[type="password"], input[type="email"], select {
            height: 2.75rem;
 
        }

        input[type="text"],
input[type="password"],
input[type="email"],
input[type="tel"],
input[type="select"] {
 
}

        input, select, textarea {
    font-family: Calibri;
    font-weight: 300;
    font-size: 1rem;
     line-height:0.65;
}

        table td {
    padding-bottom: 0px !important;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

	<%-- <div style="display: flex; justify-content: space-between; align-items: center;"">			
			<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="HRDashboard.aspx" class="breadcrumb-item">HR</a>
				<a class="breadcrumb-item active" aria-current="page">RH Detail</a>
			</span>
		</nav>		
		 <a href="HRDashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
        </div>--%>
    <div class="inner">
        <header class="align-center">
            <p class="headerspan">I hereby declare the following monthly reimbursements:</p>
            <p class="headerspan">
                Please enter declaration amount in "Tax Exempt Amount". If do not wish to opt then enter value 0.
            </p>
        </header>
    </div>

    <h3 id="elements">
            <u>
                            <b>
                                    <asp:Label ID="lblDeclarationYear" runat="server">

                                    </asp:Label>
                            </b>
            </u>
    </h3>
    <div class="col-md-offset-4 messagealert" id="alert_container">
    </div>
<%--    <div class="panel panel-primary">--%>

       <%-- modify by Manish Date 18-03-2018 to remove the Miscellaneous Amount.

        <div class="table-wrapper">
        <div class="panel-body">
            <div class="row">
                <div class="col-md-6">
                    Miscellaneous:
                    <label id="txtMiscAmount" class="textstyle" runat="server"></label>
                </div>
                <div class="col-md-6">
                    Remaining Miscellaneous:
                    <label id="txtRemMiscAmount" class="textstyle" runat="server"></label>
                    <input id="hdnOptedMiscAmount" type="hidden" runat="server" />
                </div>
            </div>
        </div>
    </div> --%>
    <%--class="table-wrapper"--%>
    <div class="table-wrapper">
        <asp:HiddenField ID="hdnEMPRH" runat="server" />
        <asp:HiddenField ID="hdnEMPRHDetail" runat="server" />
        <asp:HiddenField ID="hdnChildDetail" runat="server" />
        <asp:HiddenField ID="hdnEMPMiscDetail" runat="server" />
        <asp:HiddenField ID="hdnMainComponent" runat="server" />
        <asp:HiddenField ID="hdnCarLeasedetail" runat="server" />
        <table  class="alt" id="tblEmpRhDetail">
            <thead>
                <tr>
                <% 
                     string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                
                    %>
                    <th scope="col" style="background-color: rgba(144, 144, 144, 0.075) !important;height: 50px !important;padding-top: 9px;">Reimbursement Head</th>
                    <th scope="col" style="background-color: rgba(144, 144, 144, 0.075) !important;height: 50px !important;padding-top: 9px;">Max Eligibility Per Month</th>
                     <th scope="col" style="background-color: rgba(144, 144, 144, 0.075) !important;height: 50px !important;padding-top: 9px;">Tax Exempted Amount (<%=Convert.ToString(Convert.ToInt16(fyrYear) - 2) + "-" + Convert.ToString(Convert.ToInt16(fyrYear) - 1) %>)</th>
                    <th scope="col" style="background-color: rgba(144, 144, 144, 0.075) !important;height: 50px !important;padding-top: 9px;">Tax Exempt Amount (<%=(Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear)%>)</th>
                    <th scope="col" style="background-color: rgba(144, 144, 144, 0.075) !important;height: 50px !important;padding-top: 9px;">Taxable Amount (<%=(Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear)%>)</th>
                </tr>
            </thead>
            <tbody>
                <%  
                    for (j = 0; j < lstMainComponentMaster.Count; j++)
                    {
                %>
                <%
                    if ((lstMainComponentMaster[j].Description == "Car Lease"))
                    {
                %>
                <tr>
                    <td colspan="3"><%=lstMainComponentMaster[j].Description %>
                      
                     <%--   <input id="rdy<%=lstMainComponentMaster[j].MainComponentId  %>" name="rd<%=lstMainComponentMaster[j].MainComponentId %>" type="radio" value="1" onclick="funcarlease(this)" class="btnradio" /><span class="radiolabel">Yes</span>
                            <input id="rdn<%=lstMainComponentMaster[j].MainComponentId %>" name="rd<%=lstMainComponentMaster[j].MainComponentId %>" type="radio" value="0" onclick="funcarlease(this)" class="btnradio" /><span class="radiolabel">No</span>--%>
                        
                        <input id="rdy<%=lstMainComponentMaster[j].MainComponentId  %>" name="rd<%=lstMainComponentMaster[j].MainComponentId %>" type="radio" value="1" onclick="funcarlease(this)" style="display:inline;"  class="btnradio"/>
                        <label for="rdy<%=lstMainComponentMaster[j].MainComponentId  %>">Yes</label>

                        <input id="rdn<%=lstMainComponentMaster[j].MainComponentId %>" name="rd<%=lstMainComponentMaster[j].MainComponentId %>" type="radio" value="0" onclick="funcarlease(this)" style="display:inline;" class="btnradio" />
                        <label for="rdn<%=lstMainComponentMaster[j].MainComponentId %>">No</label>

                     

                    </td>
                    <td colspan="2">
                        <label id="lblCarLimit" runat="server"></label>
                    </td>

                </tr>
                <%} %>
               <%-- <%if (lstMainComponentMaster[j].Description == "Owned Car")
                    {%>
                <tr>
                    <td colspan="4"><%=lstMainComponentMaster[j].Description %>    
                                    
                    </td>


                </tr>
                <%} %>--%>
                <%
                    for (i = 0; i < lstEMPRHDetail.Count; i++)
                    {
                %>
                <% if (lstMainComponentMaster[j].Description == lstEMPRHDetail[i].MainComponent)
                    {
                        if (lstMainComponentMaster[j].Description == lstEMPRHDetail[i].RHDesc)
                        {%>
                <tr>
                    <%
                        if ((lstEMPRHDetail[i].RHDesc == "Hostel Allowance"))
                        {
                    %>
                    <td>
                        <input id="chkh<%=lstEMPRHDetail[i].RHCode  %>" type="checkbox" name="chkh<%=lstEMPRHDetail[i].RHCode  %>" value="1" onclick="HostelAllowOpted(this)" class="btnradio" />
                        <%=lstEMPRHDetail[i].RHDesc %>
                        <span id="spnrdh">(Children
                        <input id="rd1<%=lstEMPRHDetail[i].RHCode  %>" name="rd<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="1" onclick="HostelAllowanceChild(this)" class="btnradio" /><span class="radiolabel">1</span>
                            <input id="rd2<%=lstEMPRHDetail[i].RHCode %>" name="rd<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="2" onclick="HostelAllowanceChild(this)" class="btnradio" /><span id="spn<%=lstEMPRHDetail[i].RHCode %>" class="radiolabel">2</span>
                            )</span>
                    </td>
                    <%}%>
                    <%
                        else if (lstEMPRHDetail[i].RHDesc == "Child Education Allowance")
                        { %>
                    <td>
                        <input id="chkc<%=lstEMPRHDetail[i].RHCode  %>" type="checkbox" name="chkc<%=lstEMPRHDetail[i].RHCode  %>" value="1" onclick="ChildEduAllowOpted(this)" class="btnradio" />
                        <%=lstEMPRHDetail[i].RHDesc %>
                        <%--  <span>                            
                            [<input id="rdcy<%=lstEMPRHDetail[i].RHCode  %>" name="rdcyn<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="Y" onclick="ChildEduAllowOpted(this)" class="btnradio" /><span class="radiolabel">Yes</span>
                        <input id="rdcn<%=lstEMPRHDetail[i].RHCode %>" name="rdcyn<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="N" onclick="ChildEduAllowOpted(this)" class="btnradio" /><span class="radiolabel">No</span>]</span>--%>
                        <span id="spnrdc">(Children
                        <input id="rdc1<%=lstEMPRHDetail[i].RHCode  %>" name="rdc<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="1" onclick="ChildEduAllowanceChild(this)" class="btnradio" /><span class="radiolabel">1</span>
                            <input id="rdc2<%=lstEMPRHDetail[i].RHCode %>" name="rdc<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="2" onclick="ChildEduAllowanceChild(this)" class="btnradio" /><span class="radiolabel">2</span>
                            )</span>
                    </td>
                    <%} %>
                    <%
                        else
                        { %>
                    <td><%=lstEMPRHDetail[i].RHDesc %>
                        <%if (lstEMPRHDetail[i].IsFixed == true && lstEMPRHDetail[i].RHDesc == "Gift Coupon")
                            { %>
                        (Fixed Per Annum)
                        <%}
                            else if (lstEMPRHDetail[i].IsFixed == true && lstEMPRHDetail[i].RHDesc != "Gift Coupon")
                            {%>(Fixed)
                        <%} %>
                    </td>
                    <%} %>
                    <td>
                        <%
                            //lblElg2.InnerText = lstEMPRHDetail[i].OptedAmount.ToString();
                            lblElg1.ID = "lblElg" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
                        <label id='lblElg1' runat="server"><%=lstEMPRHDetail[i].Amount %></label>

                    </td>
                     <td>
                        <%
                            lblPrevOptedAmount1.InnerText = Convert.ToString(lstEMPRHDetail[i].Previous_OptedAmount);
                            lblPrevOptedAmount1.ID = "lblPrevOptedAmount" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
                        <label id='lblPrevOptedAmount1' runat="server"> </label>

                    </td>
                    <td>

                        <%
                            Textbox1.Text =  lstEMPRHDetail[i].OptedAmount.ToString();
                            Textbox1.ID = "txt" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
              
                        <%--<asp:TextBox ID="Textbox1" runat="server" Text='' AutoComplete="off"  CssClass="txtcls" required onKeyUp="ValidMax(this,event,'hdnIsFixed')" onchange="ValidOnChange(this,event,'hdnIsFixed');" onfocus="this.oldvalue = this.value;" onBlur="setDefaultVal(this); ValidMax(this,event,'hdnIsFixed'); setTotalRemAmount(this,'hdnprevValue');"></asp:TextBox>--%>
                        <asp:TextBox ID="Textbox1" runat="server" Text='' AutoComplete="off"  CssClass="txtcls" required  onchange="ValidOnChange(this,event,'hdnIsFixed');" onfocus="this.oldvalue = this.value;" onBlur="setDefaultVal(this); ValidMax(this,event,'hdnIsFixed'); setTotalRemAmount(this,'hdnprevValue');"></asp:TextBox>
                        <input id="hdnIsFixed<%=lstEMPRHDetail[i].RHCode %>" type="hidden" value='<%=lstEMPRHDetail[i].IsFixed %>' />
                        <input id="hdnprevValue<%=lstEMPRHDetail[i].RHCode %>" type="hidden" />
                    </td>
                    <td>
                        <%                           
                            lblTaxable1.ID = "lblTaxable" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
                        <label id='lblTaxable1' runat="server"><%=lstEMPRHDetail[i].RemainingAmount %></label>

                    </td>
                </tr>
                <%if (lstEMPRHDetail[i].RHDesc == "Child Education Allowance")
                    { %>
                <tr id="divChild" runat="server">
                    <td colspan="4">
                        <div class="table-wrapper">
                          <%--  <div class="" style="padding-left: 5px">
                                <label>Childern Details: </label>
                            </div>--%>
                           <b>Childern Details:</b>
                            <div class="panel-body">
                                <div class="row" id="divChild1Row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="txtChild1Name">Name: </label>
                                            <%
                                                if (lstEMPChildDetail.Count > 0)
                                                {
                                                    txtChild1Name.Value = lstEMPChildDetail[0].ChildName.ToString();
                                                    cboChild1Gender.SelectedValue = lstEMPChildDetail[0].ChildGender;
                                                    txtChild1DOB.Value = lstEMPChildDetail[0].ChildDOB.ToString();
                                                    txtChild1ID.Value =  lstEMPChildDetail[0].ID.ToString();
                                                    if (lstEMPRHDetail[i].IsSubmit == true)
                                                    {
                                                        txtChild1Name.Disabled = true;
                                                        cboChild1Gender.Enabled = false;
                                                        txtChild1DOB.Disabled = true;
                                                    }
                                                }
                                            %>
                                            <input type="text" id="txtChild1Name" name="txtChild1Name" runat="server" placeholder="Name" autocomplete ="off" />
                                            <input id="txtChild1ID" type="hidden" runat="server"/>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="cboChild1Gender">Gender: </label>
                                            <asp:DropDownList ID="cboChild1Gender" name="cboChild1Gender" runat="server">
                                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                <asp:ListItem Text="M" Value="M"></asp:ListItem>
                                                <asp:ListItem Text="F" Value="F"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="txtChild1DOB">DOB: </label>
                                            <input class="readonly" id="txtChild1DOB" type="text" placeholder="DOB" name="txtChild1DOB" runat="server" value="" autocomplete ="off" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="divChild2Row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="txtChild2Name">Name: </label>
                                            <%
                                                if (lstEMPChildDetail.Count > 1)
                                                {
                                                    
                                                    txtChild2Name.Value = lstEMPChildDetail[1].ChildName.ToString();
                                                    cboChild2Gender.SelectedValue = lstEMPChildDetail[1].ChildGender;
                                                    txtChild2DOB.Value = lstEMPChildDetail[1].ChildDOB.ToString();
                                                    txtChild2ID.Value =  lstEMPChildDetail[1].ID.ToString();
                                                    if (lstEMPRHDetail[i].IsSubmit == true)
                                                    {
                                                        txtChild2Name.Disabled = true;
                                                        cboChild2Gender.Enabled = false;
                                                        txtChild2DOB.Disabled = true;
                                                    }
                                                }
                                            %>
                                            <input type="text" id="txtChild2Name" name="txtChild2Name" runat="server" placeholder="Name" autocomplete ="off"  />
                                            <input id="txtChild2ID" type="hidden" runat="server"/>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="cboChild2Gender">Gender: </label>
                                            <asp:DropDownList ID="cboChild2Gender" runat="server">
                                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                <asp:ListItem Text="M" Value="M"></asp:ListItem>
                                                <asp:ListItem Text="F" Value="F"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="txtChild2DOB">DOB: </label>
                                            <input class="readonly" id="txtChild2DOB" name="txtChild2DOB" type="text" placeholder="DOB" runat="server" value="" autocomplete ="off" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>

                <%} %>
                <%}
                    else
                    {
                %>
                <tr>
                    <td><%=lstEMPRHDetail[i].RHDesc %> <%if (lstEMPRHDetail[i].IsFixed == true)
                                                           { %>
                        (Fixed)
                        <%} %>
                        <%if (lstEMPRHDetail[i].RHDesc == "Own Car Fuel & Maintenance")
                            {%>
                        <span>[CC capacity: </span>
                        <input id="rdcc1<%=lstEMPRHDetail[i].RHCode  %>" name="rdcc<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="1800" onclick="CCCapacity(this)" class="btnradio" /><span class="radiolabel">CC below 1600</span>
                        <input id="rdcc2<%=lstEMPRHDetail[i].RHCode %>" name="rdcc<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="2400" onclick="CCCapacity(this)" class="btnradio" /><span class="radiolabel">CC above 1600</span>
                        <input id="rdcc3<%=lstEMPRHDetail[i].RHCode %>" name="rdcc<%=lstEMPRHDetail[i].RHCode %>" type="radio" value="0" onclick="CCCapacity(this)" class="btnradio" /><span class="radiolabel">None</span>
                        <span>]</span>
                        <%} %>
                    </td>
                    <td>
                        <%
                            //lblElg2.InnerText = lstEMPRHDetail[i].OptedAmount.ToString();
                            lblElg2.ID = "lblElg" + lstEMPRHDetail[i].RHCode.ToString();

                        %>

                        <label id='lblElg2' runat="server"><%=lstEMPRHDetail[i].Amount %></label>

                    </td>
                     <td>
                        <%
                           lblPrevOptedAmount2.InnerText = Convert.ToString(lstEMPRHDetail[i].Previous_OptedAmount);
                            lblPrevOptedAmount2.ID = "lblPrevOptedAmount" + lstEMPRHDetail[i].RHCode.ToString();

                        %>

                        <label id='lblPrevOptedAmount2' runat="server"> </label>

                    </td>
                    <td>
                        <%
                            Textbox2.Text = lstEMPRHDetail[i].OptedAmount.ToString();
                            Textbox2.ID = "txt" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
                       <%-- <asp:TextBox ID="Textbox2" AutoComplete="off"  runat="server" Text='' CssClass="txtcls" required onKeyUp="ValidMax(this,event,'hdnIsFixed')" onfocus="this.oldvalue = this.value;" onBlur="setDefaultVal(this); ValidMax(this,event,'hdnIsFixed'); setTotalRemAmount(this,'hdnprevValue');"></asp:TextBox>--%>
                         <asp:TextBox ID="Textbox2" AutoComplete="off"  runat="server" Text='' CssClass="txtcls" required  onfocus="this.oldvalue = this.value;" onBlur="setDefaultVal(this); ValidMax(this,event,'hdnIsFixed'); setTotalRemAmount(this,'hdnprevValue');"></asp:TextBox>
                        <input id="hdnIsFixed<%=lstEMPRHDetail[i].RHCode %>" type="hidden" value='<%=lstEMPRHDetail[i].IsFixed %>' />
                        <input id="hdnprevValue<%=lstEMPRHDetail[i].RHCode %>" type="hidden" />
                    </td>
                    <td>
                        <%                           
                            lblTaxable2.ID = "lblTaxable" + lstEMPRHDetail[i].RHCode.ToString();
                        %>
                        <label id='lblTaxable2' runat="server"><%=lstEMPRHDetail[i].RemainingAmount %></label>

                    </td>
                </tr>
                <%
                        }
                    } %>
                <%}
                    } %>
             
            </tbody>
        </table>
    </div>


     <%--<div class="panel panel-primary" id="div1" runat="server">--%>
    <div class="table-wrapper" id="divsave" runat="server">
        <div class="panel-body text-center">
           <%-- <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn-primary btn-sm" OnClientClick="if(!validateRHData()) return false; CreateSaveData()" OnClick="btnSave_Click" />--%>
         <%--  changes by Manish Date 04-04-2019--%>
               <%-- <asp:LinkButton ID="btnSaveNew" runat="server" CssClass="button special" OnClientClick="if(!validateRHData()) return false; CreateSaveData()"  OnClick="btnSaveNew_Click" >
                        <i class="icon fa fa-check" style="text-decoration:none !important"></i> Save
                </asp:LinkButton>--%>

            
            <%--<input type="button" id="btsub" value="Submit" class="btn-primary btn-sm">--%>
            <a href="#" id="btsub"  class="button special icon fa-paper-plane" style="text-decoration:none !important"> Submit</a> 
            
             <%--   <asp:LinkButton ID="btsub" runat="server" CssClass="button special">
                        <i class="icon fa fa-paper-plane" style="text-decoration:none !important"></i> Submit
                </asp:LinkButton>    --%>             

        </div>




       


    </div>
    <div class="modal fade" id="AlertModal" data-show="true" role="dialog" style="margin-top: 20%; overflow-y: hidden;">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content" style="width: 420px !important;">
                <div class="modal-header">
                    <%--<p>Confirm Submission</p>--%>
                    <center>Confirm Submission</center>
                </div>
                <div class="modal-body my-error-class">
                    <center>Do you want to submit your detail?</center>
                </div>
                <div class="modal-footer" style="padding-top: 14px; padding-bottom: 0px;">
                    <div class="row">
                        <%--<div class="col-md-4"></div>--%>
                        <div class="col-md-12">
                           
                             <%--<asp:Button ID="btnSubmit" runat="server" Text="Yes" 
                                CssClass="btn btn-primary btnok" 
                                Style="margin-bottom: 12px;" 
                                OnClientClick="if(!validateRHData()) return false; CreateSaveData()" 
                                OnClick="btnSubmit_Click" />--%>
                            <%--<button class="btn btn-default btnok" style="margin-bottom: 12px;" id="ReloadPageButton" data-dismiss="modal">No</button>--%>
                              
                                    <ul class="actions">
									        <li> <asp:LinkButton ID="btnSubmitNew" runat="server" CssClass="button special"  OnClientClick="if(!validateRHData()) return false; CreateSaveData()" OnClick="btnSubmitNew_Click" >
                                            <i class="icon fa fa-check" style="text-decoration:none !important"></i> Yes</asp:LinkButton></li>
									        <li>
                                                <a id="ReloadPageButton" class="button special icon fa-times"  data-dismiss="modal" style="text-decoration:none !important"> No</a>

                                                 <%--<asp:LinkButton ID="ReloadPageButton" runat="server" CssClass="button special" data-dismiss="modal" >
                                            <i class="icon fa fa-times" style="text-decoration:none !important"></i> No</asp:LinkButton>--%>

									        </li>
                                   </ul>
                             
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

<script src="assets/js/custom/jquery-ui.js"></script>
    <script src="sescontent/Scripts/Site.js"></script>

</asp:Content>
