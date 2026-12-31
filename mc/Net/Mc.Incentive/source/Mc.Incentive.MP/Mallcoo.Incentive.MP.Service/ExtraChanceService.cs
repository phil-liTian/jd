using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Mallcoo.Incentive.Business;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.ContractModel;
using Mc.Incentive.MP.ContractModel.MP.ExtraChance;
using Mc.Incentive.MP.Repository;
using Mc.Incentive.MP.Repository.Record;
using Mc.Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using Mc.Util;
using MongoDB.Bson;
using MongoDB.Repository;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 额外参与机会service
    /// </summary>
    public class ExtraChanceService
    {
        #region GetInstance
        private static Lazy<ExtraChanceService> _lazy = new Lazy<ExtraChanceService>(() => { return new ExtraChanceService(); });
        public static ExtraChanceService GetInstance => _lazy.Value;
        private ExtraChanceService() { }
        #endregion

        #region Init
        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync ExtraChanceInfoRepAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// 用户额外参与机会使用记录表 异步仓储实例
        /// </summary>
        private ExtraChanceUseRecordRepositoryAsync ExtraChanceUseRecordRepAsync => RepositoryContainer.Resolve<ExtraChanceUseRecordRepositoryAsync>();

        /// <summary>
        /// 满赠活动基础规则表 异步仓储实例
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync IBRRepAsync => RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();

        /// <summary>
        /// 满赠高级规则表 异步仓储实例
        /// </summary>
        private IncentiveAdvancedRuleRepositoryAsync IARRepAsync => RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>();

        /// <summary>
        /// 满赠订单仓储
        /// </summary>
        private IncentiveOrderRepositoryAsync orderRepAsync => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();

        /// <summary>
        /// 导出数据
        /// </summary>
        private static ExportExcelService userExportSer = new ExportExcelService();

        #endregion

        #region 获取额外参与机会列表，支持分页
        /// <summary>
        /// 获取额外参与机会列表，支持分页
        /// </summary>
        /// <param name="search">搜索DTO</param>
        /// <returns></returns>
        public async Task<ExtraChancePageModel> SearchList(ExtraChanceSearch search, CMSUserSModel cmsUser)
        {
            ExtraChancePageModel pageModel = new ExtraChancePageModel();

            #region 基础参数校验
            if (search == null || search.IsNonGroupAndMall())
            {
                return pageModel;
            }
            #endregion

            //获取总数量
            pageModel.Count = await ExtraChanceInfoRepAsync.SearchCount(search);
            if (pageModel.Count == 0)
            {
                return pageModel;
            }
            //获取列表
            List<ExtraChanceInfo> list = await ExtraChanceInfoRepAsync.SearchList(search);

            #region 获取其对应的满赠基础规则和高级规则
            IEnumerable<long> ibrIDs = list.Select(x => x.IBRID).Distinct();
            IEnumerable<long> iarIDs = list.Select(x => x.IARID).Distinct();
            List<IncentiveBaseRule> ibrList = await IBRRepAsync.GetBaseInfoByIDs(ibrIDs);
            List<IncentiveAdvancedRule> iarList = await IARRepAsync.GetBaseInfoByIDs(iarIDs);
            #endregion

            #region 拼接结果集
            pageModel.ExtraChanceModelList = new List<ExtraChanceModel>();
            foreach (var extraChance in list)
            {
                IncentiveBaseRule ibr = ibrList.FirstOrDefault(x => x.ID == extraChance.IBRID);
                IncentiveAdvancedRule iar = iarList.FirstOrDefault(x => x.ID == extraChance.IARID);

                ExtraChanceModel ecModel = ModelConverter.ConvertObject<ExtraChanceInfo, ExtraChanceModel>(extraChance);
                ecModel.IBRName = ibr?.Name;
                ecModel.IARName = iar?.Name;

                #region 敏感数据处理
                ecModel.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, ecModel.Mobile, DataPermissionType.Query);
                #endregion

                pageModel.ExtraChanceModelList.Add(ecModel);
            }
            #endregion

            return pageModel;
        }
        #endregion

        #region 根据额外参与机会ID，获取用户额外参与机会使用记录
        /// <summary>
        /// 根据额外参与机会ID，获取用户额外参与机会使用记录
        /// </summary>
        /// <param name="eciID">用户额外参与机会表主键ID</param>
        /// <returns></returns>
        public async Task<List<ExtraChanceUseRecord>> GetRecordListByECIID(long eciID)
        {
            #region 基础参数校验
            if (eciID <= 0)
            {
                return null;
            }
            #endregion

            return await ExtraChanceUseRecordRepAsync.GetListByECIID(eciID);
        }
        #endregion

        #region 导出
        /// <summary>
        /// 导出参与记录
        /// </summary>
        /// <param name="param"></param>
        /// <param name="minute"></param>
        /// <param name="isInt"></param>
        /// <param name="cmsUserID"></param>
        /// <returns></returns>
        public async Task<dynamic> ExportJoinRecord(SelOrderParam param, string minute, long cmsUserID)
        {

            if ((param.MallID > 0 || param.MGroupID > 0) && param.IBIRID > 0)
            {
                if (Regex.IsMatch(minute, @"^[+-]?\d*$"))
                {
                    var _minute = Convert.ToInt32(minute);
                    var conditions = orderRepAsync.Render(orderRepAsync.GetListFilter(param));

                    #region 查询条件是否在限定时间内再次查询
                    bool flag = await userExportSer.SearchByTimeSlot(cmsUserID, conditions.ToJson(), _minute);
                    if (flag)
                    {
                        return new { success = true, mess = _minute + "分钟内已下载过" };
                    }
                    else
                    {
                        ExportExcel exportExcelEn = new ExportExcel();
                        exportExcelEn.ExportExcelStatus = Mall.Enum.ExportExcelStatus.Queue;
                        exportExcelEn.ExportExcelType = Mall.Enum.ExportExcelType.IncentiveList;
                        exportExcelEn.FilterExp = conditions.ToString();
                        if (param.MGroupID > 0)
                        {
                            exportExcelEn.GroupID = param.MGroupID;
                        }
                        else
                        {
                            exportExcelEn.MallID = param.MallID;
                        }
                        exportExcelEn.UID = cmsUserID;
                        await userExportSer.Insert_Async(exportExcelEn);

                        return new { success = true, mess = "请等待一段时间后去下载页面下载" };
                    }
                    #endregion


                }
                else
                {
                    return new { success = false, mess = "配置文件分钟设置错误,请联系管理员[Code=10002]" };
                }
            }
            else
            {
                return new { success = false, mess = "参数错误[Code=10001]！" };
            }
        }
        #endregion

    }
}
