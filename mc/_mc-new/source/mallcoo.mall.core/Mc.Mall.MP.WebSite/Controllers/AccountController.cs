using Mc.Mall.MP.Repository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.OPService.ContractModel;

using Mc.Mall.MP.WebSite.Filters;
using Mc.BI.Library.Service;
using Mc.Mall.MP.WebSite.Models;
using Mc.Util;
using Mc.Mall.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    
    public class AccountController : BaseController
    {
        #region 实例化
        private NewsRepo newsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<NewsRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        #endregion


        private string GetWeixin(long mallID)
        {
            string url = "";
            if (mallID > 0)
            {
                try
                {
                    var req = new MPConfigRequest
                    {
                        MallID = mallID
                    };

                    var res = Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMall(req);

                    if (res != null && res.Code == Mc.OPService.Code.CodeEnum.Success && res.Data != null)
                    {
                        url = res.Data;
                    }
                }
                catch { }
            }
            return url;
        }


        public ActionResult OprationTabJump()
        {
            //Redirect("");
            return View();
        }


        #region 上传Excel，根据Excel退款

        [CheckPermission(PermissionList.PromotionRefundAmount)]
        public ActionResult UploadExcel()
        {
            return View();
        }

        [CheckPermission(PermissionList.PromotionRefundAmount)]
        public async Task<JsonResult> ImportExcel()
        {
            var filePath = "";
            var errMeg = "";
            try
            {
                var upLoadFile = Request.Form.Files[0];
                if (upLoadFile == null)
                    return Json(new { success = false, err = "未找到要导出的文件" });
                filePath = Server.MapPath(string.Format("/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await upLoadFile.CopyToAsync(stream);
                }
                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
                if (dt == null)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return Json(new { success = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });
                }
                var columns = new List<string> { "支付中心订单号", "业务订单号", "支付金额" };
                if(dt.Columns.Count < columns.Count)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return Json(new { success = false, err = "Excel中列少于需要的数据列" });
                }
                for (var i = 0; i < columns.Count; i++)
                {
                    if (!columns.Contains(dt.Columns[i].ColumnName))
                    {
                    return Json(new { success = false, err = ("列" + dt.Columns[i].ColumnName.Replace("#", ".") + "不存在，请更新模板\n") });
                    }
                }
                var list = new List<ExcelModeItem>();
                ExcelModeItem model;
                bool isContinue = true;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    try
                    {
                        model = new ExcelModeItem();
                        var row = dt.Rows[i];

                        if (string.IsNullOrEmpty(row["支付中心订单号"].ToString()))
                        {
                            isContinue = false;
                            errMeg = $"第{i + 1}行的支付中心订单号没填写";
                            break;
                        }
                        model.PayCenterOrderID = row["支付中心订单号"].ToString();

                        if (string.IsNullOrEmpty(row["业务订单号"].ToString()))
                        {
                            isContinue = false;
                            errMeg = $"第{i + 1}行的业务订单号没填写";
                            break;
                        }
                        model.OrderNo = row["业务订单号"].ToString();

                        if (string.IsNullOrEmpty(row["支付金额"].ToString()))
                        {
                            isContinue = false;
                            errMeg = $"第{i + 1}行的支付金额没填写";
                            break;
                        }
                        decimal amount = 0;
                        if (!decimal.TryParse(row["支付金额"].ToString(),out amount))
                        {
                            isContinue = false;
                            errMeg = $"第{i + 1}行的支付金额填写错误";
                            break;
                        }
                        model.Amount = amount;

                        list.Add(model);
                    }
                    catch (Exception ex)
                    {
                        isContinue = false;
                        errMeg = $"第{i + 1}行的数据有问题";
                        break;
                    }
                }

                var index = 0;
                if (isContinue)
                {
                    var mess = "";

                    if (list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            index++;
                           var refundMess = await ExecuteRefund(item);
                            if(!string.IsNullOrEmpty(refundMess))
                            {
                                mess += $"{item.PayCenterOrderID}-{refundMess}；";
                            }
                            if(index % 100 == 0)
                            {
                                System.Threading.Thread.Sleep(100);
                            }
                        }
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                    return Json(new { success = true,err = mess });
                }
                else
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    return Json(new { success = false,err = errMeg });
                }

            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 退金额
        private async Task<string> ExecuteRefund(ExcelModeItem item)
        {
            var mess = "";
            var refundParam = new PayCenter.Protocol.Std.RefundRequest();
            refundParam.RefundNo = item.OrderNo;
            refundParam.OrderNo = item.PayCenterOrderID;
            // 多场次多人次时 使用订单金额
            refundParam.Amount = item.Amount;
            refundParam.OperatorUserId = 11;
            refundParam.OperatorName = "后台导入申请退款";
            refundParam.RefundDes = "后台导入申请退款";
            try
            {
                var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(request: refundParam); 
                if(refundResult != null) {
                    if(refundResult.Code != 1)
                    {
                        mess = refundResult.Message;
                    }
                }
            }
            catch
            {

            }
            return mess;
        }
        #endregion

    }
}