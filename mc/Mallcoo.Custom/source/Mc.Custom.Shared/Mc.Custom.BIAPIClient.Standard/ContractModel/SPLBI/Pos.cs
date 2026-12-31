using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.BIAPIClient.ContractModel.SPLBI
{
    /// <summary>
    /// Pos数据导入
    /// </summary>
    public class Pos
    {

        /// <summary>
        /// POS 10012
        /// </summary>
        public class POS : Event
        {
            /// <inheritdoc/>
            public override string CategoryType()
            {
                return "10012";
            }
            /// <inheritdoc/>
            public override string BuildDefaultUniqueId()
            {
                return $"{sys_source_code}_{brand_id}_{pos_number}_{GetTime().ToString("yyyyMMdd")}";
            }

            /// <summary>
            /// POS机号
            /// </summary>
            public string pos_number { get; set; }

            /// <summary>
            /// 商铺ID
            /// </summary>
            public string brand_id { get; set; }

            /// <summary>
            /// 交易时间
            /// </summary>
            public DateTime transaction_time { get; set; }

            /// <summary>
            /// 交易金额（可选）
            /// </summary>
            public double transaction_amount { get; set; }

            /// <summary>
            /// 支付金额
            /// </summary>
            public double paid_amount { get; set; }

            /// <summary>
            /// 优惠金额
            /// </summary>
            public double discount_amount { get; set; }

            /// <summary>
            /// 流水号
            /// </summary>
            public string order_number { get; set; }

            /// <summary>
            /// 支付方式（可选）
            /// </summary>
            public string payment_method { get; set; }

            /// <summary>
            /// 数据中台入库时间（可选）
            /// </summary>
            public DateTime created_date { get; set; }

            /// <summary>
            /// 第三方数据变更时间（可选）
            /// </summary>
            public DateTime updated_date { get; set; }

            /// <summary>
            /// 信息创建人（可选）
            /// </summary>
            public string created_by { get; set; }

            /// <summary>
            /// 信息更新人（可选）
            /// </summary>
            public string updated_by { get; set; }

            /// <summary>
            /// 商家名（可选）
            /// </summary>
            public string shop_name { get; set; }

            /// <summary>
            /// 税费金额（可选）
            /// </summary>
            public double tax_amount { get; set; }

            /// <summary>
            /// 会员卡号（可选）
            /// </summary>
            public string membership_id { get; set; }

            /// <summary>
            /// 消费笔数（可选）
            /// </summary>
            public int sales_number { get; set; }

            /// <summary>
            /// 状态（可选）
            /// </summary>
            public string status { get; set; }

            /// <summary>
            /// 事件来源（可选）
            /// </summary>
            public string event_source { get; set; }

            /// <summary>
            /// 备注（可选）
            /// </summary>
            public string other { get; set; }

            /// <summary>
            /// 第三方金额（可选）
            /// </summary>
            public double thirdparty_amount { get; set; }
        }
    }
}
