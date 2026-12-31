using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Open.Repository;
using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class OrderRecordedBusiness
    {
        #region GetInstance

        private static readonly Lazy<OrderRecordedBusiness> _instance = new Lazy<OrderRecordedBusiness>(() => new OrderRecordedBusiness());
        public static OrderRecordedBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        OrderRecordedRepository OrderRecordedRep
        {
            get { return RepositoryContainer.Resolve<OrderRecordedRepository>(); }
        }

        PostSalesTaskRepository PostSalesTaskRep
        {
            get { return RepositoryContainer.Resolve<PostSalesTaskRepository>(); }
        }

        //#region 新版海信推送列表
        //public Result<List<OrderRecorded>, long> GetList(PostSalesSearch search)
        //{
        //    var result = new Result<List<OrderRecorded>, long>();
        //    try
        //    {
        //        long orCount = 0;
        //        var data = OrderRecordedRep.GetList_Search(search.MallID,search.StartTime, search.EndTime, search.OrderNo, search.PageSize, search.PageIndex, out orCount);
        //        result.Data2 = orCount;
        //        result.Data = data;
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new Result<List<OrderRecorded>, long>() { Code = CodeEnum.Error, Exception = ex, Message = ex.Message };
        //    }
        //}

        //public Result Send()
        //{
        //    var result = new Result();
        //    try
        //    {
        //        OrderRecordedRep.Send();
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //        return result;
        //    }
        //}


        //public Result SendSingle(string id)
        //{
        //    var result = new Result();
        //    try
        //    {
        //        OrderRecordedRep.Send(id);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //        return result;
        //    }
        //}
        //#endregion

        //#region 2.0良食局推送列表
        //public Result<List<PostSalesTask>, long> GetList_lsj(PostSalesSearch search)
        //{
        //    var result = new Result<List<PostSalesTask>, long>();
        //    try
        //    {
        //        long psCount = 0;
        //        var data = PostSalesTaskRep.GetList_Search(search.MallID,search.StartTime, search.EndTime, search.OrderNo, search.PageSize, search.PageIndex, out psCount);
        //        result.Data2 = psCount;
        //        result.Data = data;
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new Result<List<PostSalesTask>, long>() { Code = CodeEnum.Error, Exception = ex, Message = ex.Message };
        //    }
        //}

        //public Result SendSingle_lsj(string id)
        //{
        //    var result = new Result();
        //    try
        //    {
        //        PostSalesTaskRep.Send(id);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //        return result;
        //    }
        //}
        //#endregion
    }
}
