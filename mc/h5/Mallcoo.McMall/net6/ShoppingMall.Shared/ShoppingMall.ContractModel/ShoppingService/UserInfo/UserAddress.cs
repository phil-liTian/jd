using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.UserInfo
{
    /// <summary>
    /// 根据ID获取用户地址请求
    /// </summary>
    public class UserAddressGetOneByIDRequest: SignBaseRequest
    {
        /// <summary>
        /// 用户地址ID
        /// </summary>
        public long UserAddressID { get; set; }
    }

    /// <summary>
    /// 根据用户UID获取所有用户地址请求
    /// </summary>
    public class UserAddressGetListByUIDRequest : SignBaseRequest
    {
        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }
    }

    /// <summary>
    /// 用户地址返回DTO
    /// </summary>
    public class UserAddressResponse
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
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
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
        /// 所属乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 所属乡镇、街道名称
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

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion
    }

    /// <summary>
    ///  用户地址列表返回DTO
    /// </summary>
    public class UserAddressListResponse
    {
        public List<UserAddressResponse> UserAddressList { get; set; }

        public UserAddressListResponse()
        {
            UserAddressList = new List<UserAddressResponse>();
        }
    }
}
