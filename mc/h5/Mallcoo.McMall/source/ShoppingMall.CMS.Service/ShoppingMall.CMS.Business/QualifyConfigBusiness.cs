using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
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
    /// <summary>
    /// 资质管理
    /// </summary>
    public class QualifyConfigBusiness
    {
        #region GetInstance

        private static Lazy<QualifyConfigBusiness> _instance = new Lazy<QualifyConfigBusiness>(() => new QualifyConfigBusiness());
        public static QualifyConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        QualifyConfigRepository qualifyConfigRep => RepositoryContainer.Resolve<QualifyConfigRepository>();
        #endregion


        /// <summary>
        /// 获取资质
        /// </summary>
        /// <param name="request"></param>
        public Result<GetQualifyConfigDto> GetQualify(GetQualifyConfigRequest request)
        {
            var result = new Result<GetQualifyConfigDto>();
            //check 
            if (request.MallId <= 0)
            {
                result.SetError("mallId 不可为空");
                return result;
            }
            if (request.ShopId <= 0 && request.Type == Enum.QualifyType.Shop_Licence)
            {
                result.SetError("shopId 不可为空");
                return result;
            }
            result.Data = new GetQualifyConfigDto(request.MallId, request.ShopId);
            var info = qualifyConfigRep.Get(x => x.MallId == request.MallId && x.Type == request.Type && x.ShopId == request.ShopId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            result.Data.IsOpen = info?.IsOpen ?? false;
            result.Data.Desc = info?.Desc ?? "";
            return result;
        }

        /// <summary>
        /// 保存资质信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SaveQualify(SaveQualifyRequest request,string uName, long uid)
        {
            Result result = new Result();
            //check
            result = CheckData(request);
            var info = qualifyConfigRep.Get(x => x.MallId == request.MallId && x.Type == request.Type && x.ShopId == request.ShopId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (info == null)
            {
                //add
                InstertData(request,uName,uid);
            }
            else
            {
                //upd
                UpdData(request, uName, uid);
            }
            return result;
        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uName"></param>
        /// <param name="uid"></param>
        private void UpdData(SaveQualifyRequest request, string uName, long uid)
        {
            qualifyConfigRep.UpdateOne(x => x.MallId == request.MallId && x.ShopId == request.ShopId && x.Type == request.Type && x.Status == Mallcoo.Lib.Enum.Status.Normal,
                t => t.Set(x => x.IsOpen, request.IsOpen).Set(x => x.Desc, request.Desc).Set(x=>x.Updator,uName).Set(x=>x.UpdatorID,uid).Set(x=>x.UpdateTime,DateTime.Now));
        }

        /// <summary>
        /// 新增资质
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uName"></param>
        /// <param name="uid"></param>
        private void InstertData(SaveQualifyRequest request, string uName, long uid)
        {
            var entity = new QualifyConfig();
            entity.IsOpen = request.IsOpen;
            entity.Type = request.Type;
            entity.Desc = request.Desc;
            entity.MallId = request.MallId;
            entity.ShopId = request.ShopId;
            entity.Creator = uName;
            entity.Updator = uName;
            entity.CreatorID = uid;
            entity.UpdatorID = uid;
            entity.UpdatorID = uid;
            qualifyConfigRep.Insert(entity);
        }

        /// <summary>
        /// 接口参数检验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(SaveQualifyRequest request)
        {
            Result result = new Result();
            if (request.MallId <= 0)
            {
                result.SetError("mallId 不可为空");
                return result;
            }
            if (request.ShopId <= 0 && request.Type == Enum.QualifyType.Shop_Licence)
            {
                result.SetError("shopId 不可为空");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Desc)) {
                result.SetError("请输入资质内容");
                return result;
            }
            if (!System.Enum.IsDefined(typeof(Enum.QualifyType), request.Type))
            {
                result.SetError("资质类型传递错误");
                return result;
            }

            return result;
        }
    }
}
