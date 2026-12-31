using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{

    public interface IBasePlatformAppRequest
    {
        /// <summary>
        /// 开放平台AppID
        /// </summary>
        string AppID { get; set; }

        /// <summary>
        /// 开放平台App名称
        /// </summary>
        string AppName { get; set; }
    }

    public class BindUnBindBaseRequest : BaseMallIdRequest, IBasePlatformAppRequest
    {
        /// <summary>
        /// 开放平台AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 开放平台App名称
        /// </summary>
        public string AppName { get; set; }
    }

    public class BindMallCardRequest : BindUnBindBaseRequest
    {
        /// <summary>
        /// 荟聚带给宜家的新会员
        /// </summary>
        public string remark18 { get; set; } = "否";
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 宜家会员卡号
        /// </summary>
        public string cardNo { get; set; }
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场id错误";
            }
            if (string.IsNullOrEmpty(mobile))
            {
                return "会员手机号不能为空";
            }
            if (string.IsNullOrEmpty(cardNo))
            {
                return "宜家会员卡号不能为空";
            }
            return base.verify();
        }
    }
    public class UnBindMallCardRequest : BindUnBindBaseRequest
    {
        /// <summary>
        /// 宜家会员卡号
        /// </summary>
        public string cardNo { get; set; }
        public DateTime OperateTime { get { return DateTime.Now; } }
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场id错误";
            }
            if (string.IsNullOrEmpty(cardNo))
            {
                return "猫酷会员卡号不能为空";
            }
            return base.verify();
        }
    }
    public class YJHJConfig
    {

        /// <summary>
        /// 荟聚给宜家的新会员更新字段
        /// </summary>
        public string HTY { get; set; }
        /// <summary>
        /// 宜家给荟聚的新会员更新字段
        /// </summary>
        public string YTH { get; set; }
        /// <summary>
        /// 双会员会员卡等级
        /// </summary>
        public long bind { get; set; }
        /// <summary>
        /// 解绑后会员卡等级
        /// </summary>
        public long Unbind { get; set; }
    }

    public class BingYJMemberCardResponse
    {
        public class BingYJMemberCard
        {
            /// <summary>
            /// 宜家会员卡号
            /// </summary>
            public string familyId { get; set; }
            /// <summary>
            /// 是否是宜家新会员
            /// </summary>
            public bool newIkeaFamilyMember { get; set; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public BingYJMemberCard data { get; set; }
    }
    public class UnBingYJMemberCardResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string data { get; set; }
    }

    public class ChangeDoubleCardNotify
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long Mallid { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 操作类型
        /// 0：解绑
        /// 1：绑定
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get { return DateTime.Now; } }
    }

    public class BindUnBindYJMemberCardRequest: BaseMallIdUIDRequest, IBasePlatformAppRequest
    {
        /// <summary>
        /// 开放平台AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 开放平台App名称
        /// </summary>
        public string AppName { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get;set; }
    }
}
