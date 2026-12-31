using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.Api.Filter;
using WuYue.BI.Api.Util;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Service;
using WuYue.BI.Service.MP;

namespace WuYue.BI.Api.Controllers.MP
{
    /// <summary>
    /// 车辆信息
    /// </summary>
    [RoutePrefix("api/vehicle")]
    public class VehicleController : BaseApiController
    {
        const int ExportPage = 50000;
        /// <summary>
        /// 进出场明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("eelist")]
        [HttpPost]
        [CheckPermission(PermissionList.WuYueParkBI_EntryAndExitList_Show)]
        public async Task<EntryAndExitResponse> EntryAndExitList(EntryAndExitRequest request)
        {
            if (!await CheckMallIds(request))
            {
                return new EntryAndExitResponse() { Code = -2, Message = "无权限" };
            }
            //#if DEBUG
            //            var jsonRes = await BIMPService.PostAsync("http://parkbi.api.mallcoo.cn/api/vehicle/eelist", JsonConvert.SerializeObject(request));
            //            var listRes = JsonConvert.DeserializeObject<EntryAndExitResponse>(jsonRes);
            //            return listRes;
            //#endif
            return await VehicleMPService.EntryAndExitList(request);
        }

        [HttpPost]
        [Route("eelistdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_EntryAndExitList_Export)]
        public async Task<ContractModel.ResponseModel> EntryAndExitListDownload(EntryAndExitRequest request)
        {
            //关闭导出功能
            return new ContractModel.ResponseModel() { };

            request.PageIndex = 1;
            request.PageSize = 0;
            var title = "进出场明细";
            //导出时间限制
            if (!(request.InTimeStart.HasValue && request.InTimeEnd.HasValue && request.InTimeEnd.Value - request.InTimeStart.Value < new TimeSpan(7, 0, 0, 0)))
            {
                return new ContractModel.ResponseModel() { Code = 3, Message = "最长只能导出7天的数据" };
            }
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ContractModel.ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ContractModel.ExportTableModel<EntryAndExitRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("车场名称", typeof(string));
                dt.Columns.Add("识别车牌", typeof(string));
                dt.Columns.Add("修改车牌", typeof(string));
                dt.Columns.Add("是否临停车", typeof(string));
                dt.Columns.Add("进场时间", typeof(string));
                dt.Columns.Add("出场时间", typeof(string));
                dt.Columns.Add("停留时长", typeof(string));
                dt.Columns.Add("车牌颜色", typeof(string));
                dt.Columns.Add("车辆类型", typeof(string));
                dt.Columns.Add("是否异常放行", typeof(string));
                dt.Columns.Add("进出状态", typeof(string));
                dt.Columns.Add("备注", typeof(string));
                //每次取10000条记录
                etm.Request.PageIndex = 1;
                etm.Request.PageSize = ExportPage;
                long exportCount = 0;
                long count = 0;
                do
                {
                    var listRes = await VehicleMPService.EntryAndExitList(etm.Request);
                    //测试
                    //#if DEBUG
                    //                    var jsonRes = await BIMPService.PostAsync("http://parkbi.api.mallcoo.cn/api/vehicle/eelist", JsonConvert.SerializeObject(etm.Request));
                    //                    var listRes = JsonConvert.DeserializeObject<EntryAndExitResponse>(jsonRes);
                    //#endif
                    count = listRes.Count;
                    var list = listRes.Data;
                    if (list != null)
                    {
                        exportCount += list.Count;
                        foreach (var item in list)
                        {
                            DataRow dr = dt.NewRow();
                            dr["商场名称"] = item.MallName;
                            dr["车场名称"] = item.ParkName;
                            dr["识别车牌"] = item.OcrCarNo;
                            dr["修改车牌"] = item.CorCarNo;
                            dr["是否临停车"] = item.ParkingTypeName;
                            dr["进场时间"] = item.InTime;
                            dr["出场时间"] = item.OutTime;
                            dr["停留时长"] = item.ParkingTimes;
                            dr["车牌颜色"] = item.PlateColor;
                            dr["车辆类型"] = item.CarType;
                            dr["是否异常放行"] = item.IsAbnormalRelease ? "是" : "";
                            dr["进出状态"] = item.InOutTypeName;
                            dr["备注"] = item.Remark;
                            dt.Rows.Add(dr);
                        }
                    }
                    else
                    {
                        break;
                    }
                    etm.Request.PageIndex++;
                } while (exportCount <= count);
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                dt.Dispose();
            }, new ContractModel.ExportTableModel<EntryAndExitRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ContractModel.ResponseModel()
            {
            };
        }


        /// <summary>
        /// 车牌修改记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("cclist")]
        [CheckPermission(PermissionList.WuYueParkBI_CarNoCorrectList_Show)]
        public async Task<CarNoCorrectResponse> CarNoCorrectList(CarNoCorrectRequest request)
        {
            if (!await CheckMallIds(request))
            {
                return new CarNoCorrectResponse() { Code = -2, Message = "无权限" };
            }
            return await VehicleMPService.CarNoCorrectList(request);
        }

        [HttpPost]
        [Route("cclistdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_CarNoCorrectList_Export)]
        public async Task<ContractModel.ResponseModel> CarNoCorrectListDownload(CarNoCorrectRequest request)
        {
            //关闭导出功能
            return new ContractModel.ResponseModel() { };

            request.PageIndex = 1;
            request.PageSize = 0;
            var title = "车牌修改记录";
            //导出时间限制
            if (!(request.CorTimeStart.HasValue && request.CorTimeEnd.HasValue && request.CorTimeEnd.Value - request.CorTimeStart.Value < new TimeSpan(7, 0, 0, 0)))
            {
                return new ContractModel.ResponseModel() { Code = 3, Message = "最长只能导出7天的数据" };
            }
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ContractModel.ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ContractModel.ExportTableModel<CarNoCorrectRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("车场名称", typeof(string));
                dt.Columns.Add("位置", typeof(string));
                dt.Columns.Add("识别车牌", typeof(string));
                dt.Columns.Add("修改车牌", typeof(string));
                dt.Columns.Add("修改时间", typeof(string));
                dt.Columns.Add("是否临停", typeof(string));
                dt.Columns.Add("错误原因", typeof(string));
                var list = (await VehicleMPService.CarNoCorrectList(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场名称"] = item.MallName;
                        dr["车场名称"] = item.ParkName;
                        dr["位置"] = item.PlaceName;
                        dr["识别车牌"] = item.OcrCarNo;
                        dr["修改车牌"] = item.CorCarNo;
                        dr["修改时间"] = item.CorTime;
                        dr["是否临停"] = item.ParkingTypeName;
                        dr["错误原因"] = item.Reason;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ContractModel.ExportTableModel<CarNoCorrectRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ContractModel.ResponseModel()
            {
            };
        }


        /// <summary>
        /// 异常放行记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("arlist")]
        [CheckPermission(PermissionList.WuYueParkBI_AbnormalReleaseList_Show)]
        public async Task<AbnormalReleaseResponse> AbnormalReleaseList(AbnormalReleaseRequest request)
        {
            if (!await CheckMallIds(request))
            {
                return new AbnormalReleaseResponse() { Code = -2, Message = "无权限" };
            }
            return await VehicleMPService.AbnormalReleaseList(request);
        }

        [HttpPost]
        [Route("arlistdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_AbnormalReleaseList_Export)]
        public async Task<ContractModel.ResponseModel> AbnormalReleaseListDownload(AbnormalReleaseRequest request)
        {
            if (!await CheckMallIds(request))
            {
                return new ContractModel.ResponseModel() { Code = -2, Message = "无权限" };
            }
            request.PageIndex = 1;
            request.PageSize = 0;
            var title = "异常放行记录";
            //导出时间限制
            if (!(request.OutTimeStart.HasValue && request.OutTimeEnd.HasValue && request.OutTimeEnd.Value - request.OutTimeStart.Value <= new TimeSpan(7, 0, 0, 0)))
            {
                return new ContractModel.ResponseModel() { Code = 3, Message = "最长只能导出7天的数据" };
            }
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ContractModel.ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ContractModel.ExportTableModel<AbnormalReleaseRequest>;
                try
                {

                    DataTable dt = new DataTable();
                    dt.Columns.Add("商场名称", typeof(string));
                    //dt.Columns.Add("车场名称", typeof(string));
                    dt.Columns.Add("识别车牌", typeof(string));
                    dt.Columns.Add("修改车牌", typeof(string));
                    dt.Columns.Add("进场时间", typeof(string));
                    dt.Columns.Add("出场时间", typeof(string));
                    dt.Columns.Add("应收金额", typeof(string));
                    dt.Columns.Add("实收金额", typeof(string));
                    dt.Columns.Add("放行原因", typeof(string));
                    var list = (await VehicleMPService.AbnormalReleaseList(etm.Request)).Data;
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            DataRow dr = dt.NewRow();
                            dr["商场名称"] = item.MallName;
                            //dr["车场名称"] = item.ParkName;
                            dr["识别车牌"] = item.OcrCarNo;
                            dr["修改车牌"] = item.CorCarNo;
                            dr["进场时间"] = item.InTime;
                            dr["出场时间"] = item.OutTime;
                            dr["应收金额"] = item.AccountNeed;
                            dr["实收金额"] = item.AmountReceived;
                            dr["放行原因"] = item.Reason;
                            dt.Rows.Add(dr);
                        }
                    }
                    var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                    var filePath = "";
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                    await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                }
                catch (Exception ex)
                {
                    //记录异常信息
                    await DownloadService.UpdateOne(etm.ID, "", null, ex.Message);
                }
            }, new ContractModel.ExportTableModel<AbnormalReleaseRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ContractModel.ResponseModel()
            {
            };
        }
    }
}
