using Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserBusiness
    {
        #region GetInstance
        private static Lazy<UserBusiness> _instance = new Lazy<UserBusiness>(() => new UserBusiness());

        public static UserBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private UserBusiness()
        { }

        //UserRepository userRep
        //{
        //    get { return RepositoryContainer.Resolve<UserRepository>(); }
        //}

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public User GetByUID(long uid, long mallId)
        {
            return CommonServiceRepository.GetInstance.GetUser(uid, mallId);
            //return userRep.GetByUID(uid);
        }

        /// <summary>
        /// 根据用户uid集合获取对应的用户信息集合
        /// </summary>
        /// <param name="uids"></param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public List<User> GetListByUids(IEnumerable<long> uids, long mallId)
        {
            return CommonServiceRepository.GetInstance.GetUserListByUids(uids, mallId);
            //return userRep.GetListByUids(uids).ToList();
        }

        /// <summary>
        /// 获取用户的积分明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<BonusHistoryBModel> GetBonusHistoryList(long mallId, long uid, int pageIndex = 1, int pageSize = 10)
        {
            var result = CommonServiceRepository.GetInstance.GetBonusHistoryList(mallId, uid, pageIndex, pageSize);
            List<BonusHistoryBModel> bhList = null;
            if (result != null && result.Count > 0)
            {
                bhList = result.Select(x => ModelConverter.ConvertObject<BonusHistoryCModel, BonusHistoryBModel>(x)).ToList();
            }
            return bhList;
        }

        /// <summary>
        /// 获取用户相关信息包括会员信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="isRealBonus"></param>
        /// <returns></returns>
        public User GetMemberUserByUID(long uid, long mallId, bool isRealBonus=false)
        {
            var userC = CommonServiceRepository.GetInstance.GetMemberUser(mallId, uid, isRealBonus);
            var user = new Mall.Entity.User()
            {
                Avatar = userC.Avatar,
                ID = userC.UID,
                IDNum = userC.IDNum,
                Mobile = userC.Mobile,
                Name = userC.UserName,
                NickName = userC.NickName,
                OpenID = userC.WXOPenID,
            };

            return user;
        }
    }
}
