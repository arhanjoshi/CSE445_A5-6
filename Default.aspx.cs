using CSE445_A5.ServiceReference1;
using CSE445_A5_Lib;
using System;
using System.Web;
using System.Web.UI;

namespace CSE445_A5
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int visits = 0;
                if (Application["TotalVisits"] != null)
                {
                    visits = (int)Application["TotalVisits"];
                }
                visits_label.Text = "How many people have entered our website " + visits;

                HttpCookie cookie = Request.Cookies["A5UserName"];
                if (cookie != null)
                {
                    string savedName = cookie.Value;
                    cookie_label_info.Text = "Welcome back, " + savedName + " (from cookie).";
                    name_text.Text = savedName;
                }
            }
        }

        protected void hash_click(object sender, EventArgs e)
        {
            text_hash_input.Text = "awesomeSaucexd123";
            hash_button(sender, e);
        }

        protected void hash_button(object sender, EventArgs e)
        {
            string input = text_hash_input.Text;
            string hash = Hasher.HashString(input);
            hash_result_label.Text = "Your Hash Code: " + hash;
        }

        protected void remember_me_button(object sender, EventArgs e)
        {
            string name = name_text.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                cookie_label_info.Text = "Enter a name";
                return;
            }

            HttpCookie cookie = new HttpCookie("A5UserName", name);
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);

            Session["UserName"] = name;

            cookie_label_info.Text = "Saved name '" + name + "' to cookie / session. Refresh the page to make sure it loaded!";
        }

        protected void btnTryService_Click(object sender, EventArgs e)
        {
            text_credits.Text = "4";
            txtDifficulty.Text = "1.5";
            get_hours_click(sender, e);
        }

        protected void get_hours_click(object sender, EventArgs e)
        {
            int credits;
            double difficulty;

            if (!int.TryParse(text_credits.Text, out credits))
            {
                hours_result_label.Text = "Credits are invalid";
                return;
            }

            if (!double.TryParse(txtDifficulty.Text, out difficulty))
            {
                hours_result_label.Text = "Difficulty is invalid";
                return;
            }

            try
            {
                using (StudyServiceClient client = new StudyServiceClient())
                {
                    double hours = client.GetWeeklyStudyHours(credits, difficulty);
                    hours_result_label.Text = "Science says you should study this many hours in this case: " + hours;
                }
            }
            catch (Exception error_msg)
            {
                hours_result_label.Text = "Connect the service first in connected services cse445_a5: " + error_msg.Message;
            }
        }
    }
}
