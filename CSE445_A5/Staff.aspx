<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Staff.aspx.cs" Inherits="CSE445_A5.Staff" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Area</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h1>Staff Page</h1>

        <asp:Label ID="lblIntro" runat="server"
            Text="This page is accessible only to authorized staff members. TA can log in using username 'TA' and password 'Cse445!'." /><br /><br />

        <asp:Label ID="lblWelcome" runat="server" /><br /><br />

        <h2>Registered Members</h2>
        <asp:BulletedList ID="bltMembers" runat="server" /><br />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx">Back to Home</asp:HyperLink><br />
        <asp:HyperLink ID="lnkLogout" runat="server"
            NavigateUrl="~/Logout.aspx">Logout</asp:HyperLink>
    </div>
    </form>
</body>
</html>