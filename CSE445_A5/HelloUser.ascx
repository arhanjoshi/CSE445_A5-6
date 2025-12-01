<%@ Control Language="C#" AutoEventWireup="true"  CodeBehind="HelloUser.ascx.cs" Inherits="CSE445_A5.HelloUser" %>
    <asp:Label ID="lblTitle" runat="server" Text="Hello User!" Font-Bold="true" /><br />
    <asp:TextBox ID="txtGuestName" runat="server" Placeholder="Enter a name" /><br />
    <asp:Button ID="btnSayHello" runat="server" Text="Say Hello"
        OnClick="hello_click" /><br />
    <asp:Label ID="lblGreeting" runat="server" />