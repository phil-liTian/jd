using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity.Control;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Mp.Repository.lite;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service
{
    public class PermissionControlService
    {
        #region init
        private PermissionControlRepository permissionControlRepository = GlobalAppContext.ServiceProvider.GetRequiredService<PermissionControlRepository>();
        #endregion
        /// <summary>
        /// 获取发布权限详情
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appType"></param>
        /// <param name="eventType"></param>
        /// <returns></returns>
        public async Task<List<string>> getReleasePermission(long miniAppid, int miniAppType)
        {
            var list = await permissionControlRepository.getPermissionControl(miniAppid, miniAppType, MiniAppEventType.Release);
            if (list != null && list.Count() > 0)
            {
                return list.SelectMany(x => x.Users).Distinct().ToList();
            }
            return new List<string>();
        }

        /// <summary>
        /// 给某个用户添加发布权限
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string, List<string>>> addReleasePermissionUser(long miniAppid, int miniAppType, string userName, string updator)
        {
            long id = 0;
            var list = await permissionControlRepository.getPermissionControl(miniAppid, miniAppType, MiniAppEventType.Release);
            List<string> users = new List<string>();
            if (list != null && list.Count() > 0)
            {
                users=list.SelectMany(x => x.Users).Distinct().ToList();
                foreach (var item in list)
                {
                    if (item.Users.Exists(x=>x.Equals(userName))) {
                        return new Tuple<bool, string, List<string>>(false,"该用户已有发布权限",users);
                    }
                    if (item.EventType.Count()==1) {
                        id = item.ID;
                    }
                }
            }
            if (id == 0)
            {
                PermissionControl control = new PermissionControl()
                {
                    MiniAppId=miniAppid,
                    MiniAppType=miniAppType,
                    Users=new List<string>() { userName},
                    EventType=new List<MiniAppEventType> {MiniAppEventType.Release },
                    CreateTime = DateTime.Now,
                    Creator = updator,
                    Updator = updator,
                };
                await permissionControlRepository.addOne(control);
            }
            else 
            {
                var control=await permissionControlRepository.addUser(id, userName, updator);
                if (control==null) {
                    return new Tuple<bool, string, List<string>>(false, "添加失败", users);
                }
            }
            users.Add(userName);
            return new Tuple<bool, string, List<string>>(true, "添加成功", users.Distinct().ToList());
        }

        /// <summary>
        /// 删除某
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appType"></param>
        /// <param name="userName"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string, List<string>>> removeReleasePermissionUser(long miniAppid, int miniAppType, string userName, string updator) 
        {
            var list = await permissionControlRepository.getPermissionControl(miniAppid, miniAppType, MiniAppEventType.Release);
            List<string> users = new List<string>();
            if (list != null && list.Count() > 0)
            {
                users = list.SelectMany(x => x.Users).Distinct().ToList();
                foreach (var item in list)
                {
                    if (item.EventType.Count() == 1)
                    {
                        if (item.Users.Exists(x => x.Equals(userName)))
                        {
                            var control = await permissionControlRepository.removeUser(item.ID, userName, updator);
                            if (control == null)
                            {
                                return new Tuple<bool, string, List<string>>(false, "删除失败", users);
                            }
                        }
                       
                    }
                }
            }
            users = users.Distinct().ToList();
            users.Remove(userName);
            return new Tuple<bool, string, List<string>>(true, "添加失败", users.Distinct().ToList());
        }

        /// <summary>
        /// 删除所有
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appType"></param>
        /// <param name="userName"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> removeReleasePermissionAll(long miniAppid, int miniAppType, string updator)
        {
            var list = await permissionControlRepository.getPermissionControl(miniAppid, miniAppType, MiniAppEventType.Release);
            if (list != null && list.Count() > 0)
            {
                foreach (var item in list)
                {
                    var control = await permissionControlRepository.removeAll(item.ID, updator);
                    if (control == null)
                    {
                        return new Tuple<bool, string>(false, "删除失败");
                    }
                }
            }
            return new Tuple<bool, string>(true, "删除成功");
        }
    }
}
