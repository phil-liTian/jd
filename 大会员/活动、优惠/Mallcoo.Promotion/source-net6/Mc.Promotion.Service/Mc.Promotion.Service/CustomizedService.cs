using Mc.Mall.Code;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 定制接口
    /// </summary>
    public class CustomizedService
    {
        #region 仓储
        /// <summary>
        /// 活动仓储
        /// </summary>
        private readonly ActivityRepo activityRepo;

        public CustomizedService(ActivityRepo activityRepo)
        {
            this.activityRepo = activityRepo;
        }
        #endregion

        #region 查询活动列表
        /// <summary>
        /// 获取活动列表【下拉选择使用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDropDownActivityListResponse> GetChoiceActivityList(GetDropDownActivityListRequest request)
        {
            var result = new GetDropDownActivityListResponse();
            if(request == null || request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var actList = await activityRepo.GetHYActivityList(mallID:request.MallID,shopID:request.ShopID);
            if(actList != null && actList.Count > 0)
            {
                result.Data = new List<GetDropDownActivityListModel>();
                foreach (var act in actList)
                {
                    result.Data.Add(new GetDropDownActivityListModel()
                    {
                        ActID = act.ID,
                        Name = act.Name,
                        StartTime = act.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EndTime = act.EndTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }) ;
                }
            }
            return result;
        }
        #endregion

        #region 查询活动详细
        /// <summary>
        /// 查询活动详细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="huiForeEndUrl"></param>
        /// <returns></returns>
        public async Task<GetHYActivityByIDResponse> GetActByID(GetHYActivityByIDRequest request,string huiForeEndUrl)
        {
            var result = new GetHYActivityByIDResponse();
            if (request == null || request.MallID < 1 || request.ShopID < 1 || request.ActID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var actEn = await activityRepo.GetHYActivityByID(actID: request.ActID);
            if(actEn == null || actEn.ID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(actEn.MallID != request.MallID || actEn.ShopID != request.ShopID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data = new GetHYActivityByIDModel()
            {
                Name = actEn.Name,
                ShopName = actEn.ShopName,
                CategoryName = actEn.CategoryName,
                SubCategoryName = actEn.SubCategoryName,
                StartTime = actEn.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = actEn.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Url = string.Format(huiForeEndUrl, actEn.MallID, actEn.ID),
                IsNeedSign = actEn.IsNeedSign,
                SignStartTime = (actEn.IsNeedSign && actEn.SignStartTime.HasValue)? actEn.SignStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):"",
                SignEndTime = (actEn.IsNeedSign && actEn.SignEndTime.HasValue) ? actEn.SignEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
            };

            return result;
        }
        #endregion

    }
}
