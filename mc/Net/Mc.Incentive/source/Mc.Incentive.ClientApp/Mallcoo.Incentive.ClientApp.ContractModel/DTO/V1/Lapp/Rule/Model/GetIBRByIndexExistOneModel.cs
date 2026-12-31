using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
{
    /// <summary>
    /// 满赠首页的是否没有满赠，或是否有且只有一个正在进行满赠的视图返回
    /// </summary>
    public class GetIBRByIndexExistOneModel
    {
        /// <summary>
        /// 当前是否有且只有一个正在进行的满赠（true：是）
        /// </summary>
        public bool IsOnlyOne { get; set; }

        /// <summary>
        /// 满赠基础规则主键ID（与IsOnlyOne组合使用）
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 是否连一个可以展示在首页列表的满赠都没有（ture：一个都没有）
        /// </summary>
        public bool IsNone { get; set; }
    }
    public class GetIBRByIndexExistOneResponse : LappResponse<GetIBRByIndexExistOneModel> { }
}
