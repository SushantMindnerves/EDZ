

<%@ Page Title="Create New Request1" Language="C#" MasterPageFile="~/CorpCom.Master" EnableViewState="true" AutoEventWireup="true" CodeBehind="NewCall_Corp.aspx.cs" Inherits="EmployeeDigitalZone.NewCall_Corp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	
<%--	<div style="display: flex; justify-content: space-between; align-items: center;"">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="HelpDeskDashboard.aspx" class="breadcrumb-item">Help Desk</a>
				<a href="CallList.aspx" class="breadcrumb-item">Call List</a>
				<a class="breadcrumb-item active" aria-current="page">New Call</a>
			</span>
		</nav>

		  <a href="CallList.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
    </div>
	<br/>--%>

    <script type="text/javascript">

        $(document).ready(function () {
            SearchText();
        });




        function Upload() {
            var fileUpload = document.getElementById('<% = FileUploadControl.ClientID %>');
            if (typeof (fileUpload.files) != "undefined") {
                var size = parseFloat(fileUpload.files[0].size).toFixed(2);
                var Maxvalue = 1048576;
                               1048576
                if (size > Maxvalue) {
                    alert("File size should not be greater than 1 MB.");
                    return false;
                }
            }
        }

        $(function () {
            $('input[type=file]').change(function () {
                debugger;
                var fileUpload = document.getElementById('<% = FileUploadControl.ClientID %>');
                if (typeof (fileUpload.files) != "undefined" && fileUpload.files.length >= 1)
                {
                    var size = parseFloat(fileUpload.files[0].size).toFixed(2);
                    var Maxvalue = 1048576;
                    if (size > Maxvalue)
                    {
                        alert("File size should not be greater than 1 MB.");
                        return false;
                    }
                }

                //Approver
                var fileUpload_Ap = document.getElementById('<% = FileUploadApprover.ClientID %>');
                if (typeof (fileUpload_Ap.files) != "undefined" && fileUpload_Ap.files.length >= 1) {
                    var size = parseFloat(fileUpload_Ap.files[0].size).toFixed(2);
                    var Maxvalue = 1048576;
                    if (size > Maxvalue) {
                        alert("File size should not be greater than 1 MB.");
                        return false;
                    }
                }

                //Close

                
            });
        });

       

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            else
                return true;
        }

        function SearchText() {
            var elementData = document.getElementById('<% = txtEmpCode.ClientID%>');
            $(elementData).autocomplete({
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "NewCall.aspx/GetEmployeeName",
                        data: "{'EmpCode':'" + elementData.value + "'}",
                        dataType: "json",
                        success: function (data) {
                            if (data.d.length > 0) {
                                response($.map(data.d, function (item) {

                                    return {
                                        label: item.split('-')[0],
                                        val: item.split('-')[1]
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
                }
            });
        }

    </script>

    <style>
        .\34 u, .\34 u\24 {
            width: 30.3333333333% !important;
            clear: none;
            margin-left: 0;
            float: left !important;
        }

        label {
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
        }

        table {
            margin: 0 0 0 0 !important;
            width: 100%;
        }

        .ddlPading {
            padding-left: 7px !important;
            padding-right: 0px !important;
            max-width: 285px !important;
            /*width: 285px !important;*/
        }


        #lnkCreateNewRequest {
            color: #ffffff !important;
            cursor: pointer;
            background-color: #00827e !important;
           
        }


        /*.centered-modal.in {
            display: flex !important;
        }
			l
        .centered-modal .modal-dialog {
            margin: auto;
        }*/

        /*input[type="text"], input[type="password"], input[type="email"], select, textarea {
            border-color: #9E9E9E !important;
        }*/

table tbody tr:nth-child(2n + 1) {
        background-color:none!important;
}

table tbody tr:nth-child(2n + 1) {
    background-color:none!important;
}
table tbody tr {
    border-color:none!important;
}
table tbody tr {
    border: none!important;
}

textarea {
  resize: none;
}

#header {
    z-index: 100;
}
    </style>

    <!-- -->
    <div class="container">
        <!-- Modal -->
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                       <button type="button" class="close" style="height:10px !important" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Request Area</h4>
                    </div>
                    <div class="modal-body">
                        <asp:TreeView ID="tvCategory" runat="server" ImageSet="XPFileExplorer" NodeIndent="15" ExpandDepth="0" CssClass="tvCategory" OnSelectedNodeChanged="tvCategory_SelectedNodeChanged">
                            <HoverNodeStyle Font-Underline="True" ForeColor="#6666AA" />
                            <NodeStyle Font-Names="Tahoma" Font-Size="8pt" ForeColor="Black" HorizontalPadding="2px"
                                NodeSpacing="0px" VerticalPadding="2px"></NodeStyle>
                            <ParentNodeStyle Font-Bold="False" />
                            <SelectedNodeStyle BackColor="#B5B5B5" Font-Underline="False" HorizontalPadding="0px"
                                VerticalPadding="0px" />
                        </asp:TreeView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- -->

    <div class="panel panel-default" style="padding: 10px;">
        <div id="Tabs" role="tabpanel">
            <!-- Nav tabs -->
            <ul class="nav nav-tabs" role="tablist">
                <li class="active">
                      <a href="#RequestDetails" aria-controls="RequestDetails" role="tab" data-toggle="tab">
                        <i class="icon fa-info-circle" style="text-decoration: none !important"></i>&nbsp
                        Request Details
                    </a>
                </li>
                <li id="liActivityLogId" runat="server">
                   
                     <a href="#ActivityLog" aria-controls="ActivityLog" role="tab" data-toggle="tab">
                        <i class="icon fa-history" style="text-decoration: none !important"></i>&nbsp
                        Activity Log
                    </a>
                </li>
            </ul>
            <!-- Tab panes -->
            <div class="tab-content" style="padding-top: 20px">
                <div role="tabpanel" class="tab-pane active" id="RequestDetails">
                    <div class="inner">
                        <div class="box">
                            <div class="row uniform">
                                <asp:HiddenField ID="hfOpMode" Value="" runat="server" />

                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-user"></i>&nbsp Request For/On Behalf Of:</label>
                                    <asp:TextBox ID="txtEmpCode" runat="server" placeholder="Emp Code/Emp Name/Emp Domain Id/Emp Email"></asp:TextBox>
                                    <asp:HiddenField ID="hdfAffectedEndUser" runat="server" Value="" />
                                </div>

                                <div class="4u 12u$(small)" style="display:none">
                                    <label for="priority-low"><i class="fa fa-area-chart"></i>&nbsp Request Area:</label>
                                    <asp:TextBox ID="txtRequestArea" runat="server" placeholder="Request Area" Enabled="false"></asp:TextBox>
                                    <asp:HiddenField ID="hdfRequestArea" runat="server" Value="" />
                                    <a id="btnShowTreeView" class="special icon fa-search" style="cursor: pointer;" data-toggle="modal" data-target="#myModal" runat="server" onclick="javascript:return false;"></a>
                                </div>

                                 <div class="3u 12u$(small)">
                                <label for="priority-low"><i class="fa fa-info-circle"></i>&nbsp Category:</label>
                                <div class="select-wrapper">
                                     <asp:DropDownList runat="server" ID="ddlCat" Enabled="true"  AutoPostBack="true" OnSelectedIndexChanged="ddlCat_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                                     <div class="2u 12u$(small)">
                                        <label for="priority-low"><i class="fa fa-info-circle"></i>&nbsp Sub Category:</label>
                                        <div class="select-wrapper">
                                             <asp:DropDownList runat="server" ID="ddlSubCat" AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                                </asp:DropDownList>
                                        </div>
                                    </div>



                                 <div class="3u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-user"></i>&nbsp Assignee:</label>
                                    <%-- <asp:TextBox ID="txtAssignee" runat="server" placeholder="Assignee Name" Enabled="false"></asp:TextBox>--%>
                                    <asp:DropDownList runat="server" ID="ddlAssignee" OnSelectedIndexChanged="ddlAssignee_SelectedIndexChanged" AutoPostBack="true" CssClass="ddlPading">
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="hdfAssignee" runat="server" Value="" />
                                    <asp:HiddenField ID="hdfAssigneeEmailId" runat="server" Value="" />
                                </div>

                            </div>

                            <div class="row uniform">
                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-group"></i>&nbsp Assignee Group:</label>
                                    <asp:TextBox ID="txtAssigneeGroup" runat="server" placeholder="Assignee Group" Enabled="false"></asp:TextBox>
                                </div>

                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-phone"></i>&nbsp Assignee Contact No:</label>
                                    <asp:TextBox ID="txtAssigneePhone" runat="server" placeholder="Assignee Phone" Enabled="false"></asp:TextBox>
                                </div>

                                   <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-times-circle-o"></i>&nbsp Expected Closing Time:</label>
                                    <asp:TextBox ID="txtExpectedClosingTime" runat="server" placeholder="Expected Closing Time" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row uniform">
                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-user"></i>&nbsp Requester:</label>
                                    <asp:TextBox ID="txtReportedEndUser" runat="server" placeholder="Rquester" Enabled="false"></asp:TextBox>
                                    <asp:HiddenField ID="hdfReportedEndUser" runat="server" Value="" />
                                    <asp:HiddenField ID="hdfReportedEndUserEmailId" Value="" runat="server" />
                                </div>


                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-phone"></i>&nbsp Requester Contact No:</label>
                                    <asp:TextBox ID="txtRequesterContactNo" runat="server" placeholder="Requester Contact No." onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </div>

                                <%--<div class="2u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-info-circle"></i>&nbsp Status:</label>
                                    <div class="select-wrapper">
                                        <asp:DropDownList runat="server" ID="ddlStatus" Enabled="false" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div> 
                                </div>--%>

                                 <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-building-o"></i>&nbsp Requester Department:</label>
                                    <asp:TextBox ID="txtRequesterDeptName" runat="server" placeholder="Requester Dept. Name" Enabled="false"></asp:TextBox>
                                </div>

                            </div>

                             <div class="row uniform">

                                  <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-map-marker"></i>&nbsp Requester Location:</label>
                                    <asp:TextBox ID="txtRequesterLocation" runat="server" placeholder="Requester Location"></asp:TextBox>
                                </div>

                                 <div class="2u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-info-circle"></i>&nbsp Status:</label>
                                    <div class="select-wrapper">
                                        <asp:DropDownList runat="server" ID="ddlStatus" Enabled="false" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="row uniform" style="display:none">
                                <div class="1.5u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-info-circle"></i>&nbsp  Change In Application:</label>
                                </div>
                                <div class="2u 12u$(small)">
                                    <asp:CheckBox runat="server" ID="chkChangeApp"/>
                                </div>
                            </div>

                            <div class="row uniform">
                                <div class="4u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Attachment:</label><br />
                                    <asp:FileUpload ID="FileUploadControl" AllowMultiple="true"  runat="server"/>
                                    <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="FileUploadControl" ForeColor="Red" ErrorMessage="File size should not be greater than 1 MB." 
                                        OnServerValidate="CustomValidator1_ServerValidate">
                                    </asp:CustomValidator>
                                    <asp:LinkButton ID="lnkbtnDownloadFile" Visible="false" Text="" runat="server"></asp:LinkButton>
                                    <asp:GridView ID="gvAttachments" ShowHeader="false"
                                        runat="server" Visible="false"
                                        AutoGenerateColumns="False"
                                        EmptyDataText="No files uploaded"
                                        EnableModelValidation="True"
                                        GridLines="Both"
                                        CssClass="CommentGrid">
                                        <AlternatingRowStyle BackColor="White" ForeColor="Black" />
                                        <Columns>
                                            <asp:BoundField DataField="Text" HeaderText="File Name" />
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("Value") %>' runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="5u 12u$(small)">
                            <label for="priority-low"><i class="fa fa-file-archive-o"></i>&nbsp Approval Attachment:   </label><br />
                            <asp:FileUpload ID="FileUploadApprover" AllowMultiple="true"  runat="server"/>
                                  <span style="font-weight:bold; color:red"> * Note :</span>  <span style="color:red">  Attach the approval mail from your Supervisor / HOD for this request </span>
                            <asp:CustomValidator ID="CustomValidator2" runat="server" ControlToValidate="FileUploadApprover" ForeColor="Red" ErrorMessage="File size should not be greater than 1 MB." 
                                OnServerValidate="CustomValidator1_ServerValidate">
                            </asp:CustomValidator>
                            <asp:LinkButton ID="LinkButton1" Visible="false" Text="" runat="server"></asp:LinkButton>
                            <asp:GridView ID="gvAttachments_Approver" ShowHeader="false"
                                runat="server" Visible="false"
                                AutoGenerateColumns="False"
                                EmptyDataText="No files uploaded"
                                EnableModelValidation="True"
                                GridLines="Both"
                                CssClass="CommentGrid">
                                <AlternatingRowStyle BackColor="White" ForeColor="Black" />
                                <Columns>
                                    <asp:BoundField DataField="Text" HeaderText="File Name" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("Value") %>' runat="server" OnClick="DownloadFile"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                            </div>
                           

                            <div class="row uniform">
                                <div class="7u 12u$(small)">
                                    <label for="priority-low"><i class="fa fa-info"></i>&nbsp Description:</label>
                                    <asp:TextBox ID="txtDescription" runat="server" placeholder="Enter Description" TextMode="MultiLine" Rows="2"></asp:TextBox>
                                </div>
                            </div>


                            <div class="row uniform">
                                <div class="7u 12u$(small)" id="divAssigneeRemarks" runat="server">
                                    <label for="priority-low"><i class="fa fa-info"></i>&nbsp Assignee Remarks:</label>
                                    <asp:TextBox ID="txtAssigneeRemarks" runat="server" placeholder="Enter Remarks" TextMode="MultiLine" Rows="2" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <blockquote style="color:#074839;font-family: Calibri;font-weight: 300;font-size: 1rem;line-height: 1.65;
                                                display: block;font-size: 0.9rem;font-weight: 700;margin: 0 0 1rem 0;font-style:inherit !important;max-width: 900px;" id="CrpoComuId" runat="server" visible="false" >
                                Note: While indenting any new Corporate Communication project request, please ensure that you have the necessary approvals 
                                      from your HOD for the project. Also, mention the overall approved budget for the requested project.
                            </blockquote>

                            <div class="row uniform">
                                <ul class="actions">
                                    <li runat="server" id="libtnSubmit">

                                        <asp:LinkButton ID="lnkSubmit" runat="server" CssClass="button special" OnClick="lnkSubmit_Click" OnClientClick="return Upload()" >
                        <i class="icon fa-paper-plane " style="text-decoration:none !important"></i> Submit
                                        </asp:LinkButton>

                                    </li>
                                    <li runat="server" id="libtnReset">
                                        <asp:LinkButton ID="lnkReset" runat="server" CssClass="button special" OnClick="lnkReset_Click">
                        <i class="icon fa-recycle " style="text-decoration:none !important"></i> Reset
                                        </asp:LinkButton>

                                    </li>
                                    <%--<li>
                                        <asp:LinkButton ID="lnkCancel" runat="server" CssClass="button special" OnClick="lnkCancel_Click">
                                                <i class="icon fa-arrow-left " style="text-decoration:none !important"></i> Back
                                        </asp:LinkButton>
                                    </li>--%>
                                </ul>
                            </div>

                        </div>
                    </div>
                </div>
                <div role="tabpanel" class="tab-pane" id="ActivityLog">
                    <div class="container-fluid">
                        <table id="jqTable" class="table table-responsive table-hover">
                            <thead>
                                <tr>
                                    <th>S.NO</th>
                                    <th>Request#</th>
                                    <th>Action</th>
                                    <th>Action Taken By</th>
                                    <th>Action Taken On</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <% = GetActivityLog() %>
                            </tbody>

                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>


</asp:Content>

