using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class OrderRecordedController : BaseApiController
    {
        #region 新版海信推送任务列表
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Result<List<OrderRecorded>, long> OrListBySearch(PostSalesSearch search)
        {
            return OrderRecordedBusiness.GetInstance.GetList(search);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Result Send()
        {
            return OrderRecordedBusiness.GetInstance.Send();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result SendSingle(string id)
        {
            return OrderRecordedBusiness.GetInstance.SendSingle(id);
        }
        #endregion

        #region 2.0良食局推送任务列表
        /// <summary>
        /// 
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<List<PostSalesTask>, long> OrListBySearch_lsj(PostSalesSearch search)
        {
            return OrderRecordedBusiness.GetInstance.GetList_lsj(search);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result SendSingle_lsj(string id)
        {
            return OrderRecordedBusiness.GetInstance.SendSingle_lsj(id);
        }
        #endregion
    }
}