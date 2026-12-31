using Mall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商场会员
    /// </summary>
    public class MallCardRepository
    {
        private _MallCardRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallCardRepository() {
            _repository = new _MallCardRepository();
        }

        /// <summary>
        /// 根据集团商场Id获取商场会员实体
        /// </summary>
        /// <param name="mallGroupID">集团商场Id</param>
        /// <returns></returns>
        public MallCard GetMallCardByMallGroupID(long mallGroupID) {
            return _repository.Get(x => x.MallGroupID == mallGroupID && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商场Id获取商场会员实体
        /// </summary>
        /// <param name="mallID">商场Id</param>
        /// <returns></returns>
        public MallCard GetMallCardByMallID(long mallID) {
            return _repository.Get(x => x.MallID == mallID && x.Status == Status.Normal);
        }



        public class _MallCardRepository : MallBaseRepository_Mongo<MallCard, long> { }
    }
}
