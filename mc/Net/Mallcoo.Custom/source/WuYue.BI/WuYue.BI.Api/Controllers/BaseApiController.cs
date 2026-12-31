using Mc.CacheEntity;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.Api.Filter;
using WuYue.BI.ContractModel;
using ResponseModel = WuYue.BI.ContractModel.ResponseModel;

namespace WuYue.BI.Api.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    //[Cors]
    [BiConfig]
    [CheckLogin]
    [CheckMallIDs]
    public class BaseApiController : ApiController
    {
        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// cms后台账户
        /// </summary>
        public CMSUserSModel CMSUser { get; set; }

        /// <summary>
        /// 当前账户可显示的MallId列表
        /// </summary>
        public List<long> ShowMallIDList { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BaseApiController()
            : base()
        {
        }

        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null)
        {
            ResponseModel result = new ResponseModel();
            result.Code = 0;
            result.Message = ex != null ? ex.Message : "未知异常";
            return result;
        }

        //public async Task<bool> CanDownload(long uid,string tableName)
        //{
        //    // 缓存处理
        //    string redisKey = WuYue_BI_Download_CE.GetKey(uid,tableName);
        //    var redisModel = await RedisServiceClient.CacheInstance.GetAsync<WeiXinMemberCardActivateUrl_CE>(redisKey);
        //    if (redisModel == null)// 查数据库
        //    {
        //        result = await weixinService.GetWeiXinMemberCardConfigAsync(mallID, card_id);
        //        if (result != null)
        //        {
        //            // 添加缓存 5分钟
        //            RedisServiceClient.CacheInstance.Set<WeiXinMemberCardActivateUrl_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardConfigModel, WeiXinMemberCardActivateUrl_CE>(result), TimeSpan.FromMinutes(5));
        //        }
        //    }
        //    else
        //    {
        //        result = Mc.Util.ModelConverter.ConvertObject<WeiXinMemberCardActivateUrl_CE, WeiXinMemberCardConfigModel>(redisModel);
        //    }
        //    return result;
        //}

        /// <summary>
        /// 获取当前账号可显示的MallID
        /// </summary>
        /// <returns></returns>
        public virtual async Task LoadShowMallIds()
        {
            //ShowMallIDList = new List<long>() { 10653 };
            //return;
            var allList = await Service.MP.ParkingMPService.GetAllWYMallIDs();
            if (CMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ShowMallIDList = allList;
            }
            else
            {
                ShowMallIDList = CMSUser.MallIDList?.Intersect(allList).ToList();
            }
        }

        /// <summary>
        /// 检查MallIds，为空则填充账号权限下的所有可显示MallIDs
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected async Task CheckMallIds(ContractModel.MP.BaseBIAPIRequest request)
        {
            //if (request.MallIDs == null || request.MallIDs.Count == 0 || request.MallIDs[0] == 0)
            //{
            //    request.MallIDs = await GetShowMallIds();
            //}
            if (request.MallIDs == null)
            {
                request.MallIDs = new List<long>();
            }
            CheckMallIds(request.MallIDs);

        }
        /// <summary>
        /// 检查MallIds，为空则填充账号权限下的所有可显示MallIDs
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected async Task<bool> CheckMallIds(ContractModel.PageRequestModel request)
        {
            //if (request.MallIDs == null || request.MallIDs.Count == 0 || request.MallIDs[0] == 0)
            //{
            //    request.MallIDs = await GetShowMallIds();
            //}
            if (request.MallID.HasValue && request.MallID.Value != 0)
            {
                if (CheckMallId(request.MallID.Value))
                {
                    request.MallIDs = new List<long>() { request.MallID.Value };
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (request.MallIDs == null)
                {
                    request.MallIDs = new List<long>();
                }
                CheckMallIds(request.MallIDs);
            }
            return true;
        }

        /// <summary>
        /// 检查MallIds，为空则填充账号权限下的所有可显示MallIDs
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        protected async Task<List<long>> CheckMallIds(List<long> mallIds)
        {
            var _mallids = ShowMallIDList;
            if (mallIds == null)
            {
                mallIds = _mallids;
            }
            else if (mallIds.Count == 0 || mallIds[0] == 0)
            {
                mallIds.Clear();
                mallIds.InsertRange(0, _mallids);
            }
            else
            {
                var __mallIds = mallIds.Intersect(_mallids).ToList();
                mallIds.Clear();
                mallIds.InsertRange(0, __mallIds);
            }
            return mallIds;
        }

        /// <summary>
        /// 检查是否有权限查看指定MallID的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        protected bool CheckMallId(long mallId)
        {
            if (CMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return true;
            }
            if (CMSUser.MallIDList != null && CMSUser.MallIDList.Contains(mallId))
            {
                return true;
            }
            return false;
        }
    }
}
