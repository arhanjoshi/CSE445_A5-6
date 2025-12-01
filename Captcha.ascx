<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Captcha.ascx.cs" Inherits="CSE445_A5.Captcha" %>
<asp:Label ID="lblPrompt" runat="server" Text="Enter the code shown:" /><br />
<asp:Label ID="lblCode" runat="server" Font-Bold="true" /><br />
<asp:TextBox ID="txtUserCode" runat="server" /><br />
<asp:Button ID="btnRefresh" runat="server" Text="Refresh Code"
    OnClick="btnRefresh_Click" /><br />
<asp:Label ID="lblError" runat="server" ForeColor="Red" />