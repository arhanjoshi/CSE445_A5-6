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
    public partial class Staff : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || (Session["Role"] as string) != "Staff")
            {
                FormsAuthentication.SignOut();
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Welcome, " + User.Identity.Name + " (Staff).";

                bltMembers.Items.Clear();
                string[] members = XmlAccountStore.GetAllMembers();
                foreach (string m in members)
                {
                    bltMembers.Items.Add(m);
                }
            }
        }
    }
}