using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Model
{

    public class ThirdUserModel
    {
        public int ID { get; set; } = 0;
        public string AccountName { get; set; }
        public string RealName { get; set; }
        public string Mobile { get; set; }
        public int AccountType { get; set; } = 2;
        public List<Malllist> MallList { get; set; }
        public List<Rolelist> RoleList { get; set; }
        public int GroupID { get; set; }
        public int PrjID { get; set; }
    }

    public class Malllist
    {
        public int MallID { get; set; }
        public string MallName { get; set; }
    }

    public class Rolelist
    {
        public int MallID { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Desc { get; set; }
        public int RoleType { get; set; }
    }

}
