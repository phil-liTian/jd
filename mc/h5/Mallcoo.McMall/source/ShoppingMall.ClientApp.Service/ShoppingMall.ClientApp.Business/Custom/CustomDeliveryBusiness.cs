using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using Mall.Entity;
using ShoppingMall.Enum.Custom;
using MongoDB.Driver;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;
using ShoppingMall.Entity;
using Repository.IEntity;

namespace ShoppingMall.ClientApp.Business.Custom
{
    public class CustomDeliveryBusiness
    {
        #region GetInstance

        private static Lazy<CustomDeliveryBusiness> _instance = new Lazy<CustomDeliveryBusiness>(() => new CustomDeliveryBusiness());
        public static CustomDeliveryBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CustomDeliveryBusiness() { }


        #endregion

        #region 仓储

        /// <summary>
        /// 出库单
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// redis 仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 酒窖-  仓储
        /// </summary>

        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制活动配置 仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        /// <summary>
        /// 用户收货地址配置表 仓储
        /// </summary>
        UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();

        DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();

        #endregion



        /// <summary>
        /// 出库单取消
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public ResponseModel DeliveryCancel(CellarDeliveryCancelRequest request, User user)
        {
            var res = new ResponseModel();
            long uid = user.ID;
            var locked = OrderRep_Redis.LockeTake(uid, "DeliveryCancel");
            if (!locked)
            {
                res.Code = Code.CodeEnum.RepeatSubmit;
                res.Message = "正在处理中，请勿重复提交";
                return res;
            }
            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.DeliveryID && request.CellarID == x.CellarID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (cellarDelivery == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到出库记录";
                OrderRep_Redis.LockRelease(uid, "DeliveryCancel");
                return res;
            }
            if (cellarDelivery.DeliveryStatus != CDeliveryStatus.ToBeDelivered)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "当前出库单正在处理中，不可取消";
                OrderRep_Redis.LockRelease(uid, "DeliveryCancel");
                return res;
            }
            var cellar = wineCellarRep.Get(x => x.UID == uid && x.ID == request.CellarID);
            if (cellar == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "参数错误，未查询到酒窖单信息";
                OrderRep_Redis.LockRelease(uid, "DeliveryCancel");
                return res;
            }

            var entity = cellarDeliveryDetailRep.FindOneAndUpdate(x => x.ID == cellarDelivery.ID && x.DeliveryStatus == CDeliveryStatus.ToBeDelivered, x => x.Set(t => t.Status, Status.Deleted)
               .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid).Set(t => t.Updator, user.NickName));
            if (entity == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "更新失败，寄送状态已变更，请刷新后重试";
                OrderRep_Redis.LockRelease(uid, "DeliveryCancel");
                return res;
            }

            wineCellarRep.UpdateOne(x => x.ID == cellarDelivery.CellarID, x => x.Inc(t => t.Quantity, cellarDelivery.Quantity).Set(t => t.CellarStatus, CellarStatus.Depositing)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid).Set(t => t.Updator, user.NickName));


            var orderSkuIds = cellarDelivery.CustomOrderSkuList.Select(x => x.CustomOrderSkuID).ToList();
            customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.OrderSkuStatus, CustomOrderSkuStatus.Completed)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid).Set(t => t.Updator, user.NickName));

            OrderRep_Redis.LockRelease(uid, "DeliveryCancel");
            return res;
        }


        /// <summary>
        /// 获取定制配置
        /// </summary>
        /// <param name="rids"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CellarCustomizeDetail> GetCustomizeList(List<long> rids, CustomizeDetailTypeEnum type)
        {
            return cellarCustomizeDetailRep.GetList(x => rids.Contains(x.RID) && x.DetailType == type && x.Status == Status.Normal);
        }


        /// <summary>
        /// 获取定制配置
        /// </summary>
        /// <param name="rids"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CellarCustomizeDetail> GetCustomizeList(long rid, CustomizeDetailTypeEnum type)
        {
            return cellarCustomizeDetailRep.GetList(x => x.RID == rid && x.DetailType == type && x.Status == Status.Normal);
        }

        #region 更新定制信息

        /// <summary>
        /// 更新寄送单定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public ResponseModel UpdateCustomize(UpdateCustomizForDeliveryRequest request, User user)
        {
            var res = new ResponseModel();
            long uid = user.ID;
            var locked = OrderRep_Redis.LockeTake_UpdateCustomizeInfo(uid);
            if (!locked)
            {
                return ResponseModel.Error(Code.CodeEnum.RepeatSubmit, "正在处理中，请勿重复提交");
            }
            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.DeliveryID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (cellarDelivery == null)
            {
                OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误，未查询到寄送记录");
            }
            if (cellarDelivery.DeliveryStatus != CDeliveryStatus.ToBeDelivered)
            {
                OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
                return ResponseModel.Error(Code.CodeEnum.Error, "当前寄送状态已变更，不可调整定制配置");
            }
            CustomOrder cOrder = customOrderRep.GetById(request.MallID, cellarDelivery.COrderID);
            if (cOrder == null || cOrder.ActType == ActTypeEnum.Creation)
            {
                OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
                return ResponseModel.Error(Code.CodeEnum.Error, "该寄送不可修改定制信息");
            }
            List<CellarCustomizeDetail> cellarCustomizeDetails = GetCustomizeList(cellarDelivery.ID, CustomizeDetailTypeEnum.CellarDelivery);
            List<long> configIds = new List<long>() { request.WineLabelID, request.WineLabelBackID };
            List<CustomConfig> configList = customConfigRep.GetListByIds(request.MallID, configIds);
            //CustomOrderDetail cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(cellarDelivery.COrderDetailID);
            //if (cOrderDetail == null || cellarCustomizeDetails.Count == 0 || configIds.Count != configList.Count
            //   || configList.Count(x => x.Type != CustomConfigType.WineLabel && x.Type != CustomConfigType.WineLabelBack) > 0)
            //{
            //    OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
            //    return ResponseModel.Error(Code.CodeEnum.Error, "未找到对应定制信息");
            //}

            //保存定制配置
            var saveRes = SaveCustomizeInfoUpdate(request, cOrder, cellarCustomizeDetails, configList, cellarDelivery, uid, user.NickName);
            if (saveRes.Code != Code.CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
                return saveRes;
            }

            OrderRep_Redis.LockRelease_UpdateCustomizeInfo(uid);
            return res;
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
            if (titleConfig.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题已下架";
                return response;
            }

            var titleLabels = CustomTitleBusiness.GetInstance.GetTitleLableConfigs(mid, titleConfigID);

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
        /// 更新定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="cellarCustomizeDetails"></param>
        /// <param name="configList"></param>
        /// <param name="uid"></param>
        /// <param name="nickName"></param>
        private ResponseModel SaveCustomizeInfoUpdate(UpdateCustomizForDeliveryRequest request, CustomOrder cOrder, List<CellarCustomizeDetail> cellarCustomizeDetails, List<CustomConfig> configList, CellarDeliveryDetail cellarDelivery, long uid, string nickName)
        {
            CellarCustomizeDetail logoCustomize = cellarCustomizeDetails.First(x => x.Type == CustomConfigType.WineLabel);
            if (request.WineLabelID != logoCustomize.CustomConfigID && configList.First(x => x.ID == request.WineLabelID)==null)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误：未查询到酒标信息");
            }
            CellarCustomizeDetail bgCustomize = cellarCustomizeDetails.First(x => x.Type == CustomConfigType.WineLabelBack);
            if (request.WineLabelID != bgCustomize.CustomConfigID && configList.First(x => x.ID == request.WineLabelBackID) == null)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误：未查询到酒标信息");
            }
            //修改私定人姓名 和 寄语
            CellarCustomizeDetail wishesCustomize = cellarCustomizeDetails.First(x => x.Type == CustomConfigType.Wishes);
            if (request.TitleConfigID > 0 && (request.WineLabelID != logoCustomize.CustomConfigID || bgCustomize.CustomConfigID != request.WineLabelBackID))
            {
                var checkTitleRes = CheckTitleConfig(request.MallID, request.TitleConfigID, request.WineLabelID, request.WineLabelBackID);
                if (checkTitleRes.Code != Code.CodeEnum.Success)
                {
                    return checkTitleRes;
                }
            }
            //修改酒标（Logo、背景）
            SaveWineImg(request, logoCustomize, bgCustomize, configList, uid, nickName);
            //修改文字（私定人姓名、寄语）
            SaveWishText(request, cOrder, wishesCustomize, cellarDelivery, uid, nickName);

            //更新主题和模板ID
            cellarCustomizeDetailRep.UpdateMany(x => x.RID == cellarDelivery.ID && x.DetailType == CustomizeDetailTypeEnum.CellarDelivery && x.Status == Status.Normal,
                u => u.Set(x => x.TitleConfigID, request.TitleConfigID).Set(x => x.TitleTemplateID, request.TitleTemplateID));

            return ResponseModel.Success("");
        }

        /// <summary>
        /// 更新寄语信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="cellarCustomizeDetails"></param>
        /// <param name="uid"></param>
        /// <param name="nickName"></param>
        private void SaveWishText(UpdateCustomizForDeliveryRequest request, CustomOrder cOrder, CellarCustomizeDetail wishesCustomize, CellarDeliveryDetail cellarDelivery, long uid, string nickName)
        {
            //修改私定人姓名 和 寄语
            wishesCustomize.Property1 = request.WishTitle;
            wishesCustomize.Property2 = request.WishContent;

            //修改字体、字体大小
            UpdateFont(request, wishesCustomize);

            //修改合成图
            UpdateImg(request, cOrder, wishesCustomize, cellarDelivery);

            //同步修改数据库
            cellarCustomizeDetailRep.UpdatePropertyAndFont(wishesCustomize, uid, nickName);
        }

        /// <summary>
        /// 更新3d合成图
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="wishesCustomize"></param>
        private void UpdateImg(UpdateCustomizForDeliveryRequest request, CustomOrder cOrder, CellarCustomizeDetail wishesCustomize, CellarDeliveryDetail cellarDelivery)
        {
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                wishesCustomize.Photo1 = request.TitleImg;
                wishesCustomize.Photo2 = request.ContentImg;
            }
            else
            {
                List<CustomPhoto> photos = customPhotoRep.GetListByDeliveryDetailAndWish(cellarDelivery.ID);
                CustomPhoto titlePhoto = photos.First(x => x.Type == CustomPhotoType.Delivery_WishTitle);
                customPhotoRep.UpdateByID(titlePhoto.ID, request.TitleImg);

                CustomPhoto contentPhoto = photos.First(x => x.Type == CustomPhotoType.Delivery_WishContent);
                customPhotoRep.UpdateByID(contentPhoto.ID, request.ContentImg);
            }
        }

        /// <summary>
        /// 更新字体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="wishesCustomize"></param>
        private void UpdateFont(UpdateCustomizForDeliveryRequest request, CellarCustomizeDetail wishesCustomize)
        {
            if (wishesCustomize.FontAttr == null || wishesCustomize.FontAttr.Count == 0)
            {
                return;
            }

            //修改标题字体
            FontAttribute titleFont = wishesCustomize.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            if (titleFont != null)
            {
                titleFont.Typeface = request.WTFont;
            }
            //修改寄语字体和大小
            FontAttribute wishesFont = wishesCustomize.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            if (wishesFont != null)
            {
                wishesFont.Typeface = request.WCFont;
                wishesFont.Size = request.WCFontSize;
                wishesFont.TextAlign = request.WCTextAlign;
                wishesFont.VerticalAlign = request.WCVerticalAlign;
            }
        }

        /// <summary>
        /// 保存酒标信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cellarCustomizeDetails"></param>
        /// <param name="configList"></param>
        /// <param name="uid"></param>
        /// <param name="nickName"></param>
        private void SaveWineImg(UpdateCustomizForDeliveryRequest request, CellarCustomizeDetail logoCustomize, CellarCustomizeDetail bgCustomize, List<CustomConfig> configList, long uid, string nickName)
        {

            //修改logo
            if (logoCustomize.CustomConfigID != request.WineLabelID)
            {
                CustomConfig logoConfig = configList.First(x => x.ID == request.WineLabelID);
                //处理定制信息变更
                HandleProperty(logoCustomize, logoConfig, uid, nickName);
            }

            //修改背景
            if (bgCustomize.CustomConfigID != request.WineLabelBackID)
            {
                CustomConfig bgConfig = configList.First(x => x.ID == request.WineLabelBackID);
                //处理定制信息变更
                HandleProperty(bgCustomize, bgConfig, uid, nickName);
            }
            var wineBody = configList.FirstOrDefault(x=>x.Type == CustomConfigType.WineBody) ?? new CustomConfig();
            string prePhoto = CustomPrePhotoBusiness.GetInstance.GetPhoto(request.MallID, request.WineLabelID, request.WineLabelBackID,wineBody.Property4);
            cellarDeliveryDetailRep.UpdateOne(x => x.ID == request.DeliveryID, x => x.Set(t => t.ProductPhoto, prePhoto));

        }


        /// <summary>
        /// 处理定制信息变更
        /// </summary>
        /// <param name="customize"></param>
        /// <param name="config"></param>
        /// <param name="uid"></param>
        /// <param name="nickName"></param>
        private void HandleProperty(CellarCustomizeDetail customize, CustomConfig config, long uid, string nickName)
        {
            customize.Property1 = config.Property1;
            customize.Property2 = config.Property2;
            customize.Property3 = config.Property3;
            customize.Photo1 = config.Photo1;
            customize.Photo2 = config.Photo2;
            customize.CustomConfigID = config.ID;

            //同步修改数据库
            cellarCustomizeDetailRep.UpdatePropertyInfo(customize, uid, nickName);
        }

        #endregion

        #region 获取预览信息

        /// <summary>
        /// 获取定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public ResponseModel<GetDeliveryPreDataModel> GetDeliveryPreData(GetDeliveryPreDataRequest request, long uid)
        {
            var res = new ResponseModel<GetDeliveryPreDataModel>();
            var data = new GetDeliveryPreDataModel();
            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.DeliveryID && x.Status == Status.Normal);
            if (cellarDelivery == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到相关记录";
                return res;
            }
            var cellar = WineCellarBusiness.GetInstance.getByID(cellarDelivery.CellarID, request.MallID, uid);
            if (cellar == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到相关记录";
                return res;
            }

            var cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(cellar.COrderDetailID);
            var act = CustomBusiness.GetInstance.getDefaultActivity(cellar.MallID, ActTypeEnum.Normal, cOrderDetail.ProductID);
            var customizeDetails = cellarCustomizeDetailRep.GetList(x => x.MallID == cellar.MallID && x.CellarID == cellar.ID
            && x.RID == cellarDelivery.ID && x.DetailType == CustomizeDetailTypeEnum.CellarDelivery);
            data = GetPreData(cellar, customizeDetails, cOrderDetail);
            var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(cellar.MallID, cellarDelivery.ID, new List<CustomPhotoType> {
                    CustomPhotoType.Delivery_WishTitle,
                    CustomPhotoType.Delivery_WishContent
                    });
            data.TitleImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Delivery_WishTitle)?.Url ?? "";
            data.ContentImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Delivery_WishContent)?.Url ?? "";

            data.Tips = act.Tips;
            data.WTFont = data.Wishes?.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Font ?? "";
            var wish = data.Wishes?.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            data.WCFont = wish?.Font ?? "";
            data.WCFontSize = wish?.Size ?? "";
            data.WCTextAlign = wish?.TextAlign??"";
            data.WCVerticalAlign = wish?.VerticalAlign??"";
            data.ActID = act.ID;
            data.ProductID = act.ProductID;
            data.ShopID = act.ShopID;
            res.Data = data;
            return res;
        }

        private GetDeliveryPreDataModel GetPreData(WineCellar cellar, List<CellarCustomizeDetail> customizeList, CustomOrderDetail cOrderDetail)
        {
            var data = new GetDeliveryPreDataModel();
            var wineLabel = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            var wineLabelBack = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            var wish = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            data.WineLabel = GetWineLabel(wineLabel);
            data.WinLabelBack = GetWineLabel(wineLabelBack);
            data.Wishes = GetWishs(wish);
            data.WineBody = GetWineBody(customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody), cOrderDetail);
            data.Relish = GetRelish(customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Relish), cOrderDetail);

            //主题相关信息
            var customTitleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(wineLabel.TitleConfigID) ?? new CustomTitleConfig();
            data.CustomTitleConfigBody = new CustomConfigTitleModel()
            {
                ID = wineLabel.TitleConfigID,
                Name = customTitleConfig.Name,
                IsValid = customTitleConfig?.ConfigStatus == CustomTitleConfigStatus.OnLine && customTitleConfig?.Status == Status.Normal
            };
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(wineLabel.TitleTemplateID, wineLabel.MallID) ?? new CustomTitleTemplate();
            data.CustomTitleTemplateBody = new CustomTitleTemplateModel()
            {
                ID = wineLabel.TitleTemplateID,
                Name = template.Name,
                IsValid = template.Status == Status.Normal
            };
            data.BottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == data.WineBody.PropertyValueID)?.Property4 ?? BottleType.liquor.ToString();
            return data;
        }

        private RelishSModel GetRelish(CellarCustomizeDetail relish, CustomOrderDetail cOrderDetail)
        {
            RelishSModel relishSModel = new RelishSModel();
            relishSModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[1];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[1], out long propertyValueID);
            relishSModel.PropertyValueID = propertyValueID;
            relishSModel.Flavor = relish.Property1;
            relishSModel.Desc = relish.Property2;
            relishSModel.Photo = relish.Photo1;
            return relishSModel;
        }

        private WineBodyModel GetWineBody(CellarCustomizeDetail wineBody, CustomOrderDetail cOrderDetail)
        {
            WineBodyModel wineBodySModel = new WineBodyModel();
            wineBodySModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[0];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[0], out long propertyValueID);
            wineBodySModel.PropertyValueID = propertyValueID;
            wineBodySModel.Desc = wineBody.Property1;
            wineBodySModel.Year = wineBody.Property2;
            wineBodySModel.Photo = wineBody.Photo1;
            return wineBodySModel;
        }

        private WishesSModel GetWishs(CellarCustomizeDetail wish)
        {
            var model = new WishesSModel()
            {
                ID = wish.CustomConfigID,
                MainTitleExample = wish.Property1,
                SubTitleExample = wish.Property2,
                FrontEffectPhoto = wish.Photo1,
                BackEffectPhoto = wish.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wish.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wish.FontAttr)
            };
            GetFont(wish, model, ColorTypeEnum.MainTitle);
            GetFont(wish, model, ColorTypeEnum.Wishes);
            return model;
        }

        private void GetFont(CellarCustomizeDetail wish, WishesSModel model, ColorTypeEnum mainTitle)
        {
            var wt = model.ColorAttr.FirstOrDefault(x => x.Type == mainTitle);
            var _wt = wish.FontAttr.FirstOrDefault(x => x.Type == mainTitle);
            wt.Size = _wt.Size;
            wt.Font = _wt.Typeface;
        }

        private WineLabelAndBackSModel GetWineLabel(CellarCustomizeDetail wineLabel)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = wineLabel.CustomConfigID;
            _item.Code = wineLabel.Property1;
            _item.Name = wineLabel.Property2;
            _item.Photo = wineLabel.Photo1;
            return _item;
        }

        #endregion


        /// <summary>
        /// 修改物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="nickName"></param>
        /// <returns></returns>
        public ResponseModel UpdateReceiveAddress(UpdateDeliveryAddressRequest request, long uid, string userName)
        {
            var res = new ResponseModel();
            var locked = OrderRep_Redis.LockeTake_UpdateReceiveAddress(uid);
            if (!locked)
            {
                res.Code = Code.CodeEnum.RepeatSubmit;
                res.Message = "正在处理中，请勿重复提交";
                return res;
            }

            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.DeliveryID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (cellarDelivery == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到出库记录";
                OrderRep_Redis.LockRelease_UpdateReceiveAddress(uid);
                return res;
            }
            UserAddress userAddress = userAddressRep.GetByUidAndId(uid, request.UserAddressID);
            if (userAddress == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "未找到对应的收货地址配置";
                OrderRep_Redis.LockRelease_UpdateReceiveAddress(uid);
                return res;
            }
            bool hasNotFail = deliveryTaskRep.ExistsNotFailByOrderAndMail(cellarDelivery.ID, 2);
            if (hasNotFail)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "订单已创建快递，不支持修改";
                OrderRep_Redis.LockRelease_UpdateReceiveAddress(uid);
                return res;
            }
            cellarDeliveryDetailRep.UpdateAddress(request.DeliveryID, request.MallID, userAddress.UserName, userAddress.Mobile, userAddress.ProvinceID, userAddress.Province, userAddress.CityID, userAddress.City
                , userAddress.DistrictID, userAddress.District, userAddress.TownID, userAddress.Town, userAddress.Address, uid, userName);
            OrderRep_Redis.LockRelease_UpdateReceiveAddress(uid);
            return res;
        }

    }
}
