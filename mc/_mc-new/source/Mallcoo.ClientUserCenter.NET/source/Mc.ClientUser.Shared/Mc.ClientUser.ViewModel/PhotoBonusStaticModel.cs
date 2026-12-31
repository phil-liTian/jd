using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class PhotoBonusStaticModel
    {
        public int IsReVerify { get; set; }
        public MallReceiptSampleReVerifyTask MallReceiptSampleReVerifyTask { get; set; }
        public long VerifyCount { get; set; }
        public PosTicketBonus PosTicketBonus {  get; set; }
        /// <summary>
        /// 跳转的地址
        /// </summary>
        public string GoUrl {  get; set; }


    }
}
