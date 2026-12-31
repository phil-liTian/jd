using ShoppingMall.Enum.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config.MallAccount
{
    /// <summary>
    /// 获取商场账号配置
    /// </summary>
    public class GetAccountConfigRequest:PageBase
    {
        public long MallID { get; set; }

        public string Account { get; set; }
        public string Mobile { get; set; }
        public string NickName { get; set; }
        public BusinessModule BusinessModule { get; set; }
        public int? FloorID { get; set; }
        public int? Status { get; set; }
    }
}
