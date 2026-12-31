using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商场数据字典
    /// </summary>
    public class MallDataDictBusiness
    {
        #region GetInstance

        private static Lazy<MallDataDictBusiness> _instance = new Lazy<MallDataDictBusiness>(() => new MallDataDictBusiness());
        public static MallDataDictBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private MallDataDictBusiness() { }
        #endregion

        #region init
        private MallDataDictRepository mallDataDictRep => RepositoryContainer.Resolve<MallDataDictRepository>();
        #endregion

        /// <summary>
        /// 获取商场字典相关数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetMallDataDictModel>> GetList(GetMallDataDictRequest request)
        {
            var result = new PageResult<List<GetMallDataDictModel>>();
            var tup = mallDataDictRep.GetList(request.MallID, request.DictType, request.PageIndex, request.PageSize);
            result.Count = (int)tup.Item1;
            if (tup.Item1 > 0)
            {
                result.Data = ModelConverter.ConvertObject<List<MallDataDict>, List<GetMallDataDictModel>>(tup.Item2);
            }
            return result;
        }

        /// <summary>
        /// 保存数据字典
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result SaveData(SaveMallDataDictRequest request, CMSUserSModel currentCMSUser)
        {
            if (request.MallID <= 0 || request.DictType == 0 || string.IsNullOrWhiteSpace(request.Content))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity = new MallDataDict(request.MallID, currentCMSUser.ID, currentCMSUser.NickName);
            request.Content = request.Content.Trim();
            if (request.ID > 0)
            {
                entity = mallDataDictRep.Get(x => x.ID == request.ID && x.MallID == request.MallID && x.DictType == request.DictType && x.Status != Mallcoo.Lib.Enum.Status.Deleted);
                if (entity == null)
                {
                    return Result.Error(CodeEnum.ParamError, "参数错误:未查询到指定数据，请刷新后重试");
                }
                mallDataDictRep.UpdateOne(x => x.ID == request.ID, x => x.Set(t => t.Content, request.Content)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.NickName).Set(t => t.UpdatorID, currentCMSUser.ID));
                return Result.Success();
            }
            entity.Content = request.Content;
            entity.DictType = request.DictType;
            mallDataDictRep.Insert(entity);
            return Result.Success();
        }

        /// <summary>
        /// 更新数据状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result UpdateDate(UpdMallDataDictRequest request, CMSUserSModel currentCMSUser)
        {
            var entity = mallDataDictRep.FindOneAndUpdate(x => x.ID == request.ID && x.MallID == request.MallID && x.Status != Mallcoo.Lib.Enum.Status.Deleted, x => x.Set(t => t.Status, request.Status)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.NickName).Set(t => t.UpdatorID, currentCMSUser.ID));
            if (entity == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:未查询到指定数据，请刷新后重试");
            }
            return Result.Success();
        }


        /// <summary>
        /// 获取下拉选择数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<GetSelectDataModel>> GetSelectData(GetSelectDataRequest request)
        {
            var result=new Result<List<GetSelectDataModel>>();
            var list= mallDataDictRep.GetSelectData(request.MallID, request.DictType);
            result.Data = ModelConverter.ConvertObject<List<MallDataDict>, List<GetSelectDataModel>>(list);
            return result;
        }
    }
}
