using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class BaseGiftInfoModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string Name { get; set; }
    }
}
