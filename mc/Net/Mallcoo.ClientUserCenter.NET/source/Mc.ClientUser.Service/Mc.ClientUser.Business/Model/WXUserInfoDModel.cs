using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.Model
{
    public class WXUserInfoDModel : BaseModel
    {
        /// <summary>
        /// 第三方托管平台唯一ID
        /// </summary>
        public string Unionid { get; set; }
    }
}
