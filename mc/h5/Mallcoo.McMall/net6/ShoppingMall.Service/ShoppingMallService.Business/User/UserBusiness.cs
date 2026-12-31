using Mall.Entity;
using MallCoo.Framework.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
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
        #region Init Repo

        /// <summary>
        /// 用户收货地址 仓储
        /// </summary>
        UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();

        #endregion
        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public User GetByUID(long uid, long mallId)
        {
            var request = new Mc.ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallId,
                UID = uid
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(request);
            Mall.Entity.User user = null;
            if (response.Code == 1)
            {
                user = UserConvert(response.Data);
            }
            return user;
        }

        /// <summary>
        /// User对象转换
        /// </summary>
        /// <param name="userC">ClientUser的User对象</param>
        /// <returns></returns>
        private Mall.Entity.User UserConvert(Mc.ClientUser.Service.ContractModel.UserCModel userC)
        {
            var user = new Mall.Entity.User()
            {
                Avatar = userC.Avatar,
                ID = userC.ID,
                IDNum = userC.IDNum,
                Mobile = userC.Mobile,
                Name = userC.UserName,
                NickName = userC.NickName,
                Status = (Mc.Mall.Enum.Status)userC.Status
            };
            return user;
        }

        /// <summary>
        /// 根据ID获取一条用户地址
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public UserAddress GetOneByID(long id)
        {
            return userAddressRep.Get(id);
        }

        /// <summary>
        /// 根据UID获取用户收货地址列表
        /// </summary>
        /// <param name="UID"></param>
        /// <returns></returns>
        public List<UserAddress> GetListByUID(long UID)
        {
            return userAddressRep.GetList(x => x.UID == UID && x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.UpdateTime, sortType: SortType.Descending);
        }
    }
}
