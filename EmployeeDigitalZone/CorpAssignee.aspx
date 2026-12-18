<%@ Page Title="" Language="C#" MasterPageFile="~/CorpServiceDesk.Master" AutoEventWireup="true" CodeBehind="CorpAssignee.aspx.cs" Inherits="EmployeeDigitalZone.CorpAssignee" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <style>
        .showHide {
            cursor: pointer;
        }

        input[type="text"], input[type="password"], input[type="email"], select {
            height: 1.75rem !important;
        }

        input, select, textarea {
            line-height: 1 !important;
        }

            input[type='text'], input[type='password'], input[type='email'], select, textarea {
                padding: 0 0.1rem !important;
            }

        #lnkAssignee {
            color: #ffffff !important;
            cursor: pointer;
            background-color: #8a4680 !important;
            /*border: 1px solid #ddd;
            border-bottom-color: transparent;*/
        }

    </style>

    <script type="text/javascript">

        $(document).ready(function () {
            var table = $('#jqTable').DataTable({
                "bInfo": false,
                "bLengthChange": true,
                oLanguage: {
                    sLengthMenu: "_MENU_",
                },
                "order": [],
                "scrollY": true,
                "scrollY": "460px",
            });
        })

    </script>

    <!-- Elements -->

    <div class="container-fluid" style="border: 1px solid; border-color: #9E9E9E !important;">
        <table id="jqTable" class="table table-responsive table-hover">
            <thead>
                <tr>
                    <th>S.NO</th>
                    <th>Request#</th>
                    <th>Status</th>
                    <th>Open Date</th>
                    <th>Assignee Group</th>
                    <th>Assignee Contact Details</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
                <% = GetCorpAssigneeData() %>
            </tbody>

        </table>
    </div>
</asp:Content>
