using Mc.Custom.BIAPIClient.ContractModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using YiJia.Tenant.API.Util;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.ContractModel.BI;
using YiJia.Tenant.ContractModel.MP;
using YiJia.Tenant.ContractModel.YJ;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    /// <summary>
    /// 店铺租约分析
    /// </summary>
    public class ShopLeaseAnalysisController : BaseAPIController
    {
        /// <summary>
        /// 租约店铺分布
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ShopContractsAnalysisModel>>> DistributeAnalysis(ShopContractRequest request)
        {
            return await ShopDisAnalysisService.DistributeAnalysis(request);
        }

        /// <summary>
        /// 同步BI店铺
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageResponseModel<ShopContractsAnalysisModel>> DefendList(ShopDefendPageRequest request)
        {
            return await ShopDisAnalysisService.DefendList(request);
        }


        /// <summary>
        /// 同步BI店铺
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncBIShop(ShopDefendRequest request)
        {
            return await ShopDisAnalysisService.SyncBIShop(request, CMSUser);
        }

        /// <summary>
        /// 修改租户日期
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateShop(UpdateShopRequest request)
        {
            return await ShopDisAnalysisService.UpdateShop(request, CMSUser);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteShop(UpdateShopRequest request)
        {
            return await ShopDisAnalysisService.DeleteShop(request, CMSUser);
        }

        /// <summary>
        /// 商户下载
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ShopDownload(ShopDefendRequest request)
        {

            var title = "租约店铺列表";
            if (await DownLoadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownLoadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var shopList = await ShopDisAnalysisService.DefendAllList(request);

                DataTable dt = new DataTable();
                dt.Columns.Add("购物中心", typeof(string));
                dt.Columns.Add("楼层", typeof(string));
                dt.Columns.Add("铺位号", typeof(string));
                dt.Columns.Add("店铺名称", typeof(string));
                dt.Columns.Add("单元号", typeof(string));
                dt.Columns.Add("一级业态", typeof(string));
                dt.Columns.Add("二级业态", typeof(string));
                dt.Columns.Add("三级业态", typeof(string));
                dt.Columns.Add("起租日", typeof(string));
                dt.Columns.Add("到日期", typeof(string));
                if (shopList.Data != null)
                {
                    foreach (var item in shopList.Data)
                    {
                        DataRow dr = dt.NewRow();
                        dr["购物中心"] = item.MallName;
                        dr["楼层"] = item.FloorName;
                        dr["铺位号"] = item.DoorNo;
                        dr["店铺名称"] = item.ShopName;
                        dr["单元号"] = item.HouseNo;
                        dr["一级业态"] = item.FirstCategory;
                        dr["二级业态"] = item.SecondCategory;
                        dr["三级业态"] = item.ThirdCategory;
                        dr["起租日"] = item.EfftiveDate;
                        dr["到日期"] = item.ExpiredDate;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = title + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownLoadService.UpdateOne(id, fileName, filePath);
            },
            new ExportTableModel<ShopDefendRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        /// <summary>
        /// 导入商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ImportShops()
        {
            //检查是否是 multipart/form-data 
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }

            try
            {
                var provider = new MultipartMemoryStreamProvider();
                await Request.Content.ReadAsMultipartAsync(provider);
                var items = provider.Contents.Where(c => c.Headers.ContentDisposition.FileName != null);
                var file = items.FirstOrDefault();
                //读取
                var stream = await file.ReadAsStreamAsync();
                var fileName = file.Headers.ContentDisposition.FileName;
                var fileExt = fileName.Substring(fileName.LastIndexOf('.')).ToLower().Trim('\"');
                if (fileExt.Contains("xls") || fileExt.Contains("xlsx"))
                {
                    var sheet = ExportUtil.ExcelToSheet(stream, fileExt);
                    var imlist = new List<LeaseShop>();
                    for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
                    {
                        var row = sheet.GetRow(i);
                        try
                        {
                            // 商场ID	购物中心	楼层	铺位号	店铺ID	店铺名称	单元号	一级业态	二级业态	三级业态	起租日	到日期
                            var shop = new LeaseShop { };
                            ExportUtil.SetValue(row.GetCell(0), typeof(LeaseShop).GetProperty(nameof(LeaseShop.MallID)), shop);
                            ExportUtil.SetValue(row.GetCell(1), typeof(LeaseShop).GetProperty(nameof(LeaseShop.MallName)), shop);
                            ExportUtil.SetValue(row.GetCell(2), typeof(LeaseShop).GetProperty(nameof(LeaseShop.FloorName)), shop);
                            ExportUtil.SetValue(row.GetCell(3), typeof(LeaseShop).GetProperty(nameof(LeaseShop.DoorNo)), shop);
                            ExportUtil.SetValue(row.GetCell(4), typeof(LeaseShop).GetProperty(nameof(LeaseShop.ShopID)), shop);
                            ExportUtil.SetValue(row.GetCell(5), typeof(LeaseShop).GetProperty(nameof(LeaseShop.ShopName)), shop);
                            ExportUtil.SetValue(row.GetCell(6), typeof(LeaseShop).GetProperty(nameof(LeaseShop.HouseNo)), shop);
                            ExportUtil.SetValue(row.GetCell(7), typeof(LeaseShop).GetProperty(nameof(LeaseShop.FirstCategory)), shop);
                            ExportUtil.SetValue(row.GetCell(8), typeof(LeaseShop).GetProperty(nameof(LeaseShop.SecondCategory)), shop);
                            ExportUtil.SetValue(row.GetCell(9), typeof(LeaseShop).GetProperty(nameof(LeaseShop.ThirdCategory)), shop);
                            ExportUtil.SetValue(row.GetCell(10), typeof(LeaseShop).GetProperty(nameof(LeaseShop.EfftiveDate)), shop);
                            ExportUtil.SetValue(row.GetCell(11), typeof(LeaseShop).GetProperty(nameof(LeaseShop.ExpiredDate)), shop);
                            imlist.Add(shop);
                            // 更新或新增
                            await ShopDisAnalysisService.AddOrUpdateShop(shop, CMSUser);
                        }
                        catch                                                                                                                                                                                                                                                                                                                                    
                        {
                            continue;
                        }
                    }
                }
                else
                {
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = "只支持excel文件导入"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = ex.Message
                };
            }

            return new ResponseModel { };
        }
    }
}
