<%@ Page Title="BCG Acknowledgement" Language="C#" MasterPageFile="~/EmployeeProfile.Master" AutoEventWireup="true" CodeBehind="BCGAcknowledgement.aspx.cs" Inherits="EmployeeDigitalZone.BCGAcknowledgement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function HideVisibleAcceptButton() {
            var id = document.getElementById('<%=chkAccept.ClientID %>');
            var btnId = document.getElementById('<%=btnAccept.ClientID %>');
            if (id.checked)
            { btnId.style.display = 'block'; }
            else { btnId.style.display = 'none'; }
        }
    </script>
    <div class="inner">
        <header class="align-center">
            <p>

                <b>
                    <h4><u>UNDERTAKING</u></h4>
                </b>
            </p>
            <p class="headerspan">
                I
                <u>'<asp:Label ID="lblEmpName" runat="server" CssClass="speciallabel"></asp:Label>'</u>, 
                working for gains with 
                <u>'<asp:Label ID="lblCompanyName" runat="server" CssClass="speciallabel"></asp:Label>'</u> (hereinafter “Suzlon”), 
                as
                <u>'<asp:Label ID="lblDesignation" runat="server" CssClass="speciallabel"></asp:Label>'</u>,
                Employee Code No.
                <u>'<asp:Label ID="lblEmpCode" runat="server" CssClass="speciallabel"></asp:Label>'</u>,
                to ensure a safe and comfortable working environment undertake to adhere to the following Business Conduct Guidelines.
            </p>
        </header>
    </div>

    <div class="container" id="main">
        <!-- Elements -->
        <h3 class="align-center"><code><b>Business Conduct Guidelines</b></code></h3>
        <div class="row">
            <div class="12u 12u$(medium)">

                <ul>
                    <li>All Employees are encouraged and strongly advised to make themselves aware of the <a href="http://meity.gov.in/content/information-technology-act-2000" target="_blank">Information Technology Act;</a>
                    </li>
                    <li>Employees should make themselves aware of prevailing IT SuzNiti Policies available on the Corporate Portal and adhere to it all time. Usage of IT equipment/s and service/s must comply with all IT SuzNiti Policies of Suzlon: </li>
                    <li>Employees uncertain about the application or interpretation of any legal requirements should refer the matter to their supervisor, who, if necessary, should seek appropriate legal advice.
                    </li>
                    <li>Employees shall not indulge in any fraudulent activities or seek graft from any third party to undertake any work which can directly or indirectly cause goodwill and/or monetary loss to Suzlon; 
                    </li>
                    <li>Employees are forbidden to talk about Suzlon’s as well as Suzlon’s business sensitive information / issues with anyone outside of Suzlon without due authorization;
                    </li>
                    <li>Employees shall be reminded that the use of corporate resources, including electronic communication, should never create either the impression or the reality of inappropriate use;
                    </li>
                    <li>Employees shall not send any official documents outside of Suzlon/client offices without written permission of their immediate superior either by electronic medium or otherwise;
                    </li>
                    <li>Employees shall ensure not to indulge in conduct that implies granting or withholding favours or opportunities as a basis for decisions affecting an individual, in return for that individual’s compliance;
                    </li>
                    <li>Employees shall never give or accept any bribe, kickbacks or any improper payment;
                    </li>
                    <li>Employees shall not disclose the proprietary information of Suzlon to anyone externally, unless authorized. 
                    </li>
                    <li>Employees will ensure and protect the Confidentiality, Integrity and Availability of Suzlon’s information, assets and shall at all times be responsible for safeguarding it against any loss.
                    </li>
                    <li>Employees shall be committed to maintaining the highest degree of integrity in all our dealings with potential, current and past clients, both in terms of normal commercial confidentiality, and the protection of all personal information received in the course of providing the business services concerned; Employees shall use all Suzlon’s asset/s, equipment/s or service/s, for business requirement only, subject to checks and audits by the Suzlon’s without any prior intimation.
                    </li>
                    <li>Employees shall access Suzlon systems by using their ID and passwords only. User ID and passwords are sensitive information, not to be shared with anyone. To avoid any uncertain or unauthorized access, password(s) must be changed by the user at regular intervals. Ownership of user ID and any transaction carried out using the same rests with the employee / user of the ID;
                    </li>
                    <li>Employees shall not delete/remove or transfer any Suzlon proprietary data to any other platform outside of the Suzlon’s network (personal ID, personal devices etc.) without prior authorization from the concerned head of department within Suzlon;
                    </li>
                    <li>Employees shall adhere to all copyrights requirements, with respect of any application usage, content shared and software downloaded. Any consequences for failure arising due to misuse, breach or non-adherence will be the user’s responsibility;
                    </li>
                    <li>Employees shall not have any outside interest, which conflicts with the best interest of Suzlon. Employees are expected to act solely for the benefit of Suzlon and not be influenced by any personal interest;
                    </li>
                    <li>Employees shall not use the position or the knowledge gained as a result of position for personal advantage e.g.:
                    <ol>
                        <li>Gaining a controlling interest or making a large personal investment in any small company that does substantial business with the Suzlon;</li>
                        <li>Do not engage in any part time / full time employment with any entity outside Suzlon without prior permission from the Head - Human Resource;</li>
                        <li>The general rule is ‘do not accept gifts’ – anything of value, including an item, a service hospitality, use of vacation home, air ticket etc. – from customers or vendors;</li>
                        <li>Do not use Suzlon resources in another business in which you, a friend or family member is involved;</li>
                        <li>Do not use working hours at for outside activities.</li>
                    </ol>
                    </li>
                    <li>Employees must not use Suzlon’s identification, stationery, supplies, and equipment for personal or political matters;
                    </li>
                    <li>Employees who have access to Suzlon funds in any form must follow the prescribed procedures for recording, handling, and protecting money as detailed in the Suzlon policies and procedures or other explanatory materials. Suzlon imposes strict standards to prevent fraud and dishonesty. If Employees become aware of any evidence of fraud and dishonesty, they should immediately advise their supervisor or seek appropriate legal guidance so that it can be promptly investigated further.
                    </li>
                    <li>When an Employee’s position requires spending Suzlon funds or incurring any reimbursable personal expenses, that individual must use good judgment on Suzlon’s behalf to ensure that good value is received for every expenditure. Suzlon funds and all other assets of Suzlon are purposed for Suzlon only and not for personal benefit. This includes the personal use of organizational assets, such as computers.
                    </li>
                    <li>Employees who know (or have genuine suspicions) of any breaches to this Code of Conduct, any legal violation in relation to work related issues or non-adherence to accounting policies & procedures or corporate governance ethics should report such matters promptly to their Manager/HOD or Compliance Officer;
                    </li>
                    <li>Employees shall not knowingly withhold information required to be reported as per the Suzlon’s whistle blower policy;
                    </li>
                    <li>Employee if aware shall promptly report any new facts on concerns reported earlier
                    </li>
                    <li>Employees of Suzlon should act in the best interest of the company. Accordingly, Employees should have no relationship, financial or otherwise, with any supplier that might conflict, or appear to conflict, with the Employee’s obligation to act in the best interest of Suzlon. 
                    </li>
                    <li>Employee shall always strive to be fair and objective in their advice and actions, and never be influenced in their decisions, actions or recommendations by issues of gender, race, creed, colour, age or personal disability. 
                    </li>
                    <li>Friendships outside of the course of business are inevitable and acceptable, but employees should take care that any personal relationship is not used to influence Employee’s business judgment. If an Employee is a family relation (spouse, parent, sibling, grandparent, child, grandchild, mother- or father-in-law) to an employee of any Supplier to Suzlon, or if an Employee has any other relationship with an employee of Supplier, direct or indirect, that might represent a conflict of interest, the Employee should disclose this fact to Suzlon or ensure that the Supplier also does so. 
                    </li>
                    <li>Employees shall adhere to all general notices, which maybe intimated by e-mail, general notice, announcement on Suzlon intranet, bulletin e-mail, bulletin boards and other similar postings, which shall be provided in person, email or by post at the address given by the Employees.                        
                    </li>
                    <li>Employees shall make sure that the Confidentiality, Integrity and Availability of Personal Information should be protected at all times in line with the Company’s <a href="http://explore.suzlon.com/Policy/IT%20Policy/Information%20Security%20Policy%20Ver%201%203.pdf" target="_blank">Information Security Policy</a> and <a href="http://explore.suzlon.com/Policy/Governance/Suzlon%20Privacy%20Policy%20%20V.1.0.pdf" target="_blank">Privacy Policy</a>
                    </li>
                </ul>
            </div>
        </div>
        <h3 class="align-center"><code><b>AFFIRMATION</b></code></h3>
        <div class="row">
            <div class="12u 12u$(medium)">
                <p>I have read the business conduct guidelines and shall adhere to it. Further, I have understood the full implications of not adhering to any of the clauses as mentioned in this document.</p>
                <asp:CheckBox runat="server" ID="chkAccept" Text="I accept the terms and conditions" onclick="HideVisibleAcceptButton()" />
            </div>
            <div class="12u$">
                <ul class="actions">
                    <li>
                        <asp:Button ID="btnAccept" runat="server" Text="Accept" class="special" Style="display: none;" OnClick="btnAccept_Click" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>
