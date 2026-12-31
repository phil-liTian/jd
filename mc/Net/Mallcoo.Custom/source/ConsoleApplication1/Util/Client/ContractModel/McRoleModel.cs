using System;
using System.Collections.Generic;
using System.Text;

namespace MallCoo.CustomApi.Helper.MPUser.ContractModel
{
    //
    // 摘要:
    //     猫酷角色
    public class McRoleModel
    {
        //
        // 摘要:
        //     角色ID
        public long ID { get; set; }
        //
        // 摘要:
        //     角色名称
        public string Name { get; set; }
        //
        // 摘要:
        //     角色类型
        public int RoleType { get; set; }
        //
        // 摘要:
        //     描述
        public string Desc { get; set; }
        //
        // 摘要:
        //     所在商场ID
        public long? MallID { get; set; }
        //
        // 摘要:
        //     所在集团ID
        public long? MallGroupID { get; set; }
    }
}
