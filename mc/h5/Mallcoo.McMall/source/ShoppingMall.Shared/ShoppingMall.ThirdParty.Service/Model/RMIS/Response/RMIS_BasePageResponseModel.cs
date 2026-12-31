using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response
{
    public class RMIS_BasePageResponseModel
    {
        public int RowsCount { get; set; }

        public int Pagecount { get; set; }

        public int CurrentPage { get; set; }

        public int PageSize { get; set; }

        public string ErrorString { get; set; }
    }
}
