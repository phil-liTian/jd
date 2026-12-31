using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.AppStore.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 判断商场购买的插件是否可以使用【单商场】
        /// </summary>
        internal const string IsMallPluginGranted = "MallPlugin/IsMallPluginGranted";

        /// <summary>
        /// 判断商场购买的插件是否可以使用【多商场】
        /// </summary>
        internal const string IsMallListPluginGranted = "MallPlugin/IsMallListPluginGranted";

        /// <summary>
        /// 我的应用
        /// </summary>
        internal const string GetMyPluginList = "MallPlugin/GetMyPluginList";

        /// <summary>
        /// 我的订单
        /// </summary>
        internal const string GetMyPluginOrderList = "MallPlugin/GetMyPluginOrderList";

        /// <summary>
        /// 查询轮播图
        /// </summary>
        /// <returns></returns>
        internal const string GetScrollPicture = "Plugin/GetScrollPicture";

        /// <summary>
        /// 查询插件列表
        /// </summary>
        internal const string GetPluginList = "Plugin/GetPluginList";

        /// <summary>
        /// 查询插件列表v2
        /// </summary>
        internal const string GetPluginListV2 = "Plugin/GetPluginListV2";

        /// <summary>
        /// 查询插件详情
        /// </summary>
        internal const string GetPluginDetail = "Plugin/GetPlugin";

        /// <summary>
        /// 单个服务商所有的插件
        /// </summary>
        internal const string GetPluginListByDeveloper = "Plugin/GetPluginListByDeveloper";

        /// <summary>
        /// 申请入驻
        /// </summary>
        internal const string ApplyEnter = "Plugin/ApplyEnter";

        /// <summary>
        /// 获取基础信息
        /// </summary>
        internal const string GetBasicConfig = "PluginV2/GetBasicConfig";

        /// <summary>
        /// 获取插件列表
        /// </summary>
        internal const string GetPluginV2List = "PluginV2/GetPluginV2List";

        /// <summary>
        /// 新增联系人
        /// </summary>
        internal const string AddContactInfo = "ContactInfo/AddContactInfo";

        /// <summary>
        /// 插件详情列表
        /// </summary>
        internal const string GetMallPluginListByID = "MallPlugin/GetMallPluginListByID";

        /// <summary>
        /// 查询插件商场是否购买，返回购买过的插件列表
        /// </summary>
        internal const string GetListByPids = "MallPlugin/GetMallPluginListByPids";

        /// <summary>
        /// 获取商场插件详情
        /// </summary>
        internal const string GetMallPluginDetail = "MallPlugin/GetMallPluginDetail";


    }
}
