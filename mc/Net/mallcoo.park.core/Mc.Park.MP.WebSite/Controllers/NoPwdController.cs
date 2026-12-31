using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.Enum;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class NoPwdController : BaseController
    {
        //private static MallRepo _mallService = RepositoryContainer.Resolve<MallRepo>();
        private static MallPayChannelRepo mallPayChannelRepo = RepositoryContainer.Resolve<MallPayChannelRepo>();
        private static MallPayChannelOrderRepo mallPayChannelOrderRepo = RepositoryContainer.Resolve<MallPayChannelOrderRepo>();

        [CheckPermission(ParkPermission.DiscountManage)]
        public ActionResult Index()
        {
            List<MallInfoModel> mallList = new List<MallInfoModel>();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
            {
                var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { });
                mallList = temp.Data;
            }
            else
            {
                var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { MallIDList = Identity.CMSUser.MallIDList });
                mallList = temp.Data;
            }
            ViewBag.MallList = mallList;
            return View();
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> ListView(long? mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<long> mallList = null;
            if (mallID.HasValue && mallID.Value != 0)
            {
                mallList = new List<long>() { mallID.Value };
            }
            else
            {
                if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                {
                    var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { });
                    mallList = temp.Data.Select(x => x.MallID).ToList();
                }
                else
                {
                    var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { MallIDList = Identity.CMSUser.MallIDList });
                    mallList = temp.Data.Select(x => x.MallID).ToList();
                }
            }
            var tupleItem = await mallPayChannelOrderRepo.GetList(mallList, 0, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> ChannelView(string id)
        {
            var model = await mallPayChannelOrderRepo.GetAsync(x => x.ID == id && !x.IsDel);
            if(model != null && model.AuthOrders.Count > 0)
            {
                ViewBag.list = model.AuthOrders.OrderBy(x => x.pos).ToList();
            }
            return View();
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<ActionResult> ChangeParkStatus(string id, bool isDel)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Json(new { success = false, message = "请正确选择" });
            }

            var model = await mallPayChannelOrderRepo.GetAsync(x=>x.ID == id && !x.IsDel);
            if(model != null)
            {
                await mallPayChannelOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID
                    , x => x.Set(m => m.UpdateTime, DateTime.Now)
                    .Set(m => m.UpdatorID, Identity.CMSUser.ID)
                    .Set(m => m.Updator, Identity.CMSUser.Name)
                    .Set(m => m.IsDel, isDel)
                    , writeConcern: WriteConcern.Acknowledged);
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = "刷新后重新操作" });
            }
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> AddMallNoPwd()
        {
            List<MallInfoModel> mallList = new List<MallInfoModel>();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
            {
                var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { });
                mallList = temp.Data;
            }
            else
            {
                var temp = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest() { MallIDList = Identity.CMSUser.MallIDList });
                mallList = temp.Data;
            }
            ViewBag.MallList = mallList;

            List<AuthOrderModel> rList = new List<AuthOrderModel>();
            string ID = string.Empty;
            try
            {
                var list = await mallPayChannelOrderRepo.GetListAsync(x => x.type == 1 && !x.IsDel);
                var listContent = await mallPayChannelRepo.GetListAsync(x => !x.IsDel);

                if (list?.Count > 0)
                {
                    list[0].AuthOrders.ForEach(y =>
                    {
                        var item = listContent.Where(x => x.ID == y.ID).FirstOrDefault();
                        if (item != null)
                        {
                            rList.Add(new AuthOrderModel()
                            {
                                Name = item.Name,
                                ID = item.ID,
                                pos = y.pos
                            });
                            listContent.Remove(item);
                        }
                    });
                    ID = list[0].ID;
                }
                if (listContent.Count > 0)
                {
                    var pos = rList.Count > 0 ? rList.Max(x => x.pos) : 0;
                    foreach (var item in listContent.OrderBy(x => x.CreateTime))
                    {
                        rList.Add(new AuthOrderModel()
                        {
                            Name = item.Name,
                            ID = item.ID,
                            pos = ++pos
                        });
                    }
                }
            }
            catch (Exception ex)
            {
            }

            ViewBag.ID = ID;
            ViewBag.list = rList.OrderBy(x => x.pos).ToList();

            return View();
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public ActionResult ChannelEdit()
        {
            return View();
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<ActionResult> GetChannelList()
        {
            List<MallPayChannel> list = new List<MallPayChannel>();

            try
            {
                list = await mallPayChannelRepo.GetListAsync(x => !x.IsDel);

            }catch(Exception ex) { }

            return Json( new{ data = JsonConvert.SerializeObject(list) } );
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> GetChannelListNew()
        {
            List<MallPayChannel> list = new List<MallPayChannel>();

            try
            {
               ViewBag.list = await mallPayChannelRepo.GetListAsync(x => !x.IsDel);

            }
            catch (Exception ex) { }
            return View();
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> DoChannelEdit(List<MallPayChannel> list)
        {
            StringBuilder sbStr = new StringBuilder();
            try
            {
                if (list != null && list.Count > 0)
                {
                    var listAdd = list.Where(x => x.ID == "" || x.ID == null || x.ID == "0").ToList();
                    var listEdit = list.Where(x => x.ID != "" && x.ID != null && x.ID != "0");
                    foreach(var item in listEdit)
                    {
                        var oldItem = await mallPayChannelRepo.GetAsync(item.ID);

                        if (item.Auth == AuthChannel.NoChannel)
                        {
                            sbStr.AppendFormat("{0}Auth有误", item.Name);
                            return Json(new
                            {
                                success = false,
                                err = sbStr.ToString()
                            });
                        }
                        else
                        {
                            await mallPayChannelRepo.FindOneAndUpdateAsync(x => x.ID == item.ID
                                , x => x.Set(m => m.IsDel, item.IsDel)
                                .Set(m => m.Name, item.Name)
                                .Set(m => m.Desc, item.Desc)
                                .Set(m => m.Auth, item.Auth)
                                .Set(m => m.UpdateTime, DateTime.Now)
                                .Set(m => m.UpdatorID, Identity.CMSUser.ID)
                                .Set(m => m.Updator, Identity.CMSUser.Name)
                                , writeConcern: WriteConcern.Acknowledged);

                            //await mallPayChannelRepo.FindOneAndUpdateAsync(x => x.ID == item.ID
                            //   , x => x.Set(m => m.IsDel, item.IsDel)
                            //   .Set(m => m.Name, item.Name)
                            //   .Set(m => m.Desc, item.Desc)
                            //   .Set(m => m.UpdateTime, DateTime.Now)
                            //   .Set(m => m.UpdatorID, Identity.CMSUser.ID)
                            //   .Set(m => m.Updator, Identity.CMSUser.Name)
                            //   , writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                    if(listAdd.Count > 0)
                    {
                        listAdd.ForEach(x =>
                        {
                            if (x.Auth == AuthChannel.NoChannel)
                            {
                                sbStr.AppendFormat("{0}Auth有误", x.Name);
                                return;
                            }
                            x.ID = "";
                            x.Updator = Identity.CMSUser.Name;
                            x.UpdateTime = DateTime.Now;
                            x.UpdatorID = Identity.CMSUser.ID;
                            x.Creater = Identity.CMSUser.Name;
                            x.CreateTime = DateTime.Now;
                            x.CreateID = Identity.CMSUser.ID;
                        });
                        if(sbStr.Length > 0)
                        {
                            return Json(new
                            {
                                success = false,
                                err = sbStr.ToString()
                            });
                        }
                        await mallPayChannelRepo.InsertBatchAsync(listAdd);

                        await ChannelEditPost(listAdd);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true,
                sbStr = sbStr.ToString()
            });
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> ChannelEditPost(List<MallPayChannel> listAdd)
        {
            StringBuilder sbStr = new StringBuilder();
            try
            {
                if (listAdd != null && listAdd.Count > 0)
                {
                    //顺序表里加最新的追加到后面
                    var listOrder = await mallPayChannelOrderRepo.GetListAsync();
                    foreach (var item in listOrder)
                    {
                        List<AuthOrder> listT = new List<AuthOrder>();
                        long tempPos = (long)item.AuthOrders.Count + 1;
                        listAdd.ForEach(x =>
                        {
                            if (item.AuthOrders.Where(y => y.Name == x.Name).FirstOrDefault() == null)
                            {
                                listT.Add(new AuthOrder()
                                {
                                    ID = x.ID,
                                    Name = x.Name,
                                    pos = tempPos++
                                });
                            }
                        });
                        item.AuthOrders.AddRange(listT);

                        await mallPayChannelOrderRepo.FindOneAndUpdateAsync(x => x.ID == item.ID
                            , x => x.Set(m => m.AuthOrders, item.AuthOrders)
                            .Set(m => m.UpdateTime, DateTime.Now)
                            .Set(m => m.UpdatorID, Identity.CMSUser.ID)
                            .Set(m => m.Updator, Identity.CMSUser.Name)
                            , writeConcern: WriteConcern.Acknowledged);
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }

            return Json(new
            {
                success = true,
                sbStr = sbStr.ToString()
            });
        }
        [CheckPermission(ParkPermission.DiscountManage)]
        public async Task<ActionResult> ChannelOrder()
        {
            List<AuthOrderModel> rList = new List<AuthOrderModel>();
            string ID = string.Empty;
            try
            {
                var list = await mallPayChannelOrderRepo.GetListAsync(x => x.type == 1 && !x.IsDel);
                var listContent = await mallPayChannelRepo.GetListAsync(x => !x.IsDel);

                if (list?.Count > 0)
                {
                    list[0].AuthOrders.ForEach(y =>
                    {
                        var item = listContent.Where(x => x.ID == y.ID).FirstOrDefault();
                        if (item != null)
                        {
                            rList.Add(new AuthOrderModel()
                            {
                                Name = item.Name,
                                ID = item.ID,
                                pos = y.pos
                            });
                            listContent.Remove(item);
                        }
                    });
                    ID = list[0].ID;
                }
                if(listContent.Count > 0)
                {
                    var pos = rList.Count > 0 ? rList.Max(x => x.pos) : 0;
                    foreach (var item in listContent.OrderBy(x => x.CreateTime))
                    {
                        rList.Add(new AuthOrderModel()
                        {
                            Name = item.Name,
                            ID = item.ID,
                            pos = ++pos
                        });
                    }
                }
            }
            catch (Exception ex)
            {
            }

            ViewBag.ID = ID;
            ViewBag.list = rList.OrderBy(x => x.pos).ToList();

            return View();
        }

        [CheckPermission(ParkPermission.DiscountManage)]
        [HttpPost]
        public async Task<ActionResult> DoMallCooEdit(MallPayChannelOrder model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(model.ID))
                {
                    var oldItem = await mallPayChannelOrderRepo.GetAsync(model.ID);
                    await mallPayChannelOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID
                     , x => x.Set(m => m.UpdateTime, DateTime.Now)
                     .Set(m => m.UpdatorID, Identity.CMSUser.ID)
                     .Set(m => m.Updator, Identity.CMSUser.Name)
                     .Set(m => m.AuthOrders, model.AuthOrders)
                     , writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    if(model.MallID > 0)
                    {
                        var oldItem = await mallPayChannelOrderRepo.GetAsync(x => x.MallID == model.MallID && !x.IsDel);
                        if(oldItem != null)
                        {
                            return Json(new { succes = false, message = "该商场配置已存在，请添加其他商场" });
                        }
                    }

                    model.Creater = Identity.CMSUser.Name;
                    model.CreateTime = DateTime.Now;
                    model.CreateID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    await mallPayChannelOrderRepo.InsertAsync(model);
                }
            }
            catch (Exception ex)
            {
                return Json(new { succes = false, message = ex.Message });
            }
            return Json(new { success = true });
        }



    }
}