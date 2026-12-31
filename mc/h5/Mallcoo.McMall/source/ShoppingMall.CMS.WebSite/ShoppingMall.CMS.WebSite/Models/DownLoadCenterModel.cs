using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    ///  下载中心视图模型
    /// </summary>
    public class DownLoadCenterModel
    {
      /// <summary>
      /// 下载中心领域
      /// </summary>
        public DownLoadDomin DownLoadDomin { get; set; }
        
        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DownLoadCenterModel()
        {
            this.DownLoadDomin = new DownLoadDomin();
        }
    }
}