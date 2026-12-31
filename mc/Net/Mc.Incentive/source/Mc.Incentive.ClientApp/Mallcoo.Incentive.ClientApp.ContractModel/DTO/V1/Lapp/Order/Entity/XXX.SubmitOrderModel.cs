// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
// {
//     /// <summary>
//     /// 提交满赠订单视图返回实体
//     /// </summary>
//     public class SubmitOrderModel
//     {
//         /// <summary>
//         /// 订单ID
//         /// </summary>
//         public long OrderID { get; set; }
//
//         /// <summary>
//         /// 当前满赠规则可参与的剩余名额
//         /// </summary>
//         public int StoreOverJoinCount { get; set; }
//
//         /// <summary>
//         /// 订单是否生成成功（订单完全生成成功时为true，等待扣积分或其它问题时为false）
//         /// </summary>
//         public bool IsSuccess { get; set; }
//     }
//
//     public class SubmitOrderResponse : LappResponse<SubmitOrderModel> { }
// }
