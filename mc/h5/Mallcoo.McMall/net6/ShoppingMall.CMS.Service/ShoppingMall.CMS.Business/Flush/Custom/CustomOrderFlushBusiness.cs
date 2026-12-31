using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
//using StackExchange.Redis;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using System.Web;

namespace ShoppingMall.CMS.Business.Flush.Custom
{
    /// <summary>
    /// 1000单问题
    /// </summary>
    public class CustomOrderFlushBusiness
    {
        #region GetInstance
        private static Lazy<CustomOrderFlushBusiness> lazy = new Lazy<CustomOrderFlushBusiness>(() => { return new CustomOrderFlushBusiness(); });
        private CustomOrderFlushBusiness() { }
        public static CustomOrderFlushBusiness GetInstance => lazy.Value;
        #endregion

        /// <summary>
        /// 定制商品活动仓储
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();

        UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();

        DShoppingCartRepository dShoppingCartRep => RepositoryContainer.Resolve<DShoppingCartRepository>();
        CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        /// <summary>
        /// 酒窖发货明细
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();


        /// <summary>
        /// 定制单明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();
        private CustomOrderSourceTaskRepository customOrderSourceTaskRep => RepositoryContainer.Resolve<CustomOrderSourceTaskRepository>();

        private DrpAgentOrderTaskRepository drpAgentOrderTaskRep => RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();

        private CustomTitleUsedStatsTaskRepository titleUsedStatsTaskRep => RepositoryContainer.Resolve<CustomTitleUsedStatsTaskRepository>();

        /// <summary>
        /// 分账支付
        /// </summary>
        private DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();


        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        private DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        public string baseUrl = "https://m{0}.mallcoo.cn/";
        private readonly string postUrl = "api/dawn/puppeteer/h5screenshot";
        private readonly string url = "a/view/shopping/showImg?data=";

        public Result<List<BatchOrderExcelDto>> GetExcelData(Stream fs, string fileExt)
        {
            var result = new Result<List<BatchOrderExcelDto>>();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件格式不正确";
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            var list = new List<BatchOrderExcelDto>();
            try
            {
                //数据
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    BatchOrderExcelDto dr = new BatchOrderExcelDto();
                    dr.WineBody = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    dr.Relish = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    dr.WineLabel = sheet.GetRow(i).GetCell(2) == null ? "" : sheet.GetRow(i).GetCell(2).ToString();
                    dr.WineLabelBack = sheet.GetRow(i).GetCell(3) == null ? "" : sheet.GetRow(i).GetCell(3).ToString();
                    dr.Qty = sheet.GetRow(i).GetCell(4) == null ? 0 : Convert.ToInt32(sheet.GetRow(i).GetCell(4).ToString());
                    dr.WishTitle = sheet.GetRow(i).GetCell(5) == null ? "" : sheet.GetRow(i).GetCell(5).ToString();
                    dr.WishContent = sheet.GetRow(i).GetCell(6) == null ? "" : sheet.GetRow(i).GetCell(6).ToString();
                    dr.Recipient = sheet.GetRow(i).GetCell(7) == null ? "" : sheet.GetRow(i).GetCell(7).ToString();
                    dr.Mobile = sheet.GetRow(i).GetCell(8) == null ? "" : sheet.GetRow(i).GetCell(8).ToString();
                    dr.Provice = sheet.GetRow(i).GetCell(9) == null ? "" : sheet.GetRow(i).GetCell(9).ToString();
                    dr.City = sheet.GetRow(i).GetCell(10) == null ? "" : sheet.GetRow(i).GetCell(10).ToString();
                    dr.Area = sheet.GetRow(i).GetCell(11) == null ? "" : sheet.GetRow(i).GetCell(11).ToString();
                    dr.Address = sheet.GetRow(i).GetCell(12) == null ? "" : sheet.GetRow(i).GetCell(12).ToString();
                    list.Add(dr);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "表数据解析错误";
            }
            result.Data = list;
            return result;
        }

        public async Task<Result> AddShoppingCart(List<BatchOrderExcelDto> list, long mallID, long uid, AddShoppingCartBatctRequest request)
        {
            var result = new Result();
            if (list == null || list.Count == 0)
            {
                result.SetErrorMsg("表格无数据");
                return result;

            }
            if (list.Any(x => x.Qty <= 0 || string.IsNullOrWhiteSpace(x.Mobile) || string.IsNullOrWhiteSpace(x.Recipient)
            || string.IsNullOrWhiteSpace(x.WishContent) || string.IsNullOrWhiteSpace(x.WishTitle) || string.IsNullOrWhiteSpace(x.WineLabelBack)
            || string.IsNullOrWhiteSpace(x.Provice) || string.IsNullOrWhiteSpace(x.City) || string.IsNullOrWhiteSpace(x.Area)
            || string.IsNullOrWhiteSpace(x.WineLabel) || string.IsNullOrWhiteSpace(x.Relish)
            || string.IsNullOrWhiteSpace(x.WineBody) || string.IsNullOrWhiteSpace(x.Address)))
            {
                result.SetErrorMsg("表格数据存在缺失，请检查");
                return result;
            }
            var act = customActivityRep.Get(x => x.Status == Mc.Mall.Enum.Status.Normal && x.MallID == mallID && x.IsOnline);
            if (act == null)
            {
                result.SetErrorMsg("暂无私定商品");
                return result;
            }
            var wineBodys = list.Select(x => x.WineBody).Distinct().ToList();
            var relishs = list.Select(x => x.Relish).Distinct().ToList();
            var wineBodysDict = new Dictionary<string, Tuple<long, long>>();
            var relishsDict = new Dictionary<string, Tuple<long, long>>();
            Product product = new Product();
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == act.ProductID);
                var propertyValues = work.PropertyValueRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                wineBodysDict = propertyValues.Where(x => wineBodys.Contains(x.Name)).ToList().ToDictionary(x => x.Name, x => new Tuple<long, long>(x.ID, x.ProductPropertyID));
                relishsDict = propertyValues.Where(x => relishs.Contains(x.Name)).ToList().ToDictionary(x => x.Name, x => new Tuple<long, long>(x.ID, x.ProductPropertyID));
            }
            if (wineBodysDict.Count != wineBodys.Count)
            {
                result.SetErrorMsg("酒体有误，请检查");
                return result;
            }
            if (relishsDict.Count != relishs.Count)
            {
                result.SetErrorMsg("风味有误，请检查");
                return result;
            }
            var customConfigs = customConfigRep.GetList(x => x.ActID == act.ID && x.Status == Mc.Mall.Enum.Status.Normal);
            List<DShoppingCart> carts = new List<DShoppingCart>();
            var li = list.FirstOrDefault();
            AddUserAddress(li.Provice, li.City, li.Area, li.Address, uid, li.Mobile, li.Recipient);
            List<string> titleImgList = new List<string>();
            List<string> conentImgList = new List<string>();
            foreach (var item in list)
            {
                var cart = new DShoppingCart();
                cart.MallID = product.MallID;
                cart.ShopID = product.ShopID;
                cart.ProductID = product.ID;
                cart.UID = uid;
                cart.ProductName = product.Name;
                cart.Property1ValueID = wineBodysDict[item.WineBody].Item1;
                cart.Property2ValueID = relishsDict[item.Relish].Item1;
                cart.PropertyValueIds = $"{cart.Property1ValueID},{cart.Property2ValueID}";
                cart.PropertyValueName = item.WineBody;
                cart.Property2ValueName = item.Relish;
                cart.PropertyValueNames = item.WineBody + "," + item.Relish;
                cart.PropertyNames = "酒体,风味";
                cart.PropertyIds = $"{wineBodysDict[item.WineBody].Item2},{relishsDict[item.Relish].Item2}";
                cart.Quantity = item.Qty;
                var labelBack = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack && x.Property2 == item.WineLabelBack);
                if (labelBack == null)
                {
                    result.SetErrorMsg($"酒标背景填写错误");
                    return result;
                }
                cart.WineLabelBackID = labelBack.ID;
                var label = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel && x.Property2 == item.WineLabel);
                if (label == null)
                {
                    result.SetErrorMsg($"酒标填写错误");
                    return result;
                }
                cart.WineLabelID = label.ID;
                var wish = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                cart.WineWishID = wish.ID;
                cart.WTFont = request.WTFont;
                cart.WCFont = request.WCFont;
                cart.WCFontSize = request.WCFontSize;
                cart.WishTitle = item.WishTitle;
                cart.WishContent = item.WishContent;
                cart.UpdateTime = DateTime.Now;
                cart.CreateTime = DateTime.Now;
                cart.Creator = "批量导入";
                cart.Updator = "批量导入";
                cart.ActID = act.ID;
                cart.ActType = act.ActType;
                cart.Status = Mc.Mall.Enum.Status.Normal;
                carts.Add(cart);
                if (string.IsNullOrEmpty(request.WTPreImg))
                {
                    var wineBody = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == cart.Property1ValueID);
                    var img = await GetImg(cart.WishTitle, 2, wineBody.Property2, cart.WTFont, "");
                    if (string.IsNullOrWhiteSpace(img))
                    {
                        result.SetErrorMsg("生成图片出错");
                        return result;
                    }
                    titleImgList.Add(img);
                }
                else
                {
                    titleImgList.Add(request.WTPreImg);
                }
                if (string.IsNullOrEmpty(request.WCPreImg))
                {
                    var img = await GetImg(cart.WishContent, 3, "", cart.WCFont, cart.WCFontSize);
                    if (string.IsNullOrWhiteSpace(img))
                    {
                        result.SetErrorMsg("生成图片出错");
                        return result;
                    }
                    conentImgList.Add(img);
                }
                else
                {
                    conentImgList.Add(request.WCPreImg);
                }
            }
            var index = 0;
            foreach (var cart in carts)
            {

                dShoppingCartRep.Insert(cart);
                SaveImg(cart, titleImgList[index], conentImgList[index]);
                index++;
            }
            return result;
        }

        private void SaveImg(DShoppingCart shoppingCart, string titleImg, string contentImg)
        {
            var title_photo = new CustomPhoto(shoppingCart.MallID, shoppingCart.ID, CustomPhotoType.Cart_WishTitle, titleImg);

            var content_photo = new CustomPhoto(shoppingCart.MallID, shoppingCart.ID, CustomPhotoType.Cart_WishContent, contentImg);
            customPhotoRep.InsertBatch(new List<CustomPhoto> {
            title_photo,
            content_photo
            });
        }

        private Result AddUserAddress(string provice, string city, string area, string address, long uid, string mobile, string recipient)
        {
            var result = new Result();
            var userAddress = userAddressRep.Get(x => x.UID == uid && x.Province == provice && x.City == city && x.District == area && x.Address == address);
            if (userAddress != null)
            {
                if (userAddress.IsFrequent) { return result; }
                userAddressRep.UpdateOne(x => x.UID == uid && x.IsFrequent, x => x.Set(t => t.IsFrequent, false));
                userAddressRep.UpdateOne(x => x.UID == uid && x.ID == userAddress.ID, x => x.Set(t => t.IsFrequent, true));
                return result;
            }

            var regons = regionRep.GetList(x => (x.Name == provice && x.Depth == 1) || (x.Name == city && x.Depth == 2) || (x.Name == area && x.Depth == 3));
            if (regons.Count < 3)
            {
                result.SetError("省市区信息有误，请检查");
                return result;
            }
            userAddress = new UserAddress();
            userAddress.Address = address;
            userAddress.Province = provice;
            userAddress.ProvinceID = regons.FirstOrDefault(x => x.Name == provice).ID;
            userAddress.City = city;
            var _city = regons.FirstOrDefault(x => x.Name == city);
            if (_city.ParentID != userAddress.ProvinceID)
            {
                result.SetError("省市区信息有误，请检查");
                return result;
            }
            userAddress.CityID = _city.ID;
            var district = regons.FirstOrDefault(x => x.Name == area);
            if (district.ParentID != _city.ID)
            {
                result.SetError("省市区信息有误，请检查");
                return result;
            }
            userAddress.District = area;
            userAddress.DistrictID = district.ID;
            userAddress.IsFrequent = true;
            userAddress.IsValid = true;
            userAddress.UID = uid;
            userAddress.Mobile = mobile;
            userAddress.UserName = recipient;
            userAddress.Status = Mc.Mall.Enum.Status.Normal;
            userAddressRep.UpdateOne(x => x.UID == uid && x.IsFrequent, x => x.Set(t => t.IsFrequent, false));
            userAddressRep.Insert(userAddress);
            return result;
        }


        /// <summary>
        /// 生成图片时的字体 大小
        /// </summary>
        private Dictionary<string, string> dictFontSizeObj = new Dictionary<string, string> {
            { "S_22","0"},
            { "S_26","33"},
            { "S_30","66"},
            { "S_34","99"},
        };

        /// <summary>
        /// type == 2 是主标题 type ==3 是寄语
        /// </summary>
        /// <param name="wish"></param>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <param name="fontType"></param>
        /// <param name="fontSize"></param>
        /// <returns></returns>
        public async Task<string> GetImg(string wish, int type = 3, string year = "", string fontType = "", string fontSize = "", string textAlign = null, string verticalAlign = null)
        {
            var text = wish.Replace("\r", "").Replace("\n", "<br/>");
            var data = new
            {
                type = type,
                text = HttpUtility.UrlEncode(text).Replace("+", "%20"),
                year = year,
                fontType = fontType,
                fontSize = dictFontSizeObj.ContainsKey("S_" + fontSize) ? dictFontSizeObj["S_" + fontSize] : fontSize,
                WCTextAlign = "",
                WCVerticalAlign = ""
            };

            if (type == 3)
            {
                data = new
                {
                    type = type,
                    text = HttpUtility.UrlEncode(text).Replace("+", "%20"),
                    year = year,
                    fontType = fontType,
                    fontSize = dictFontSizeObj.ContainsKey("S_" + fontSize) ? dictFontSizeObj["S_" + fontSize] : fontSize,
                    WCTextAlign = textAlign,
                    WCVerticalAlign = verticalAlign
                };
            }

            var obj = new
            {
                url = baseUrl + url + HttpUtility.UrlEncode(JsonConvert.SerializeObject(data)),
                className = "part" + type
            };
            var resStr = await HttpHelper.PostAsync(baseUrl + postUrl, JsonConvert.SerializeObject(obj));
            var res = JsonConvert.DeserializeObject<MedalResponse<string>>(resStr);
            return res.Data;
        }

        public async Task<Result> AddShoppingCartBatch(Stream fs, string fileExt, long mallId, long uid, AddShoppingCartBatctRequest request, string env)
        {
            baseUrl = string.Format(baseUrl, env);
            var dataResult = GetExcelData(fs, fileExt);
            if (dataResult.Code != CodeEnum.Success)
            {
                return dataResult;
            }
            return await AddShoppingCart(dataResult.Data, mallId, uid, request);
        }

        #region 历史数据调整

        /// <summary>
        /// 历史数据更新---OrderDeposit数据更新
        /// </summary>
        /// <param name="dUniqueId"></param>
        /// <param name="depositFee"></param>
        /// <param name="month"></param>
        private void UpdateOrderDeposit(long mallId, string dUniqueId, int month)
        {
            orderDepositRep.UpdateMany(x => x.DUniqueID == dUniqueId && x.MallID == mallId, x => x.Set(t => t.FreeDuration, month));
        }

        /// <summary>
        /// 更新酒窖单
        /// </summary>
        /// <param name="dUniqueId"></param>
        /// <param name="month"></param>
        private void UpdateCellars(long mallId, string dUniqueId, int month)
        {
            var cellars = wineCellarRep.GetList(x => x.MallID == mallId && x.DUniqueID == dUniqueId && x.Status == Mc.Mall.Enum.Status.Normal);
            foreach (var item in cellars)
            {
                //if (item.FreeDuration > 0) { continue; }
                //if (!item.StartTime.HasValue)
                //{
                //    wineCellarRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.FreeDuration, month));
                //    continue;
                //}
                if (!item.ExpireTime.HasValue || !item.LastPayTime.HasValue)
                {
                    continue;
                }

                var LastPayTime = item.ExpireTime.Value.AddDays(-30);
                //var expriceTime = item.StartTime.Value.AddMonths(month);
                //if (expriceTime < DateTime.Now.AddDays(10))
                //{
                //    expriceTime = DateTime.Now.AddDays(10);
                //};
                item.Remark += $";LastPayTime:{item.LastPayTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改为{LastPayTime.ToString("yyyy-MM-dd HH:mm:ss")}";
                wineCellarRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.LastPayTime, LastPayTime).Set(t => t.Remark, item.Remark));
            }
        }

        /// <summary>
        /// 更新续费单数据
        /// </summary>
        /// <param name="dUniqueId"></param>
        /// <param name="month"></param>
        private void UpdateRenewOrder(long mallId, string dUniqueId, int month)
        {
            var list = renewOrderRep.GetList(x => x.DUniqueID == dUniqueId && x.MallID == mallId && x.OrderType != RenewOrderType.Renew);
            foreach (var item in list)
            {
                if (!item.ExpireTime.HasValue)
                {
                    renewOrderRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.FreeDuration, month));
                    continue;
                }
                //新数据不需要刷
                if (item.FreeDuration > 0) { continue; }
                var expriceTime = item.StartTime.Value.AddMonths(month);
                if (expriceTime < DateTime.Now.AddDays(10))
                {
                    expriceTime = expriceTime.AddDays(10);
                };
                string remark = $"ExpireTime:{item.ExpireTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改为{expriceTime.ToString("yyyy-MM-dd HH:mm:ss")}";
                renewOrderRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.FreeDuration, month).Set(t => t.ExpireTime, expriceTime).Set(t => t.Remark, remark));
            }
            renewOrderRep.UpdateMany(x => x.Days == 365, x => x.Set(t => t.Days, 12));
        }

        public void UpdateNewCustom(long mallId, string dUniqueId, int month)
        {
            //UpdateOrderDeposit(mallId, dUniqueId, month);
            //UpdateRenewOrder(mallId, dUniqueId, month);
            UpdateCellars(mallId, dUniqueId, month);
        }

        public void UpdateCellarExpireTime(long id, long mallId, string dUniqueId, int month)
        {
            var wineCellar = wineCellarRep.Get(x => x.MallID == mallId && x.ID == id && x.DUniqueID == dUniqueId);
            var expireTime = wineCellar.StartTime.Value.AddMonths(month);
            if (expireTime < DateTime.Now.AddDays(10))
            {
                expireTime = DateTime.Now.AddDays(10);
            }
            string remark = $"ExpireTime:{wineCellar.ExpireTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改为{expireTime.ToString("yyyy-MM-dd HH:mm:ss")}";
            wineCellarRep.UpdateOne(x => x.ID == id && x.DUniqueID == dUniqueId && x.MallID == mallId, x => x.Set(t => t.ExpireTime, expireTime).Set(t => t.ExpireTime, expireTime).Set(t => t.Remark, remark));
        }

        public void UpdateCellarCustomize(long id, long configId, CustomConfigType wineLabelBack, long productId)
        {
            var customConfig = customConfigRep.Get(x => x.ID == configId && x.Type == wineLabelBack);
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.CustomConfigID, configId)
            .Set(t => t.ProductID, productId)
            .Set(t => t.Property1, customConfig.Property1).Set(t => t.Property2, customConfig.Property2)
            .Set(t => t.Photo1, customConfig.Photo1));

        }
        #endregion

        /// <summary>
        /// 更新ordersku 数据
        /// </summary>
        public void UpdaterOrdersku()
        {
            List<long> ids = new List<long> {
            19020,
            19024
            };
            customOrderSkuRep.UpdateMany(x => ids.Contains(x.ID) && x.CellarID == 2629, x => x.Set(t => t.CellarID, 2728));
        }


        /// <summary>
        /// 获取用户的上级信息
        /// </summary>
        /// <returns></returns>
        public string GetUserParent(int index, int size = 1000)
        {
            var startTime = Convert.ToDateTime("2023-08-23 00:00:00");
            var customOrders = customOrderRep.GetList(x => x.MallID > 0 && x.CreateTime < startTime, sortExp: x => x.ID, sortType: SortType.Ascending, limit: size, skip: (index - 1) * size);
            using (UnitOfWork work = new UnitOfWork())
            {
                var uids = customOrders.Select(x => x.UID).Distinct().ToList();
                var drpUsers = work.DrpUserRep.GetList(x => uids.Contains(x.UID) && x.Status == 1).ToList();
                var puids = drpUsers.Select(x => x.PID).Distinct().ToList();
                var drpParents = work.DrpUserRep.GetList(x => puids.Contains(x.UID) && x.Status == 1).ToList();
                var drpBinds = work.DrpCustomerBindRep.GetList(x => uids.Contains(x.CustomerID) && x.UserID != x.CustomerID && x.Status == Status.Normal).ToList();
                var drpBindUids = drpBinds.Select(x => x.UserID).Distinct().ToList();
                var drpBindUsers = work.DrpUserRep.GetList(x => drpBindUids.Contains(x.UID) && x.Status == 1).ToList();
                string name = "";
                foreach (var item in customOrders)
                {
                    var drpUser = drpUsers.FirstOrDefault(x => x.UID == item.UID) ?? new DrpUser();
                    var drpParent = new DrpUser();
                    if (drpUser.PID > 0)
                    {
                        drpParent = drpParents.FirstOrDefault(x => x.UID == drpUser.PID) ?? new DrpUser();
                        name = string.IsNullOrWhiteSpace(drpParent.RealName) ? drpParent.Name : drpParent.RealName;
                        customOrderRep.UpdateMany(x => x.ID == item.ID, x => x
                        .Set(t => t.BindUserName, name)
                        .Set(t => t.BindUserType, drpParent.Type)
                        .Set(t => t.UserType, drpUser.Type)
                        .Set(t => t.BindUserSecType, drpParent.SecType)
                        .Set(t => t.BindUserMobile, drpParent.Mobile)
                        .Set(t => t.BindUserID, drpParent.UID));
                        continue;
                    }

                    var drpBind = drpBinds.FirstOrDefault(x => x.CustomerID == item.UID);
                    if (drpBind == null)
                    {
                        name = string.IsNullOrWhiteSpace(drpParent.RealName) ? drpParent.Name : drpParent.RealName;
                        customOrderRep.UpdateMany(x => x.ID == item.ID, x => x
                           .Set(t => t.BindUserName, name)
                           .Set(t => t.BindUserType, drpParent.Type)
                           .Set(t => t.UserType, drpUser.Type)
                           .Set(t => t.BindUserSecType, drpParent.SecType)
                           .Set(t => t.BindUserMobile, drpParent.Mobile)
                           .Set(t => t.BindUserID, drpParent.UID));
                        continue;
                    }
                    drpParent = drpBindUsers.FirstOrDefault(x => x.UID == drpBind.UserID) ?? new DrpUser();
                    name = string.IsNullOrWhiteSpace(drpParent.RealName) ? drpParent.Name : drpParent.RealName;
                    customOrderRep.UpdateMany(x => x.ID == item.ID, x => x
                           .Set(t => t.BindUserName, name)
                           .Set(t => t.BindUserType, drpParent.Type)
                           .Set(t => t.UserType, drpUser.Type)
                           .Set(t => t.BindUserSecType, drpParent.SecType)
                           .Set(t => t.BindUserMobile, drpParent.Mobile)
                           .Set(t => t.BindUserID, drpParent.UID));
                }
            }

            return $"{index}-ok-{customOrders.Count}";
        }

        /// <summary>
        /// 获取订单占用经销商库存数量
        /// </summary>
        /// <param name="index"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public string GetAgentStock(int index, int size = 1000)
        {
            var customOrders = customOrderRep.GetList(x => x.MallID > 0 && x.Status == Mc.Mall.Enum.Status.Normal
            && x.COrderStatus != COrderStatus.None && x.COrderStatus != COrderStatus.UnPay
            && x.COrderStatus != COrderStatus.UserClose && x.COrderStatus != COrderStatus.SystemClose, sortExp: x => x.ID, sortType: SortType.Ascending, limit: size, skip: (index - 1) * size);

            var cOrderIds = customOrders.Select(x => x.ID).ToList();
            var customOrderItems = customOrderDetailRep.GetList(x => cOrderIds.Contains(x.COrderID));
            var orderIds = customOrders.Select(x => x.OrderID).ToList();
            var orderItemIds = customOrderItems.Select(x => x.OrderDetailID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpOrderItems = work.DrpOrderItemRep.GetList(x => orderIds.Contains(x.RefOrderID) && orderItemIds.Contains(x.RefOrderItemID) && (x.StockItemID > 0 || x.RsStatus == 4)).ToList();
                if (drpOrderItems.Count == 0)
                {
                    return $"{index}-无经销商相关订单-{customOrders.Count}";
                }
                foreach (var item in customOrderItems)
                {
                    var items = drpOrderItems.Where(x => x.RefOrderItemID == item.OrderDetailID).ToList();
                    if (items.Count == 0) { continue; }
                    var agentStock = items.Where(x => x.StockItemID > 0).Sum(x => x.Quantity) + items.Where(x => x.RsStatus == 4).Sum(x => x.RsQuantity);
                    customOrderDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.AgentStock, agentStock));
                }
            }
            return $"{index}-ok-{customOrders.Count}";

        }

        /// <summary>
        /// 更新酒窖单数量为0 但是状态为储存中的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string FlushCellarStatus(long mallId)
        {
            var cellars = wineCellarRep.GetList(x => x.MallID == mallId && x.Quantity == 0 && x.CellarStatus == CellarStatus.Depositing);
            int count = 0;
            foreach (var cellar in cellars)
            {
                var giftRecords = giftRecordRep.GetList(x => x.CellarID == cellar.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.GiftStatus != GiftStatus.Canceled, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
                //还有待接受转赠的 不做调整
                if (giftRecords.Count(x => x.GiftStatus == GiftStatus.Request) > 0) { continue; }
                var deliveryDetails = cellarDeliveryDetailRep.GetList(x => x.CellarID == cellar.ID && x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal && x.DeliveryStatus != CDeliveryStatus.SendFail, sortExp: x => x.CreateTime, sortType: SortType.Ascending, readPreference: ReadPreference.PrimaryPreferred);
                if (deliveryDetails.Count(x => x.DeliveryStatus == CDeliveryStatus.SendingGoods || x.DeliveryStatus == CDeliveryStatus.SendGoods) > 0) { continue; }
                CellarStatus cellarStatus = CellarStatus.Send;
                //表示全部转赠 则 酒窖状态需要变成已转赠
                if (deliveryDetails.Count() == 0)
                {
                    cellarStatus = CellarStatus.Gifted;
                }
                var remark = cellar.Remark + ";数据状态更新";
                wineCellarRep.UpdateOne(x => x.ID == cellar.ID, x => x.Set(t => t.CellarStatus, cellarStatus)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "转赠确认-订单确认完成").Set(t => t.UpdatorID, 0).Set(t => t.Remark, remark));
                count++;
            }
            return $"已处理{count},共{cellars.Count}";
        }

        /// <summary>
        /// 更新酒窖单状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cellarId"></param>
        /// <param name="cellarStatus"></param>
        public void FlushCellarStatus(long mallId, long cellarId, CellarStatus cellarStatus)
        {
            wineCellarRep.UpdateOne(x => x.ID == cellarId && x.MallID == mallId, x => x.Set(t => t.CellarStatus, cellarStatus));

        }


        /// <summary>
        /// 更新定制单表数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="targetUid"></param>
        public void FlushOrderUID(long mallId, long uid, long targetUid)
        {
            customOrderRep.UpdateMany(x => x.MallID == mallId && x.UID == uid, x => x.Set(t => t.UID, targetUid));

            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => x.MallID == mallId && x.UID == uid).ToList();
                foreach (var order in orders)
                {
                    order.UID = targetUid;
                    work.OrderRep.Update(order);
                }
                work.Save();
                var drpshopOrders = work.DrpShopOrderRep.GetList(x => x.ProjectID == mallId && x.RefUserID == uid);
                foreach (var drpShopOrder in drpshopOrders)
                {
                    drpShopOrder.RefUserID = targetUid;
                    work.DrpShopOrderRep.Update(drpShopOrder);
                }
                work.Save();
            }
        }

        /// <summary>
        /// 更新drpuser 数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="dprUserId"></param>
        public void FlushDrpUser(long mallId, long dprUserId)
        {
            using (EFContext context = new EFContext())
            {
                var drpUser = context.DrpUser.Where(x => x.ProjectID == mallId && x.ID == dprUserId).FirstOrDefault();
                drpUser.Status = 3;
                context.Update(drpUser);
                context.SaveChanges();
            }
        }

        public void UpdateOrderSourceTask(long mallId, long id)
        {
            customOrderSourceTaskRep.UpdateTask(mallId, id);
        }

        public void UpdateUserType()
        {
            customOrderRep.UpdateMany(x => x.UID == 231945195, x => x.Set(t => t.UserType, DrpUserType.Agency)
            .Set(t => t.BindUserID, 195456932).Set(t => t.BindUserMobile, "13034355188").Set(t => t.BindUserName, "仇莹").Set(t => t.BindUserType, DrpUserType.Manufacturer));
            customOrderRep.UpdateMany(x => x.UID == 196964872, x => x.Set(t => t.UserType, DrpUserType.General)
           .Set(t => t.BindUserID, 0).Set(t => t.BindUserMobile, "").Set(t => t.BindUserName, "").Set(t => t.BindUserType, (DrpUserType)0));

        }

        /// <summary>
        /// 获取用户员工分享官角色（是否包含在excel中）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startId"></param>
        /// <param name="index"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public async Task<string> UpdateOrderBindDistrType(long mallId, long startId = 89405, int index = 1, int size = 10)
        {
            var customOrders = customOrderRep.GetList(x => x.MallID == mallId && x.ID > startId, sortExp: x => x.ID, sortType: SortType.Ascending, skip: (index - 1) * size, limit: size);
            customOrders = customOrders.Where(x => x.BindDistrType == 0).ToList();
            var str = $"共需要执行{customOrders.Count}条;";
            var count = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var item in customOrders)
                {
                    long pid = work.DrpUserRep.Get(x => x.UID == item.UID && x.Status == 1)?.PID ?? 0;
                    if (pid == 0)
                    {
                        pid = work.DrpCustomerBindRep.Get(x => x.CustomerID == item.UID && x.Status == Status.Normal)?.UserID ?? 0;
                    }
                    if (pid == 0)
                    {
                        continue;
                    }
                    var res = await GetExportUserService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.GetExportUserRequest
                    {
                        ProjectID = mallId,
                        UserID = pid
                    }, mallId, pid.ToString());
                    if (res.BizCode != 1)
                    {
                        str += $"订单{item.OrderNo}获取上级信息失败；";
                        continue;
                    }
                    if (res.Data == null) { continue; }
                    if (item.CreateTime >= res.Data.BecomeTime && item.CreateTime >= res.Data.ImportTime)
                    {
                        customOrderRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.BindDistrType, res.Data.UserType));
                        ++count;
                    }
                }

            }

            return str + $"共更新{count}条数据";
        }

        /// <summary>
        /// 更新订单收货地址
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="corderId"></param>
        /// <param name="districtID"></param>
        /// <param name="district"></param>
        /// <param name="townID"></param>
        /// <param name="town"></param>
        /// <param name="address"></param>
        public void UpdateOrderAddress(long mallId, long corderId, int districtID, string district, int townID, string town, string address, string phone)
        {
            var corder = customOrderRep.Get(x => x.MallID == mallId && x.ID == corderId);
            customOrderRep.UpdateOne(x => x.MallID == mallId && x.ID == corderId, x => x.Set(t => t.DistrictID, districtID).Set(t => t.District, district)
            .Set(t => t.Town, town).Set(t => t.TownID, townID).Set(t => t.ReceiveAddress, address).Set(t => t.ReceiverPhone, phone));
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == mallId && x.ID == corder.OrderID);
                order.District = district;
                order.DistrictID = districtID;
                order.Town = town;
                order.TownID = townID;
                order.ReceiveAddress = address;
                order.ReceiverPhone = phone;
                work.OrderRep.Update(order);
                work.Save();
            }
        }

        /// <summary>
        /// 获取所属平台信息
        /// </summary>
        /// <returns></returns>
        public string UpdateUserPlatform(int index, int size = 1000)
        {
            var customOrders = customOrderRep.GetList(x => x.MallID > 0, sortExp: x => x.ID, sortType: SortType.Ascending, limit: size, skip: (index - 1) * size);
            using (UnitOfWork work = new UnitOfWork())
            {
                var uids = customOrders.Select(x => x.BindUserID).Distinct().ToList();
                var drpUsers = work.DrpUserRep.GetList(x => uids.Contains(x.UID) && x.Status == 1).ToList();

                foreach (var item in customOrders)
                {
                    var drpUser = drpUsers.FirstOrDefault(x => x.UID == item.BindUserID) ?? new DrpUser();
                    DrpUser platUser = GetPlatUser(work, drpUser, 5);
                    string platformUserName = string.IsNullOrWhiteSpace(platUser.RealName) ? platUser.Name : platUser.RealName;
                    customOrderRep.UpdateMany(x => x.ID == item.ID, x => x
                     .Set(t => t.BindUserLevel, drpUser.Level)
                     .Set(t => t.PlatformUserName, platformUserName)
                     .Set(t => t.PlatformUserMobile, platUser.Mobile));
                }
            }

            return $"{index}-ok-{customOrders.Count}";
        }


        /// <summary>
        /// 获取最上级绑定平台账号
        /// </summary>
        /// <param name="work"></param>
        /// <param name="pDrpUser"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private DrpUser GetPlatUser(UnitOfWork work, DrpUser pDrpUser, int count)
        {
            if (pDrpUser.PID == 0)
            {
                if (pDrpUser.Type == DrpUserType.Platform || pDrpUser.Type == DrpUserType.Manufacturer)
                {
                    return pDrpUser;
                }
                return new DrpUser();
            }
            if (count == 0)
            {
                return new DrpUser();
            }
            var drpUser = work.DrpUserRep.Get(x => x.UID == pDrpUser.PID && x.Status == 1);

            return GetPlatUser(work, drpUser, --count);
        }

        /// <summary>
        /// 更新所属上级分享官信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startId"></param>
        /// <param name="index"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public string GetParentDistriborInfo(long mallId, long startId = 0, int index = 1, int size = 10)
        {
            var customOrders = customOrderRep.GetList(x => x.MallID == mallId && x.ID > startId, sortExp: x => x.ID, sortType: SortType.Ascending, skip: (index - 1) * size, limit: size);
            var str = $"共需要执行{customOrders.Count}条;";
            var count = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var item in customOrders)
                {
                    if (item.BindUserID <= 0) { continue; }
                    DrpUser pDrpUser = work.DrpUserRep.Get(x => x.UID == item.BindUserID && x.Status == 1) ?? new DrpUser();
                    string parentDistributorName = "";
                    string parentDistributorMobile = "";
                    //上级已经是一级分享官直接导出
                    if ((pDrpUser.Type == DrpUserType.Distributor || pDrpUser.SecType == DrpUserType.Distributor) && pDrpUser.Level == 1)
                    {
                        parentDistributorName = string.IsNullOrWhiteSpace(pDrpUser.RealName) ? pDrpUser.Name : pDrpUser.RealName;
                        parentDistributorMobile = pDrpUser.Mobile;
                    }
                    //上级是二级分享官，需要找一级分享官
                    else if ((pDrpUser.Type == DrpUserType.Distributor || pDrpUser.SecType == DrpUserType.Distributor) && pDrpUser.Level == 2)
                    {
                        var pDUser = work.DrpUserRep.Get(x => x.UID == pDrpUser.PID && x.Status == 1) ?? new DrpUser();
                        parentDistributorName = string.IsNullOrWhiteSpace(pDUser.RealName) ? pDUser.Name : pDUser.RealName;
                        parentDistributorMobile = pDUser.Mobile;
                    }
                    else
                    {
                        continue;
                    }
                    customOrderRep.UpdateMany(x => x.OrderTradeID == item.OrderTradeID, x => x
                   .Set(t => t.ParentDistributorName, parentDistributorName)
                   .Set(t => t.ParentDistributorMobile, parentDistributorMobile));
                    ++count;
                }
            }

            return str + $"共更新{count}条数据";
        }

        /// <summary>
        /// 更新酒窖单过期时间
        /// </summary>
        /// <param name="cellarId"></param>
        public void UpdateWineCellarExp(long cellarId)
        {
            var expireTime = DateTime.Now.AddMonths(1);
            var recycleTime = expireTime.AddYears(1);
            wineCellarRep.UpdateOne(x => x.ID == cellarId, x => x.Set(t => t.ExpireTime, expireTime).Set(t => t.RecycleTime, recycleTime));
        }


        public void UpdOrderData(string orderNo, string buyer)
        {
            CustomOrder customOrder = customOrderRep.Get(x => x.OrderNo == orderNo);
            OrderTrade orderTrade = null;
            Entity.Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == customOrder.OrderID);
                orderTrade = work.orderTradeRep.Get(x => x.ID == order.OrderTradeID);
            }
            var wineCellar = wineCellarRep.Get(x => x.COrderID == customOrder.ID);
            if (wineCellar != null)
            {
                throw new Exception("已执行");
            }
            List<CustomOrderDetail> cOrderDetails = customOrderDetailRep.GetList(x => x.COrderID == customOrder.ID);

            SaveWineCellar(customOrder);
            drpAgentOrderTaskRep.Insert(new DrpAgentOrderTask(order.MallID, order.ID, order.UID));
            titleUsedStatsTaskRep.Insert(new CustomTitleUsedStatsTask(customOrder.MallID, customOrder.OrderID));
            CreateDrpVaultCreateTask(orderTrade, order);
            drpSubAccountRep.UpdateMany(x => x.OrderTradeID == orderTrade.ID, x => x.Set(t => t.TransactionId, orderTrade.PaymentTradeNo));
            SaveDrpShopPay(new List<Entity.Order> { order }, buyer);
            SaveBatchSaleTask(cOrderDetails, order);
            orderEventTaskRep.AddTask(customOrder.MallID, orderTrade.ID, OrderEventType.Paid);
        }



        private void SaveBatchSaleTask(List<CustomOrderDetail> cOrderDetails, Entity.Order order)
        {
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
            {
                return;
            }
            var tasks = new List<ProductSaleTask>();
            foreach (var cOrderDetail in cOrderDetails)
            {
                for (int i = 0; i < cOrderDetail.Quantity; i++)
                {
                    tasks.Add(new ProductSaleTask(cOrderDetail.MallID, cOrderDetail.ShopID, cOrderDetail.ProductID, SaleType.Order, cOrderDetail.ID, cOrderDetail.PropertyValueIds, ""));
                }
            }

            if (tasks.Count > 0)
            {
                productSaleTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 电商订单支付用户信息（仅分销使用）
        /// </summary>
        /// <param name="orderList"></param>
        /// <param name="payNotify"></param>
        private void SaveDrpShopPay(List<Entity.Order> orderList, string buyer)
        {
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    foreach (var order in orderList)
                    {
                        if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation) { continue; }
                        var drpOrderPay = work.DrpShopPayRep.Get(x => x.ProjectID == order.MallID && x.TradeID == order.OrderTradeID && x.OrderID == order.ID);
                        if (drpOrderPay != null) { continue; }
                        drpOrderPay = new DrpShopPay(order.MallID, order.OrderTradeID, order.ID, order.UID, buyer);
                        work.DrpShopPayRep.Insert(drpOrderPay);
                        work.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                //保存暂不处理
                return;
            }

        }

        /// <summary>
        /// 生成分销钱包生成记录
        /// </summary>
        /// <param name="orderTrade"></param>
        public void CreateDrpVaultCreateTask(OrderTrade orderTrade, Entity.Order order)
        {
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
            {
                return;
            }
            var info = drpVaultCreateTaskRep.Get(x => x.TargetID == orderTrade.ID && x.Type == 1);
            if (info != null) { return; }
            DrpVaultCreateTask task = new DrpVaultCreateTask(orderTrade.MallID, orderTrade.ID, 1);
            drpVaultCreateTaskRep.Insert(task);
        }

        private void SaveWineCellar(CustomOrder customOrder)
        {
            if (customOrder.DeliverType != CDeliverTypeEnum.Deposit) { return; }
            var cOrderDetails = customOrderDetailRep.GetList(x => x.COrderID == customOrder.ID && x.Status == Status.Normal);
            var orderDeposits = orderDepositRep.GetList(x => x.COrderID == customOrder.ID);
            var nowTime = DateTime.Now;
            //var user= UserBusiness.GetInstance.GetByUID(customOrder.UID, customOrder.MallID);
            foreach (var item in cOrderDetails)
            {
                var orderDeposit = orderDeposits.FirstOrDefault(x => x.COrderDetailID == item.ID);
                var wineCellar = new WineCellar(item.CreatorID, item.Creator);
                wineCellar.COrderID = item.COrderID;
                wineCellar.CellarNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
                wineCellar.COrderDetailID = item.ID;
                wineCellar.MallID = item.MallID;
                wineCellar.Quantity = item.Quantity - item.BackQuantity;
                wineCellar.ShopID = item.ShopID;
                wineCellar.UID = customOrder.UID;
                wineCellar.UserName = customOrder.UserName;
                wineCellar.Mobile = customOrder.Mobile;
                wineCellar.DepositID = orderDeposit.DepositID;
                wineCellar.DUniqueID = orderDeposit.DUniqueID;
                wineCellar.FreeDuration = orderDeposit.FreeDuration;
                //wineCellar.StartTime = nowTime;
                //wineCellar.ExpireTime = nowTime.AddDays(365);
                //wineCellar.LastPayTime = GetTime(wineCellar.ExpireTime.Value, -orderDeposit.RenewTime, orderDeposit.RenewType);
                //wineCellar.RecycleTime = GetTime(wineCellar.ExpireTime.Value, orderDeposit.RecycleTime, orderDeposit.RecycleType);
                //wineCellar.StartChargeTime = GetTime(wineCellar.ExpireTime.Value, orderDeposit.BillTime, orderDeposit.BillType);
                wineCellar.CellarStatus = CellarStatus.UnCustom;
                wineCellar.DepositFee = orderDeposit.DepositFee;
                wineCellar.DepositName = orderDeposit.Name;
                wineCellar.ActType = customOrder.ActType;
                wineCellarRep.Insert(wineCellar);
                SetRenewOrder(wineCellar, orderDeposit, item.ServiceFee);
            }
        }

        /// <summary>
        /// 酒窖续费记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="orderDeposit"></param>
        /// <param name="serviceFee"></param>
        private void SetRenewOrder(WineCellar wineCellar, OrderDeposit orderDeposit, double serviceFee)
        {
            var entity = new RenewOrder(wineCellar.CreatorID, wineCellar.Creator);
            entity.MallID = wineCellar.MallID;
            entity.Quantity = wineCellar.Quantity;
            entity.OrderType = RenewOrderType.Order;
            entity.ReOrderNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
            entity.ReOrderStatus = ReOrderStatus.Paid;
            entity.ShopID = wineCellar.ShopID;
            entity.UID = wineCellar.UID;
            entity.COrderID = wineCellar.COrderID;
            entity.COrderDetailID = wineCellar.COrderDetailID;
            entity.CellarID = wineCellar.ID;
            entity.Days = 12;
            entity.DepositID = orderDeposit.DepositID;
            entity.OverDays = 0;
            entity.RecycleDate = null;
            entity.ExpireTime = wineCellar.ExpireTime;
            entity.Amount = Convert.ToDecimal(serviceFee);
            entity.StartTime = DateTime.Now;
            entity.PayOrderNo = "";
            entity.DepositName = orderDeposit.Name;
            entity.DUniqueID = orderDeposit.DUniqueID;
            entity.FreeDuration = orderDeposit.FreeDuration;
            entity.Photo = orderDeposit.Photo;
            entity.Desc = orderDeposit.Desc;
            entity.ReOrderDeposit.RecycleTime = orderDeposit.RecycleTime;
            entity.ReOrderDeposit.RecycleType = orderDeposit.RecycleType;
            entity.ReOrderDeposit.RenewTime = orderDeposit.RenewTime;
            entity.ReOrderDeposit.RenewType = orderDeposit.RenewType;
            entity.ReOrderDeposit.DepositFee = orderDeposit.DepositFee;
            entity.ReOrderDeposit.EffectTime = orderDeposit.EffectTime;
            entity.ReOrderDeposit.BillTime = orderDeposit.BillTime;
            entity.ReOrderDeposit.BillType = orderDeposit.BillType;
            renewOrderRep.Insert(entity);
        }


        /// <summary>
        /// 添加订单来源任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public int AddCustomOrderSourceTask(long mallID, long userID)
        {
            var coustomOrders = customOrderRep.GetList(x => x.MallID == mallID && x.BCOrderID > 0 && x.BindUserType == 0 && x.UID == userID);
            foreach (var customOrder in coustomOrders)
            {
                customOrderSourceTaskRep.Insert(new CustomOrderSourceTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.UID));
            }
            return coustomOrders.Count;
        }
    }
}
