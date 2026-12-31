using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.SCActivityItem
{
    /// <summary>
    /// 补差活动 获取关联营销活动 工厂
    /// </summary>
    public class SCActivityItemFactory
    {
        #region GetInstance
        private static Lazy<SCActivityItemFactory> _instance = new Lazy<SCActivityItemFactory>(() => new SCActivityItemFactory());

        public static SCActivityItemFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 获取补差活动 关联 营销活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="list"></param>
        /// <param name="SCActivityModels"></param>
        public void GetItem(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> SCActivityModels)
        {
            var services = GetService();
            if (services == null)
            {
                return;
            }
            foreach (var service in services)
            {
                service.GetItemList(request, list, SCActivityModels);
            }
        }

        /// <summary>
        /// 获取补差活动 关联 营销活动下拉列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="dataList"></param>
        public void GetItemSelect(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            var services = GetService();
            if (services == null)
            {
                return;
            }
            foreach (var service in services)
            {
                service.GetSelectData(request, dataList);
            }
        }

        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {
            var services = GetService();
            if (services == null)
            {
                return;
            }
            foreach (var service in services)
            {
                service.GetRefItemList(request, scShopRateDic, scSkuRateDic, scRefShopList, scRefSkuList);
            }
        }

        /// <summary>
        /// 获取所有service
        /// </summary>
        /// <returns></returns>
        private List<ISCActivityItem> GetService()
        {
            var types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.IsClass && t.GetInterfaces().Contains(typeof(ISCActivityItem)));
            List<ISCActivityItem> list = new List<ISCActivityItem>();
            foreach (var t in types)
            {
                var service = Activator.CreateInstance(t) as ISCActivityItem;
                list.Add(service);
            }
            return list;
        }
    }
}
