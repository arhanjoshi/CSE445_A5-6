using System;
using System.Web.UI;
namespace CSE445_A5
{
    public partial class HelloUser : UserControl
    {
        protected void hello_click(object sender, EventArgs e)
        {
            string name = txtGuestName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                lblGreeting.Text = "Enter a name";
            }
            else
            {
                lblGreeting.Text = "Hello " + name + "!!!";
            }
        }
    }
}
