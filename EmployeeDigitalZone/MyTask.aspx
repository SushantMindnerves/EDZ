<%@ Page Title="" Language="C#" MasterPageFile="~/Stms.Master" AutoEventWireup="true" CodeBehind="MyTask.aspx.cs" Inherits="EmployeeDigitalZone.MyTask" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            var table = $('#TaskTable').DataTable({
                "bInfo": false,
                "bLengthChange": true,
                oLanguage: {
                    sLengthMenu: "_MENU_",
                },
                "order": [],
                //"scrollY": true,
                //"scrollY": "220px"
            });
        })
    </script>

  <%-- <div style="display: flex; justify-content: space-between; align-items: center;"">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a class="breadcrumb-item active" aria-current="page">My Task </a>
			</span>
		</nav>
		<a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>

	</br>--%>
	<br/>

    <asp:UpdatePanel ID="updMain" runat="server">
        <ContentTemplate>
            <div class="panel">
                <div class="panel-heading"><strong>Pending Timesheet For Aproval</strong></div>
                <div class="panel-body">
                    <%--<div class="row">
                        <div class="col-lg-12">--%>
                            <table id="TaskTable"  class="table table-responsive table-hover" >
                           <thread>
                                <tr>
                                    <th>Sr. No</th>
                                    <th>Domain Id</th>
                                    <th>User Name</th>
                                    <th>Task Date</th>
                                    <th>Email Id</th>
                                    <th>Action</th>
                                </tr>
                           </thread>
                            <tbody>
                                <% = GetData() %>
                            </tbody>
                        </table>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
