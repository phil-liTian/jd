using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    /// <summary>
    /// 获取酒窖列表
    /// </summary>
    public class GetWineCellarListResponse
    {
        /// <summary>
        /// 酒窖信息
        /// </summary>
        public List<WineCellarSModel> WineCellars;

        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServiceTime { get; set; }
    }


    /// <summary>
    /// 获取酒窖详情
    /// </summary>
    public class GetWineCellarDetailResponse
    {
        /// <summary>
        /// 酒窖信息
        /// </summary>
        public WineCellarSModel wineCellar;

       
    }

    /// <summary>
    /// 获取酒窖详情接口
    /// </summary>
    public class GetWineCellarDetailModel: GetWineCellarDetailResponse
    {
        /// <summary>
        /// 用户收货地址
        /// </summary>
        public OrderConfirmUserAddressSModel UserAddressModel { get; set; }

    }

    /// <summary>
    /// 续费订单
    /// </summary>
    public class RenewOrderSModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }


        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 续费单号
        /// </summary>
        public string ReOrderNo { get; set; }

        /// <summary>
        /// 续费月 12月就是一年
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// 续费金额
        /// </summary>
        public double PayPrice { get; set; }

        /// <summary>
        /// 续费数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 续费单状态
        /// </summary>
        public ReOrderStatus ReOrderStatus { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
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
    }

    /// <summary>
    /// 寄送
    /// </summary>
    public class CellarDeliveryDetailSModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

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
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 收货时间
        /// </summary>
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 发货数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 配送状态
        /// </summary>
        public int DeliveryStatus { get; set; }

        /// <summary>
        /// 配送状态描述
        /// </summary>
        public string DeliveryStatusDesc { get; set; }


        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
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

        /// <summary>
        /// 是否可以取消
        /// </summary>
        public bool CanCancel { get; set; }

        /// <summary>
        /// 是否可以修改定制信息
        /// </summary>
        public bool CanUpdCustomize { get; set; }

        /// <summary>
        /// 是否可以修改物流信息
        /// </summary>
        public bool CanUpdAddress { get; set; }

        #region 定制信息


        /// 酒体
        /// </summary>
        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string Relish { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WinesLabelName { get; set; }
        /// <summary>
        /// 寄语主题
        /// </summary>
        public string WinesTitle { get; set; }

        /// <summary>
        /// 私定人名称 预览图
        /// </summary>
        public string WineTitlePreImg { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WinesContent { get; set; }

        /// <summary>
        /// 寄语内容 预览图
        /// </summary>
        public string WinesContentPreImg { get; set; }
        #endregion
    }


    /// <summary>
    /// 转赠记录
    /// </summary>
    public class GiftRecordSModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 转赠码，要求全局唯一
        /// </summary>
        public string GiftCode { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 转赠者 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 转赠人 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 转赠人头像
        /// </summary>
        public string SenderAvatar { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 转赠对象UID
        /// </summary>
        public long GiftUID { get; set; }
        
        /// <summary>
        /// 转赠对象UserName
        /// </summary>
        public string GiftUserName { get; set; }

        /// <summary>
        /// 转赠对象Avator
        /// </summary>
        public string GiftUserAvatar { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public GiftStatus GiftStatus { get; set; }

        /// <summary>
        /// 转赠状态描述
        /// </summary>
        public string GiftStatusDesc { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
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
    }


    /// <summary>
    /// 转库订单
    /// </summary>
    public class ChangeOrderSModel
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 存储方式
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 新存储方式
        /// </summary>
        public string NewDepositName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }


        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 续费单号
        /// </summary>
        public string ReOrderNo { get; set; }

        /// <summary>
        /// 续费月 12月就是一年
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// 续费金额
        /// </summary>
        public double PayPrice { get; set; }

        /// <summary>
        /// 续费数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 续费单状态
        /// </summary>
        public ReOrderStatus ReOrderStatus { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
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

        /// <summary>
        /// 转库前窖藏时长
        /// </summary>
        public string DepositDuration { get; set; }
    }

}
