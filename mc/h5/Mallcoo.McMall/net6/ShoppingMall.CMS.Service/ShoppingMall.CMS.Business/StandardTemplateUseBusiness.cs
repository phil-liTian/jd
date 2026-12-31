using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.ClientApp.ServiceModel.Template;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class StandardTemplateUseBusiness
    {
        #region GetInstance

        private static Lazy<StandardTemplateUseBusiness> _instance = new Lazy<StandardTemplateUseBusiness>(() => new StandardTemplateUseBusiness());
        public static StandardTemplateUseBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        StandardTemplateRepository StandardTemplateRep
        {
            get { return RepositoryContainer.Resolve<StandardTemplateRepository>(); }
        }

        StandardTemplateUseRepository StandardTemplateUseRep
        {
            get { return RepositoryContainer.Resolve<StandardTemplateUseRepository>(); }
        }

        //public Result AddUpdate(StandardTemplateUseAddUpadte entity, CMSUserSModel user)
        //{
        //    var result = new Result<StandardTemplateUseAddUpadte>() { Data = new StandardTemplateUseAddUpadte() };
        //    try
        //    {
        //        var op = Facade.GetOperatorByHtml(entity.Html);
        //        if (string.IsNullOrWhiteSpace(entity.Tag))
        //        {
        //            var shopInfo = MallShopBusiness.GetInstance.GetShopCompact(entity.MallID, entity.ShopID).Data;
        //            var add = new StandardTemplateUse()
        //            {
        //                MallID = entity.MallID,
        //                ShopID = entity.ShopID,
        //                MallName = shopInfo.MallName,
        //                ShopName = shopInfo.Name,
        //                TemplateName = op.Name
        //            };
        //            add.Html = op.ToHtml(entity.Html, add.Tag);
        //            this.StandardTemplateUseRep.Insert(add);
        //            entity.Html = add.Html;
        //            entity.Tag = add.Tag;
        //            result.Data = entity;
        //        }
        //        else
        //        {
        //            var html = op.ToHtml(entity.Html, entity.Tag);
        //            this.StandardTemplateUseRep.UpdateOne(x => x.Tag == entity.Tag, u => u.Set(x => x.Html, html));
        //            result.Data.Html = html;
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        //public Result Search(StandardTemplateUseSearch search)
        //{
        //    var result = new Result<StandardTemplateUseDomain>() { Data = new StandardTemplateUseDomain() };
        //    try
        //    {
        //        var filterList = new List<FilterDefinition<StandardTemplateUse>>();
        //        if (search.MallID > 0)
        //        {
        //            filterList.Add(StandardTemplateUseRepository.Filter.Where(r => r.MallID == search.MallID));
        //        }
        //        if (search.ShopID > 0)
        //        {
        //            filterList.Add(StandardTemplateUseRepository.Filter.Where(r => r.ShopID == search.ShopID));
        //        }
        //        var filter = StandardTemplateUseRepository.Filter.And(filterList);
        //        var sort = StandardTemplateUseRepository.Sort.Ascending(r => r.CreateTime);
        //        result.Data.StandardTemplateUses = this.StandardTemplateUseRep.GetPageList(filter, 1, 1000, sort);
        //        var filterList1 = new List<FilterDefinition<StandardTemplate>>();
        //        var filter1 = StandardTemplateRepository.Filter.And(filterList1);
        //        var sort1 = StandardTemplateRepository.Sort.Descending(r => r.CreateTime);
        //        result.Data.StandardTemplates = this.StandardTemplateRep.GetPageList(filter1, 1, 1000, sort1);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        //public Result Delete(string tag)
        //{
        //    var result = new Result() { };
        //    try
        //    {
        //        this.StandardTemplateUseRep.DeleteMany(x => x.Tag == tag);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}
    }
}
