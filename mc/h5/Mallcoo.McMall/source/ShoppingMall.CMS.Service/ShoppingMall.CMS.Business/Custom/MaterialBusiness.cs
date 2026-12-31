using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 商品定制素材库相关
    /// </summary>
    public class MaterialBusiness
    {
        #region GetInstance

        private static Lazy<MaterialBusiness> _instance = new Lazy<MaterialBusiness>(() => new MaterialBusiness());
        public static MaterialBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 寄语配置仓储
        /// </summary>
        CustomWishConfigRepository customWishConfigRep => RepositoryContainer.Resolve<CustomWishConfigRepository>();

        /// <summary>
        /// 酒标仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 主题酒标、徽标配置
        /// </summary>
        CustomTitleLabelConfigRepository customTitleLabelConfigRep => RepositoryContainer.Resolve<CustomTitleLabelConfigRepository>();

        #endregion

        #region 公共寄语配置

        /// <summary>
        /// 公共寄语列表/酒标寄语列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<PubWishesModel>> PubWishGetList(PubWishGetListRequest request)
        {
            var result = new PageResult<List<PubWishesModel>>();

            List<PubWishesModel> data = new List<PubWishesModel>();
            try
            {
                if (request.Type == WishesType.Title ) { request.LabelBackID = request.TitleID; }
                else if(request.Type == WishesType.Template) { request.LabelBackID = request.TemplateID; }
                List<CustomWishConfig> list = customWishConfigRep.GetList(request.MallID, request.Type, request.LabelBackID, request.PageIndex, request.PageSize);

                if (list == null || list.Count == 0)
                {
                    return result;
                }
                var totalCount = customWishConfigRep.GetCount(request.MallID, request.Type, request.LabelBackID);

                List<PubWishesModel> viewDtos = new List<PubWishesModel>();
                foreach (var config in list)
                {
                    PubWishesModel viewDto = new PubWishesModel();
                    viewDto.ID = config.ID;
                    viewDto.Content = config.Content;
                    viewDto.Sort = config.Sort;
                    viewDto.Status = config.Status;

                    viewDtos.Add(viewDto);
                }
                data = viewDtos;
                result.Data = data;
                result.Count = (int)totalCount;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }


            return result;
        }


        /// <summary>
        /// 获取单个公共寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<PubWishesModel> PubWishGetOne(MaterialBaseRequest request)
        {
            var result = new Result<PubWishesModel>();

            try
            {
                var entity = customWishConfigRep.Get(x => x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                var data = ModelConverter.ConvertObject<CustomWishConfig, PubWishesModel>(entity);

                result.Data = data;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 保存寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result PubWishSave(PubWishSaveRequest request, CMSUserSModel user)
        {
            var result = new Result();

            if (request.ID > 0)
            {
                customWishConfigRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Content, request.Content).Set(t => t.Sort, request.Sort)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            else
            {
                CustomWishConfig entity = new CustomWishConfig();

                entity.MallID = request.MallID;

                entity.Content = request.Content;
                entity.ActID = 0;
                entity.Type = request.Type;
                entity.LabelBackID = request.LabelBackID;
                entity.Sort = request.Sort;
                entity.Status = Mallcoo.Lib.Enum.Status.Normal;

                entity.CreateTime = DateTime.Now;
                entity.Creator = user.Name;
                entity.CreatorID = user.ID;
                entity.UpdateTime = DateTime.Now;
                entity.Updator = user.Name;
                entity.UpdatorID = user.ID;

                customWishConfigRep.Insert(entity);
            }

            return result;
        }

        /// <summary>
        /// 删除公共寄语配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result PubWishDel(MaterialBaseRequest request, CMSUserSModel user)
        {
            var result = new Result();

            customWishConfigRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                   .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            return result;
        }

        #endregion


        #region 公共酒标(原酒标背景) 和 徽标(原酒标)配置

        /// <summary>
        /// 公共酒标、徽标列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<PubLabelModel>> PubLabelGetList(PubLabelGetListRequest request)
        {
            var result = new PageResult<List<PubLabelModel>>();

            try
            {
                var excludeActIds = CustomActivityBusiness.GetInstance.GetExcludeIds(request.MallID);
                List<CustomConfig> list = customConfigRep.GetList(request.MallID, request.Type, excludeActIds, request.PageIndex, request.PageSize);

                if (list == null || list.Count == 0)
                {
                    return result;
                }
                var totalCount = customConfigRep.GetCount(request.MallID, request.Type, excludeActIds);

                List<PubLabelModel> viewDtos = new List<PubLabelModel>();
                foreach (var config in list)
                {
                    PubLabelModel viewDto = new PubLabelModel();
                    viewDto.ID = config.ID;
                    viewDto.Property2 = config.Property2;
                    viewDto.Photo1 = config.Photo1;
                    viewDto.Status = config.Status;

                    viewDtos.Add(viewDto);
                }
                result.Data = viewDtos;
                result.Count = (int)totalCount;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }


            return result;
        }


        /// <summary>
        /// 获取单个公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<PubLabelModel> PubLabelGetOne(MaterialBaseRequest request)
        {
            var result = new Result<PubLabelModel>();

            try
            {
                var entity = customConfigRep.Get(x => x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                    return result;
                }

                var data = ModelConverter.ConvertObject<CustomConfig, PubLabelModel>(entity);

                result.Data = data;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 保存公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result PubLabelSave(PubLabelSaveRequest request, CMSUserSModel user)
        {
            var result = new Result();

            if (request.ID > 0)
            {
                customConfigRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Property2, request.Property2).Set(t => t.Photo1, request.Photo1)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            else
            {
                CustomConfig entity = new CustomConfig();

                entity.MallID = request.MallID;
                entity.ActID = 0;
                entity.ProductID = 0;
                entity.PropertyValueID = 0;
                entity.SkuID = "";
                entity.Property1 = "";
                entity.Property3 = "";

                entity.Type = request.Type;
                entity.Property2 = request.Property2;
                entity.Photo1 = request.Photo1;
                entity.Sort = 0;
                entity.Status = Mallcoo.Lib.Enum.Status.Normal;

                entity.CreateTime = DateTime.Now;
                entity.Creator = user.Name;
                entity.CreatorID = user.ID;
                entity.UpdateTime = DateTime.Now;
                entity.Updator = user.Name;
                entity.UpdatorID = user.ID;

                customConfigRep.Insert(entity);
            }

            return result;
        }

        /// <summary>
        /// 删除公共酒标、徽标配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result PubLabelDel(MaterialBaseRequest request, CMSUserSModel user)
        {
            var result = new Result();

            //酒标、徽标删除需要校验是否有主题上绑定 ，如绑定了不可删除
            var existBind = customTitleLabelConfigRep.Exists(x => x.MallID == request.MallID && x.LabelID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (existBind)
            {
                result.Code = CodeEnum.Error;
                result.Message = "已绑定主题，无法删除，请先从主题中解绑";
                return result;
            }

            var customConfig = customConfigRep.FindOneAndUpdate(x => x.ID == request.ID, x => x.Set(t => t.UpdateTime, DateTime.Now)
                     .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                     .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            //删除酒标背景绑定的默认寄语
            if (request.ID.HasValue && customConfig != null && customConfig.Type == CustomConfigType.WineLabelBack)
            {
                customWishConfigRep.UpdateMany(x => x.MallID == request.MallID && x.LabelBackID == request.ID.Value, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                  .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }

            return result;
        }

        #endregion


    }
}
