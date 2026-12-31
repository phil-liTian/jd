using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.SCActivityItem
{
    /// <summary>
    /// 获取补差 关联营销活动
    /// </summary>
    public interface ISCActivityItem
    {
        /// <summary>
        /// 获取子活动
        /// </summary>
        /// <param name="request"></param>
        void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels);

        /// <summary>
        /// 获取补差活动 关联 营销活动
        /// </summary>
        void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList);

        /// <summary>
        /// 获取补差活动 关联 营销活动参与的商户或商品
        /// </summary>
        void GetRefItemList(SCRefShopRequest request,Dictionary<long,SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList);
    }
}
