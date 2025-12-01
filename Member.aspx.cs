using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using CSE445_A5.Models;

namespace CSE445_A5
{
    public partial class Member : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || (Session["Role"] as string) != "Member")
            {
                if (User.Identity.IsAuthenticated && (Session["Role"] as string) == "Staff")
                {
                    Response.Redirect("Staff.aspx");
                }
                else
                {
                    FormsAuthentication.SignOut();
                    Response.Redirect("Login.aspx");
                }
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Welcome, " + User.Identity.Name + " (Member).";
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string username = User.Identity.Name;
            string oldPw = txtOldPassword.Text;
            string newPw1 = txtNewPassword.Text;
            string newPw2 = txtConfirmNewPassword.Text;

            if (newPw1 != newPw2)
            {
                lblMessage.Text = "New passwords do not match.";
                return;
            }

            if (XmlAccountStore.ChangeMemberPassword(username, oldPw, newPw1, out string error))
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Password changed successfully.";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = error;
            }
        }
    }
}