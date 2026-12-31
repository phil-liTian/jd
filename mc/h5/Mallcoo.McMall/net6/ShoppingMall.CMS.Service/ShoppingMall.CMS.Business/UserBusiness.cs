using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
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

        UserRepository UserRepositoryRep
        {
            get { return RepositoryContainer.Resolve<UserRepository>(); }
        }

        /// <summary>
        /// 用户userno映射表
        /// </summary>
        public static UserNoRecordRepository userNoRecordRep => RepositoryContainer.Resolve<UserNoRecordRepository>();

        //public Result<List<User>> GetByIDs(List<long> userIDs)
        //{
        //    var result = new Result<List<User>>();
        //    result.Data = UserRepositoryRep.GetByIDs(userIDs);
        //    return result;
        //}

        /// <summary>
        /// 根据自定义编码获取用户Id
        /// </summary>
        /// <param name="customNo"></param>
        /// <returns></returns>
        public long GetUserNo(string customNo)
        {
            return userNoRecordRep.Get(x => x.CustomNo == customNo)?.UID ?? 0;
        }
    }
}
