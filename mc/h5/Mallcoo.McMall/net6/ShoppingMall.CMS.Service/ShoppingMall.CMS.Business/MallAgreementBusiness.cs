using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Agreement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class MallAgreementBusiness
    {
        #region Instance
        private static Lazy<MallAgreementBusiness> _instance = new Lazy<MallAgreementBusiness>(() => new MallAgreementBusiness());
        public static MallAgreementBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        MallAgreementRepository MallAgreementRep
        {
            get { return RepositoryContainer.Resolve<MallAgreementRepository>(); }
        }
        /// <summary>
        /// 获取商场协议
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<MallAgreement> GetInfo(long mallId)
        {
            Result<MallAgreement> result = new Result<MallAgreement>
            {
                Data = new MallAgreement()
            };
            result.Code = CodeEnum.Success;
            result.Data = MallAgreementRep.GetInfoByMallId(mallId);
            return result;
        }
        /// <summary>
        /// 保存协议
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public Result<long> SaveModel(MallAgreement m)
        {
            Result<long> result = new Result<long>
            {
                Data = 0
            };
            try
            {
                var id = MallAgreementRep.SaveModel(m);
                result.Data = id;
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }

        /// <summary>
        /// 添加用户点击记录
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public Result SetRecord(long mallId, ShopRecord sr, CMSUserSModel currentUser)
        {
            Result result = new Result();

            sr.CreateTime = DateTime.Now;
            sr.Creator = currentUser.Name;
            sr.CreatorID = currentUser.ID;

            try
            {
                MallAgreementRep.SetRecord(mallId, sr);
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }


    }
}
