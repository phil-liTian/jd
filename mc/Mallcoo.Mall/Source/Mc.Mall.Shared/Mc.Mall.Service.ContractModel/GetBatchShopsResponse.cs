using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据商场ID集合，商户ID集合获取其对应的商户基本信息 出参
    /// </summary>
    public class GetBatchShopsResponse
    {
        /// <summary>
        /// 根据商场ID集合，商户ID集合获取其对应的商户基本信息
        /// </summary>
        public List<GetBatchShopsResModel> GetBatchShopsResModelList;
    }


    /// <summary>
    /// 根据商户ID集合获取其对应的商户列表 Model
    /// </summary>
    public class GetBatchShopsResModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName;

        /// <summary>
        /// 商户集合
        /// </summary>
        public List<GetBatchShopInfo> ShopList;
    }

    /// <summary>
    /// 根据商户ID集合获取其对应的商户基本信息 Model
    /// </summary>
    public class GetBatchShopInfo
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID;

        /// <summary>
        /// 商户名
        /// </summary>
        public string Name;

        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode;

        /// <summary>
        /// 商户Logo
        /// </summary>
        public string ShopLogo;
        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address;
        /// <summary>
        /// 业态ID
        /// </summary>
        public int TypeID { get; set; }

        /// <summary>
        /// 业态名
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status Status { get; set; }
    }
}
