<%@ Page Title="Car Booking" Language="C#" MasterPageFile="~/CarBooking.Master" AutoEventWireup="true" EnableViewState="true" CodeBehind="CarBooking.aspx.cs" Inherits="EmployeeDigitalZone.CarBooking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .bootstrap-timepicker-widget table td input {
            width: 52px !important;
            margin: 0;
            text-align: center;
        }


        .RadioCls td {
            width: 300px;
        }
    </style>

    <script type="text/javascript">


        $(function () {
            

            var elementData = document.getElementById('<% = chkFlight.ClientID%>');

            if (elementData.checked)
            {
                var elementDiv = document.getElementById('<% = divFlight.ClientID%>')
                $(elementDiv).show();
            }

            $(elementData).click(function () {
                var elementDiv = document.getElementById('<% = divFlight.ClientID%>');
                console.log(elementDiv);
                    if ($(this).is(":checked")) {
                        $(elementDiv).show();

                    } else {
                        $(elementDiv).hide();

                    }
              });


        });



            $(function () {
            <%--$('#<%=txtFromDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });
            $('#<%=txtToDate.ClientID%>').datepicker({ dateFormat: 'dd-MM-yy' });--%>

            $('#<%=txtFromDate.ClientID%>').datepicker({ dateFormat: 'dd-M-yy' });
            $('#<%=txtToDate.ClientID%>').datepicker({ dateFormat: 'dd-M-yy' });

        });



        $(document).ready(function () {
            $(".timepickerRpt").timepicker();
            SearchText();
        });

        function openModal() {
            $("#myModal").modal({ backdrop: 'static', keyboard: false });
        }

        function SearchText() {
            var elementData = document.getElementById('<% = txtTravellerName.ClientID%>');
            console.log("2");
            $(elementData).autocomplete({
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "CarBooking.aspx/GetEmployeeDetails",
                        data: "{'EmpCode':'" + elementData.value + "'}",
                        dataType: "json",
                        success: function (data) {
                            if (data.d.length > 0) {
                                response($.map(data.d, function (item) {

                                    return {
                                        label: item.split('-')[0],
                                        //val: item.split('-')[1]
                                        val: item.split('-')
                                    }


                                }))
                            } else {
                                document.getElementById('<%=hdfAffectedEndUser.ClientID%>').value = "";
                            }
                        },
                        error: function (result) {
                            document.getElementById('<%=hdfAffectedEndUser.ClientID%>').value = "";
                        }
                    });
                },
                select: function (event, ui) {
                    document.getElementById('<%=hdfAffectedEndUser.ClientID%>').value = (ui.item.val);
                    <%--document.getElementById('<%=txtEmployeeCode.ClientID%>').value = (ui.item.val).split('|')[0];--%>
                    document.getElementById('<%=txtEmployeeCode.ClientID%>').value = (ui.item.val).toString().split(')')[0].split('(')[1];
                }
            });
        }

        //$('#txtTime2').pickatime({});

        function pageLoad(sender, args) {

            $('.incident-time').timepicker();

        };



    </script>




</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .\34 u, .\34 u\24 {
            width: 30.3333333333% !important;
            clear: none;
            margin-left: 0;
            float: left !important;
        }

        /*label {
            color: #555;
            padding: unset !important;
            margin: auto !important;
        }

        label {
            display: block;
            font-size: 0.9rem;
            font-weight: 700;
            margin: 0 0 1rem 0;
            padding: unset !important;
            margin: auto !important;
        }*/

        table {
            margin: 0 0 0 0 !important;
            width: 100%;
        }

        .ddlPading {
            padding-left: 7px !important;
            padding-right: 0px !important;
            max-width: 285px !important;
            width: 285px !important;
        }


        /*.timepicker{
            .form-control{
            background: #fff;
        }

        }*/

        #lnkCreateNewRequest {
            color: #ffffff !important;
            cursor: pointer;
            background-color: #8a4680 !important;
        }


        table tbody tr:nth-child(2n + 1) {
            background-color: none !important;
        }

        table tbody tr:nth-child(2n + 1) {
            background-color: none !important;
        }

        table tbody tr {
            border-color: none !important;
        }

        table tbody tr {
            border: none !important;
        }

        textarea {
            resize: none;
        }

        #header {
            z-index: 100;
        }



        input[type=radio] {
            display: inline;
        }



        /*input[type="radio"] + label {
            position: unset !important;
        }*/

        input[type=checkbox] {
            display: inline;
        }

        /*input[type="checkbox"] + label {
            position: unset !important;
        }*/

        .input-group-addon {
            padding:10px 16px !important;
        }
    </style>


    <input id="hfDomainId" type="hidden" runat="server" />
    <div class="panel panel-default" style="padding: 10px;">
        <div id="Tabs" role="tabpanel">
            <ul class="nav nav-tabs" role="tablist">
                <li class="active">
                    <a href="#Personal Details" aria-controls="RequestDetails" role="tab" data-toggle="tab">
                        <i class="icon fa-info-circle" style="text-decoration: none !important"></i>&nbsp
                        Personal Details
                    </a>
                </li>

            </ul>

            <div id="divRequestType" runat="server">
                <label for="lblRequestType" class="col-sm-3 control-label">
                    Select Booking For:
                </label>

                <div>
                    <asp:RadioButtonList Width="300px" ID="rblTravellerType" class="RadioCls" runat="server" RepeatDirection="Horizontal"
                        AutoPostBack="true" TextAlign="right" OnSelectedIndexChanged="rblTravellerType_SelectedIndexChanged" Style="display: block;">
                        <asp:ListItem Selected="True" Value="Self">Self </asp:ListItem>
                        <asp:ListItem Value="Traveller">On Behalf Of</asp:ListItem>
                    </asp:RadioButtonList>





                </div>
            </div>







            <div class="tab-content" style="padding-top: 20px">
                <div role="tabpanel" class="tab-pane active">
                    <div class="inner">
                        <div class="box">

                            <div class="row uniform">


                                <div class="4u 12u$(small)">
                                    <label>&nbsp Traveller Name</label>
                                    <asp:TextBox ID="txtTravellerName" runat="server" placeholder="Search Employee" Enabled="false"></asp:TextBox>
                                    <asp:HiddenField ID="hdfAffectedEndUser" runat="server" Value="" />
                                </div>

                                <div class="4u 12u$(small)">
                                    <label>&nbsp Employee Code</label>
                                    <asp:TextBox ID="txtEmployeeCode" runat="server" placeholder="Employee Code" Enabled="false"></asp:TextBox>

                                </div>

                                <div class="4u 12u$(small)">
                                    <label for="priority-low">&nbsp Mobile No.</label>
                                    <asp:TextBox ID="txtMobNo" runat="server" placeholder="Mobile No." Enabled="true"></asp:TextBox>

                                </div>


                            </div>




                        </div>

                    </div>
                </div>


                <ul class="nav nav-tabs" role="tablist">
                    <li class="active">
                        <a href="#Travel Details" aria-controls="RequestDetails" role="tab" data-toggle="tab">
                            <i class="icon fa-info-circle" style="text-decoration: none !important"></i>&nbsp
                        Travel Details
                        </a>
                    </li>

                </ul>



                <div class="row uniform">
                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp Purpose of Travel</label>
                        <asp:TextBox ID="txtPurpose" runat="server" placeholder="Purpose of Travel" Enabled="true"></asp:TextBox>
                    </div>



                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp Booking Location</label>
                        <div class="select-wrapper">
                            <asp:DropDownList ID="ddlCity" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged" runat="server" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>

                    </div>

                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp No. of Persons</label>
                        <asp:TextBox ID="txtTotalPerson" runat="server" placeholder="No. of Persons" Enabled="true"></asp:TextBox>
                    </div>

                </div>

                <div class="row uniform">




                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp From Date</label>
                        <asp:TextBox ID="txtFromDate" runat="server" placeholder="From Date" Enabled="true"></asp:TextBox>
                    </div>

                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp To Date</label>
                        <asp:TextBox ID="txtToDate" runat="server" placeholder="To Date" Enabled="true"></asp:TextBox>
                    </div>

                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp Reporting Place</label>
                        <asp:TextBox ID="txtRepPlace" runat="server" placeholder="Reporting Place" Enabled="true"></asp:TextBox>
                    </div>

                </div>

                <div class="row uniform">


                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp Destination</label>
                        <asp:TextBox ID="txtToPlace" runat="server" placeholder="To Place" Enabled="true"></asp:TextBox>
                    </div>



                    <div class="4u 12u$(small)">





                        <label for="priority-low">&nbsp Reporting Time</label>

                        <div class="input-group bootstrap-timepicker timepicker">
                            <asp:TextBox ID="txtRepTime" CssClass="form-control timepickerRpt" runat="server"></asp:TextBox>
                            <span class="input-group-addon" ><i class="glyphicon glyphicon-time"></i></span>
                        </div>


                    </div>

                    <div class="4u 12u$(small)">
                        <label for="priority-low">&nbsp Admin Contact Number</label>
                        <asp:TextBox ID="txtAdminNo" runat="server" Enabled="false"></asp:TextBox>
                    </div>

                </div>




                <div class="row uniform">
                    <div class="4u 12u$(small)">



                        <asp:CheckBox ID="chkFlight" Class="chkFlight" Text="Having Flight" name="chkFlight" runat="server" Enabled="true" />



                    </div>
                </div>

                <div id="divFlight" runat="server" style="display: none">



                    <ul class="nav nav-tabs" role="tablist">
                        <li class="active">
                            <a href="#Flight Details" aria-controls="RequestDetails" role="tab" data-toggle="tab">
                                <i class="icon fa-info-circle" style="text-decoration: none !important"></i>&nbsp
                                     Flight Details(If any)
                            </a>
                        </li>

                    </ul>


                    <div class="row uniform">

                        <div class="4u 12u$(small)">
                            <label for="priority-low">&nbsp Flight No.</label>
                            <asp:TextBox ID="txtFlightNo1" runat="server" placeholder="Flight No." Enabled="true"></asp:TextBox>
                        </div>

                        <div class="4u 12u$(small)">
                            <label for="priority-low">&nbsp From-To-Location</label>
                            <asp:TextBox ID="txtFromToLoc1" runat="server" placeholder="From-To Location" Enabled="true"></asp:TextBox>
                        </div>

                        <div class="4u 12u$(small)">
                            <label for="priority-low">&nbsp Airline</label>
                            <asp:TextBox ID="txtAirline1" runat="server" placeholder="Airline Name" Enabled="true"></asp:TextBox>
                        </div>

                        <div class="4u 12u$(small)">

                            <label for="priority-low">&nbsp Time</label>


                            <div class="input-group bootstrap-timepicker timepicker">
                                <asp:TextBox ID="txtTime1"  CssClass="form-control timepickerRpt" runat="server"></asp:TextBox>
                                <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                            </div>


                        </div>


                    </div>


                </div>


            </div>


            <div class="row uniform">
                <div class="6u 12u$(small)">
                    <label for="priority-low">&nbsp Remarks</label>
                    <asp:TextBox ID="txtRemarks" runat="server" placeholder="Remarks" Enabled="true" Rows="2"></asp:TextBox>
                </div>
            </div>
            <div class="row uniform">
                <div class="4u 12u$(small)">
                    <label for="priority-low">&nbsp </label>
                    <asp:TextBox ID="txtComments" runat="server" placeholder="Comments" Enabled="true" Visible="false"></asp:TextBox>
                </div>
            </div>



        <div class="row uniform">
            <ul class="actions">
                <li runat="server" id="libtnSubmit">

                    <asp:LinkButton ID="lnkSubmit" runat="server" CssClass="button special" OnClientClick="return Upload()" OnClick="lnkSubmit_Click">
                        <i class="icon fa-paper-plane " style="text-decoration:none !important"></i> Submit
                    </asp:LinkButton>

                </li>
                <li>
                    <asp:LinkButton ID="lnkCancel" runat="server" CssClass="button special" OnClientClick="Confirm()" Visible="false" OnClick="lnkCancel_Click">
                            
                        <i class="icon fa-paper-plane " style="text-decoration:none !important"></i> Cancel Request
                    </asp:LinkButton>

                </li>

                <li runat="server" id="li3">

                    <asp:LinkButton ID="lnkApprove" runat="server" CssClass="button special" OnClientClick="return Upload()" Visible="false" OnClick="lnkApprove_Click">
                        <i class="icon fa-paper-plane " style="text-decoration:none !important"></i> Approve
                    </asp:LinkButton>

                </li>

                <li>
                    <asp:LinkButton ID="lnkReject" runat="server" CssClass="button special" OnClientClick="return Upload()" Visible="false" OnClick="lnkReject_Click">
                        <i class="icon fa-paper-plane " style="text-decoration:none !important"></i> Reject
                    </asp:LinkButton>

                </li>

                <li runat="server" id="li4"></li>



                <li runat="server" id="libtnReset"></li>

            </ul>
        </div>




    </div>
    </div>
   

   
    <script>

        

        $(function () {
            //var dt= new Date();
            //console.log(dt);
            //$("#txtTime1").timepicker({
            //    showInputs: false
            //});
            
        })
    </script>
</asp:Content>

