using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 酒鬼酒定制主题Service
    /// </summary>
    public class CustomTitleService
    {
        #region GetInstance

        private static Lazy<CustomTitleService> _instance = new Lazy<CustomTitleService>(() => new CustomTitleService());
        public static CustomTitleService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        #region 仓储
        private ShoppingRepository_Redis shoppingRep_Redis => RepositoryContainer.Resolve<ShoppingRepository_Redis>();


        /// <summary>
        /// 商品定制活动规则配置表 -  仓储
        /// </summary>
        CustomConfigRepository customConfRep => RepositoryContainer.Resolve<CustomConfigRepository>();
        #endregion

        /// <summary>
        /// 获取主题列表，支持分页
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetTitleConfigListResponse> GetTitleConfigs(GetTitleConifgListRequest request, long userID)
        {
            var res = new ResponseModel<GetTitleConfigListResponse>();
            GetTitleConfigListResponse response = new GetTitleConfigListResponse();
            if (request.MallID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            if (!string.IsNullOrWhiteSpace(request.DistributCode) && userID == 0)
            {
                res.Code = Code.CodeEnum.UserTokenError;
                res.Message = "请先登录";
                return res;
            }

            var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "未配置活动";
                return res;
            }

            var list = CustomTitleBusiness.GetInstance.GetTitleConfigList(request.MallID, act.ProductID, request.pi, request.ps);
            if (list == null)
            {
                return res;
            }

            var data = ModelConverter.ConvertObject<List<CustomTitleConfig>, List<TilteConfigSModel>>(list);
            foreach (var item in list)
            {
                var dataInfo = data.FirstOrDefault(x => x.ID == item.ID);
                dataInfo.SumCount = item.InitialUsedCount + item.UsedCount;
                var temps = CustomTitleBusiness.GetInstance.GetTitleTemplateList(request.MallID, item.ID, 1, 2);
                dataInfo.OnlyOneTemplate = temps.Count == 1;
                if (dataInfo.OnlyOneTemplate)
                {
                    dataInfo.TemplateID = temps.FirstOrDefault().ID;
                }
            }
            response.TitleConfigs = data;
            res.Data = response;
            return res;
        }

        /// <summary>
        /// 获取主题模板列表，支持分页
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetTitleTemplateListResponse> GetTitleTemplates(GetTitleTemplateListRequest request)
        {
            var res = new ResponseModel<GetTitleTemplateListResponse>();
            GetTitleTemplateListResponse response = new GetTitleTemplateListResponse();
            if (request.MallID <= 0 || request.TitleID <= 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var title = CustomTitleBusiness.GetInstance.GetTitleConfigById(request.TitleID);
            if (title == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "主题内容不存在";
                return res;
            }
            if (title.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                res.Code = Code.CodeEnum.TitleOffLine;
                res.Message = "主题已下架，请重新选择主题";
                return res;
            }
            var list = CustomTitleBusiness.GetInstance.GetTitleTemplateList(request.MallID, request.TitleID, request.pi, request.ps);
            if (list == null || list.Count == 0)
            {
                return res;
            }

            var data = ModelConverter.ConvertObject<List<CustomTitleTemplate>, List<TitleTemplateSModel>>(list);
            foreach (var item in list)
            {
                var dataInfo = data.FirstOrDefault(x => x.ID == item.ID);
                dataInfo.SumCount = item.InitialUsedCount + item.UsedCount;
            }
            response.TitleName = title.Name;
            response.TitleTemplates = data;
            res.Data = response;
            return res;
        }


        /// <summary>
        /// 获取主题模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ResponseModel<GetTitleTemplateResponse> GetTitleTemplate(GetTitleTemplateRequest request)
        {
            var res = new ResponseModel<GetTitleTemplateResponse>();
            GetTitleTemplateResponse data = new GetTitleTemplateResponse();
            if (request.MallID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(request.TemplateID, request.MallID);
            if (template == null)
            {
                return res;
            }
            var title = CustomTitleBusiness.GetInstance.GetTitleConfigById(template.TitleConfigID);
            if (title == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "主题内容不存在";
                return res;
            }
            if (title.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                res.Code = Code.CodeEnum.TitleOffLine;
                res.Message = "主题已失效，请重新选择主题";
                return res;
            }
            data.ID = template.ID;
            data.TitleConfigID = template.TitleConfigID;
            data.ProductID = title.ProductID;
            data.Name = template.Name;
            data.SumCount = template.InitialUsedCount + template.UsedCount;
            data.Desc = template.Desc;
            data.PrePhoto = CustomPrePhotoBusiness.GetInstance.GetPhoto(request.MallID, template.LabelID, template.LabelBackID);

            res.Data = data;
            return res;
        }

        /// <summary>
        /// 获取主题酒标、徽标列表
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<TitleLabelListResponse> GetTitleLabels(GetTitleLabelListRequest request)
        {
            var res = new ResponseModel<TitleLabelListResponse>();
            res.Data = new TitleLabelListResponse();
            if (request.MallID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            if (request.TitleID == 0 || request.TemplateID == 0)
            {
                return ResponseModel<TitleLabelListResponse>.Error(Code.CodeEnum.ParameterError, "请选择主题相关信息");
            }

            var title = CustomTitleBusiness.GetInstance.GetTitleConfigById(request.TitleID);
            if (title == null)
            {
                return ResponseModel<TitleLabelListResponse>.Error(Code.CodeEnum.TitleOffLine, "主题已失效，请重新选择主题");
            }
            if (title.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                return ResponseModel<TitleLabelListResponse>.Error(Code.CodeEnum.TitleOffLine, "主题已失效，请重新选择主题");
            }

            var act = CustomBusiness.GetInstance.GetActivityByProductID(title.ProductID);
            if (act == null || !act.IsOnline)
            {
                return ResponseModel<TitleLabelListResponse>.Error(Code.CodeEnum.ParameterError, "商品活动已下架");
            }

            //获取主题下所有的酒标、徽标
            var titleLables = CustomTitleBusiness.GetInstance.GetTitleLableConfigs(request.MallID, request.TitleID);

            //获取模板下的默认酒标和徽标
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(request.TemplateID, request.MallID);

            var labelIds = titleLables.Select(x => x.LabelID).ToList();
            var labels = CustomBusiness.GetInstance.GetConfigByIds(labelIds);
            if (labels == null)
            {
                return res;
            }
            bool needDefault = false;
            if (request.LabelID > 0 && request.LabelBackID > 0
                && titleLables.Exists(x => x.LabelID == request.LabelID && x.Type == CustomConfigType.WineLabel)
                && titleLables.Exists(x => x.LabelID == request.LabelBackID && x.Type == CustomConfigType.WineLabelBack))
            {
                needDefault = true;
            }
            foreach (var titleLable in titleLables)
            {
                var lable = labels.FirstOrDefault(x => x.ID == titleLable.LabelID);
                if (lable == null)
                {
                    continue;
                }
                WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
                _item.ID = lable.ID;
                _item.Code = lable.Property1;
                _item.Name = lable.Property2;
                _item.Photo = lable.Photo1;
                _item.Sort = titleLable.Sort;//取主题配置上的排序值

                //设置默认值
                if (!needDefault && template != null && (template.LabelID == lable.ID || template.LabelBackID == lable.ID))
                {
                    _item.IsDefault = true;
                }
                else if (needDefault && (request.LabelID == lable.ID || request.LabelBackID == lable.ID))
                {
                    _item.IsDefault = true;
                }

                if (titleLable.Type == CustomConfigType.WineLabel)
                {
                    res.Data.WineLabelList.Add(_item);
                }
                else if (titleLable.Type == CustomConfigType.WineLabelBack)
                {
                    res.Data.WineLabelBackList.Add(_item);
                }
            }


            res.Data.ProductID = title.ProductID;
            res.Data.ActID = act.ID;
            return res;
        }

        /// <summary>
        /// 获取主题模板3D预览图数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetTitleTemplatePreDateModel> GetTempPreData(GetTitleTemplateRequest request)
        {
            if (request.MallID <= 0 || request.TemplateID <= 0)
            {
                return ResponseModel<GetTitleTemplatePreDateModel>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(request.TemplateID, request.MallID);
            if (template == null)
            {
                return ResponseModel<GetTitleTemplatePreDateModel>.Error(Code.CodeEnum.ParameterError, "参数错误,未查询到指定模板信息");
            }
            var ids = new List<long> {
            template.LabelID,
            template.LabelBackID
            };

            var customConfigs = customConfRep.GetConfigs(x => x.MallID == request.MallID && ids.Contains(x.ID));
            var result = new ResponseModel<GetTitleTemplatePreDateModel>();
            result.Data = new GetTitleTemplatePreDateModel();
            result.Data.ContentImg = template.ContentImg;
            result.Data.TitleImg = template.TitleImg;
            result.Data.WineLabel = GetLabelModel(customConfigs.FirstOrDefault(x => x.ID == template.LabelID) ?? new CustomConfig());
            result.Data.WinLabelBack = GetLabelModel(customConfigs.FirstOrDefault(x => x.ID == template.LabelBackID) ?? new CustomConfig());
            result.Data.Wishes = new WishesSModel();
            //模板的3D预览图，默认标准版
            result.Data.BottleType = BottleType.liquor.ToString();
            return result;
        }

        /// <summary>
        /// 获取酒标实体
        /// </summary>
        /// <param name="customConfig"></param>
        /// <returns></returns>
        private WineLabelAndBackSModel GetLabelModel(CustomConfig customConfig)
        {
            var res = new WineLabelAndBackSModel();
            res.ID = customConfig.ID;
            res.Name = customConfig.Property2;
            res.Photo = customConfig.Photo1;
            return res;
        }

        /// <summary>
        /// 判断主题是否仅有一个模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CheckTitleTemplateModel> CheckTitleTemplate(CheckTitleTemplateRequest request)
        {
            var  result=new ResponseModel<CheckTitleTemplateModel>();
            result.Data = new CheckTitleTemplateModel();
            var temps = CustomTitleBusiness.GetInstance.GetTitleTemplateList(request.MallID, request.TitleID, 1, 2);
            result.Data.OnlyOneTemplate = temps.Count == 1;
            if (result.Data.OnlyOneTemplate)
            {
                result.Data.TemplateID = temps.FirstOrDefault().ID;
            }
           return result;
        }
    }
}
