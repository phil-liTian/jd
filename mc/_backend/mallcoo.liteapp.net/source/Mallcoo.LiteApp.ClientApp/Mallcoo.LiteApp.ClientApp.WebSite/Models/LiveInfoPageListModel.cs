using Mallcoo.LiteApp.Service.ContractModel.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class LiveInfoPageListModel
    {
        public long TotalCount { get; set; }

        public List<PageLiveInfoListModelEntity> Data { get; set; }
    }
}