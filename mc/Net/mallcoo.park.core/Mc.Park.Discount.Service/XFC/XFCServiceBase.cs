using Mc.Park.Discount.Service.Util;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class XFCServiceBase : BaseDiscountService
    {
        XFCMemberRightSetRepo xFCMemberRightSetRepo = RepositoryContainer.Resolve<XFCMemberRightSetRepo>();
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        protected async Task<XFCMemberRightRightSet> GetRightSet(long mallID, long parkID)
        {
            var rightsSet = await xFCMemberRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            return rightsSet;
        }

        protected async Task<DZMemberRightUseInfo> GetRightByUID(long mallID, long parkID, long uid)
        {
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.UID == uid && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date);
            return memberRights;
        }

        protected async Task<DZMemberRightUseInfo> GetNormalRight(long mallID, long parkID, long uid)
        {
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.UID == uid && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Status == Park.Enum.Status.Normal);
            return memberRights;
        }

        protected async Task<DZMemberRightUseInfo> GetNormalRightByID(long mallID, long parkID, string id, long uid)
        {
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.ID == id && x.MallID == mallID && x.ParkID == parkID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);
            return memberRights;
        }

        protected async Task InsertModel(DZMemberRightUseInfo model)
        {
            await dzMemberRightUseInfoRepo.InsertAsync(model);
        }

        protected async Task FindAndUpdate(DZMemberRightUseInfo memberRight, XFCMemberRight memberRightConfig)
        {
            MemberRight tempRight = new MemberRight();
            tempRight.CardTypeID = memberRightConfig.CardTypeID;
            tempRight.RightType = memberRightConfig.RightType;
            tempRight.MemberAmount = memberRightConfig.MemberAmount;
            tempRight.MemberTime = memberRightConfig.MemberTime;
            tempRight.MemberLevel = memberRightConfig.MemberLevel;
            await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, tempRight).Set(u => u.UpdateTime, DateTime.Now));
        }

        protected async Task ChangeStatus(string id, Enum.Status status = Enum.Status.Freezed)
        {
            await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(u => u.Status, status).Set(u => u.UpdateTime, DateTime.Now));
        }

        protected async Task<XFCMemberRight> GetCurrentRight(XFCMemberRightRightSet right, long cardTypeID)
        {
            XFCMemberRight memberRightConfig = null;
            DateTime now = DateTime.Now;
            // 排序，按顺序获取
            var listType = right.MemberRights.OrderBy(x => x.TimeType).ToList();
            for (int i = 0; i < listType.Count; i++)
            {
                var item = listType[i];
                memberRightConfig = item.MemberRights.FirstOrDefault(x => x.CardTypeID == cardTypeID);
                if (memberRightConfig != null && (memberRightConfig.MemberAmount > 0 || memberRightConfig.MemberTime > 0))
                {
                    if ((item.TimeType == 1 && now >= item.BeginTime && now <= item.EndTime) ||
                        (item.TimeType == 3 && item.WeekList != null && item.WeekList.Contains((int)now.DayOfWeek)) ||
                        (item.TimeType == 4 && item.WeekList != null && item.WeekList.Contains((int)now.DayOfWeek)))
                    {
                        // 检查时间是否在有效期
                        break;
                    }
                    else if (item.TimeType == 2)
                    {
                        ValidateDateRange validateDateRange = new ValidateDateRange();
                        bool isHoliday = await validateDateRange.IsHolidayByCommon();
                        if (isHoliday)
                        {
                            break;
                        }
                    }
                    else
                    {
                        memberRightConfig = null;
                    }
                }
                else
                {
                    memberRightConfig = null;
                }
            }

            return memberRightConfig;
        }
    }
}
