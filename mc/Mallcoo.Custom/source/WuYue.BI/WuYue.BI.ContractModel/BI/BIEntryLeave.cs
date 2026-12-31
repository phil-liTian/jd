using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIEntryLeaveRequest : BIRequest
    {
        public BIEntryLeaveRequest()
        {
            APIKey = "EntryLeave";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "access_direction",
                Type = "string"
            });
        }
    }

    public class BIEntryLeaveResponse : BIResponse<BIEntryLeaveModel>
    { }

    public class BIEntryLeaveModel : BITableModel
    {
        public long mallid_dim { get; set; }

        public string park_name_dim { get; set; }

        /// <summary>
        /// 总次数
        /// </summary>
        public long totalcount { get; set; }
        /// <summary>
        /// 出入方向
        /// </summary>
        public string access_direction_dim { get; set; }
    }


    public class BIEntryLeaveByMallRequest : BIRequest
    {
        public BIEntryLeaveByMallRequest()
        {
            APIKey = "EntryLeaveByMall";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "access_direction",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
        }
    }

    public class BIEntryLeaveByMallResponse : BIResponse<BIEntryLeaveByMallModel>
    { }

    public class BIEntryLeaveByMallModel : BITableModel
    {
        public long mallid_dim { get; set; }

        public string park_name_dim { get; set; }

        /// <summary>
        /// 总次数
        /// </summary>
        public long totalcount { get; set; }
        /// <summary>
        /// 出入方向
        /// </summary>
        public string access_direction_dim { get; set; }
    }
}
