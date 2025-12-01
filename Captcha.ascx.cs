using System;
using System.Web.UI;

namespace CSE445_A5
{
    public partial class Captcha : UserControl
    {
        private const string SessionKey = "CaptchaCode";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerateCode();
            }
        }

        private void GenerateCode()
        {
            var rand = new Random();
            int code = rand.Next(10000, 99999);
            lblCode.Text = code.ToString();
            Session[SessionKey] = lblCode.Text;
            lblError.Text = string.Empty;
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GenerateCode();
        }

        public bool ValidateCode()
        {
            string expected = Session[SessionKey] as string;
            string actual = txtUserCode.Text.Trim();

            if (string.IsNullOrEmpty(expected) || expected != actual)
            {
                lblError.Text = "Captcha does not match.";
                return false;
            }

            lblError.Text = string.Empty;
            return true;
        }
    }
}