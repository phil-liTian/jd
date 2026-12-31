using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class UpdateRegionsBusiness
    {
        #region GetInstance
        private static Lazy<UpdateRegionsBusiness> _lazy = new Lazy<UpdateRegionsBusiness>(() => { return new UpdateRegionsBusiness(); });
        public static UpdateRegionsBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private UpdateRegionsBusiness() { }
        #endregion

        #region Repository Init

        /// <summary>
        ///Region仓储
        /// </summary>
        RegionRepository RegionRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<RegionRepository>(); } }

        /// <summary>
        /// 运费模板仓储
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<DeliverTemplateRepository>(); } }

        /// <summary>
        /// 用户地址仓储
        /// </summary>
        UserAddressRepository UserAddressRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<UserAddressRepository>(); } }

        #endregion

        /// <summary>
        /// 每次获取数据量
        /// </summary>
        const int _pageSize = 5000;

        #region 自治县匹配字典

        public Dictionary<string, string> ZizhiXianMapping = new Dictionary<string, string>()
        {
            { "青龙满族自治县" ,"青龙县" },
            { "丰宁满族自治县" ,"丰宁县" },
            { "宽城满族自治县" ,"宽城县" },
            { "围场满族蒙古族自治县" ,"围场县" },
            { "孟村回族自治县" ,"孟村县" },
            { "大厂回族自治县" ,"大厂县" },
            { "鄂伦春自治旗" ,"鄂伦春自治旗" },
            { "鄂温克族自治旗" ,"鄂温旗" },
            { "岫岩满族自治县" ,"岫岩县" },
            { "新宾满族自治县" ,"新宾县" },
            { "清原满族自治县" ,"清原县" },
            { "本溪满族自治县" ,"本溪县" },
            { "桓仁满族自治县" ,"桓仁县" },
            { "宽甸满族自治县" ,"宽甸县" },
            { "阜新蒙古族自治县" ,"阜新县" },
            { "伊通满族自治县" ,"伊通县" },
            { "长白朝鲜族自治县" ,"长白县" },
            { "杜尔伯特蒙古族自治县" ,"杜尔伯县" },
            { "景宁畲族自治县" ,"景宁县" },
            { "长阳土家族自治县" ,"长阳土县" },
            { "五峰土家族自治县" ,"五峰县" },
            { "城步苗族自治县" ,"城步县" },
            { "江华瑶族自治县" ,"江华县" },
            { "麻阳苗族自治县" ,"麻阳县" },
            { "新晃侗族自治县" ,"新晃县" },
            { "芷江侗族自治县" ,"芷江县" },
            { "靖州苗族侗族自治县" ,"靖州县" },
            { "通道侗族自治县" ,"通道县" },
            { "乳源瑶族自治县" ,"乳源县" },
            { "连山壮族瑶族自治县" ,"连山县" },
            { "连南瑶族自治县" ,"连南县" },
            { "融水苗族自治县" ,"融水县" },
            { "三江侗族自治县" ,"三江县" },
            { "龙胜各族自治县" ,"龙胜县" },
            { "恭城瑶族自治县" ,"恭城县" },
            { "隆林各族自治县" ,"隆林县" },
            { "富川瑶族自治县" ,"富川县" },
            { "罗城仫佬族自治县" ,"罗城县" },
            { "环江毛南族自治县" ,"环江县" },
            { "巴马瑶族自治县" ,"巴马县" },
            { "都安瑶族自治县" ,"都安县" },
            { "大化瑶族自治县" ,"大化县" },
            { "金秀瑶族自治县" ,"金秀县" },
            { "石柱土家族自治县" ,"石柱县" },
            { "秀山土家族苗族自治县" ,"秀山县" },
            { "酉阳土家族苗族自治县" ,"酉阳县" },
            { "彭水苗族土家族自治县" ,"彭水县" },
            { "北川羌族自治县" ,"北川县" },
            { "峨边彝族自治县" ,"峨边县" },
            { "马边彝族自治县" ,"马边县" },
            { "木里藏族自治县" ,"木里县" },
            { "道真仡佬族苗族自治县" ,"道真县" },
            { "务川仡佬族苗族自治县" ,"务川县" },
            { "镇宁布依族苗族自治县" ,"镇宁县" },
            { "关岭布依族苗族自治县" ,"关岭县" },
            { "紫云苗族布依族自治县" ,"紫云县" },
            { "玉屏侗族自治县" ,"玉屏县" },
            { "印江土家族苗族自治县" ,"印江县" },
            { "沿河土家族自治县" ,"沿河县" },
            { "松桃苗族自治县" ,"松桃县" },
            { "三都水族自治县" ,"三都县" },
            { "石林彝族自治县" ,"石林县" },
            { "禄劝彝族苗族自治县" ,"禄劝县" },
            { "寻甸回族彝族自治县" ,"寻甸县" },
            { "峨山彝族自治县" ,"峨山县" },
            { "新平彝族傣族自治县" ,"新平县" },
            { "玉龙纳西族自治县" ,"玉龙县" },
            { "宁蒗彝族自治县" ,"宁蒗县" },
            { "宁洱哈尼族彝族自治县" ,"宁洱县" },
            { "墨江哈尼族自治县" ,"墨江县" },
            { "景东彝族自治县" ,"景东县" },
            { "景谷傣族彝族自治县" ,"景谷县" },
            { "江城哈尼族彝族自治县" ,"江城县" },
            { "澜沧拉祜族自治县" ,"澜沧县" },
            { "西盟佤族自治县" ,"西盟县" },
            { "耿马傣族佤族自治县" ,"耿马县" },
            { "沧源佤族自治县" ,"沧源县" },
            { "屏边苗族自治县" ,"屏边县" },
            { "河口瑶族自治县" ,"河口县" },
            { "漾濞彝族自治县" ,"漾濞县" },
            { "南涧彝族自治县" ,"南涧县" },
            { "巍山彝族回族自治县" ,"巍山县" },
            { "贡山独龙族怒族自治县" ,"贡山县" },
            { "兰坪白族普米族自治县" ,"兰坪县" },
            { "维西傈僳族自治县" ,"维西傈县" },
            { "张家川回族自治县" ,"张家川县" },
            { "天祝藏族自治县" ,"天祝县" },
            { "肃南裕固族自治县" ,"肃南县" },
            { "肃北蒙古族自治县" ,"肃北县" },
            { "阿克塞哈萨克族自治县" ,"阿克塞县" },
            { "东乡族自治县" ,"东乡族自治县" },
            { "大通回族土族自治县" ,"大通县" },
            { "民和回族土族自治县" ,"民和县" },
            { "互助土族自治县" ,"互助县" },
            { "化隆回族自治县" ,"化隆县" },
            { "循化撒拉族自治县" ,"循化县" },
            { "门源回族自治县" ,"门源县" },
            { "河南蒙古族自治县" ,"河南蒙古族自治县" },
            { "巴里坤哈萨克自治县" ,"巴里坤县" },
            { "木垒哈萨克自治县" ,"木垒哈县" },
            { "焉耆回族自治县" ,"焉耆县" },
            { "察布查尔锡伯自治县" ,"察布县" },
            { "和布克赛尔蒙古自治县" ,"和布克赛尔县"}
        };
        #endregion

        #region 省份行政编码字典

        public Dictionary<string, int> ProvinceADCodeList = new Dictionary<string, int>()
        {
            { "北京",110000},
            { "天津",120000},
            { "河北省",130000},
            { "山西省",140000},
            { "内蒙古自治区",150000},
            { "辽宁省",210000},
            { "吉林省",220000},
            { "黑龙江省",230000},
            { "上海",310000},
            { "江苏省",320000},
            { "浙江省",330000},
            { "安徽省",340000},
            { "福建省",350000},
            { "江西省",360000},
            { "山东省",370000},
            { "河南省",410000},
            { "湖北省",420000},
            { "湖南省",430000},
            { "广东省",440000},
            { "广西壮族自治区",450000},
            { "海南省",460000},
            { "重庆",500000},
            { "四川省",510000},
            { "贵州省",520000},
            { "云南省",530000},
            { "西藏自治区",540000},
            { "陕西省",610000},
            { "甘肃省",620000},
            { "青海省",630000},
            { "宁夏回族自治区",640000},
            { "新疆维吾尔自治区",650000},
            { "台湾省",710000},
            { "香港特别行政区",810000},
            { "澳门特别行政区",820000}
        };

        #endregion

        public Dictionary<string, int> DirectCityNameAndID = new Dictionary<string, int>() {
            { "上海",310100},
            { "北京",110100},
            { "天津",120100},
            { "重庆",500100},
            { "香港特别行政区",810100},
            { "澳门特别行政区",820100},
        };

        /// <summary>
        /// 同步JD地址库
        /// </summary>
        public void SyncRegionFromJD()
        {
            #region 调用JD接口,查询一级地址

            ProvinceQueryRequest provinceQueryRequest = new ProvinceQueryRequest() { };

            var provinceQueryResponse = JDProductService.GetInstance.InvokeJDAPI<List<ProvinceQueryResponse>>(provinceQueryRequest, JDUrlConfig.ProvinceQuery);

            #endregion

            #region 插入省份到Region表中
            List<Region> regionProvinceList = new List<Region>();
            var provinceDic = RegionRep.GetList(x => x.Depth == 1 && x.ParentID == 0).ToDictionary(x => x.Name);
            foreach (var province in provinceQueryResponse.value)
            {
                if (provinceDic.ContainsKey(province.name))
                {
                    continue;
                }
                Region region = new Region()
                {
                    ID = province.id,
                    Name = province.name,
                    ParentID = 0,
                    Depth = 1,
                    CreateTime = DateTime.Now
                };
                regionProvinceList.Add(region);
            }
            if (regionProvinceList.Count > 0)
            {
                RegionRep.InsertBatch(regionProvinceList);//插入所有省份信息
            }

            #endregion

            foreach (var province in provinceQueryResponse.value)
            {
                var isDirectCity = false;//是否为直辖市
                var cityDic = RegionRep.GetList(x => x.ParentID == province.id).ToDictionary(x => x.Name);

                #region 插入city到Region表中

                #region 直辖市，新增一条depth=2, name为直辖市名称的region数据

                if (province.name == "上海" || province.name == "北京" || province.name == "天津" || province.name == "重庆")
                {
                    isDirectCity = true;

                    if (cityDic.ContainsKey(province.name + "市") == false)
                    {
                        Region region = new Region()
                        {
                            ID = DirectCityNameAndID[province.name],
                            Name = province.name + "市",
                            ParentID = province.id,
                            Depth = 2,
                            CreateTime = DateTime.Now
                        };
                        RegionRep.Insert(region);

                    }
                    cityDic = RegionRep.GetList(x => x.ParentID == DirectCityNameAndID[province.name]).ToDictionary(x => x.Name);
                }
                #endregion

                var cityQueryResponse = JDProductService.GetInstance.InvokeJDAPI<List<CityQueryResponse>>(new CityQueryRequest() { parentId = province.id }, JDUrlConfig.CityQuery, false);

                if (cityQueryResponse.success == false)
                {
                    string msg = cityQueryResponse.resultMsg;
                    continue;
                }

                List<Region> regionCityList = new List<Region>();
                foreach (var city in cityQueryResponse.value)
                {
                    if (cityDic.ContainsKey(city.name))
                    {
                        continue;
                    }
                    Region region = new Region()
                    {
                        ID = city.id,
                        Name = city.name,
                        ParentID = isDirectCity ? DirectCityNameAndID[province.name] : province.id,
                        Depth = isDirectCity ? 3 : 2,
                        CreateTime = DateTime.Now
                    };
                    regionCityList.Add(region);
                }
                if (regionCityList.Count > 0)
                {
                    RegionRep.InsertBatch(regionCityList);//插入所有city信息
                }

                #endregion

                foreach (var city in cityQueryResponse.value)
                {
                    var countyQueryResponse = JDProductService.GetInstance.InvokeJDAPI<List<CountyQueryResponse>>(new CountyQueryRequest() { parentId = city.id }, JDUrlConfig.CountyQuery, false);

                    if (countyQueryResponse.success == false)
                    {
                        string msg = countyQueryResponse.resultMsg;
                        continue;
                    }

                    #region 插入county到Region表中
                    List<Region> regionCountyList = new List<Region>();
                    var countyDic = RegionRep.GetList(x => x.ParentID == city.id).ToDictionary(x => x.Name);
                    foreach (var county in countyQueryResponse.value)
                    {
                        if (countyDic.ContainsKey(county.name))
                        {
                            continue;
                        }
                        Region region = new Region()
                        {
                            ID = county.id,
                            Name = county.name,
                            ParentID = city.id,
                            Depth = isDirectCity ? 4 : 3,
                            CreateTime = DateTime.Now
                        };
                        regionCountyList.Add(region);
                    }
                    if (regionCountyList.Count > 0)
                    {
                        RegionRep.InsertBatch(regionCountyList);//插入所有county信息
                    }

                    #endregion

                    if (isDirectCity == false)
                    {
                        //直辖市，四级地址查询肯定为空
                        foreach (var county in countyQueryResponse.value)
                        {
                            var townQueryResponse = JDProductService.GetInstance.InvokeJDAPI<List<TownQueryResponse>>(new TownQueryRequest() { parentId = county.id }, JDUrlConfig.TownQuery, false);

                            if (townQueryResponse.success == false)
                            {
                                if (townQueryResponse.resultCode != "50101")
                                {
                                    string msg = townQueryResponse.resultMsg;
                                }
                                continue;
                            }
                            #region 插入town到Region表中
                            List<Region> regionTownList = new List<Region>();
                            var townDic = RegionRep.GetList(x => x.ParentID == county.id).ToDictionary(x => x.Name);
                            foreach (var town in townQueryResponse.value)
                            {
                                if (townDic.ContainsKey(town.name))
                                {
                                    continue;
                                }
                                Region region = new Region()
                                {
                                    ID = town.id,
                                    Name = town.name,
                                    ParentID = county.id,
                                    Depth = isDirectCity ? 5 : 4,
                                    CreateTime = DateTime.Now
                                };
                                regionTownList.Add(region);
                            }
                            if (regionTownList.Count > 0)
                            {
                                RegionRep.InsertBatch(regionTownList);//插入所有town信息
                            }
                            #endregion
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 同步腾讯地址库
        /// </summary>
        public void SyncRegionFromTX()
        {
            #region 插入省数据
            
            var provinceDic = RegionRep.GetList(x => x.Depth == 1 && x.ParentID == 0).ToDictionary(x => x.ID);
            List<Region> regionProvinceList = new List<Region>();
            foreach (var province in ProvinceADCodeList)
            {
                if (provinceDic.ContainsKey(province.Value))
                {
                    continue;
                }
                Region region = new Region()
                {
                    ID = province.Value,
                    Name = province.Key,
                    ParentID = 0,
                    Depth = 1,
                    CreateTime = DateTime.Now
                };
                regionProvinceList.Add(region);
            }
            if (regionProvinceList.Count > 0)
            {
                RegionRep.InsertBatch(regionProvinceList);//插入所有省份信息
            }

            #endregion

            #region 调用腾讯lbs接口

            foreach (var province in ProvinceADCodeList)
            {
                try
                {
                    //海南省需要特殊处理
                    if (province.Key == "海南省")
                    {
                        HaiNanDispose(province.Key, province.Value);
                        continue;
                    }

                    DistrictResponse cityRes = GISService.GetInstance.InvokeDistrict(province.Value.ToString());
                    if (cityRes.status != 0 || cityRes.result.Count > 1)
                    {
                        string msg = "异常情况，需要排查";
                        continue;
                    }

                    #region 插入到City中
                    var cityDic = RegionRep.GetList(x => x.ParentID == province.Value).ToDictionary(x => x.ID);
                    List<Region> regionCityList = new List<Region>();
                    //是否为直辖市或者香港特别行政区
                    var isDirectCity = false;
                    if (DirectCityNameAndID.ContainsKey(province.Key))
                    {
                        isDirectCity = true;
                        if (cityDic.ContainsKey(province.Value) == false)
                        {
                            Region region = new Region()
                            {
                                ID = DirectCityNameAndID[province.Key],
                                Name = province.Key=="香港特别行政区"? "香港特别行政区" : province.Key == "澳门特别行政区" ? "澳门特别行政区" :province.Key + "市",
                                ParentID = province.Value,
                                Depth = 2,
                                CreateTime = DateTime.Now
                            };
                            RegionRep.Insert(region);
                        }
                        cityDic = RegionRep.GetList(x => x.ParentID == DirectCityNameAndID[province.Key]).ToDictionary(x => x.ID);
                    }

                    foreach (var city in cityRes.result[0])
                    {
                    
                        if (cityDic.ContainsKey(city.id))
                        {
                            continue;
                        }
                        Region region = new Region()
                        {
                            ID = city.id,
                            Name = city.fullname,
                            ParentID = isDirectCity ? DirectCityNameAndID[province.Key] : province.Value,
                            Depth = isDirectCity?3:2,
                            CreateTime = DateTime.Now
                        };
                        regionCityList.Add(region);
                    }
                    if (regionCityList.Count > 0)
                    {
                        RegionRep.InsertBatch(regionCityList);//插入所有city信息
                    }

                    #endregion

                    foreach (var city in cityRes.result[0])
                    {
                        DistrictResponse countyRes = GISService.GetInstance.InvokeDistrict(city.id.ToString());
                        if (countyRes.status != 0 || countyRes.result.Count > 1)
                        {
                            string msg = "异常情况，需要排查";
                            continue;
                        }

                        #region 插入到County中
                        var countyDic = RegionRep.GetList(x => x.ParentID == city.id).ToDictionary(x => x.ID);
                        List<Region> regionCountyList = new List<Region>();
                        foreach (var county in countyRes.result[0])
                        {
                            if (countyDic.ContainsKey(county.id))
                            {
                                continue;
                            }
                            Region region = new Region()
                            {
                                ID = county.id,
                                Name = county.fullname,
                                ParentID = city.id,
                                Depth = isDirectCity ? 4 : 3,
                                CreateTime = DateTime.Now
                            };
                            regionCountyList.Add(region);
                        }
                        if (regionCountyList.Count > 0)
                        {
                            RegionRep.InsertBatch(regionCountyList);//插入所有county信息
                        }
                        #endregion

                        if (isDirectCity == true)
                        {
                            continue;//直辖市无需继续
                        }

                        foreach (var county in countyRes.result[0])
                        {
                            DistrictResponse townRes = GISService.GetInstance.InvokeDistrict(county.id.ToString());
                            
                            if (townRes.status == 363)
                            {
                                continue;//363一般是因为3级地址下没有四级地址
                            }

                            if (townRes.status!=0 || townRes.result.Count > 1)
                            {
                                string msg = "异常情况，需要排查";

                                continue;
                            }

                            #region 插入到Town中
                            var townDic = RegionRep.GetList(x => x.Depth == 4 && x.ParentID == county.id).ToDictionary(x => x.ID);
                            List<Region> regionTownList = new List<Region>();
                            foreach (var town in townRes.result[0])
                            {
                                if (townDic.ContainsKey(town.id))
                                {
                                    continue;
                                }
                                Region region = new Region()
                                {
                                    ID = town.id,
                                    Name = town.fullname,
                                    ParentID = county.id,
                                    Depth = 4,
                                    CreateTime = DateTime.Now
                                };
                                regionTownList.Add(region);
                            }
                            if (regionTownList.Count > 0)
                            {
                                RegionRep.InsertBatch(regionTownList);//插入所有county信息
                            }

                            #endregion
                        }

                    }

                }
                catch (Exception ex)
                {
                    string mes = ex.Message.ToString();
                }
            }

            #endregion

            #region 海南省数据特殊处理


            #endregion
        }

        /// <summary>
        /// 海南省的异常处理
        /// </summary>
        /// <param name="provinceName"></param>
        /// <param name="provinceID"></param>
        private void HaiNanDispose(string provinceName, int provinceID)
        {
            if (provinceName != "海南省")
            {
                return;
            }

            DistrictResponse cityRes = GISService.GetInstance.InvokeDistrict(provinceID.ToString());
            if (cityRes.status != 0 || cityRes.result.Count > 1)
            {
                string msg = "异常情况，需要排查";
                return;
            }


            List<int> notSpecialIDs = new List<int>() {
                460100,
                460200,
                460300,
                460400
            };

            #region 插入到City中
            
            List<Region> regionCityList = new List<Region>();
            

            //删除已经生成的所有2级地址
            RegionRep.DeleteMany(x => x.ParentID == provinceID);

            //插入省直辖县级行政区划
            Region regionS = new Region()
            {
                ID = 469000,
                Name = "省直辖县级行政区划",
                ParentID = provinceID,
                Depth = 2,
                CreateTime = DateTime.Now
            };
            RegionRep.Insert(regionS);
            
            //是否为省直辖县级行政区划
            
            foreach (var city in cityRes.result[0])
            {
                var isSpecial = true;
                if (notSpecialIDs.Contains(city.id)) {
                    isSpecial = false;
                }

                Region region = new Region()
                {
                    ID = city.id,
                    Name = city.fullname,
                    ParentID = isSpecial ? 469000 : provinceID,
                    Depth = isSpecial ? 3 : 2,
                    CreateTime = DateTime.Now
                };
                regionCityList.Add(region);
            }
            if (regionCityList.Count > 0)
            {
                RegionRep.InsertBatch(regionCityList);//插入所有city信息
            }

            #endregion

            foreach (var city in cityRes.result[0])
            {
                var isSpecial = true;
                if (notSpecialIDs.Contains(city.id))
                {
                    isSpecial = false;
                }

                DistrictResponse countyRes = GISService.GetInstance.InvokeDistrict(city.id.ToString());
                if (countyRes.status != 0 || countyRes.result.Count > 1)
                {
                    string msg = "异常情况，需要排查";
                    continue;
                }

                #region 插入到County中
                RegionRep.DeleteMany(x => x.ParentID == city.id);//删除所有的三级地址
                List<Region> regionCountyList = new List<Region>();
                foreach (var county in countyRes.result[0])
                {
                    Region region = new Region()
                    {
                        ID = county.id,
                        Name = county.fullname,
                        ParentID = city.id,
                        Depth = isSpecial ? 4 : 3,
                        CreateTime = DateTime.Now
                    };
                    regionCountyList.Add(region);
                }
                if (regionCountyList.Count > 0)
                {
                    RegionRep.InsertBatch(regionCountyList);//插入所有county信息
                }
                #endregion

                //if (isDirectCity == true)
                //{
                //    continue;//直辖市无需继续
                //}

                foreach (var county in countyRes.result[0])
                {
                    DistrictResponse townRes = GISService.GetInstance.InvokeDistrict(county.id.ToString());

                    if (townRes.status == 363)
                    {
                        continue;//363一般是因为3级地址下没有四级地址
                    }

                    if (townRes.status != 0 || townRes.result.Count > 1)
                    {
                        string msg = "异常情况，需要排查";

                        continue;
                    }

                    #region 插入到Town中
                    RegionRep.DeleteMany(x=>x.ParentID == county.id);//删除所有的四级地址
                    List<Region> regionTownList = new List<Region>();
                    foreach (var town in townRes.result[0])
                    {
                        Region region = new Region()
                        {
                            ID = town.id,
                            Name = town.fullname,
                            ParentID = county.id,
                            Depth = isSpecial ? 5 : 4,
                            CreateTime = DateTime.Now
                        };
                        regionTownList.Add(region);
                    }
                    if (regionTownList.Count > 0)
                    {
                        RegionRep.InsertBatch(regionTownList);//插入所有town信息
                    }

                    #endregion
                }

            }
        }

        /// <summary>
        /// 运费模板 数据修复
        /// 1.省市区重新映射
        /// 2.DetailList中AreaIds，AreaNames重新映射
        /// </summary>
        public void UpdateDeliveryTemplate()
        {
            var DTList = DeliverTemplateRep.GetList();

            foreach (var dt in DTList)
            {
                try
                {
                    #region province映射
                    if (dt.ProvinceID != 0)
                    {
                        var province = MappingRegion(1, dt.Province,dt.ProvinceID);

                        if (province.ID > 0)
                        {
                            dt.ProvinceID = province.ID;
                            dt.Province = province.Name;
                        }
                        else
                        {
                            Console.WriteLine("DeliveryTemplate,ID="+dt.ID+"Province未匹配成功");
                            continue;
                        }

                    }
                    #endregion

                    #region city映射
                    if (dt.CityID != 0)
                    {
                        var city = MappingRegion(2, dt.City,dt.CityID, provinceName: dt.Province, provinceId: dt.ProvinceID);

                        if (city.ID > 0)
                        {
                            dt.City = city.Name;
                            dt.CityID = city.ID;
                        }
                        else
                        {
                            Console.WriteLine("DeliveryTemplate,ID=" + dt.ID + "City未匹配成功");
                            continue;
                        }

                    }

                    #endregion

                    #region county映射

                    if (dt.DistrictID != 0)
                    {
                        var county = MappingRegion(3, dt.District,dt.DistrictID, provinceName: dt.Province, provinceId: dt.ProvinceID, cityName: dt.City, cityId: dt.CityID);

                        if (county.ID > 0)
                        {
                            dt.District = county.Name;
                            dt.DistrictID = county.ID;
                        }
                        else
                        {
                            Console.WriteLine("DeliveryTemplate,ID=" + dt.ID + "County未匹配成功");
                            continue;
                        }

                    }

                    #endregion

                    #region DetailList映射

                    foreach (var detail in dt.DetailList)
                    {
                        if (detail.AreaNames == null || detail.AreaIds.Count <= 0)
                        {
                            continue;
                        }
                        var areaNames = detail.AreaNames.Split(',').ToList();
                        var areaIds = detail.AreaIds;

                        List<int> newAreaIds = new List<int>();
                        List<string> newAreaNames = new List<string>();

                        #region Detail中的Area处理

                        for (int i = 0; i < detail.AreaIds.Count; i++)
                        {
                            var areaName = areaNames[i];
                            var areaId = detail.AreaIds[i];

                            if (areaId <= 0)
                            {
                                continue;
                            }

                            //1.匹配省
                            var areaMapped = MappingRegion(1, areaName, areaId);
                            if (areaMapped.ID != 0)
                            {
                                newAreaIds.Add(areaMapped.ID);
                                newAreaNames.Add(areaMapped.Name);
                                continue;
                            }

                            //2.匹配市
                            areaMapped = MappingRegion(2, areaName, areaId);
                            if (areaMapped.ID != 0)
                            {
                                newAreaIds.Add(areaMapped.ID);
                                newAreaNames.Add(areaMapped.Name);
                                continue;
                            }

                            Console.WriteLine("DeliverTemplate: AREA未匹配成功，ID="+dt.ID+",areaName="+ areaName);

                            if (areaName != "海外")
                            {
                                string msg = "异常情况，需要排查";
                            }
                        }

                        #endregion

                        detail.AreaNames = string.Join(",", newAreaNames);
                        detail.AreaIds = newAreaIds;
                    }

                    #endregion

                    UpdateDTEntity(dt);//跟新修复过的数据
                }
                catch (Exception ex)
                {
                    Console.WriteLine("运费模板"+dt.ID+"更新失败，原因:"+ex.Message.ToString()); 
                }
            }
        }

        /// <summary>
        /// 更新用户地址
        /// </summary>
        /// <param name="skip"></param>
        public void UpdateUserAddress(int skip)
        {
            var list = UserAddressRep.GetList(skip: skip * _pageSize, limit: _pageSize,
                 includeFieldExp: i => new { i.ID, i.Province, i.ProvinceID, i.City, i.CityID, i.District, i.DistrictID });

            if (list != null && list.Count > 0)
            {
                foreach (var userAddr in list)
                {
                    try
                    {

                        #region province映射
                        if (userAddr.ProvinceID != 0)
                        {
                            var province = MappingRegion(1, userAddr.Province,userAddr.ProvinceID);

                            if (province.ID > 0)
                            {
                                userAddr.ProvinceID = province.ID;
                                userAddr.Province = province.Name;
                            }
                            else
                            {
                                Console.WriteLine("UserAddress表，ID=" + userAddr.ID + "province无法匹配");
                                continue;
                            }
                        }
                        #endregion

                        #region city映射
                        if (userAddr.CityID != 0)
                        {
                            var city = MappingRegion(2, userAddr.City,userAddr.CityID, provinceName: userAddr.Province, provinceId: userAddr.ProvinceID);

                            if (city.ID > 0)
                            {
                                userAddr.City = city.Name;
                                userAddr.CityID = city.ID;
                            }
                            else
                            {
                                Console.WriteLine("UserAddress表，ID=" + userAddr.ID + "city无法匹配");
                                continue;
                            }

                        }
                        #endregion

                        #region county映射

                        if (userAddr.DistrictID != 0)
                        {
                            var county = MappingRegion(3, userAddr.District,userAddr.DistrictID, provinceName: userAddr.Province, provinceId: userAddr.ProvinceID, cityName: userAddr.City, cityId: userAddr.CityID);

                            if (county.ID > 0)
                            {
                                userAddr.District = county.Name;
                                userAddr.DistrictID = county.ID;
                            }
                            else
                            {
                                Console.WriteLine("UserAddress表，ID=" + userAddr.ID + "county无法匹配");
                                continue;
                            }
                        }
                        #endregion

                        //更新Region表
                        UserAddressRep.UpdateOne(x => x.ID == userAddr.ID, u => u
                                                             .Set(t => t.Province, userAddr.Province)
                                                             .Set(t => t.ProvinceID, userAddr.ProvinceID)
                                                             .Set(t => t.CityID, userAddr.CityID)
                                                             .Set(t => t.City, userAddr.City)
                                                             .Set(t => t.DistrictID, userAddr.DistrictID)
                                                             .Set(t => t.District, userAddr.District));

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("用户地址" + userAddr.ID + "更新失败，原因:" + ex.Message.ToString());
                    }
                }
            }

            if (list.Count() == _pageSize)
            {
                skip += 1;
                UpdateUserAddress(skip);
            }
        }

        public void UpdateOrder(int skip)
        {
            List<Order> orderList = new List<Order>();
            using (var work = new OrderUnitOfWork())
            {
                var predicate = PredicateBuilder.True<Order>().And(r => r.DeliverType==Enum.DeliverType.Logistics);
                var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                query = SortBuilder.OrderBy<Order>(query, "CreateTime", "asc");

                orderList = query.Skip(skip * _pageSize).Take(_pageSize).ToList();

                #region 订单表映射更新

                foreach (var order in orderList)
                {
                    try
                    {
                        #region province映射
                        if (order.ProvinceID != 0)
                        {
                            var province = MappingRegion(1, order.Province,order.ProvinceID);

                            if (province.ID > 0)
                            {
                                order.ProvinceID = province.ID;
                                order.Province = province.Name;
                            }
                            else
                            {
                                Console.WriteLine("Order表，ID="+order.ID+"province无法匹配");
                                continue;
                            }

                        }
                        #endregion

                        #region city映射
                        if (order.CityID != 0)
                        {
                            var city = MappingRegion(2, order.City,order.CityID, provinceName: order.Province, provinceId: order.ProvinceID);

                            if (city.ID != 0)
                            {
                                order.City = city.Name;
                                order.CityID = city.ID;
                            }
                            else
                            {
                                Console.WriteLine("Order表，ID=" + order.ID + "city无法匹配");
                                continue;
                            }
                        }
                        #endregion

                        #region county映射

                        if (order.DistrictID != 0)
                        {
                            var county = MappingRegion(3, order.District,order.DistrictID, provinceName: order.Province, provinceId: order.ProvinceID, cityName: order.City, cityId: order.CityID);

                            if (county.ID != 0)
                            {
                                order.District = county.Name;
                                order.DistrictID = county.ID;
                            }
                            else
                            {
                                Console.WriteLine("Order表，ID=" + order.ID + "county无法匹配");
                                continue;
                            }
                        }
                        #endregion
                        
                        work.OrderRep.Update(order);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("订单表" + order.ID + "更新失败，原因:" + ex.Message.ToString());
                    }
                }
                work.Save();

                #endregion
            }

            if (orderList.Count() == _pageSize)
            {
                skip += 1;
                UpdateOrder(skip);
            }

        }

        /// <summary>
        /// 更新DeliveryTemplate实体
        /// </summary>
        /// <param name="entity"></param>
        private void UpdateDTEntity(DeliverTemplate entity)
        {
            DeliverTemplateRep.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.City, entity.City)
                                                                                .Set(t => t.CityID, entity.CityID)
                                                                                .Set(t => t.DistrictID, entity.DistrictID)
                                                                                .Set(t => t.District, entity.District)
                                                                                .Set(t => t.Description, entity.Description)
                                                                                .Set(t => t.DetailList, entity.DetailList)
                                                                                .Set(t => t.Name, entity.Name)
                                                                                .Set(t => t.Province, entity.Province)
                                                                                .Set(t => t.ProvinceID, entity.ProvinceID)
                                                                                .Set(t => t.SendTime, entity.SendTime)
                                                                                .Set(t => t.ShoulderFreightType, entity.ShoulderFreightType)
                                                                                .Set(t => t.Status, entity.Status)
                                                                                .Set(t => t.TransportFormTypeList, entity.TransportFormTypeList)
                                                                                .Set(t => t.UpdateTime, entity.UpdateTime)
                                                                                .Set(t => t.Updator, entity.Updator)
                                                                                .Set(t => t.UpdatorID, entity.UpdatorID));
        }

        /// <summary>
        /// 省市区，根据名称映射
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="mallcooRegionName"></param>
        /// <param name="provinceName"></param>
        /// <param name="cityName"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        private Region MappingRegion(int depth,string mallcooRegionName,int mallcooRegionID, string provinceName = "",string cityName="",int provinceId=0,int cityId=0)
        {
            List<Region> regionList = new List<Region>();


            #region 先通过ID查找

            regionList = RegionRep.GetList(x =>x.Depth==depth && x.ID== mallcooRegionID);

            //如果存在且仅存在一条数据，则直接返回,否则通过其它信息模拟匹配
            if (regionList.Count == 1)
            {
                return regionList[0];

            }

            #endregion

            #region province Mappping

            if (depth == 1)
            {
                regionList= RegionRep.GetList(x => x.Depth == 1 && (x.Name == mallcooRegionName+"省"|| x.Name == mallcooRegionName + "自治区" || x.Name == mallcooRegionName + "壮族自治区"
                    || x.Name == mallcooRegionName + "回族自治区" | x.Name == mallcooRegionName + "维吾尔自治区"));
                if (regionList.Count == 1)
                {
                    return regionList[0];
                }

                mallcooRegionName = mallcooRegionName.Replace("省", "");
                mallcooRegionName = mallcooRegionName.Replace("自治区", "");
                mallcooRegionName = mallcooRegionName.Replace("壮族", "").Replace("回族", "").Replace("维吾尔", "");

                //if (mallcooRegionName == "香港特别行政区" || mallcooRegionName == "澳门特别行政区")
                //{
                //    mallcooRegionName = "港澳";
                //}

                regionList= RegionRep.GetList(x => x.Depth == 1 && x.Name == mallcooRegionName);
            }

            #endregion

            #region City Mapping
            if (depth == 2)
            {
                if (provinceName.Contains("吉林"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("延边朝鲜族自治州", "延边州");
                }
                else if (provinceName.Contains("湖北"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("恩施土家族苗族自治州", "恩施州").Replace("湘西土家族苗族自治州", "湘西州");
                }
                else if (provinceName.Contains("湖南省"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("湘西土家族苗族自治州", "湘西州");
                }
                else if (provinceName.Contains("海南"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("西沙群岛", "三沙市").Replace("南沙群岛", "三沙市").Replace("中沙群岛的岛礁及其海域", "三沙市")
                        .Replace("白沙黎族自治县", "白沙县").Replace("昌江黎族自治县", "昌江县").Replace("乐东黎族自治县", "乐东县")
                        .Replace("陵水黎族自治县", "陵水县").Replace("保亭黎族苗族自治县", "保亭县").Replace("琼中黎族苗族自治县", "琼中县");
                }
                else if (provinceName.Contains("四川"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("阿坝藏族羌族自治州", "阿坝州").Replace("凉山彝族自治州", "凉山州").Replace("甘孜藏族自治州", "甘孜州");
                }
                else if (provinceName.Contains("贵州"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("铜仁地区", "铜仁市").Replace("毕节地区", "毕节市").Replace("黔西南布依族苗族自治州", "黔西南州").Replace("黔东南苗族侗族自治州", "黔东南州").Replace("黔南布依族苗族自治州", "黔南州");
                }
                else if (provinceName.Contains("西藏"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("林芝地区", "林芝市");
                }
                else if (provinceName.Contains("新疆"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("昌吉回族自治州", "昌吉州").Replace("博尔塔拉蒙古自治州", "博尔塔拉州").Replace("巴音郭楞蒙古自治州", "巴音郭楞州")
                        .Replace("伊犁哈萨克自治州", "伊犁州");
                }
                else if (provinceName.Contains("云南"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("楚雄彝族自治州", "楚雄州").Replace("红河哈尼族彝族自治州", "红河州").Replace("文山壮族苗族自治州", "文山州")
                        .Replace("西双版纳傣族自治州", "西双版纳州").Replace("大理白族自治州", "大理州").Replace("德宏傣族景颇族自治州", "德宏州")
                        .Replace("怒江傈僳族自治州", "怒江州").Replace("迪庆藏族自治州", "迪庆州");
                }
                else if (provinceName.Contains("甘肃"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("临夏回族自治州", "临夏州").Replace("甘南藏族自治州", "甘南州");
                }
                else if (provinceName.Contains("青海"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("海北藏族自治州", "海北州").Replace("黄南藏族自治州", "黄南州").Replace("海南藏族自治州", "海南州")
                        .Replace("果洛藏族自治州", "果洛州").Replace("玉树藏族自治州", "玉树州").Replace("海西蒙古族藏族自治州", "海西州");
                }
                else if(provinceName.Contains("山东"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("莱芜市", "济南市");
                }

                else if (provinceName.Contains("台湾"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("桃园县", "桃园市").Replace("高雄市", "高雄");
                }
                if (provinceId != 0)
                {
                    regionList= RegionRep.GetList(x => x.Depth == 2 && x.ParentID == provinceId && x.Name == mallcooRegionName);
                }
                else
                {
                    mallcooRegionName = mallcooRegionName.Replace("莱芜市", "济南市");

                    //海南的省直辖县级行政区划
                    if (mallcooRegionName == "五指山市" || mallcooRegionName == "琼海市" || mallcooRegionName == "文昌市"
                        || mallcooRegionName == "万宁市" || mallcooRegionName == "东方市" || mallcooRegionName == "定安县"
                        || mallcooRegionName == "屯昌县" || mallcooRegionName == "澄迈县" || mallcooRegionName == "临高县"
                        || mallcooRegionName == "白沙黎族自治县" || mallcooRegionName == "昌江黎族自治县" || mallcooRegionName == "乐东黎族自治县"
                        || mallcooRegionName == "陵水黎族自治县" || mallcooRegionName == "保亭黎族苗族自治县" || mallcooRegionName == "琼中黎族苗族自治县"
                        || mallcooRegionName == "西沙群岛" || mallcooRegionName == "南沙群岛" || mallcooRegionName == "中沙群岛的岛礁及其海域")
                    {
                        return MappingRegion(3, mallcooRegionName,mallcooRegionID, provinceName: "海南省");
                    }

                    regionList = RegionRep.GetList(x => x.Depth == 2 && x.Name == mallcooRegionName);
                }
            }

            #endregion

            #region County Mapping
            if (depth == 3)
            {
                if (string.IsNullOrEmpty(mallcooRegionName))
                {
                    return new Region();
                }

                #region 统一处理县、市、区变化
                //部分三级地址，名称由县变成区，区变成市，市变成县等
                string RegionName = mallcooRegionName.Substring(0, mallcooRegionName.Length - 1);

                string RegionName_Xian = RegionName + "县";
                string RegionName_Shi = RegionName + "市";
                string RegionName_Qu = RegionName + "区";

                #region 获取City数据

                if (cityId == 0)
                {
                    regionList = RegionRep.GetList(x => x.Depth == 3 && (x.Name == RegionName_Xian || x.Name == RegionName_Shi || x.Name == RegionName_Qu));
                }
                else
                {
                    regionList = RegionRep.GetList(x => x.Depth == 3 && x.ParentID == cityId && (x.Name == RegionName_Xian || x.Name == RegionName_Shi || x.Name == RegionName_Qu));
                }

                if (regionList.Count ==1)
                {
                    return regionList[0];
                }
                if (regionList.Count > 1)
                {
                    string msg = "需要排查原因";

                }

                #endregion

                #endregion

                #region 少数名族自治县、州处理
                if (ZizhiXianMapping.ContainsKey(mallcooRegionName))
                {
                    #region 获取City数据

                    if (cityId == 0)
                    {
                        regionList = RegionRep.GetList(x => x.Depth == 3 && x.Name == ZizhiXianMapping[mallcooRegionName]);
                    }
                    else
                    {
                        regionList = RegionRep.GetList(x => x.Depth == 3 && x.ParentID == cityId && x.Name == ZizhiXianMapping[mallcooRegionName]);
                    }

                    if (regionList.Count == 1)
                    {
                        return regionList[0];
                    }
                    if (regionList.Count > 1)
                    {
                        string msg = "需要排查原因";
                    }

                    #endregion
                }

                #endregion

                #region 各个三级地址名称校验处理

                if (provinceName == "天津")
                {
                    if (cityName == "天津市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("蓟县", "蓟州区").Replace("塘沽区", "滨海新区").Replace("大港区", "滨海新区").Replace("汉沽区", "滨海新区");
                    }
                }

                else if (provinceName.Contains("山西"))
                {
                    //平城区 = 城区
                    //云冈区 = 矿区
                    //云州区 = 大同县
                    if (cityName == "大同市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("城区", "平城区").Replace("南郊区", "云冈区").Replace("矿区", "云冈区").Replace("大同县", "云州区");
                    }
                    else if (cityName == "长治市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("长治县", "上党区").Replace("郊区", "潞州区").Replace("高新区", "潞州区");
                    }
                }

                else if (provinceName.Contains("辽宁"))
                {
                    //新城子区 = 沈北新区
                    //张士开发区 = 铁西区
                    if (cityName == "沈阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("新城子区", "沈北新区").Replace("张士开发区", "铁西区");
                    }
                    //岭前区=中山区
                    if (cityName == "大连市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("开发区", "大连开发区").Replace("岭前区", "中山区");
                    }
                    //高新区=立山区
                    if (cityName == "鞍山市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新区", "立山区");
                    }
                    //大洼县=大洼区
                    if (cityName == "盘锦市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("大洼县", "大洼区");
                    }
                }

                else if (provinceName.Contains("吉林"))
                {
                    //高新技术产业开发区 = 高新技术开发区
                    //净月旅游开发区=净月区
                    if (cityName == "长春市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新技术产业开发区", "高新技术开发区").Replace("净月旅游开发区", "净月区");
                    }
                    //八道江区=浑江区
                    //江源县=江源区
                    if (cityName == "白山市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("八道江区", "浑江区").Replace("江源县", "江源区");
                    }
                }

                else if (provinceName.Contains("黑龙江"))
                {
                    //高新技术产业开发区 = 高新技术开发区
                    //净月旅游开发区=净月区
                    if (cityName == "长春市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新技术产业开发区", "高新技术开发区").Replace("净月旅游开发区", "净月区");
                    }
                    //八道江区=浑江区
                    //江源县=江源区
                    if (cityName == "白山市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("八道江区", "浑江区").Replace("江源县", "江源区");
                    }

                    //动力区=香坊区
                    //阿城市=阿城区
                    if (cityName == "哈尔滨市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("动力区", "香坊区").Replace("阿城市", "阿城区");
                    }

                    //永红区=郊区
                    if (cityName == "佳木斯市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("永红区", "郊区");
                    }

                    //梅里斯达斡尔族区=梅里斯区
                    if (cityName == "齐齐哈尔市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("梅里斯达斡尔族区", "梅里斯区");
                    }

                }

                else if (provinceName.Contains("上海"))
                {

                    if (cityName == "上海市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("卢湾区", "黄浦区").Replace("南汇区", "浦东新区").Replace("川沙区", "浦东新区")
                        .Replace("崇明县", "崇明区").Replace("闸北区","静安区");
                    }
                }

                else if (provinceName.Contains("江苏"))
                {
                    if (cityName == "南京市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("白下区", "秦淮区").Replace("下关区", "鼓楼区")
                            .Replace("溧水县", "溧水区").Replace("高淳县", "高淳区");
                    }
                    else if (cityName == "徐州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("九里区", "鼓楼区").Replace("铜山县", "铜山区");
                    }

                    else if (cityName == "常州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("戚墅堰区", "武进区").Replace("金坛市", "金坛区");
                    }

                    else if (cityName == "苏州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("吴江市", "吴江区").Replace("新区", "高新区").Replace("园区", "工业园区")
                            .Replace("沧浪区", "姑苏区").Replace("金阊区", "姑苏区").Replace("平江区", "姑苏区");
                    }

                    else if (cityName == "南通市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("海安县", "海安市").Replace("通州市", "通州区").Replace("开发区", "南通经济技术开发区");
                    }

                    else if (cityName == "连云港市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("新浦区", "海州区").Replace("赣榆县", "赣榆区");
                    }

                    else if (cityName == "淮安市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("楚州区", "淮安区").Replace("洪泽县", "洪泽区").Replace("清浦区", "清江浦区");
                    }

                    else if (cityName == "盐城市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("大丰市", "大丰区");
                    }

                    else if (cityName == "扬州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("维扬区", "邗江区").Replace("江都市", "江都区").Replace("经济开发区", "邗江区");
                    }

                    else if (cityName == "泰州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("姜堰市", "姜堰区");
                    }
                    else if (cityName == "无锡市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("崇安区", "梁溪区").Replace("南长区", "梁溪区").Replace("北塘区", "梁溪区");
                    }
                }

                else if (provinceName.Contains("浙江"))
                {
                    if (cityName == "杭州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("富阳市", "富阳区").Replace("临安市", "临安区");
                    }

                    else if (cityName == "宁波市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("奉化市", "奉化区");
                    }

                    else if (cityName == "温州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("洞头县", "洞头区");
                    }

                    else if (cityName == "绍兴市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("绍兴县", "柯桥区").Replace("上虞市", "上虞区");
                    }

                    else if (cityName == "台州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("玉环县", "玉环市");
                    }
                }

                else if (provinceName.Contains("山东"))
                {
                    if (cityName == "青岛市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("开发区", "黄岛区").Replace("即墨市", "即墨区").Replace("胶南市", "黄岛区")
                            .Replace("四方区", "市北区");
                    }

                    else if (cityName == "东营市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("垦利县", "垦利区").Replace("西城区", "东营区").Replace("东城区", "东营区");
                    }

                    else if (cityName == "潍坊市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("开发区", "寒亭区");
                    }

                    else if (cityName == "济宁市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("兖州市", "兖州区");
                    }
                    else if (cityName == "威海市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("文登市", "文登区");
                    }
                    else if (cityName == "临沂市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("苍山县", "兰陵县");
                    }
                    else if (cityName == "德州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("陵县", "陵城区").Replace("开发区", "德城区");
                    }
                    else if (cityName == "滨州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("沾化县", "沾化区");
                    }

                    else if (cityName == "菏泽市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("定陶县", "定陶区");
                    }

                }

                else if (provinceName.Contains("河南"))
                {
                    if (cityName == "郑州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新区", "中原区").Replace("郑东新区", "金水区");
                    }
                    else if (cityName == "开封市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("开封县", "祥符区");
                    }
                    else if (cityName == "洛阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新区", "涧西区").Replace("廛河回族区", "瀍河回族区");
                    }
                    else if (cityName == "许昌市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("许昌县", "建安区");
                    }
                    else if (cityName == "三门峡市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("陕县", "陕州区");
                    }
                }

                else if (provinceName.Contains("河北"))
                {
                    if (cityName == "唐山市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("唐海县", "曹妃甸区");
                    }
                    else if (cityName == "秦皇岛市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("经济技术开发区", "海港区");
                    }
                    else if (cityName == "保定市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("新市区", "竞秀区").Replace("北市区", "莲池区").Replace("南市区", "莲池区").Replace("高开区", "莲池区");
                    }
                    else if (cityName == "廊坊市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("燕郊经济技术开发区", "三河市");
                    }
                }

                else if (provinceName.Contains("湖北"))
                {
                    if (cityName == "十堰市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("郧县", "郧阳区").Replace("城区", "茅箭区");
                    }
                    else if (cityName == "宜昌市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("葛洲坝区", "西陵区").Replace("开发区", "西陵区");
                    }
                    else if (cityName == "荆门市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("京山县", "京山市");
                    }
                    else if (cityName == "咸宁市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("温泉城区", "咸安区");
                    }
                }

                else if (provinceName.Contains("湖南"))
                {

                    if (cityName == "长沙市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("望城县", "望城区").Replace("宁乡县", "宁乡市");
                    }
                    else if (cityName == "株洲市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("株洲县", "渌口区");
                    }
                }

                else if (provinceName.Contains("广东"))
                {
                    if (cityName == "广州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("萝岗区", "黄埔区").Replace("增城市", "增城区").Replace("从化市", "从化区")
                            .Replace("东山区", "越秀区");
                    }
                    else if (cityName == "珠海市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("金唐区", "香洲区").Replace("南湾区", "香洲区");
                    }
                    else if (cityName == "茂名市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("茂港区", "电白区").Replace("电白县", "电白区");
                    }
                    else if (cityName == "肇庆市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高要市", "高要区");
                    }
                    else if (cityName == "梅州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("梅县", "梅县区");
                    }
                    else if (cityName == "阳江市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("阳东县", "阳东区");
                    }
                    else if (cityName == "清远市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("清新县", "清新区");
                    }
                    else if (cityName == "潮州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("潮安县", "潮安区");
                    }
                    else if (cityName == "揭阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("揭东县", "揭东区");
                    }
                }

                else if (provinceName.Contains("重庆"))
                {
                    if (cityName == "重庆市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("万盛区", "綦江区").Replace("双桥区", "大足区").Replace("开县", "开州区");
                    }
                }

                else if (provinceName.Contains("四川"))
                {
                    if (cityName == "成都市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("郫县", "郫都区");
                    }
                    else if (cityName == "绵阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("安县", "安州区");
                    }
                    else if (cityName == "广元市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("元坝区", "昭化区");
                    }
                    else if (cityName == "宜宾市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("宜宾县", "叙州区");
                    }
                    else if (cityName == "广安市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("市辖区", "广安区");
                    }
                    else if (cityName == "达州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("达县", "达川区");
                    }
                }

                else if (provinceName.Contains("北京"))
                {
                    if (cityName == "北京市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("门头沟区", "门头沟").Replace("崇文区", "东城区")
                            .Replace("宣武区", "西城区"); ;
                    }
                }

                else if (provinceName.Contains("内蒙古"))
                {
                    if (cityName == "包头市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("白云矿区", "白云鄂博矿区");
                    }
                }

                else if (provinceName.Contains("西藏"))
                {
                    if (cityName == "昌都地区" || cityName == "昌都市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("昌都县", "卡若区");
                    }
                    else if (cityName == "林芝地区" || cityName == "林芝市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("林芝县", "巴宜区");
                    }
                    else if (cityName == "日喀则地区")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("日喀则市", "桑珠孜区");
                    }
                }

                else if (provinceName.Contains("新疆"))
                {
                    if (cityName == "乌鲁木齐市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("东山区", "米东区");
                    }
                }

                else if (provinceName.Contains("安徽"))
                {
                    if (cityName == "合肥市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("高新区", "蜀山区").Replace("中区", "庐阳区").Replace("居巢区", "巢湖市");
                    }
                    else if (cityName == "马鞍山市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("金家庄区", "花山区");
                    }
                    else if (cityName == "铜陵市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("铜官山区", "铜官区").Replace("狮子山区", "铜官区").Replace("铜陵县", "义安区");
                    }
                }

                else if (provinceName.Contains("江西"))
                {
                    if (cityName == "南昌市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("经济技术开发区", "青山湖区").Replace("红谷滩新区", "东湖区");
                    }
                    else if (cityName == "九江市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("九江县", "柴桑区").Replace("星子县", "庐山市");
                    }
                    else if (cityName == "赣州市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("赣县", "赣县区").Replace("黄金区", "章贡区");
                    }
                }

                else if (provinceName.Contains("贵州"))
                {
                    if (cityName == "贵阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("金阳开发区", "云岩区").Replace("小河区", "花溪区");
                    }
                    else if (cityName == "六盘水市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("盘县", "盘州市");
                    }
                    else if (cityName == "遵义市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("遵义县", "播州区");
                    }
                    else if (cityName == "铜仁地区" || cityName == "铜仁市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("铜仁市", "碧江区").Replace("万山特区", "万山区");
                    }
                    else if (cityName == "毕节地区" || cityName == "毕节市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("毕节市", "七星关区");
                    }
                }

                else if (provinceName.Contains("云南"))
                {
                    if (cityName == "德宏傣族景颇族自治州" || cityName == "德宏州")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("潞西市", "芒市");
                    }
                }

                else if (provinceName.Contains("陕西"))
                {
                    if (cityName == "西安市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("户县", "鄠邑区");
                    }
                    else if (cityName == "咸阳市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("杨凌区", "杨陵区");
                    }
                    else if (cityName == "渭南市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("华县", "华州区");
                    }
                }

                else if (provinceName.Contains("甘肃"))
                {
                    if (cityName == "酒泉市")
                    {
                        mallcooRegionName = mallcooRegionName.Replace("安西县", "瓜州县");
                    }
                }

                else if (provinceName.Contains("台湾"))
                {
                    if (cityName.Contains("高雄"))
                    {
                        mallcooRegionName = mallcooRegionName.Replace("芩雅区", "苓雅区");
                    }
                }


                #endregion

                #region 获取City数据

                if (cityId == 0)
                {
                    regionList = RegionRep.GetList(x => x.Depth == 3 && x.Name == mallcooRegionName);
                }
                else
                {
                    regionList = RegionRep.GetList(x => x.Depth == 3 && x.ParentID == cityId && x.Name == mallcooRegionName);
                }

                //如果是其它区，则默认传该市下第一个区
                if (regionList.Count == 0 && mallcooRegionName == "其它区")
                {
                    regionList =new List<Region>() { RegionRep.Get(x => x.Depth == 3 && x.ParentID == cityId) };
                }
                #endregion

            }
            #endregion

            if (regionList.Count == 1)
            {
                return regionList[0];
            }
            if (regionList.Count > 1 )
            {
                string msg = "需要排查原因";

            }
            if (regionList.Count == 0)
            {
                 string msg = "需要排查原因";

            }
            return new Region();
        }
    }
}
