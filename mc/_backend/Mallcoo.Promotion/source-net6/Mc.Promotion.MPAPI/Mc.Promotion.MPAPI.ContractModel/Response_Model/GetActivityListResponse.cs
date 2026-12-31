using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model
{
    /// <summary>
    /// 查询活动列表返回
    /// </summary>
    public class GetActivityListResponse: BasePageModel<List<GetActivityListModel>> { }
}
