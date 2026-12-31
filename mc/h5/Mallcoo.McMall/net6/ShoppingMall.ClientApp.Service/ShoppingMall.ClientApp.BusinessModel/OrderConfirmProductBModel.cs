using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 订单确认商品信息
    /// </summary>
    public class OrderConfirmProductBModel
    {
        /// <summary>
        /// 商品项目
        /// </summary>
        public Product Product { get; set; }
        public ProductExpand ProductExpand { get; set; }

        /// <summary>
        /// 商品Sku
        /// </summary>
        public Tuple<ProductSpec, ProductSpecExpenses> ProductSpec { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 运费实体列表
        /// </summary>
        public List<OrderConfirmDeliverBModel> DeliverBModelList { get; set; }

        /// <summary>
        /// 图片Url
        /// </summary>
        public string ImgUrl { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public string BackupField2 { get; set; }

        /// <summary>
        /// 分销人编码
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 渠道码（目前为卓越导购屏 渠道码）
        /// </summary>
        public string ChannelCode { get; set; }

        /// <summary>
        /// 渠道来源类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 商品是否需要预约
        /// </summary>
        public bool PrePickUp { get; set; }

        /// <summary>
        /// 提货地点
        /// </summary>
        public List<PickUpConfigModel> PickUpList { get; set; }



        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderConfirmProductBModel()
        {
            DeliverBModelList = new List<OrderConfirmDeliverBModel>();
            ChannelType = ChannelTypeEnum.DGP;
        }
    }


    /// <summary>
    /// 动态表单处理
    /// </summary>
    public class ProductTemplate
    {
        public ProductTemplate()
        {
            Inputs = new List<InputModel>();
            GameTplPreviewList = new List<GameTplPreviewModel>();
        }

        /// <summary>
        /// 展示类型
        /// </summary>
        public ClientShowType ShowType { get; set; }    

        /// <summary>
        /// 动态表单
        /// </summary>
        public List<InputModel> Inputs { get; set; }

        /// <summary>
        /// 是否有区服
        /// </summary>
        public bool IsServiceArea { get; set; }

        /// <summary>
        /// 游戏区服信息
        /// </summary>
        public List<GameTplPreviewModel> GameTplPreviewList { get; set; }


    }


    public class GameTplPreviewModel {
        /// <summary>
        /// 第一个游戏名称
        /// </summary>
        public string ChargeGame { get; set; }

        /// <summary>
        /// 游戏列表，用于存储多个游戏名称
        /// </summary>
        public GameListModel GameList { get; set; }
    }


    public class GameListModel
    {
        /// <summary>
        /// 区
        /// </summary>
        public List<ChargeRegionModel> ChargeRegion { get; set; }

        /// <summary>
        /// 服
        /// </summary>
        public List<ChargeServerModel> ChargeServer { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeTypeModel> ChargeType { get; set; }
    }

    /// <summary>
    /// 游戏 区信息
    /// </summary>
    public class ChargeRegionModel
    {

        /// <summary>
        /// 区名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 服
        /// </summary>
        public List<ChargeServerModel> ChargeServer { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeTypeModel> ChargeType { get; set; }
    }


    /// <summary>
    /// 游戏服信息
    /// </summary>
    public class ChargeServerModel
    {
        /// <summary>
        /// 区名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeTypeModel> ChargeType { get; set; }
    }

    /// <summary>
    /// 充值类型
    /// </summary>
    public class ChargeTypeModel
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Code { get; set; }

    }

    /// <summary>
    /// 表单
    /// </summary>
    public class InputModel
    {
        /// <summary>
        /// 元素类型,代表输入框
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 属性名称：ChargeAccount
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 标识名称，一般放在充值账号输入框前或输入框内做提示使用
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public string SortId { get; set; }
    }


    /// <summary>
    /// 提货地点
    /// </summary>
    public class PickUpConfigModel
    {
        /// <summary>
        /// 自提点数据ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 自提详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }
    }

    /// <summary>
    /// 卡密信息
    /// </summary>
    public class CardModel
    {

        /// <summary>
        /// 卡类型 0 普通卡密 1 二维码  2 短链
        /// </summary>
        public int CardType { get; set; }

        /// <summary>
        /// 卡编号
        /// </summary>
        public string CardNumber { get; set; }
        /// <summary>
        /// 卡编号
        /// </summary>
        public string CardPwd { get; set; }

        /// <summary>
        /// 卡密有效期 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string CardDeadline { get; set; }
    }
}
