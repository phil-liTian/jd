using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 主题
    /// </summary>
    public class CustomTitleBusiness
    {
        #region GetInstance

        private static Lazy<CustomTitleBusiness> _instance = new Lazy<CustomTitleBusiness>(() => new CustomTitleBusiness());
        public static CustomTitleBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 主题配置
        /// </summary>
        CustomTitleConfigRepository customTitleConfigRep => RepositoryContainer.Resolve<CustomTitleConfigRepository>();

        /// <summary>
        /// 定制配置
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        CustomTitleTemplateRepository customTitleTemplateRep => RepositoryContainer.Resolve<CustomTitleTemplateRepository>();


        CustomTitleLabelConfigRepository customTitleLabelConfigRep => RepositoryContainer.Resolve<CustomTitleLabelConfigRepository>();

        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        #endregion

        /// <summary>
        /// 获取主题配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetCustomTitleModel>> GetPageList(GetCustomTitleRequest request)
        {
            var tup = customTitleConfigRep.GetPageList(request.MallID, request.Title, request.LabelType, request.ConfigStatus, request.PageIndex, request.PageSize);
            var result = new PageResult<List<GetCustomTitleModel>>();
            result.Count = (int)tup.Item1;
            result.Data = ModelConverter.ConvertObject<List<CustomTitleConfig>, List<GetCustomTitleModel>>(tup.Item2);
            return result;
        }


        /// <summary>
        /// 保存主题配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveCustomTitleConfig(SaveCustomTitleRequest request, CMSUserSModel user)
        {
            List<CustomConfig> customConfigs = new List<CustomConfig>();
            Result result = CheckData(request, customConfigs);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.MallID == request.MallID && x.ID == request.ProductID);
            }
            if (product == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定商品");
            }

            if (request.ID > 0)
            {
                return UpdateConfig(request, product, customConfigs, user);
            }
            else
            {
                return AddConfig(request, product, customConfigs, user);
            }
        }



        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="request"></param>
        /// <param name="product"></param>
        /// <param name="customConfigs"></param>
        /// <returns></returns>
        private Result AddConfig(SaveCustomTitleRequest request, Product product, List<CustomConfig> customConfigs, CMSUserSModel user)
        {
            var config= customTitleConfigRep.Get(x => x.MallID == request.MallID && x.Name == request.Name && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (config != null) {
                return Result.Error(CodeEnum.ParamError,"主题名称已存在，请修改后重新提交");
            }
            var titleEntity = new CustomTitleConfig();
            titleEntity.ConfigStatus = CustomTitleConfigStatus.Draft;
            titleEntity.MallID = product.MallID;
            titleEntity.ShopID = product.ShopID;
            titleEntity.ProductID = product.ID;
            titleEntity.ProductName = product.Name;
            titleEntity.Name = request.Name;
            titleEntity.ThumbImg = request.ThumbImg;
            titleEntity.InitialUsedCount = request.InitialUsedCount;
            titleEntity.Sort = request.Sort.Value;
            titleEntity.LabelType = request.LabelType;
            titleEntity.Creator = user.Name;
            titleEntity.CreatorID = user.ID;
            titleEntity.Updator = user.Name;
            titleEntity.UpdatorID = user.ID;
            customTitleConfigRep.Insert(titleEntity);
            AddLabels(titleEntity, request.Labels, CustomConfigType.WineLabel, user);
            AddLabels(titleEntity, request.LabelBacks, CustomConfigType.WineLabelBack, user);
            return Result.Success();
        }

        /// <summary>
        ///  新增绑定酒标
        /// </summary>
        /// <param name="info"></param>
        /// <param name="labels"></param>
        /// <param name="labels"></param>
        private void AddLabels(CustomTitleConfig info, List<CustomLabelModel> labels, CustomConfigType configType, CMSUserSModel user)
        {
            var list = new List<CustomTitleLabelConfig>();
            foreach (var item in labels)
            {
                var m = new CustomTitleLabelConfig();
                m.MallID = info.MallID;
                m.ShopID = info.ShopID;
                m.TitleConfigID = info.ID;
                m.LabelID = item.LabelConfigID;
                m.Sort = item.Sort;
                m.Creator = user.Name;
                m.CreatorID = user.ID;
                m.Updator = user.Name;
                m.UpdatorID = user.ID;
                m.Type = configType;
                list.Add(m);
            }
            if (list.Count > 0)
            {
                customTitleLabelConfigRep.InsertBatch(list);
            }
        }

        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="product"></param>
        /// <param name="customConfigs"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result UpdateConfig(SaveCustomTitleRequest request, Product product, List<CustomConfig> customConfigs, CMSUserSModel user)
        {
            
            var info = customTitleConfigRep.Get(x => x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (info == null)
            {
                return Result.Error(CodeEnum.ParamError, "未查询到相关配置");
            }
            var config = customTitleConfigRep.Get(x => x.MallID == request.MallID && x.ID != request.ID && x.Name == request.Name &&x.Status==Mallcoo.Lib.Enum.Status.Normal);
            if (config != null)
            {
                return Result.Error(CodeEnum.ParamError, "主题名称已存在，请修改后重新提交");
            }
            if (info.ConfigStatus == CustomTitleConfigStatus.OnLine)
            {
                return Result.Error(CodeEnum.Error, "当前配置已上架，请下架后重试");
            }
            var templateList= customTitleTemplateRep.GetList(x => x.MallID == request.MallID && x.TitleConfigID == info.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var oldLabelIds = templateList.Select(x => x.LabelID).Distinct().ToList();
            oldLabelIds.AddRange(templateList.Select(x => x.LabelBackID).Distinct().ToList());
            var labelIds = request.Labels.Select(x => x.LabelConfigID).ToList();
            labelIds.AddRange(request.LabelBacks.Select(x => x.LabelConfigID).ToList());
            if ((oldLabelIds.Except(labelIds)).Count() > 0) {
                return Result.Error(CodeEnum.Error, "请勿删除绑定模板上的酒标或徽标");
            }

            customTitleConfigRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.Name, request.Name)
             .Set(t => t.ProductID, product.ID).Set(t => t.InitialUsedCount, request.InitialUsedCount)
             .Set(t => t.LabelType, request.LabelType).Set(t => t.ProductName, product.Name)
             .Set(t => t.Sort, request.Sort.Value).Set(t => t.ThumbImg, request.ThumbImg)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            SaveLabel(info, request.Labels, CustomConfigType.WineLabel, user);
            SaveLabel(info, request.LabelBacks, CustomConfigType.WineLabelBack, user);
            return Result.Success();
        }

        private void SaveLabel(CustomTitleConfig info, List<CustomLabelModel> labels, CustomConfigType configType, CMSUserSModel user)
        {
            var oldLabelConfigs = customTitleLabelConfigRep.GetList(x => x.TitleConfigID == info.ID && x.Type == configType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var addList = new List<CustomTitleLabelConfig>();
            var delList = new List<long>();
            foreach (var item in labels)
            {
                var m = oldLabelConfigs.FirstOrDefault(x => x.LabelID == item.LabelConfigID);
                if (m == null)
                {
                    addList.Add(new CustomTitleLabelConfig()
                    {
                        MallID = info.MallID,
                        ShopID = info.ShopID,
                        TitleConfigID = info.ID,
                        Type = configType,
                        LabelID = item.LabelConfigID,
                        Sort = item.Sort,
                        Creator = user.Name,
                        CreatorID = user.ID,
                        Updator = user.Name,
                        UpdatorID = user.ID,
                    });
                }
                else
                {
                    customTitleLabelConfigRep.UpdateOne(x => x.ID == m.ID, x => x
                    .Set(t => t.LabelID, item.LabelConfigID)
                    .Set(t => t.Sort, item.Sort)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name)
                    .Set(t => t.UpdatorID, user.ID));
                    oldLabelConfigs.Remove(m);
                }
            }

            delList = oldLabelConfigs.Select(x => x.ID).ToList();
            if (addList.Count > 0) { customTitleLabelConfigRep.InsertBatch(addList); }
            if (delList.Count > 0)
            {
                customTitleLabelConfigRep.UpdateMany(x => delList.Contains(x.ID),
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SaveCustomTitleRequest request, List<CustomConfig> customConfigs)
        {
            request.Labels = request.Labels?.Where(x => x.LabelConfigID > 0).Distinct().ToList() ?? new List<CustomLabelModel>();
            request.LabelBacks = request.LabelBacks?.Where(x => x.LabelConfigID > 0).Distinct().ToList() ?? new List<CustomLabelModel>();
            if (request.LabelBacks.Count == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请选择徽标或酒标");
            }
            if (request.Labels.Count == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请选择徽标或酒标");
            }
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请输入主题名称");
            }
            request.Name = request.Name.Trim();
            if (request.Name.Length > 10)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，主题名称长度不能超过10");
            }
            if (string.IsNullOrWhiteSpace(request.ThumbImg))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请上传主题列表图片");
            }
            if (!request.Sort.HasValue)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请填写权重");
            }
            if (request.ProductID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请选择私定商品");
            }
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var labelIds = new List<long>();
            labelIds.AddRange(request.Labels.Select(x => x.LabelConfigID).ToList());
            labelIds.AddRange(request.LabelBacks.Select(x => x.LabelConfigID).ToList());
            customConfigs = customConfigRep.GetList(x => labelIds.Contains(x.ID) && (x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack));
            if (request.Labels.Count != customConfigs.Count(x => x.Type == CustomConfigType.WineLabel))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，选择徽标数据有误，请重新选择");
            }
            if (request.LabelBacks.Count != customConfigs.Count(x => x.Type == CustomConfigType.WineLabelBack))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，选择酒标数据有误，请重新选择");
            }
            return Result.Success();
        }

        /// <summary>
        /// 获取主题配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetTitleConfigModel> GetTitleInfo(GetTitleConfigRequest request)
        {
            var result = new Result<GetTitleConfigModel>();
            var entity = customTitleConfigRep.Get(x => x.MallID == request.MallID && x.ID == request.TitleID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到有效的记录";
                return result;
            }
            var info = ModelConverter.ConvertObject<CustomTitleConfig, GetTitleConfigModel>(entity);
            info.ShopName = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(entity.MallID, entity.ShopID)?.Data?.ShopName ?? "";
            info.Labels = GetLabels(info.ID, CustomConfigType.WineLabel);
            info.LabelBacks = GetLabels(info.ID, CustomConfigType.WineLabelBack);

            result.Data = info;
            return result;
        }

        /// <summary>
        /// 获取绑定酒标
        /// </summary>
        /// <param name="titleId"></param>
        /// <param name="labels"></param>
        /// <param name="configType"></param>
        private List<TitleLabelModel> GetLabels(long titleId, CustomConfigType configType)
        {
            var list = customTitleLabelConfigRep.GetList(x => x.TitleConfigID == titleId && x.Type == configType && x.Status == Mallcoo.Lib.Enum.Status.Normal).OrderByDescending(x => x.Sort).ToList();
            var configIds = list.Select(x => x.LabelID).ToList();
            var configs = customConfigRep.GetList(x => configIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            List<TitleLabelModel> _labels = new List<TitleLabelModel>();
            foreach (var item in configs)
            {
                var m = list.FirstOrDefault(x => x.LabelID == item.ID);
                _labels.Add(new TitleLabelModel
                {
                    LabelConfigID = item.ID,
                    Sort = m.Sort,
                    ImgUrl = item.Photo1,
                    Name = item.Property2
                });
            }
            return _labels.OrderByDescending(x => x.Sort).ThenByDescending(x => x.LabelConfigID).ToList();
        }


        /// <summary>
        /// 上下架
        /// </summary>
        /// <param name="request"></param>
        /// <param name="configStatus"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateConfigStatus(GetTitleConfigRequest request, CustomTitleConfigStatus configStatus, CMSUserSModel user)
        {
            var entity = customTitleConfigRep.Get(x => x.MallID == request.MallID && x.ID == request.TitleID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到有效的记录");
            }
            if (configStatus == CustomTitleConfigStatus.OnLine && customTitleTemplateRep.Count(x => x.TitleConfigID == entity.ID &&x.TemplateStatus==CustomTitleConfigStatus.OnLine) == 0)
            {
                return Result.Error(CodeEnum.Error, "请先配置模板并上线");
            }
            if (configStatus == CustomTitleConfigStatus.OnLine)
            {
                var act = customActivityRep.Get(x => x.MallID == request.MallID && x.ProductID == entity.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (act == null)
                {
                    return Result.Error(CodeEnum.Error, "当前私定商品活动已删除，请检查");
                }
                if (!act.IsOnline)
                {
                    return Result.Error(CodeEnum.Error, "当前私定商品活动已下架，请先上架");
                }
            }
            entity = customTitleConfigRep.FindOneAndUpdate(x => x.ID == request.TitleID && x.ConfigStatus != configStatus, x => x.Set(t => t.ConfigStatus, configStatus)
              .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            if (entity == null)
            {
                return Result.Error(CodeEnum.Error, $"{(configStatus == CustomTitleConfigStatus.OnLine ? "上架" : "下架")}失败，刷新后重试");
            }
            return Result.Success();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result Delete(GetTitleConfigRequest request, CMSUserSModel user)
        {
            var entity = customTitleConfigRep.Get(x => x.MallID == request.MallID && x.ID == request.TitleID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到有效的记录");
            }
            entity = customTitleConfigRep.FindOneAndUpdate(x => x.ID == request.TitleID && x.ConfigStatus == CustomTitleConfigStatus.Draft && x.Status == Mallcoo.Lib.Enum.Status.Normal, x => x
                .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            if (entity == null)
            {
                return Result.Error(CodeEnum.Error, $"删除失败，刷新后重试");
            }
            customTitleLabelConfigRep.UpdateMany(x => x.TitleConfigID == entity.ID, x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return Result.Success();
        }


        /// <summary>
        /// 获取主题绑定酒标
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="titleConfigID"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        public Result<List<GetLabelConfigModel>> GetLabelConfigs(long mallID, long titleConfigID, CustomConfigType configType)
        {
            var result = new Result<List<GetLabelConfigModel>>();
            result.Data = new List<GetLabelConfigModel>();
            var titleConfig = customTitleConfigRep.Get(x => x.MallID == mallID && x.ID == titleConfigID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (titleConfig == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到指定主题信息";
                return result;
            }
            var titleLabels = customTitleLabelConfigRep.GetList(x => x.MallID == mallID && x.TitleConfigID == titleConfigID && x.Type == configType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var labelIds = titleLabels.Select(x => x.LabelID).ToList();
            var labelConfigs = customConfigRep.GetList(x => x.MallID == mallID  && x.Type == configType && labelIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            foreach (var config in labelConfigs)
            {
                result.Data.Add(new GetLabelConfigModel
                {
                    ID = config.ID,
                    Name = config.Property2,
                    ImgUrl = config.Photo1
                });
            }
            return result;
        }


    }
}
