using CSE445_A5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_A5
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User != null && User.Identity.IsAuthenticated)
            {
                string role = Session["Role"] as string;
                if (role == "Staff")
                {
                    Response.Redirect("Staff.aspx");
                }
                else
                {
                    Response.Redirect("Member.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string role = XmlAccountStore.ValidateCredentials(username, password);

            if (role == null)
            {
                lblMessage.Text = "Invalid username or password.";
                return;
            }

            Session["Role"] = role;

            bool persistent = chkRemember.Checked;
            FormsAuthentication.SetAuthCookie(username, persistent);

            if (role == "Staff")
            {
                Response.Redirect("Staff.aspx");
            }
            else
            {
                Response.Redirect("Member.aspx");
            }
        }
    }
}