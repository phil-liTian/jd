using System.Collections.Generic;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.WebSite.Core;

namespace Mc.Incentive.MP.WebSite.Areas.Group.Models
{
    public class IncentiveListViewModel
    {
        public bool HasData() => List != null && List.Count > 0;
        public List<IncentiveBaseRule> List { get; set; }
        public string AjaxPager { get; set; }

        public List<string> Permissions { get; set; } = new List<string>();

        /// <summary>
        /// 满赠编辑权限
        /// </summary>
        /// <returns></returns>
        public bool HasPermissionForEdit() => Permissions.Contains(nameof(PermissionList.Group_Incentive_Edit));

        /// <summary>
        /// 参与记录权限
        /// </summary>
        /// <returns></returns>
        public bool HasPermissionForJoinRecord() => Permissions.Contains(nameof(PermissionList.Group_Incentive_JoinRecord));

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <returns></returns>
        public bool HasPermissionForDeleted() => Permissions.Contains(nameof(PermissionList.Group_Incentive_Del));
    }
}