// using Mc.ClientUser.Entity;
// using Mc.Incentive.Entity;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
// {
//     /// <summary>
//     /// 小票消费记录视图传入实体
//     /// </summary>
//     public class GetCBHListParam : LappBaseParam
//     {
//         /// <summary>
//         /// 当前选中的满赠基础规则实体
//         /// </summary>
//         public IncentiveBaseRule IBRModel { get; set; }
//
//         /// <summary>
//         /// 当前选中的满赠详细规则实体
//         /// </summary>
//         public IncentiveAdvancedRule IARModel { get; set; }
//
//         /// <summary>
//         /// 小票实体集合（如果此集合有值，则直接用此集合做各种状态的标识，若此集合没值，则自动按照规则获取对应小票集合）
//         /// </summary>
//         public List<ConsBonusHistory> ConsBonusHistoryList { get; set; }
//
//         /// <summary>
//         /// UserID
//         /// </summary>
//         public long UserID { get; set; }
//     }
// }
