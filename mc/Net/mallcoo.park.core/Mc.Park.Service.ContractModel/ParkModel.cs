using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Enum;
namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 车场
    /// </summary>
    public class ParkModel: ParkBaseModel
    {
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 收费标准
        /// </summary>
        public string FeeTips { get; set; }

        /// <summary>
        /// 车场地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 缴费说明
        /// </summary>
        public string PayDesc { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Tel { get; set; }

        /// <summary>
        ///  停车活动
        /// </summary>
        public string Ad { get; set; }

        /// <summary>
        /// 停车功能按钮集合
        /// </summary>
        public List<ParkingBtn> ParkingButtonList { get; set; }

        /// <summary>
        /// 是否使用一维码新页面
        /// </summary>
        public bool IsUseNewPageBarcode { get; set; }

        /// <summary>
        /// 是否使用二维码新页面
        /// </summary>
        public bool IsUseNewPageQrcode { get; set; }

        /// <summary>
        /// 扫码缴费页模板
        /// </summary>
        public List<ParkPageTemplate> Templates { get; set; }

        /// <summary>
        /// 是否支持在线支付
        /// </summary>
        public bool IsSupportOnlinePay { get; set; }

        /// <summary>
        /// 缴费查询方式 (0:输入车牌号，1:磁卡，2:二维码小票，3:条形码小票)
        /// </summary>
        public int PaymentSearchType { get; set; }

        /// <summary>
        /// 记车位方式 （0:蓝牙，1:视频, 2:车位号）
        /// </summary>
        public int RemeberSpaceType { get; set; }

        /// <summary>
        /// 是否支持发票申请
        /// </summary>
        public bool IsForInvoice { get; set; }

        /// <summary>
        /// 费用详情页样式
        /// </summary>
        public bool PaymentStyle { get; set; }

        /// <summary>
        /// 引导注册会员的推广语
        /// </summary>
        public string RegisterGuide { get; set; }

        /// <summary>
        /// 车场首页Logo
        /// </summary>
        public string ParkIndexLogo { get; set; }

        /// <summary>
        /// Logo跳转地址
        /// </summary>
        public string ParkIndexLogoHref { get; set; }

        /// <summary>
        /// 是否显示车位信息
        /// </summary>
        public bool IsShowParkLocation { get; set; }

        /// <summary>
        /// 寻车跳转地址
        /// </summary>
        public string CarLocationUrl { get; set; }

        /// <summary>
        /// 是否显示引导绑车
        /// </summary>
        public bool? IsShowCarBindGuide { get; set; }
        /// <summary>
        /// 默认省市区
        /// </summary>
        public string DefaultProvince { get; set; }

        /// <summary>
        /// 是否支持港澳台
        /// </summary>
        public bool IsSupportSpecailRegion { get; set; }
    }

    public class GetParkDetailRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long ParkID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}";
        }
    }

    public class GetParkRequest : RequestModel, ISearchKey
    {
        public long ParkID { get; set; }
        public string GetSearchKey()
        {
            return $"{ParkID}";
        }
    }


    public class GetParkIDResponse : ResponseModel<long>
    {

    }
    public class GetParkIDRequest : RequestModel
    {
        public long MallID { get; set; }
        public string ParkCode { get; set; }
    }

    public class GetParkResponse : ResponseModel<ParkModel>
    {

    }

    public class ParkConfig
    {
        public long ParkID { get; set; }

        public string ParkFeeSupplier { get; set; }
    }

    public class GetParkConfigResponse : ResponseModel<List<ParkConfig>>
    {

    }

    public class GetParkListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetParkListResponse : ResponseModel<List<ParkModel>>
    {

    }

    /// <summary>
    /// 停车场功能按钮
    /// </summary>
    public class ParkingBtn
    {
        /// <summary>
        /// 按钮链接
        /// </summary>
        public string ButtonUrl { get; set; }

        /// <summary>
        /// 按钮名称
        /// </summary>
        public string ButtonDefaultName { get; set; }

        /// <summary>
        /// 按钮显示名称
        /// </summary>
        public string ButtonShowName { get; set; }

        /// <summary>
        /// 按钮的小图标
        /// </summary>
        public string ButtonIcon { get; set; }

        /// <summary>
        /// 按钮排序权重
        /// </summary>
        public int ButtonSort { get; set; }

        /// <summary>
        /// 按钮是否使用
        /// </summary>
        public bool IsUsed { get; set; }

        /// <summary>
        /// 停车功能按钮类型
        /// </summary>
        public ParkingBuutonType ParkingButtonType { get; set; }

        /// <summary>
        ///功能
        /// </summary>
        public ParkingButtonDictModel Function { get; set; }

        /// <summary>
        /// 二级功能
        /// </summary>
        public ParkingButtonDictModel SubFunction { get; set; }

    }

    /// <summary>
    /// 车场配置页
    /// </summary>
    public class ParkPageTemplate
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }
    }

    public class ParkingButtonDictModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name;

    }

    public class RemoveTokenCacheRequest
    {
        public string key { get; set; }
        public string timestamp { get; set; }
        public string sign { get; set; }
        public string cachekey { get; set; }
        public bool isRemove { get; set; }
    }
}
