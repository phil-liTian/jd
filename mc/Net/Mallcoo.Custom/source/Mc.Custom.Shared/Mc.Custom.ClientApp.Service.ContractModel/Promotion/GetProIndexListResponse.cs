using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Promotion
{
    public class GetProIndexListResponse : ResponseModel<GetProIndexListResponseModel>
    {

    }

    public class GetProIndexListResponseModel
    {
        public int PromotionDisplayStyle { get; set; }
        public IEnumerable<GetProIndexListItemModel> PromotionModelList { get; set; }

    }

    public class GetProIndexListItemModel
    {
        public long ID { get; set; }
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public long Rank { get; set; }
        public string Photo { get; set; }
        public string PhotoSmall { get; set; }
        public string Name { get; set; }
        public string SubTitle { get; set; }
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public int Status { get; set; }
    }
}
