// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
// {
//     /// <summary>
//     /// 满赠领取页的小票列表展示实体
//     /// </summary>
//     public class GetCBHByPageModel
//     {
//         /// <summary>
//         /// 小票消费记录主键ID
//         /// </summary>
//         public long ID { get; set; }
//
//         /// <summary>
//         /// 商家名称
//         /// </summary>
//         public string ShopName { get; set; }
//
//         /// <summary>   
//         /// 业态名称
//         /// </summary>
//         public string CommercialTypeName { get; set; }
//
//         /// <summary>
//         /// 实际消费金额
//         /// </summary>
//         public double RealAmount { get; set; }
//
//         /// <summary>
//         /// 实际积分
//         /// </summary>
//         public double RealBonus { get; set; }
//
//         /// <summary>
//         /// 交易时间
//         /// </summary>
//         public DateTime TradeTime { get; set; }
//
//         /// <summary>
//         /// 交易时间的日期字符串（yyyyMMdd）
//         /// </summary>
//         public string DayString { get; set; }
//
//         /// <summary>
//         /// 消费小票在当前满赠中的状态（1：正常可使用，2：已参与，3：不满足，默认为1）
//         /// </summary>
//         public int CBHState { get; set; }
//
//         /// <summary>
//         /// 消费小票在当前满赠中的状态的中文描述
//         /// </summary>
//         public string CBHStateDesc { get; set; }
//
//         public GetCBHByPageModel()
//         {
//             CBHState = 1;
//         }
//     }
//
//     public class GetCBHByPageResponse : LappResponse<List<GetCBHByPageModel>> { }
// }
