using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Models;
using Mc.Tuan.MP.WebSite.Models.Model;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers.Api
{
    public class GroupApiController : BasicApiController
    {

        /// <summary>
        /// 获取拼单列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGroupOrderListResponse> GetGroupOrderList(GetGroupOrderListRequest request)
        {
            var result = new GetGroupOrderListResponse()
            {
                Code = 1,
                Data = new List<GetGroupOrderListModel>(),
                Count = 0
            };

            //获取进件工单列表
            var tuple = await OrderBusiness.GetGroupOrderList(request.MallID, request.BeginTime, request.EndTime, request.OpenBeginTime, request.OpenEndTime, request.GoodsName, request.Id, request.Mobile, request.MasterPriceType, request.FoundGroupWay, request.GroupStatus, request.PageIndex, request.PageSize);

            GetGroupOrderListModel model;

            var desensitizationModel = IsHasOperatePermission();

            if (tuple != null && tuple.Item1 != null && tuple.Item1.Count > 0)
            {
                result.Count = tuple.Item2;
                foreach (var item in tuple.Item1)
                {
                    model = new GetGroupOrderListModel();
                    model.ID = item.ID;
                    model.MallId = item.MallId;
                    model.Mobile = Util.CommonBLL.ReplaceWithSpecialChars((string.IsNullOrEmpty(item.Mobile) ? "--" : item.Mobile), 3, 4, isReplace: desensitizationModel.IsSMobile);
                    model.NickName = Util.CommonBLL.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: desensitizationModel.IsNickName);
                    model.OfferedNumber = item.OfferedNumber;
                    model.OpenGroupTime = item.OpenGroupTime == DateTime.MinValue ? "--" : item.OpenGroupTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.TuanId = item.TuanId;
                    model.FoundGroupSuccessTime = item.FormSuccessTime == DateTime.MinValue ? "--" : item.FormSuccessTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.FoundGroupWayDesc = item.FoundGroupWay.HasValue ? item.FoundGroupWay.GetDescription() : "--";
                    model.GoodsName = item.TuanName;
                    model.GroupOrderId = "PT" + item.ID.ToString().PadLeft(8, '0');
                    model.GroupPeopleNumber = item.GroupPeopleNumber;
                    model.GroupStatusDesc = item.GroupStatus.GetDescription();
                    model.HasMasterPriceDesc = item.HasMasterPriceType.HasValue ? item.HasMasterPriceType.GetDescription() : "--";
                    result.Data.Add(model);
                }
            }
            return result;
        }
        private DesensitizationModel IsHasOperatePermission(bool isExport = false)
        {
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            bool isNickName = false;

            var cmsUser = Identity.CMSUser;
            if (cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                var isDeclare = false;
                if (isExport)
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldExport)
                    {
                        isDeclare = true;
                    }
                }
                else
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldQuery)
                    {
                        isDeclare = true;
                    }
                }
                if (isDeclare)
                {
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                    {
                        isSName = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                    {
                        isSIdCardNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                    {
                        isSMobile = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                    {
                        isSHomeAddress = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                    {
                        isSEmail = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                    {
                        isSCarNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                    {
                        isNickName = true;
                    }
                }
            }
            return new DesensitizationModel
            {
                IsSName = isSName,
                IsSIdCardNumber = isSIdCardNumber,
                IsSMobile = isSMobile,
                IsSHomeAddress = isSHomeAddress,
                IsSEmail = isSEmail,
                IsSCarNumber = isSCarNumber,
                IsNickName = isNickName
            };
        }
    }
}
