using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
  public   class AppMemberActiveHourlyV2Response: PageResponseModel<AppMemberActiveHourlyV2Model>
    {

    }
    public class AppMemberActiveHourlyV2Model
    {
        public string ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreateTime { get; set; }
        public string AppSettingID { get; set; }

        public long Count { get; set; }
        public long Hour { get; set; }
        public long Type { get; set; }
    }
}
