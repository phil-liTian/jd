using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 会员查询 入参
    /// </summary>
    public class GetMemberRequest : BaseRequest
    {
        /// <summary>
        /// 项目ID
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

        public GetMemberRequest()
        {

        }
    }

    /// <summary>
    /// 会员查询 出参
    /// </summary>
    public class MemberDTO
    {
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 会员Id
        /// </summary>
        public long memberId;

        /// <summary>
        /// 集团Id
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 业务池Id
        /// </summary>
        public long businessPoolId { get; set; }

        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string nickName { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string cardTitle { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public int cardLevel { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 卡样类型ID
        /// </summary>
        public long memberCardConfigId { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>

        public string userInfo { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        public decimal bonus { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime createTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int bizStatus { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public string businessSourceId { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }
    }

}
