using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.DomainModel
{
    public class ReturnPermissionModel
    {
        public List<Permission> GroupPermissionList { get; set; }

        public List<Permission> PermissionList { get; set; }

        public int SiteID { get; set; }

        /// <summary>
        /// 名称 
        /// </summary>
        public string SiteName { get; set; }

        public ReturnPermissionModel()
        {
            PermissionList = new List<Permission>();
            GroupPermissionList = new List<Permission>();
        }
    }
}
