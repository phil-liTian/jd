using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity.VersionFunc;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// mp后台权限点
    /// </summary>
    public class MpVersionFuncController : ControllerBase
    {
        /// <summary>
        /// 配置商场权限
        /// </summary>
        /// <param name="mallIDsStr"></param>
        /// <param name="mpFunc"></param>
        /// <returns></returns>
        //[HttpGet]
        //public Result SetMpVersionFunc(string  mallIDsStr, MpFuncEnum mpFunc) {
        //    var result = new Result();

        //    if (string.IsNullOrEmpty(mallIDsStr) || mpFunc == 0) { 
        //        result.Code = CodeEnum.Error;
        //        result.Message = "参数有误";
        //        return result;
        //    }
        //    try
        //    {
        //        var mallIDs = mallIDsStr.Split(',').ToList().ConvertAll(o=>long.Parse(o));
        //        MpVersionFuncBusiness.GetInstance.Save(mallIDs, mpFunc);
        //    }
        //    catch (Exception e)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Message = e.Message;
        //    }
        //    return result;
        //}
        ///// <summary>
        ///// 根据商场ID 获取商场的mp版本权限点
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //public Result<List<MpVersionFunc>> GetListByMallID(long mallID) {
        //    var result = new Result<List<MpVersionFunc>>();
        //    var query= MpVersionFuncBusiness.GetInstance.GetListByMallID(mallID);
        //    result.Data = query;
        //    return result;
        //}
    }
}
