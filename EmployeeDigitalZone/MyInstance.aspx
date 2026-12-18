<%@ Page Title="" Language="C#" MasterPageFile="~/Stms.Master" AutoEventWireup="true" CodeBehind="MyInstance.aspx.cs" Inherits="EmployeeDigitalZone.MyInstance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            var table = $('#TaskTable').DataTable({
                "bInfo": false,
                "bLengthChange": true,
                oLanguage: {
                    sLengthMenu: "_MENU_",
                },
                "order": [],
            });
        })
    </script>
    <asp:UpdatePanel ID="updMain" runat="server">
        <ContentTemplate>
            <div class="panel">
                <div class="panel-heading"><strong>My Timesheets</strong></div>
                <div class="panel-body">
                    <div class="row">
                        <div class="col-lg-12">
                            <table id="TaskTable" width="100%" class="table table-responsive table-hover">
                            <thead>
                                <tr>
                                    <th>Sr. No</th>
                                    <th>Task Date</th>
                                    <th>In Time</th>
                                    <th>Out Time</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <% = GetMyTimesheetRecords() %>
                            </tbody>
                        </table>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
