using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.BatchCustom
{
    /// <summary>
    /// 批量下单开票任务
    /// </summary>
    public class BCOrderInvoiceTaskRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderInvoiceTask, long>
    {
        public void SaveTask(BCOrderInvoiceTask entity)
        {
            try
            {
                this.Insert(entity);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
