<%@ Page Title="" Language="C#" MasterPageFile="~/CarBooking.Master" AutoEventWireup="true" CodeBehind="AllBooking.aspx.cs" Inherits="EmployeeDigitalZone.AllBooking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .showHide {
            cursor: pointer;
        }

        input {
            line-height: 1 !important;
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

        #lnkMyRequest {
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
                "scrollY": "460px"
            });
        })




    </script>


    <div class="container-fluid" style="border: 1px solid; border-color: #9E9E9E !important;">



        <table id="jqTable" class="table table-responsive table-hover">
            <thead>
                <tr>
                    <th>Request Id</th>
                    <th>Traveller Name</th> 
                    <th>From Date</th>
                    <th>To Date</th>
                    <th>Booking Location</th>
                    <th>Destination</th>
                    <th>Status</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
                <% = GetData() %>
            </tbody>

        </table>

    </div>
</asp:Content>
