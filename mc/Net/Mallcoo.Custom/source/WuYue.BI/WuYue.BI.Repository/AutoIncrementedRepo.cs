using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Entity;
using WuYue.BI.Repository.Mongo;

namespace WuYue.BI.Repository
{
    public class AutoIncrementedRepo : WuYueBIBaseRepository_Mongo<AutoIncremented, string>
    {
    }
}
