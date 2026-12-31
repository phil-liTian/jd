using Mc.MemberPro.Business;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.OtherSys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 付费会员导出service
    /// </summary>
    public class MemberPlusExportService
    {

        #region Init
        /// <summary>
        /// 付费会员列表
        /// </summary>
        private readonly MemberPlusRepo MemberPlusRepo;

        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        /// <summary>
        /// 下载中心 导出任务表
        /// </summary>
        private readonly ExportExcelRepositoryAsync ExportExcelRep;

        private readonly ExportService exportService;

        private readonly UserService userService;

        public MemberPlusExportService(MemberPlusRepo memberPlusRepo, CardLevelRepo cardLevelRepo, ExportExcelRepositoryAsync exportExcelRepositoryAsync
            , ExportService exportService, UserService userService)
        {
            this.MemberPlusRepo = memberPlusRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.ExportExcelRep = exportExcelRepositoryAsync;
            this.exportService = exportService;
            this.userService = userService;
        }
        #endregion

        #region 付费会员列表导出

        /// <summary>
        /// 付费会员列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="userID"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startFirstBuyTime"></param>
        /// <param name="endFirstBuyTime"></param>
        /// <param name="extStatus"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <returns></returns>
        public async Task<ResponseModel> MemberPlusExport(long mallID, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startFirstBuyTime, DateTime? endFirstBuyTime, MemberPlusStatus? memberProStatus, int? status,
            DateTime? startEnableTime, DateTime? endEnableTime, long cardLevelID, string sf, string sd, int exportMaxCount)
        {
            ResponseModel response = new ResponseModel();

            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var exportExcel = await exportService.CreateExportTask(mallID, cmsUser.ID, Mall.Enum.ExportExcelType.VIP_MemberPlus);

            #region 获取需要导出的数量
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            long count = await MemberPlusRepo.GetCount(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID);
            if (count <= 0)
            {
                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = "暂无数据，无法导出Excel";

                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, response.Message, Mall.Enum.ExportExcelType.VIP_MemberPlus);

                return response;
            }
            #endregion

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/memberplus/" + nowTime.ToString("HH_mm_ss_fff") + "/" + cmsUser.ID + "/";
            //文件名动态生成，
            string fileName = string.Empty;

            #region 按批次循环导出
            int batchCount = (int)count / exportMaxCount + 1;
            //开始导出
            try
            {
                for (int i = 1; i <= batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    var list = await MemberPlusRepo.GetList(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID, sf, sd, i, exportMaxCount);
                    await userService.MemberPlusUserInfo(mallID, list);

                    if (list == null || list.Count == 0) { continue; }

                    DataTable table = await MemberPlusExcelCreate(mallID, list, cmsUser);
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);
                }

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = exportService.ZipAndUpload(cmsUser.ID, tempFilePath, "memberplus", nowTime);

                //将导出任务置为成功
                await ExportExcelRep.ExportSuccess(exportExcel.ID, downloadUrl, Mall.Enum.ExportExcelType.VIP_MemberPlus);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, ex.ToString(), Mall.Enum.ExportExcelType.VIP_MemberPlus);

                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = ex.Message;
                return response;
            }
            #endregion

            response.Message = "文件导出中，请至下载中心查看";
            return response;
        }



        /// <summary>
        /// 将集合转化为对应格式的DataTable
        /// </summary>
        /// <param name="memberPlusList">需要存储的集合</param>
        /// <returns></returns>
        private async Task<DataTable> MemberPlusExcelCreate(long mallID, List<MemberPlus> memberPlusList, MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            DataTable table = new DataTable();

            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("用户ID", typeof(long));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("当前卡级名称", typeof(string));
            table.Columns.Add("姓名", typeof(string));
            table.Columns.Add("身份证号", typeof(string));
            table.Columns.Add("生效时间", typeof(string));
            table.Columns.Add("过期时间", typeof(string));
            table.Columns.Add("首次购买时间", typeof(string));
            table.Columns.Add("状态", typeof(string));

            List<long> cardLevelIDs = memberPlusList.Select(A => A.CardLevelID).Distinct().ToList();
            List<CardLevel> cardLevels = await cardLevelRepo.GetByIDs(mallID, cardLevelIDs);

            foreach (var memberPlus in memberPlusList)
            {
                var cardLevel = (cardLevels == null || cardLevels.Count < 1) ? null : cardLevels.Where(A => A.ID == memberPlus.CardLevelID).FirstOrDefault();
                var CardLevelName = cardLevel == null ? "" : cardLevel.CardLevelName;

                DataRow row = table.NewRow();
                table.Rows.Add(row);

                row["会员卡号"] = memberPlus.CardNo;
                row["用户ID"] = memberPlus.UserID;
                row["手机号"] = PrivacyDataBusiness.ReplaceMobile(cmsUser, memberPlus.Mobile, DataPermissionType.Export);
                row["当前卡级名称"] = CardLevelName;
                row["姓名"] = PrivacyDataBusiness.ReplaceName(cmsUser, memberPlus.RealName, DataPermissionType.Export);
                row["身份证号"] = PrivacyDataBusiness.ReplaceIdCardNumber(cmsUser, memberPlus.IDNumber, DataPermissionType.Export);
                row["生效时间"] = memberPlus.EnableTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["过期时间"] = memberPlus.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["首次购买时间"] = memberPlus.FirstBuyTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["状态"] = GetExtStatusDesc(memberPlus.MemberPlusStatus, memberPlus.Status);
            }

            return table;
        }


        #endregion

        #region 获取状态描述
        private static int GetExtStatus(MemberPlusStatus memberProStatus, int status)
        {
            if (status == 0)
            {
                return -1000;
            }
            return (int)memberProStatus;
        }

        private string GetExtStatusDesc(MemberPlusStatus memberProStatus, int status)
        {
            var extStatus = GetExtStatus(memberProStatus, status);
            if (!MemberPlusExtStatusDict.ContainsKey(extStatus))
            {
                throw new Exception("会员未知状态值：" + extStatus);
            }
            return MemberPlusExtStatusDict[extStatus];
        }

        private readonly static Dictionary<int, string> MemberPlusExtStatusDict = new Dictionary<int, string>()
        {
            {1, MemberPlusStatus.Take_Effect.Description() },
            {2, MemberPlusStatus.Expire.Description() },
            {3, MemberPlusStatus.Un_Effect.Description() },
            {4, MemberPlusStatus.Lost_Effect.Description() },
            {-1000, "已冻结" },
        };
        #endregion
    }
}
