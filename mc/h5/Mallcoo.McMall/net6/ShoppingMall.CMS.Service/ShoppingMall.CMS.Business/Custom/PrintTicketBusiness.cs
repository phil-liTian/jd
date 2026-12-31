using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 更新订单数据
    /// </summary>
    public class PrintTicketBusiness
    {
        #region GetInstance

        private static Lazy<PrintTicketBusiness> _instance = new Lazy<PrintTicketBusiness>(() => new PrintTicketBusiness());
        public static PrintTicketBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();
        /// <summary>
        /// 打印小票任务
        /// </summary>
        PrintTicketTaskRepository printTicketRep => RepositoryContainer.Resolve<PrintTicketTaskRepository>();
        #endregion

        #region 查询大于42942的记录数据
        public void Execute(long id)
        {
            var orderList = customOrderRep.GeGteIDList(id);
            if(orderList!=null && orderList.Count>0)
            {
                foreach(var item in orderList)
                {
                    var isExists = printTicketRep.IsExists(item.ID);
                    if(!isExists)
                    {
                        customOrderRep.UpdateReprint(id: item.ID);
                    }
                }
            }
        }
        #endregion

    }
}
