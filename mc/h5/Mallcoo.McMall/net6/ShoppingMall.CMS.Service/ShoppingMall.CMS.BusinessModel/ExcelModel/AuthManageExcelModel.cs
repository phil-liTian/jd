using Mc.Mall.Enum;
using ShoppingMall.Enum.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    public class AuthManageExcelModel : ExcelModelBase
    {

        [ExcelField("账号", 0)]
        public string Account { get; set; }


        [ExcelField("联系电话", 1)]
        public string Mobile { get; set; }


        [ExcelField("姓名/昵称", 2)]
        public string Name { get; set; }

        [ExcelField("业务模块", 3)]
        public string BusinessModuleDesc { get; set; }


        [ExcelField("管理楼层", 4)]
        public string FloorList { get; set; }


        [ExcelField("管理店铺", 5)]
        public string ShopDesc { get; set; }


        [ExcelField("操作时间", 6)]
        public string UpdateTime { get; set; }


        [ExcelField("操作人", 7)]
        public string Updator { get; set; }


        [ExcelField("状态", 8)]
        public string Status { get; set; }
    }
}
