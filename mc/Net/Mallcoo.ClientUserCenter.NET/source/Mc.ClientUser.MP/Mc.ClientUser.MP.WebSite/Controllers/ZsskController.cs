using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.ESRepository;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.Business.DataDict;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using System.Data;
using System.Text;
using System.Web;
using static Google.Protobuf.WellKnownTypes.Field.Types;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ZsskController : BaseController
    {
        #region 实例化仓储
        MallCardSettingRepo mallCardSettingRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardSettingRepo>();
		MallRepo mallRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>();
		MallCardRepo mallCardRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardRepo>();
		UserRepo userRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserRepo>();
        ProjectConfigRepo projectConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<ProjectConfigRepo>();
        UserOneIDMapRepo userOneIDMapRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserOneIDMapRepo>();
        #endregion

        /// <summary>
		/// OneUserID绑定列表
		/// </summary>
		/// <returns></returns>
		[CheckPermission(PermissionList.UserList)]
        public ActionResult OneUserIDList()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 猫酷会员-数据列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserList)]
        public async Task<ActionResult> OneUserIDListView(long mallid, long? userId,  string oneUserId, DateTime? createTimeStart, DateTime? createTimeEnd,string mobile, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = Identity.MallID;
            if (mallid == 0)
            {
                return View();
            }
            List<long> mallids = new List<long>();
            var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallid) && x.Status == Status.Normal);
            if (projectconfig == null || projectconfig.IDList == null || projectconfig.IDList.Count == 0)
            {
                return View();
            }
            //获取CMSUser信息
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            mallids = projectconfig.IDList;

            //如果手机号查询，先根据手机号查到用户
            if (string.IsNullOrEmpty(mobile) == false) { 
                var user = await userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Mobile == mobile && t.Status != Status.Deleted, sortExp: t => t.Status, sortType: SortType.Descending);
                if (user == null)
                {
                    //如果通过手机号查不到用户，则空返回
                    return View();
                }
                if (userId.HasValue == false || userId.Value <= 0)
                {
                    //如果未传入userId查询时，则将根据手机号查到的user.ID作为查询条件
                    userId = user.ID;
                }
                else if (user.ID!= userId)
                {
                    //如果根据手机号查询到的user.ID 不等于 入参传入的userId时，则空返回
                    return View();
                }

            }

            Tuple<List<UserOneIDMap>, long> data = await userOneIDMapRepo.GetTupleList(mallids, oneUserId, createTimeStart, createTimeEnd, userId, pageIndex, pageSize);
          
            List< UserOneIDMapModel > list=new List<UserOneIDMapModel>();
            if(data.Item1!=null && data.Item1.Count > 0)
            {
                var userIds = data.Item1.Select(x => x.UID).Distinct().ToList();
                var userList =await userRepo.GetListAsync(x => userIds.Contains(x.ID));
                foreach(var item in data.Item1)
                {
                    UserOneIDMapModel model = new UserOneIDMapModel();
                    model.UID = item.UID;
                    model.OneID = item.OneID;
                    model.CreateTime = item.CreateTime;
                    model.Mobile = "";

                    var user = userList.FirstOrDefault(x => x.ID == item.UID);
                    if (user != null)
                    {
                        model.Mobile = user.Mobile;
                    }
                    list.Add(model);

                }

            }


            //var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
           
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

    }

    #region 自定义对象
    public class UserOneIDMapModel
    {
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// OneID
        /// </summary>
        public string OneID { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

    }
    #endregion
}