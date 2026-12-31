using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 分类 帮助类
    /// </summary>
    public class CategoryHelper
    {
        /// <summary>
        /// 将 商品分类集合 中的 分类名称按照要求组合成字符串
        /// </summary>
        /// <param name="customerCategorieList"></param>
        /// <returns>分类名称</returns>
        private static string GetNames(IEnumerable<CustomerCategory> customerCategorieList)
        {
            if (customerCategorieList == null || customerCategorieList.Count() == 0)
            {
                return string.Empty;
            }

            var nameArray = customerCategorieList.Select(x => x.Name).ToArray();
            return string.Join("；", nameArray);
        }

        /// <summary>
        /// 获取指定商品分类 的 父级/子级 分类名称
        /// </summary>
        /// <param name="isParent">是否为父级分类</param>
        /// <param name="ccID">当前分类ID</param>
        /// <param name="parentCCID">当前分类的父级分类ID</param>
        /// <param name="ParentCCList">父级分类集合</param>
        /// <param name="childrenCCList">子级分类集合</param>
        /// <returns>分类名称</returns>
        public static string GetNames(bool isParent, long ccID, long parentCCID
            , IEnumerable<CustomerCategory> ParentCCList, IEnumerable<CustomerCategory> childrenCCList)
        {
            IEnumerable<CustomerCategory> reList = null;
            //一级分类列表，则获取其下的所有二级分类
            if (isParent)
            {
                if (childrenCCList != null)
                {
                    reList = childrenCCList.Where(x => ccID == x.ParentID);
                }
            }
            else   //二级分类列表，则获取其对应的一级分类
            {
                if (ParentCCList != null)
                {
                    reList = ParentCCList.Where(x => parentCCID == x.ID);
                }
            }
            return GetNames(reList);
        }
    }
}
