using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.Client
{
    public class APIUrl
    {
        /// <summary>
        /// 获取集团信息
        /// </summary>
        internal const string GetGroupInfo = "group/getGroupInfo";

        /// <summary>
        /// 获取集团列表-用于下拉列表
        /// </summary>
        internal const string GetGroupBriList = "group/getGroupBriList";

        /// <summary>
        /// 获取集团列-分页
        /// </summary>
        internal const string GetGroupList = "group/getGroupList";

        /// <summary>
        /// 商场业态-下拉列表
        /// </summary>
        internal const string GetCategoryBriList = "mall/category/getCategoryBriList";

        /// <summary>
        /// 商场业态-分页
        /// </summary>
        internal const string GetCategoryList = "mall/category/getCategoryList";

        /// <summary>
        /// 新增商场业态
        /// </summary>
        internal const string AddCategory = "mall/category/addCategory";

        /// <summary>
        /// 更新商场业态
        /// </summary>
        internal const string UpdateCategory = "mall/category/updateCategory";

        /// <summary>
        /// 获取商场配置
        /// </summary>
        internal const string GetMallConfig = "mall/config/getMallConfig";

        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        internal const string GetInterMobileCode = "mall/config/getInterMobileCode";

        /// <summary>
        /// 获取商场信息
        /// </summary>
        internal const string GetMallInfo = "mall/getMallInfo";

        /// <summary>
        /// 分页查询商场列表
        /// </summary>
        internal const string GetMallList = "mall/getMallList";

        /// <summary>
        /// 分页查询商场列表-复杂查询
        /// </summary>
        internal const string GetMallFlxList = "mall/getMallFlxList";

        /// <summary>
        /// 查询商场列表（用于下拉列表）
        /// </summary>
        internal const string GetMallBriList = "mall/getMallBriList";

        /// <summary>
        /// 查询商场列表（不分页，支持ID查询）
        /// </summary>
        internal const string GetMallSimList = "mall/getMallSimList";

        /// <summary>
        /// 更新商场信息
        /// </summary>
        internal const string UpdateMallInfo = "mall/updateMallInfo";

        /// <summary>
        /// 创建商场工单
        /// </summary>
        internal const string AddMallApplication = "mall/addMallApplication";

        /// <summary>
        /// 商场街区列表
        /// </summary>
        internal const string GetBlockList = "mall/ext/getBlockList";

        /// <summary>
        /// 商场楼层列表
        /// </summary>
        internal const string GetFloorList = "mall/ext/getFloorList";

        /// <summary>
        /// 商场公共设施列表
        /// </summary>
        internal const string GetFacilityList = "mall/ext/getFacilityList";

        /// <summary>
        /// 批量获取商家配置信息
        /// </summary>
        internal const string GetShopConfigList = "shop/config/getShopConfigList";

        /// <summary>
        /// 获取商家详情信息
        /// </summary>
        internal const string GetShopInfo = "shop/getShopInfo";

        /// <summary>
        /// 分页查询商家列表
        /// </summary>
        internal const string GetShopList = "shop/getShopList";

        /// <summary>
        /// 分页查询商家列表-复杂查询
        /// </summary>
        internal const string GetShopFlxList = "shop/getShopFlxList";

        /// <summary>
        /// 查询商家列表（下拉列表）
        /// </summary>
        internal const string GetShopBriList = "shop/getShopBriList";

        /// <summary>
        /// 查询商家列表（不分页，支持ID查询）
        /// </summary>
        internal const string GetShopSimList = "shop/getShopSimList";

        /// <summary>
        /// 修改商家信息
        /// </summary>
        internal const string UpdateShopInfo = "shop/updateShopInfo";

        /// <summary>
        /// 新增商家
        /// </summary>
        internal const string AddShop = "shop/addShop";

        /// <summary>
        /// 同步商户进件信息【资质信息】
        /// </summary>
        internal const string UpdateShopQualify = "shop/updateShopQualify";


    }
}
