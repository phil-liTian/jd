using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(SPMallService))]
    public class SPMallService
    {
        //static SPMallService _instance;

        ////public static SPMallService Instance
        ////{
        ////    get
        ////    {
        ////        if (_instance == null)
        ////        {
        ////            lock (typeof(SPMallService))
        ////                _instance = new SPMallService();
        ////        }
        ////        return _instance;
        ////    }
        ////}
        /// <summary>
        /// 商场仓储
        /// </summary>
        private MallRepo mallRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<MallRepo>(); }
        }

        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="city"></param>
        /// <param name="name"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetMallList(string city, string name, int pageindex = 1, int pagesize = 10)
        {
            return mallRep.GetList(city: city, name: name, pageIndex: pageindex, pageSize: pagesize);
        }

        /// <summary>
        /// 根据ID查询商场
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Mc.Mall.GeneralEntity.Mall GetMallByID(long id)
        {
            return mallRep.Get(id);
        }

        /// <summary>
        /// 根据ID集合查询查找商场
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetMallListByIDList(List<long> idList)
        {
            return mallRep.GetListByIds(idList);
        }

        public List<Mall.GeneralEntity.Mall> GetAll()
        {
            return mallRep.GetAll();
        }
    }
}