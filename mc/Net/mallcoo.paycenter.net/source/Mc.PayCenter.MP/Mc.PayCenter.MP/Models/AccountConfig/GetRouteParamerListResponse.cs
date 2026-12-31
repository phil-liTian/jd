using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 获取路由参数
    /// </summary>
    public class GetRouteParamerListResponse : ResponseModelOld<GetRouteParamerListModel>
    {

    }


    public class GetRouteParamerListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long RuleId { get; set; }

        /// <summary>
        /// 参数值 
        /// </summary>
        public List<RouteParamer> Paramers { get; set; }
    }
}