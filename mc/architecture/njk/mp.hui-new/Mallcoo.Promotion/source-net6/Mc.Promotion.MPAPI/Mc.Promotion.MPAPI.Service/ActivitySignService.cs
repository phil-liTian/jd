using Mc.Mall.Entity;
using Mc.Promotion.Code;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 报名记录
    /// </summary>
    public class ActivitySignService
    {
        #region 构造
        private readonly ActivitySignRepo activitySignRepo;
        public ActivitySignService(ActivitySignRepo activitySignRepo)
        {
            this.activitySignRepo = activitySignRepo;
        }
        #endregion

        #region 报名记录列表
        /// <summary>
        /// 报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<MPResponse<GetSignListResponse>> GetSignList(GetSignListRequest request)
        {
            var result = new MPResponse<GetSignListResponse>();
            var model = new GetSignListResponse();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var signTuple = await activitySignRepo.GetMySignList(request: request);
            model.TotalCount = signTuple.Item2;
            if (signTuple.Item1 != null && signTuple.Item1.Count > 0)
            {
                var signList = new List<GetSignListModel>();
                foreach(var item in signTuple.Item1)
                {
                    signList.Add(ChangeSignModel(item));
                }
                model.DataList = signList;
                var lastEn = signTuple.Item1.LastOrDefault() ?? new PromotionSign();
                model.PageID = lastEn.ID;
            }
            result.Data = model;
            return result;
        }
        #endregion

        #region 转换报名记录数据
        /// <summary>
        /// 转换报名记录数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private GetSignListModel ChangeSignModel(PromotionSign model)
        {
            var signModel = new GetSignListModel()
            {
                MallID = model.MallID,
                ActID = model.PromotionID,
                SignID = model.ID,
                UserName = model.UserName,
                UserMobile = ServiceUtil.GetShowMobile(model.Mobile),
                AuditStatus = model.AuditStatus,
                SignTime = model.SignTime.ToString("yyyy-MM-dd HH:mm:ss"),
                SessionStartTime = model.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                SessionEndTime = model.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss")
            };
            if(!model.AuditStatus.HasValue || model.AuditStatus.Value == Mall.Enum.AuditStatus.NoNeedAudit)
            {
                if (model.IsConsumed)
                {
                    signModel.ShowStatus = 3;
                }
                else
                {
                    signModel.ShowStatus = 2;
                }
            }
            else if(model.AuditStatus.Value == Mall.Enum.AuditStatus.NotAudit)
            {
                signModel.ShowStatus = 1;
            }
            else if(model.AuditStatus.Value == Mall.Enum.AuditStatus.AuditYes)
            {
                if (model.IsConsumed)
                {
                    signModel.ShowStatus = 3;
                }
                else
                {
                    signModel.ShowStatus = 2;
                }
            }
            return signModel;
        }

        #endregion
    }
}
