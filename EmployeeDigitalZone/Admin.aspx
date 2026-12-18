<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="EmployeeDigitalZone.Admin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .marg-top{
            margin-top:20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<%-- <div style="display: flex; justify-content: flex-end; align-items: center;"">
		
		<a href="Dashboard.aspx" class="btn " style ="background:#00827e ; color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>--%>
    <script>
        function Upload() {
            var obj=document.getElementById('<% = lnkUpload.ClientID %>');
            obj.innerHTML = '<i class="icon fa-spinner" style="text-decoration:none !important"></i> Uploading';
            obj.setAttribute("disabled", "disabled");
        }
    </script>
	

    <div class="row marg-top">
       <%-- <div class="6u 12u$(medium)">
            <h1>Admin</h1>
        </div>--%>
    </div>
    <div class="row marg-top">
        <div class="">
           <b><label style="font-size:medium">To upload insurance cards of employee, please select the files by clicking on "Choose Files" button and then click on "Upload" button.</label></b> 
            <asp:FileUpload ID="fileuploadcontrol" runat="server" AllowMultiple="true" />
        </div>
    </div>
    <div class="row marg-top">
        <div class="6u 12u$(medium)">
            <asp:LinkButton ID="lnkUpload" runat="server" CssClass="btn" style =" background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);color:white"  onclick="lnkUpload_Click" OnClientClick="return Upload()">
                <i class="icon fa-upload" style="text-decoration:none !important"></i> Upload
            </asp:LinkButton>
        </div>
    </div>
</asp:Content>
