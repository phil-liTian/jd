using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class MallCardTypeModel
    {
        /// <summary>
        ///卡样类别
        /// </summary>
        public long ID;

        /// <summary>
        ///卡样类别
        /// </summary>
        public string Name;

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
    }
}
