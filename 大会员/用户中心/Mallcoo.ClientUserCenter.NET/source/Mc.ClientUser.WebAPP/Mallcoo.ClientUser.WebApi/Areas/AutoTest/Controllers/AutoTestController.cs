using Mc.ClientUser.API.Repository;
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Mc.ClientUser.API.HostCore.Areas.AutoTest.Controllers
{
    [ApiController]
    [Route("AutoTest/[controller]/[action]")]
    public class AutoTestController : BasicApiController
    {
        public static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        public static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        public static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        /// <summary>
        /// 切换开卡模式
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> ChangeOpenCardMode(int mode)
        {
            long mallID = 0;
            if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "0")
            {
                mallID = 10030;
            }
            else if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "1")
            {
                mallID = 10216;
            }
            else if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "2")
            {
                mallID = 10216;
            }

            string modelStr = "";
            if (mode == 1)
            {
                await mallCardSettingRepo.UpdateOneAsync(t => t.MallID == mallID, MallCardSettingRepo.Update.Set("IsRegisterOpenCard", false).Set("IsOpenCard", true));
                modelStr = "注册不开卡";
            }
            else if (mode == 2)
            {
                await mallCardSettingRepo.UpdateOneAsync(t => t.MallID == mallID, MallCardSettingRepo.Update.Set("IsRegisterOpenCard", true).Set("IsOpenCard", true));
                modelStr = "注册即开卡（开新卡）";
            }
            else if (mode == 3)
            {
                await mallCardSettingRepo.UpdateOneAsync(t => t.MallID == mallID, MallCardSettingRepo.Update.Set("IsRegisterOpenCard", true).Set("IsOpenCard", true).Set("IsBingMallCard", true));
                modelStr = "注册即开卡（绑卡）";
            }
            return string.Format("切换到{0}模式", modelStr);
        }
        /// <summary>
        /// 清除绑卡数据(model:1 注册绑卡卡，model：2 绑卡)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> BingCardClear(int model,string mobile)
        {
            long mallID = 0;
            //string mobile = "";
            if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "0")
            {
                mallID = 10030;
                //mobile = "13141111075";
            }
            else if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "1")
            {
                mallID = 10216;
                //mobile = "13141111013";
            }
            else if (Mc.ClientUser.API.HostCore.Lib.Config.EnvironmentType == "2")
            {
                mallID = 10216;
                //mobile = "13141111013";
            }
            if (string.IsNullOrWhiteSpace(mobile))//如果参数为空，则默认值
            {
                mobile = "13622222222";
            }

            if (model == 1)
            {
                var user = await userRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Mall.Enum.Status.Normal);
                if(user!=null)
                {
                    await userRepo.DeleteOneAsync(t => t.ID == user.ID);
                }
                await addMemberRepo.DeleteOneAsync(t => t.MallID == mallID && t.Mobile == mobile);
                await mallCardRepo.DeleteOneAsync(t => t.MallID == mallID && t.Mobile == mobile);
            }
            else if (model == 2)
            {
                await addMemberRepo.DeleteOneAsync(t => t.MallID == mallID && t.Mobile == mobile);
                await mallCardRepo.DeleteOneAsync(t => t.MallID == mallID && t.Mobile == mobile);
            }

            return "清除完成";
        }
    }
}
