using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 酒鬼酒定制业务 - 主题相关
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

        private CustomTitleBusiness()
        { }

        #region 仓储

        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        CustomTitleConfigRepository customTitleConfigRep => RepositoryContainer.Resolve<CustomTitleConfigRepository>();

        CustomTitleTemplateRepository customTitleTemplateRep => RepositoryContainer.Resolve<CustomTitleTemplateRepository>();

        CustomTitleLabelConfigRepository customTitleLabelConfigRep => RepositoryContainer.Resolve<CustomTitleLabelConfigRepository>();

        #endregion

        /// <summary>
        /// 获取某个主题
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomTitleConfig GetTitleConfigById(long id)
        {
            if (id <= 0) return null;
            return customTitleConfigRep.Get(x=>x.ID==id && x.Status==Status.Normal);
        }

        /// <summary>
        /// 获取某个主题
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<CustomTitleConfig> GetTitleConfigByIds(long mallId,List<long> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<CustomTitleConfig>();
            }
            return customTitleConfigRep.GetList(x=>x.MallID== mallId&&ids.Contains(x.ID) && x.Status == Status.Normal && x.ConfigStatus==CustomTitleConfigStatus.OnLine);
        }

        /// <summary>
        /// 获取所有的主题配置，支持分页
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<CustomTitleConfig> GetTitleConfigList(long mid,long productId, int pi = 1, int ps = 10)
        {
            return customTitleConfigRep.GetList(mid, productId, pi, ps);
        }


        /// <summary>
        /// 获取某个模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomTitleTemplate GetTitleTemplateById(long id,long mallId)
        {
            return customTitleTemplateRep.Get(x => x.MallID == mallId && x.ID == id && x.Status==Status.Normal);
        }

        /// <summary>
        /// 获取主题下的模板配置，支持分页
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<CustomTitleTemplate> GetTitleTemplateList(long mid,long titleId, int pi = 1, int ps = 10)
        {
            return customTitleTemplateRep.GetList(mid, titleId, pi, ps);
        }

        /// <summary>
        /// 获取主题下绑定的酒标、徽标
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="tilteId"></param>
        /// <returns></returns>
        public List<CustomTitleLabelConfig> GetTitleLableConfigs(long mid, long tilteId, Status? status= Status.Normal)
        {
            if (status == null) {
                return customTitleLabelConfigRep.GetList(x => x.MallID == mid && x.TitleConfigID == tilteId);
            }
            return customTitleLabelConfigRep.GetList(x => x.MallID == mid && x.TitleConfigID == tilteId && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取主题下绑定的酒标、徽标
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="tilteId"></param>
        /// <returns></returns>
        public List<CustomTitleLabelConfig> GetTitleLableConfigsByIds(long mid, List<long> tilteIds, bool isEdit=false)
        {
            if (tilteIds == null || tilteIds.Count == 0)
            {
                return new List<CustomTitleLabelConfig>();
            }
            //如isEdit 为true 则不校验数据删除
            return customTitleLabelConfigRep.GetList(x => x.MallID == mid && (x.Status == Status.Normal || isEdit) && tilteIds.Contains (x.TitleConfigID));
        }

        /// <summary>
        /// 获取主题下绑定的酒标、徽标
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="tilteId"></param>
        /// <returns></returns>
        public List<CustomTitleLabelConfig> GetTitleLableConfigsByIds(long mid, List<long> tilteIds,List<long> labelIds)
        {
            if (tilteIds == null || tilteIds.Count == 0)
            {
                return new List<CustomTitleLabelConfig>();
            }

            return customTitleLabelConfigRep.GetList(x => x.MallID == mid && x.Status == Status.Normal && tilteIds.Contains(x.TitleConfigID) && labelIds.Contains(x.LabelID) 
            &&(x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack));
        }



        /// <summary>
        /// 校验主题相关数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="titleIds"></param>
        /// <param name="labelIds"></param>
        /// <param name="labelBackIds"></param>
        /// <returns></returns>
        public ResponseModel CheckTitleData(long mid, List<long> titleIds, List<long> labelIds, List<long> labelBackIds)
        {
            var result = new ResponseModel();
            if (titleIds.Where(x=>x>0).Count() == 0) { return result; }
            var titleConfigs = CustomTitleBusiness.GetInstance.GetTitleConfigByIds(mid, titleIds);
            if (titleConfigs.Count != titleIds.Distinct().Count())
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "参数错误，主题信息有误");
            }
            var _labelIds = new List<long>();
            _labelIds.AddRange(labelIds);
            _labelIds.AddRange(labelBackIds);
            var lableConfigs = CustomTitleBusiness.GetInstance.GetTitleLableConfigsByIds(mid, titleIds, _labelIds);
            if (labelIds.Distinct().Count() > lableConfigs.Count(x => labelIds.Contains(x.LabelID)))
            {
                return ResponseModel.Error(Code.CodeEnum.TitleOffLine, "参数错误，酒标信息有误");
            }

            if (labelBackIds.Distinct().Count() >lableConfigs.Count(x => labelBackIds.Contains(x.LabelID)))
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "参数错误，酒标信息有误");
            }
            return result;
        }
    }
}
