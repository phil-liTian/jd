using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business.model
{
    /// <summary>
    /// 商户数据
    /// </summary>
    public class ShopModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商家Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 是否开启口令核销
        /// </summary>
        public bool HasPasswordForVerify { get; set; }

        /// <summary>
        /// 业态ID
        /// </summary>
        public long TypeID { get; set; }
    }

    /// <summary>
    /// 商家业态
    /// </summary>
    public class ShopCommercial
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 查询返回对象数据
    /// </summary>
    public class ShopDataModel
    {
        /// <summary>
        /// 商家列表
        /// </summary>
        public List<ShopModel> data { get; set; }

        /// <summary>
        /// 业态列表
        /// </summary>
        public List<ShopCommercial> data2 { get; set; }

    }

}
