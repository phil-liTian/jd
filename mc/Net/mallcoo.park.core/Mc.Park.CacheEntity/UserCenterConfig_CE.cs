using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    ///用户中心开关
    /// </summary>
    public class UserCenterConfig_CE
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        //public long ProjectType { get; set; }
        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }
        /// <summary>
        /// CRM类型（1：mallcoocrm，2：第三方crm，3：mallcoo集团crm）
        /// </summary>
        public int CRMType { get; set; }
        /// <summary>
        /// 是否支持换绑会员卡
        /// </summary>
        public bool IsChangeMallCard { get; set; }
        /// <summary>
        /// 是否支持会员卡开卡
        /// </summary>
        public bool IsOpenCard { get; set; }
        /// <summary>
        /// 是否支持会员卡绑卡功能
        /// </summary>
        public bool IsBingMallCard { get; set; }
        /// <summary>
        /// 微信中是否默认开卡
        /// </summary>
        public bool IsWXOpenCard { get; set; }
        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }
        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterOpenCard { get; set; }
        /// <summary>
        /// 绑卡查询类型
        /// </summary>
        public int BindSearchType { get; set; }
        /// <summary>
        /// 获取key
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static string GetKey(long mallID)
        {
            return string.Format("UserCenter:UserCenterConfig:{0}", mallID);
        }
    }
}
