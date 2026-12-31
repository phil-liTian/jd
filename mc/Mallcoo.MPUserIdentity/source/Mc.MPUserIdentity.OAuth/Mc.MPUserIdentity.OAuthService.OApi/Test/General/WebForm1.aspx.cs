using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.OAuthEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mc.MPUserIdentity.OAuthService.OApi.Test.General
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            TimeSpan ts = Convert.ToDateTime("2015-09-24 20:15:55") - DateTime.Now;


            //使用范例：
            string[] Urls = new string[] 
            {
                "http://www.jonasjohn.de/snippets/csharp/",
                "www.jonasjohn.de/snippets/csharp/",
                "http://www.jonasjohn.de/",
                "ftp://www.jonasjohn.de/",
                "www.jonasjohn.de/",
                "http://www.sharejs.com/codes/",
                "https://subdomain.abc.def.jonasjohn.de/test.htm"
            };

            ExtractDomainNameFromURL_Method1(Urls[1]);
        }

        /*
        ** Method 1 (using the build-in Uri-object)
        */
        public static string ExtractDomainNameFromURL_Method1(string Url)
        {
            if (!Url.Contains("://"))
                Url = "http://" + Url;

            return new Uri(Url).Host;
        }

        /*
        ** Method 2 (using string modifiers)
        */
        public static string ExtractDomainNameFromURL_Method2(string Url)
        {
            if (Url.Contains(@"://"))
                Url = Url.Split(new string[] { "://" }, 2, StringSplitOptions.None)[1];

            return Url.Split('/')[0];
        }

        /*
        ** Method 3 (using regular expressions -> slowest)
        */
        public static string ExtractDomainNameFromURL_Method3(string Url)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                Url,
                @"^([a-zA-Z]+:\/\/)?([^\/]+)\/.*?$",
                "$2"
            );
        }




        protected void Button1_Click(object sender, EventArgs e)
        {
            this.lbl_msg.Text = Create(this.txt_Dname.Text, this.txt_Wname.Text, this.txt_Scope.Text.Split(',').ToList());
        }


        /// <summary>
        /// 创建开发者账号和Web应用
        /// </summary>
        /// <param name="Dname">开发者昵称</param>
        /// <param name="Wname">应用名称</param>
        /// <param name="ScopeList">作用域集合</param>
        /// <returns></returns>
        public string Create(string Dname, string Wname, List<string> ScopeList)
        {
            DeveloperInfoBiz dib = new DeveloperInfoBiz();

            DeveloperInfo di = dib.Add(new DeveloperInfo() { NickName = Dname });


            WebApplication wa = new WebApplication();
            if (di.ID > 0)
            {
                WebApplicationBiz wab = new WebApplicationBiz();
                wa = wab.Add(new WebApplication() { DeveloperInfoID = di.ID, Name = Wname, PrivateKey = Guid.NewGuid().ToString("N"), AppId = Guid.NewGuid().ToString("N"),ScopeList =  ScopeList});
            }

            return string.Format("AppId：{0}  PrivateKey：{1} /r/n", wa.AppId, wa.PrivateKey);
        }
    }
}