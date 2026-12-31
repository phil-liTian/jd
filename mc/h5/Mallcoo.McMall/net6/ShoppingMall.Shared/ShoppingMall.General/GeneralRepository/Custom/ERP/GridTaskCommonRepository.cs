using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.Custom.ERP
{
  
    /// <summary>
    /// erp 网格确认占有与 释放任务
    /// </summary>
    public class GridTaskCommonRepository : ShoppingMallCustomBaseRep_Mongo<GridTask, long>
    {
    }
}
