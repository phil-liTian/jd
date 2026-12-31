using MallCoo.CustomApi.Helper.Base;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MallCoo.CustomApi.Helper.MPUser.ContractModel
{
    public class InsertUserRoleRequest : BaseRequest
    {

        //
        // 摘要:
        //     项目ID
        public long ProjectConfigID { get; set; }
        //
        // 摘要:
        //     第三方角色代码
        public string ThirdRoleID { get; set; }
        //
        // 摘要:
        //     第三方角色名称
        public string ThirdRoleName { get; set; }
        //
        // 摘要:
        //     猫酷角色列表
        public List<long> McRoleIdList { get; set; }
    }

    public class DeleteUserRoleRequest : BaseRequest
    {

        //
        // 摘要:
        //     项目ID
        public long ProjectConfigID { get; set; }
        //
        // 摘要:
        //     第三方角色代码
        public string ThirdRoleID { get; set; }
    }
}
