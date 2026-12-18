<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="EmployeeDigitalZone.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
        $(function () {
            $('#<%=lnk_UpdateAadhar.ClientID%>').hide();

            $('#<%= chkConfirm.ClientID%>').change(function () {

                if (this.checked) {
                    $('#<%= lnk_UpdateAadhar.ClientID%>').show();
                }
                else {
                    $('#<%=lnk_UpdateAadhar.ClientID%>').hide();
                }
            });
            $(".ufile").click(function () {
                console.log("hi");
                console.log($(".ufile").text());
            });
            function DownloadFile(fileName) {
                console.log(fileName);
            }
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	 <%--<div style="display: flex; justify-content: flex-end; align-items: center;"">
	
		<a href="Dashboard.aspx" class="btn " style ="background:#00827e ; color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>--%>

    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            else
                return true;
        }
        function DownloadFile(fileName) {
            console.log(fileName);
        }
        //function openPopup() {
        //    debugger;
        //    $("#EducationModal").modal('show');

        //    e.preventDefault();
        //    document.getElementById("txtCourseType").value = "hai";

        //}

    </script>


    <div class="inner">
        <header class="align-center">
            <p class="headerspan">Incase of any discrepancy, kindly contact your respective BU HR.</p>
        </header>
    </div>


    <!-- -->
    <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="myModal" role="dialog" style="position: fixed !important; top: 10% !important;">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content" style="width: 345px !important;">
                    <div class="modal-header">
                        <button type="button" class="close" style="height: 10px !important" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Enter Valid Mobile Number</h4>
                    </div>
                    <div class="modal-body">

                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <label for="priority-low"><i class="fa fa-phone"></i>&nbsp Mobile No: <span style="color: red;">*</span></label>
                                <%--<asp:TextBox ID="txt1" Text="+91" runat="server"></asp:TextBox>--%>
                                <div style="width: 100%;">
                                    <div style="width: 12%; float: left; text-align: center; border: 1px solid #9E9E9E; border-right: none; padding: 8px;">+91</div>
                                    <div style="width: 88%; float: right;">
                                        <asp:TextBox ID="txtMobileNo" runat="server" placeholder="Mobile No." onkeypress="return isNumberKey(event)" autocomplete="off" MaxLength="10"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rqmobileno" runat="server" ControlToValidate="txtMobileNo" ErrorMessage="Enter Mobile Number!" ValidationGroup="mobilevalidate" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator runat="server" ID="regularExpMobile" ValidationExpression="[0-9]{10}" ControlToValidate="txtMobileNo" ValidationGroup="mobilevalidate" ForeColor="Red" ErrorMessage="Enter 10 digit Mobile Number!" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <%-- <span style=" border:1px !important; border-color: #9E9E9E !important; background-color:antiquewhite " >+91</span> <asp:TextBox ID="txtMobileNo" runat="server" placeholder="Mobile No." onkeypress="return isNumberKey(event)" autocomplete="off" MaxLength="10" ></asp:TextBox>--%>
                            </div>
                        </div>

                        <div class="row uniform" style="text-align: center;">
                            <ul class="actions">
                                <li>
                                    <asp:LinkButton ID="lnkSubmit" runat="server" CssClass="button special" Style="float: right!important" OnClick="lnkSubmit_Click" ValidationGroup="mobilevalidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Update
                                    </asp:LinkButton>
                                </li>
                            </ul>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

    <!-- update whatsapp Mobile -->
    <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="WhatsappModal" role="dialog" style="position: fixed !important; top: 10% !important;">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content" style="width: 345px !important;">
                    <div class="modal-header">
                        <button type="button" class="close" style="height: 10px !important" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Enter Valid WhatsApp Number</h4>
                    </div>
                    <div class="modal-body">

                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <label for="priority-low"><i class="fa fa-phone"></i>&nbsp WhatsApp Number: <span style="color: red;">*</span></label>
                                <div style="width: 100%;">
                                    <div style="width: 12%; float: left; text-align: center; border: 1px solid #9E9E9E; border-right: none; padding: 8px;">+91</div>
                                    <div style="width: 88%; float: right;">
                                        <asp:TextBox ID="txtWhatsappNo" runat="server" placeholder="Whatapp Number" onkeypress="return isNumberKey(event)" autocomplete="off" MaxLength="10"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtWhatsappNo" ErrorMessage="Enter whatspp Mobile Number!" ValidationGroup="whatsappvalidate" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator5" ValidationExpression="[0-9]{10}" ControlToValidate="txtWhatsappNo" ValidationGroup="whatsappvalidate" ForeColor="Red" ErrorMessage="Enter 10 digit Mobile Number!" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <%-- <span style=" border:1px !important; border-color: #9E9E9E !important; background-color:antiquewhite " >+91</span> <asp:TextBox ID="txtMobileNo" runat="server" placeholder="Mobile No." onkeypress="return isNumberKey(event)" autocomplete="off" MaxLength="10" ></asp:TextBox>--%>
                            </div>
                        </div>

                        <div class="row uniform" style="text-align: center;">
                            <ul class="actions">
                                <li>
                                    <asp:LinkButton ID="lnkWhatsappUpdate" runat="server" CssClass="button special" Style="float: right!important" OnClick="lnkWhatsappUpdate_Click" ValidationGroup="whatsappvalidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Update
                                    </asp:LinkButton>
                                </li>
                            </ul>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

    <!-- -->
    <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="AadharModal" role="dialog" style="position: fixed !important; top: 10% !important;">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content" style="width: 345px !important;">

                    <div class="modal-header">
                        <button type="button" class="close" style="height: 10px !important" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Enter Valid Aadhaar Card Number</h4>
                    </div>

                    <div class="modal-body">
                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <label for="priority-low"><i class="fa fa-building-o"></i>&nbsp Aadhaar Card Number: <span style="color: red;">*</span></label>
                                <div style="width: 100%;">
                                    <div style="width: 99%; float: right;">
                                        <asp:TextBox ID="txtAadharNo" runat="server" placeholder="Aadhaar Card Number" onkeypress="return isNumberKey(event)" autocomplete="off" MaxLength="12"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAadharNo" ErrorMessage="Enter Aadhaar Card Number!"
                                            ValidationGroup="aadharvalidate" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ValidationExpression="[0-9]{12}" ControlToValidate="txtAadharNo"
                                            ValidationGroup="aadharvalidate" ForeColor="Red" ErrorMessage="Enter 12 digit Aadhaar Card Number!" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <div style="width: 100%;">
                                    <div style="width: 99%; float: right;">
                                        <label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Upload Aadhaar Copy:</label>
                                        <asp:FileUpload ID="FileUploadControl" AllowMultiple="false" runat="server" />
                                        <asp:RequiredFieldValidator ErrorMessage="Please select File to upload" ControlToValidate="FileUploadControl"
                                            runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="aadharvalidate" />
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF)$"
                                            ControlToValidate="FileUploadControl" runat="server" ForeColor="Red" ErrorMessage="Please select a valid jpg or PDF File file."
                                            Display="Dynamic" ValidationGroup="aadharvalidate" />
                                    </div>
                                </div>
                            </div>
                        </div>


                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <div style="width: 100%;">
                                    <div style="width: 99%; float: right;">
                                        <asp:CheckBox ID="chkConfirm" runat="server" Text="Please Select if you are sure to Submit the data" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row uniform" style="text-align: center;">
                            <ul class="actions">
                                <li>
                                    <asp:LinkButton ID="lnk_UpdateAadhar" runat="server" CssClass="button special" Style="float: right!important" OnClick="lnk_UpdateAadhar_Click" ValidationGroup="aadharvalidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Submit
                                    </asp:LinkButton>
                                </li>
                            </ul>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

    <!-- -->
    <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="EducationModal" role="dialog" style="position: fixed !important; top: 10% !important;">
            <%--<div class="modal fade" id="EducationModal" role="dialog">--%>
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content" style="width: 100% !important;">

                    <div class="modal-header">
                        <%--<button type="button" class="close" style="height: 10px !important"   runat="server" onclick="btnClose_Click">&times;</button>--%>
                        <h4 class="modal-title">Education Details</h4>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanelEducation" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 40%"><b>Select Certificate</b></td>
                                        <td style="width: 60%">


                                            <asp:DropDownList runat="server" ID="ddlCertificate" AutoPostBack="true" Width="85%" OnSelectedIndexChanged="ddlCertificate_SelectedIndexChanged"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ErrorMessage="Please select certificate for update" ControlToValidate="ddlCertificate" InitialValue="0"
                                                runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="educationValidate" />

                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Course Type</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtCourseType"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Branch Study</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtBranchStudy"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Duration</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtDuration"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Periods</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtPeriods"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Document</b></td>
                                        <td style="width: 60%">
                                            <asp:FileUpload ID="fileUploadEducationDoc" AllowMultiple="false" runat="server" />
                                            <asp:Label ID="lblFileUploadEducationDoc" runat="server" Visible="false"></asp:Label>
                                            <%-- <asp:RequiredFieldValidator ErrorMessage="Please select File to upload" ControlToValidate="fileUploadEducationDoc"
                                            runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="educationValidate" />--%>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF)$"
                                                ControlToValidate="fileUploadEducationDoc" runat="server" ForeColor="Red" ErrorMessage="Please select a valid jpg or PDF File file."
                                                Display="Dynamic" ValidationGroup="educationValidate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: center;">
                                            <asp:LinkButton ID="lnkUpdateEducation" runat="server" CssClass="button special" OnClick="lnkUpdateEducation_Click" ValidationGroup="educationValidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Update
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkCloseEducation" runat="server" CssClass="button special" OnClick="lnkCloseEducation_Click">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Close
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Label ID="lblMessageEducation" runat="server" ForeColor="green" Font-Bold="true"></asp:Label>
                                        </td>
                                    </tr>

                                </table>

                                <%--                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <div style="width: 100%;">
                                    <div style="width: 99%; float: right;">
                                        <label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Upload Aadhaar Copy:</label>
                                        <asp:FileUpload ID="FileUpload1" AllowMultiple="false" runat="server" />
                                        <asp:RequiredFieldValidator ErrorMessage="Please select File to upload" ControlToValidate="FileUploadControl"
                                            runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="aadharvalidate" />
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF)$"
                                            ControlToValidate="FileUploadControl" runat="server" ForeColor="Red" ErrorMessage="Please select a valid jpg or PDF File file."
                                            Display="Dynamic" ValidationGroup="aadharvalidate" />
                                    </div>
                                </div>
                            </div>
                        </div>--%>

                                <%--<div class="row uniform" style="text-align: center;">
                            <ul class="actions">
                                <li>--%>
                                <%--   <asp:LinkButton ID="LinkButton1" runat="server" CssClass="button special" Style="float: right!important" OnClick="lnk_UpdateAadhar_Click" ValidationGroup="aadharvalidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Submit
                                    </asp:LinkButton>--%>
                                <%--</li>
                            </ul>
                        </div>--%>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lnkUpdateEducation" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

        <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="PreviousExperienceModal" role="dialog" style="position: fixed !important; top: 10% !important;">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content" style="width: 100% !important;">

                    <div class="modal-header">
                        <h4 class="modal-title">Employment Details</h4>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanelEmployment" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 40%"><b>Select Compnay</b></td>
                                        <td style="width: 60%">
                                            <asp:DropDownList runat="server" ID="ddlCompany" AutoPostBack="true" Width="85%" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ErrorMessage="Please select company for update" ControlToValidate="ddlCompany" InitialValue="0"
                                                runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="previousExperienceValidate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Job Role</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtJobRole"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Industry</b></td>
                                        <td style="width: 60%">
                                            <asp:TextBox runat="server" ID="txtIndustry"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 40%"><b>Document</b></td>
                                        <td style="width: 60%">
                                            <asp:FileUpload ID="fileUploadEmploymentDoc" AllowMultiple="false" runat="server" />
                                            <asp:Label ID="lblFileUploadEmploymentDoc" runat="server" Visible="false"></asp:Label>
                                            <%-- <asp:RequiredFieldValidator ErrorMessage="Please select File to upload" ControlToValidate="fileUploadEmploymentDoc"
                                            runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="previousExperienceValidate" />--%>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF)$"
                                                ControlToValidate="fileUploadEmploymentDoc" runat="server" ForeColor="Red" ErrorMessage="Please select a valid jpg or PDF File file."
                                                Display="Dynamic" ValidationGroup="previousExperienceValidate" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: center;">
                                            <asp:LinkButton ID="lnkUpdatePreviousExperience" runat="server" CssClass="button special" OnClick="lnkUpdatePreviousExperience_Click" ValidationGroup="previousExperienceValidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Update
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkClosePreviousExperience" runat="server" CssClass="button special" OnClick="lnkClosePreviousExperience_Click">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Close
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>

                                <%--                        <div class="row uniform">
                            <div class="12u 12u$(small)">
                                <div style="width: 100%;">
                                    <div style="width: 99%; float: right;">
                                        <label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Upload Aadhaar Copy:</label>
                                        <asp:FileUpload ID="FileUpload1" AllowMultiple="false" runat="server" />
                                        <asp:RequiredFieldValidator ErrorMessage="Please select File to upload" ControlToValidate="FileUploadControl"
                                            runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="aadharvalidate" />
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.pdf|.PDF)$"
                                            ControlToValidate="FileUploadControl" runat="server" ForeColor="Red" ErrorMessage="Please select a valid jpg or PDF File file."
                                            Display="Dynamic" ValidationGroup="aadharvalidate" />
                                    </div>
                                </div>
                            </div>
                        </div>--%>

                                <%--<div class="row uniform" style="text-align: center;">
                            <ul class="actions">
                                <li>--%>
                                <%--   <asp:LinkButton ID="LinkButton1" runat="server" CssClass="button special" Style="float: right!important" OnClick="lnk_UpdateAadhar_Click" ValidationGroup="aadharvalidate">
                                         <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;"></i>&nbsp; Submit
                                    </asp:LinkButton>--%>
                                <%--</li>
                            </ul>
                        </div>--%>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lnkUpdatePreviousExperience" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

    <!-- Elements -->
    <h3 id="elements"><u><b>My Profile:</b></u></h3>
    <div class="row 200%" id="empProfileSection">
        <div class="6u 12u$(medium)">
            <div class="table-wrapper" id="Personal">
                <table class="alt">
                    <tbody>
                        <tr>
                            <td><b>Employee Name</b></td>
                            <td>
                                <asp:Label ID="lblEmpName" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Date Of Birth</b></td>
                            <td>
                                <asp:Label ID="lblDOB" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Gender</b></td>
                            <td>
                                <asp:Label ID="lblGender" runat="server"></asp:Label></td>
                        </tr>
                        <%--    <tr>
                            <td><b>Marital Status</b></td>
                            <td>
                                <asp:Label ID="lblMaritalStatus" runat="server"></asp:Label></td>
                        </tr>--%>
                        <tr>
                            <td><b>Mobile Number</b></td>
                            <td>
                                <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                                <%-- <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;" onclick="javascript:return false;" title="Update Mobile No"></i>--%>
                                <a id="btnUpdateMobileNo" style="cursor: pointer; float: right;" data-toggle="modal" data-target="#myModal" runat="server" onclick="javascript:return false;">
                                    <span style="font-size: 13px; font-weight: bold;"><i class="icon fa-pencil" style="text-decoration: none !important; font-size: 12px;" onclick="javascript:return false;" title="Update Mobile No."></i>Update Mobile No.</span>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td><b>WhatsApp Mobile Number</b></td>
                            <td>
                                <asp:Label ID="lblwhatsappNo" runat="server"></asp:Label>
                                <%-- <i class="icon fa-pencil" style="text-decoration:none !important;font-size: 20px;" onclick="javascript:return false;" title="Update Mobile No"></i>--%>
                                <a id="A1" style="cursor: pointer; float: right;" data-toggle="modal" data-target="#WhatsappModal" runat="server" onclick="javascript:return false;">
                                    <span style="font-size: 13px; font-weight: bold;"><i class="icon fa-pencil" style="text-decoration: none !important; font-size: 12px;" onclick="javascript:return false;" title="Update whatsapp No."></i>Update WhatsApp Number</span>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td><b>PAN Number</b></td>
                            <td>
                                <asp:Label ID="lblPAN" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td><b>Aadhaar Number</b></td>
                            <td>
                                <asp:Label ID="lblAadhaar" runat="server"></asp:Label>

                                <a id="btnUpdateAadharNo" style="cursor: pointer; float: right;" data-toggle="modal" data-target="#AadharModal" runat="server" onclick="javascript:return false;">
                                    <span style="font-size: 13px; font-weight: bold;">
                                        <i class="icon fa-pencil" style="text-decoration: none !important; font-size: 12px;" onclick="javascript:return false;" title="Update Aadhar No."></i>Update Aadhar No.</span>
                                </a>

                                <%--<a id="downloadAadhar" style="cursor: pointer;" runat="server"  OnClick="" >
                                    <span style="font-size: 13px; font-weight: bold;">
                                        <i class="icon fa-download" style="text-decoration: none !important; font-size: 12px;" title="Downlaod Aadhar No."></i>Download</span>
                                </a>--%>

                                <asp:LinkButton runat="server" ID="lnkdownloadAadhar" OnClick="lnkdownloadAadhar_Click" Visible="false">
                                    <span style="font-size: 13px; font-weight: bold;">
                                        <i class="icon fa-download" style="text-decoration: none !important; font-size: 12px;" title="Downlaod Aadhaar Card Copy"></i>Download Aadhaar Card Copy</span>
                                </asp:LinkButton>


                            </td>
                        </tr>
                        <tr>
                            <td><b>Passport Number</b></td>
                            <td>
                                <asp:Label ID="lblPassport" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Insurance Card</b></td>
                            <td>
                                <asp:GridView ID="gvFiles" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="gvFiles_RowCommand" ShowHeader="False" style="margin-bottom: 0px;">  
                                    <Columns>  
                                        <asp:TemplateField>  
                                            <ItemTemplate>  
                                                <asp:LinkButton ID="lnkDownload" runat="server" CausesValidation="False" CommandArgument='<%# Eval("FileName") %>'  
                                                    CommandName="Download" Text='<%# Eval("RefName") %>' />  
                                            </ItemTemplate>  
                                        </asp:TemplateField>
                                    </Columns>  
                                </asp:GridView>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <h4><b>Address</b></h4>
            <div class="table-wrapper" id="Address">
                <asp:GridView ID="gvAddress" AutoGenerateColumns="false" runat="server" class="alt">
                    <Columns>
                        <asp:BoundField DataField="stras" HeaderText="Address" />
                        <asp:BoundField DataField="Ort01" HeaderText="City" />
                        <asp:BoundField DataField="Locat" HeaderText="Location" />
                        <asp:BoundField DataField="State" HeaderText="State" />
                        <asp:BoundField DataField="Pstlz" HeaderText="PIN Code" />
                        <asp:BoundField DataField="Telnr" HeaderText="Contact No." />

                    </Columns>
                    <EmptyDataTemplate>
                        <asp:Label ID="lblEmptyAddress" runat="server">No data available</asp:Label>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
            <h4><b>Education Information
                <a id="aEducationUpdate" style="cursor: pointer; float: right; text-decoration: underline; color: #8a4680;" data-toggle="modal" data-target="#EducationModal" runat="server" onclick="javascript:return false;">
                    <span style="font-size: 13px; font-weight: bold;"><i class="icon fa-pencil" style="text-decoration: none !important; font-size: 12px;" onclick="javascript:return false;" title="Update Education Details"></i>Update Education Details</span>
                </a>
            </b></h4>
            <div class="table-wrapper" id="Education">

                <asp:GridView ID="gvEducation" AutoGenerateColumns="false" runat="server" class="alt">
                    <Columns>
                        <asp:BoundField DataField="CertificateText" HeaderText="Certificate" />
                        <asp:BoundField DataField="Insti" HeaderText="Institute" />
                        <asp:BoundField DataField="Begda" HeaderText="From Date" />
                        <asp:BoundField DataField="Endda" HeaderText="To Date" />
                        <asp:BoundField DataField="CourseType" HeaderText="Course Type" />
                        <asp:BoundField DataField="BranchStudy" HeaderText="Branch Of Study" />
                        <asp:BoundField DataField="Duration" HeaderText="Duration" />
                        <%--<asp:BoundField DataField="Periods" HeaderText="Period(Years/Months/Days)" />--%>
                        <asp:BoundField DataField="Periods" HeaderText="Period" />
                        <asp:BoundField DataField="Documents" HeaderText="Documents" />

                    </Columns>
                    <EmptyDataTemplate>
                        <asp:Label ID="lblEmptyEducation" runat="server">No data available</asp:Label>
                    </EmptyDataTemplate>
                </asp:GridView>

            </div>

        </div>
        <div class="6u 12u$(medium)">
            <div class="table-wrapper" id="Official">
                <table class="alt">
                    <tbody>
                        <tr>
                            <td><b>Employee Code</b></td>
                            <td>
                                <asp:Label ID="lblEmpCode" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Employee Email</b></td>
                            <td>
                                <asp:Label ID="lblEmpEmail" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Employee Location</b></td>
                            <td>
                                <asp:Label ID="lblEmpLocation" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>State</b></td>
                            <td>
                                <asp:Label ID="lblOfficeState" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Joining Date</b></td>
                            <td>
                                <asp:Label ID="lblJoiningDate" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>BU</b></td>
                            <td>
                                <asp:Label ID="lblBU" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Vertical</b></td>
                            <td>
                                <asp:Label ID="lblVertical" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Department</b></td>
                            <td>
                                <asp:Label ID="lblDepartment" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Function</b></td>
                            <td>
                                <asp:Label ID="lblFunction" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Designation</b></td>
                            <td>
                                <asp:Label ID="lblDesignation" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Grade</b></td>
                            <td>
                                <asp:Label ID="lblGrade" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Reporting Manager</b></td>
                            <td>
                                <asp:Label ID="lblReportingManager" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Company</b></td>
                            <td>
                                <asp:Label ID="lblCompany" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td><b>Cost Center</b></td>
                            <td>
                                <asp:Label ID="lblCostCenter" runat="server"></asp:Label></td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <h4><b>Previous Experience
                <a id="aPreviousExperienceUpdate" style="cursor: pointer; float: right; text-decoration: underline; color: #8a4680;" data-toggle="modal" data-target="#PreviousExperienceModal" runat="server" onclick="javascript:return false;">
                    <span style="font-size: 13px; font-weight: bold;"><i class="icon fa-pencil" style="text-decoration: none !important; font-size: 12px;" onclick="javascript:return false;" title="Update Previous Experience"></i>Update Previous Experience</span>
                </a>

                </b></h4>
            <div class="table-wrapper" id="Experience">

                <asp:GridView ID="gvExperience" AutoGenerateColumns="false" runat="server" class="alt">
                    <Columns>
                        <asp:BoundField DataField="Arbgb" HeaderText="Company" />
                        <asp:BoundField DataField="Ort01" HeaderText="City" />
                        <asp:BoundField DataField="Begda" HeaderText="Joining Date" />
                        <asp:BoundField DataField="Endda" HeaderText="Releaving Date" />
                        <asp:BoundField DataField="JobRole" HeaderText="Job Role" />
                        <asp:BoundField DataField="Industry" HeaderText="Industry" />
                        <asp:BoundField DataField="EmploymentDocuments" HeaderText="Documents" />
                    </Columns>
                    <EmptyDataTemplate>
                        <asp:Label ID="lblEmptyExperience" runat="server">No data available</asp:Label>
                    </EmptyDataTemplate>
                </asp:GridView>

            </div>
        </div>
    </div>

    <div class="inner">
        <header class="align-center">
            <p class="footerspan">Incase of any discrepancy, kindly contact your respective BU HR.</p>
        </header>
    </div>



</asp:Content>

