using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 维保管理
    /// </summary>
    public class MaintenanceRepo : MallBase_OPLog_Repository_Mongo<Maintenance, long>
    {
        #region 维保导入修改 分三种情况

        #region 1、维保状态非缺失情况下仅能修改区域、联系人、联系人手机号
        /// <summary>
        /// 普通修改维保数据
        /// </summary>
        /// <param name="entity">修改的维保数据</param>
        /// <returns></returns>
        public async Task<bool> OrdinaryModify(Maintenance entity)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID);
            var update = Update.Set(nameof(Maintenance.AreaID), entity.AreaID)
                               .Set(nameof(Maintenance.LinkMan), entity.LinkMan)
                               .Set(nameof(Maintenance.Mobile), entity.Mobile);

            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        #endregion

        #region 2、维保状态不是缺失时维保开始时间、到期时间、上线时间不可编辑，其他字段可修改
        /// <summary>
        /// 修改维保数据[可修改维保日期与周期]
        /// </summary>
        /// <param name="entity">修改的维保数据</param>
        /// <returns></returns>
        public async Task<bool> MaintenanceModify(Maintenance entity)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID);
            var update = Update.Set(nameof(Maintenance.AreaID), entity.AreaID)
                               .Set(nameof(Maintenance.MallName), entity.MallName)
                               .Set(nameof(Maintenance.City), entity.City)
                               .Set(nameof(Maintenance.Address), entity.Address)
                               .Set(nameof(Maintenance.StartTime), entity.StartTime)
                               .Set(nameof(Maintenance.EndTime), entity.EndTime)
                               .Set(nameof(Maintenance.OnlineTime), entity.OnlineTime)
                               .Set(nameof(Maintenance.Period), entity.Period)
                               .Set(nameof(Maintenance.LinkMan), entity.LinkMan)
                               .Set(nameof(Maintenance.Mobile), entity.Mobile)
                               .Set(nameof(Maintenance.Email), entity.Email)
                               .Set(nameof(Maintenance.Grade), entity.Grade)
                               .Set(nameof(Maintenance.Renewal), entity.Renewal)
                               .Set(nameof(Maintenance.Maintenancer), entity.Maintenancer)
                               .Set(nameof(Maintenance.Operator), entity.Operator)
                               .Set(nameof(Maintenance.Amount), entity.Amount)
                               .Set(nameof(Maintenance.ActualEndTime), entity.EndTime)
                               .Set(nameof(Maintenance.NextActualEndTime), entity.EndTime)
                               .Set(nameof(Maintenance.NextActualStartTime), entity.EndTime);
            if (entity.Status == MaintenanceStatus.None) {
                update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Normal);
            }
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        #endregion

        #region 3、维保导入商场找不到的情况下为新增
        /// <summary>
        /// 3、维保导入商场找不到的情况下为新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(Maintenance entity)
        {
            try
            {
                await base.InsertAsync(entity);
                if (entity.ID > 0)
                    return true;
                else
                    return false;
            }
            catch
            {
                //唯一索引 说明已经存在了该商场的数据 走修改流程去
                return false;
            }
        }
        #endregion

        #endregion

        #region 查看

        #region 查看单条记录【空缺编辑时用到】
        /// <summary>
        /// 查看单条记录【空缺编辑时用到】
        /// </summary>
        /// <param name="id">唯一编号</param>
        /// <returns></returns>
        public async Task<Maintenance> GetMaintenance(long id)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id);
            return await base.GetAsync(filter: filter);
        }

        #endregion

        #region 查询列表数据
        /// <summary>
        /// 查询列表数据
        /// </summary>
        /// <param name="areaid">区域ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="mallName">商场名称</param>
        /// <param name="isEmergencyDelay">是否紧急延期</param>
        /// <param name="status">维保状态</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<Maintenance>, long>> GetList(string areaid, long? mallId, bool? isEmergencyDelay, MaintenanceStatus? status,DateTime? stopStartTime, DateTime? stopEndTime,int? mallType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (mallId.HasValue && mallId.Value > 0)
            {
                filter = Filter.Eq(nameof(Maintenance.MallID), mallId.Value);
            }
            if (!string.IsNullOrEmpty(areaid))
            {
                filter = filter & Filter.Eq(nameof(Maintenance.AreaID),Convert.ToInt64(areaid));
            }
            if (isEmergencyDelay.HasValue)
            {
                filter = filter & Filter.Eq(nameof(Maintenance.IsEmergencyDelay), isEmergencyDelay.Value);
            }
            if (stopStartTime.HasValue) 
            {
                filter = filter & Filter.Gte(nameof(Maintenance.EndTime), stopStartTime);
            }
            if (stopEndTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(Maintenance.EndTime), stopEndTime.Value.AddDays(1).AddMilliseconds(-1));
            }
            //if (mallType.HasValue) 
            //{
            //    filter = filter & Filter.Eq(nameof(Maintenance.MallType), mallType.Value);
            //}

            if (status.HasValue && (int)status.Value > 0)
            {
                if (status.Value == MaintenanceStatus.Deactivated)
                {
                    //停用时 强制停用也算
                    filter = filter & Filter.Or(Filter.Eq(nameof(Maintenance.Status), status.Value),
                                                Filter.Eq(nameof(Maintenance.IsForcedDisuse), true));
                }
                else if (status.Value == MaintenanceStatus.DueSoon)
                {
                    //即将到期 查询正常的 且 60天内
                    filter = filter & Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal)
                                    & Filter.Gt(nameof(Maintenance.EndTime), DateTime.Now)
                                    & Filter.Lt(nameof(Maintenance.EndTime),DateTime.Now.AddDays(60));
                }
                else if (status.Value == MaintenanceStatus.WaitAudit)
                {
                    //待审核
                    filter = filter & Filter.Eq(nameof(Maintenance.IsForcedDisuse), false) & Filter.Or(Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Expired | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Delayed | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Deactivated | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Normal | (int)MaintenanceStatus.WaitAudit)));
                }
                else
                {
                    filter = filter & Filter.Eq(nameof(Maintenance.Status), status.Value)
                                    & Filter.Eq(nameof(Maintenance.IsForcedDisuse), false);
                }
            }

            filter = filter & Filter.Eq(nameof(Maintenance.MallType), 1);

            var sort = Sort.Descending(nameof(Maintenance.ID));

            var skip = (pageIndex - 1) * pageSize;

            long count = await base.CountAsync(filter: filter);

            var list = await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);

            return new Tuple<List<Maintenance>, long>(list, count);
        }

        #endregion

        #endregion

        #region 操作

        #region 根据MallID修改基础维保信息
        /// <summary>
        /// 根据MallID修改基础维保信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="name">商场名称</param>
        /// <param name="city">城市</param>
        /// <param name="address">地址</param>
        /// <returns></returns>
        public async Task ModifyByMallID(long mallID,string name,string city,string address)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID),mallID);
            var update = Update.Set(nameof(Maintenance.MallName), name)
                               .Set(nameof(Maintenance.City), city)
                               .Set(nameof(Maintenance.Address), address);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 紧急延期
        /// <summary>
        /// 紧急延期
        /// </summary>
        /// <param name="id">维保ID</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public async Task<bool> UrgentExpired(long id, DateTime endTime)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id);
            var update = Update.Set(nameof(Maintenance.EndTime),endTime)
                               .Set(nameof(Maintenance.IsEmergencyDelay),true);
            //.Set(nameof(Maintenance.Status), MaintenanceStatus.Delayed)
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #region 申请续保Or申请延期
        /// <summary>
        /// 申请续保Or申请延期
        /// </summary>
        /// <param name="historyEn">申请历史</param>
        /// <param name="type">申请类型续保Or延期</param>
        /// <returns></returns>
        public async Task<Maintenance> ApplyRenewal(MaintenanceHistory historyEn, int type,string desc,string contractNumber)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), historyEn.MaintenanceID);
            if (type == 1)
            {
                #region 申请续保
                var findEn = await base.GetAsync(filter: filter);
                if (findEn == null)
                {
                    return new Maintenance();
                }
                #region 拼接条件
                filter = filter & Filter.Or(
                      //已过期可续保
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Expired),
                      //已延期可续保
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Delayed),
                      //已停用可续保
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Deactivated),
                      //允许维保到期前一个月进行 延期、续保操作
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal)
                    );
                #endregion

                #region 申请续保
                //申请都需要审核,所以状态得改为待审核
                var update = Update.Set(nameof(Maintenance.NextActualStartTime), historyEn.StartTime)
                                   .Set(nameof(Maintenance.NextActualEndTime), historyEn.EndTime)
                                   .Set(nameof(Maintenance.Desc), desc)
                                   .Set(nameof(Maintenance.ContractNumber), contractNumber);
                if(findEn.Status== MaintenanceStatus.Expired)
                {
                    update = update.Set(nameof(Maintenance.Status), ((int)MaintenanceStatus.Expired | (int)MaintenanceStatus.WaitAudit));
                    return await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                else if (findEn.Status == MaintenanceStatus.Delayed)
                {
                    update = update.Set(nameof(Maintenance.Status), ((int)MaintenanceStatus.Delayed | (int)MaintenanceStatus.WaitAudit));
                    return await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                else if (findEn.Status == MaintenanceStatus.Deactivated)
                {
                    update = update.Set(nameof(Maintenance.Status), ((int)MaintenanceStatus.Deactivated | (int)MaintenanceStatus.WaitAudit));
                    return await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                // 允许维保到期前一个月进行 延期、续保操作
                else if (findEn.Status == MaintenanceStatus.Normal)
                {
                    update = update.Set(nameof(Maintenance.Status), ((int)MaintenanceStatus.Normal | (int)MaintenanceStatus.WaitAudit));
                    return await base.FindOneAndUpdateAsync(filter: filter, update: update);
                }
                else
                {
                    return new Maintenance();
                }
                #endregion

                #endregion
            }
            else
            {
                #region 申请延期
                //已过期可延期
                filter = filter & Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Expired);
                var update = Update.Set(nameof(Maintenance.Status), ((int)MaintenanceStatus.Expired) | (int)MaintenanceStatus.WaitAudit)
                                   .Set(nameof(Maintenance.NextActualEndTime), historyEn.EndTime)
                                   .Set(nameof(Maintenance.Desc), desc)
                                   .Set(nameof(Maintenance.ContractNumber), contractNumber);
                return await base.FindOneAndUpdateAsync(filter: filter, update: update);
                #endregion
            }
        }
        #endregion

        #region 延期Or续保审核

        #region 申请延期审核
        /// <summary>
        /// 申请延期审核
        /// </summary>
        /// <param name="entity">维保实体</param>
        /// <param name="auditResult">审核结果</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ExpiredAudit(Maintenance entity, bool auditResult)
        {
            //必须是已过期且是待审核的[1|2=3,3&1=1];
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID) & Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Expired | (int)MaintenanceStatus.WaitAudit));
            if (auditResult)
            {
                #region 审核通过
                var update = Update.Set(nameof(Maintenance.Status), MaintenanceStatus.Delayed)
                                   .Set(nameof(Maintenance.IsEmergencyDelay), false)
                                   .Set(nameof(Maintenance.EndTime), entity.NextActualEndTime);
                var upEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return new Tuple<bool, string>(upEn != null, "更改延期状态失败");
                #endregion
            }
            else
            {
                #region 审核驳回
                //审核不通过,则还原之前的数据
                var update = Update.Set(nameof(Maintenance.Status), MaintenanceStatus.Expired)
                                   .Set(nameof(Maintenance.NextActualEndTime), entity.ActualEndTime);
                var upEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return new Tuple<bool, string>(upEn != null, "驳回延期状态失败");
                #endregion
            }
        }
        #endregion

        #region 续保审核
        /// <summary>
        /// 续保审核
        /// </summary>
        /// <param name="entity">维保</param>
        /// <param name="auditResult">审核结果【True:通过；False:驳回】</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> MaintenanceAudit(Maintenance entity, bool auditResult)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID);
            //续保可以在多种情况下进行【1、已过期；2、已延期；3、已停用；4、正常但离到期还有一个月】
            var otherFilter = Filter.Or(
                              Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Expired | (int)MaintenanceStatus.WaitAudit)),
                              Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Delayed | (int)MaintenanceStatus.WaitAudit)),
                              Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Deactivated | (int)MaintenanceStatus.WaitAudit)),
                              Filter.Eq(nameof(Maintenance.Status), ((int)MaintenanceStatus.Normal | (int)MaintenanceStatus.WaitAudit))
                );

            filter = filter & otherFilter;

            if (auditResult)
            {
                #region 审核通过
                //审核成功 把开始时间与结束时间都更改为申请的开始、结束时间 并且把状态更改为正常
                var update = Update.Set(nameof(Maintenance.StartTime), entity.NextActualStartTime)
                                   .Set(nameof(Maintenance.EndTime), entity.NextActualEndTime)
                                   .Set(nameof(Maintenance.ActualEndTime), entity.NextActualEndTime)
                                   .Set(nameof(Maintenance.NextActualEndTime), entity.NextActualEndTime)
                                   .Set(nameof(Maintenance.UpdateTime), entity.UpdateTime)
                                   .Set(nameof(Maintenance.Updator), entity.Updator)
                                   .Set(nameof(Maintenance.UpdatorID), entity.UpdatorID)
                                   .Set(nameof(Maintenance.IsEmergencyDelay), false)
                                   .Set(nameof(Maintenance.Status), MaintenanceStatus.Normal);

                var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return new Tuple<bool, string>(findEn != null, "更改状态失败");
                #endregion
            }
            else
            {
                #region 审核驳回
                //审核不通过 把申请时间都还原为申请前的维保结束时间 状态也变为申请之前的状态
                //那么这个时候需要知道该条记录申请之前的状态
                var update = Update.Set(nameof(Maintenance.NextActualStartTime), entity.ActualEndTime)
                                 .Set(nameof(Maintenance.NextActualEndTime), entity.ActualEndTime);
                #region 判断状态
                if (((int)entity.Status & (int)MaintenanceStatus.Expired) == (int)MaintenanceStatus.Expired)
                {
                    update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Expired);
                    var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                    return new Tuple<bool, string>(findEn != null, "驳回返回原有状态失败");
                }
                else if (((int)entity.Status & (int)MaintenanceStatus.Delayed) == (int)MaintenanceStatus.Delayed)
                {
                    update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Delayed);
                    var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                    return new Tuple<bool, string>(findEn != null, "驳回返回原有状态失败");
                }
                else if (((int)entity.Status & (int)MaintenanceStatus.Deactivated) == (int)MaintenanceStatus.Deactivated)
                {
                    update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Deactivated);
                    var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                    return new Tuple<bool, string>(findEn != null, "驳回返回原有状态失败");
                }
                else if (((int)entity.Status & (int)MaintenanceStatus.Normal) == (int)MaintenanceStatus.Normal)
                {
                    update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Normal);
                    var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                    return new Tuple<bool, string>(findEn != null, "驳回返回原有状态失败");
                }
                #endregion

                return new Tuple<bool, string>(false, "当前状态不能被审核");
                #endregion
            }
        }
        #endregion

        #endregion

        #region 强制停用
        /// <summary>
        /// 强制停用
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功Or失败</returns>
        public async Task<bool> ForcedDisuse(long id)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id)
                       & Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal)
                       & Filter.Eq(nameof(Maintenance.IsForcedDisuse), false);
            var update = Update.Set(nameof(Maintenance.IsForcedDisuse), true);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #region 强制开启
        /// <summary>
        /// 强制开启
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功Or失败</returns>
        public async Task<bool> ForcedOpening(long id)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id)
                        //& Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal) 停用、已过期的启用不了，这里改成让启用
                        & Filter.Eq(nameof(Maintenance.IsForcedDisuse), true);
            var update = Update.Set(nameof(Maintenance.IsForcedDisuse), false);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #region 是否让关联维保开始时间
        /// <summary>
        /// 是否让关联维保开始时间
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="isRelationStartTime">维保是否不关联开始时间【false:关联;True:不关联】</param>
        /// <returns></returns>
        public async Task<bool> ModifyRelationStartTime(long mallID, bool isRelationStartTime)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID), mallID);
            var update = Update.Set(nameof(Maintenance.IsNotRelationStartTime),isRelationStartTime);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #endregion

        /// <summary>
        /// 更新商场状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallStatus"></param>
        /// <param name="mallType"></param>
        /// <returns></returns>
        public async Task<bool> UpdateMallStatus(long id, Status mallStatus,int mallType, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id);

            var update = Update.Set(nameof(Maintenance.MallStatus), mallStatus)
                               .Set(nameof(Maintenance.MallType), mallType)
                               .Set(nameof(Maintenance.UpdatorID), updatorID)
                               .Set(nameof(Maintenance.Updator), updator)
                               .Set(nameof(Maintenance.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        /// <summary>
        /// 修改维保时间
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallStatus"></param>
        /// <param name="mallType"></param>
        /// <returns></returns>
        public async Task<Maintenance> ModifyMaintenance(long id, DateTime startTime, DateTime endTime, DateTime onlineTime,long updatorID,string updator)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), id);

            var update = Update.Set(nameof(Maintenance.StartTime), startTime)
                               .Set(nameof(Maintenance.EndTime), endTime)
                               .Set(nameof(Maintenance.ActualEndTime), endTime)
                               .Set(nameof(Maintenance.OnlineTime), onlineTime)
                               .Set(nameof(Maintenance.UpdatorID), updatorID)
                               .Set(nameof(Maintenance.Updator), updator)
                               .Set(nameof(Maintenance.UpdateTime), DateTime.Now);
            if (endTime>DateTime.Now) {
                update = update.Set(nameof(Maintenance.Status), MaintenanceStatus.Normal);
            }
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn;
        }

        /// <summary>
        /// 修改维保商场状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallStatus"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Maintenance> ModifyMaintenanceMallStatus(long mallID, Status mallStatus, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID), mallID);

            var update = Update.Set(nameof(Maintenance.MallStatus), mallStatus)
                               .Set(nameof(Maintenance.UpdatorID), updatorID)
                               .Set(nameof(Maintenance.Updator), updator)
                               .Set(nameof(Maintenance.UpdateTime), DateTime.Now);
         
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn;
        }

        /// <summary>
        /// 修改维保商场状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallStatus"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Maintenance> ModifyMaintenanceMallType(long mallID, int MallType, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID), mallID);

            var update = Update.Set(nameof(Maintenance.MallType), MallType)
                               .Set(nameof(Maintenance.UpdatorID), updatorID)
                               .Set(nameof(Maintenance.Updator), updator)
                               .Set(nameof(Maintenance.UpdateTime), DateTime.Now);

            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn;
        }

        /// <summary>
        /// 同步维保签约区域
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="areaID"></param>
        /// <returns></returns>
        public async Task<Maintenance> ModifyAreaID(long mallID, long areaID)
        {
            var filter = Filter.Eq(nameof(Maintenance.MallID), mallID);

            var update = Update.Set(nameof(Maintenance.AreaID), areaID);

            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn;
        }
    }
}
