using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle
{
    /// <summary>
    /// 根据券ID或VCode获取其对应的所有生命周期的列表 出参
    /// </summary>
    public class GetListByIDOrVCodeModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetListByIDOrVCode_Out> GetListByIDOrVCodeList { get; set; }
    }
}
