using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class DistributerRepository : ShoppingMallBaseRepository_Mongo<Distributer, long>
    {
       /// <summary>
       /// 根据分销员编号获取分销员信息
       /// </summary>
       /// <param name="DistributerNoList"></param>
       /// <returns></returns>
        public List<Distributer> GetDistributerByNo(List<string> DistributerNoList)
        {
            return base.GetList(x => DistributerNoList.Contains(x.DistributerNo));
        }

       
    }
}
