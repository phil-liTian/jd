using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Response
{
    /// <summary>
    /// 用户勋章
    /// </summary>
    public class GetUserMedalDTO
    {
        /// <summary>
        /// 勋章Id
        /// </summary>
        public long MedalID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string MedalName { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireDateTime { get; set; }


        /// <summary>
        /// 勋章获取来源1|任务获得 2|补发 3|其他 4|IMS 5|IMS主动，6|IMS自动定时，7|IMS自动实时
        /// </summary>
        public int Source { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool Del { get; set; }
    }
}
