using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Model
{
    public class MQUserBonusChangeModel
    {
        public string EventID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string CardNo { get; set; }
        public double GetBonus { get; set; }
        public double AfterBonus { get; set; }
        public int BonusAction { get; set; }
        public string RefID { get; set; }
        public string Desc { get; set; }
        public string CreateTime { get; set; }
        public int BusinessSourceID { get; set; }
        public string BusinessSourceData { get; set; }
        public int CardTypeID { get; set; }
    }
}
