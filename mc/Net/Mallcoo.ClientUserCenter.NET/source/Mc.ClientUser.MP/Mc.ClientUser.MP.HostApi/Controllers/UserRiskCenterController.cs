using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Globalization;
using System.Linq;
using ResponseModel = Mc.ClientUser.Service.ContractModel.ResponseModel;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
	[MallPermission]
	public class UserRiskCenterController : BaseApiController
	{
        UserRiskCenterDisposeConfigRepo userRiskCenterDisposeConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserRiskCenterDisposeConfigRepo>();
        
        #region 处置配置

        /// <summary>
        /// 获取当前商场下所有的处置配置（按场景平铺）
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.UserRiskCenterDisposeConfig)]
        public async Task<UserRiskCenterDisposeConfigGetResponse> GetList(UserRiskCenterDisposeConfigGetRequest request)
		{
            var response = new UserRiskCenterDisposeConfigGetResponse();

            if (request == null || request.MallID <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return response;
            }

            var list = await userRiskCenterDisposeConfigRepo.GetListAsync(
                x => x.MallID == request.MallID && x.Status == Status.Normal);

            var model = new UserRiskCenterDisposeConfigGetModel();
            model.Items = (list ?? new List<UserRiskCenterDisposeConfig>()).Select(x => new UserRiskCenterDisposeConfigDto
            {
                ID = x.ID,
                MallID = x.MallID,
                Scene = x.Scene,
                IsEnable = x.IsEnable,
                EnableStartTime = x.EnableStartTime,
                EnableEndTime = x.EnableEndTime,
                DispositionRules = x.DispositionRules?.Select(r => new UserRiskCenterDisposeConfigRuleItem
                {
                    RiskLevel = r.RiskLevel,
                    Action = r.Action
                }).ToList() ?? new List<UserRiskCenterDisposeConfigRuleItem>(),
                LossAmount = x.LossAmount
            }).ToList();

            response.Data = model;
            return response;
        }

        /// <summary>
        /// 保存处置配置（按MallID+Scene场景保存，每个场景仅一条配置）
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.UserRiskCenterDisposeConfig)]
        public async Task<ResponseModel> SaveConfig(PostUserRiskCenterDisposeConfigRequest request)
		{
            var response = new ResponseModel();

            if (request == null || request.MallID <= 0 || request.Scene <= 0)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return response;
            }

            DateTime? EnableStartTime = null;
            if (string.IsNullOrWhiteSpace(request.EnableStartTime))
            {
                EnableStartTime = null;
            }
            else if (DateTime.TryParseExact(
                request.EnableStartTime,
                "yyyy/MM/dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate))
            {
                EnableStartTime = parsedDate;
            }
            else
            {
                // 处理无效格式：抛出异常或记录日志
                throw new ArgumentException("EnableStartTime 格式无效，应为 yyyy-MM-dd HH:mm:ss");
            }

            DateTime? EnableEndTime = null;
            if (string.IsNullOrWhiteSpace(request.EnableEndTime))
            {
                EnableEndTime = null;
            }
            else if (DateTime.TryParseExact(
                request.EnableEndTime,
                "yyyy/MM/dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate))
            {
                EnableEndTime = parsedDate;
            }
            else
            {
                // 处理无效格式：抛出异常或记录日志
                throw new ArgumentException("EnableEndTime 格式无效，应为 yyyy-MM-dd HH:mm:ss");
            }

            // 查询是否已有该商场+场景的配置
            var existing = await userRiskCenterDisposeConfigRepo.GetAsync(
                x => x.MallID == request.MallID && x.Scene == request.Scene && x.Status == Status.Normal);

            if (existing != null)
            {
                // 更新
                var entityOld = existing.ToBsonDocument();
                existing.IsEnable = request.IsEnable;
                existing.EnableStartTime = EnableStartTime;
                existing.EnableEndTime = EnableEndTime;

                existing.DispositionRules = request.DispositionRules?.Select(r => new Entity.Bonus.UserRiskCenterDisposeConfigItem
                {
                    RiskLevel = r.RiskLevel,
                    Action = r.Action
                }).ToList();
                existing.LossAmount = request.LossAmount;
                existing.UpdatorID = CurrentUID;
                existing.Updator = CurrentUName;
                existing.UpdateTime = DateTime.Now;

                await userRiskCenterDisposeConfigRepo.UpdateAsync(
                    x => x.ID == existing.ID, existing, entityOld);
            }
            else
            {
                // 新增
                var entity = new UserRiskCenterDisposeConfig
                {
                    MallID = request.MallID,
                    Scene = request.Scene,
                    IsEnable = request.IsEnable,
                    EnableStartTime = EnableStartTime,
                    EnableEndTime = EnableEndTime,
                    DispositionRules = request.DispositionRules?.Select(r => new Entity.Bonus.UserRiskCenterDisposeConfigItem
                    {
                        RiskLevel = r.RiskLevel,
                        Action = r.Action
                    }).ToList(),
                    LossAmount = request.LossAmount,
                    CreatorID = CurrentUID,
                    Creator = CurrentUName,
                    UpdatorID = CurrentUID,
                    Updator = CurrentUName
                };

                await userRiskCenterDisposeConfigRepo.InsertAsync(entity);
            }

            return response;
        }

        #endregion

    }
}