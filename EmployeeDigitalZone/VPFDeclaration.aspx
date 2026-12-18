<%@ Page Title="VPF Declaration" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="VPFDeclaration.aspx.cs" Inherits="EmployeeDigitalZone.VPFDeclaration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">


        $(document).ready(function () {
            debugger;
            var btn2 = document.getElementById('<%=lnkSubmit.ClientID %>');
            var EmployeeGrade = '<%= Session["EmployeeGradeSession"] %>';
            console.log("Emp Grde Is", EmployeeGrade)
            if ((EmployeeGrade == "M7") || (EmployeeGrade == "S0") ||
                (EmployeeGrade == "S1") || (EmployeeGrade == "S2") ||
                (EmployeeGrade == "S3") || (EmployeeGrade == "S4") || (EmployeeGrade == "D0")) // Greater Than m7
            {
                btn2.style.display = "none";
            }
            else
            {
                btn2.style.display = "block";
            }
        });

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }

        function chkRange(id) {
            var percent = id.value;
            if (percent == '') { alert("Voluntary Rate of Contribution Declaration is Required"); id.value = 0; return false; }
            if (percent > 88) { alert("Voluntary Rate of Contribution should be between 0 and 88"); id.value = 0; return false; }
            return true;
        }

        function chkRangeSuper(Superid) {
            var Superpercent = Superid.value;
            if (Superpercent == '') { alert("Superannuation Declaration is Required"); Superid.value = 0; return false; }
            if (Superpercent > 15) { alert("Superannuation should be between 0 and 15"); Superid.value = 0; return false; }
            return true;
        }

        function validate() {
            debugger;
            var id = document.getElementById('<%=txtCurrentYearVPF.ClientID %>');
            var Superid = document.getElementById('<%=txtCurrentYearSuperannuation.ClientID %>');

            var percent = id.value;
            var Superpercent = Superid.value;
            if (percent == '') { alert("Voluntary Rate of Contribution Declaration is Required"); id.value = 0; return false; }
            //if (percent > 88 || percent <= 0 || percent == '') { alert("Voluntary Rate of Contribution should be between 1 and 88"); id.value = 0; return false; }
            if (percent > 88) { alert("Voluntary Rate of Contribution should be between 0 and 88"); id.value = 0; return false; }

            if (percent == 0) {

                if (confirm("There will be no VPF declaration for this year ")) {
                    return true;
                }
                else { return false; }
            }
            else {
                if (confirm("Are you sure you want to contribute under Voluntary Provident Fund and get the same amount deducted from your take home salary?")) {
                    return true;
                }
                else { return false; }
            }

            if (Superpercent == '') { alert("Superannuation Declaration is Required"); Superid.value = 0; return false; }
            if (Superpercent > 15) { alert("Superannuation Declaration should be between 0 and 15"); Superid.value = 0; return false; }

            if (Superpercent == 0) {

                if (confirm("There will be no Superannuation declaration for this year ")) {
                    return true;
                }
                else { return false; }
            }
            else {
                if (confirm("Are you sure you want to contribute under Superannuation Fund and get the same amount deducted from your take home salary?")) {
                    return true;
                }
                else { return false; }
            }
        }

        function ShowHideDiv(chkPassport) {
            debugger;
            // var dvPassport = document.getElementById("chkId");
            var txtsuperann = document.getElementById('<%=txtCurrentYearSuperannuation.ClientID %>');
            var Supervalue = txtsuperann.value;


            var btn1 = document.getElementById('<%=lnkSubmit.ClientID %>');


            if (chkPassport.checked == true && Supervalue != null) {
              <%-- <% lnkSubmit.Visible = true;%>--%>

                btn1.style.display = "block";        //line1
            }
            else {

                btn1.style.display = "none";
            }

            //dvPassport.style.display = chkPassport.checked ? "block" : "none";
        }



    </script>
    <%--	<div style="display: flex; justify-content: space-between; align-items: center;">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="HRDashboard.aspx" class="breadcrumb-item">HR</a>
				<a class="breadcrumb-item active" aria-current="page">VPF Declaration</a>
			</span>
		</nav>
        <a href="Dashboard.aspx" class="btn " style ="background:#00827e ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
	<br/>--%>

    <div class="inner">
        <header class="align-center">
            <p class="headerspan">I am aware that my net take home salary will be reduced equivalent to the VPF and Superannuation Benefit.</p>
            <p class="headerspan">
                I here by declare that, I am a member of Provident Fund Scheme maintained by the Regional Provident Fund Commissioner (RPFC).
 I submit the following information to enable you to increase my provident fund contribution under the Voluntary Provident Fund as per the provision under The Employees Provident Fund & Miscellaneous Provision Act 1952.
            </p>
        </header>
    </div>
    <!-- Elements -->
    <h3 id="elements"><u><b>Voluntary Provident Fund Declaration:</b></u><sup><code><a target="_blank" href="Documents/VPF FAQ -2018-2019.pdf">VPF FAQ</a></code></sup></h3>

    <div class="row 200%">
        <div class="12u 12u$(medium)">
            <div class="table-wrapper">
                <!-- Main -->
                <div id="main" class="container">
                    <div class="row uniform">
                        <div class="12u$">
                            <h4>
                                <asp:Label ID="lblPreviousYearVPF" runat="server" Style="color: #00827e" Text="Voluntary Rate Of Contribution In Percentage"></asp:Label></h4>
                            <asp:TextBox ID="txtPreviousYearVPF" runat="server" Enabled="false"></asp:TextBox>
                        </div>

                        <div class="12u$">
                            <h4>
                                <asp:Label ID="lblCurrentYearVPF" runat="server" Style="color: #00827e" Text="Voluntary Rate Of Contribution In Percentage"></asp:Label></h4>
                            <asp:TextBox ID="txtCurrentYearVPF" runat="server" onkeypress="return isNumber(event)" onblur="return chkRange(this)"></asp:TextBox>
                        </div>

                        <h3 id="elements"><u><b>Superannuation Declaration:</b></u><sup><code><a target="_blank" href="Documents/Superannuation Benefit Policy.pdf">SA FAQ</a></code></sup></h3>
                        <div class="12u$">
                            <h4>
                                <asp:Label ID="lblPreviousYearSuperannuation" runat="server" Style="color: #00827e" Text="Superannuation Rate Of Contribution In Percentage"></asp:Label></h4>
                            <asp:TextBox ID="txtPreviousYearSuperannuation" runat="server" Enabled="false"></asp:TextBox>
                        </div>

                        <div class="12u$">
                            <h4>
                                <asp:Label ID="lblCurrentYearSuperannuation" runat="server" Style="color: #00827e" Text="Superannuation Rate Of Contribution In Percentage"></asp:Label></h4>
                            <asp:TextBox ID="txtCurrentYearSuperannuation" runat="server" onkeypress="return isNumber(event)" onblur="return chkRangeSuper(this)"></asp:TextBox>
                        </div>
                        <div class="12u$">

                            <asp:CheckBox runat="server" ID="chkId" onclick="ShowHideDiv(this)" Text="My Employer Contribution Provident Fund, National Pension Scheme and Superannuation does not excced in INR 7.5 lakh PA." />

                        </div>

                        <div class="12u$">
                            <ul class="actions">
                                <li>
                                    <%-- <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="special" OnClientClick="return validate();" OnClick="btnSubmit_Click" />--%>

                                    <asp:LinkButton ID="lnkSubmit" runat="server" CssClass="button special" OnClientClick="return validate();" OnClick="lnkSubmit_Click">
                                        <i class="icon fa-paper-plane" style="text-decoration:none !important"></i> Submit
                                    </asp:LinkButton>

                                    <%--<i class="icon fa-save " style="text-decoration:none !important"></i> Submit--%>
                                </li>
                            </ul>
                        </div>
                    </div>

                </div>
            </div>
        </div>

    </div>
    <%-- changes my manish 02-04-2019--%>
    <%-- <div class="inner" >
        <header class="align-center">
            <p class="footerspan">No need to declare 'Zero (0)' as VPF Declaration, by default VPF Declaration considered as 'Zero (0)'.</p>
        </header>
    </div>--%>
</asp:Content>


