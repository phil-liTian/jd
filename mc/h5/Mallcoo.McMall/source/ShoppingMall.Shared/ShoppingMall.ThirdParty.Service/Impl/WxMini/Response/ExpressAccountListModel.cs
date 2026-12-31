using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Response
{
    /// <summary>
    /// 获取所有绑定的物流账号
    /// </summary>
    public class ExpressAccountListModel:BaseResponse
    {


        /// <summary>
        /// 快递公司数量
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 账号列表
        /// </summary>
        public List<AccountModelList> list { get; set; }
    }

    public class AccountModelList {
        /// <summary>
        /// 快递公司 ID
        /// </summary>
        public string delivery_id { get; set; }

        /// <summary>
        /// 绑定状态
        /// </summary>
        public int status_code { get; set; }


        /// <summary>
        /// 支持的服务类型
        /// </summary>
        public List<ExpressServiceType> service_type { get; set; }
    }
}
