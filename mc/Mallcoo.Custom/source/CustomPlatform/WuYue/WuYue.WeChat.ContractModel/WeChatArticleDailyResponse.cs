using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
   public  class WeChatArticleDailyResponse : PageResponseModel<WeChatArticleDailyModel>
    {
    }
    public class WeChatArticleDailyModel
    {
        public string ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreateTime { get; set; }
        public long ReadUser { get; set; }

        public long ReadCount { get; set; }
        public long OriUser { get; set; }
        public long OriCount { get; set; }
        public long ShareUser { get; set; }
        public long ShareCount { get; set; }
        public long CollectUser { get; set; }
        public long CollectCount { get; set; }
        public long TargetUser { get; set; }
    }
}
