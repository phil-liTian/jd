using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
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
    public class StandardTemplateBusiness
    {

        #region GetInstance

        private static Lazy<StandardTemplateBusiness> _instance = new Lazy<StandardTemplateBusiness>(() => new StandardTemplateBusiness());
        public static StandardTemplateBusiness GetInstance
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

        //public Result<StandardTemplateDomain> Search(BusinessModel.StandardTemplateSearch search)
        //{
        //    var result = new Result<StandardTemplateDomain>() { Data = new StandardTemplateDomain() };
        //    try
        //    {
        //        var filterList = new List<FilterDefinition<StandardTemplate>>();
        //        if (!string.IsNullOrWhiteSpace(search.Name))
        //        {
        //            filterList.Add(StandardTemplateRepository.Filter.Where(r => r.Name.Contains(search.Name)));
        //        }
        //        var filter = StandardTemplateRepository.Filter.And(filterList);
        //        var sort = StandardTemplateRepository.Sort.Descending(r => r.CreateTime);
        //        result.Data.StandardTemplates = this.StandardTemplateRep.GetPageList(filter, search.PageIndex, search.PageSize, sort);
        //        result.Data.Count = this.StandardTemplateRep.GetPageList(filter).Count;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        //public Result AddUpdate(StandardTemplate entity, CMSUserSModel user)
        //{
        //    var result = new Result();
        //    try
        //    {
        //        if (entity.ID > 0)
        //        {
        //            var same = this.StandardTemplateRep.Get(r => r.ID != entity.ID && r.Name == entity.Name);
        //            if (same != null)
        //            {
        //                throw new Exception("模板名称重复");
        //            }
        //            else
        //            {
        //                this.StandardTemplateRep.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.Description, entity.Description)
        //                                                                                  .Set(t => t.Name, entity.Name)
        //                                                                                  .Set(t => t.HtmlCode, entity.HtmlCode)
        //                                                                                  .Set(t => t.Photo, entity.Photo)
        //                                                                                  .Set(t => t.UpdateTime, DateTime.Now));
        //            }
        //        }
        //        else
        //        {
        //            this.StandardTemplateRep.Insert(entity);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        //public Result Get(long id)
        //{
        //    Result<StandardTemplate> result = new Result<StandardTemplate>();
        //    try
        //    {
        //        var entity = this.StandardTemplateRep.Get(id);
        //        if (entity != null)
        //        {
        //            result.Data = entity;
        //        }
        //        else
        //        {
        //            throw new Exception("代码模板不存在");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}
    }
}
