using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 用户注册 入参
    /// </summary>
    public class RegisterRequest : BaseRequest
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string password { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public string userInfo { get; set; }

        /// <summary>
        /// openid
        /// </summary>
        public string openId { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public int snsType { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public int deviceType { get; set; }

        /// <summary>
        /// originSystem
        /// </summary>
        public long originSystem { get; set; }

        /// <summary>
        /// 开卡来源
        /// </summary>
        public long dataSource { get; set; }

        /// <summary>
        /// 会员标签ID
        /// </summary>
        public List<long> tagIdList { get; set; }

        /// <summary>
        /// 会员等级ID（备注：如果填0则使用系统中设置的新会员卡等级）
        /// </summary>
        public long memberCardConfigId { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public string businessSourceId { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 操作人id
        /// </summary>
        public long operateId { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        /// <returns></returns>
        public string @operator { get; set; }

        public RegisterRequest()
        {
            this.tagIdList = new List<long>();
        }
    }

    //出参是MemberDTO
}
