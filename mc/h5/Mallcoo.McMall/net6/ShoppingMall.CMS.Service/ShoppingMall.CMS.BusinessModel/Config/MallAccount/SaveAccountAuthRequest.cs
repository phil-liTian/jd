using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum.Config;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Config
{
    /// <summary>
    /// 账号保存
    /// </summary>
    public class SaveAccountAuthRequest
    {


        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 账号userID
        /// </summary>
        public long AccountUserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 管理模块
        /// </summary>
        public List<BusinessModule> BusinessModule { get; set; }

        /// <summary>
        /// 1 按楼层 2 按店铺
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }


        /// <summary>
        /// 楼层
        /// </summary>
        public List<FloorModel> FloorList { get; set; }
    }


}
