<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="EmployeeDigitalZone.AccessDenied" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .centerdiv {
          border: 2px solid #ADFFFF;
          padding: 10px;
          margin: 4rem 6rem;
        }

        .card-header{
            height: 3rem;
            border-radius: 5px;
            padding: 5px;
            margin-bottom: 10px;
        }
    </style>
    <div class="centerdiv">
        <div class="card text-white border-info">
            <div class="card-header bg-info">
                <span style="float:left;color:red;"><i class="fa fa-exclamation-triangle fa-2x"></i></span>
                <span style="margin-left:10px;"> <b>Error : Access Denied</b></span>
            </div>
            <div class="card-body text-info">
                <div class="row">
                    <div class="col-lg-12">
                        <table border="0" cellpadding="0">
                            <tbody>
                                <tr>
                                    <td valign="bottom">
                                        <span class="fa-stack fa-lg" style="margin-left:15px;">
                                            <i class="fa fa-address-card fa-stack-1x"></i>
                                            <i class="fa fa-ban fa-stack-2x text-danger"></i>
                                        </span>
                                        Current User
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        You don't have a permission to access this work flow.<br>
                                        You are currently signed in as:
                                        &nbsp;<b><asp:Label ID="lblDomainId" runat="server" ></asp:Label></b>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
