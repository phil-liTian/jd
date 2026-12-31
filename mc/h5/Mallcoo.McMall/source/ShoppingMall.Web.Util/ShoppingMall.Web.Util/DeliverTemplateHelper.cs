using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 运费模板 帮助类
    /// </summary>
    public class DeliverTemplateHelper
    {
        #region 获取发货天数配置的文字描述
        /// <summary>
        /// 获取发货天数配置的文字描述
        /// </summary>
        /// <param name="sendTime">发货天数配置</param>
        /// <returns></returns>
        public static string GetSendDesc(int sendTime)
        {
            string sendDesc = string.Empty;
            switch (sendTime)
            {
                case 3:
                case 4:
                    sendDesc = "当天发货";
                    break;
                case 5:
                    sendDesc = "1天内";
                    break;
                case 6:
                    sendDesc = "3天内";
                    break;
                case 7:
                    sendDesc = "12天内";
                    break;
                case 8:
                    sendDesc = "15天内";
                    break;
            }

            return sendDesc;
        }
        #endregion
    }
}
