using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 商户信息DTO
    /// </summary>
    public class ShopResponse
    {
        public List<ShopSModel> SohpSModelList { get; set; }
    }
    public class ShopSModel
    {
        /// <summary>
        /// 商户主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户电话
        /// </summary>
        public string Telphone { get; set; }

        //     商铺和楼层多对多关系列表
        public List<ShopFloorModel> ShopFloorList { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }

        public string PinYin { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商户头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商户跟用户的距离（单位：千米）
        /// </summary>
        public double DistanceForUser { get; set; }

        /// <summary>
        /// 是否展示营业资质
        /// </summary>
        public bool ShowQualify { get; set; }

        public Status Status { get; set; }

        #region 商户客服

        /// <summary>
        /// 是否开启商户客服（true：开启，false：关闭）
        /// </summary>
        public bool OpenShopService { get; set; }

        /// <summary>
        /// 商户客服电话
        /// </summary>
        public string ServiceTel { get; set; }

        /// <summary>
        /// 客服图片
        /// </summary>
        public string ServicePhoto { get; set; }

        /// <summary>
        /// 客服标题
        /// </summary>
        public string ServiceTitle { get; set; }

        /// <summary>
        /// 企业微信客服， 有值则展示，与 OpenShopService字段无关
        /// </summary>
        public string QyWxKfUrl { get; set; }
        #endregion

        /// <summary>
        /// 0 不打烊 不暂不营业 1 打烊 2 暂不营业
        /// </summary>
        public int CloseType { get; set; }

        /// <summary>
        /// 营业时间描述
        /// </summary>
        public string OpenTime { get; set; }


        /// <summary>
        /// 商品上架数量
        /// </summary>
        public long OnSaleProductCount { get; set; }
    }

    public class ShopFloorModel
    {
        //
        // 摘要:
        //     是否删除
        public bool DelLoc;
        //
        // 摘要:
        //     铺位号
        public string DoorNo;
        //
        // 摘要:
        //     楼层系统id
        public int FloorID;
        //
        // 摘要:
        //     所在楼层
        public string FloorName;
        //
        // 摘要:
        //     室内定位坐标X
        public double InnerLocationX;
        //
        // 摘要:
        //     室内定位坐标Y
        public double InnerLocationY;
        //
        // 摘要:
        //     平面图中区域ID
        public string MapAreaID;

        //
        // 摘要:
        //     初始化默认值
        public ShopFloorModel() { }
    }
}
