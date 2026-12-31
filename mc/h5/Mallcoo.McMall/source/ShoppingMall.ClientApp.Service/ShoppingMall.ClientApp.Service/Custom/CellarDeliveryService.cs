using Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.Curve;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 酒窖发货service
    /// </summary>
    public class CellarDeliveryService
    {
        #region GetInstance

        private static Lazy<CellarDeliveryService> _instance = new Lazy<CellarDeliveryService>(() => new CellarDeliveryService());
        public static CellarDeliveryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CellarDeliveryService() { }

        #endregion

        #region Init
        /// <summary>
        /// 酒窖仓储
        /// </summary>
        private WineCellarRepository WineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 酒窖发货明细仓储
        /// </summary>
        private CellarDeliveryDetailRepository CellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// 用户收货地址仓储
        /// </summary>
        private UserAddressRepository UserAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();

        /// <summary>
        /// 酒窖定制信息保存
        /// </summary>
        private CellarCustomizeDetailRepository CellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();
        private ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();

        #endregion

        /// <summary>
        /// 酒窖商品寄送
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel<CellarDeliveryModel> CellarDelivery(CellarDeliveryRequest request, long mallID, long userID)
        {
            var result = new ResponseModel<CellarDeliveryModel>();

            #region 入参校验
            ResponseModel<WineCellar> checkResponse = CheckRequest(request, mallID, userID);
            if (checkResponse.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<CellarDeliveryModel>() { Code = checkResponse.Code, Message = checkResponse.Message };
            }
            #endregion
            var user = UserBusiness.GetInstance.GetByUID(userID, mallID);
            if (user == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "用户未登录或身份失效";
                return result;
            }

            #region 获取选择的收货地址
            UserAddress userAddress = UserAddressRep.GetByUidAndId(userID, request.AddrID);
            if (userAddress == null) { return new ResponseModel<CellarDeliveryModel>() { Code = Code.CodeEnum.ParameterError, Message = "未找到对应收货地址" }; }
            #endregion

            #region 扣减酒窖中的商品数量
            CellarStatus? cellarStatus = null;
            if (request.Quantity == checkResponse.Data.Quantity)
            {
                cellarStatus = CellarStatus.UnSend;
            }
            //获取定制明细
            ResponseModel<List<CellarCustomizeDetail>, bool> res = GetCellarCustomizeDetails(checkResponse.Data, request, out CustomOrderDetail cOrderDetail);
            if (res.Code != Code.CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            WineCellar wineCellar = WineCellarRep.ReduceStore(request.CellarID, request.Quantity, cellarStatus);
            if (wineCellar == null)
            {
                result.Code = Code.CodeEnum.ProductNoStock;
                result.Message = "剩余库存不足，寄送失败";
                return result;
            }
            #endregion
            if (wineCellar.ExpireTime <= DateTime.Now)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前酒窖单已过期，无法寄送";
                return result;
            }
            if (wineCellar.RecycleTime <= DateTime.Now)
            {
                WineCellarRep.ReduceReStore(request.CellarID, request.Quantity, CellarStatus.Depositing);
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前已经过了回收时间无法寄送";
                return result;
            }
            var customOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(wineCellar.COrderID);
            //保存酒窖发货明细
            var resDetail = AddDeliveryDetail(request, wineCellar, userAddress, user, res.Data2,res.Data, customOrder,cOrderDetail);
            if (resDetail.Code != Code.CodeEnum.Success)
            {
                result.Code = resDetail.Code;
                result.Message = resDetail.Message;
                WineCellarRep.ReduceReStore(request.CellarID, request.Quantity, CellarStatus.Depositing);
                return result;
            }
            // 保存相关定制配置
            SaveDeliveryCustomize(res.Data, resDetail.Data, request, user);

            //添加销量统计任务
            SaveProductSaleTask(resDetail.Data, resDetail.Data2);

            #region 待发货提醒任务 -通知商户

            var shopMessageConfig = ShopMessageSendTaskBusiness.GetInstance.GetShopMessageConfig(mallID, wineCellar.ShopID);
            if (shopMessageConfig != null && shopMessageConfig.IsReturnRemind)
            {
                ShopMessageSendTaskBusiness.GetInstance.Add(new Entity.ShopMessage.ShopMessageSendTask
                {
                    MallID = mallID,
                    ShopID = wineCellar.ShopID,
                    RefID = wineCellar.ID,
                    MessageType = Entity.ShopMessage.MessageType.WaitSend
                });
            }

            #endregion

            #region 拼接结果集
            ResponseModel<CellarDeliveryModel> response = new ResponseModel<CellarDeliveryModel>();
            response.Data = new CellarDeliveryModel()
            {
                CellarStatus = wineCellar.CellarStatus,
                RemainQuantity = wineCellar.Quantity
            };
            #endregion

            return response;
        }

        /// <summary>
        /// 添加销量统计任务
        /// </summary>
        /// <param name="data"></param>
        /// <param name="customOrderSkus"></param>
        private void SaveProductSaleTask(CellarDeliveryDetail data, List<CustomOrderSku> customOrderSkus)
        {
            //foreach (var item in customOrderSkus)
            //{
            //    productSaleTaskRep.Insert(new ProductSaleTask(data.MallID, data.ShopID, item.ProductID, SaleType.Send, data.ID, item.PropertyValuIds, item.BarCode));
            //}
        }

        /// <summary>
        /// 保存发货定制配置
        /// </summary>
        /// <param name="data"></param>
        /// <param name="detail"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private void SaveDeliveryCustomize(List<CellarCustomizeDetail> data, CellarDeliveryDetail detail, CellarDeliveryRequest request, Mall.Entity.User user)
        {
            foreach (var item in data)
            {
                item.RID = detail.ID;
                item.Creator = user.NickName;
                item.CreatorID = user.ID;
                item.Updator = user.NickName;
                item.UpdatorID = user.ID;
            }
            CellarCustomizeDetailRep.InsertBatch(data);
            SaveImg(request.TitleImg, request.ContentImg, detail);
        }

        /// <summary>
        /// 保存相关图片
        /// </summary>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        /// <param name="shoppingCart"></param>
        private void SaveImg(string titleImg, string contentImg, CellarDeliveryDetail detail)
        {
            var title_photo = new CustomPhoto(detail.MallID, detail.ID, CustomPhotoType.Delivery_WishTitle, titleImg);
            var content_photo = new CustomPhoto(detail.MallID, detail.ID, CustomPhotoType.Delivery_WishContent, contentImg);
            CustomPhotoBusiness.GetInstance.InsertBatch(new List<CustomPhoto> {
            title_photo,
            content_photo
            });
        }


        /// <summary>
        /// 新增寄送发货明细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="wineCellar"></param>
        /// <param name="userAddress"></param>
        /// <param name="userID"></param>
        /// <param name="isSameCustomize">是否与订单相同配置</param>
        private Result<CellarDeliveryDetail, List<CustomOrderSku>> AddDeliveryDetail(CellarDeliveryRequest request, WineCellar wineCellar, UserAddress userAddress, User user, bool isSameCustomize, List<CellarCustomizeDetail> cellarCustomizeDetails, CustomOrder customOrder,  CustomOrderDetail cOrderDetail)
        {
            var result = new Result<CellarDeliveryDetail, List<CustomOrderSku>>();
            CellarDeliveryDetail detail = new CellarDeliveryDetail()
            {
                CellarID = wineCellar.ID,
                DeliveryNo = AutoIncrementedBusiness.GetInstance.GetDeliveryNo(wineCellar.MallID),
                MallID = wineCellar.MallID,
                ShopID = wineCellar.ShopID,
                COrderID = wineCellar.COrderID,
                COrderDetailID = wineCellar.COrderDetailID,
                Receiver = userAddress.UserName,
                ReceiverPhone = userAddress.Mobile,
                ProvinceID = userAddress.ProvinceID,
                Province = userAddress.Province,
                CityID = userAddress.CityID,
                City = userAddress.City,
                DistrictID = userAddress.DistrictID,
                District = userAddress.District,
                TownID = userAddress.TownID,
                Town = userAddress.Town,
                ReceiveAddress = userAddress.Address,
                ZipCode = userAddress.ZipCode,
                DeliveryStatus = CDeliveryStatus.ToBeDelivered,
                Quantity = request.Quantity,
                Status = Mallcoo.Lib.Enum.Status.Normal,
                ChangeCustomize = !isSameCustomize,
                CreatorID = user.ID,
                UpdatorID = user.ID,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                WorkShopType= customOrder.WorkShopType
            };
            detail.ProductPhoto = GetProdcutPhoto(wineCellar, request, cOrderDetail, cellarCustomizeDetails);

            ///需要判断数量是否足够
            var orderSkuList = WineCellarBusiness.GetInstance.GetUsableOrderSku(wineCellar.MallID, wineCellar.ID, wineCellar.COrderID, wineCellar.COrderDetailID, request.Quantity);
            if (orderSkuList.Count != request.Quantity)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "可寄送数量不足";
                return result;
            }
            detail.CustomOrderSkuList = new List<CustomOrderSkuDTO>();
            foreach (var item in orderSkuList)
            {
                detail.CustomOrderSkuList.Add(new CustomOrderSkuDTO
                {
                    CustomOrderSkuID = item.ID,
                    GridNum = item.GridNum,
                    ProductID = item.ProductID,
                    ProductSpecCode = item.ProductSpecCode,
                    PropertyValueIds = item.PropertyValuIds,
                    ShelfNum = item.ShelfNum,
                    WareHouseNum = item.WareHouseNum,
                    BarCode = item.BarCode
                });
            }
            //更新订单商品明细状态
            WineCellarBusiness.GetInstance.UpdateOrderSkuStatus(orderSkuList.Select(x => x.ID).ToList(), CustomOrderSkuStatus.OutToHouse, user.ID, user.NickName);
            CellarDeliveryDetailRep.Add(detail);
            result.Data = detail;
            result.Data2 = orderSkuList;
            return result;
        }

        /// <summary>
        /// 获取商品图片
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="request"></param>
        /// <param name="cOrderDetail"></param>
        /// <returns></returns>
        private string GetProdcutPhoto(WineCellar wineCellar, CellarDeliveryRequest request, CustomOrderDetail cOrderDetail, List<CellarCustomizeDetail> cellarCustomizeDetails)
        {
            var wineBody = cellarCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new CellarCustomizeDetail();
            string photoUrl = CustomPrePhotoBusiness.GetInstance.GetPhoto(wineCellar.MallID, request.WineLabelID, request.WineLabelBackID, wineBody.Property4);
            if (string.IsNullOrEmpty(photoUrl))
            {
                photoUrl = PhotoBusiness.GetInstance.GetDefaultPhoto(cOrderDetail.ProductID, PhotoType.ProductPhoto)?.Url ?? "";
            }
            return photoUrl;
        }


        /// <summary>
        /// 入参校验
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private ResponseModel<WineCellar> CheckRequest(CellarDeliveryRequest request, long mallID, long userID)
        {
            var response = new ResponseModel<WineCellar>();
            #region 基础入参校验
            if (request == null || request.COrderID <= 0 || request.CellarID <= 0 || request.Quantity <= 0 || request.AddrID <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = Code.CodeEnum.ParameterError.GetDesc();
                return response;
            }
            #endregion

            //获取对应酒窖信息
            WineCellar wineCellar = WineCellarRep.GetById(mallID, request.COrderID, userID, request.CellarID);
            if (wineCellar == null)
            {
                response.Code = Code.CodeEnum.SomeIsNull;
                response.Message = "未找到对应酒窖信息";
                return response;
            }

            if (wineCellar.CellarStatus != Enum.Custom.CellarStatus.Depositing)
            {
                response.Code = Code.CodeEnum.SomeIsNull;
                response.Message = "当前酒窖无法寄送";
                return response;
            }
            if (wineCellar.Quantity < request.Quantity)
            {
                response.Code = Code.CodeEnum.ProductNoStock;
                response.Message = "剩余库存不足，请重新选择寄送数量";
                return response;
            }

            if (wineCellar.ActType == ActTypeEnum.Normal && (request.WineLabelID <= 0 || request.WineLabelBackID <= 0))
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = Code.CodeEnum.ParameterError.GetDesc();
                return response;
            }
            if (wineCellar.ActType == ActTypeEnum.Normal && (string.IsNullOrWhiteSpace(request.WishContent) || string.IsNullOrWhiteSpace(request.WishTitle)))
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = Code.CodeEnum.ParameterError.GetDesc();
                return response;
            }
            if (wineCellar.ActType == ActTypeEnum.Normal && (string.IsNullOrWhiteSpace(request.WTFont) || string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WCFontSize)))
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = Code.CodeEnum.ParameterError.GetDesc();
                return response;
            }

            if (wineCellar.ActType == ActTypeEnum.Normal && (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg)))
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = Code.CodeEnum.ParameterError.GetDesc();
                return response;
            }

            //主题检查
            var checkTitleRes = CheckTitleConfig(mallID, request.TitleID, request.WineLabelID, request.WineLabelBackID);
            if (checkTitleRes.Code != Code.CodeEnum.Success)
            {
                response.Code = checkTitleRes.Code;
                response.Message = checkTitleRes.Message;
                return response;
            }

            response.Data = wineCellar;
            return response;
        }

        /// <summary>
        /// 校验主题上下架、酒标/徽标与主题的绑定关系
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="titleConfigID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <returns></returns>
        private ResponseModel CheckTitleConfig(long mid, long titleConfigID, long wineLabelID, long wineLabelBackID)
        {
            ResponseModel response = new ResponseModel();
            if (titleConfigID == 0)
            {
                //为兼容老数据，主题配置ID未传入的不做校验
                return response;
            }

            var titleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(titleConfigID);
            if (titleConfig == null)
            {
                response.Code = Code.CodeEnum.ConfigOrDataError;
                response.Message = "主题不存在或已经删除";
                return response;
            }

            var titleLabels = CustomTitleBusiness.GetInstance.GetTitleLableConfigs(mid, titleConfigID, null);

            if (wineLabelID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelID)) == false)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题未包括该徽标";
                return response;
            }
            if (wineLabelBackID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelBackID)) == false)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题未包括该酒标";
                return response;
            }

            return response;
        }


        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel<List<CellarCustomizeDetail>, bool> GetCellarCustomizeDetails(WineCellar wineCellar, CellarDeliveryRequest request, out CustomOrderDetail cOrderDetail)
        {
            var result = new ResponseModel<List<CellarCustomizeDetail>, bool>();
            result.Data = new List<CellarCustomizeDetail>();
            cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(wineCellar.COrderDetailID);
            var act = CustomBusiness.GetInstance.GetActivityByProductID(wineCellar.MallID, cOrderDetail.ProductID);
            List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(cOrderDetail.COrderID, cOrderDetail.ID);
            //直接保存最新的 之前是为了 兼容老数据
            result.Data2 = false;

            var configs = CustomBusiness.GetInstance.GetConfigByActID(act.ID);
            if (request.TitleID > 0)
            {
                configs = CustomOrderBusiness.GetInstance.GetCustomConfigsByTitleIds(wineCellar.MallID, new List<long> { request.TitleID });
            }
            List<CellarCustomizeDetail> productCustomizeDetails = GetProductCustomizeDetails(wineCellar, customizeList, request);
            var cellarCustomizeList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetail(wineCellar.MallID, wineCellar.ID);
            result.Data.AddRange(productCustomizeDetails);
            result.Data.Add(GetWineLabel(wineCellar, customizeList, cellarCustomizeList, request.WineLabelID, request.TitleID, request.TitleTemplateID, configs, CustomConfigType.WineLabel));
            result.Data.Add(GetWineLabel(wineCellar, customizeList, cellarCustomizeList, request.WineLabelBackID, request.TitleID, request.TitleTemplateID, configs, CustomConfigType.WineLabelBack));
            CellarCustomizeDetail wish = GetWish(wineCellar, customizeList, configs, request);
            result.Data.Add(wish);
            return result;
        }




        /// <summary>
        /// 获取寄语配置
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="configs"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private CellarCustomizeDetail GetWish(WineCellar wineCellar, List<OrderCustomizeDetail> customizeList, List<CustomConfig> configs, CellarDeliveryRequest request)
        {
            CellarCustomizeDetail model = new CellarCustomizeDetail();
            OrderCustomizeDetail costomize = null;
            if (wineCellar.ActType == ActTypeEnum.Creation)
            {
                costomize = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes && x.COrderDetailID == wineCellar.COrderDetailID);
            }
            else
            {
                costomize = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            }
            model.UpdatorID = 0;
            model.Updator = "";
            model.Creator = "";
            model.CreatorID = 0;
            model.CustomStatus = CustomStatus.UnCustom;
            model.Property1 = wineCellar.ActType == ActTypeEnum.Normal ? request.WishTitle : (costomize?.Property1 ?? "");
            model.Property2 = wineCellar.ActType == ActTypeEnum.Normal ? request.WishContent : (costomize?.Property2 ?? "");
            model.CellarID = wineCellar.ID;
            model.MallID = wineCellar.MallID;
            model.ShopID = wineCellar.ShopID;
            model.COrderID = wineCellar.COrderID;
            model.COrderDetailID = wineCellar.COrderDetailID;
            model.CustomConfigID = costomize.ID;

            model.PropertyValueID = costomize?.PropertyValueID ?? 0;
            model.ProductID = costomize?.ProductID ?? 0;
            model.Photo1 = costomize?.Photo1 ?? "";
            model.Photo2 = costomize?.Photo2 ?? "";
            model.TitleConfigID = request.TitleID;
            model.TitleTemplateID = request.TitleTemplateID;


            model.FontAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<FontAttribute>>(costomize?.FontAttr ?? new List<FontAttribute>());
            model.SizeAttr = costomize?.SizeAttr ?? null;
            if (costomize == null)
            {
                var config = configs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes && x.ID == request.WineWishID);
                model.PropertyValueID = config?.PropertyValueID ?? 0;
                model.ProductID = config?.ProductID ?? 0;
                model.Photo1 = config?.Photo1 ?? "";
                model.Photo2 = config?.Photo2 ?? "";


                model.FontAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<FontAttribute>>(config?.ColorAttr ?? new List<ColorAttribute>());
                model.SizeAttr = config?.SizeAttr ?? new List<SizeAttribute>();
            }
            var title = model.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            if (title == null)
            {
                model.FontAttr.Add(new FontAttribute()
                {
                    Type = ColorTypeEnum.MainTitle,
                    Typeface = request.WTFont
                }); ;
            }
            else
            {
                title.Typeface = request.WTFont;
            }
            var content = model.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            if (content == null)
            {
                model.FontAttr.Add(new FontAttribute()
                {
                    Type = ColorTypeEnum.Wishes,
                    Typeface = request.WCFont,
                    Size = request.WCFontSize,
                    TextAlign = request.WCTextAlign,
                    VerticalAlign = request.WCVerticalAlign
                }); ;
            }
            else
            {
                content.Typeface = request.WCFont;
                content.Size = request.WCFontSize;
                content.TextAlign = request.WCTextAlign;
                content.VerticalAlign = request.WCVerticalAlign;
            }
            model.Type = CustomConfigType.Wishes;
            if (wineCellar.ActType == ActTypeEnum.Creation)
            {
                var titleConfig = costomize.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
                title.Typeface = titleConfig?.Typeface ?? "";
                var contentConfig = costomize.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
                content.Typeface = contentConfig?.Typeface ?? "";
                content.Size = contentConfig?.Size ?? "";
            }
            return model;

        }

        /// <summary>
        /// 获取酒标以及背景配置
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="configs"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private CellarCustomizeDetail GetWineLabel(WineCellar wineCellar, List<OrderCustomizeDetail> customizeList, List<CellarCustomizeDetail> cellarCustomizeList, long wineLabelID, long titleConfigID, long titleTemplateID, List<CustomConfig> configs, CustomConfigType type)
        {
            CellarCustomizeDetail model = new CellarCustomizeDetail();
            CellarCustomizeDetail cellarCustomize = null;
            OrderCustomizeDetail costomize = null;
            if (wineCellar.ActType == ActTypeEnum.Creation)
            {
                costomize = customizeList.FirstOrDefault(x => x.Type == type && x.COrderDetailID == wineCellar.COrderDetailID);
            }
            else
            {
                cellarCustomize = cellarCustomizeList.FirstOrDefault(x => x.Type == type && x.CustomConfigID == wineLabelID);
                if (cellarCustomize == null)
                {
                    costomize = customizeList.FirstOrDefault(x => x.Type == type && x.CustomConfigID == wineLabelID);
                }
            }
            model.UpdatorID = 0;
            model.Updator = "";
            model.Creator = "";
            model.CreatorID = 0;
            model.CustomStatus = CustomStatus.UnCustom;
            model.CellarID = wineCellar.ID;
            model.MallID = wineCellar.MallID;
            model.ShopID = wineCellar.ShopID;
            model.COrderID = wineCellar.COrderID;
            model.COrderDetailID = wineCellar.COrderDetailID;
            model.Type = type;
            if (cellarCustomizeList.Count>0 && cellarCustomize != null)
            {
                model.CustomConfigID = cellarCustomize?.CustomConfigID ?? 0;
                model.ProductID = cellarCustomize?.ProductID ?? 0;
                model.PropertyValueID = cellarCustomize?.PropertyValueID ?? 0;
                model.Property1 = cellarCustomize?.Property1 ?? "";
                model.Property2 = cellarCustomize?.Property2 ?? "";
                model.Photo1 = cellarCustomize?.Photo1 ?? "";
            }
            else if (costomize != null) {
                model.CustomConfigID = costomize?.CustomConfigID ?? 0;
                model.ProductID = costomize?.ProductID ?? 0;
                model.PropertyValueID = costomize?.PropertyValueID ?? 0;
                model.Property1 = costomize?.Property1 ?? "";
                model.Property2 = costomize?.Property2 ?? "";
                model.Photo1 = costomize?.Photo1 ?? "";
            }
            model.TitleConfigID = titleConfigID;
            model.TitleTemplateID = titleTemplateID;
            if (costomize == null && cellarCustomize==null)
            {
                CustomConfig config = configs.FirstOrDefault(x => x.Type == type && wineLabelID == x.ID);
                model.CustomConfigID = config?.ID ?? 0;
                model.ProductID = config?.ProductID ?? 0;
                model.PropertyValueID = config?.PropertyValueID ?? 0;
                model.Property1 = config?.Property1 ?? "";
                model.Property2 = config?.Property2 ?? "";
                model.Photo1 = config?.Photo1 ?? "";
            }
            return model;
        }

        /// <summary>
        /// 获取酒体风味配置
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="customizeList"></param>
        /// <returns></returns>
        private List<CellarCustomizeDetail> GetProductCustomizeDetails(WineCellar wineCellar, List<OrderCustomizeDetail> customizeList, CellarDeliveryRequest request)
        {
            var list = new List<CellarCustomizeDetail>();
            var typeList = new List<CustomConfigType>() {
            CustomConfigType.WineBody,
            CustomConfigType.Relish
            };
            //创世版无酒体风味配置
            if (wineCellar.ActType == ActTypeEnum.Creation)
            {

                typeList = new List<CustomConfigType>() {
                 CustomConfigType.WineBody,
             };
            }

            foreach (var type in typeList)
            {
                var model = new CellarCustomizeDetail();
                var orderWineBody = customizeList.FirstOrDefault(x => x.Type == type);
                model.UpdatorID = 0;
                model.Updator = "";
                model.Creator = "";
                model.CreatorID = 0;
                model.CustomStatus = CustomStatus.UnCustom;
                model.ProductID = orderWineBody.ProductID;
                model.PropertyValueID = orderWineBody.PropertyValueID;
                model.Property1 = orderWineBody.Property1;
                model.Property2 = orderWineBody.Property2;
                model.Property3 = orderWineBody.Property3;
                model.Property4 = orderWineBody.Property4;
                model.Photo1 = orderWineBody.Photo1;
                model.CellarID = wineCellar.ID;
                model.MallID = wineCellar.MallID;
                model.ShopID = wineCellar.ShopID;
                model.COrderID = wineCellar.COrderID;
                model.COrderDetailID = wineCellar.COrderDetailID;
                model.CustomConfigID = orderWineBody.CustomConfigID;
                model.Type = type;
                model.TitleConfigID = request.TitleID;
                model.TitleTemplateID = request.TitleTemplateID;
                list.Add(model);
            }
            return list;
        }
    }
}
