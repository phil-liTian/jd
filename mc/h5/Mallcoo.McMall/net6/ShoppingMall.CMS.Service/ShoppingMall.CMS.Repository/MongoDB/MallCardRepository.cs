using Mall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class MallCardRepository
    {
        private _MallCardRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallCardRepository()
        {
            _repository = new _MallCardRepository();
        }

        public List<MallCard> GetMallCards(long mallID, List<long> userIDs)
        {
            return this._repository.GetList(r => r.MallID == mallID && userIDs.Contains(r.UID)).ToList();
        }


        public class _MallCardRepository : MallBaseRepository_Mongo<Mall.Entity.MallCard, long>
        {

        }
    }
}
