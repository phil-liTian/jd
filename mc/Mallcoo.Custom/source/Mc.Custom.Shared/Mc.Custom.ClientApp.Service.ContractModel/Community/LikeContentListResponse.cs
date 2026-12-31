using Mc.Custom.ClientApp.Service.ContractModel.HL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 我的赞
    /// </summary>
    public  class LikeContentListResponse : ResponseModel<List<ListContentModel>>
    {
    }

    public class ListContentModel : CommunityContentListModel
    {
        /// <summary>
        /// 数据ID
        /// </summary>
        public long  DataId { get; set; }
    }
}
