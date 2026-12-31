// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
// {
//     /// <summary>
//     /// 满赠领取页的小票列表传入参数实体
//     /// </summary>
//     public class GetCBHByPageParam : LappBaseParam
//     {
//         /// <summary>
//         /// 满赠基础规则主键ID
//         /// </summary>
//         public long IBRID { get; set; }
//
//         /// <summary>
//         /// 满赠详细规则主键ID
//         /// </summary>
//         public long IARID { get; set; }
//
//         /// <summary>
//         /// UserID
//         /// </summary>
//         public long UserID { get; set; }
//
//         public int PageSize { get; set; }
//
//         public int PageIndex { get; set; }
//
//         public GetCBHByPageParam()
//         {
//             this.PageSize = 10;
//             this.PageIndex = 1;
//         }
//     }
// }
