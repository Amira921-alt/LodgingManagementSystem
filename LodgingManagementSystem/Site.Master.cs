using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Web.Security;

namespace LodgingManagementSystem
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected string StaffName;
        protected string StaffRole;
        protected string TodayText;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Sample labels until the group connects the login page.
            StaffName = Session["FullName"] as string ?? "Admin";
            StaffRole = Session["Role"] as string ?? "Administrator";
            LogoutButton.Enabled = File.Exists(Server.MapPath("~/Login.aspx"));

            DateTime now = DateTime.UtcNow.AddHours(8); // Malaysia
            TodayText = now.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
        }

        protected string MenuLink(string file)
        {
            string path = "~/" + file;

            // Keep unfinished pages visible without sending users to a missing page.
            if (!File.Exists(Server.MapPath(path)))
                return "aria-disabled='true'";

            string link = "href='" + ResolveUrl(path) + "'";
            if (string.Equals(Request.AppRelativeCurrentExecutionFilePath, path,
                              StringComparison.OrdinalIgnoreCase))
                link += " aria-current='page'";

            return link;
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx");
        }
    }
}