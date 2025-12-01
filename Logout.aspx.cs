using System;
using System.Web.Security;
using System.Web.UI;

namespace CSE445_A5
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            lblMessage.Text = "You have been logged out. Redirecting to home...";
            Response.AddHeader("REFRESH", "2;URL=Default.aspx");
        }
    }
}