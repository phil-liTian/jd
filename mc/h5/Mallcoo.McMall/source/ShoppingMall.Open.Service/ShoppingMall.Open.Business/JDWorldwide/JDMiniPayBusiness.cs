using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.JDWorldwide
{
    public class JDMiniPayBusiness
    {
        #region GetInstance
        private static Lazy<JDMiniPayBusiness> lazy = new Lazy<JDMiniPayBusiness>(() => { return new JDMiniPayBusiness(); });
        private JDMiniPayBusiness() { }
        public static JDMiniPayBusiness GetInstance => lazy.Value;
        #endregion

        /// <summary>
        /// 成功：success  或 ok
        /// 失败:  fail
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string JDMiniPayNotify(string text) {


            return "ok";
        }
    }
}
