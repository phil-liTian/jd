using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 用户地址
    /// </summary>
    public class UserAddressResponse
    {
        public List<UserAddressSModel> GetUserAddressList { get; set; }
    }

    /// <summary>
    /// 用户评价
    /// </summary>
    public class UserEvaluateResponse
    {
        public List<UserEvaluateSModel> GetUserEvaluateList { get; set; }
    }

    #region 用户收货地址
    /// <summary>
    /// 用户收货地址
    /// </summary>
    public class UserAddressSModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 省ID
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 是否常用
        /// </summary>
        public bool IsFrequent { get; set; }

        /// <summary>
        /// 是否有效，用于乡镇、街道未选择的情况
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 发票ID
        /// </summary>
        public long InvoiceID { get; set; }
    }
    #endregion

    #region 用户评价
    public class UserEvaluateSModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 点赞来源类型（商家，商品...）
        /// </summary>
        public EvaluateSourceType SourceType { get; set; }

        /// <summary>
        /// 评价类型（赞or踩）
        /// </summary>
        public EvaluateType Type { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }
    }
    #endregion
}
