using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class SearchConsBonusHistoryViewModel
    {
        public long? MallID { get; set; }
        public string Mobile { get; set; }
        public string CardNo { get; set; }
        public int ConsBonusOrigin { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public string TradeSerialNo { get; set; }
        public Enum.PayType? PayType { get; set; }
        public string ShopName { get; set; }
        public BonusVerifyStatus? BonusVerifyStatus { get; set; }
        public DateTime? CreateTimeStart { get; set; }
        public DateTime? CreateTimeEnd { get; set; }
        public DataStatus? DataStatus { get; set; }
        public int? CardTypeID { get; set; }
        public double? AmountStart { get; set; }
        public double? AmountEnd { get; set; }
    }
}
