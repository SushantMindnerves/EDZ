<%@ Page Title="" Language="C#" MasterPageFile="~/CEO.Master" AutoEventWireup="true" CodeBehind="CEOQuesSugg.aspx.cs" Inherits="EmployeeDigitalZone.CEOQuesSugg" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        #main {
            padding: 6rem 0 3rem 0 !important;
        }

        input[type="button"], button, .button {
            background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);
            color: #ffffff !important;
        }

            input[type="button"]:hover, button:hover, .button:hover {
                /*background-color: #085846;*/
                background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);
                color: #ffffff !important;
            }

        .backbuttonStyle {
            height: 40px;
            margin-right: 4px;
            margin-left: 4px;
            padding-right: 8px;
            padding-left: 8px;
            border: 1px solid #085846;
            background-color: #085846;
            width: 100px;
            color: #FFFFFF;
            background-repeat: repeat-x;
            background-position: center center;
            font-weight: bold;
            cursor: hand;
            border-radius: 15px 15px;
        }

        .download-but {
            width: fit-content;
            margin: 10px;
        }

        input[type=radio] {
            display: none !important;
        }

        .row {
            margin: 0px 0 5px -2rem !important;
        }

        .text {
            max-width: 100% !important;
        }

        .modalPopup {
            background: #fff;
            border: 1px solid #ccc;
            padding: 20px;
            width: 300px;
        }

          .modalBackground {
            background: #000;
            opacity: 0.7;
        }

        .textboxcss {
            margin: -10px 0px 10px 0px;
            width: 100%;
            border: 1px solid #085846;
            padding: 2px 10px;
        }
    </style>

    <script type="text/javascript">
        function GetLength(txtField, txtCntFld, cnt) {
            var TtxtField = document.getElementById(txtField).value.length;
            var TtxtCntFld = document.getElementById(txtCntFld);
            var charsremain = parseInt(cnt) - parseInt(TtxtField);
            TtxtCntFld.innerHTML = charsremain + " chars remaining";
        }

        function quitBox(cmd) {
            if (cmd == 'quit') {
                open(location, '_self').close();
            }
            return false;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="conatiner-fluid" style="margin-right: 80px;">
        <div class="container" style="border: 1px solid #000000; padding: 10px !important;">
            <asp:Panel ID="pnlData" runat="server" Visible="false" Width="100%">
                <div class="row">
                    <div class="col-md-9">
                        <img src="images/Connect-Home%20page-Logo.jpg" />
                    </div>
                       <% if (user != null && !string.IsNullOrEmpty(user.DomainID) && (user.DomainID == "33682"))
                         { %>
                    <div class="col-md-2">                      
                        <asp:Button ID="btnDownloadExcelData" runat="server" Text="Download Report"
                            UseSubmitBehavior="false" CssClass="backbuttonStyle download-but" OnClick="btnOpenPopup_Click" />
                    </div>
                      <% } %>
                </div>

                <div>
                    <!-- Your existing content -->

                    <!-- Panel for the pop-up content -->
                    <asp:Panel ID="popupPanel" runat="server" CssClass="modalPopup" Style="display: none;">
                        <div id="dateFilterPopup" title="Date Filter">
                            <label>From Date:</label>
                            <asp:TextBox ID="txtFromDate" TextMode="Date" CssClass="textboxcss" runat="server"></asp:TextBox>
                            <label>To Date:</label>
                            <asp:TextBox ID="txtToDate" TextMode="Date" CssClass="textboxcss" runat="server"></asp:TextBox>
                            <hr />
                            <asp:Button ID="Button1" runat="server" Text="download"
                                UseSubmitBehavior="false" CssClass="backbuttonStyle download-but" OnClick="btnDownloadExcelData_Click" />
                            <asp:Button ID="btnClosePopup" runat="server" Text="Close"
                                UseSubmitBehavior="false" CssClass="backbuttonStyle download-but" />
                        </div>
                        <!-- Your pop-up content goes here -->
                        <%--<asp:Button ID="btnClosePopup" runat="server" Text="Close" />--%>
                    </asp:Panel>

                    <!-- ModalPopupExtender -->
                    <ajaxToolkit:ModalPopupExtender ID="modalPopup" runat="server" TargetControlID="btnHiddenTarget" PopupControlID="popupPanel"
                        CancelControlID="btnClosePopup" BackgroundCssClass="modalBackground">
                    </ajaxToolkit:ModalPopupExtender>

                    <!-- Hidden button to serve as the target control for the ModalPopupExtender -->
                    <asp:Button ID="btnHiddenTarget" runat="server" Style="display: none;" />
                </div>

                <div class="row">
                    <div class="col-md-2">
                        Identity
                    </div>
                    <div class="col-md-10">
                        <asp:RadioButtonList ID="rblIdentity" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblIdentity_SelectedIndexChanged">
                            <asp:ListItem Text="Disclose" Value="Disclose"></asp:ListItem>
                            <asp:ListItem Text="Anonymous" Value="Anonymous"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:Label ID="lblIdn" runat="server" CssClass="green"></asp:Label>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-2">
                        Category
                    </div>
                    <div class="col-md-10">
                        <asp:RadioButtonList ID="rblPurpose" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Idea" Value="Idea"></asp:ListItem>
                            <asp:ListItem Text="Suggestion" Value="Suggestion"></asp:ListItem>
                            <asp:ListItem Text="Complaint" Value="Complaint"></asp:ListItem>
                            <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-2">
                        Subject
                    </div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="text"></asp:TextBox>
                        <span style="color: Red;">*</span>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Subject" Style="color: red"
                            ValidationGroup="required" ControlToValidate="txtSubject">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-2">
                        Message
                    </div>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" CssClass="text"
                            Rows="5" Columns="40">
                        </asp:TextBox>
                        <span style="color: Red">*</span>
                        <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>
                        <asp:RequiredFieldValidator
                            ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Message" ValidationGroup="required" Style="color: red"
                            ControlToValidate="txtMessage">
                        </asp:RequiredFieldValidator>
                        <asp:Label ID="lblMsg" runat="server" CssClass="message"></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:Label ID="lblName" runat="server" CssClass="green"></asp:Label>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <asp:Button ID="btnSubmit" runat="server" Text="Send" UseSubmitBehavior="false" CssClass="backbuttonStyle" OnClick="btnSubmit_Click"
                            ValidationGroup="required" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" UseSubmitBehavior="false" CssClass="backbuttonStyle"
                            OnClick="btnReset_Click" />
                    </div>
                </div>

            </asp:Panel>
            <asp:Panel ID="pnlThnk" runat="server" Visible="false" Width="100%">
                <table width="100%" border="0">
                    <tr>
                        <td style="text-align: center; height: 300px; padding: 1%;">
                            <img src="images/thnku.jpg" />
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center; padding: 2%;">
                            <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="ButtonStyle" OnClientClick="return quitBox('quit');" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>   
</asp:Content>
