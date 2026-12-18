<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CallList_CorpCom.aspx.cs" Inherits="EmployeeDigitalZone.CallList_CorpCom" %>--%>

<%@ Page Title="Raised By Me" Language="C#" MasterPageFile="~/CorpCom.Master" AutoEventWireup="true" CodeBehind="CallList_CorpCom.aspx.cs" Inherits="EmployeeDigitalZone.CallList_CorpCom" %>

<asp:Content ID="abcd" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	
			
		
<%--	<div style="display: flex; justify-content: space-between; align-items: center;">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="HelpDeskDashboard.aspx" class="breadcrumb-item">Help Desk</a>
				<a class="breadcrumb-item active" aria-current="page">Call List</a>
			</span>
		</nav>

		  <a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
    </div>
	<br/>--%>
	<div style="text-align: left !important;">
	<asp:LinkButton ID="lnkMyRequest" runat="server" Text="My Requests Report" Style="text-decoration: none;" CssClass="ClsLnkBtnLoginAs" OnClick="lnkMyRequest_Click">
                    <i class="icon fa-th-large" style="text-decoration:none !important"></i> Raised By Me
				</asp:LinkButton>

				<asp:LinkButton ID="lnkCreateNewRequest" runat="server" Text="" Style="text-decoration: none;" CssClass="ClsLnkBtnLoginAs" OnClick="lnkCreateNewRequest_Click"> 
                    <i class="icon fa-plus " style="text-decoration:none !important"></i> Create New Request
				</asp:LinkButton>
				</div>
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
    		background-color: #00827e !important;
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
                    <th>S.NO</th>
                    <th>Request#</th>
                    <th>Status</th>
                    <th>Open Date</th>
                    <%--<th>Priority</th>--%>
                    <th>Assignee Group</th>
                    <th>Assignee Contact Details</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
                <% = GetData() %>
            </tbody>`

        </table>
    </div>
</asp:Content>
