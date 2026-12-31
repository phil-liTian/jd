using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    /// <summary>
    /// 查询用户报名记录列表
    /// </summary>
    public class GetSignListRequest
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 查询条件(0:全部；1:待审核；2:报名成功；3:报名失败；4:待支付)
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 第几页【默认查询第1页】
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据【默认每页10条记录】
        /// </summary>
        public int PageSize { get; set; }
    }


    public class GetSignListResponse: ResponseModel<List<GetSignListItem>>
    {

    }

    /// <summary>
    /// 报名记录返回
    /// </summary>
    public class GetSignListItem
    {
        /// <summary>
        /// 订单ID，用于查询报名详情及取消订单
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单对应的场次ID；多场次集合订单可能为0
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 付款类型[0、免费；1、全积分；2、全金额；3、混合]
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 报名状态(1:报名成功；2:报名失败；)
        /// </summary>
        public int SignStatus { get; set; }

        /// <summary>
        /// 订单状态（1、待支付；2、待审核[活动待审核]；3、报名成功；4、报名失败；5、订单关闭(审核不通过);6、订单关闭；
        /// 7、退款待审核;8、退款审核驳回）
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

    }
}
