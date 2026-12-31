using Mc.Mall.Enum;
using ShoppingMall.Enum.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config.MallAccount
{
    /// <summary>
    /// 商场账号管理
    /// </summary>
    public class MallAccountConfigModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 账号userID
        /// </summary>
        public long AccountUserID { get; set; }


        /// <summary>
        /// 联系人 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 显示姓名或昵称 
        /// </summary>

        public string Name { get; set; }

        /// <summary>
        /// 1 按楼层 2 按店铺
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 业务模块
        /// </summary>
        public List<string> BusinessModuleList { get; set; }

        /// <summary>
        /// 业务模块
        /// </summary>
        public List<BusinessModule> BusinessModules { get; set; }

        /// <summary>
        /// 管理楼层
        /// </summary>
        public List<string> FloorList { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public List<int> FloorIDList { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 商户集合
        /// </summary>
        public List<string> ShopList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 更新时间
        /// </summary>
        public string UpdateTime { get; set; }

    }
}
