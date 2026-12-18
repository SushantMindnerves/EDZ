<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="WorkFlowReports.aspx.cs" Inherits="EmployeeDigitalZone.WorkFlowReports" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">



    <script type="text/javascript">

        $(function () {
            $('#<%=FromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=FromDateNew.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });



            $('#<%=txtFromDateESR.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtToDateESR.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });

        });


        $(function () {
            $('#<%= ddlReportType.ClientID%>').change(function () {
                if ($(this).val() == "MONTHLY") {
                    $("#<%=divFromDate.ClientID%>").show();
                
                } else {
                    $("#<%=divFromDate.ClientID%>").hide();
                }
            });
        });

         $(function () {
            $('#<%= ddlSupReport.ClientID%>').change(function () {
                if ($(this).val() == "MONTHLY") {
                    $("#<%=divFromDateNew.ClientID%>").show();
                
                } else {
                    $("#<%=divFromDateNew.ClientID%>").hide();
                }
            });
        });

       

    </script>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<%--		<div style="display: flex; justify-content: flex-end; align-items: center;"">
	
		<a href="Dashboard.aspx" class="btn " style ="background:#00827e ; color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
	<br />--%>
    <style type="text/css">
        fieldset {
        }

        legend {
        }

        /*.row > * {
            float: none !important;
        }*/
    </style>

    <div class="inner">
        <h3 id="elements"><u><b>Reports:</b></u></h3>
        <%--<div class="box" style="margin-top: 0.5px !important;  border: 1px solid; border-color: #9E9E9E !important;">--%>
        <fieldset style="margin-top: 10px; margin-left: 10px !important; margin-bottom: 10px !important;" id="fieldSetvfpDeclarationReport" runat="server" visible="false">
            <legend><b><u>VPF Declaration Report </u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
                <div class="3u 6u$(small)" style="">
                    <i class="fa fa-info-circle"></i>&nbsp Select Report Type:
                      <asp:DropDownList ID="ddlReportType" runat="server">
                          <asp:ListItem Text="MONTHLY"></asp:ListItem>
                          <asp:ListItem Text="YEARLY"></asp:ListItem>
                      </asp:DropDownList>
                </div>
                <div class="3u 6u$(small)" style="" id="divFromDate" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp From Date:<asp:TextBox ID="FromDate" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>
                <div class="6u 6u$(small)" style="">
                    <asp:LinkButton ID="lnkExportReport" runat="server" CssClass="button special btn btn-right"  data-toggle="tooltip" OnClick="lnkExportReport_Click" Style="margin-top: 25px;">
                              <i class="fa fa-download" style="text-decoration:none !important"></i>&nbsp Export
                    </asp:LinkButton>
                </div>
            </div>
        </fieldset>

         <fieldset style="margin-top: 10px; margin-left: 10px !important; margin-bottom: 10px !important;" id="fieldSetSuPDeclarationReport" runat="server" visible="false">
            <legend><b><u>Superannuation Declaration Report </u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
                <div class="3u 6u$(small)" style="">
                    <i class="fa fa-info-circle"></i>&nbsp Select Report Type:
                      <asp:DropDownList ID="ddlSupReport" runat="server">
                          <asp:ListItem Text="MONTHLY"></asp:ListItem>
                          <asp:ListItem Text="YEARLY"></asp:ListItem>
                      </asp:DropDownList>
                </div>
                <div class="3u 6u$(small)" style="" id="divFromDateNew" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp From Date:<asp:TextBox ID="FromDateNew" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>
               <div class="6u 6u$(small)" style="">
                    <asp:LinkButton ID="lnkExportSupReport" runat="server" CssClass="button special btn btn-right"  data-toggle="tooltip" OnClick="lnkExportSuPReport_Click" Style="margin-top: 25px;">
                              <i class="fa fa-download" style="text-decoration:none !important"></i>&nbsp Export
                    </asp:LinkButton>
                </div>
            </div>
        </fieldset>


        <%--style="margin-top: 10px !important;"--%>
        <fieldset style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" id="fieldSalaryReimbursementDeclarationReport" runat="server" visible="false">
            <legend><b><u>Salary Reimbursement Declaration Reports</u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
                <div class="3u 6u$(small)">
                    <i class="fa fa-info-circle"></i>&nbsp Select Report Type:
                      <asp:DropDownList ID="ddlSRDReportType" runat="server">
                          <asp:ListItem Text="Reimbursement Report" Value="ER"></asp:ListItem>
                          <asp:ListItem Text="Child Report" Value="Child Report"></asp:ListItem>
                      </asp:DropDownList>
                </div>
                <div class="3u 6u$(small)" id="div2" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp From Date:<asp:TextBox ID="txtFromDateESR" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>
                <div class="3u 6u$(small)" id="div1" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp To Date:<asp:TextBox ID="txtToDateESR" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>
                <div class="3u 6u$(small)">
                    <asp:LinkButton ID="lnkExportSalaryReimbursementReports" runat="server" CssClass="btn btn-right" OnClick="lnkExportSalaryReimbursementReports_Click" Style="margin-top: 25px;  background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white ">
                                            <i class="fa fa-download" style="text-decoration:none !important"></i>&nbsp Download Excel
                    </asp:LinkButton>
                </div>
            </div>
        </fieldset>



        <fieldset style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" id="FieldsetAadharCardDataReport" runat="server" visible="false">
            <legend><b><u>Employee Aadhaar Card Number Details Reports</u></b></legend>
         <%--   <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;    margin-top: 20px">
                    <div class="row" style="width:100% !important;">
                            <asp:GridView ID="gdEmployeeDetail" runat="server" AutoGenerateColumns="false" Width="99%" 
                                EmptyDataText="No Records Found" AllowPaging="True" DataKeyNames="DomainId" PageSize="50"
                                CssClass="table table-striped table-bordered table-hover table-condensed"
                                OnPageIndexChanging="gdEmployeeDetail_PageIndexChanging" OnRowCommand="gdEmployeeDetail_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="EmpName" HeaderText="Employee Name" />
                                    <asp:BoundField DataField="EmpCode" HeaderText="Employee Code" />
                                    <asp:BoundField DataField="DomainId" HeaderText="Domain Id" />
                                    <asp:BoundField DataField="EmailId" HeaderText="Email Id" />
                                    <asp:BoundField DataField="MobileNo" HeaderText="Mobile No." />
                                    <asp:BoundField DataField="AadhaarNo" HeaderText="Aadhaar Card Number." />
                                    <asp:BoundField DataField="DateOfBirth" HeaderText="Date Of Birth" />
                                    <asp:TemplateField HeaderText="Aadhaar Document">
                                        <ItemTemplate>
                                            <asp:LinkButton Text="Download Aadhaar" runat="server" CommandName="Select" CommandArgument="<%# Container.DataItemIndex %>" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                    </div>
                </div>--%>


            <div class="row uniform"  style="border: 1px solid !important; padding-bottom: 40px !important;">
                <%--<div class="4u 12u$(small)">--%>
                    <asp:GridView ID="gdEmployeeDetail"  Width="100%"
                        runat="server"
                        AutoGenerateColumns="False"
                        EmptyDataText="No Records Found"
                        EnableModelValidation="True"
                        GridLines="Both" AllowPaging="True" DataKeyNames="EmpCode" PageSize="50"
                        CssClass="CommentGrid table table-striped table-bordered table-hover table-condensed"   OnPageIndexChanging="gdEmployeeDetail_PageIndexChanging" OnRowCommand="gdEmployeeDetail_RowCommand">
                        <AlternatingRowStyle BackColor="White" ForeColor="Black" />
                         <Columns>
                             <asp:BoundField DataField="EmpName" HeaderText="Employee Name" HeaderStyle-width="220px" />
                             <asp:BoundField DataField="EmpCode" HeaderText="Employee Code" HeaderStyle-width="120px" />
                             <asp:BoundField DataField="DomainId" HeaderText="Domain Id" HeaderStyle-width="120px" />
                             <asp:BoundField DataField="EmailId" HeaderText="Email Id" HeaderStyle-width="150px"  />
                             <asp:BoundField DataField="MobileNo" HeaderText="Mobile No." HeaderStyle-width="120px"  />
                             <asp:BoundField DataField="AadhaarNo" HeaderText="Aadhaar Card Number" HeaderStyle-width="130px"  />
                             <asp:BoundField DataField="DateOfBirth" HeaderText="Date Of Birth" HeaderStyle-width="150px"   DataFormatString = "{0:dd/MMM/yyyy}"  />
                             <asp:TemplateField HeaderText="Aadhaar Document">
                                 <ItemTemplate>
                                    
                                     <%--<asp:LinkButton Text="Download" runat="server" CommandName="Select" CommandArgument="<%# Container.DataItemIndex %>" />--%>

                                     <asp:LinkButton Text="Download" runat="server" CommandName="Select"  CommandArgument='<%# DataBinder.Eval(Container, "RowIndex") %>' />

                                 </ItemTemplate>
                             </asp:TemplateField>
                         </Columns>
                    </asp:GridView>
                <%--</div>--%>
            </div>


        </fieldset>



        <%-- perticular Employee Declaration View --%>
        <fieldset style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" id="fieldEmployeeSalaryReimbursementDeclarationReport" runat="server" visible="false">
            <legend><b><u>Search Employee Salary Reimbursement Declaration</u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">


                <div class="3u 6u$(small)" id="div4" runat="server">
                    Employee Code:<asp:TextBox ID="EmpCode" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>
                <div class="3u 6u$(small)">
                   
                    <asp:LinkButton ID="SearchEmployeeSalaryReimbursementDeclarationByDomainId" runat="server" CssClass="btn btn-right" OnClick="SearchEmployeeSalaryReimbursementDeclarationByDomainId_Click" Style="margin-top: 25px;  background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white">
                                            <i class="icon fa-search" style="text-decoration:none !important"></i>&nbsp Search
                    </asp:LinkButton>
                </div>
                
                <%-- view --%>
                <%  if (lstEMPRHDetail != null && lstEMPRHDetail.Count != 0)
                        
                    {
                      string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));  
                  %>
                <div runat="server" style="margin-top: 29px;font-size:larger;font-weight:700;"> ITD Plan :- 
                  <%=  lstEMPRHDetail[0].selectedITDPlanInString
                  %>
                </div>
                <table class="alt" id="DeclarationTableView">
                    <tr>
                        <th>Reimbursement Head</th>
                        <th>Max Eligibility Per Month</th>
                        <th>Tax Exempt Amount (<%=(Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear)%>)</th>
                        <th>Taxable Amount (<%=(Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear)%>)</th>
                        
                    </tr>
                    <%

    foreach (var EMPRHDetail in lstEMPRHDetail)
    { %>
                    <tr>
                        <td><%= EMPRHDetail.RHDesc %></td>
                        <td><%= EMPRHDetail.Amount %></td>
                        <td><%= EMPRHDetail.OptedAmount %></td>
                        <td><%= EMPRHDetail.RemainingAmount %></td>
                        
                    </tr>
                    <% }
                    %>
                </table>
                <% }
    else
    { %>
                <div id="noData" runat="server" style="margin-top: 29px;">No Record Found</div>
                <%} %>
            </div>



        </fieldset>
        <%--</div>--%>


         <fieldset style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" id="FieldEmployeeDataUpload" runat="server" visible="false">
            <legend><b><u>Employee Data Upload</u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
              <%--  <div class="3u 6u$(small)" id="div3" runat="server">
                   File Path:<asp:TextBox ID="txtFilePath" runat="server" TextChanged="txtFilePath_TextChanged" AutoComplete="off">
                    </asp:TextBox>
                </div>--%>
                 <div class="3u 6u$(small)">               
                 <asp:FileUpload ID="ExcelFileUpload"  runat="server" Style="margin-top: 25px;" />
                     <asp:RegularExpressionValidator id="regpdf" text="Please Upload Only Excel File" ForeColor="Red" errormessage="Please Upload Only Excel File" ControlToValidate="ExcelFileUpload" ValidationExpression="^.*\.(xlsx|xls)$" runat="server" />
                </div>
                <div class="3u 2u$(small)" style="width:12%!important">
                    <asp:LinkButton ID="UploadExcel" runat="server" CssClass="btn btn-right" Style="margin-top: 25px;   background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white" OnClick="UploadExcel_Click">
                        <i class="icon fa-save" style="text-decoration:none !important"></i>&nbsp Submit
                    </asp:LinkButton>
                </div>
                 <div class="3u 2u$(small)">
                    <asp:LinkButton ID="DownloadExcel" runat="server" CssClass="btn btn-right" Style="margin-top: 25px;   background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white" OnClick="DownloadExcel_Click">
                        <i class="icon fa fa-download" style="text-decoration:none !important"></i> Download Sample
                    </asp:LinkButton>
                </div>
            </div>



        </fieldset>
    </div>
</asp:Content>
  <%--<label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Attachment:</label>
                                    <asp:FileUpload ID="FileUploadControl" AllowMultiple="true"  runat="server"/>--%>