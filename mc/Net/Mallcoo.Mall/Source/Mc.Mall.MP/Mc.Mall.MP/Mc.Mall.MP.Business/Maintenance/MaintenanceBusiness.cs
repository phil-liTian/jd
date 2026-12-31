using Mc.BI.Library.Repository;
using Mc.BI.Library.Service;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.Index;
using Mc.Mall.ViewModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 维保业务
    /// </summary>
    public class MaintenanceBusiness
    {
        #region 仓储
        /// <summary>
        /// 维保主表仓储
        /// </summary>
        private MaintenanceRepo maintenanceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }

        /// <summary>
        /// 基础数据
        /// </summary>
        private static BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }

        /// <summary>
        /// 维保历史
        /// </summary>
        private MaintenanceHistoryRepo historyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceHistoryRepo>();
            }
        }

        /// <summary>
        /// 商场
        /// </summary>
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        /// <summary>
        /// TotalStatsRepository
        /// </summary>
        private MainTenanceService mainTenanceService => RepositoryContainer.Resolve<MainTenanceService>();
        private MaintenanceBusiness maintenanceBiz => RepositoryContainer.Resolve<MaintenanceBusiness>();

        #endregion

        #region 编辑数据
        /// <summary>
        /// 新增维保数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Maintenance> MaintenanceAdd(Maintenance entity)
        {
            await maintenanceRepo.InsertAsync(entity);
            return entity;
        }

        #region 单条空缺编辑
        /// <summary>
        /// 维保缺失时编辑
        /// </summary>
        /// <param name="entity">维保数据</param>
        /// <returns></returns>
        public async Task<bool> MaintenanceModify(Maintenance entity)
        {
            try
            {
                return await maintenanceRepo.MaintenanceModify(entity: entity);
            }
            catch (Exception  e) {
                return false;
            }
        }
        #endregion

        #region 导入时新增Or编辑
        /// <summary>
        /// 导入数据新增在非空缺的情况下新增，空缺的情况下修改
        /// </summary>
        /// <param name="entitys">新增的数据</param>
        /// <param name="modifyEntitys">修改的数据</param>
        /// <returns></returns>
        public async Task<bool> ImportMaintenance(List<Maintenance> entitys, List<Maintenance> modifyEntitys)
        {
            try
            {
                #region 新增 如果跳转到Catch说明有存在有MallID在数据库中已存在
                await maintenanceRepo.InsertBatchAsync(entitys: entitys);
                #endregion

                #region 新增完成之后再做修改
                //修改只能循环修改
                if (modifyEntitys != null && modifyEntitys.Count > 0)
                {
                    foreach (var item in modifyEntitys)
                    {
                        await maintenanceRepo.MaintenanceModify(entity: item);
                    }
                }
                #endregion

                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #endregion

        #region 查询

        #region 根据ID查询 空缺编辑时使用

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Maintenance> GetByID(long id)
        {
            return await maintenanceRepo.GetAsync(id: id);
        }

        #endregion

        #region 根据MallID查询
        /// <summary>
        /// 根据MallID查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<Maintenance> GetByMallID(long mallId)
        {
            return await maintenanceRepo.GetAsync(x => x.MallID == mallId);
        }

        #endregion

        #region 列表查询
        /// <summary>
        /// 列表查询
        /// </summary>
        /// <param name="areaid">区域ID</param>
        /// <param name="isEmergencyDelay">是否紧急延期</param>
        /// <param name="status">维保状态</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="mallName">商场名称</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<MaintenanceViewModel>, long>> GetMaintenceList(string areaid, bool? isEmergencyDelay, MaintenanceStatus? status, long? mallId,
             DateTime? stopStartTime, DateTime? stopEndTime, int? mallType, int pageIndex = 1, int pageSize = 10)
        {
            var tupleList = await maintenanceRepo.GetList(areaid: areaid, mallId: mallId, isEmergencyDelay: isEmergencyDelay, status: status, stopStartTime: stopStartTime, stopEndTime: stopEndTime, mallType: mallType, pageIndex: pageIndex, pageSize: pageSize);
            //查询维保历史
            var historyList = new List<MaintenanceHistory>();
            if(tupleList.Item1!=null && tupleList.Item1.Count > 0)
            {
                var maintenanceIdList = tupleList.Item1.Select(o => o.ID).ToList();
                historyList = await historyRepo.GetHistoryByMaintenanceIdList(idList: maintenanceIdList);
            }
            var viewModelList = await ChangeViewModal(tupleList.Item1, historyList);
            return new Tuple<List<MaintenanceViewModel>, long>(viewModelList, tupleList.Item2);

        }

        #endregion

        #region 根据MallIDList查询数据
        /// <summary>
        /// 根据MallIDList查询数据
        /// </summary>
        /// <param name="mallIdList">商场ID集合</param>
        /// <returns>非空缺的MallID集合与空缺的MallID集合</returns>
        public async Task<Tuple<List<long>, List<long>>> GetListByMallIDList(List<long> mallIdList)
        {
            var idList = new List<long>();
            var list = await maintenanceRepo.GetListAsync(x => mallIdList.Contains(x.MallID));
            if (list != null && list.Count > 0)
            {
                var noneList = list.FindAll(x => x.Status == MaintenanceStatus.None);
                var otherList = list.FindAll(x => x.Status != MaintenanceStatus.None);
                var noneMallIdList = new List<long>();
                if (noneList != null && noneList.Count > 0)
                {
                    noneMallIdList = noneList.Select(o => o.MallID).ToList();
                }
                if (otherList != null && otherList.Count > 0)
                {
                    idList = otherList.Select(o => o.MallID).ToList();
                }
                return new Tuple<List<long>, List<long>>(idList, noneMallIdList);
            }
            else
            {
                return new Tuple<List<long>, List<long>>(idList, idList);
            }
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
        public async Task ModifyByMallID(long mallID, string name, string city, string address)
        {
            await maintenanceRepo.ModifyByMallID(mallID: mallID, name: name, city: city, address: address);
        }

        #endregion

        #region 申请续保Or延期
        /// <summary>
        /// 申请续保Or申请延期
        /// </summary>
        /// <param name="historyEn">申请历史</param>
        /// <param name="desc">描述信息</param>
        /// <returns></returns>
        public async Task<Tuple<MaintenanceHistory, string>> ApplyRenewal(MaintenanceHistory historyEn, string desc, string contractNumber)
        {
            #region 查询维保
            var maintenanceEn = await maintenanceRepo.GetAsync(id: historyEn.MaintenanceID);
            if (maintenanceEn == null)
            {
                return new Tuple<MaintenanceHistory, string>(new MaintenanceHistory(), "参数有误");
            }
            #endregion

            #region 给维保历史赋值
            historyEn.MallID = maintenanceEn.MallID;
            historyEn.MallName = maintenanceEn.MallName;
            historyEn.LinkMan = maintenanceEn.LinkMan;
            historyEn.Mobile = maintenanceEn.Mobile;
            #endregion

            #region 调用方法
            var result = await maintenanceRepo.ApplyRenewal(historyEn: historyEn, type: historyEn.OperationType, desc: desc, contractNumber: contractNumber);
            if (result != null)
            {
                return new Tuple<MaintenanceHistory, string>(historyEn, "");
            }
            else
            {
                if (historyEn.OperationType == 1)
                {
                    //续保
                    return new Tuple<MaintenanceHistory, string>(historyEn, "不满足续保条件");
                }
                else
                {
                    return new Tuple<MaintenanceHistory, string>(historyEn, "不满足延期条件");
                }
            }
            #endregion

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
            return await maintenanceRepo.UrgentExpired(id: id, endTime: endTime);
        }
        #endregion

        #region 续保Or延期审核

        #region 续保审核
        /// <summary>
        /// 申请续保审核
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="auditResult">审核结果</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> MaintenanceAudit(Maintenance entity, bool auditResult,string desc,long historyId)
        {
            var tupleResult= await maintenanceRepo.MaintenanceAudit(entity: entity, auditResult: auditResult);
            if (tupleResult.Item1)
            {
                if (auditResult)
                {
                    #region 通过
                    //找到对应的历史更改审核状态以及审核意见
                    await historyRepo.FindOneAndUpdateAsync(x => x.ID == historyId,
                                   x => x.Set(nameof(MaintenanceHistory.Auditor), entity.Updator)
                                       .Set(nameof(MaintenanceHistory.AuditorID), entity.UpdatorID)
                                       .Set(nameof(MaintenanceHistory.AuditStatus), AuditStatus.AuditYes)
                                       .Set(nameof(MaintenanceHistory.Opinion), desc)
                                       .Set(nameof(MaintenanceHistory.AuditTime), entity.UpdateTime));
                    #endregion
                }
                else
                {
                    #region 驳回
                    await historyRepo.FindOneAndUpdateAsync(x => x.ID == historyId,
                                  x => x.Set(nameof(MaintenanceHistory.Auditor), entity.Updator)
                                        .Set(nameof(MaintenanceHistory.AuditorID), entity.UpdatorID)
                                        .Set(nameof(MaintenanceHistory.AuditStatus), AuditStatus.AuditNo)
                                        .Set(nameof(MaintenanceHistory.Opinion), desc)
                                        .Set(nameof(MaintenanceHistory.AuditTime), entity.UpdateTime));
                    #endregion
                }


                return new Tuple<bool, string>(true, tupleResult.Item2);
            }
            else
            {
                return new Tuple<bool, string>(false, tupleResult.Item2);
            }
        }
        #endregion

        #region 延期审核
        /// <summary>
        /// 延期审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="auditResult">审核结果</param>
        /// <param name="desc">审核意见</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ExpiredAudit(Maintenance entity, bool auditResult,string desc,long historyId)
        {
            var historyEn = await historyRepo.GetAsync(id: historyId);
            if (historyEn != null)
            {
                entity.NextActualEndTime = DateTime.Now.AddDays(historyEn.UnitCount);
            }
            var tupleResult= await maintenanceRepo.ExpiredAudit(entity: entity, auditResult: auditResult);
            if (tupleResult.Item1)
            {
                #region 说明审核成功了
                //找到对应的历史更改审核状态以及审核意见
                if (auditResult)
                {
                    #region 通过
                    await historyRepo.FindOneAndUpdateAsync(x => x.ID == historyId,
                                   x => x.Set(nameof(MaintenanceHistory.Auditor), entity.Updator)
                                       .Set(nameof(MaintenanceHistory.AuditorID), entity.UpdatorID)
                                       .Set(nameof(MaintenanceHistory.EndTime),entity.NextActualEndTime)
                                       .Set(nameof(MaintenanceHistory.AuditStatus), AuditStatus.AuditYes)
                                       .Set(nameof(MaintenanceHistory.Opinion), desc)
                                       .Set(nameof(MaintenanceHistory.AuditTime), entity.UpdateTime));
                    #endregion 
                }
                else
                {
                    #region 驳回 
                    await historyRepo.FindOneAndUpdateAsync(x => x.ID == historyId,
                    x => x.Set(nameof(MaintenanceHistory.Auditor), entity.Updator)
                        .Set(nameof(MaintenanceHistory.AuditorID), entity.UpdatorID)
                        .Set(nameof(MaintenanceHistory.AuditStatus), AuditStatus.AuditNo)
                        .Set(nameof(MaintenanceHistory.Opinion), desc)
                        .Set(nameof(MaintenanceHistory.AuditTime), entity.UpdateTime));
                    #endregion
                }
                #endregion
                return new Tuple<bool, string>(true, tupleResult.Item2);
            }
            else
            {
                return new Tuple<bool, string>(false, tupleResult.Item2);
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
            return await maintenanceRepo.ForcedDisuse(id: id);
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
            return await maintenanceRepo.ForcedOpening(id: id);
        }
        #endregion

        #region 是否让关联维保开始时间
        /// <summary>
        /// 是否让关联维保开始时间
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="isRelationStartTime">维保是否不关联开始时间【false:关联;True:不关联】</param>
        /// <returns></returns>
        public async Task<bool> ModifyRelationStartTime(long mallID,bool isRelationStartTime)
        {
            return await maintenanceRepo.ModifyRelationStartTime(mallID: mallID, isRelationStartTime: isRelationStartTime);
        }
        #endregion

        #endregion


        #region 私有方法

        #region 对象转换
        /// <summary>
        /// 把对象转换为页面展示的值
        /// </summary>
        /// <param name="entitys">维保数据</param>
        /// <returns></returns>
        private async Task<List<MaintenanceViewModel>> ChangeViewModal(List<Maintenance> entitys, List<MaintenanceHistory> historyList)
        {
            var basicList = await basicDataRepo.GetBasicDataList(code: ((int)BasicDataType.Area).ToString());
            if (entitys != null && entitys.Count > 0)
            {
                var list = new List<MaintenanceViewModel>();
                MaintenanceViewModel viewModel;
                foreach (var item in entitys)
                {
                    var findHistoryList = historyList.FindAll(x => x.MaintenanceID == item.ID);
                    viewModel = new MaintenanceViewModel();
                    viewModel.ID = item.ID;
                    viewModel.MallID = item.MallID;
                    viewModel.MallName = item.MallName;
                    var findBasicEn = basicList.Find(x => x.Code == item.AreaID.ToString());
                    if (findBasicEn != null)
                    {
                        viewModel.AreaID = findBasicEn.Name;
                    }
                    else
                    {
                        //找不到怎么办
                        viewModel.AreaID = "未分配";
                    }
                    
                    viewModel.City = item.City;
                    viewModel.Address = item.Address;
                    viewModel.MaintenanceTime = item.Status == MaintenanceStatus.None? "--": item.StartTime.ToString("yyyy/MM/dd") + "---" + item.ActualEndTime.ToString("yyyy/MM/dd");
                    viewModel.StartTime = item.Status == MaintenanceStatus.None ? "--":item.StartTime.ToString("yyyy-MM-dd");
                    viewModel.EndTime = item.Status == MaintenanceStatus.None ? "--":item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                    viewModel.ActualEndTime = item.Status == MaintenanceStatus.None ? "--" : item.ActualEndTime.ToString("yyyy-MM-dd");
                    viewModel.OnlineTime = item.Status == MaintenanceStatus.None ? "--" : item.OnlineTime.ToString("yyyy-MM-dd");
                    viewModel.Period = item.Period;
                    viewModel.LinkMan = item.LinkMan;
                    viewModel.Mobile = item.Mobile;
                    viewModel.Email = item.Email;
                    viewModel.Grade = item.Grade;
                    viewModel.Renewal = item.Renewal;
                    viewModel.Maintenancer = item.Maintenancer;
                    viewModel.Operator = item.Operator;
                    viewModel.Amount = item.Amount;
                    viewModel.IsEmergencyDelay = item.IsEmergencyDelay;
                    viewModel.IsForcedDisuse = item.IsForcedDisuse;
                    viewModel.Status = item.Status;
                    viewModel.MallStatus = item.MallStatus;
                    viewModel.MallType = item.MallType;
                    viewModel.AuditType = 0;
                    viewModel.HistoryID = 0;

                    var totalStats =await mainTenanceService.GetMallTotalUsers(item.MallID);
                    viewModel.TotalUsers = totalStats;
                    
                    if (findHistoryList!=null && findHistoryList.Count > 0)
                    {
                        var historyEn = findHistoryList[0];
                        viewModel.AuditType = historyEn.OperationType;
                        viewModel.HistoryID = historyEn.ID;
                    }
                    list.Add(viewModel);
                }
                return list;
            }
            else
            {
                return new List<MaintenanceViewModel>();
            }
        }
        
        #endregion

        #endregion


        #region 维保历史
        /// <summary>
        /// 维保历史新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task HistoryInsert(MaintenanceHistory entity)
        {
            await historyRepo.InsertAsync(entity: entity);
        }

        /// <summary>
        /// 查询最新的维保记录
        /// </summary>
        /// <param name="id">维保ID</param>
        /// <param name="type">类型1:续保；2:延期；</param>
        /// <returns></returns>
        public async Task<MaintenanceHistory> GetHistoryByMainID(long id)
        {
            return await historyRepo.GetHistoryByMainID(id: id);
        }

        #endregion

        #region 同步商场信息
        /// <summary>
        /// 同步商场状态
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool,string>> UpdateMallStatus(long updatorID, string updator)
        {
            var maintenance = await maintenanceRepo.GetListAsync();
            var updateError = "";
            var noMall="";
            var mess = "";
            foreach (var item in maintenance)
            {
                var mall = await mallRepo.GetAsync(t=>t.ID == item.MallID);
                if (mall != null)
                {
                    var isSuccess = await maintenanceRepo.UpdateMallStatus(item.ID, mall.Status, mall.MallType, updatorID, updator);
                    if (!isSuccess)
                    {
                        updateError += item.MallID + "、";
                    }
                }
                else {
                    noMall += item.MallID+"、";
                }
                
            }
            if (noMall != "") {
                mess += "商场：" + noMall + "无效;";
            }
            if (updateError!="") {
                mess += "商场" + updateError + "同步失败";
            }
            return new Tuple<bool, string>(true, mess);
        }
        #endregion

        #region 修改维保时间
        /// <summary>
        /// 修改维保时间
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ModifyMaintenance(long id, DateTime startTime, DateTime endTime, DateTime onlineTime, string remark, long updatorID, string updator)
        {
            var res = false;
            endTime = endTime.AddDays(1).AddMilliseconds(-1);
            var maintenance = await maintenanceRepo.ModifyMaintenance(id, startTime, endTime, onlineTime, updatorID, updator);
            if (maintenance != null) {
                res = true;
                var maintenanceHistory = new MaintenanceHistory()
                {
                    MaintenanceID = id,
                    MallID = maintenance.MallID,
                    MallName = maintenance.MallName,
                    OperationType = 3,
                    AuditStatus = AuditStatus.NoNeedAudit,
                    EndTime = maintenance.EndTime,
                    LinkMan = maintenance.LinkMan,
                    Mobile = maintenance.Mobile,
                    CreaterID = updatorID,
                    Creater = updator,
                    CreateTime = DateTime.Now,
                    Remark = remark,
                };
                await maintenanceBiz.HistoryInsert(entity: maintenanceHistory);
            }
            
            return res;
        }
        #endregion


    }
}
