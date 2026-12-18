<%@ Page Title="" Language="C#" MasterPageFile="~/Stms.Master" AutoEventWireup="true" CodeBehind="TimesheetRpt.aspx.cs" Inherits="EmployeeDigitalZone.TimesheetRpt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#<%=txtFromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtToDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtRptFromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtRptToDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
        });

        function ExportValidate() {
            if ($('#<%=txtFromDate.ClientID%>').val() == '') {
                alert("from date is required");
                return false;
            }
            if ($('#<%=txtToDate.ClientID%>').val() == '') {
                console.log('hi');
                alert("to date is required");
                return false;
            }
            return true;
        }

        function MgrRptExportValidate() {
            if ($('#<%=txtRptFromDate.ClientID%>').val() == '') {
                alert("From date is required");
                return false;
            }
            if ($('#<%=txtRptToDate.ClientID%>').val() == '') {
                console.log('hi');
                alert("To date is required");
                return false;
            }
            return true;
        }

    </script>

    <fieldset id="TskRpt" style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" runat="server" visible="false">
            <legend><b><u>Suzlon Timesheet Management Report</u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
                <div class="3u 6u$(small)" id="div2" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp From Date:
                    <div class="input-group">
                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control taskTimePicker" EnableViewState="false" autocomplete="off"></asp:TextBox>
                        <label class="input-group-addon" for="txtFromDate">
                            <span class="fa fa-calendar"></span>
                        </label>
                    </div>
                </div>
                <div class="3u 6u$(small)" id="div1" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp To Date:
                    <div class="input-group">
                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control taskTimePicker" EnableViewState="false" autocomplete="off"></asp:TextBox>
                        
                        <label class="input-group-addon" for="txtToDate">
                            <span class="fa fa-calendar"></span>
                        </label>
                    </div>
                </div>
                <div class="3u 6u$(small)">
                    <asp:LinkButton ID="lnkExportTimesheetReports" runat="server" CssClass="btn btn-right" Style="margin-top: 25px; background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white" UseSubmitBehavior="true" OnClientClick="return ExportValidate();" OnClick="lnkExportTimesheetReports_Click">
                        <i class="fa fa-download" style="text-decoration:none !important"></i> Download Excel
                    </asp:LinkButton>
                </div>
            </div>
        </fieldset>

    <fieldset style="margin-top: 10px!important; margin-left: 10px !important; margin-bottom: 20px!important;" runat="server" >
            <legend><b><u>Timesheet Report For Manager</u></b></legend>
            <div class="row uniform" style="border: 1px solid !important; padding-bottom: 40px !important;">
                <div class="3u 6u$(small)" id="div3" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp From Date:
                    <div class="input-group">
                        <asp:TextBox ID="txtRptFromDate" runat="server" CssClass="form-control taskTimePicker" EnableViewState="false" autocomplete="off"></asp:TextBox>
                        <label class="input-group-addon" for="txtFromDate">
                            <span class="fa fa-calendar"></span>
                        </label>
                    </div>
                </div>
                <div class="3u 6u$(small)" id="div4" runat="server">
                    <i class="fa fa-calendar"></i>&nbsp To Date:
                    <div class="input-group">
                        <asp:TextBox ID="txtRptToDate" runat="server" CssClass="form-control taskTimePicker" EnableViewState="false" autocomplete="off"></asp:TextBox>
                        
                        <label class="input-group-addon" for="txtToDate">
                            <span class="fa fa-calendar"></span>
                        </label>
                    </div>
                </div>
                <div class="3u 6u$(small)" id="div5" runat="server">
                    <i class="fa fa-user"></i>&nbsp Select Employee
                    <asp:DropDownList ID="ddlEmployee" runat="server" DataTextField="EmpName" DataValueField="DomainId" AppendDataBoundItems="true">
                        <asp:ListItem Value="">--- Select Employee ---</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="3u 6u$(small)">
                    <asp:LinkButton ID="lnkMgrRpt" runat="server" CssClass="btn btn-right" Style="margin-top: 25px; background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white" UseSubmitBehavior="true" OnClientClick="return MgrRptExportValidate();" OnClick="lnkMgrRpt_Click">
                        <i class="fa fa-download" style="text-decoration:none !important"></i> Download Excel
                    </asp:LinkButton>
                </div>
            </div>
        </fieldset>
</asp:Content>
