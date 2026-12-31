using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Promotion.Code;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Mall.Enum;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 活动定制
    /// </summary>
    public class ActCustomizedService
    {
        #region 构造

        private readonly PromotionRepo actRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActCustomizedService(PromotionRepo actRepo) 
        {
            this.actRepo = actRepo;
        }
        #endregion

        #region 查询活动列表数据
        /// <summary>
        /// 查询活动列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetActListResponse>> GetActList(GetActListRequest request)
        {
            var result = new MPResponse<GetActListResponse>();
            result.Data = new GetActListResponse();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var dateTime = DateTime.Now;
            if (!string.IsNullOrEmpty(request.StartTime))
            {
                if (!DateTime.TryParse(request.StartTime,out dateTime))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "开始时间有误";
                    return result;
                }
            }
            if (!string.IsNullOrEmpty(request.EndTime))
            {
                if (!DateTime.TryParse(request.EndTime, out dateTime))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "结束时间有误";
                    return result;
                }
            }
            var actTupleItem = await actRepo.GetActList(request: request);
            if (actTupleItem.Item2 > 0)
            {
                result.Data.TotalCount = actTupleItem.Item2;
                result.Data.DataList = new List<GetActListModel>();
                if (actTupleItem.Item1.Count > 0)
                {
                    foreach(var item in actTupleItem.Item1)
                    {
                        var model = new GetActListModel()
                        {
                            ActID = item.ID,
                            Name = item.Name,
                            CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0,
                            CategoryName = item.CategoryName,
                            SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0,
                            SubCategoryName = item.SubCategoryName,
                            IsShowInLine = !item.NotShowInList,
                            Rank = item.Rank,
                            StartTime = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ShowStartTime = item.ShowStartTime.HasValue ? item.ShowStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                            ShowEndTime = item.ShowEndTime.HasValue ? item.ShowEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                            IsNeedSign = item.IsNeedSign,
                            SessionType = (int)item.SessionType,
                            Status = (int)item.Status,
                            ActStage = item.StartTime > DateTime.Now ? 1 : (item.EndTime < DateTime.Now ? 3 : 2)
                        };
                        result.Data.DataList.Add(model);
                    }
                }
            }
            return result;
        }
        #endregion

    }
}
