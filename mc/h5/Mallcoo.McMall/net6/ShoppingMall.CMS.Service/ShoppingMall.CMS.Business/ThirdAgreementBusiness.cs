using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ThirdAgreementBusiness
    {
        #region Instance
        private static Lazy<ThirdAgreementBusiness> _instance = new Lazy<ThirdAgreementBusiness>(() => new ThirdAgreementBusiness());
        public static ThirdAgreementBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        ThirdAgreementRepository thirdAgreementRep => RepositoryContainer.Resolve<ThirdAgreementRepository>();
        #endregion

        /// <summary>
        /// 获取协议内容
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public Result<ThirdAgreement> GetByType(ThirdApiType type)
        {
            return Result<ThirdAgreement>.Success(thirdAgreementRep.GetInfoByType(type));
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="agreement"></param>
        /// <param name="currentUser"></param>
        /// <returns></returns>
        public Result Save(ThirdAgreement agreement, CMSUserSModel currentUser)
        {
            if (agreement.Type == 0 || string.IsNullOrWhiteSpace(agreement.Content))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，请填写协议内容");
            }
            var entity = thirdAgreementRep.GetInfoByType(agreement.Type);
            if (entity == null)
            {
                entity = new ThirdAgreement(agreement.Content, agreement.Type, currentUser.ID, currentUser.Name);
                thirdAgreementRep.Insert(entity);
                return Result.Success();
            }

            thirdAgreementRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.Content, agreement.Content)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.Updator, currentUser.Name)
            .Set(t => t.UpdatorID, currentUser.ID));
            return Result.Success();
        }
    }
}
