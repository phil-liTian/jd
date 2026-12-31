using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.User
{
    public class UnRegisterUserRecord : LBaseMPEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号-加密
        /// </summary>
        public string EncryptMobile { get; set; }
        /// <summary>
        /// 已加密数据-MallCard
        /// </summary>
        public string EncryptMallCardData { get; set; }
        /// <summary>
        /// 已加密数据-User
        /// </summary>
        public string EncryptUserData { get; set; }
    }
}
