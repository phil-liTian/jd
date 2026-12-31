using Mall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class MallcooBrandRepository
    {
        private _MallcooBrandRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallcooBrandRepository()
        {
            _repository = new _MallcooBrandRepository();
        }

        public List<Brand> GetSuggests(string key, int pageSize)
        {
            return this._repository.GetList(r => (r.Name.Contains(key) || r.PinYin.Contains(key)) &&
                                                 r.Status == Mallcoo.Lib.Enum.Status.Normal,sortExp:(s => s.Name),limit:10,skip:0);

            //return this._repository.GetList(r => (r.Name.Contains(key) || r.PinYin.Contains(key)) &&
            //                                     r.Status == Mallcoo.Lib.Enum.Status.Normal, r => r.OrderBy(x => x.Name), 1, 10).ToList();
        }

        public Brand Get(long id)
        {
            return this._repository.Get(id);
        }


        public class _MallcooBrandRepository : MallBaseRepository_Mongo<Brand, long>
        {

        }
    }
}
