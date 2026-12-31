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
    public class MergeMemberRequest : BaseRequest
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }
        /// <summary>
        /// 开卡商场
        /// </summary>
        public long sourceProjectId { get; set; }
        /// <summary>
        /// 用户信息
        /// </summary>
        public string userInfo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int bizStatus { get; set; }
    }

    public class MergeMemberResponse
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }
        /// <summary>
        /// 用户信息
        /// </summary>
        public string userInfo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string nickName { get; set; }
        /// <summary>
        /// 会员卡样ID
        /// </summary>
        public long memberCardConfigId { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public int cardLevel { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string cardTitle { get; set; }
        /// <summary>
        /// 卡Code
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double bonus { get; set; }
        /// <summary>
        /// 业务池id
        /// </summary>
        public long businessPoolId { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime applyTime { get; set; }
        /// <summary>
        /// 业务来源ID
        /// </summary>
        public int businessSourceId { get; set; }
        /// <summary>
        /// 业务来源数据
        /// </summary>
        public string businessSourceData { get; set; }
    }

    //出参是MemberDTO
}
