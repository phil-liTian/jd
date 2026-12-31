
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class QrCodeBusiness
    {
        /// <summary>
        /// 生成商场会员卡二维码
        /// </summary>
        /// <param name="code">会员卡卡号</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public static string GetMallCardQrCodeContent(string code, long mallID)
        {
            string content = string.Format("mallcoo://qr/{0}/{1}&mid={2}", QrCodeType.mallvipcard.ToString(), code, mallID);
            return content;
        }
    }
}
