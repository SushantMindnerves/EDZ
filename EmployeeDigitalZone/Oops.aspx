<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Oops.aspx.cs" Inherits="EmployeeDigitalZone.Oops" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>.:: Letter of Credit ::.</title>
    <meta http-equiv="x-ua-compatible" content="IE=8">
    <script src="Scripts/jquery-1.9.0.js" type="text/javascript"></script>
    <script src="Scripts/jquery-ui.js" type="text/javascript"></script>
    <script src="Scripts/jquery.corner.js" type="text/javascript"></script>

    <style type="text/css">
        .BodySection{font-size:15px; font-family:Calibri;}
       /* #navigation
        {
            height: 4em;
            margin: 0;
            padding: 0 1em;
            list-style: none;
            border-bottom: 2px solid #0270BF;
            font-size:80%;
        }
        #navigation li
        {
            height: 100%;
            float: left;
            margin-right: 0.5em;
            
        }
        #navigation a
        {
            float: left;
            height: 2em;
            padding: 0 1em;
            background: #0270BF;
            color: #fff;
            line-height: 2;
            text-transform: uppercase;
            font-weight: bold;
            text-decoration: none;
            margin: 2em 0 0 0;
           
            position: relative;
             
        }
        #navigation a:hover
        {
            background: gold;
            color:Black;
            
        }
        */
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <table style="border: 0; width: 100%" cellpadding="0" cellspacing="0">
        <tr>
            <td style="width: 5%; border-width: 0px">
            </td>
            <td style="width: 90%; border-width: 0px">
                <table style="border: 0px solid black; width: 100%" cellpadding="0" cellspacing="0">
                    <tr style="height: 70px; border: 1px solid black;">
                        <td>
                            <img src="Images/SuzlonLogo.png" style="float: left" alt="" />
                        </td>
                        <td style="float: right">
                            <div style="margin-top: 10px">
                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                <br />
                                <!-- CssClass="ui-state-default ui-corner-top ui-tabs-active ui-state-inactive"/>-->
                            </div>
                        </td>
                        <td>
                            <img src="Images/Logo.jpg" style="float: right" alt="" />
                        </td>
                    </tr>
                 <%--   <tr style="height: 30px; border: 1px solid black;">
                        <td colspan="3">
                            <!-- Bounce Menu -->
                               <ul id="ctl00_navigation" runat="server">
                                    <li><a href="Home.aspx" id="lnkHome" runat="server">
                                        Home</a></li>
                            </ul>
                            <!-- end of bounce -->
                        </td>
                    </tr>--%>
                    <tr>
                        <td colspan="3">
                            <div class="BodySection">
                                <div class="content" style="margin-top:20px">
                                    <h3>
                                        Sorry, an error has occurred...</h3>
                                    <p>
                                        Unfortunately an error has occurred during the processing of your page request.
                                        Please be assured we log and review all errors, even if you do not report this error
                                        we will endeavor to correct it.
                                    </p>
                                </div>
                                <div>
                                <p>You can ignore this message this is for Admin:<i>
                                        <asp:Label ID="lblErr" runat="server" Visible="true" /></i></p>
                                        <p>
                                            <asp:Button ID="btnLogin" runat="server" Text="Click here to go on Login" 
                                                onclick="btnLogin_Click" /></p>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
            <td style="width: 5%; border-width: 0px">
            </td>
        </tr>
    </table>
    </form>
</html>
