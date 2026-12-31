using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY.CMember
{
    /// <summary>
    /// 
    /// </summary>
    public class QueryCMemberInfoRequest : BaseRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long userID { get; set; }
        /// <summary>
        /// 查询信息
        /// </summary>
        public string query { get; set; }
        /// <summary>
        /// 微信小程序的 openID
        /// </summary>
        public string wxOpenId { get; set; }
        /// <summary>
        /// 微信平台的 UnionId
        /// </summary>
        public string wxUnionId { get; set; }
        /// <summary>
        /// 微信公众号的 openId
        /// </summary>
        public string wxServiceId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return "MallID:" + mallID + ",UserID:" + userID + ",Query" + query;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class XCWYCMemberInfoResponse : ResponseModel<XCWYCMemberInfoEntity>
    {

    }
    /// <summary>
    /// 大会员信息
    /// </summary>
    public class XCWYCMemberInfoEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public XCWYCMemberInfoEntity()
        {
            couponInformationList = new List<CMemberCouponInfoEntity>();
        }
        /// <summary>
        /// 业 态 会 员ID
        /// </summary>
        public string businessMemberId { get; set; }
        /// <summary>
        /// 会 员 手 机 号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 业务code
        /// </summary>
        public string businessCode { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string statusName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string userToken { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool popUp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool popUpPro { get; set; }
        /// <summary>
        /// 大会员 ID
        /// </summary>
        public string memberId { get; set; }
        /// <summary>
        /// 券列表
        /// </summary>
        public List<CMemberCouponInfoEntity> couponInformationList { get; set; }
    }

    /// <summary>
    /// 大会员券信息
    /// </summary>
    public class CMemberCouponInfoEntity
    {
        /// <summary>
        /// 券 ID
        /// </summary>
        public string couponId { get; set; }
        /// <summary>
        /// 20元消费券
        /// </summary>
        public string couponName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string couponAmount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string full { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string reduceTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string couponTypeId { get; set; }
        /// <summary>
        /// 满减券
        /// </summary>
        public string couponTypeName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string couponDes { get; set; }
        /// <summary>
        /// 第一个适用门店ID
        /// </summary>
        public string projectId { get; set; }
        /// <summary>
        /// 第一个适用门店名称
        /// </summary>
        public string projectName { get; set; }
        /// <summary>
        /// 券价值
        /// </summary>
        public string faceValue { get; set; }
        /// <summary>
        /// 使用门槛
        /// </summary>
        public string threshold { get; set; }
    }
}
