<%@ Page Title="Form-16 Request" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="Form16Request.aspx.cs" Inherits="EmployeeDigitalZone.Form16Request" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
		
   <%-- <div style="display: flex; justify-content: space-between; align-items: center;">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="#" class="breadcrumb-item">Home</a>
				
				<a class="breadcrumb-item active" aria-current="page">Form 16 Request</a>
			</span>
		</nav>
		<a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
	<br/>--%>
    <!-- Elements -->
    <h3 id="elements"><u><b>Form-16 Request:</b></u></h3>
    <div class="row 200%" id="form16Section">
        <div class="12u 12u$(medium)">
            <div class="table-wrapper">
                <!-- Main -->
                <div id="main" class="container">
                    <div class="row uniform">
                        <div class="4u 12u$">
                            <h4>
                                <asp:Label ID="lblFY" runat="server" Text="Financial Year" style="color:#00827e"></asp:Label></h4>
                            <div class="select-wrapper">
                                <asp:DropDownList ID="ddlFYear" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="12u$">
                            <ul class="actions">
                                <li>
                                    <%--<asp:Button ID="btnRequest" runat="server" Text="Click here to submit Form-16 Request" class="special" OnClick="btnRequest_Click" />--%>
                                      <asp:LinkButton ID="lnkSubmitRequest" runat="server" CssClass="button special" OnClick="lnkSubmitRequest_Click">
                                            <i class="icon fa-paper-plane " style="text-decoration:none !important" ></i> Click here to Submit Form-16 Request
                                      </asp:LinkButton>  
                                </li>
                            </ul>
                        </div>
                    </div>

                </div>
            </div>
        </div>

    </div>

    <div class="inner">
        <header class="align-center">
            <p class="footerspan">Incase of any discrepancy, kindly contact to Payroll F&A SSC department.</p>
        </header>
    </div>

</asp:Content>
