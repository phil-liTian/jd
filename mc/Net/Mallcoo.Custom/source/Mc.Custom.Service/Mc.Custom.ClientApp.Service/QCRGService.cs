using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.QCRG;
using Mc.MallService.ContractModel.DTO;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 全城热逛
    /// </summary>
    public class QCRGService : BaseBusiness
    {
        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<LocatModel>> GetGISLocat(ShoppingMall.ContractModel.GIS.GetLocatRequest request)
        {
            if (string.IsNullOrEmpty(request.Ing)) {
                return new ResponseModel<LocatModel>()
                {
                    Code = 0,
                    Message = "经度不能为空"
                };
            }
            if (string.IsNullOrEmpty(request.Lat))
            {
                return new ResponseModel<LocatModel>()
                {
                    Code = 0,
                    Message = "纬度不能为空"
                };
            }
            var gisLocatRes = await ShoppingMall.Service.Client.APIClient.GetInstance.GetGISLocat(request);
            if (gisLocatRes.Code == 1)
            {
                var result = new LocatModel()
                {
                    Province = gisLocatRes.Data.Province,
                    City = gisLocatRes.Data.City,
                    District = gisLocatRes.Data.District,
                    DistrictID = gisLocatRes.Data.AdCode,
                    CityID=gisLocatRes.Data.AdCode.Substring(0,4)+"00",
                    ProvinceID = gisLocatRes.Data.AdCode.Substring(0, 2) + "0000"
                };
                return new ResponseModel<LocatModel>()
                {
                    Data = result
                };
            }
            else {
                return new ResponseModel<LocatModel>()
                {
                    Code = gisLocatRes.Code,
                    Message = gisLocatRes.Message
                };
            }
        }
        /// <summary>
        /// 根据省市区
        /// 商场名称获取多个商场的团购列表
        /// </summary>
        public async Task<ResponseModel<List<MallTuanModel>>> GetMallTuan(MallTuanRequest request)
        {
            #region 获取商场
            var customQuery = new Dictionary<string, object>() { };
            if (request.ProvinceID.HasValue)
            {
                customQuery.Add("ProvinceID", request.ProvinceID);
            }
            if (request.CityID.HasValue)
            {
                customQuery.Add("CityID", request.CityID);
            }
            if (request.DistrictID.HasValue)
            {
                customQuery.Add("DistrictID", request.DistrictID);
            }
            List<long> mallIDList = null;
            if (customQuery.Count > 0||!string.IsNullOrEmpty(request.MallName)) {
                var mallRes = Mc.MallService.Client.APIClient.GetInstance.GetMallFlxList(new MallService.ContractModel.Request.GetMallFlxListRequest()
                {
                    CustomQuery = customQuery,
                    StatusList = new List<int>() {
                                         1
                                },
                    PageIndex = 1,
                    PageSize = 300,
                    Keywords= request.MallName
                });
                if (mallRes.Code == 1 && mallRes.Data != null && mallRes.Data.Data != null && mallRes.Data.Data.Data != null)
                {
                    mallIDList = mallRes.Data.Data.Data.Select(x => x.ID).ToList();
                }
            }
            if ((mallIDList == null || mallIDList.Count == 0) && (customQuery.Count > 0 || !string.IsNullOrEmpty(request.MallName)))
            {
                return new ResponseModel<List<MallTuanModel>>()
                {
                    Data = new List<MallTuanModel>()
                };
            }
            var tuanRes =await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuanListByMallIdsAsync(new Tuan.API.ContractModel.TuanList.GetTuanListByMallIdsRequest()
            {
                MallIDList = mallIDList,
                pageIndex = request.pageIndex,
                pageSize = request.pageSize
            });
            if (tuanRes.Code == 1&&tuanRes.Data!=null)
            {
                if (tuanRes.Data.Tuans==null) {
                    return new ResponseModel<List<MallTuanModel>>()
                    {
                        Data = new List<MallTuanModel>()
                    };
                }
                var selectMallIDList = tuanRes.Data.Tuans.GroupBy(x => x.MallId).Select(p => p.Key).ToList();
                #region 查询商场名称
                var seelctMallList = new List<MallDTO>();
                var selectMallRes=Mc.MallService.Client.APIClient.GetInstance.GetMallFlxList(new MallService.ContractModel.Request.GetMallFlxListRequest()
                {
                    MallIDList= selectMallIDList,
                    PageIndex=1,
                    PageSize= selectMallIDList.Count
                });
                if (selectMallRes.Code==1 && selectMallRes.Data != null && selectMallRes.Data.Data != null && selectMallRes.Data.Data.Data != null) 
                {
                    seelctMallList = selectMallRes.Data.Data.Data;
                }
                #endregion 
                var resultData = new List<MallTuanModel>();
                foreach (var item in tuanRes.Data.Tuans)
                {
                    var resultItem = new MallTuanModel()
                    {
                        TuanID = item.ID,
                        TuanName = item.Name,
                        MallID = item.MallId,
                        SmallImage = item.SmallImage,
                        BigImage = item.BigImage,
                        Price = item.Price,
                        MallName = seelctMallList.FirstOrDefault(x => x.ID == item.MallId)?.Name ?? "",
                        ShowPriceOnly=!item.IsCompatFullScore,
                        MarketPrice=item.MarketPrice,
                        Type=((int)item.Type)
                    };
                    if (!resultItem.ShowPriceOnly) 
                    {
                        if (item.Type == TuanType.Group)
                        {
                            if (!item.IsAllowScoreDeduct)
                            {
                                resultItem.PayAmount = item.GroupPrice;
                            }
                            else
                            {
                                resultItem.PayScore = item.GroupPayScore;
                                resultItem.PayAmount = item.GroupPayAmount;
                                if (item.IsAllowDynamicDeduct)
                                {
                                    resultItem.PayAmount = item.GroupPrice;
                                    resultItem.PayScore = 0;
                                }
                            }
                        }
                        else
                        {
                            if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct)
                            {
                                resultItem.PayScore = item.TuanPayScore;
                                resultItem.PayAmount = item.TuanPayAmount;
                            }
                            else
                            {
                                resultItem.ShowPriceOnly = true;
                            }
                        }
                    }
                    resultData.Add(resultItem);
                }
                return new ResponseModel<List<MallTuanModel>>()
                {
                    Data= resultData
                };
            }
            else 
            {
                return new ResponseModel<List<MallTuanModel>>()
                {
                    Code = tuanRes.Code,
                    Message = tuanRes.Message??"获取团购信息失败"
                };
            }
            #endregion

        }
        /// <summary>
        /// 获取省市
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ProvinceModel>>> GetRegion(BaseRequest request) 
        {
            #region 获取省
            var provinceRes =await Mc.Mall.Client.APIClient.GetInstance.GetRegionListByParentID(new Mall.Service.ContractModel.GetRegionSubSetRequest()
            {
                ParentID = 0
            }) ;
            var result = new List<ProvinceModel>();
            if (provinceRes.Code == 1) {
                List<Task> allTask = new List<Task>();
                foreach (var item in provinceRes.Data)
                {
                    var pyList = new List<string>();
                    #region 获取拼音
                    if (item.Name == "重庆市")
                    {
                        pyList = new List<string>()
                        {
                            "CHONGQINGSHI",
                            "CQS"
                        };
                    }
                    else 
                    {
                        bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(item.Name);
                        string py = Mc.Web.Util.Common.ConvertChineseToPinyin(item.Name, false, isContainsChineseLetter);
                        var shoppNamePinyin = py.ToUpper();
                        pyList = shoppNamePinyin.Split(',').ToList();
                    }
                    #endregion
                    result.Add(new ProvinceModel()
                    {
                        ProvinceCode = item.ID,
                        ProvinceInitials = pyList.Count>=2? pyList[1]:"",
                        ProvincePinyin = pyList.Count >= 1 ? pyList[0] : "",
                        ProvinceName=item.Name,
                        City = new List<CityModel>(),
                        ProvinceInitialsPinyin= string.IsNullOrEmpty(pyList.Count >= 2 ? pyList[1] : "") ?"": pyList[1].Substring(0,1)
                    });
                    allTask.Add(Task.Run(async () => {
                        var city = await GetCity(new Mall.Service.ContractModel.GetRegionSubSetRequest() { ParentID = item.ID });
                        var province = result.FirstOrDefault(x => x.ProvinceCode == item.ID);
                        if (province!=null) {
                            province.City = city;
                        }
                        if (city!=null&&city.Count==1) {
                            var districts= await GetDistrict(new Mall.Service.ContractModel.GetRegionSubSetRequest() { ParentID = city[0].CityCode });
                            if (province != null)
                            {
                                province.District = districts;
                            }
                        }
                    }));
                }
                Task.WaitAll(allTask.ToArray());
            }
            else {
                return new ResponseModel<List<ProvinceModel>>()
                {

                    Code = provinceRes.Code,
                    Message = provinceRes.Message
                };
            }
            return new ResponseModel<List<ProvinceModel>>()
            {
                Data=result
            };

            #endregion

        }
        /// <summary>
        /// 获取城市
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<CityModel>> GetCity(Mall.Service.ContractModel.GetRegionSubSetRequest request) 
        {
            var result = new List<CityModel>();
            var cityRes = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListByParentID(request);
            if (cityRes.Code == 1)
            {
                foreach (var item in cityRes.Data)
                {
                    #region 获取拼音
                    var pyList = new List<string>();
                    if (item.Name == "重庆市")
                    {
                        pyList = new List<string>()
                        {
                            "CHONGQINGSHI",
                            "CQS"
                        };
                    }
                    else 
                    {
                        bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(item.Name);
                        string py = Mc.Web.Util.Common.ConvertChineseToPinyin(item.Name, false, isContainsChineseLetter);
                        var shoppNamePinyin = py.ToUpper();
                        pyList = shoppNamePinyin.Split(',').ToList();
                    }

                    #endregion
                    result.Add(new CityModel()
                    {
                        CityCode = item.ID,
                        CityInitials = pyList.Count >= 2 ? pyList[1] : "",
                        CityPinyin = pyList.Count >= 1 ? pyList[0] : "",
                        CityName =item.Name,
                        CityInitialsPinyin=string.IsNullOrEmpty(pyList.Count >= 2 ? pyList[1] : "") ? "" : pyList[1].Substring(0, 1)
                    });
                }
                return result;
            }
            else 
            {
                return new List<CityModel>();
            }
        }
       /// <summary>
       /// 获取区
       /// </summary>
       /// <param name="request"></param>
       /// <returns></returns>
        private async Task<List<DistrictModel>> GetDistrict(Mall.Service.ContractModel.GetRegionSubSetRequest request)
        {
            var result = new List<DistrictModel>();
            var cityRes = await Mc.Mall.Client.APIClient.GetInstance.GetRegionListByParentID(request);
            if (cityRes.Code == 1)
            {
                foreach (var item in cityRes.Data)
                {
                    #region 获取拼音
                    var pyList = new List<string>();
                    if (item.Name == "重庆市")
                    {
                        pyList = new List<string>()
                        {
                            "CHONGQINGSHI",
                            "CQS"
                        };
                    }
                    else if (item.Name == "闵行区") {
                        
                        pyList = new List<string>()
                        {
                            "MINHANGQU",
                            "MHQ"
                        };
                    }
                    else
                    {
                        bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(item.Name);
                        string py = Mc.Web.Util.Common.ConvertChineseToPinyin(item.Name, false, isContainsChineseLetter);
                        var shoppNamePinyin = py.ToUpper();
                        pyList = shoppNamePinyin.Split(',').ToList();
                    }
                    #endregion
                    result.Add(new DistrictModel()
                    {
                        DistrictCode = item.ID,
                        DistrictInitials = pyList.Count >= 2 ? pyList[1] : "",
                        DistrictPinyin = pyList.Count >= 1 ? pyList[0] : "",
                        DistrictName = item.Name,
                        DistrictInitialsPinyin = string.IsNullOrEmpty(pyList.Count >= 2 ? pyList[1] : "") ? "" : pyList[1].Substring(0, 1)
                    });
                }
                return result;
            }
            else
            {
                return new List<DistrictModel>();
            }
        }

    }
}
