using Mc.Mall.Entity;
using Mc.Mall.Service.UnitTest.Utils.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Common
{
    /// <summary>
    /// 商场业态
    /// </summary>
    public class MallCategoryTestBiz
    {
        /// <summary>
        /// 获取业态列表
        /// </summary>
        public static void GetCommercialList()
        {
            //业态列表
            Func<List<Mc.Mall.Entity.MallCategory>> GetCommercialList = () =>
            {
                var list = new List<MallCategory>() {
                        new MallCategory
                        {
                            Code = 1,
                            Name = "娱乐",
                            Color = "FFFFFF",
                            Level=1,
                            ParentID=0
                        },
                        new MallCategory
                        {
                            Code = 101,
                            Name = "电影",
                            Color = "FFFFFF",
                            Level=2,
                            ParentID=1
                        }
                    };

                return list;
            };

            MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.MallCategory, long>.GetListByExpressionAsync(GetCommercialList);
        }

        /// <summary>
        /// 获取一级业态
        /// </summary>
        public static void GetCommercial()
        {
            //一级业态
            Func<Mc.Mall.Entity.MallCategory> GetCommercial = () =>
            {
                var mallCategory = new MallCategory
                {
                    Code = 1,
                    Name = "娱乐",
                    Color = "FFFFFF"
                };

                return mallCategory;
            };

            MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.MallCategory, long>.GetByExpressionAsync(GetCommercial);
        }


        /// <summary>
        /// 获取二级业态
        /// </summary>
        public static void GetSubCommercial()
        {
            //二级业态
            Func<Mc.Mall.Entity.MallCategory> GetSubCommercial = () =>
            {
                var mallCategory = new MallCategory
                {
                    Code = 101,
                    Name = "电影",
                    Color = "FFFFFF"
                };

                return mallCategory;
            };

            MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.MallCategory, long>.GetByExpressionAsync(GetSubCommercial);
        }

    }
}
