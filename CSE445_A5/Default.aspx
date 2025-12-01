
<!-- Including services -->
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSE445_A5.Default" %><%@ Register Src="~/HelloUser.ascx" TagPrefix="uc" TagName="HelloUser" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
  <head runat="server">
    <title>CSE445 A5 Default Page</title>
  </head>
  <body>
    <form id="form1" runat="server">
      <div>

     <!-- header title -->

    <h1>CSE445 Assignment5: Tyler Hieu Arhan's Website</h1>

        <asp:Label ID="lblDescription" runat="server" Text="Our page shows the local components and a website that is a study helper web service." />
        <asp:Label ID="visits_label" runat="server" />
        <asp:Button ID="member_button" runat="server" Text="Member Page (for a6 later)" Enabled="false" />

          <!-- Summary Table -->
        <asp:Button ID="Summary" runat="server" Text="Staff Page (again for a6 later)" Enabled="false" />
        <h2>Summary Table: Tyler, Hieu, Arhan: 33% of work split individually</h2>
        <table border="1" cellpadding="4" style="width: 1792px">
          <tr>
            <th>Name</th>
            <th>Component</th>
            <th>Description</th>
            <th>Try It</th>
          </tr>
          <tr>
            <td>Tyler Nguyen</td>
            <td>ASPX Page</td>
            <td>Overall page / what loads up</td>
            <td>(This page you are seeing right now)</td>
          </tr>
          <tr>
            <td>Arhan Joshi</td>
            <td>DLL Library</td>
            <td>Developed the hash password tool</td>
            <td>
              <asp:Button ID="btnTryHash" runat="server" Text="Try Hash" OnClick="hash_click" />
            </td>
          </tr>
          <tr>
            <td>Hieu Than</td>
            <td>User Control</td>
            <td>Hello user . ascx files hello controls.</td>
            <td>Type your name and you will be greeted</td>
          </tr>
          <tr>
            <td>Tyler/Arhan/Hieu</td>
            <td>The WCF Service</td>
            <td>Study helper service with parameters hours and difficulty. This was a team effort.</td>
            <td>
              <asp:Button ID="btnTryService" runat="server" Text="Try Service" OnClick="btnTryService_Click" />
            </td>
          </tr>
        </table>
        <h2>Try it: Hashing DLL</h2>
        <asp:TextBox ID="text_hash_input" runat="server" Width="300px" Placeholder="Enter text to hash" />
        <asp:Button ID="btnHashNow" runat="server" Text="Hash Now" OnClick="hash_button" />
        <asp:Label ID="hash_result_label" runat="server" />
        <h2>Try it: Cookie remember name</h2>
        <asp:TextBox ID="name_text" runat="server" Width="200px" Placeholder="Enter your name for cookie" />
        <asp:Button ID="btnRememberMe" runat="server" Text="Remember Me" OnClick="remember_me_button" />
        <asp:Label ID="cookie_label_info" runat="server" />
        <h2>Try it: Study helper (how many hours to study)</h2>
        <asp:Label ID="Label1" runat="server" Text="Credits: " />
        <asp:TextBox ID="text_credits" runat="server" Width="50px" />
        <asp:Label ID="Label2" runat="server" Text=" Difficult choose for ex 1.0 to 3.0 " />
        <asp:TextBox ID="txtDifficulty" runat="server" Width="59px" />
        <asp:Button ID="btnGetHours" runat="server" Text="Get Weekly Hours" OnClick="get_hours_click" />
        <asp:Label ID="hours_result_label" runat="server" />
        <h2>Hello User Greeting Control</h2>
        <uc:HelloUser ID="HelloUserControl" runat="server" />
      </div>
    </form>
  </body>
</html>