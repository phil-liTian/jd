using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Service;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.UserExportTask
{
    public class JoinRecordListTask
    {
        #region 仓储
        #region Init
        private static readonly Lazy<JoinRecordListTask> _lazy = new Lazy<JoinRecordListTask>(() => { return new JoinRecordListTask(); });
        public static JoinRecordListTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        /// <summary>
        /// 任务
        /// </summary>
        public ExportExcelRepository exportRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepository>();
            }
        }
        /// <summary>
        /// 订单
        /// </summary>
        public IncentiveOrderRepositoryAsync orderRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();
            }
        }
        #endregion

        /// <summary>
        /// 导出数据
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ExportJoinRecordList()
        {
            //修改一条数据状态为排队中的数据
            var findOneEntity = await exportRep.GetOneOfExportExcel();
            if (findOneEntity == null) { return; }

            #region 开始导出数据
            if (string.IsNullOrEmpty(findOneEntity.FilterExp))
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "未检测到查询条件");
                return;
            }
            //取得查询条件                        
            var filter = new BsonDocumentFilterDefinition<IncentiveOrder>(QueryDocument.Parse(findOneEntity.FilterExp));
            //查询数据是否存在
            long count = await orderRep.CountAsync(filter: filter);
            if (count == 0)
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件下数据不存在");
                return;
            }
            ///参与记录最大导出1000000
            if (count > ConfigHelper.MaxExportCount)
            {
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件得到的数据量为:[" + count + "],已超出导出数量限制值");
                return;
            }

            //取得获取数据的次数
            int pageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            //基础地址
            string basePaht = System.Environment.CurrentDirectory;
            //文件名字
            string fileName = string.Empty;
            //压缩文件名
            string yaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //压缩地址
            string yaSuoFilePath = basePaht + "/Temp/Incentive/" + yaSuoFileName + ".zip";
            //生成一个存放文件的目录
            var tempPath = basePaht + "/Temp/Incentive/" + findOneEntity.ID + "/";
            string errStr = string.Empty;
            try
            {
                #region  循环导出数据
                for (int i = 0; i < pageSize; i++)
                {
                    var _skip = i * ConfigHelper.SingleQueryCount;
                    //获取数据
                    var orderList = await orderRep.GetListAsync(filter: filter, limit: ConfigHelper.SingleQueryCount, skip: _skip, sort: IncentiveOrderRepositoryAsync.Sort.Descending(nameof(IncentiveOrder.ID)));
                    if (orderList == null || orderList.Count == 0)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "当前查询条件下数据不存在");
                        return;
                    }
                    //生成DataTable
                    var dataTable = OrderToDataTable(orderList);

                    fileName = "满赠参与记录_" + findOneEntity.ID + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    Mc.Incentive.Business.FileUtil.CreateDirectory(tempPath);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, tempPath, fileName);
                }
                #endregion

                #region  压缩文件
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                bool issure = Mc.Web.Util.Zip.ZipFile(tempPath, yaSuoFilePath, out errStr);
                if (!issure)
                {
                    await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: string.Format("压缩文件出错，错误信息：{0}", errStr));
                    return;
                }
                //删除临时目录
                Mc.Incentive.Business.FileUtil.DeleteDirectory(tempPath, true);
                #endregion

                #region 上传文件
                var fileKey = "Incentive/" + findOneEntity.ID;
                Tuple<string, string> uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(ConfigHelper.Site_Upload, fileKey, yaSuoFilePath, MultiMedia.Upload.Client.FW.Enum.AuthType.Secret);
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
                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "生成失败，异常原因：【" + ex.ToString() + "】");
                return;
            }

            #endregion
        }

        #region 将满赠订单拼接成DataTable
        /// <summary>
        /// 将满赠订单拼接成DataTable
        /// </summary>
        /// <param name="orderList">满赠订单集合</param>
        /// <returns></returns>
        private DataTable OrderToDataTable(List<IncentiveOrder> orderList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("规则名称", typeof(string));
            table.Columns.Add("参与时间", typeof(string));
            table.Columns.Add("领取数量", typeof(string));
            table.Columns.Add("扣减积分值", typeof(string));
            table.Columns.Add("下单状态", typeof(string));
            table.Columns.Add("退单状态", typeof(string));
            table.Columns.Add("领取状态", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("内部交易编号", typeof(string));
            table.Columns.Add("消费商户", typeof(string));
            table.Columns.Add("消费金额", typeof(string));
            table.Columns.Add("消费积分", typeof(string));

            foreach (var item in orderList)
            {
                var innerSerialNoList = ""; var shopNameList = ""; var moneyList = ""; var bonusList = ""; var outerSerialNoList = "";
                if (item.SmallTicketList != null && item.SmallTicketList.Count > 0)
                {
                    var outerFindList = item.SmallTicketList.FindAll(x => x.OuterSerialID != "");
                    if (outerFindList != null && outerFindList.Count > 0)
                    {
                        outerSerialNoList = string.Join(",", outerFindList.Select(o => o.OuterSerialID));
                    }
                    innerSerialNoList = string.Join(",", item.SmallTicketList.Select(o => o.InnerSerialID));
                    shopNameList = string.Join(",", item.SmallTicketList.Select(o => o.ShopName));
                    moneyList = string.Join(",", item.SmallTicketList.Select(o => o.Money));
                    bonusList = string.Join(",", item.SmallTicketList.Select(o => o.Bonus));
                }

                DataRow row = table.NewRow();
                row["编号"] = item.OrderNumber;
                row["会员卡号"] = item.CardNo;
                row["手机号"] = item.Mobile;
                row["规则名称"] = item.IARName;
                row["参与时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["领取数量"] = item.SendIARCount;
                row["扣减积分值"] = item.IsSubtractScore ? "" + (item.SubtractScore * item.SendIARCount) : "--";
                row["下单状态"] = item.OrderState.Description();
                row["退单状态"] = item.ReturnOrderState == Mc.Incentive.Enum.ReturnOrderStateType.None ? "--" : item.ReturnOrderState.Description();
                row["领取状态"] = item.SendState.Description();
                row["交易流水号"] = outerSerialNoList;
                row["内部交易编号"] = innerSerialNoList;
                row["消费商户"] = shopNameList;
                row["消费金额"] = moneyList;
                row["消费积分"] = bonusList;

                table.Rows.Add(row);
            }
            return table;
        }

        #endregion
    }
}
