using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Task.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.HF.ContractModels;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.IO;
using Mc.MPUserIdentity.ContractModel;
using Mallcoo.Incentive.Business;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 导出相关
    /// </summary>
    public class ExportService
    {
        #region Init

        private static readonly Lazy<ExportService> _lazy = new Lazy<ExportService>(() => { return new ExportService(); });
        public static ExportService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ExportService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// 任务
        /// </summary>
        public ExportExcelRepository exportRep => MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepository>();

        /// <summary>
        /// 订单
        /// </summary>
        public IncentiveOrderRepositoryAsync orderRep => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();


        #endregion

        #region 导出数据
        /// <summary>
        /// 最大导出数量
        /// </summary>
        private readonly int MAXEXPORTCOUNT = 1000000;
        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        private readonly int SINGLEQUERYCOUNT = 50000;
        /// <summary>
        /// 文件上传url
        /// </summary>
        private readonly string Site_Upload = ConfigurationManager.AppSettings["Site_Upload"];

        /// <summary>
        /// 上传文件目录的Key
        /// </summary>
        private readonly string UploadBaseKey = ConfigurationManager.AppSettings["UploadBaseKey"];


        public async Task<JobResponse> ExportJoinRecordList()
        {
            JobResponse result = new JobResponse();

            string tracId = Loger.GetInstance.GetTraceId();

            //修改一条数据状态为排队中的数据
            var findOneEntity = await exportRep.GetOneOfExportExcel();
            if (findOneEntity == null)
            {
                Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:未找到可执行数据", tracId);
                return result;
            }
            Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:执行导出数据-{JsonConvert.SerializeObject(findOneEntity)}", tracId);
            #region 开始导出数据
            if (string.IsNullOrEmpty(findOneEntity.FilterExp))
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "未检测到查询条件");
                Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:不需要导出-{JsonConvert.SerializeObject(findOneEntity)}", tracId);
                return result;
            }
            //取得查询条件                        
            var filter = new BsonDocumentFilterDefinition<IncentiveOrder>(QueryDocument.Parse(findOneEntity.FilterExp));
            //查询数据是否存在
            long count = await orderRep.CountAsync(filter: filter);
            if (count == 0)
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件下数据不存在");
                Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:当前查询条件下数据不存在，查询条件为-{findOneEntity.FilterExp}", tracId);
                return result;
            }
            ///参与记录最大导出1000000
            if (count > MAXEXPORTCOUNT)
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件得到的数据量为:[" + count + "],已超出导出数量限制值");
                Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:当前查询条件得到的数据量为[{count}],已超出导出数量限制值", tracId);
                return result;
            }

            //取得获取数据的次数
            int pageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(SINGLEQUERYCOUNT)));
            //基础地址
            string basePaht = AppDomain.CurrentDomain.BaseDirectory;
            //文件名字
            string fileName = string.Empty;
            //压缩文件名
            string yaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //压缩地址
            string yaSuoFilePath = basePaht + "/Temp/Incentive/" + yaSuoFileName + ".zip";
            //生成一个存放文件的目录
            var tempPath = basePaht + "/Temp/Incentive/" + findOneEntity.ID + "/";
            string errStr = string.Empty;

            var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(findOneEntity.UID);
            try
            {
                #region  循环导出数据
                for (int i = 0; i < pageSize; i++)
                {
                    var _skip = i * SINGLEQUERYCOUNT;
                    //获取数据
                    var orderList = await orderRep.GetListAsync(filter: filter, limit: SINGLEQUERYCOUNT, skip: _skip, sort: IncentiveOrderRepositoryAsync.Sort.Descending(nameof(IncentiveOrder.ID)));
                    if (orderList == null || orderList.Count == 0)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件下数据不存在");
                        Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:orderList当前查询条件下数据不存在", tracId);
                        return result;
                    }
                    //生成WorkBork
                    var workBook = OrderToDataTable(orderList, cmsUser);

                    fileName = "满赠参与记录_" + findOneEntity.ID + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xlsx";
                    Mc.Incentive.Business.FileUtil.CreateDirectory(tempPath);
                    using (FileStream fileStream = new FileStream(tempPath + fileName, FileMode.Create, FileAccess.Write))
                    {
                        workBook.Write(fileStream);
                    }
                }
                #endregion

                #region  压缩文件
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                bool issure = Mc.Web.Util.Zip.ZipFile(tempPath, yaSuoFilePath, out errStr);
                if (!issure)
                {
                    await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: string.Format("压缩文件出错，错误信息：{0}", errStr));
                    Loger.GetInstance.LogError($"导出任务[ExportJoinRecordList]:{string.Format("压缩文件出错，错误信息：{ 0}", errStr)}", tracId);
                    return result;
                }
                //删除临时目录
                Mc.Incentive.Business.FileUtil.DeleteDirectory(tempPath, true);
                #endregion

                #region 上传文件
                var fileKey = UploadBaseKey + "/" + findOneEntity.ID;
                Tuple<string, string, string> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(Site_Upload, fileKey, yaSuoFilePath, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.ExportSuccess, url: uploadResult.Item2, desc: "导出成功");

                    //删除临时压缩文件
                    Mc.Incentive.Business.FileUtil.DeleteFile(yaSuoFilePath);
                }
                #endregion

            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "生成失败，异常原因：【" + ex.ToString() + "】");
                Loger.GetInstance.LogError($"导出任务[ExportJoinRecordList]:生成EXCEL失败，异常原因：【{ex.ToString()}】", tracId);
                return result;
            }
            Loger.GetInstance.LogInfo($"导出任务[ExportJoinRecordList]:执行成功—id({findOneEntity.ID})", tracId);
            return result;

            #endregion
        }

        /// <summary>
        /// 将满赠订单拼接成DataTable
        /// </summary>
        /// <param name="orderList">满赠订单集合</param>
        /// <returns></returns>
        private XSSFWorkbook OrderToDataTable(List<IncentiveOrder> orderList, CMSUserSModel cmsUser)
        {
            var workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            //修改表头时，注意考虑合并情况
            headerRow.CreateCell(headrow).SetCellValue("编号");
            headerRow.CreateCell(++headrow).SetCellValue("会员卡号");
            headerRow.CreateCell(++headrow).SetCellValue("手机号");
            headerRow.CreateCell(++headrow).SetCellValue("规则名称");
            headerRow.CreateCell(++headrow).SetCellValue("参与时间");
            headerRow.CreateCell(++headrow).SetCellValue("领取数量");
            headerRow.CreateCell(++headrow).SetCellValue("扣减积分值");
            headerRow.CreateCell(++headrow).SetCellValue("下单状态");
            headerRow.CreateCell(++headrow).SetCellValue("退单状态");
            headerRow.CreateCell(++headrow).SetCellValue("领取状态");
            headerRow.CreateCell(++headrow).SetCellValue("交易流水号");
            headerRow.CreateCell(++headrow).SetCellValue("内部交易编号");
            headerRow.CreateCell(++headrow).SetCellValue("消费商户");
            headerRow.CreateCell(++headrow).SetCellValue("消费金额");
            headerRow.CreateCell(++headrow).SetCellValue("消费积分");//
            #endregion

            var index = 1;
            foreach (var item in orderList)
            {
                var dataRow = worksheet.CreateRow(index);

                dataRow.CreateCell(0).SetCellValue(item.OrderNumber);
                dataRow.CreateCell(1).SetCellValue(item.CardNo);
                dataRow.CreateCell(2).SetCellValue(PrivacyDataBusiness.ReplaceMobile(cmsUser, item.Mobile, DataPermissionType.Export));
                dataRow.CreateCell(3).SetCellValue(item.IARName);
                dataRow.CreateCell(4).SetCellValue(item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(5).SetCellValue(item.SendIARCount);
                dataRow.CreateCell(6).SetCellValue(item.IsSubtractScore ? "" + (item.SubtractScore * item.SendIARCount) : "--");
                dataRow.CreateCell(7).SetCellValue(item.OrderState.Description());
                dataRow.CreateCell(8).SetCellValue(item.ReturnOrderState == Mc.Incentive.Enum.ReturnOrderStateType.None ? "--" : item.ReturnOrderState.Description());
                dataRow.CreateCell(9).SetCellValue(item.SendState.Description());

                //小票信息（合并多行展示）
                if (item.SmallTicketList != null && item.SmallTicketList.Count > 0)
                {
                    for (int i = 0; i < item.SmallTicketList.Count; i++)
                    {
                        SmallTicket smt = item.SmallTicketList[i];

                        if (i >= 1)
                        {
                            index = index + 1;
                            dataRow = worksheet.CreateRow(index);
                        }
                        dataRow.CreateCell(10).SetCellValue(smt.OuterSerialID);
                        dataRow.CreateCell(11).SetCellValue(smt.InnerSerialID);
                        dataRow.CreateCell(12).SetCellValue(smt.ShopName);
                        dataRow.CreateCell(13).SetCellValue(smt.Money);
                        dataRow.CreateCell(14).SetCellValue(smt.Bonus);
                    }


                    #region 当订单有多张小票时，需要merge
                    if (item.SmallTicketList.Count > 1)
                    {
                        XSSFCellStyle cellStyle = (XSSFCellStyle)workbook.CreateCellStyle();
                        cellStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中

                        //[交易流水号]开始
                        int firstRow = index - item.SmallTicketList.Count + 1;
                        for (int rm = 0; rm <= 9; rm++)
                        {
                            RowMerge(worksheet, firstRow, index, cellStyle, rm);
                        }
                    }
                    #endregion
                }

                index = index + 1;
            }

            return workbook;
        }

        /// <summary>
        /// 行合并
        /// </summary>
        /// <param name="worksheet">要操作的sheet</param>
        /// <param name="firstRow">要合并的第一行</param>
        /// <param name="lastRow">要合并的最后一行</param>
        /// <param name="cellStyle">列样式</param>
        /// <param name="i">要合并的列</param>
        private static void RowMerge(ISheet worksheet, int firstRow, int lastRow, XSSFCellStyle cellStyle, int i)
        {
            worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(firstRow, lastRow, i, i));
            //Cells[i]报错，超出下标
            //worksheet.GetRow(lastRow).Cells[i].CellStyle = cellStyle;
        }

        #endregion


    }
}
