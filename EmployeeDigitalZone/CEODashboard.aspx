<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="CEODashboard.aspx.cs" Inherits="EmployeeDigitalZone.CEODashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /*#main {
			padding: 6rem 0 1rem 0 !important;
		}*/

        body {
            background: #ffff;
        }

        .myimage {
            float: left;
            width: 90%;
            height: 100%;
            object-fit: cover;
        }

        .row {
            margin-left: 0px !important;
            margin-right: 0px !important;
        }

        .myimageturbine {
            float: left;
            width: 90%;
            height: 100%;
            object-fit: cover;
        }

        .firstrow {
            font-size: 16px !important;
            text-align: justify;
            font-weight: 500;
        }

        .imagediv1 {
            text-align: center !important;
            padding-top: 5px !important;
        }

        #footerimage {
            background: url('./images/footerimage.jpg')repeat center center fixed;
        }
    </style>

    <script src="Scripts/jquery-1.10.2.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#main").removeClass("container");
        });

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <%--<div style="display: flex; justify-content: space-between; align-items: center;">
		<nav aria-label="breadcrumb">
			<span class="breadcrumb">
				<a href="Dashboard.aspx" class="breadcrumb-item">Home</a>
				<a href="CorporateCommunicationsDashboard.aspx" class="breadcrumb-item">Corporate Communications</a>
				<a class="breadcrumb-item active" aria-current="page">CEO Connect</a>
			</span>
		</nav>
		<a href="CorporateCommunicationsDashboard.aspx">
			<img height="30" src="NewIcons/back.png" />
		</a>
		 <a href="Dashboard.aspx" class="btn " style ="background:linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%); ;color:white" ><i class="fa fa-arrow-left"></i> Back</a>
	</div>
	<br />--%>
    <div style="border: 0px solid red;">
        <div class="row">
            <div class="col-md-12">
                
                <div class="col-md-3">
                    <div class="row imagediv1">
                        <img src="All_EDZ_Images/CEO/JPC-320X530.jpg" title="JPC" class="myimage" />
                    </div>                   
                     <div class="row imagediv1"  style="background:linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);width:120%;margin-top: -1px;margin-left: -80px !important;">
                         <img height:10; />
                    </div>
                    
                </div>

                <div class="col-md-7 firstrow" style="padding-top: 1% !important">
                    My team,<br />
                    <br />
                    I would like to welcome you to CEO Connect. As you are aware, this is an initiative I had started way back in 2016. I am a great believer in direct access and dialogue. This excellent program is deeply embedded in Suzlon culture, and I plan to utilize this platform to its fullest potential. I strongly believe in direct communication at all levels of our organization, especially between the CEO and our team. My aim is to create a culture of openness and transparency to foster even greater cohesion within our team.
					<br />
                    The platform is now extended beyond just the questions page to a more comprehensive CEO Connect web platform, which is also accessible outside of the Suzlon network via the internet. Any messages or queries you send via this portal will come directly to me, and no one else can access them. You have the option to remain anonymous or reveal your identity, and all messages are welcome.
					<br />
                    Your feedback could be suggestions or recommendations for improving our performance, or it could be about any issues in your respective work environments or personal challenges where you require my intervention. I will read all emails and take appropriate action. You will receive a direct response from me for all messages except for anonymous ones, to which I would not know where to reply. If, for any reason, a suggestion cannot be implemented, I will let you know.
					<br />
                    In addition to this feature, I plan to upload pictures and videos that could be my messages to you or inspirations that I would like to share. I look forward to hearing from you and receiving your feedback on this initiative.
					<br />
                    <br />

                    Sincerely  
                     <br />
                    <b>JPC</b>
                </div>

                <div class="col-md-2">
                    <div class="imagediv1" style="margin: 5px;">
                        <img src="images/ceoconnectlogo.jpg" class="myimage" />
                    </div>
                    <div class="imagediv1" style="margin-top: 25px !important; margin-bottom: 5px !important;">
                        &nbsp;
                    </div>
                    <%--    <div class="imagediv1">
                        <asp:ImageButton ID="imgbuttonceovideo" runat="server" ImageUrl="~/images/Connect-Home page-meet-CEO-btn.jpg" OnClick="imgbuttonceovideo_Click" />
                    </div>--%>
                    <div class="imagediv1">
                        <asp:ImageButton ID="btnquetionandsugg" Height="200px" runat="server" ImageUrl="~/All_EDZ_Images/CEO/CEO-connect-Interanet-April-2023.png" OnClick="btnquetionandsugg_Click" />
                    </div>
                </div>
            </div>

            <%-- <div class="col-md-12" style="padding-left: 44px; padding-right: 40px;">
                <div class="col-md-12" id="footerimage" style="padding: 9px; background: linear-gradient(286deg, rgba(8,132,184,1) 8%, rgba(21,142,163,1) 51%);">
                    <span style="color: #ffffff;">About Ashwani: He joined The Suzlon Group as CEO in October 2020. Acclaimed for his commercial acumen, transformational leadership, and contract management skills.
                        <br />
                        Ashwani Kumar brings over three decades of experience across leading India Infrastructure and Power companies to Suzlon.</span>
                </div>
            </div>--%>
        </div>

    </div>
</asp:Content>
