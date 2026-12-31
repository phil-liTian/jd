using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 查询用户积分列表 入参
    /// </summary>
    public class GetBonusHistoryListRequest : BaseRequest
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

        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 条数
        /// </summary>
        public int pageSize { get; set; }
        /// <summary>
        /// 积分开始时间
        /// </summary>
        public DateTime? bonusTimeStart { get; set; }
        /// <summary>
        /// 积分结束时间
        /// </summary>
        public DateTime? bonusTimeEnd { get; set; }

        public GetBonusHistoryListRequest()
        {
        }
    }

    /// <summary>
    /// 查询用户积分列表 出参
    /// </summary>
    public class GetBonusHistoryListResponse
    {
        /// <summary>
        /// 积分变更历史
        /// </summary>
        public List<BonusHistoryDTO> BonusHistoryList;

        /// <summary>
        /// 积分总额
        /// </summary>
        public decimal Bonus;

        /// <summary>
        /// 剩余活动积分
        /// </summary>
        public decimal? activeBonus;

        public GetBonusHistoryListResponse()
        {
            BonusHistoryList = new List<BonusHistoryDTO>();
        }
    }

    /// <summary>
    /// 积分变更历史
    /// </summary>
    public class BonusHistoryDTO
    {
        /// <summary>
        /// 积分类型
        /// </summary>
        /// <param name=""></param>
        public string bonusType { get; set; }

        /// <summary>
        /// 积分值
        /// </summary>
        /// <param name=""></param>
        public decimal bonus { get; set; }

        /// <summary>
        /// 积分时间
        /// </summary>
        /// <param name=""></param>
        public DateTime bonusTime { get; set; }

        /// <summary>
        /// 备注描述
        /// </summary>
        /// <param name=""></param>
        public string desc { get; set; }

        /// <summary>
        /// 积分历史记录ID
        /// </summary>
        /// <param name=""></param>
        public string bonusHistoryID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        /// <param name=""></param>
        public long projectID { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        /// <param name=""></param>
        public string projectName { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        /// <param name=""></param>
        public string transactionNo { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        /// <param name=""></param>
        public string shopName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        /// <param name=""></param>
        public decimal amount { get; set; }

        /// <summary>
        /// 消费商品信息
        /// </summary>
        /// <param name=""></param>
        public List<ConsumeSkuDTO> consumeSku { get; set; }

        /// <summary>
        /// 订单总金额=应付金额+优惠金额
        /// </summary>
        /// <param name=""></param>
        public decimal totalAmount { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        /// <param name=""></param>
        public decimal promotionAmount { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        /// <param name=""></param>
        public DateTime tradeTime { get; set; }

        public BonusHistoryDTO()
        {
            this.consumeSku = new List<ConsumeSkuDTO>();
        }
    }

    /// <summary>
    /// 消费商品信息
    /// </summary>
    public class ConsumeSkuDTO
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        /// <param name=""></param>
        public string shopName { get; set; }

        /// <summary>
        /// sku编号
        /// </summary>
        /// <param name=""></param>
        public string skuNumber { get; set; }

        /// <summary>
        /// 商品类别
        /// </summary>
        /// <param name=""></param>
        public string shopType { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        /// <param name=""></param>
        public double shopUnitCost { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        /// <param name=""></param>
        public double shopNumber { get; set; }

        /// <summary>
        ///  总价（原价）
        /// </summary>
        /// <param name=""></param>
        public double shopTotalPrice { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        /// <param name=""></param>
        public double discountsAmount { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        /// <param name=""></param>
        public double dealWithAmount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <param name=""></param>
        public string remark { get; set; }
    }
}
