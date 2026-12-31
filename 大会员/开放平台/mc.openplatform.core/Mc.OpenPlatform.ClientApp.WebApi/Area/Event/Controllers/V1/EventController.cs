using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Event;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Promotion;
using Mc.OpenPlatform.ClientApp.Service.Promotion;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Event.Controllers.V1
{
    /// <summary>
    /// 活动优惠接口
    /// </summary>
    [Route("Event/v1")]
    public class EventController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 活动优惠服务
        /// </summary>
        private static PromotionService promService = new PromotionService();


        #endregion

        /// <summary>
        /// 获取活动优惠列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<EventModel>>> GetList([FromBody]GetEventListParam param)
        {
            var result = new APIResponse<List<EventModel>>();
            result.Data = new List<EventModel>();
            
            if (param == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            result = await promService.GetEventList(basicInfo.MallID, 1, param.PageIndex, param.PageSize);
            if (result.Code != (int)ClientCode.Success)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }

            //int code = (int)ClientCode.Fail;
            //APIResponse<List<PromotionModel>> promListRes = null;
            //switch (param.EventType)
            //{
            //    case EventType.Activity:
            //        promListRes = await promService.GetList(mallID: basicInfo.MallID, usedForType: Mc.Mall.Enum.PromotionUsedForType.Activity, pageIndex: param.PageIndex, pageSize: param.PageSize);
            //        code = promListRes.Code;
            //        break;
            //    case EventType.Promotion:
            //        promListRes = await promService.GetList(mallID: basicInfo.MallID, usedForType: Mc.Mall.Enum.PromotionUsedForType.Promotion, pageIndex: param.PageIndex, pageSize: param.PageSize);
            //        code = promListRes.Code;
            //        break;
            //    default:
            //        break;
            //}
            //if (code != (int)ClientCode.Success)
            //{
            //    result.Code = (int)ClientCode.Fail;
            //    result.Message = ClientCode.Fail.Description();
            //    return result;
            //}

            //if (promListRes.Data.Any())
            //{
            //    foreach (var x in promListRes.Data)
            //    {
            //        EventModel elModel = new EventModel
            //        {
            //            ID = x.ID,
            //            Name = x.Name,
            //            Photo = x.Photo,
            //            SubTitle = x.SubTitle,
            //            StartTime = x.StartTime,
            //            EndTime = x.EndTime,
            //            PublishStartTime = x.PublishStartTime,
            //            PublishEndTime = x.PublishEndTime,
            //            State = x.State
            //        };
            //        result.Data.Add(elModel);
            //    }
            //}
            //result.Code = (int)ClientCode.Success;
            return result;
        }

        /// <summary>
        /// 获取活动优惠列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<EventDetailModel>> GetDetail([FromBody]GetEventParam param)
        {
            var result = new APIResponse<EventDetailModel>();
            if (param == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            result = await promService.GetEvent(param.ID, basicInfo.MallID);
            if (result.Code != (int)ClientCode.Success)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
            return result;
        }
    }
}
