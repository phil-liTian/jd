using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 操作记录相关 Controller
    /// </summary>
    public class RecordController : BaseApiController
    {
        /// <summary>
        /// 通过商场ID+渠道ID查询最新的批量改价比例设置记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result GetPriceScaleByMallID(long mallID,long channelID, ScaleType scaleType=ScaleType.Point)
        {
            return RecordBusiness.GetInstance.GetPriceScaleByMallID(mallID,channelID, scaleType);
        }

        /// <summary>
        /// 获取渠道所有调价比例
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        [HttpPost]
        public Result GetMallPriceScale(long mallID, long channelID)
        {
            return RecordBusiness.GetInstance.GetMallPriceScale(mallID, channelID);
        }
    }
}