<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Stms.Master" CodeBehind="TimeSheet.aspx.cs" Inherits="EmployeeDigitalZone.TimeSheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

   <%--   <div style="display: flex; justify-content: space-between; align-items: center;"">
		<!-- For Breadcrumb -->
		
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
                <a href="Dashboard.aspx" class="breadcrumb-item">Timesheet EPunch</a>
				<a  class="breadcrumb-item active" aria-current="page">Timesheet</a>
			</span>
		</nav>

		<!-- For Back Button -->
		 <a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
    <br />--%>
    <script>
        $(document).ready(function () {
            $('.timepicker').datetimepicker({
                format: 'LT'
            });

            
        });

        function ValidateRemark() {
            if ($('#<%=txtRemark.ClientID%>').val() == '') {
                alert("Remark is required");
                return false;
            }
            return true;
        }

        function ValidateReSubmit() {
            debugger;
            var isValid = true;
            var rcount = 0;
            for (index = 0; index < grdTitle_txt.length; index++) {
                var objTitle = document.getElementById(grdTitle_txt[index]);
                var objActivity = document.getElementById(grdActivity_Txt[index]);
                var objDesc = document.getElementById(grdDescription_Txt[index]);
                var objInTime = document.getElementById(grdStartTime_Txt[index]);
                var objOutTime = document.getElementById(grdEndTime_Txt[index]);
                if (!(objTitle.value == "" || objActivity.value == "" || objDesc.value == "" || objInTime.value == "" || objOutTime.value === "")) {
                    rcount++;
                }
            }

            if (rcount < 5) {
                alert("At least 5 record with all fields are required!!!");
                return false;
            }
            if ($('#<%=txtInititorRemark.ClientID%>').val() == '') {
                alert("Re Submission Remark is required");
                return false;
            }
            return true;
        }

        function SubmitValidate() {
            var TworkMin = 0;
            var isValid = true;
            var rcount = 0;
            for (index = 0; index < grdTitle_txt.length; index++) {
                var objTitle = document.getElementById(grdTitle_txt[index]);
                var objActivity = document.getElementById(grdActivity_Txt[index]);
                var objDesc = document.getElementById(grdDescription_Txt[index]);
                var objInTime = document.getElementById(grdStartTime_Txt[index]);
                var objOutTime = document.getElementById(grdEndTime_Txt[index]);
                if(!(objTitle.value=="" || objActivity.value=="" || objDesc.value=="" || objInTime.value =="" ||objOutTime.value==="")){
                    rcount++;
                    var startTime = moment(objInTime.value, "hh:mm a");
                    var endTime = moment(objOutTime.value, "hh:mm:ss a");
                    var duration = moment.duration(endTime.diff(startTime));
                    TworkMin += parseInt(duration.asMinutes());
                }
            }

            if (rcount < 5) {
                alert("At least 5 record with all fields are required!!!");
                return false;
            }

            <%--var inTime = document.getElementById('<%= inTime.ClientID%>');
            var today = new Date();--%>
            //// start time and end time
            //var startTime = moment(inTime.innerText, "hh:mm a");
            //var endTime = moment(today, "hh:mm:ss a");
            //var duration = moment.duration(endTime.diff(startTime));
            var hours = parseInt(TworkMin / 60);
            var minutes = TworkMin % 60;
            if (TworkMin < 510) {
                var r = confirm("Total hours you have worked " + hours + ":" + minutes + "\n Are you sure to submit the timesheet?");
                isValid = r;
            }

            return isValid;
        }
    </script>

        <asp:UpdatePanel ID="updMain" runat="server">
            <ContentTemplate>
                <div class="panel">
                <div class="panel-heading"><strong>Timesheet Management System</strong>
                    <a id="lnkMyInstance" runat="server" href="MyInstance.aspx" style="float:right;color:#fff;font-size:11pt;">
                        My Previous Timesheet
                    </a>
                </div>
                <div class="panel-body">
                    <div class="row">
                        <div class="col-lg-1">
                            <div class="form-group">
                                <label style="font-size:12pt"> Date</label>
                            </div>
                        </div>
                        <div class="col-lg-2">
                            <div class="form-group">
                                <div class="input-group">
                                    <asp:TextBox ID="txtTaskDate" runat="server" CssClass="form-control taskTimePicker" ReadOnly></asp:TextBox>
                                    <asp:HiddenField ID="hndTaskId" runat="server"/>
                                    <label class="input-group-addon" for="txtTaskDate">
                                        <span class="fa fa-calendar"></span>
                                    </label>
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3" id="UsrDomain" runat="server" visible="false">
                            <div class="form-group" style="display:inline-flex">
                                <label style="font-size:12pt">Domain Id</label>
                                <label id="lblDomainId" runat="server" style="padding-left:40px;font-size:large;"></label>
                            </div>
                        </div>
                        <div class="col-lg-3">
                            <div class="form-group" style="display:inline-flex">
                                <label style="font-size:12pt"> In Time</label>
                                <label id="inTime" runat="server" style="padding-left:40px;font-size:large"> </label>
                            </div>
                        </div>
                        <div class="col-lg-3" id="outTimeDiv" runat="server" visible="false" >
                            <div class="form-group" style="display:inline-flex">
                                <label style="font-size:12pt"> Out Time</label>
                                 <label id="outTime" runat="server" style="padding-left:40px;font-size:large"></label>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-lg-11" id="ValidCommets" runat="server" align="right">
                            <table>
                                <tr style="font-size:16px"><span style="color:red;"> You've already availed the 3 WFH limit for this month.</tr>
                            </table>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-lg-12">
                            <table>
                                <tr style="font-size:16px">
                                    <td width="22%" align="left"><b><span style="color:blue;">WFH is limited to three times per month</span></b></td>                                    
                                    <td width="14%" align="right"><b>No. of WFH availed : </b></td>
                                    <td width="16%" ><label id="lbl_Noofwfh" runat="server" style="padding-left:20px;font-size: medium;"> </label>                                  
                                    </td>
                                    
                                    <%--<td>Action</td>--%>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-lg-12">
                            <table>
                                <tr align="center">
                                    <td width="8%">Title</td>
                                    <td width="8%">Activity Type</td>
                                    <td width="14%">Description</td>
                                    <td width="10%">Start Time</td>
                                    <td width="10%">End Time</td>
                                    <%--<td>Action</td>--%>
                                </tr>
                            </table>
                        </div>

                        <div class="col-lg-12">
                            <asp:GridView ID="grdTimeRecSystem" name="grdTimeRecSystemName" class="OuterTbl" PageSize="20" Width="100%" runat="server" AutoGenerateColumns="false" ShowHeader="false" EnableViewState="false" OnPreRender="grdTimeRecSystem_PreRender">
                            <Columns>
                                <%--<asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTitle1" Text='<%# Eval("Title") %>' runat="server"></asp:TextBox>
                                        <asp:HiddenField ID="hndTstId" runat="server" Value='<%# Bind("Id") %>'/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtActivityType" Text='<%# Eval("ActivityType") %>' CssClass="inputText" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtDescriptions" Text='<%# Eval("Descriptions") %>' TextMode="multiline" Rows="2"
                                                            runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtStartTime" Text='<%# Eval("StartTime") %>' CssClass="timepicker"
                                                    runat="server"></asp:TextBox>
                                            <label class="input-group-addon">
                                                <span class="fa fa-clock-o"></span>
                                            </label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtEndTime" Text='<%# Eval("EndTime") %>' CssClass="timepicker"
                                                    runat="server"></asp:TextBox>
                                            <label class="input-group-addon">
                                                <span class="fa fa-clock-o"></span>
                                            </label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField ShowHeader="false">
                                    <HeaderTemplate>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table class="InnerTbl">
                                            <tr>
                                                <td width="8%">
                                                    <asp:TextBox ID="txtTitle1" Text='<%# Eval("Title") %>' runat="server"></asp:TextBox>
                                                    <asp:HiddenField ID="hndTstId" runat="server" Value='<%# Bind("Id") %>'/>
                                                </td>
                                                <td width="8%">
                                                    <asp:TextBox ID="txtActivityType" Text='<%# Eval("ActivityType") %>' CssClass="inputText" runat="server"></asp:TextBox>
                                                </td>
                                                <td width="14%">
                                                    <asp:TextBox ID="txtDescriptions" Text='<%# Eval("Descriptions") %>' TextMode="multiline" Rows="2"
                                                            runat="server"></asp:TextBox>
                                                </td>
                                                <td width="10%">
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtStartTime" Text='<%# Eval("StartTime") %>' CssClass="timepicker"
                                                                runat="server"></asp:TextBox>
                                                        <label class="input-group-addon">
                                                            <span class="fa fa-clock-o"></span>
                                                        </label>
                                                    </div>
                                                </td>
                                                <td width="10%">
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtEndTime" Text='<%# Eval("EndTime") %>' CssClass="timepicker"
                                                                runat="server"></asp:TextBox>
                                                        <label class="input-group-addon">
                                                            <span class="fa fa-clock-o"></span>
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        </div>
                        <div class="col-lg-6" style="margin-top:10px;" id="divRemark" runat="server" visible="false">
                            <div class="form-group">
                                <label>Approval Remark <span style="color:red;">*</span></label>
                                <asp:TextBox ID="txtRemark" runat="server" TextMode="multiline" Rows="3"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-lg-6" style="margin-top:10px;" id="divAmendment" runat="server" visible="false">
                            <div class="form-group">
                                <label>Re-Submission Remark <span style="color:red;">*</span></label>
                                <asp:TextBox ID="txtInititorRemark" runat="server" TextMode="multiline" Rows="3"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <asp:Button ID="btnSubmitt" runat="server" UseSubmitBehavior="true" CssClass="btn bg-lightgreen" style="float:right;margin:10px;"
                            Text="Submit" OnClientClick="return SubmitValidate();" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnAdd" runat="server" UseSubmitBehavior="false" CssClass="btn" style="float:right;margin:10px;"
                                Text="Save" OnClientClick="this.disabled='true';this.value = 'Saving...';" OnClick="btnSave_Click" />
                        <asp:Button ID="btnApprove" runat="server" UseSubmitBehavior="true" CssClass="btn btn-Timesheet-Success" Visible="false" Style="color: #fff !important;"
                                Text="Approve" OnClientClick="return ValidateRemark()" OnClick="btnApprover_Click" />
                        <asp:Button ID="btnAmendment" runat="server" UseSubmitBehavior="true" CssClass="btn btn-Timesheet-Warning" visible="false" 
                            Text="Need Amendment" OnClientClick="return ValidateRemark();" OnClick="btnAmendment_Click" />
                        <asp:Button ID="btnResubmit" runat="server" UseSubmitBehavior="true" CssClass="btn btn-Timesheet-Success" visible="false" Style="color: #fff !important;"
                            Text="Re-Submit" OnClientClick="return ValidateReSubmit();" OnClick="btnResubmit_Click" />
                        <asp:LinkButton href="MyInstance.aspx" class="lnk-cancel" ID="lnkCancel" runat="server" Visible="false">Cancel</asp:LinkButton>
                    </div>
                </div>
            </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    



</asp:Content>
