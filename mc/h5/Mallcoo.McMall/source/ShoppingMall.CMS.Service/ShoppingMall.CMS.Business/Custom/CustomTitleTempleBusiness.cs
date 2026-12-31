using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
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
    /// 主题模板
    /// </summary>
    public class CustomTitleTempleBusiness
    {
        #region GetInstance

        private static Lazy<CustomTitleTempleBusiness> _instance = new Lazy<CustomTitleTempleBusiness>(() => new CustomTitleTempleBusiness());
        public static CustomTitleTempleBusiness GetInstance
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
        CustomWishConfigRepository customWishConfigRep => RepositoryContainer.Resolve<CustomWishConfigRepository>();
        #endregion

        /// <summary>
        /// 获取主题模板列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetTitleTempleListModel>> GetPageList(GetTitleTempleListRequest request)
        {
            var tup = customTitleTemplateRep.GetPageList(request.MallID, request.TitleID, request.Name, request.LabelType, request.PageIndex, request.PageSize);
            var result = new PageResult<List<GetTitleTempleListModel>>();
            result.Count = (int)tup.Item1;
            result.Data = ModelConverter.ConvertObject<List<CustomTitleTemplate>, List<GetTitleTempleListModel>>(tup.Item2);
            var labelIds = tup.Item2.Select(x => x.LabelID).Distinct().ToList();
            labelIds.AddRange(tup.Item2.Select(x => x.LabelBackID).Distinct().ToList());
            var customConifgs = customConfigRep.GetList(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && labelIds.Contains(x.ID) && (x.Type == Enum.Custom.CustomConfigType.WineLabel || x.Type == Enum.Custom.CustomConfigType.WineLabelBack));
            foreach (var item in result.Data)
            {
                var label = customConifgs.FirstOrDefault(x => x.ID == item.LabelID && x.Type == Enum.Custom.CustomConfigType.WineLabel) ?? new CustomConfig();
                item.LabelName = label.Property2;
                item.LabelImgUrl = label.Photo1;
                var labelBack = customConifgs.FirstOrDefault(x => x.ID == item.LabelBackID && x.Type == Enum.Custom.CustomConfigType.WineLabelBack) ?? new CustomConfig();
                item.LabelBackName = labelBack.Property2;
                item.LabelBackImgUrl = labelBack.Photo1;
            }
            return result;
        }



        /// <summary>
        /// 保存模板数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result> SaveData(SaveTitleTempleRequest request, string baseUrl, CMSUserSModel user)
        {
            Result result = CheckData(request);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            Tuple<string, string> preImgTup = await GetPreImg(request.DefaultWish, baseUrl);
            if (string.IsNullOrWhiteSpace(preImgTup.Item2))
            {
                result.Code = CodeEnum.Error;
                result.Message = "生成预览图错误，请检查";
                return result;
            }
            if (request.ID > 0)
            {
                return UpdateTemple(request, preImgTup, user);
            }

            return AddTemple(request, preImgTup, user);
        }


        private readonly string TITLE_PRE_IMG = "https://i1.mallcoo.cn/sp_mall/76c5t3de-8212-4f5b-92b7-8694a05d31b5.png";

        /// <summary>
        /// 获取预览图片
        /// </summary>
        /// <param name="wishConfig"></param>
        /// <returns></returns>
        private async Task<Tuple<string, string>> GetPreImg(string  wish, string baseUrl)
        {
            CustomOrderFlushBusiness.GetInstance.baseUrl = baseUrl;
            var res = await CustomOrderFlushBusiness.GetInstance.GetImg(wish, 3, "思源黑体", "22");
            return new Tuple<string, string>(TITLE_PRE_IMG, res);
        }

        /// <summary>
        /// 新增模板数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result AddTemple(SaveTitleTempleRequest request, Tuple<string, string> preImgTup, CMSUserSModel user)
        {
            CustomTitleTemplate entity = new CustomTitleTemplate();
            var titleConfig = customTitleConfigRep.Get(x => x.ID == request.TitleConfigID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (titleConfig == null)
            {
                return Result.Error(CodeEnum.Error, "参数错误，未查询到主题配置");
            }
            var titleTemp = customTitleTemplateRep.Get(x => x.MallID == request.MallID && x.TitleConfigID == titleConfig.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.Name == request.Name);
            if (titleTemp != null)
            {
                return Result.Error(CodeEnum.Error, "当前模板名称已存在，请修改后重新提交");
            }
            entity.MallID = titleConfig.MallID;
            entity.ShopID = titleConfig.ShopID;
            entity.TitleConfigID = titleConfig.ID;
            entity.Name = request.Name;
            entity.TempImg = request.TempImg;
            entity.InitialUsedCount = request.InitialUsedCount;
            entity.Sort = request.Sort.Value;
            entity.LabelType = request.LabelType;
            entity.LabelBackID = request.LabelBackID;
            entity.LabelID = request.LabelID;
            entity.Desc = request.Desc;
            entity.Creator = user.Name;
            entity.CreatorID = user.ID;
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            entity.TitleImg = preImgTup.Item1;
            entity.ContentImg = preImgTup.Item2;
            entity.DefaultWish = request.DefaultWish;
            customTitleTemplateRep.Insert(entity);
            return Result.Success();
        }

        /// <summary>
        /// 更新模板
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result UpdateTemple(SaveTitleTempleRequest request, Tuple<string, string> preImgTup, CMSUserSModel user)
        {
            var entity = customTitleTemplateRep.Get(x => x.MallID == request.MallID && x.TitleConfigID == request.TitleConfigID && x.ID == request.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定模板");
            }

            var titleTemp = customTitleTemplateRep.Get(x => x.MallID == request.MallID &x.ID!=request.ID && x.TitleConfigID == entity.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.Name == request.Name);
            if (titleTemp != null)
            {
                return Result.Error(CodeEnum.Error, "当前模板名称已存在，请修改后重新提交");
            }
            if (entity.TemplateStatus == CustomTitleConfigStatus.OnLine)
            {
                return Result.Error(CodeEnum.ParamError, "该模板已上架，请下架后重试");
            }
            customTitleTemplateRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.Name, request.Name)
                .Set(t => t.Desc, request.Desc).Set(t => t.InitialUsedCount, request.InitialUsedCount)
                .Set(t => t.LabelType, request.LabelType).Set(t => t.LabelBackID, request.LabelBackID)
                .Set(t => t.LabelID, request.LabelID).Set(t => t.Sort, request.Sort.Value).Set(t => t.TempImg, request.TempImg)
                .Set(t => t.TitleImg, preImgTup.Item1).Set(t => t.ContentImg, preImgTup.Item2).Set(t=>t.DefaultWish,request.DefaultWish)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            return Result.Success();
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SaveTitleTempleRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请输入模板名称");
            }
            request.Name = request.Name.Trim();
            if (request.Name.Length > 10)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，模板名称长度不能超过10");
            }
            if (string.IsNullOrWhiteSpace(request.TempImg))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请上传模板列表图片");
            }
            if (!request.Sort.HasValue)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请填写权重");
            }
            if (request.TitleConfigID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，主题ID不能为空");
            }
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (request.LabelID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请选择徽标");
            }
            if (request.LabelBackID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请选择酒标");
            }
            if (string.IsNullOrWhiteSpace(request.Desc))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请填写模板详情介绍");
            }
            if (string.IsNullOrWhiteSpace(request.DefaultWish)) { 
            
                return Result.Error(CodeEnum.ParamError, "参数错误，请填写模板默认寄语");
            }
            if (request.DefaultWish.Length > 60) {
                return Result.Error(CodeEnum.ParamError, "参数错误，模板默认寄语必须60字以内");
            }

            var labelIds = new List<long>();
            labelIds.Add(request.LabelID);
            labelIds.Add(request.LabelBackID);
            var customConfigs = customTitleLabelConfigRep.GetList(x => labelIds.Contains(x.LabelID) && (x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack));
            if (customConfigs.Count(x => x.Type == CustomConfigType.WineLabel) == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，选择徽标数据有误，请重新选择");
            }
            if (customConfigs.Count(x => x.Type == CustomConfigType.WineLabelBack) == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，选择酒标数据有误，请重新选择");
            }
            return Result.Success();
        }


        /// <summary>
        /// 模板删除
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result Delete(GetTitleTempleRequest request, CMSUserSModel user)
        {
            var entity = customTitleTemplateRep.Get(x => x.MallID == request.MallID && x.ID == request.TempID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到有效的记录");
            }
            if (entity.TemplateStatus == CustomTitleConfigStatus.OnLine)
            {
                return Result.Error(CodeEnum.Error, "当前模板已上架，请下架后重试");
            }
            entity = customTitleTemplateRep.FindOneAndUpdate(x => x.ID == request.TempID && x.Status == Mallcoo.Lib.Enum.Status.Normal, x => x
                    .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                    .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            if (entity == null)
            {
                return Result.Error(CodeEnum.Error, $"删除失败，刷新后重试");
            }
            return Result.Success();
        }


        /// <summary>
        /// 获取模板明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetTitleTempleModel> GetInfo(GetTitleTempleRequest request)
        {
            var info = customTitleTemplateRep.Get(x => x.MallID == request.MallID && x.ID == request.TempID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var result = new Result<GetTitleTempleModel>();
            if (info == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到指定模板信息";
                return result;
            }
            result.Data = ModelConverter.ConvertObject<CustomTitleTemplate, GetTitleTempleModel>(info);
            return result;
        }

        /// <summary>
        /// 修改模板上下架状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="onLine"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result UpdateStatus(GetTitleTempleRequest request, CustomTitleConfigStatus tempSattus, CMSUserSModel user)
        {
            var entity = customTitleTemplateRep.Get(x => x.MallID == request.MallID && x.ID == request.TempID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到有效的记录");
            }

            customTitleTemplateRep.UpdateOne(x => x.ID == entity.ID && x.TemplateStatus != tempSattus, x => x.Set(t => t.TemplateStatus, tempSattus)
                                         .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return Result.Success();
        }
    }
}
