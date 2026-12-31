using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository.Mongo;
using MongoDB.Driver;
using Mc.Mall.Entity;
using Mc.UniqueCode.Client;
using System.Security.Cryptography;
using ShoppingMall.Entity.Other;
using ShoppingMall.ClientApp.ServiceModel;
using Newtonsoft.Json;
using MallCoo.Framework.MongoDB;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 用户信息相关
    /// </summary>
    public class UserInfoBusiness
    {
        #region GetInstance

        private static Lazy<UserInfoBusiness> _instance = new Lazy<UserInfoBusiness>(() => new UserInfoBusiness());
        public static UserInfoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        /// <summary>
        /// 第三方接口
        /// </summary>
        //Inventory.ItemInventory itemInven
        //{
        //    get { return RepositoryContainer.Resolve<Inventory.ItemInventory>(); }
        //}

        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();

        private UserInfoBusiness()
        { }

        #region Repository

        /// <summary>
        /// 用户地址
        /// </summary>
        UserAddressRepository UaRep
        {
            get { return RepositoryContainer.Resolve<UserAddressRepository>(); }
        }

        /// <summary>
        /// 用户评价
        /// </summary>
        UserEvaluateRepository evaluateRep
        {
            get { return RepositoryContainer.Resolve<UserEvaluateRepository>(); }
        }

        /// <summary>
        /// 城市区域
        /// </summary>
        RegionRepository RegionRep
        {
            get { return RepositoryContainer.Resolve<RegionRepository>(); }
        }

        /// <summary>
        /// 清关信息
        /// </summary>
        CustomClearanceInfoRepository CustomClearanceInfoRep
        {
            get { return RepositoryContainer.Resolve<CustomClearanceInfoRepository>(); }
        }

        /// <summary>
        /// 用户发票信息
        /// </summary>
        UserInvoiceRepository userInvoiceRep
        {
            get { return RepositoryContainer.Resolve<UserInvoiceRepository>(); }
        }

        /// <summary>
        /// 商品开售提醒
        /// </summary>
        ProductSaleRemindTaskRepository productSaleRemindTaskRep => RepositoryContainer.Resolve<ProductSaleRemindTaskRepository>();

        /// <summary>
        /// 用户userno映射表
        /// </summary>
        public static UserNoRecordRepository userNoRecordRep => RepositoryContainer.Resolve<UserNoRecordRepository>();


        MsgAuthApplyRecordRepository msgAuthApplyRecordRep => RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();
        #endregion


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

        #region 用户地址
        /// <summary>
        /// 保存用户地址
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result<long> AddOrUpdateUserAddress(UserAddress model)
        {
            Result<long> result = new Result<long>();

            if (model.ID > 0)
            { }
            else
            {
                var towns = RegionBusiness.GetInstance.GetRegionList(model.DistrictID);
                //用户名不能为空
                if (string.IsNullOrWhiteSpace(model.UserName))
                {
                    result.Code = CodeEnum.UserNameIsNull;
                    result.Message = "用户名不能为空";
                    return result;
                }

                if (model.ProvinceID <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "请选择省份";
                    return result;
                }
                else if (model.CityID <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "请选择市区";
                    return result;
                }
                //else if (model.DistrictID <= 0)
                //{
                //    result.Code = CodeEnum.Error;
                //    result.Message = "请选择地区";
                //    return result;
                //}
                //else if (model.TownID <= 0 && towns.Count > 0)
                //{
                //    result.Code = CodeEnum.Error;
                //    result.Message = "请选择乡镇、街道";
                //    return result;
                //}
            }

            //区域ids
            var regionIds = new int[] { model.ProvinceID, model.CityID, model.DistrictID, model.TownID };
            var regionDict = RegionRep.GetListByIds(regionIds).ToDictionary(x => x.ID);
            model.Province = regionDict.ContainsKey(model.ProvinceID) ? regionDict[model.ProvinceID].Name : "";
            model.City = regionDict.ContainsKey(model.CityID) ? regionDict[model.CityID].Name : "";
            model.District = regionDict.ContainsKey(model.DistrictID) ? regionDict[model.DistrictID].Name : "";
            model.Town = regionDict.ContainsKey(model.TownID) ? regionDict[model.TownID].Name : "";

            var entity = BusinessModelHelper.CreateUserAddress(model);
            string ex = UaRep.AddOrUpdateUserAddress(entity);
            if (!string.IsNullOrWhiteSpace(ex))
            {
                result.Code = CodeEnum.Error;
                result.Message = ex;
            }
            else
            {
                result.Message = "添加成功！";
            }

            result.Data = entity.ID;
            return result;
        }

        /// <summary>
        /// 保存用户地址
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result AddOrUpdateUserAddressForXCX(UserAddress model)
        {
            Result result = new Result();

            ////验证手机号
            //if (!Common.IsMobile(model.Mobile))
            //{
            //    result.Code = CodeEnum.MobileIsWrong;
            //    result.Message = "手机号格式不正确";
            //    return result;
            //}

            if (model.ID > 0)
            { }
            else
            {
                //用户名不能为空
                if (string.IsNullOrWhiteSpace(model.UserName))
                {
                    result.Code = CodeEnum.UserNameIsNull;
                    result.Message = "用户名不能为空";
                    return result;
                }

                if (model.ProvinceID <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "请选择省份";
                    return result;
                }
                if (model.CityID <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "请选择市区";
                    return result;
                }
                if (model.DistrictID <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "请选择地区";
                    return result;
                }
            }

            #region 省份信息获取

            var province = RegionRep.Get(x => x.ID == model.ProvinceID);
            if (province == null && !string.IsNullOrEmpty(model.Province))
            {
                province = MappingRegion(1, model.Province);
            }

            if (province == null || province.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "省份信息无法匹配";
                return result;
            }

            #endregion

            #region City映射
            var city = RegionRep.Get(x => x.ID == model.CityID && x.ParentID == province.ID);
            if (city == null && !string.IsNullOrEmpty(model.City))
            {
                city = MappingRegion(2, model.City, provinceName: province.Name, provinceId: province.ID);
            }

            if (city == null || city.ID == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "城市信息无法匹配";
                return result;
            }

            #endregion

            #region County映射
            var county = RegionRep.Get(x => x.ID == model.DistrictID && x.ParentID == city.ID);
            if (county == null && !string.IsNullOrEmpty(model.District))
            {
                county = MappingRegion(3, model.District, provinceName: province.Name, provinceId: province.ID, cityName: city.Name, cityId: city.ID);
            }

            //因为区差异性大，为不影响用户使用，此处不做校验
            //if (county == null)
            //{
            //    result.Code = CodeEnum.Error;
            //    result.Message = "区域信息无法匹配";
            //    return result;
            //}

            #endregion

            model.Province = province.Name;
            model.ProvinceID = province.ID;
            model.City = city.Name;
            model.CityID = city.ID;
            if (county != null && county.ID > 0)
            {
                model.District = county.Name;
                model.DistrictID = county.ID;
            }
            else
            {
                model.DistrictID = 0;//错误的ID不记录，name保存记录
            }

            var entity = BusinessModelHelper.CreateUserAddress(model);
            string ex = UaRep.AddOrUpdateUserAddress(entity);
            if (!string.IsNullOrWhiteSpace(ex))
            {
                result.Code = CodeEnum.Error;
                result.Message = ex;
            }
            else
            {
                result.Message = "添加成功！";
            }

            return result;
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
        public ShoppingMall.Entity.Region MappingRegion(int depth, string mallcooRegionName, string provinceName = "", string cityName = "", int provinceId = 0, int cityId = 0)
        {
            List<ShoppingMall.Entity.Region> regionList = new List<ShoppingMall.Entity.Region>();

            #region province Mappping

            if (depth == 1)
            {
                ShoppingMall.Entity.Region region = RegionRep.Get(x => x.Depth == depth && x.ParentID == 0 && x.Name == mallcooRegionName);

                if (region != null)
                {
                    return region;
                }

                mallcooRegionName = mallcooRegionName.Replace("省", "");
                mallcooRegionName = mallcooRegionName.Replace("自治区", "");
                mallcooRegionName = mallcooRegionName.Replace("壮族", "").Replace("回族", "").Replace("维吾尔", "");

                if (mallcooRegionName == "香港特别行政区" || mallcooRegionName == "澳门特别行政区")
                {
                    mallcooRegionName = "港澳";
                }

                return RegionRep.Get(x => x.Depth == 1 && x.Name == mallcooRegionName);
            }

            #endregion

            #region City Mapping
            if (depth == 2)
            {
                ShoppingMall.Entity.Region region = RegionRep.Get(x => x.Depth == depth && x.ParentID == provinceId && x.Name == mallcooRegionName);

                if (region != null)
                {
                    return region;
                }

                if (provinceName == "吉林")
                {
                    mallcooRegionName = mallcooRegionName.Replace("延边朝鲜族自治州", "延边州");
                }
                else if (provinceName == "湖北")
                {
                    mallcooRegionName = mallcooRegionName.Replace("恩施土家族苗族自治州", "恩施州").Replace("湘西土家族苗族自治州", "湘西州");
                }
                else if (provinceName == "湖南省")
                {
                    mallcooRegionName = mallcooRegionName.Replace("湘西土家族苗族自治州", "湘西州");
                }
                else if (provinceName == "海南")
                {
                    mallcooRegionName = mallcooRegionName.Replace("西沙群岛", "三沙市").Replace("南沙群岛", "三沙市").Replace("中沙群岛的岛礁及其海域", "三沙市")
                        .Replace("白沙黎族自治县", "白沙县").Replace("昌江黎族自治县", "昌江县").Replace("乐东黎族自治县", "乐东县")
                        .Replace("陵水黎族自治县", "陵水县").Replace("保亭黎族苗族自治县", "保亭县").Replace("琼中黎族苗族自治县", "琼中县");
                }
                else if (provinceName == "四川")
                {
                    mallcooRegionName = mallcooRegionName.Replace("阿坝藏族羌族自治州", "阿坝州").Replace("凉山彝族自治州", "凉山州").Replace("甘孜藏族自治州", "甘孜州");
                }
                else if (provinceName == "贵州")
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

                else if (provinceName.Contains("台湾"))
                {
                    mallcooRegionName = mallcooRegionName.Replace("桃园县", "桃园市").Replace("高雄市", "高雄");
                }
                if (provinceId != 0)
                {
                    regionList = RegionRep.GetList(x => x.Depth == 2 && x.ParentID == provinceId && x.Name == mallcooRegionName);
                }
                else
                {
                    regionList = RegionRep.GetList(x => x.Depth == 2 && x.Name == mallcooRegionName);
                }
            }

            #endregion

            #region County Mapping
            if (depth == 3)
            {
                ShoppingMall.Entity.Region region = RegionRep.Get(x => x.Depth == depth && x.ParentID == cityId && x.Name == mallcooRegionName);

                if (region != null)
                {
                    return region;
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

                if (regionList.Count == 1)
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
                        mallcooRegionName = mallcooRegionName.Replace("城区", "平城区").Replace("矿区", "云冈区").Replace("大同县", "云州区");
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
                        .Replace("崇明县", "崇明区");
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
                        mallcooRegionName = mallcooRegionName.Replace("吴江市", "吴江区").Replace("新区", "高新区").Replace("园区", "工业园区");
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
                        mallcooRegionName = mallcooRegionName.Replace("楚州区", "淮安区").Replace("洪泽县", "洪泽区");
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
                        mallcooRegionName = mallcooRegionName.Replace("开发区", "黄岛区").Replace("即墨市", "即墨区").Replace("胶南市", "黄岛区");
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
                        mallcooRegionName = mallcooRegionName.Replace("高新区", "高新技术开发区");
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
                        mallcooRegionName = mallcooRegionName.Replace("门头沟区", "门头沟");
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
                        mallcooRegionName = mallcooRegionName.Replace("经济技术开发区", "青山湖区");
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
                        mallcooRegionName = mallcooRegionName.Replace("金阳开发区", "云岩区");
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
                    regionList = new List<ShoppingMall.Entity.Region>() { RegionRep.Get(x => x.Depth == 3 && x.ParentID == cityId) };
                }
                #endregion

            }
            #endregion

            if (regionList.Count == 1)
            {
                return regionList[0];
            }
            if (regionList.Count > 1)
            {
                //string msg = "需要排查原因";
                return regionList[0];

            }
            if (regionList.Count == 0)
            {
                string msg = "需要排查原因";

            }
            return new ShoppingMall.Entity.Region();
        }

        /// <summary>
        /// 修改用户地址
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result UpdateUserAddress(UserAddress model)
        {
            Result result = new Result();

            //区域ids
            var regionIds = new int[] { model.ProvinceID, model.CityID, model.DistrictID };
            var regionDict = RegionRep.GetListByIds(regionIds).ToDictionary(x => x.ID);
            model.Province = regionDict.ContainsKey(model.ProvinceID) ? regionDict[model.ProvinceID].Name : "";
            model.City = regionDict.ContainsKey(model.CityID) ? regionDict[model.CityID].Name : "";
            model.District = regionDict.ContainsKey(model.DistrictID) ? regionDict[model.DistrictID].Name : "";

            var entity = BusinessModelHelper.CreateUserAddress(model);
            string ex = UaRep.AddOrUpdateUserAddress(entity);
            if (!string.IsNullOrWhiteSpace(ex))
            {
                result.Code = CodeEnum.Error;
                result.Message = ex;
            }
            else
            {
                result.Message = "添加成功！";
            }

            return result;
        }

        /// <summary>
        /// 删除一条收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="id">收货地址主键</param>
        public void DeleteById(long uid, long id)
        {
            UaRep.DeleteById(uid, id);
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="uName">用户姓名</param>
        /// <param name="userAddress">收货地址实体</param>
        public void UpdateById(long uid, string uName, UserAddress userAddress)
        {
            UaRep.UpdateById(uid, uName, userAddress);
        }

        /// <summary>
        /// 设置默认收货地址
        /// </summary>
        /// <param name="addrId">收货地址主键</param>
        /// <param name="uid">用户UID</param>
        public void SetDefault(long addrId, long uid)
        {
            UaRep.SetDefault(addrId, uid);
        }

        /// <summary>
        /// 根据用户id和主键id获取其对应的用户收货地址实体
        /// </summary>
        /// <param name="uid">用户id</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public UserAddress GetByUidAndId(long uid, long id)
        {
            return UaRep.GetByUidAndId(uid, id);
        }

        /// <summary>
        /// 获取用户默认地址（有可能为空）
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserAddress GetUserAddressDefault(long uid)
        {
            return UaRep.Get(x => x.UID == uid && x.IsFrequent && x.Status == Mc.Mall.Enum.Status.Normal);
        }

        ///// <summary>
        ///// 获取实体
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //public UserAddressBModel Get(long id, long uid)
        //{
        //    UserAddress model = UaRep.Get(id);
        //    if (model == null || model.UID != uid)
        //    {
        //        return null;
        //    }
        //    return ModelConverter.ConvertObject<UserAddress, UserAddressBModel>(model);
        //}

        ///// <summary>
        ///// 获取实体
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //public UserAddressBModel GetDefault(long uid)
        //{
        //    UserAddress model = UaRep.Get(x => x.UID == uid && x.IsFrequent);
        //    return ModelConverter.ConvertObject<UserAddress, UserAddressBModel>(model);
        //}

        /// <summary>
        /// 获取用户地址
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<UserAddress> GetUserAddressListByUID(long uid)
        {
            return UaRep.GetListByUID(uid).ToList();
            //return UaRep.GetListByUID(uid).OrderByDescending(x => x.IsFrequent).Select(x => ModelConverter.ConvertObject<UserAddress, UserAddressSModel>(x)).ToList();
        }
        #endregion

        #region 用户评价
        /// <summary>
        /// 获取用户评价
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<UserEvaluate> GetUserEvaluateListByUID(long uid)
        {
            return evaluateRep.GetListByUID(uid).ToList();
        }

        public Result AddUserEvaluate(UserEvaluate evaluate)
        {
            Result<UserEvaluate> result = new Result<UserEvaluate>();
            result.Data = evaluateRep.AddUserEvaluate(evaluate);
            return result;
        }
        #endregion

        #region 良币兑换

        /// <summary>
        /// 良币兑换
        /// 将各个大悦城的会员积分兑换为良食局对应良币
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strMallid">良食局需要的MallID</param>
        /// <param name="Strvipaccountno">该会员对应所属大悦城的会员卡号</param>
        /// <param name="Strvipaccountnolocal">良食局中会员对应的会员卡号</param>
        /// <param name="Strbonus">兑换良币消耗的积分</param>
        /// <returns></returns>
        //public Result LiangExchange(long mid, string strMallid, string Strvipaccountno, string Strvipaccountnolocal, decimal Strbonus)
        //{
        //    Result result = new Result();
        //    var ret = itemInven.LiangExchange(mid, strMallid, Strvipaccountno, Strvipaccountnolocal, Strbonus);
        //    if (ret.Code != Inventory.CodeEnum.Success)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Message = ret.Message;
        //    }
        //    return result;
        //}

        #endregion

        #region 清关信息
        /// <summary>
        /// 根据用户ID获取其对应的清关信息
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result<CustomClearanceInfo> GetCustomClearanceInfoByUid(long uid)
        {
            Result<CustomClearanceInfo> result = new Result<CustomClearanceInfo>();
            result.Data = CustomClearanceInfoRep.GetByUid(uid);
            return result;
        }
        #endregion

        #region 商品开售提醒登记

        /// <summary>
        /// 商品开售提醒登记
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public Result ProductSaleRemind(long uid, long productId, string msgAuthApplyId)
        {
            var result = new Result();
            if (productId == 0 || uid == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数有误";
                return result;
            }
            var m = productSaleRemindTaskRep.Get(x => x.Status == Mc.Mall.Enum.Status.Normal && x.UID == uid && x.ProductID == productId);
            if (m != null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "已开启";
                return result;
            }

            var entity = new ProductSaleRemindTask();
            Product product = null;
            using (var work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == productId && x.Status == Mc.Mall.Enum.Status.Normal);
                if (product == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数有误";
                    return result;
                }

                if (!product.PutawayStartTime.HasValue && product.OnSaleStatus != Enum.OnSaleStatus.OnSale)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "商品已下架";
                    return result;
                }
                else if (!product.PutawayStartTime.HasValue || (product.PutawayStartTime.HasValue && product.PutawayStartTime <= DateTime.Now))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "商品已开售，请刷新";
                    return result;
                }

                entity.MallID = product.MallID;
                entity.ShopID = product.ShopID;
                entity.StartSaleTime = product.PutawayStartTime.Value;
                entity.ProductID = product.ID;
                entity.UID = uid;
                productSaleRemindTaskRep.Insert(entity);
            }
            //添加订阅消息授权记录
            msgAuthApplyRecordRep.InsertRecord(product.MallID, uid, product.ID, Enum.SubscribeMsgNodeType.Sale_Remind, msgAuthApplyId);
            return result;
        }

        /// <summary>
        /// 判断用户是否已经开启开售提醒
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public Result<bool> GetProductSaleRemindForUser(long uid, long productId)
        {
            var result = new Result<bool>();
            var m = productSaleRemindTaskRep.Get(x => x.Status != Mc.Mall.Enum.Status.Deleted && x.UID == uid && x.ProductID == productId);
            result.Data = m != null;
            return result;
        }

        /// <summary>
        /// 商品开售提醒登记
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public Result ProductSaleRemindCancel(long uid, long productId)
        {
            var result = new Result();
            if (productId == 0 || uid == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数有误";
                return result;
            }
            var m = productSaleRemindTaskRep.Get(x => x.Status != Mc.Mall.Enum.Status.Deleted && x.UID == uid && x.ProductID == productId);
            if (m == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数有误";
                return result;
            }

            productSaleRemindTaskRep.UpdateMany(x => x.ID == m.ID, o => o.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted).Set(t => t.Remark, "取消").Set(t => t.UpdateTime, DateTime.Now));
            //去除消息订阅记录
            msgAuthApplyRecordRep.UpdateRecode(m.MallID, m.UID, productId, Enum.SubscribeMsgNodeType.Sale_Remind, Mc.Mall.Enum.Status.Deleted);
            return result;
        }
        #endregion


        #region 发票相关

        /// <summary>
        /// 获取用户发票信息
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public UserInvoice GetUserInvoice(long userId, long mallId)
        {
            return userInvoiceRep.Get(x => x.UID == userId && x.MallID == mallId);
        }

        /// <summary>
        /// 用户发票信息保持
        /// </summary>
        /// <param name="invoice"></param>
        public UserInvoice SaveUserInvoice(UserInvoice invoice)
        {
            if (invoice.ID > 0)
            {
                userInvoiceRep.UpdateOne(x => x.ID == invoice.ID && x.UID == invoice.UID, invoice);
            }
            else
            {
                userInvoiceRep.Insert(invoice);
            }
            return invoice;
        }

        #endregion


        #region 电商自定义用户no映射表
        /// <summary>
        /// 添加自定用户userNo记录
        /// </summary>
        /// <param name="user"></param>
        /// <param name="mallId"></param>
        /// <param name="IsMember"></param>
        /// <param name="no"></param>
        /// <returns></returns>
        public UserNoRecord AddUserNoRecord(long uid, long mallId)
        {
            var userNo = GetMD5($"mc_{uid}");
            var record = new UserNoRecord();
            record.UID = uid;
            record.MallId = mallId;
            record.CustomNo = userNo;
            userNoRecordRep.Insert(record);
            return record;
        }

        /// <summary>
        /// 获取当前用户分享映射关系
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserNoRecord GetUserNoRecord(long mallId, long uid)
        {
            return userNoRecordRep.Get(x => x.MallId == mallId && x.UID == uid);
        }

        /// <summary>
        /// 获取MD5
        /// </summary>
        /// <param name="strText"></param>
        /// <returns></returns>
        private string GetMD5(string strText)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            string t2 = BitConverter.ToString(md5.ComputeHash(UTF8Encoding.Default.GetBytes(strText)), 4, 8);
            t2 = t2.Replace("-", "");

            t2 = t2.ToLower();

            return t2;
        }

        /// <summary>
        /// 根据自定义编码获取用户Id
        /// </summary>
        /// <param name="customNo"></param>
        /// <returns></returns>
        public long GetUserNo(string customNo)
        {
            return userNoRecordRep.Get(x => x.CustomNo == customNo)?.UID ?? 0;
        }
        #endregion

        /// <summary>
        /// 获取当前用户开卡时间
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result<DateTime?> GetCardApplyTime(long mallId, long uid)
        {
            var result = new Result<DateTime?>();
            try
            {
                var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = mallId,
                    UserID = uid
                });
                result.Data = res.Data?.ID == 0 ? null : res.Data?.ApplyTime;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
                result.Data = null;
                return result;
            }

        }


        /// <summary>
        /// 获取用户邀请记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        public List<GetInviteRecordModel> GetInviteRecord(long mallId, long uid, DateTime time, int pageIndex, int pageSize)
        {
            var data = new List<GetInviteRecordModel>();
            var firstTime = time.AddDays(1 - time.Day).Date;
            var endTime = time.AddDays(1 - time.Day).AddMonths(1).AddSeconds(-1);
            var list = inviteRecordRep.GetList(x => x.MallID == mallId && x.UID == uid
             && x.InviteTime >= firstTime && x.InviteTime <= endTime
             && x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.CreateTime, sortType: SortType.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            if (list.Count == 0)
            {
                return data;
            }
            data = ModelConverter.ConvertObject<List<InviteRecord>, List<GetInviteRecordModel>>(list);
            foreach (var item in data)
            {
                if (string.IsNullOrWhiteSpace(item.InviteeMoblie)) { continue; }
                item.InviteeMoblie = PIIHelper.MobileCoverup(item.InviteeMoblie);
            }
            return data;

        }

        /// <summary>
        /// 更新用户生日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="birthday"></param>
        /// <returns></returns>
        public bool UpdateBirthday(long mallId, long uid, DateTime birthday)
        {
            var userInfo = new
            {
                Birthday = birthday
            };

            var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserV2(new Mc.ClientUser.Service.ContractModel.UserPostRequestV2
            {
                UserPostCModel = new Mc.ClientUser.Service.ContractModel.UserPostCModel
                {
                    ID = uid,
                    MallID = mallId
                },
                UserInfo = JsonConvert.SerializeObject(userInfo)
            });

            return res.Code == 1;
        }
    }
}
