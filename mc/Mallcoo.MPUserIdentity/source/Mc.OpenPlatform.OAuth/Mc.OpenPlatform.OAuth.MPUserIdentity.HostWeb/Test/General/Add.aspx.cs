using Mallcoo.Core.Util;
using Mc.MPUserIdentity.Business.OAuth;
using Mc.OpenPlatform.Business;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Test.General
{
    public partial class Add : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            string a = Common.DesEncrypt("aAbcEsj的风景快乐?lksdjf@#", "8dd32ddc625f44d497bc343998beecba");
            string b = Common.DesEncrypt("aBcd1收到#@", "8dd32ddc625f44d497bc343998beecba");
            //List<string> ScopeList = new List<string>();
            //ScopeList.Add("mallcoo.cn");

            //WebApplicationBiz wab = new WebApplicationBiz();
            //wab.Add(new WebApplication() { DeveloperInfoID = 4, Name = "Lapp前端02", PrivateKey = Guid.NewGuid().ToString("N"), AppId = Guid.NewGuid().ToString("N"), ScopeList = ScopeList, SiteID = 2 });
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btn_Save_Click(object sender, EventArgs e)
        {
            this.lbl_msg.Text = Create(this.txt_Dname.Text, this.txt_Wname.Text, this.txt_Scope.Text.Split(',').ToList(), Convert.ToInt32(this.ddl_Site.SelectedItem.Value));
        }

        /// <summary>
        /// 创建开发者账号和Web应用
        /// </summary>
        /// <param name="Dname">开发者昵称</param>
        /// <param name="Wname">应用名称</param>
        /// <param name="ScopeList">作用域集合</param>
        /// <param name="SiteID">站点ID</param>
        /// <returns></returns>
        public string Create(string Dname, string Wname, List<string> ScopeList, int SiteID)
        {
            DeveloperInfoBiz dib = new DeveloperInfoBiz();
            //创建开发者
            DeveloperInfo di = dib.Add(new DeveloperInfo() { NickName = Dname });
            //创建应用
            WebApplication wa = new WebApplication();
            if (di.ID > 0)
            {
                WebApplicationBiz wab = new WebApplicationBiz();
                wa = wab.Add(new WebApplication() { DeveloperInfoID = di.ID, Name = Wname, PrivateKey = Guid.NewGuid().ToString("N"), AppId = Guid.NewGuid().ToString("N"), ScopeList = ScopeList, SiteID = SiteID });
            }

            return string.Format("AppId：{0}  PrivateKey：{1} ", wa.AppId, wa.PrivateKey);
        }
    }
}