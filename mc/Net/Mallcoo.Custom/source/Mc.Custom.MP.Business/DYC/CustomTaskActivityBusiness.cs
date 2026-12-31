using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.DYC
{
    public class CustomTaskActivityBusiness : BaseBusiness
    {
        AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private MLong_CustomRepostory<CustomTaskActivity> CustomTaskActivityRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomTaskActivity>>();
        private MLong_CustomRepostory<ActivityCompleted> ActivityCompletedRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ActivityCompleted>>();
        private MLong_CustomRepostory<CustomTaskSchedule> CustomTaskScheduleRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomTaskSchedule>>();


        public async Task<Tuple<List<CustomTaskActivity>, long>> GetTaskActivity(long mallid, string ActivityName, int? status, DateTime? begin, DateTime? end, int pageIndex = 1, int pageSize = 10)
        {
            Expression<Func<CustomTaskActivity, bool>> where = x => x.MallID == mallid && x.IsDel == false;
            if (!string.IsNullOrEmpty(ActivityName))
            {
                where = where.And(x => x.Name.Contains(ActivityName));
            }
            if (status.HasValue)
            {
                where = where.And(x => x.PublishStatus == status.Value);
            }
            if (begin.HasValue && end.HasValue)
            {
                where = where.And(x => x.ActivityBegin >= begin.Value && x.ActivityBegin < end.Value);
            }
            return await CustomTaskActivityRepository.TupleList(where, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<(string, bool)> SaveCustomTaskActivity(CustomTaskActivity entity)
        {
            entity = DefaultVal<CustomTaskActivity>(entity);
            entity.SubTasks.ForEach(async x =>
            {
                if (string.IsNullOrEmpty(x.Id))
                {
                    x.Id = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(CustomTaskActivity), "SubtaskId", entity.MallID);
                }
                //if(x.TaskType.Type == Enum.DYC.TaskType.NotProgressBar && x.TaskType.NeedInit)
                //{
                //    x.TaskType.End = x.TaskType.End.Value.AddDays(1).AddSeconds(-1);
                //}
            });
            entity.ActivityEnd = entity.ActivityEnd.Value.AddDays(1).AddSeconds(-1);
            if (entity.ID > 0)
            {
                var dbentity = await CustomTaskActivityRepository.GetAsync(x => x.ID == entity.ID);
                entity.CreateTime = dbentity.CreateTime;
                entity.Creator = dbentity.Creator;
                entity.CreatorID = dbentity.CreatorID;
                entity.ActivityNo = dbentity.ActivityNo;
                if (dbentity.ActivityStatus == 1)
                {
                    if (dbentity.PublishStatus == 0)
                    {
                        try
                        {
                            entity.CouponRuleList = await ChangeCoupon(dbentity.CouponRuleList, entity.CouponRuleList, entity.MallID, dbentity.ActivityNo, entity.Name, 37);
                        }
                        catch (Exception ex)
                        {
                            return ($"修改失败:{ex.Message}", false);
                        }
                        await CustomTaskActivityRepository.FindOneAndUpdateAsync(x => x.MallID == entity.MallID && x.ID == entity.ID, entity);
                        return ("修改成功", true);
                    }
                    else
                    {
                        return ("请先禁用该活动", false);
                    }
                }
                return ("该活动无法修改", false);
            }
            else
            {
                entity.ActivityNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(CustomTaskActivity), "ActivityNo", entity.MallID);
                try
                {
                    if (entity.CouponRuleList.Count > 0)
                    {
                        entity.CouponRuleList = await ChangeCoupon(new List<Entity.PutInCoupon>(), entity.CouponRuleList, entity.MallID, entity.ActivityNo, entity.Name, 37);
                    }
                }
                catch (Exception ex)
                {
                    return ($"修改失败:{ex.Message}", false);
                }
                await CustomTaskActivityRepository.InsertAsync(entity);
                return ("保存成功", true);
            }
        }

        public async Task<(string, bool)> changeStatus(long id, int status)
        {
            if (id <= 0)
            {
                return ("请求数据错误", false);
            }
            var dbdetail = await CustomTaskActivityDetail(id);
            if (dbdetail.Item2)
            {
                var dbentity = dbdetail.Item1;
                dbentity = DefaultVal<CustomTaskActivity>(dbentity);
                if (dbentity.PublishStatus == 0 && status == 1)
                {
                    dbentity.PublishStatus = status;

                }
                else if (dbentity.PublishStatus == 1 && status == 0)
                {
                    dbentity.PublishStatus = status;
                }
                else
                {
                    return ($"当前已是{dbentity.txtPublishStatus}", false);
                }
                await CustomTaskActivityRepository.UpdateOneAsync(x => x.ID == dbentity.ID, dbentity);
                return ("", true);
            }
            else
            {
                return ("活动不存在", false);
            }
        }

        public async Task<(string, bool)> DeleteCustomTaskActivity(long Id)
        {
            var result = await CustomTaskActivityDetail(Id);
            if (result.Item2 && result.Item1.ActivityStatus == 1 && result.Item1.PublishStatus == 0)
            {
                result.Item1.IsDel = true;
                result.Item1.CouponRuleList = new List<Entity.PutInCoupon>();
                var delresult = await SaveCustomTaskActivity(result.Item1);
                if (delresult.Item2)
                {
                    return ("删除成功", true);
                }
                else
                {
                    return ($"删除失败：{delresult.Item1}", false);
                }
            }
            else
            {
                return ("当前状态无法删除", false);
            }
        }

        public async Task<(CustomTaskActivity, bool)> CustomTaskActivityDetail(long id)
        {
            var entity = await CustomTaskActivityRepository.GetAsync(x => x.ID == id && x.IsDel == false);
            if (entity != null)
            {
                return (entity, true);
            }
            else
            {
                entity = new CustomTaskActivity();
                return (entity, false);
            }
        }


        public async Task<Tuple<List<ActivityCompleted>, long>> ActivityCompletedList(long mallid, long ActivityId, string CardNO, string Mobile, Mc.Custom.Enum.DYC.TaskStatus? ActivityCompletedStatus, bool? IsReceive, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<ActivityCompleted, bool>> where = x => x.ActivityId == ActivityId && x.MallID == mallid;
            if (!string.IsNullOrEmpty(CardNO))
            {
                where = where.And(x => x.CardNo.Contains(CardNO));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                where = where.And(x => x.Mobile.Contains(Mobile));
            }
            if (ActivityCompletedStatus.HasValue)
            {
                where = where.And(x => x.ActivityCompletedStatus == ActivityCompletedStatus);
            }
            if (IsReceive.HasValue)
            {
                where = where.And(x => x.IsReceive == IsReceive.Value);
            }
            return await ActivityCompletedRepository.TupleList(where, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<Tuple<List<CustomTaskSchedule>, long>> CustomTaskScheduleList(long Mallid, long ActivityId, string Mobile, string SubTaskName, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<CustomTaskSchedule, bool>> where = x => x.ActivityId == ActivityId && x.MallID == Mallid;
            if (!string.IsNullOrEmpty(Mobile))
            {
                where = where.And(x => x.Mobile.Contains(Mobile));
            }
            if (!string.IsNullOrEmpty(SubTaskName))
            {
                where = where.And(x => x.SubTaskName.Contains(SubTaskName));
            }
            return await CustomTaskScheduleRepository.TupleList(where, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }
    }
}
