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
    public partial class SignUp : Page
    {
        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string pw1 = txtPassword.Text;
            string pw2 = txtConfirmPassword.Text;

            if (pw1 != pw2)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            if (!CaptchaControl.ValidateCode())
            {
                lblMessage.Text = "Captcha verification failed.";
                return;
            }

            if (XmlAccountStore.AddMember(username, pw1, out string error))
            {
                Session["Role"] = "Member";
                FormsAuthentication.SetAuthCookie(username, false);
                Response.Redirect("Member.aspx");
            }
            else
            {
                lblMessage.Text = error;
            }
        }
    }
}