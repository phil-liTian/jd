using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.API.Filter;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.ContractModel.MP;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
{
    [RoutePrefix("Mall")]
    public class MallController : BaseAPIController
    {

        /// <summary>
        /// MP商场列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("allmalllist")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public Mc.Mall.Service.ContractModel.GetMallListResponse AllMallList()
        {
            return Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mc.Mall.Service.ContractModel.GetMallListRequest
            {
                MallIDList = CMSUser.MallIDList
            });
        }

        [Route("MallList")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueWeChat_MallList)]
        public async Task<MallListResponse> GetMallList(MallInfoListRequest request)
        {
            //return new MallListResponse()
            //{
            //    Data = new List<MallListItemModel>()
            //    {
            //       new MallListItemModel(){ MallID = 10653,MallName="青浦吾悦广场"},
            //       new MallListItemModel(){ MallID = 10654,MallName="海口吾悦广场"},
            //       new MallListItemModel(){ MallID = 10656,MallName="长春吾悦广场"},
            //       new MallListItemModel(){ MallID = 10658,MallName="武进吾悦广场"},
            //       new MallListItemModel(){ MallID = 10673,MallName="镇江吾悦广场"},
            //       new MallListItemModel(){ MallID = 10675,MallName="张家港吾悦广场"},
            //       new MallListItemModel(){ MallID = 10677,MallName="永利吾悦广场"},
            //       new MallListItemModel(){ MallID = 10679,MallName="吴江吾悦广场"},
            //       new MallListItemModel(){ MallID = 10681,MallName="桐乡吾悦广场"},
            //       new MallListItemModel(){ MallID = 10683,MallName="嵊州吾悦广场"},
            //       new MallListItemModel(){ MallID = 10685,MallName="如皋吾悦广场"},
            //    }
            //};
            return await MallInfoService.GetMallList(request);
        }

        [Route("WYMallList")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<WYMallListResponse> GetWYMallList()
        {
            return await MallInfoService.GetWYMallList();
        }

        [Route("GetMall")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueWeChat_MallList)]
        public async Task<MallInfoResponse> GetMall(MallInfoRequest request)
        {
            return await MallInfoService.GetMall(request);
        }

        [Route("SaveMall")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueWeChat_MallList)]
        public async Task<ResponseModel> SaveMall(MallInfoRequest request)
        {
            try
            {
                await MallInfoService.SaveMall(request, CMSUser);
            }
            catch (Exception ex)
            {
                return new ResponseModel() { Code = 0, Message = ex.Message };
            }
            return new ResponseModel() { Code = 1 };
        }

        [HttpPost]
        [Route("userinfo")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public UserInfoResponse GetUserInfo()
        {
            return new UserInfoResponse()
            {
                Data = new UserInfoModel()
                {
                    UserName = CMSUser.NickName
                }
            };
        }

        [Route("AllAppList")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<WYMallListResponse> GetAllAppList()
        {
            return await MallInfoService.GetWYMallList();
        }
    }
}
