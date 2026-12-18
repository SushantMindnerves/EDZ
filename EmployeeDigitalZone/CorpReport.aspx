<%@ Page Title="" Language="C#" MasterPageFile="~/CorpServiceDesk.Master" AutoEventWireup="true" CodeBehind="CorpReport.aspx.cs" Inherits="EmployeeDigitalZone.CorpReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <script type="text/javascript">
        $(function () {
            $('#<%=FromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=ToDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });

        });
    </script>

    <style type="text/css">

        #lnkRequestReport {
            color: #ffffff !important;
            cursor: pointer;
            background-color: #8a4680 !important;
            /*border: 1px solid #ddd;
            border-bottom-color: transparent;*/
        }

    </style>
    <div class="inner">
        <div class="box" style="margin-top: 0.5px !important; border: 1px solid; border-color: #9E9E9E !important;">
            <div class="row uniform" style="margin-left: 5px !important;">
                <div class="2u 6u$(small)" style="margin-top: 10px !important;">
                    <i class="fa fa-calendar"></i>&nbsp From Date:<asp:TextBox ID="FromDate" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>


                <div class="2u 6u$(small)" style="margin-top: 10px !important;">
                    <i class="fa fa-calendar"></i>&nbsp ToDate:<asp:TextBox ID="ToDate" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>

                <div class="2u 6u$(small)" style="margin-top: 10px !important;">
                    <i class="fa fa-info-circle"></i>&nbsp Status:
                        <asp:DropDownList runat="server" ID="ddlStatus" CssClass="ddlReportStatus">
                        </asp:DropDownList>

                </div>

                <div class="6u 6u$(small)" style="margin-top: 10px !important;">
                    <asp:LinkButton ID="lnkViewReport" runat="server" CssClass="button special" OnClick="lnkViewReport_Click" Style="margin-top: 25px;">
                                            <i class="icon fa-search" style="text-decoration:none !important"></i>&nbsp Search
                    </asp:LinkButton>
                    <asp:LinkButton ID="lnkExportReport" runat="server" CssClass="button special" OnClick="lnkExportReport_Click" Style="margin-top: 25px;">
                                            <i class="icon fa-file-excel-o" style="text-decoration:none !important"></i>&nbsp Export
                    </asp:LinkButton>
                </div>


            </div>
            <%--NextPreviousFirstLast--%>
            <%--FirstPageText="First" --%>
            <%--LastPageText="Last" --%>

            <div class="row uniform">
                <div class="12u 6u$(small)">
                    <asp:Panel ID="pnlGrdView" runat="server" ScrollBars="Vertical" Height="460px">
                        <asp:GridView ID="grdViewReport"
                            runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No Record found!"
                            EnableModelValidation="True"
                            GridLines="Both"
                            CssClass="CommentGrid">
                            <AlternatingRowStyle BackColor="White" ForeColor="Black" />
                            <Columns>
                                <asp:BoundField DataField="RequestId" HeaderText="Request #" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="OpenDate" HeaderText="Open Date" />
                                <asp:BoundField DataField="Assignee Group" HeaderText="Assignee Group" />
                                <asp:BoundField DataField="Assignee" HeaderText="Assignee Name" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
