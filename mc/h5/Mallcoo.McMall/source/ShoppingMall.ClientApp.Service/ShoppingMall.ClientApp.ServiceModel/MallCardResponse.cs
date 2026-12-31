using Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class MallCardResponse
    {
        public List<MallCardSModel> MallCardSModelList { get; set; }
    }
    public class MallCardSModel {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡号id (会员编号)
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }

    }
}
