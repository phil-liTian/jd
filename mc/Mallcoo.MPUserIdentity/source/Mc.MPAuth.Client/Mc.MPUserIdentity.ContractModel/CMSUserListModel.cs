using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 返回用户数据
    /// </summary>
    public class CMSUserListModel
    {
        /// <summary>
        /// 用户集合
        /// </summary>
       public List<CMSUserSModel> CmsUserModelList { get; set; }

        /// <summary>
        /// 返回数据条数
        /// </summary>
       public long Count { get; set; }


       public CMSUserListModel()
       {
           CmsUserModelList = new List<CMSUserSModel>();
           Count = 0;
       }

    }
}
