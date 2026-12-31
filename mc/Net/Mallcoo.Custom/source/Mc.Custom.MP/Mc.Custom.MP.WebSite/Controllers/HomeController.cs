using Mc.Custom.Entity;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        #region 定制模块维护
        /// <summary>
        /// 定制功能列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomModuleList)]
        public ActionResult List()
        {
            return View();
        }


        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(string keyword, string description, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await CustomModuleBusiness.GetMopduleList(keyword, description, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> EditModule(long? id)
        {
            var module = new CustomModule();
            if (id.HasValue && id.Value > 0)
            {
                module = await CustomModuleBusiness.GetModuleById(id.Value);
            }
            return View(module);
        }


        public async Task<JsonResult> DoModuleEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<CustomModule>(formData);

                    if (model.ID > 0)//编辑
                    {
                        var module = await CustomModuleBusiness.GetModuleById(model.ID);
                        if (module == null)
                        {
                            return Json(new { success = flag, err = "编辑的模块不存在" });
                        }

                        module.Name = model.Name;
                        module.Order = model.Order;
                        module.Url = model.Url;
                        module.Description = model.Description;
                        module.Icon = model.Icon;
                        module.UpdateTime = DateTime.Now;
                        module.UpdatorID = Identity.CMSUser.ID;
                        module.Updator = Identity.CMSUser.Name;

                        await CustomModuleBusiness.Update(module);
                        flag = true;
                    }
                    else//新增
                    {
                        model.Status = Mall.Enum.Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;

                        await CustomModuleBusiness.Insert(model);
                        flag = true;
                    }
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateModuleStatus(long id, int status)
        {
            var keyword = await CustomModuleBusiness.GetModuleById(id);
            if (keyword == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            keyword.UpdatorID = Identity.CMSUser.ID;
            keyword.Updator = Identity.CMSUser.Name;
            keyword.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                keyword.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                keyword.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                keyword.IsDel = true;
            }
            await CustomModuleBusiness.UpdateModuleStatus(keyword);
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.GrantModule)]
        public async Task<ActionResult> GrantList()
        {
            ViewBag.Groups = await Mc.Mall.Client.APIClient.GetInstance.GetAllGroupMallListAsync(new Mall.Service.ContractModel.AllGroupMallRequest());
            ViewBag.MallList = await CommonCacheUtil.GetMallList(new List<long>());
            var moduleList = await CustomModuleBusiness.GetModuleList();
            return View(moduleList);
        }
        /// <summary>
        /// 集团下多商场选择
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> GrantGroupMall(long mallID = 0)
        {

            var groupModel = await Mc.Mall.Client.APIClient.GetInstance.GetAllGroupMallListAsync(new Mall.Service.ContractModel.AllGroupMallRequest());
            ViewBag.Groups = groupModel;
            ViewBag.MallID = mallID;
            var moduleList = await CustomModuleBusiness.GetModuleList();
            return View(moduleList);
        }

        public async Task<JsonResult> SaveGroupMallModule(List<MallInfoModel> mallList, List<MallModule> Funcs)
        {
            if (mallList.Count > 0)
            {
                foreach (var item in mallList)
                {
                    await SaveMallModule2(item.MallID, item.MallName, Funcs);
                }
                return JsonResult(new { success = true });
            }
            else
                return JsonResult("");
        }

        public async Task<JsonResult> SaveMallModule2(long MallID, string MallName, List<MallModule> Funcs)
        {
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(MallID);
            if (mallModule != null)
            {
                if (Funcs != null)
                {
                    var modules = await CustomModuleBusiness.GetModulesByIds(Funcs.Select(x => x.ID).ToArray());
                    if (mallModule.MallModuleList == null || mallModule.MallModuleList.Count == 0)
                    {
                        mallModule.MallModuleList = new List<MallModule>();
                        mallModule.MallModuleList = modules.Select(e =>
                        {
                            var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                            var keep = src != null && src.KeepUrlOriginalCase;
                            return new MallModule
                            {
                                ID = e.ID,
                                Description = e.Description,
                                Icon = e.Icon,
                                Name = e.Name,
                                Order = e.Order,
                                KeepUrlOriginalCase = keep,
                                Url = (keep ? e.Url : e.Url.ToLower()).Replace("{mallid}", MallID.ToString()).Replace("{MallID}", MallID.ToString()),
                                FuncList = src?.FuncList
                            };
                        }).ToList();
                    }
                    else
                    {
                        var insertMallModuleList = new List<MallModule>();
                        foreach (var e in modules)
                        {
                            if (!mallModule.MallModuleList.Exists(module => module.ID == e.ID))
                            {
                                var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                                var keep = src != null && src.KeepUrlOriginalCase;
                                insertMallModuleList.Add(new MallModule
                                {
                                    ID = e.ID,
                                    Description = e.Description,
                                    Icon = e.Icon,
                                    Name = e.Name,
                                    Order = e.Order,
                                    KeepUrlOriginalCase = keep,
                                    Url = (keep ? e.Url : e.Url.ToLower()).Replace("{mallid}", MallID.ToString()).Replace("{MallID}", MallID.ToString()),
                                    FuncList = src?.FuncList
                                });
                            }
                            else
                            {
                                // 已存在的模块：同步更新"保持URL原始大小写"开关
                                var existed = mallModule.MallModuleList.First(module => module.ID == e.ID);
                                var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                                if (src != null)
                                {
                                    existed.KeepUrlOriginalCase = src.KeepUrlOriginalCase;
                                }
                            }
                        }
                        mallModule.MallModuleList.AddRange(insertMallModuleList);
                    }
                }
                mallModule.UpdateTime = DateTime.Now;
                mallModule.UpdatorID = Identity.CMSUser.ID;
                mallModule.Updator = Identity.CMSUser.Name;
                await CustomModuleBusiness.UpdateMallModule(mallModule);
            }
            else if (Funcs != null)
            {
                var modules = await CustomModuleBusiness.GetModulesByIds(Funcs.Select(x => x.ID).ToArray());
                mallModule = new MallCustomModule
                {
                    MallID = MallID,
                    MallName = MallName,
                    UpdateTime = DateTime.Now,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name,
                    MallModuleList = modules.Select(e =>
                    {
                        var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                        var keep = src != null && src.KeepUrlOriginalCase;
                        return new MallModule
                        {
                            ID = e.ID,
                            Description = e.Description,
                            Icon = e.Icon,
                            Name = e.Name,
                            Order = e.Order,
                            KeepUrlOriginalCase = keep,
                            Url = (keep ? e.Url : e.Url.ToLower()).Replace("{mallid}", MallID.ToString()).Replace("{MallID}", MallID.ToString()),
                            FuncList = src?.FuncList
                        };
                    }).ToList()
                };
                await CustomModuleBusiness.InsertMallModule(mallModule);
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.GrantModule)]
        [HttpPost]
        public async Task<ActionResult> GrantListView(long MallID, string Name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var mallModule = await CustomModuleBusiness.GetMallModuleList(MallID, Name, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)mallModule.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(mallModule.Item2);
        }


        [CheckPermission(PermissionList.GrantModule)]
        public async Task<ActionResult> Grant(long mallID = 0)
        {
            ViewBag.MallList = await CommonCacheUtil.GetMallList(new List<long>());
            ViewBag.MallID = mallID;
            var moduleList = await CustomModuleBusiness.GetModuleList();
            return View(moduleList);
        }

        public async Task<JsonResult> SaveMallModule(long MallID, string MallName, List<MallModule> Funcs)
        {
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(MallID);
            if (mallModule != null)
            {
                if (Funcs == null)
                {
                    mallModule.MallModuleList = new List<MallModule>();
                }
                else
                {
                    var modules = await CustomModuleBusiness.GetModulesByIds(Funcs.Select(x => x.ID).ToArray());
                    mallModule.MallModuleList = modules.Select(e =>
                    {
                        var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                        var keep = src != null && src.KeepUrlOriginalCase;
                        return new MallModule
                        {
                            ID = e.ID,
                            Description = e.Description,
                            Icon = e.Icon,
                            Name = e.Name,
                            Order = e.Order,
                            KeepUrlOriginalCase = keep,
                            Url = (keep ? e.Url : e.Url.ToLower()).Replace("{mallid}", MallID.ToString()).Replace("{MallID}", MallID.ToString()),
                            FuncList = src?.FuncList
                        };
                    }).ToList();
                }
                mallModule.UpdateTime = DateTime.Now;
                mallModule.UpdatorID = Identity.CMSUser.ID;
                mallModule.Updator = Identity.CMSUser.Name;
                await CustomModuleBusiness.UpdateMallModule(mallModule);
            }
            else if (Funcs != null)
            {
                var modules = await CustomModuleBusiness.GetModulesByIds(Funcs.Select(x => x.ID).ToArray());
                mallModule = new MallCustomModule
                {
                    MallID = MallID,
                    MallName = MallName,
                    UpdateTime = DateTime.Now,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name,
                    MallModuleList = modules.Select(e =>
                    {
                        var src = Funcs.FirstOrDefault(f => f.ID == e.ID);
                        var keep = src != null && src.KeepUrlOriginalCase;
                        return new MallModule
                        {
                            ID = e.ID,
                            Description = e.Description,
                            Icon = e.Icon,
                            Name = e.Name,
                            Order = e.Order,
                            KeepUrlOriginalCase = keep,
                            Url = (keep ? e.Url : e.Url.ToLower()).Replace("{mallid}", MallID.ToString()).Replace("{MallID}", MallID.ToString()),
                            FuncList = src?.FuncList
                        };
                    }).ToList()
                };
                await CustomModuleBusiness.InsertMallModule(mallModule);
            }

            //var mids = Array.ConvertAll(MIDList.Split(','), e => Convert.ToInt64(e));
            //var modules = await CustomModuleBusiness.GetModulesByIds(mids);

            //if (mallModule != null)
            //{
            //    mallModule.MallModuleList = modules.Select(e => new MallModule
            //    {
            //        ID = e.ID,
            //        Description = e.Description,
            //        Icon = e.Icon,
            //        Name = e.Name,
            //        Order = e.Order,
            //        Url = e.Url.ToLower().Replace("{mallid}", MallID.ToString()),
            //        FuncList = Funcs.FirstOrDefault(f => f.ID == e.ID).FuncList
            //    }).ToList();
            //    mallModule.UpdateTime = DateTime.Now;
            //    mallModule.UpdatorID = Identity.CMSUser.ID;
            //    mallModule.Updator = Identity.CMSUser.Name;
            //    await CustomModuleBusiness.UpdateMallModule(mallModule);
            //}
            //else
            //{
            //    mallModule = new MallCustomModule
            //    {
            //        MallID = MallID,
            //        MallName = MallName,
            //        UpdateTime = DateTime.Now,
            //        UpdatorID = Identity.CMSUser.ID,
            //        Updator = Identity.CMSUser.Name,
            //        MallModuleList = modules.Select(e => new MallModule
            //        {
            //            ID = e.ID,
            //            Description = e.Description,
            //            Icon = e.Icon,
            //            Name = e.Name,
            //            Order = e.Order,
            //            Url = e.Url.ToLower().Replace("{mallid}", MallID.ToString()),
            //            FuncList = Funcs.FirstOrDefault(f => f.ID == e.ID).FuncList
            //        }).ToList()
            //    };
            //    await CustomModuleBusiness.InsertMallModule(mallModule);
            //}

            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 查询已有模块
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetMallModules(long MallID)
        {
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(MallID) ?? new MallCustomModule();
            return JsonResult(new
            {
                d = mallModule.MallModuleList?.Select(e => e.ID),
                funcs = mallModule.MallModuleList
            });
        }

        #endregion

        /// <summary>
        /// 定制功能列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomModuleList)]
        public async Task<ActionResult> CustomList(long mallID = 0)
        {
            var mallModule = await CustomModuleBusiness.GetMallModuleByMallID(mallID) ?? new MallCustomModule();
            return View(mallModule.MallModuleList);
        }

        /// <summary>
        /// 出错咯
        /// </summary>
        /// <returns></returns>
        public ActionResult Error()
        {
            return View();
        }


        #region 服务市场展示页面
        /// <summary>
        /// 服务未购买
        /// </summary>
        /// <returns></returns>
        public ActionResult NoPermission()
        {
            return View();
        }

        public ActionResult PackageSpree()
        {
            return View();
        }
        #endregion
    }
}