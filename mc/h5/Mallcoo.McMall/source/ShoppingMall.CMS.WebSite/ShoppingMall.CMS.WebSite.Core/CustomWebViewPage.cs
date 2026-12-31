using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Core
{
    public class CustomWebViewPage<T> : WebViewPage<T>
    {

        public override void Execute()
        {
            ;
        }

        protected override void InitializePage()
        {
            base.InitializePage();
        }

        public IHtmlString RenderScript(string path)
        {
            var bundlesPath = path.ToLower().Replace(".js", "").Replace(".", "_");//.Replace("assets", "bundles");
            var bundles = System.Web.Optimization.BundleTable.Bundles;
            if (!bundles.Any(m => m.Path == path))
            {
                bundles.Add(new System.Web.Optimization.ScriptBundle(bundlesPath).Include(path));
            }

            //是否启用资源压缩
            if (WebConfig.IsAssetsCompress)
            {
                return System.Web.Optimization.Scripts.Render(bundlesPath);
            }
            else
            {
                return System.Web.Optimization.Scripts.Render(path);
            }

        }

        public IHtmlString RenderStyle(string path)
        {
            var bundlesPath = path.ToLower().Replace(".css", "").Replace(".", "_");//.Replace("assets", "bundles");
            var bundles = System.Web.Optimization.BundleTable.Bundles;
            if (!bundles.Any(m => m.Path == path))
            {
                bundles.Add(new System.Web.Optimization.StyleBundle(bundlesPath).Include(path));
            }

            //是否启用资源压缩
            if (WebConfig.IsAssetsCompress)
            {
                return System.Web.Optimization.Styles.Render(bundlesPath);
            }
            else
            {
                return System.Web.Optimization.Styles.Render(path);
            }

        }
    }
}
