using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
    public class MallListResponse : PageResponseModel<MallListItemModel>
    {
    }
    public class MallListItemModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public string PinYin { get; set; }
        public string Creator { get; set; }
        public string Updator { get; set; }
        public DateTime CreateTime { get; set; }
        public string SubAppID { get; set; }
        public bool HasSub { get; set; }
        public DateTime? UpdateTime { get; set; }
    }
    public class WYMallListResponse : ResponseModel<List<MallListItemModel>> { }
}
