using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.ContractModel
{
    public class DiscountListModel
    {

    }

    public class SetDiscountDicRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 业务二级ID， 比如商场下的某个车场ID
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 是否需要生成商场权益按钮
        /// </summary>
        public bool needOpen { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{BusiID}";
        }
    }

    public class DiscountDicResponse : ResponseModel
    {

    }
}
