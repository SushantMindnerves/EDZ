<%@ Page Title="" Language="C#" MasterPageFile="~/CarBooking.Master" AutoEventWireup="true" CodeBehind="CBReport.aspx.cs" Inherits="EmployeeDigitalZone.CBReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <script type="text/javascript">

        $(function () {
            <%--$('#<%=txtFromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtToDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });--%>

            $('#<%=txtFromDate.ClientID%>').datepicker({ dateFormat: 'dd-M-yy' });
            $('#<%=txtToDate.ClientID%>').datepicker({ dateFormat: 'dd-M-yy' });

        });

    </script>

     <div class="inner">
        <div class="box" style="margin-top: 0.5px !important; border: 1px solid; border-color: #9E9E9E !important;">
            <div class="row uniform" style="margin-left: 5px !important;">
                <div class="2u 6u$(small)" style="margin-top: 10px !important;">
                    <i class="fa fa-calendar"></i>&nbsp From Date:<asp:TextBox ID="txtFromDate" runat="server" AutoComplete="off">
                    </asp:TextBox>
                </div>


                <div class="2u 6u$(small)" style="margin-top: 10px !important;">
                    <i class="fa fa-calendar"></i>&nbsp To Date:<asp:TextBox ID="txtToDate" runat="server" AutoComplete="off">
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
                    <asp:LinkButton ID="lnkExportReport" runat="server" CssClass="button special" Style="margin-top: 25px;" OnClick="lnkExportReport_Click">
                                            <i class="icon fa-file-excel-o" style="text-decoration:none !important"></i>&nbsp Export
                    </asp:LinkButton>
                </div>


            </div>
            

            <div class="row uniform">
                <div class="12u 6u$(small)">
                    <asp:Panel ID="pnlGrdView" runat="server" ScrollBars="Vertical" Height="460px">
                        <asp:GridView ID="gvViewReport"
                            runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No Record found!"
                            EnableModelValidation="True"
                            GridLines="Both"
                            CssClass="CommentGrid">
                            <AlternatingRowStyle BackColor="White" ForeColor="Black" />
                            <Columns>
                                <asp:BoundField DataField="Id" HeaderText="Request Id" />
                        <asp:BoundField DataField="TravellerName" HeaderText="Traveller Name" />
                        
                        <asp:BoundField DataField="BookingLocation" HeaderText="Booking Location" />
                        <asp:BoundField DataField="TravelFromDate" HeaderText="From Date" />
                        <asp:BoundField DataField="TravelToDate" HeaderText="To Date" />
                        
                        <asp:BoundField DataField="ToPlace" HeaderText="To Place" />
                        <asp:BoundField DataField="ReportingTime" HeaderText="Reporting Time" />
                        <asp:BoundField DataField="ReportingPlace" HeaderText="Reporting Place" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />

                                
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
