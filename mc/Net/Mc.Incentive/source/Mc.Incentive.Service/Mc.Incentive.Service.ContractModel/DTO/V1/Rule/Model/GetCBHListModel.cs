using System;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 小票消费记录视图返回实体
    /// </summary>
    public class GetCBHListModel
    {
        /// <summary>
        /// 小票消费记录主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        ///业态ID
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 街区Id
        /// </summary>
        public int BlockID { get; set; } 

        /// <summary>
        /// 街区名称
        /// </summary>
        public int BlockName { get; set; } 

        /// <summary>
        /// 交易编号
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 实际消费金额
        /// </summary>
        public double RealAmount { get; set; }

        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 消费小票在当前满赠中的状态（1：正常可使用，2：已参与，3：不满足，默认为1，4：数据异常（对应商户信息不存在））
        /// </summary>
        public int CBHState { get; set; }

        public GetCBHListModel()
        {
            CBHState = 1;
        }
    }
}