using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel.ViewModel;
using Mc.Util;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 订单导出
    /// </summary>
    public class ActivityOrderExportService
    {
        #region 仓储
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private static ExportExcelRepo exportRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        /// <summary>
        /// 订单
        /// </summary>
        private static PromotionOrderRepo promotionOrderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderRepo>();
            }
        }
        #endregion

        #region 执行任务
        public static async System.Threading.Tasks.Task ExcuteJob()
        { 
            //找到一条待导出的数据
            var isExists = await exportRep.IsExists(exportExcelType: ExportExcelType.ActivityOrderList);
            if(isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcelV2(exportExcelType: ExportExcelType.ActivityOrderList);
                if(findOneEntity!=null)
                {
                    #region 判断是否有查询条件
                    if (string.IsNullOrEmpty(findOneEntity.FilterExp))
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "未检测到查询条件");
                        return;
                    }
                    #endregion

                    #region json转对象
                    ActivityOrderExportModel receiveExportModel = new ActivityOrderExportModel();
                    try
                    {
                        receiveExportModel = Newtonsoft.Json.JsonConvert.DeserializeObject<ActivityOrderExportModel>(findOneEntity.FilterExp);

                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "json转对象失败");
                        return;
                    }
                    #endregion

                    #region 字段判断
                    if (receiveExportModel == null || receiveExportModel.MallID < 1)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "数据异常");
                        return;
                    }
                    #endregion

                    #region 查询数据
                    var searchCount = await promotionOrderRepo.SearchCount(mallID: receiveExportModel.MallID, startTime: receiveExportModel.StartTime,
                                            endTime: receiveExportModel.EndTime, orderNo: receiveExportModel.OrderNo, mobile: receiveExportModel.Mobile,
                                            promotionPayChanel: (PayCenter.Enum.PayChannel)receiveExportModel.PayChannel,
                                            promotionOrderStatus: receiveExportModel.PromotionOrderStatus,
                                            promotionSignStatus: receiveExportModel.PromotionSignStatus, promotionID: receiveExportModel.PromotionID,
                                            promotionName: receiveExportModel.PromotionName, promotionCouponStatus: receiveExportModel.PromotionCouponStatus,
                                            promotionRefundStatus:receiveExportModel.PromotionRefundStatus);
                    if (searchCount < 1)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件无数据");
                        return;
                    }
                    #endregion

                    #region 判断能分多少页每页数据多少
                    //每次最多查询1000条数据 
                    var pageSize = 1000;
                    //共有多少页
                    int totalPageSize = ((int)searchCount - 1) / pageSize + 1;
                    var list = new List<PromotionOrder>();
                    #endregion

                    #region 循环查询数据并把结果返回
                    try
                    {
                        for (int i = 1; i <= totalPageSize; i++)
                        {
                            var searchOrderList = await promotionOrderRepo.GetExportOrderList(mallID: receiveExportModel.MallID, startTime: receiveExportModel.StartTime,
                                                        endTime: receiveExportModel.EndTime, orderNo: receiveExportModel.OrderNo, mobile: receiveExportModel.Mobile,
                                                        promotionPayChanel: (PayCenter.Enum.PayChannel)receiveExportModel.PayChannel,
                                                        promotionOrderStatus: receiveExportModel.PromotionOrderStatus, promotionSignStatus: receiveExportModel.PromotionSignStatus,
                                                        promotionID: receiveExportModel.PromotionID, promotionName: receiveExportModel.PromotionName,
                                                        promotionCouponStatus: receiveExportModel.PromotionCouponStatus,
                                                        promotionRefundStatus:receiveExportModel.PromotionRefundStatus, pageIndex: i, pageSize: pageSize);
                            if (searchOrderList != null && searchOrderList.Count > 0)
                            {
                                list.AddRange(searchOrderList);
                            }
                        }
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件List_Error");
                        return;
                    }
                    #endregion

                    #region 把数据转为DataTable
                    DataTable dt = GetOrderListDataTable(list);
                    #endregion

                    #region 生成相关变量
                    //基础地址
                    string basePaht = AppDomain.CurrentDomain.BaseDirectory;
                    //压缩文件名
                    string YaSuoFileName = "活动订单记录_" + GUDIHelper.GetBy16();
                    //压缩地址
                    string YaSuoFilePath = basePaht + "/Temp/OrderRecord/" + YaSuoFileName + ".zip";
                    //压缩错误信息
                    string errStr = string.Empty;
                    //生成一个存放文件的目录
                    var TempPath = basePaht + "/Temp/OrderRecord/" + findOneEntity.ID + "/";
                    #endregion

                    #region 到Excel
                    try
                    {
                        string fileName = "活动订单记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                        ExcelHelper.ExportExcel(dt, TempPath, fileName);
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "导出到Excel失败");
                        return;
                    }
                    #endregion

                    #region 压缩文件
                    // 对生成的Excel进行压缩，并取得压缩后的文件名称
                    bool issure = Zip.ZipFile(TempPath, YaSuoFilePath, out errStr);
                    if (!issure)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "压缩文件出错");
                        return;
                    }
                    #endregion

                    #region 清理临时目录
                    //删除临时目录
                    if (System.IO.Directory.Exists(TempPath))
                    {
                        System.IO.Directory.Delete(TempPath, true);
                    }
                    #endregion

                    #region 上传文件到OSS
                    var ossFileName = "活动订单记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + findOneEntity.ID + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["Site_Upload"];
                    if (!uploadUrl.EndsWith("/"))
                    {
                        uploadUrl = uploadUrl + "/";
                    }
                    var ossUrl = ConfigurationManager.AppSettings["Site_Oss"];
                    if (!ossUrl.EndsWith("/"))
                    {
                        ossUrl = ossUrl + "/";
                    }
                    try
                    {
                        var uploadResult = MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.ExportSuccess, url: ossUrl + uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName), desc: "");
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: uploadResult.Item1);
                        }
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "上传文件到服务器失败");
                        if (System.IO.File.Exists(YaSuoFilePath))
                        {
                            System.IO.File.Delete(YaSuoFilePath);
                        }
                        return;
                    }
                    if (System.IO.File.Exists(YaSuoFilePath))
                    {
                        System.IO.File.Delete(YaSuoFilePath);
                    }
                    #endregion
                }
            }
        }
        #endregion

        #region 转DT
        private static DataTable GetOrderListDataTable(List<PromotionOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("合单单号", typeof(string));
            table.Columns.Add("活动ID", typeof(string));
            table.Columns.Add("活动名称", typeof(string));
            table.Columns.Add("用户名", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("下单时间", typeof(string));
            table.Columns.Add("支付时间", typeof(string));
            table.Columns.Add("报名审核通过时间", typeof(string));
            table.Columns.Add("金额小计", typeof(string));
            table.Columns.Add("券优惠", typeof(string));
            table.Columns.Add("实付金额", typeof(string));
            table.Columns.Add("支付积分", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("交易状态", typeof(string));
            table.Columns.Add("报名状态", typeof(string));
            table.Columns.Add("发券状态", typeof(string));
            table.Columns.Add("退款状态", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("退还积分", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();

                row["订单号"] = model.OrderNo;
                row["合单单号"] = string.IsNullOrEmpty(model.ParentOrderNo) ? "--" : model.ParentOrderNo;
                row["活动ID"] = model.PromotionID;
                row["活动名称"] = model.PromotionName;
                row["用户名"] = model.UserName;
                row["手机号"] = model.Mobile;
                row["下单时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["支付时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty;
                row["报名审核通过时间"] = model.SignAuditPassTime.HasValue ? model.SignAuditPassTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty;
                row["金额小计"] = model.Amount.ToString("F2");
                row["券优惠"] = model.BenefitAmout.ToString("F2");
                row["实付金额"] = model.BenefitAmout>0?model.Amount.ToString("F2"): model.Amount.ToString("F2");
                row["支付积分"] = model.Bonus;
                row["支付方式"] = (int)model.PayType < 4 ? model.PayType.Description():"";
                row["支付渠道"] = PromotionPayChannelDict.Keys.Contains(model.PayChannel) ? PromotionPayChannelDict[model.PayChannel] : "";
                row["交易状态"] = PromotionOrderStatusDict.Keys.Contains(model.OrderStatus) ? PromotionOrderStatusDict[model.OrderStatus] : "";
                row["报名状态"] = PromotionSignStatusDict.Keys.Contains(model.SignStatus) ? PromotionSignStatusDict[model.SignStatus] : "";
                if (!(model.OrderStatus == PromotionOrderStatus.None || model.OrderStatus == PromotionOrderStatus.Payed
                                    || model.OrderStatus == PromotionOrderStatus.Unpay || model.OrderStatus == PromotionOrderStatus.SubmitSuccess))
                {
                    row["发券状态"] = model.CouponStatus == PromotionCouponStatus.None ? "无需发券" : (PromotionCouponStatusDict.Keys.Contains(model.CouponStatus) ? PromotionCouponStatusDict[model.CouponStatus] : "");
                }
                else
                {
                    row["发券状态"] = "";
                }
                var refundStatusDesc = "未退款";
                decimal refundAmount = 0;
                var refundBout = 0d;
                switch (model.RefundStatus)
                {
                    case PromotionRefundStatus.Refunding:
                        refundStatusDesc = "退款中";
                        break;
                    case PromotionRefundStatus.RefundAudit:
                        refundStatusDesc = "退款审核中";
                        break;
                    case PromotionRefundStatus.Refunded:
                        refundStatusDesc = "已退款";
                        refundAmount = Math.Round(model.Amount, 2);
                        refundBout = model.Bonus;
                        break;
                }
                row["退款状态"] = refundStatusDesc;
                row["退款金额"] = refundAmount;
                row["退还积分"] = refundBout;
                table.Rows.Add(row);
            }

            return table;
        }
        #endregion

        #region 枚举集合
        private static readonly Dictionary<PayCenter.Enum.PayChannel, string> PromotionPayChannelDict = new Dictionary<PayCenter.Enum.PayChannel, string>()
        {
            {PayCenter.Enum.PayChannel.AliAppPayV1, "支付宝" },
            {PayCenter.Enum.PayChannel.AliWapPayV1, "支付宝wap" },
            {PayCenter.Enum.PayChannel.WxMpPay, "微信公众平台支付" },
            {PayCenter.Enum.PayChannel.WxOpenPay, "微信开放平台支付" },
            {PayCenter.Enum.PayChannel.AliAppPay, "支付宝App支付" },
            {PayCenter.Enum.PayChannel.AliWapPay, "支付宝收银台支付" },
            {PayCenter.Enum.PayChannel.UnionPay, "银联全渠道" },
            {PayCenter.Enum.PayChannel.UmsWxPay, "银联商务" },
            {PayCenter.Enum.PayChannel.WxMin, "微信小程序" },
            {PayCenter.Enum.PayChannel.AliMinPay, "支付宝小程序" },

        };
        /// <summary>
        /// 活动支付方式
        /// </summary>
        private static readonly Dictionary<PromotionOrderStatus, string> PromotionOrderStatusDict = new Dictionary<PromotionOrderStatus, string>()
        {
            {PromotionOrderStatus.Unpay, "待支付" },
            {PromotionOrderStatus.Payed, "已支付" },
            {PromotionOrderStatus.Expired, "订单关闭" },
            {PromotionOrderStatus.AuditSuccess, "交易成功" },
            {PromotionOrderStatus.AuditFaile, "交易失败" },
            //{PromotionOrderStatus.SubmitSuccess, "提交成功" },
        };
        /// <summary>
        /// 活动支付方式
        /// </summary>
        private static readonly Dictionary<PromotionSignStatus, string> PromotionSignStatusDict = new Dictionary<PromotionSignStatus, string>()
        {
            {PromotionSignStatus.UnAudited, "待审核" },
            {PromotionSignStatus.SignSuccess, "报名成功" },
            {PromotionSignStatus.SignFaile, "报名失败" },
        };
        /// <summary>
        /// 发券状态
        /// </summary>
        private static readonly Dictionary<PromotionCouponStatus, string> PromotionCouponStatusDict = new Dictionary<PromotionCouponStatus, string>()
        {
            {PromotionCouponStatus.SendSuccess, "发券成功" },
            {PromotionCouponStatus.SendFaile, "发券失败" },
            {PromotionCouponStatus.Sending, "发券中" },
        };
        #endregion
    }
}
