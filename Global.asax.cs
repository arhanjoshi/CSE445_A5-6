using System;
using System.Web;
using CSE445_A5.Models;

namespace CSE445_A5
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // total visits counter
            Application["TotalVisits"] = 0;

            XmlAccountStore.EnsureFiles();
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();
            int cur_visits = 0;
            if (Application["TotalVisits"] != null)
            {
                cur_visits = (int)Application["TotalVisits"];
            }
            Application["TotalVisits"] = cur_visits + 1;
            Application.UnLock();
        }
    }
}
