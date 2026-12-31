using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.UpdateCustom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 定制信息修改Business
    /// </summary>
    public class CustomUpdateBusiness
    {
        #region GetInstance
        private static Lazy<CustomUpdateBusiness> lazy = new Lazy<CustomUpdateBusiness>(() => { return new CustomUpdateBusiness(); });
        private CustomUpdateBusiness() { }
        public static CustomUpdateBusiness GetInstance => lazy.Value;
        #endregion

        #region 初始化
        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 定制单定制明细
        /// </summary>
        private OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 定制活动配置 仓储
        /// </summary>
        private CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 定制3d相关图片
        /// </summary>
        private CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        private DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();

        /// <summary>
        /// 用户收货地址配置表 仓储
        /// </summary>
        private UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();


        /// <summary>
        /// redis 仓储
        /// </summary>
        private OrderRepository_Redis orderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();
        #endregion




        /// <summary>
        /// 支持修改物流地址的定制单状态集合
        /// </summary>
        private readonly List<COrderStatus> canUpdateAddressOsList = new List<COrderStatus>() { COrderStatus.UnPay, COrderStatus.UnCustom, COrderStatus.PickUp, COrderStatus.Customing, COrderStatus.UnSend };
        /// <summary>
        /// 支持修改定制信息的定制状态集合
        /// </summary>
        private readonly List<OrderPostStatusEnum> canUpdateCustomList = new List<OrderPostStatusEnum>() { OrderPostStatusEnum.MakeTag };
        /// <summary>
        /// 不支持修改定制信息的定制单状态集合
        /// </summary>
        private readonly List<COrderStatus> canUpdateCsList = new List<COrderStatus>() { COrderStatus.UnCustom };

        #region 修改订单物流信息
        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public ResponseModel UpdateReceiveAddress(UpdateReceiveAddressRequest request, long userID, string userName)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0 || request.UserAddressID <= 0)
            {
                return new ResponseModel() { Code = CodeEnum.ParameterError, Message = "参数错误" };
            }
            //获取对应定制单信息，做数据验证
            CustomOrder cOrder = customOrderRep.GetById(request.MallID, userID, request.COrderID);
            if (cOrder == null)
            {
                return new ResponseModel() { Code = CodeEnum.ParameterError, Message = "未找到对应定制单信息" };
            }
            UserAddress userAddress = userAddressRep.GetByUidAndId(userID, request.UserAddressID);
            if (userAddress == null)
            {
                return new ResponseModel() { Code = CodeEnum.ParameterError, Message = "未找到对应的收货地址配置" };
            }
            //是否可修改物流收货地址
            if (!CanUpdateAddress(cOrder))
            {
                if (cOrder.COrderStatus == COrderStatus.UserClose || cOrder.COrderStatus == COrderStatus.SystemClose)
                {
                    return new ResponseModel() { Code = CodeEnum.ConfigOrDataError, Message = "订单已取消，不支持修改" };
                }
                else
                {
                    return new ResponseModel() { Code = CodeEnum.ConfigOrDataError, Message = "订单已创建快递，不支持修改" };
                }
            }

            //加锁
            bool locked = orderRep_Redis.LockeTake_UpdateReceiveAddress(userID);
            if (!locked)
            {
                return new ResponseModel() { Code = CodeEnum.RepeatSubmit, Message = "正在处理中，请勿重复提交数据" };
            }

            //更新CustomOrder上的收货地址相关信息
            customOrderRep.UpdateAddress(request.COrderID, request.MallID, userAddress.UserName, userAddress.Mobile, userAddress.ProvinceID, userAddress.Province, userAddress.CityID, userAddress.City
                , userAddress.DistrictID, userAddress.District, userAddress.TownID, userAddress.Town, userAddress.Address, userID, userName);

            //修改对应Order表上的物流信息
            OrderBusiness.GetInstance.UpdateAddress(cOrder.OrderID, userAddress.UserName, userAddress.Mobile, userAddress.ProvinceID, userAddress.Province, userAddress.CityID, userAddress.City
                , userAddress.DistrictID, userAddress.District, userAddress.TownID, userAddress.Town, userAddress.Address, userID, userName);

            orderRep_Redis.LockRelease_UpdateReceiveAddress(userID);
            return new ResponseModel();
        }

        // <summary>
        /// 是否可修改物流地址
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        public bool CanUpdateAddress(CustomOrder cOrder)
        {
            if (cOrder.OrderType == CustomOrderType.SellorBuy)
            {
                return false;
            }
            //不是邮寄单、且不在指定状态的，肯定不能修改
            if (cOrder.DeliverType != CDeliverTypeEnum.Logistics || !canUpdateAddressOsList.Contains(cOrder.COrderStatus))
            {
                return false;
            }
            //批量定制单不可修改物流地址
            if (!string.IsNullOrWhiteSpace(cOrder.BCOrderNo) || cOrder.BCOrderID > 0)
            {
                return false;
            }
            //DeliveryTask表中有数据，且OrderType是邮寄单，且未失败，则不能修改
            bool hasNotFail = deliveryTaskRep.ExistsNotFailByOrderAndMail(cOrder.ID, 1);
            if (hasNotFail)
            {
                return false;
            }

            return true;
        }
        #endregion

        #region 获取指定订单的定制信息
        /// <summary>
        /// 获取指定订单的定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel<GetCustomizeInfoModel> GetCustomizeInfo(GetCustomizeInfoRequest request, long userID, GetArgumentsModel redis_model)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0 || request.COrderDetailID <= 0)
            {
                return new ResponseModel<GetCustomizeInfoModel>() { Code = CodeEnum.ParameterError, Message = "参数错误" };
            }

            CustomOrder cOrder = customOrderRep.GetById(request.MallID, userID, request.COrderID);
            CustomOrderDetail cOrderDetail = customOrderDetailRep.GetDetailById(request.MallID, request.COrderID, request.COrderDetailID);
            if (cOrder == null || cOrderDetail == null)
            {
                return new ResponseModel<GetCustomizeInfoModel>() { Code = CodeEnum.ParameterError, Message = "未找到对应定制单信息" };
            }

            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderId(request.COrderID, request.COrderDetailID);

            var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID);
            if (act == null)
            {
                return new ResponseModel<GetCustomizeInfoModel>() { Code = CodeEnum.ParameterError, Message = "当前无上线定制活动" };
            }

            #region 拼接结果集
            GetCustomizeInfoModel model = new GetCustomizeInfoModel();
            model.ActID = act.ID;
            //酒体
            model.WineBody = GetWineBodyModel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody), cOrderDetail);
            //风味
            model.Relish = GetRelishModel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.Relish), cOrderDetail);
            if (redis_model != null && !string.IsNullOrWhiteSpace(request.UniqueCode))
            {
                bool changeLabel = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel).CustomConfigID != redis_model.WineLabelId;
                bool changeLabelBack = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack).CustomConfigID != redis_model.WineLabelBackId;
                if (changeLabel)
                {
                    var comfig = customConfigRep.Get(x => x.ID == redis_model.WineLabelId);
                    if (comfig == null)
                    {
                        return ResponseModel<GetCustomizeInfoModel>.Error(CodeEnum.ParameterError, "参数错误:徽标传值有误");
                    }
                    model.WineLabel = CustomBusiness.GetInstance.GetWineLabel(comfig);
                }
                else {
                    model.WineLabel = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
                }
                if (changeLabelBack)
                {
                    var comfig = customConfigRep.Get(x => x.ID == redis_model.WineLabelBackId);
                    if (comfig == null)
                    {
                        return ResponseModel<GetCustomizeInfoModel>.Error(CodeEnum.ParameterError, "参数错误:酒标传值有误");
                    }
                    model.WinLabelBack = CustomBusiness.GetInstance.GetWineLabel(comfig);
                }
                else {
                    model.WinLabelBack = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
                }
            }
            else
            {
                //酒标
                model.WineLabel = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
                model.WinLabelBack = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
            }
            //寄语
            var wish = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            model.Wishes = GetWishs(wish);
            //前端显示酒标背景文案
            model.WineLabel.Name = model.WinLabelBack.Name;
            model.ProductID = act.ProductID;
            model.ShopID = act.ShopID;
            model.Tips = act.Tips;
            //字体和字体大小
            HandleFont(model, wish);
            //处理 3D 预览图
            Handl3DImg(request.COrderDetailID, cOrder.ActType, model);
            #endregion
            model.CustomTitleConfigBody = new CustomConfigTitleModel();
            model.CustomTitleTemplateBody = new CustomTitleTemplateModel();

            #region 获取主题相关信息
            var winelabel = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            if (redis_model?.TitleID > 0)
            {
                winelabel.TitleConfigID = redis_model.TitleID;
                winelabel.TitleTemplateID = redis_model.TitleTemplateID;
            }
            var customTitleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(winelabel.TitleConfigID) ?? new CustomTitleConfig();
            model.CustomTitleConfigBody = new CustomConfigTitleModel()
            {
                ID = winelabel.TitleConfigID,
                Name = customTitleConfig.Name,
                IsValid = customTitleConfig?.ConfigStatus == CustomTitleConfigStatus.OnLine && customTitleConfig?.Status == Status.Normal
            };
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(winelabel.TitleTemplateID, winelabel.MallID) ?? new CustomTitleTemplate();
            model.CustomTitleTemplateBody = new CustomTitleTemplateModel()
            {
                ID = winelabel.TitleTemplateID,
                Name = template.Name,
                IsValid = template.Status == Status.Normal
            };
            #endregion
            model.BottleType = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == model.WineBody.PropertyValueID)?.Property4 ?? BottleType.liquor.ToString();
            return new ResponseModel<GetCustomizeInfoModel>() { Data = model };
        }

        /// <summary>
        /// 处理字体
        /// </summary>
        /// <param name="model"></param>
        private static void HandleFont(GetCustomizeInfoModel model, OrderCustomizeDetail wish)
        {
            var _wish = wish.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            model.WTFont = wish.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Typeface ?? "";
            model.WCFont = _wish?.Typeface ?? "";
            model.WCFontSize = _wish?.Size ?? "";
            model.WCTextAlign = _wish?.TextAlign ?? "";
            model.WCVerticalAlign = _wish?.VerticalAlign ?? "";
        }

        /// <summary>
        /// 处理3D预览图
        /// </summary>
        /// <param name="cOrderDetailID"></param>
        /// <param name="actType"></param>
        /// <param name="model"></param>
        private void Handl3DImg(long cOrderDetailID, ActTypeEnum actType, GetCustomizeInfoModel model)
        {
            if (actType == ActTypeEnum.Creation)
            {
                Get3DImg(model);
            }
            else
            {
                Get3DImg(model, cOrderDetailID);
            }
        }

        /// <summary>
        /// 获取风味Model
        /// </summary>
        /// <param name="item"></param>
        /// <param name="cOrderDetail"></param>
        /// <returns></returns>
        private RelishSModel GetRelishModel(OrderCustomizeDetail item, CustomOrderDetail cOrderDetail)
        {
            return new RelishSModel()
            {
                PropertyValueID = item.PropertyValueID,
                PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[1],
                Flavor = item.Property1,
                Desc = item.Property2,
                Photo = item.Photo1,
            };
        }

        /// <summary>
        /// 获取酒体Model
        /// </summary>
        /// <param name="item"></param>
        /// <param name="cOrderDetail"></param>
        /// <returns></returns>
        private ServiceModel.Custom.Response.WineBodyModel GetWineBodyModel(OrderCustomizeDetail item, CustomOrderDetail cOrderDetail)
        {

            return new ServiceModel.Custom.Response.WineBodyModel()
            {
                PropertyValueID = item.PropertyValueID,
                PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[0],
                Desc = item.Property1,
                Photo = item.Photo1,
                Year = item.Property2
            };
        }

        /// <summary>
        /// 获取酒标和寄语相关图片
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private WineLabelAndBackSModel GetWineLabel(OrderCustomizeDetail item)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = item.CustomConfigID;
            _item.Code = item.Property1;
            _item.Name = item.Property2;
            _item.Photo = item.Photo1;
            return _item;
        }

        /// <summary>
        /// 获取寄语相关信息
        /// </summary>
        /// <param name="wishesConfig"></param>
        /// <returns></returns>
        private WishesSModel GetWishs(OrderCustomizeDetail wishesConfig)
        {
            var model = new WishesSModel()
            {
                ID = wishesConfig.CustomConfigID,
                MainTitleExample = wishesConfig.Property1,
                SubTitleExample = wishesConfig.Property2,
                FrontEffectPhoto = wishesConfig.Photo1,
                BackEffectPhoto = wishesConfig.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wishesConfig.FontAttr)

            };

            return model;
        }

        /// <summary>
        /// 创世版预览图
        /// </summary>
        /// <param name="data"></param>
        private void Get3DImg(GetCustomizeInfoModel data)
        {
            data.TitleImg = data.Wishes?.FrontEffectPhoto ?? "";
            data.ContentImg = data.Wishes?.BackEffectPhoto ?? "";
        }

        /// <summary>
        /// 获取3d效果图
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cOrderDetailID"></param>
        private void Get3DImg(GetCustomizeInfoModel data, long cOrderDetailID)
        {
            var photos = customPhotoRep.GetListByOrderDetailAndWish(cOrderDetailID);
            data.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
            data.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";
        }
        #endregion

        #region 修改定制信息
        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public ResponseModel UpdateCustomizeInfo(UpdateCustomizeInfoRequest request, long userID, string userName)
        {
            //入参校验
            ResponseModel<CustomOrder> checkResult = CheckUpdateCustomizeRequest(request, userID);
            if (checkResult.Code != CodeEnum.Success)
            {
                return ResponseModel.Error(checkResult.Code, checkResult.Message);
            }
            CustomOrder cOrder = checkResult.Data;
            CustomOrderDetail cOrderDetail = customOrderDetailRep.GetDetailById(request.MallID, request.COrderID, request.COrderDetailID);
            if (cOrderDetail == null)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "参数错误,未找到对应订单信息");
            }
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderId(request.COrderID, request.COrderDetailID);
            List<long> configIds = new List<long>() { request.WineLabelID, request.WineLabelBackID };
            List<CustomConfig> configList = customConfigRep.GetListByIds(request.MallID, configIds);

            //加锁
            bool locked = orderRep_Redis.LockeTake_UpdateCustomizeInfo(userID);
            if (!locked)
            {
                return ResponseModel.Error(CodeEnum.RepeatSubmit, "正在处理中，请勿重复提交数据");
            }

            //保存定制配置
            ResponseModel res = SaveCustomizeInfoUpdate(request, cOrder, customizeDetailList, configList, userID, userName);
            orderRep_Redis.LockRelease_UpdateCustomizeInfo(userID);
            return res;
        }

        /// <summary>
        /// 保存定制信息修改
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="cOrder"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="configList"></param>
        /// <exception cref="NotImplementedException"></exception>
        private ResponseModel SaveCustomizeInfoUpdate(UpdateCustomizeInfoRequest request, CustomOrder cOrder, List<OrderCustomizeDetail> customizeDetailList
            , List<CustomConfig> configList, long userID, string userName)
        {
            //修改logo   
            OrderCustomizeDetail logoCustomize = customizeDetailList.First(x => x.Type == CustomConfigType.WineLabel);
            if (logoCustomize.CustomConfigID != request.WineLabelID && configList.FirstOrDefault(x => x.ID == request.WineLabelID) == null)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "数据错误，未查询到徽标信息");
            }

            //修改背景
            OrderCustomizeDetail bgCustomize = customizeDetailList.First(x => x.Type == CustomConfigType.WineLabelBack);
            if (bgCustomize.CustomConfigID != request.WineLabelBackID && configList.FirstOrDefault(x => x.ID == request.WineLabelBackID) == null)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "数据错误，未查询到酒标信息");
            }

            if (request.TitleID > 0 && (logoCustomize.CustomConfigID != request.WineLabelID || bgCustomize.CustomConfigID != request.WineLabelBackID))
            {
                var res = CustomTitleBusiness.GetInstance.CheckTitleData(request.MallID, new List<long> { request.TitleID }, new List<long> { request.WineLabelID }, new List<long> { request.WineLabelBackID });
                if (res.Code != CodeEnum.Success)
                {
                    return ResponseModel.Error(CodeEnum.ParameterError, "主题已失效，请重新选择主题");
                }
            }
            //修改酒标（Logo、背景）
            SaveWineImg(request, logoCustomize, bgCustomize, configList, userID, userName);
            //修改文字（私定人姓名、寄语）
            SaveWishText(request, cOrder, customizeDetailList, userID, userName);
            return ResponseModel.Success("");
        }

        /// <summary>
        /// 保存寄语信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        private void SaveWishText(UpdateCustomizeInfoRequest request, CustomOrder cOrder, List<OrderCustomizeDetail> customizeDetailList
            , long userID, string userName)
        {
            //修改私定人姓名 和 寄语
            OrderCustomizeDetail wishesCustomize = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            wishesCustomize.Property1 = request.WishTitle;
            wishesCustomize.Property2 = request.WishContent;

            //修改字体、字体大小
            UpdateFont(request, wishesCustomize);

            //修改合成图
            UpdateImg(request, cOrder, wishesCustomize);

            //同步修改数据库
            orderCustomizeDetailRep.UpdatePropertyAndFont(wishesCustomize, userID, userName);

            UpdateTitle(cOrder.ID, request.TitleID, request.TitleTemplateID);
        }

        /// <summary>
        /// 更新主题
        /// </summary>
        /// <param name="cOrderId"></param>
        /// <param name="titleID"></param>
        /// <param name="titleTemplateID"></param>
        private void UpdateTitle(long cOrderId, long titleID, long titleTemplateID)
        {
            orderCustomizeDetailRep.UpdateMany(x => x.COrderID == cOrderId, x => x.Set(t => t.TitleConfigID, titleID).Set(t => t.TitleTemplateID, titleTemplateID));
        }

        /// <summary>
        /// 修改合成图
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="wishesCustomize"></param>
        private void UpdateImg(UpdateCustomizeInfoRequest request, CustomOrder cOrder, OrderCustomizeDetail wishesCustomize)
        {
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                wishesCustomize.Photo1 = request.TitleImg;
                wishesCustomize.Photo2 = request.ContentImg;
            }
            else
            {
                List<CustomPhoto> photos = customPhotoRep.GetListByOrderDetailAndWish(wishesCustomize.COrderDetailID);
                CustomPhoto titlePhoto = photos.First(x => x.Type == CustomPhotoType.Order_WishTitle);
                customPhotoRep.UpdateByID(titlePhoto.ID, request.TitleImg);

                CustomPhoto contentPhoto = photos.First(x => x.Type == CustomPhotoType.Order_WishContent);
                customPhotoRep.UpdateByID(contentPhoto.ID, request.ContentImg);
            }
        }

        /// <summary>
        /// 修改字体、字体大小
        /// </summary>
        /// <param name="request"></param>
        /// <param name="wishesCustomize"></param>
        private static void UpdateFont(UpdateCustomizeInfoRequest request, OrderCustomizeDetail wishesCustomize)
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
        /// <param name="customizeDetailList"></param>
        /// <param name="configList"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        private void SaveWineImg(UpdateCustomizeInfoRequest request, OrderCustomizeDetail logoCustomize, OrderCustomizeDetail bgCustomize, List<CustomConfig> configList, long userID, string userName)
        {
            //修改logo   
            //历史订单数据，如果用户未修改，则不做变更
            if (logoCustomize.CustomConfigID != request.WineLabelID)
            {
                CustomConfig logoConfig = configList.First(x => x.ID == request.WineLabelID);
                //处理定制信息变更
                HandleProperty(logoCustomize, logoConfig, userID, userName);
            }


            //修改背景
            //历史订单数据，如果用户未修改，则不做变更
            if (bgCustomize.CustomConfigID != request.WineLabelBackID)
            {
                CustomConfig bgConfig = configList.First(x => x.ID == request.WineLabelBackID);
                //处理定制信息变更
                HandleProperty(bgCustomize, bgConfig, userID, userName);
            }
        }

        /// <summary>
        /// 处理定制信息变更
        /// </summary>
        /// <param name="customizeDetail"></param>
        /// <param name="config"></param>
        /// <param name="currentCMSUser"></param>
        private void HandleProperty(OrderCustomizeDetail customizeDetail, CustomConfig config, long userID, string userName)
        {
            customizeDetail.Property1 = config.Property1;
            customizeDetail.Property2 = config.Property2;
            customizeDetail.Property3 = config.Property3;
            customizeDetail.Photo1 = config.Photo1;
            customizeDetail.Photo2 = config.Photo2;
            customizeDetail.CustomConfigID = config.ID;

            //同步修改数据库
            orderCustomizeDetailRep.UpdatePropertyInfo(customizeDetail, userID, userName);
        }

        /// <summary>
        /// 修改定制信息 入参校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private ResponseModel<CustomOrder> CheckUpdateCustomizeRequest(UpdateCustomizeInfoRequest request, long userID)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0 || request.COrderDetailID <= 0)
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "参数错误");
            }

            CustomOrder cOrder = customOrderRep.GetById(request.MallID, userID, request.COrderID);
            if (cOrder == null)
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "未找到对应定制单信息");
            }

            if (!CanUpdateCustomizeInfo(cOrder))
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "该定制单当前不可修改定制信息");
            }

            if (request.WineLabelID <= 0 || request.WineLabelBackID <= 0)
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "酒标或者酒标背景不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.WishContent) || string.IsNullOrWhiteSpace(request.WishTitle))
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "标题或者寄语不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.WTFont) || string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WCFontSize))
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "字体不能为空");
            }

            if (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg))
            {
                return ResponseModel<CustomOrder>.Error(CodeEnum.ParameterError, "合成图不能为空");
            }
            return ResponseModel<CustomOrder>.Success(cOrder);
        }

        /// <summary>
        /// 是否可修改定制信息
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        public bool CanUpdateCustomizeInfo(CustomOrder cOrder)
        {
            if (cOrder.ActType == ActTypeEnum.Creation || cOrder.OrderType == CustomOrderType.SellorBuy)
            {
                return false;
            }
            if (cOrder.DeliverType != CDeliverTypeEnum.Logistics || !canUpdateCustomList.Contains(cOrder.OrderPostStatus)
                || !canUpdateCsList.Contains(cOrder.COrderStatus))
            {
                return false;
            }

            //批量定制单,不可修改定制信息
            if (!string.IsNullOrWhiteSpace(cOrder.BCOrderNo) || cOrder.BCOrderID > 0)
            {
                return false;
            }

            return true;
        }
        #endregion
    }
}
