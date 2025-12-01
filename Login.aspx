<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="CSE445_A5.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Study Helper</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h1>Login</h1>

        <asp:Label ID="lblInfo" runat="server"
            Text="Please log in to access Member or Staff pages." /><br /><br />

        <asp:Label ID="LabelUser" runat="server" Text="Username:" />
        <asp:TextBox ID="txtUsername" runat="server" /><br />

        <asp:Label ID="LabelPwd" runat="server" Text="Password:" />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /><br />

        <asp:CheckBox ID="chkRemember" runat="server" Text="Remember me" /><br /><br />

        <asp:Button ID="btnLogin" runat="server" Text="Login"
            OnClick="btnLogin_Click" /><br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br /><br />

        <asp:HyperLink ID="lnkSignup" runat="server"
            NavigateUrl="~/SignUp.aspx">New member? Sign up here.</asp:HyperLink><br />

        <asp:HyperLink ID="lnkBackHome" runat="server"
            NavigateUrl="~/Default.aspx">Back to Home</asp:HyperLink>
    </div>
    </form>
</body>
</html>