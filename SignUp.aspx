<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="SignUp.aspx.cs" Inherits="CSE445_A5.SignUp" %>
<%@ Register Src="~/Captcha.ascx" TagPrefix="uc" TagName="Captcha" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Sign Up</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h1>Member Sign Up</h1>

        <asp:Label ID="Label1" runat="server"
            Text="Please create your member account to access the Member page." /><br /><br />

        <asp:Label ID="LabelUser" runat="server" Text="Username:" />
        <asp:TextBox ID="txtUsername" runat="server" /><br />

        <asp:Label ID="LabelPwd" runat="server" Text="Password:" />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /><br />

        <asp:Label ID="LabelPwd2" runat="server" Text="Confirm Password:" />
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" /><br /><br />

        <h3>Captcha Verification</h3>
        <uc:Captcha ID="CaptchaControl" runat="server" /><br />

        <asp:Button ID="btnSignUp" runat="server" Text="Sign Up"
            OnClick="btnSignUp_Click" /><br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br /><br />

        <asp:HyperLink ID="lnkLogin" runat="server"
            NavigateUrl="~/Login.aspx">Already have an account? Login</asp:HyperLink><br />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx">Back to Home</asp:HyperLink>
    </div>
    </form>
</body>
</html>