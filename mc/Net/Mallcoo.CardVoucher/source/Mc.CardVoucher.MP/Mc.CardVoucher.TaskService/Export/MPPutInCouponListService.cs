using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.TaskService.Core;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 导出发券详情导出任务
    /// </summary>
    public class MPPutInCouponListService : IExportService
    {
        #region 初始化
        /// <summary>
        /// 后台发券详情表-异步仓储
        /// </summary>
        private MPPutInInfoTRuleInfoRepositoryAsync mppiciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInInfoTRuleInfoRepositoryAsync>();
            }
        }

        /// <summary>
        /// 后台发券模板表-异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync mppicrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();
            }
        }

        /// <summary>
        /// 导出文件存放目录（临时目录）
        /// </summary>
        private static string TempPath = string.Empty;

        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private static string SaveRelativePath = string.Empty;

        /// <summary>
        /// 存储目录(绝对路径)
        /// </summary>
        private static string SaveAbsolutePath = string.Empty;

        private static string YaSuoFileName = string.Empty;

        #endregion

        #region 导出

        /// <summary>
        /// 导出
        /// </summary>
        /// <returns></returns>
        async Task IExportService.Export(UserExportTask item)
        {
            if (item.ExportTaskType != ExportTaskType.MPPutInCouponList) { return; }

            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.QueryString))
            {
                item.Desc = "未检测到查询条件";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }

            //检查此任务是否已经执行过
            if (await ExportCore.GetInstance.CheckExportIn(item.ID)) { return; }

            #region 判断当前导出用户是否有 导出敏感数据 的权限
            Tuple<bool, string> sdeCheckTup = AuthCommon.GetInstance.SensitiveDataExportCheck(item.UID);
            if (!string.IsNullOrEmpty(sdeCheckTup.Item2))
            {
                item.Desc = sdeCheckTup.Item2;
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            #endregion

            //把当前任务状态改为导出中
            await ExportCore.GetInstance.ExportIn(item).ConfigureAwait(false);

            DateTime dt = DateTime.Now;
            SaveAbsolutePath = AppDomain.CurrentDomain.BaseDirectory;
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/MPPutInCoupon/";

            #region 发券详情导出

            YaSuoFileName = "";
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //取得查询条件
            var filter1 = new BsonDocumentFilterDefinition<MPPutInInfoTRuleInfo>(QueryDocument.Parse(item.QueryString));
            //通过查询条件取得数据的总数量
            long count1 = await mppiciRepAsync.CountAsync(filter: filter1).ConfigureAwait(false);
            //判断是否存在数据
            if (count1 == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //判断数据是否超过啦上限
            if (count1 > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //取得获取数据的次数
            int PageSize1 = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            var cmsUser = AuthCommon.GetInstance.GetCmsUserByID(item.UID);

            try
            {
                #region 循环获取并生成Excel

                for (int i = 0; i < PageSize1; i++)
                {
                    var _skip = i * ConfigHelper.SingleQueryCount;
                    //获取奖券记录
                    List<MPPutInInfoTRuleInfo> mppiciList = await mppiciRepAsync.GetListAsync(filter: filter1, limit: ConfigHelper.SingleQueryCount, skip: _skip, sort: MPPutInInfoTRuleInfoRepositoryAsync.Sort.Descending(nameof(Mc.CardVoucher.Entity.Util._id))).ConfigureAwait(false);
                    //判断是否存在奖券记录
                    if (mppiciList == null || mppiciList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }
                    //MPPutInCouponRule mppicr = await mppicrRepAsync.GetAsync(x => x.ID == mppiciList.FirstOrDefault().MPPutInCouponRuleID);

                    //Excel文件名称
                    fileName = "后台发券详情 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = MPPutInCouponInfoDataTable(sdeCheckTup.Item1, cmsUser, mppiciList);
                    //导出Excel
                    Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/MPPutInCoupon/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "后台发券详情", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion
        }

        #region 生成发券详情表DataTable

        /// <summary>
        /// 生成发券详情表DataTable
        /// </summary>
        /// <param name="mppicilst">发券用户信息集合</param>
        /// <returns></returns>
        private DataTable MPPutInCouponInfoDataTable(bool haveSensitiveDataExport, CMSUserSModel cmsUser, List<MPPutInInfoTRuleInfo> mppicilst)
        {
            DataTable table = new DataTable();

            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号码", typeof(string));
            table.Columns.Add("券编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("异常用户", typeof(string));
            table.Columns.Add("发券状态", typeof(string));
            table.Columns.Add("描述", typeof(string));

            foreach (var item in mppicilst)
            {
                DataRow row = table.NewRow();
                row["用户ID"] = item.UserID < 1 ? "" : item.UserID.ToString();
                row["会员卡号"] = item.CardNumber;
                row["手机号码"] = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.PhoneNumber, haveSensitiveDataExport, DataPermissionType.Export);
                row["券编号"] = item.CouponRuleNo;
                row["券名称"] = item.CouponName;
                row["异常用户"] = Convert.ToBoolean(item.IsEnable) ? "否" : "是";
                row["发券状态"] = Convert.ToBoolean(item.IsSuccess) ? "成功" : "失败";
                row["描述"] = Convert.ToBoolean(item.IsSuccess) ? "" : item.Desc;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        #endregion
    }
}