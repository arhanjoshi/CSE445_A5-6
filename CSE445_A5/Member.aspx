<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Member.aspx.cs" Inherits="CSE445_A5.Member" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Area</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h1>Member Page</h1>

        <asp:Label ID="lblIntro" runat="server"
            Text="This page is accessible only to authenticated members. Here you can view your account info and change your password." /><br /><br />

        <asp:Label ID="lblWelcome" runat="server" /><br /><br />

        <h2>Change Password</h2>
        <asp:Label ID="LabelOld" runat="server" Text="Old Password:" />
        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" /><br />

        <asp:Label ID="LabelNew" runat="server" Text="New Password:" />
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" /><br />

        <asp:Label ID="LabelNew2" runat="server" Text="Confirm New Password:" />
        <asp:TextBox ID="txtConfirmNewPassword" runat="server" TextMode="Password" /><br /><br />

        <asp:Button ID="btnChangePassword" runat="server" Text="Change Password"
            OnClick="btnChangePassword_Click" /><br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br /><br />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx">Back to Home</asp:HyperLink><br />
        <asp:HyperLink ID="lnkLogout" runat="server"
            NavigateUrl="~/Logout.aspx">Logout</asp:HyperLink>
    </div>
    </form>
</body>
</html>