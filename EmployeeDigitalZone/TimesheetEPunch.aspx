<%@ Page Title="" Language="C#" MasterPageFile="~/Stms.Master" AutoEventWireup="true" CodeBehind="TimesheetEPunch.aspx.cs" Inherits="EmployeeDigitalZone.TimesheetEPunch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<div style="display: flex; justify-content: space-between; align-items: center;"">
		<!-- For Breadcrumb -->
		
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a class="breadcrumb-item active" aria-current="page">Timesheet EPunch</a>
			</span>
		</nav>

		<!-- For Back Button -->
		 <a href="HRDashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
        <a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
    <br />--%>
    <%--<asp:Button ID="btnEPunch" runat="server" Text="E Punch" />--%>
    <div style="display: flex; justify-content: center; align-items: center; width: 100%;">
        <label style="font-size: 2rem;">Please click the "e-Punch" button to apply for Work From Home (WFH)</label>
    </div>


    <div style="display: flex; justify-content: center; align-items: center; width: 100%;"> 
        <table style="width: 50%; margin-bottom: 5px !important;">
            <tr>
                <td style="text-align:center;">
                    <label id="lbl_Noofwfh" runat="server" style="padding-left:20px;font-size: medium;"> </label>
                </td>
            </tr>
        </table>
    </div>
    <div style="display: flex; justify-content: center; align-items: center; width: 100%;">        
     <%--   <a href="TimeSheet.aspx" class="btn btn-md btn-success" style="font-size: 1.3rem;">E Punch</a>--%>
        <asp:Button ID="btnEpunch" runat="server"  CssClass="btn btn-Timesheet-Success"
                            style="font-size: 1.3rem;color: #fff !important;" Text="E Punch"  OnClick="btnEpunch_Click" />
                     
    </div>
</asp:Content>
