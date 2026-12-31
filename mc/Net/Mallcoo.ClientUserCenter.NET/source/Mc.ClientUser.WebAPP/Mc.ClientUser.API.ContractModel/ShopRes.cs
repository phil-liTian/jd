using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
   public class ShopRes
   {
        public long ID { get; set; }

        public string Name { get; set; }

        public int BlockID { get; set; }

        public string BlockName { get; set; }

        public string DoorNo { get; set; }

        public string FloorID { get; set; }

        public string FloorName { get; set; }

        public string SubCommercialTypeName { get; set; }
        /// <summary>
        /// 是否可以积分商户
        /// </summary>
        public bool IsBonusShop { get; set; }
        /// <summary>
        /// 是否强单号商户
        /// </summary>
        public bool IsStrongSerialNumberShop { get; set; }
    }
}
