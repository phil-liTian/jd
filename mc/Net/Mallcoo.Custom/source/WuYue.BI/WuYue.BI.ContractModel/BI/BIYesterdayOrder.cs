using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIYesterdayOrderRequest : BIRequest
    {
        public BIYesterdayOrderRequest()
        {
            APIKey = "YesterdayOrder";
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "mallid",
            //    Type = "long"
            //});
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

    public class BIYesterdayOrderResponse : BIResponse<BIYesterdayOrderModel> { }

    public class BIYesterdayOrderModel : BITableModel
    {
        //public long mallid_dim { get; set; }
        //public string park_name_dim { get; set; }
        public long totalcount { get; set; }
    }


    public class BIYesterdayOrderByMallRequest : BIRequest
    {
        public BIYesterdayOrderByMallRequest()
        {
            APIKey = "YesterdayOrderByMall";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

    public class BIYesterdayOrderByMallResponse : BIResponse<BIYesterdayOrderByMallModel> { }

    public class BIYesterdayOrderByMallModel : BITableModel
    {
        public long mallid_dim { get; set; }
        //public string park_name_dim { get; set; }
        public long totalcount { get; set; }
    }


    public class BIYesterdayOrderTotalRequest : BIRequest
    {
        public BIYesterdayOrderTotalRequest()
        {
            APIKey = "YesterdayOrder";
            SelectedGroups = null;
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "mallid",
            //    Type = "long"
            //});
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

}
