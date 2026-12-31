using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MallCardUpDeCenter
{
    public abstract class MallCardUpDeSuper
    {
        public abstract Task<MallCardUpDeModel> Handling(long mallID, long userID,GradeChangeRule gradeChangeRule);
    }
}
