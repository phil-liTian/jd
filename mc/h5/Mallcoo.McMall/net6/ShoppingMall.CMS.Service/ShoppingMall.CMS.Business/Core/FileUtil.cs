using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Core
{
    /// <summary>
    /// 文件操作帮助类
    /// </summary>
    public class FileUtil
    {
        /// <summary>
        /// 删除指定目录文件
        /// </summary>
        /// <param name="filePath"></param>
        public static void Delete(string filePath)
        {
            if (!Directory.Exists(filePath))
            {
                return;
            }

            //删除临时目录
            System.IO.Directory.Delete(filePath, true);
        }
    }
}
