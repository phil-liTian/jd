using Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 用户会员相关
    /// </summary>
    public class MemberBusiness
    {
        #region GetInstance

        private static Lazy<MemberBusiness> _instance = new Lazy<MemberBusiness>(() => new MemberBusiness());
        public static MemberBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Repository

        /// <summary>
        /// 商场会员
        /// </summary>
        //MallCardRepository MallCardRep
        //{
        //    get { return RepositoryContainer.Resolve<MallCardRepository>(); }
        //}

        /// <summary>
        /// 商场
        /// </summary>
        //MallRepository MallRep
        //{
        //    get { return RepositoryContainer.Resolve<MallRepository>(); }
        //}

        #endregion

        ///// <summary>
        ///// 获取指定商场的会员卡
        ///// </summary>
        ///// <param name="uid">用户UID</param>
        ///// <param name="mallId">商场Id</param>
        ///// <returns></returns>
        //public MallCard Get(long uid, long mallId) {
        //    var mall = MallRep.Get(mallId);
        //    MallCard mallCard = null;
        //    if (mall != null)
        //    {
        //        if (mall.GroupID.HasValue && !mall.GroupMallUseOwnCRM)
        //        {
        //            mallCard = MallCardRep.GetMallCardByMallGroupID(mall.GroupID.Value);
        //        }
        //        else
        //        {
        //            mallCard = MallCardRep.GetMallCardByMallID(mallId);
        //        }
        //    }
        //    return mallCard;
        //}

        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="iSRealBonus">是否获取实时积分（默认False：不获取实时积分）</param>
        /// <returns></returns>
        public Result<Mall.Entity.MallCard> GetMallCard(long uid, long mallId, bool iSRealBonus = false) {
            var response = CommonBusiness.GetInstance.GetMallCard(uid, mallId, iSRealBonus);
            Result<Mall.Entity.MallCard> result = new Result<Mall.Entity.MallCard>();
            if (response.Code == 1)
            {
                result.Data = CommonBusiness.GetInstance.MallCardConvert(response);
            }
            result.Code = (CodeEnum)response.Code;
            result.Message = response.Message;
            return result;
        }

        /// <summary>
        /// 获取用户信息，包含会员卡信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<Mc.ClientUser.Service.ContractModel.MallCardGetResponse> GetUserMallCardInfo(long uid, long mallId)
        {
            var response = CommonBusiness.GetInstance.GetMallCard(uid, mallId);
            Result<Mc.ClientUser.Service.ContractModel.MallCardGetResponse> result = new Result<Mc.ClientUser.Service.ContractModel.MallCardGetResponse>();
            if (response.Code == 1)
            {
                result.Data = response;
            }
            result.Code = (CodeEnum)response.Code;
            result.Message = response.Message;
            return result;
        }

       /// <summary>
       /// 获取商场卡等级配置
       /// </summary>
       /// <param name="uid"></param>
       /// <param name="mallId"></param>
       /// <param name="iSRealBonus"></param>
       /// <returns></returns>
        public Result<MemberCardConfigResponse> GetMemberCardConfig(long mallId)
        {
            var response = CommonBusiness.GetInstance.GetMemberCardConfig(mallId);
            Result<MemberCardConfigResponse> result = new Result<MemberCardConfigResponse>();
            if (response.Code == 1)
            {
                result.Data = response;
            }
            result.Code = (CodeEnum)response.Code;
            result.Message = response.Message;
            return result;
        }

        #region 付费会员相关
        /// <summary>
        /// 获取用户的付费会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallID"></param>
        public Result<GetInfoByUIDModel> GetVIPCardInfoByUID(long uid, long mallID)
        {
            Result<GetInfoByUIDModel> result = new Result<GetInfoByUIDModel>();
            //var getInfoByUIDRequest = new GetInfoByUIDRequest()
            //{
            //    MallID = mallID,
            //    UserID = uid
            //};

            //try
            //{
            //    var response = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(getInfoByUIDRequest);

            //    if (response.Code == (int)CodeEnum.Success || response.Data != null)
            //    {
            //        result.Data = response.Data;
            //    }
            //    result.Code = (CodeEnum)response.Code;
            //    result.Message = response.Message;
            //}
            //catch (Exception ex)
            //{

            //}
            result.Data = new GetInfoByUIDModel();
         
           
            return result;
        }

        /// <summary>
        /// 获取付费会员所有卡等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<GetConfigByMallIDModel> GetVIPConfigByMallID(long mallID)
        {
            Result<GetConfigByMallIDModel> result = new Result<GetConfigByMallIDModel>();
            //var getConfigByMallIDRequest = new GetConfigByMallIDRequest()
            //{
            //    MallID = mallID,
            //};

            //var response = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(getConfigByMallIDRequest);

            //if (response.Code == (int)CodeEnum.Success || response.Data != null)
            //{
            //    result.Data = response.Data;
            //}
            result.Code = CodeEnum.Success;
            result.Message = "";
            return result;
        }
        #endregion

        /// <summary>
        /// 获取用户当前积分（非实时积分）
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public double GetUserBonus(long uid, long mallId)
        {
            return CommonBusiness.GetInstance.GetUserBonus(uid, mallId);
        }

        /// <summary>
        /// 获取用户当前积分（实时）
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public double GetUserBonus_Real(long uid, long mallId)
        {
            return CommonBusiness.GetInstance.GetUserBonus_Real(uid, mallId);
        }

        /// <summary>
        /// 会员积分抵扣商品
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="bonus">当前需要操作的积分（扣除填负数，增加填正数）</param>
        /// <param name="refID">关联的单据号</param>
        public BonusPost ModifyVIPBonus(long uid, long mallId, decimal bonus, string refID, bool isCustom=false)
        {
            return CommonBusiness.GetInstance.ModifyVIPBonus(uid, mallId, bonus, refID, isCustom);
        }

        /// <summary>
        /// 开/绑卡
        /// </summary>
        /// <param name="uid">用户标示</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="refID">关联卡ID（有值是绑卡，没值是开卡）</param>
        /// <returns></returns>
        public bool PostMallCard(long uid, long mallId, string mobile, string refID)
        {
            return CommonBusiness.GetInstance.PostMallCard(uid, mallId, mobile, refID);
        }

        /// <summary>
        /// 获取该用户对应的第三方会员卡列表默认的第一个卡等级代码
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="mallId"></param>
        /// <param name="mobile">用户手机</param>
        /// <returns>默认第一个卡等级代码，没有则标示该用户没有开卡过，需要开卡，否则要绑卡</returns>
        public string GetUserCardCode(long uid, long mallId, string mobile)
        {
            return CommonBusiness.GetInstance.GetUserCardCode(uid, mallId, mobile);
        }
    }
}
