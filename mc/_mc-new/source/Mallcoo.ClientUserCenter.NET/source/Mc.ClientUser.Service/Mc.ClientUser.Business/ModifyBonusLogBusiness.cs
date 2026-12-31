using Mc.ClientUser.App.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.App.Business
{
    public static class ModifyBonusLogBusiness
    {
        public static ModifyBonusLogRepo userTokenRepo = new ModifyBonusLogRepo();
        /// <summary>
        /// 积分变动日志
        /// </summary>
        /// <param name="bonus"></param>
        /// <param name="userAction"></param>
        /// <param name="userRight"></param>
        /// <param name="password"></param>
        /// <param name="mallCard"></param>
        /// <param name="err"></param>
        /// <param name="logNo"></param>
        public static async Task AddModifyBonusLog(long mallID, long userID, double bonus, UserActionType? userAction, string err, string logNo, string remark)
        {

            ModifyBonusLog modifyBonusLog = new ModifyBonusLog();
            modifyBonusLog.MallID = mallID;
            modifyBonusLog.UID = userID;
            modifyBonusLog.LogNo = logNo;
            modifyBonusLog.bonus = bonus;
            modifyBonusLog.CreateTime = DateTime.Now;
            modifyBonusLog.Desc = string.Format("积分调整 用户id:{0},密码:{1},积分:{2},积分动作:{3}；备注:{5}",
                userID, bonus, userAction.Value, remark);
            modifyBonusLog.Error = err;
            await userTokenRepo.InsertAsync(modifyBonusLog);

        }
    }
}
