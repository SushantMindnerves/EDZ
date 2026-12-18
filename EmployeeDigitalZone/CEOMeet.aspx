<%@ Page Title="" Language="C#" MasterPageFile="~/CEO.Master" AutoEventWireup="true" CodeBehind="CEOMeet.aspx.cs" Inherits="EmployeeDigitalZone.CEOMeet" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
           <style>
        #main {
            padding: 6rem 0 1rem 0 !important;
        }
        input[type="button"], button, .button {
    background-color: #085846;
    color: #ffffff !important;
}
        input[type="button"]:hover, button:hover, .button:hover {
    background-color: #085846;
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

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<%-- <div style="display: flex; justify-content: space-between; align-items: center;"">
	<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="CorporateCommunicationsDashboard.aspx" class="breadcrumb-item">Corporate Communications</a>
				<a href="CEODashboard.aspx" class="breadcrumb-item">CEO Connect</a>
				<a class="breadcrumb-item active" aria-current="page">CEO Meet</a>
			</span>
		</nav>
		
            <a href="CEODashboard.aspx">
                <img height="30" src="NewIcons/back.png" />
            </a>
		  <a href="CEODashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
        </div>
	<br/>--%>
     <div class="container" style="border: 0px solid #000000; padding: 10px !important;">
                  <div class="row">
                        <div class="col-md-12" style="text-align:center !important;">
                            <asp:Literal ID="ltlVideo" runat="server"></asp:Literal>
                            </div>
                      </div>
      <%--  <div class="row">
            <div class="col-md-12" style="text-align:center !important;padding:5px !important">
 <asp:Button ID="btnBack" runat="server" Text="Back" UseSubmitBehavior="false" CssClass="backbuttonStyle" OnClick="btnBack_Click" />
            </div>
        </div>--%>
      </div>
</asp:Content>
