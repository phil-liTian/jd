using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.Entity.XC;
using Mc.Custom.Enum.InnerAuth;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.XC;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Common;
using Mc.Custom.MP.WebSite.Models.XCWY;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class XCWYController : BaseController<XCWYBusiness>
    {
        #region 新城组织关系
        /// <summary>
        /// 配置列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WYOrganization)]
        public ActionResult OrgList(int groupid = 625)
        {
            ViewBag.GroupID = groupid;
            return View();
        }

        /// <summary>
        /// 配置列表视图
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.WYOrganization)]
        public async Task<ActionResult> OrgListView(string OrgID, string OrgName, OrgLevel? OrgLevel, Mc.Mall.Enum.Status? Status, string jsFunc, string superiorHid, int pageIndex = 1, int pageSize = 10, long MallID = 0, int groupid = 625)
        {

            var listRet = await baseBusiness.GetList(OrgID, OrgName, OrgLevel, Status, MallID, pageIndex, pageSize, superiorHid,groupid);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="OrgID"></param>
        /// <param name="OrgName"></param>
        /// <param name="OrgLevel"></param>
        /// <param name="Status"></param>
        /// <param name="MallName"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportOrgData(string OrgID, string OrgName, OrgLevel? OrgLevel, Mc.Mall.Enum.Status? Status, string superiorHid,
            long MallID = 0, int groupid = 625)
        {
            var listRet = await baseBusiness.GetList(OrgID, OrgName, OrgLevel, Status, MallID, superiorHid: superiorHid,groupid:groupid);
            try
            {
                using (var stream = ExportUtil.Export(listRet.Item2.Select(item => new OrgModel()
                {
                    OrgID = item.OrgID,
                    OrgName = item.OrgName,
                    OrgLevel = item.OrgLevel == Mc.Custom.Enum.InnerAuth.OrgLevel.Unknow ? "" : item.OrgLevel.GetDesc(),
                    MallID = (item.MallList != null ? string.Join(";", item.MallList.Select(x => x.ID).ToList()) : ""),
                    MallName = (item.MallList != null ? string.Join(";", item.MallList.Select(x => x.Name).ToList()) : ""),
                }).ToList()))
                {
                    var fileName = string.Format("组织关系列表{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> OrgEdit(long id)
        {
            var orgRes = await baseBusiness.GetOrg(id);
            return Json(new { success = orgRes.Item1, data = orgRes.Item2 });
        }
        /// <summary>
        /// 确认编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DoOrgEdit(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var entity = JsonConvert.DeserializeObject<WYOrganization>(postData);
            entity.UpdateTime = DateTime.Now;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.QueryMallIDList = entity.MallList == null ? new List<long>() : entity.MallList.Select(x => x.ID).ToList();
            var orgRes = await baseBusiness.Update(entity);
            return Json(new { success = orgRes });
        }

        /// <summary>
        /// 删除所属商场
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DoDelMall(long id)
        {
            await baseBusiness.DelMall(id, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = true });
        }
        
        /// <summary> 
        /// 导入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="file"></param>
        /// <param name="sheetIndex"></param>
        /// <param name="startRow"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ImportOrg(HttpPostedFileBase file)
        {
            var errData = new List<ErrorOrgModel>();
            var sumCount = 0;
            var failCount = 0;
            var successCount = 0;
            if (file != null)
            {
                XSSFWorkbook wookbook = new XSSFWorkbook(file.InputStream);
                ISheet sheet = wookbook.GetSheetAt(0);
                for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
                {
                    sumCount++;//累加总数
                    var row = sheet.GetRow(i);
                    try
                    {
                        var entity = new WYOrganization()
                        {
                            OrgID = isNullVal(row.GetCell(0)),
                            OrgName = isNullVal(row.GetCell(1)),
                            OrgLevel = formatOrgLevel(isNullVal(row.GetCell(2))),
                            MallList =await formaMall(isNullVal(row.GetCell(3))),
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID,
                        };
                        var result = await baseBusiness.UpdateOrInsert(entity);
                        if (result.Item1)
                        {
                            successCount++;
                        }
                        else
                        {
                            errData.Add(new ErrorOrgModel()
                            {
                                LineNum = i + 1,
                                OrgID = entity.OrgID,
                                ErrMsg = "外部组织编号已被调整，请确认后重新提交"
                            });
                            failCount++;//累计错误数量
                        }
                    }
                    catch (Exception ex)
                    {
                        errData.Add(new ErrorOrgModel()
                        {
                            LineNum = i + 1,
                            OrgID = isNullVal(row.GetCell(0)),
                            ErrMsg = ex.Message
                        });
                        failCount++;//累计错误数量
                    }
                }
                if (errData.Count > 0)
                {
                    return JsonResult(new { success = false, errData, sumCount, failCount, successCount });
                }
                return Json(new { success = true });
            }
            return JsonResult(new { success = false, message = "上传的文件不正确" });
        }
        /// <summary>
        /// 获取组织关系树
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> GetOrgTree(string SuperiorHid, int groupid = 625)
        {
            return Json(new
            {
                success = true,
                data = await baseBusiness.GetOrgTree(SuperiorHid,groupid)
            });
        }

        public async Task<ActionResult> SearchEmployeeView(string EmployeeKey,int GroupID = 0)
        {
            var ret = await baseBusiness.GetEmployeeListByEmployeeKey(GroupID, EmployeeKey);
            return View(ret);
        }

        #region 员工岗位
        /// <summary>
        /// 员工岗位
        /// </summary>
        /// <param name="groupid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WYPosition)]
        public ActionResult PositionList(long groupid = 625) 
        {
            ViewBag.GroupID = groupid;
            ViewBag.IdentityType = Identity.CMSUser.IdentityType;
            return View();
        }
        /// <summary>
        /// 岗位视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WYPosition)]
        public async Task<ActionResult> PositionListView(string OrgID, string jsFunc, bool isBatchEdit=false, int pageIndex = 1, 
            int pageSize = 10, long groupid = 625)
        {
            var org = await baseBusiness.GetOrgByOrgID(OrgID, groupid);
            if (org == null)
            {
                return View(new List<WYPosition>()) ;
            }
            ViewBag.org = org;
            var listRet = await baseBusiness.GetPositionList(OrgID, pageIndex, pageSize, groupid);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.isBatchEdit = isBatchEdit;
            return View(listRet.Item1);
        }
        /// <summary>
        /// 员工
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EmployeeListView(string PositionID, string jsFunc, string OrgID, int pageIndex = 1, int pageSize = 10, long groupid = 625) {
            var listRet = await baseBusiness.GetEmployeeList(PositionID, OrgID, pageIndex, pageSize, groupid);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.PositionName = listRet.Item1.FirstOrDefault()?.PositionName ?? "";
            return View(listRet.Item1);
        }


        /// <summary>
        /// 修改用户状态
        /// </summary>
        public async Task<ActionResult> changeEmployeeStatus(long id, int status = 1)
        {
            await baseBusiness.ChangeEmployeeStatus(id, status);
            return Json(new { success = true });
        }


        /// <summary>
        /// 获取角色
        /// </summary>
        public async Task<ActionResult> SelectRoles(string orgid, long groupid= 625) 
        {
            if (string.IsNullOrEmpty(orgid)) 
            {
                return Json(new { success = false, message = "参数错误" });
            }
            var org =await baseBusiness.GetOrgByOrgID(orgid,groupid);
            if (org == null)
            {
                return Json(new { success = false, message = "组织不存在" });
            }
            if (org.MallList==null|| org.MallList.Count<=0) 
            {
                return Json(new { success = false, message = "该岗位的组织没有配置所属商场" });
            }
            //获取项目
            var configRes =await MC.MPUser.IAuth.Client.APIClient.GetInstance.GetConfigAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.Project.Param.GetConfigParam()
            {
                GroupID = groupid
            });
            if (configRes.Code==0)
            {
                return Json(new { success = false, message = configRes.Message });
            }
            var mcRoleReq = new MPUser.IAuth.API.ContractModel.DTO.API.V1.UserRole.Param.GetMcRoleParam()
            {
                ProjectConfigID = configRes.Data.ID,
                MallIdList = org.MallList.Select(x => x.ID).ToList(),
            };
            //获取猫酷角色
            var mcRoleRes =await MC.MPUser.IAuth.Client.APIClient.GetInstance.GetMcRoleAsync(mcRoleReq);
            if (mcRoleRes.Code == 0)
            {
                return Json(new { success = false, message = mcRoleRes.Message });
            }
            var role = mcRoleRes.Data;
            if(Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser&&
                Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                var roles = Identity.CMSUser.RoleIDList ?? new List<long>();
                if (org.OrgLevel == OrgLevel.Group)
                {
                    role = role.Where(x => (x.RoleType == Mc.MPUser.IAuth.API.Enum.RoleType.Mall || x.RoleType == Mc.MPUser.IAuth.API.Enum.RoleType.MallGroup) && roles.Contains(x.ID)).ToList();
                }
                else if (org.OrgLevel == OrgLevel.Mall)
                {
                    role = role.Where(x => x.RoleType == Mc.MPUser.IAuth.API.Enum.RoleType.Mall && roles.Contains(x.ID)).ToList();
                }
            }
            return View(role);
        }
        /// <summary>
        /// 给岗位添加角色
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AddRoles(string positionID, List<RoleModel> McRoleIdList,string orgid,long groupid = 625) 
        {
            var resule =await baseBusiness.AddRoles(positionID, McRoleIdList, groupid, orgid);
            return Json(new { success = resule.Item1, message = resule.Item2 });
        }
        /// <summary>
        /// 批量新增岗位角色
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> BatchRoles(List<string> positionIDs, List<RoleModel> McRoleIdList, string orgid, long groupid = 625) {
            var resule = await baseBusiness.BatchAddRoles(positionIDs, McRoleIdList, groupid, orgid);
            return Json(new { success = resule.Item1, message = resule.Item2 ,data=resule.Item3});
        }
        #endregion
        #endregion
        /// <summary>
        /// 根据集团id或者商场列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetMallList(long groupid = 0)
        {
            var mallres = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mall.Service.ContractModel.GetGroupMallRequest() { GroupID = groupid });
            if (mallres.Code == 1)
            {
                return JsonResult(new { success = true, data = mallres.Data.List.Select(item => new { item.MallID, item.MallName }).ToList() });
            }
            else
            {
                return JsonResult(new { success = false, message = $"获取商场列表失败：{mallres.Message}" });
            }
        }

        /// <summary>
        /// 根据集团列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetGroupMallList()
        {
            var mallres = await Mc.Mall.Client.APIClient.GetInstance.GetAllGroupMallListAsync(new Mall.Service.ContractModel.AllGroupMallRequest() { });
            if (mallres.GroupList != null)
            {
                return JsonResult(new { success = false, data = mallres.GroupList.Select(item => new { item.GroupID, item.GroupName }).ToList() });
            }
            else
            {
                return JsonResult(new { success = false, message = $"获取集团列表失败" });
            }
        }
        /// <summary>
        /// 格式化表单单元格数据
        /// </summary>
        private string isNullVal(ICell cell)
        {
            if (cell == null)
                return "";
            return cell.ToString().Trim();
        }
        /// <summary>
        /// 格式化组织层级
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private OrgLevel formatOrgLevel(string value)
        {
            switch (value)
            {
                case "商场":
                    return OrgLevel.Mall;
                case "集团":
                    return OrgLevel.Group;
                default:
                    return OrgLevel.Unknow;
            }
        }
        /// <summary>
        /// 格式化mallid
        /// </summary>
        /// <returns></returns>
        private async Task<List<SimpleMallModel>> formaMall(string value)
        {
            try
            {
                //中文分号转化为英文分号
                value = value.Replace("；", ";");
                List<string> mallidlist = value.Split(';').ToList();
                var mallids= mallidlist.ConvertAll<long>(x => long.Parse(x));
                var malls=await CommonCacheUtil.GetMallList(mallids);
                if (malls.Count!= mallids.Count) 
                {
                    var selectMalls = malls.Select(x => x.ID).ToList();
                    var expectedList = mallids.Except(selectMalls);
                    throw new Exception($"{string.Join(",",expectedList)}不存在");
                }
                return malls;
            }
            catch (Exception ex)
            {
                throw new Exception($"所属商场id填写有误：{ex.Message}");
            }
          
        }


        #region 新城小程序 首页及吾悦精选定制
        /// <summary>
        /// 定制首页
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> InsertHome(long mallid)
        {
            var homeCustom = new WYHomeCustom();
            homeCustom.Banners = new List<Banner> {
                new Banner{ImageUrl="sp_mall/63/m9/be/5f-2be0-48c4-86dc-2d6725002431.png",JumpUrl="",Rank=100,Title="Baner1",},
                new Banner{ImageUrl="sp_mall/63/m9/be/5f-2be0-48c4-86dc-2d6725002431.png",JumpUrl="",Rank=99, Title="Baner2"} };
            homeCustom.CircleIcons = new List<CircleIcon>
            {
                new  CircleIcon{Title="停车缴费",ImageUrl="sp_mall/62/a1/w0/fb-94c7-42a6-a8c8-3d600ad1bdc3.png",JumpUrl="",Rank=99  },
                new  CircleIcon{Title="精选商品",ImageUrl="sp_mall/66/a2/wd/06-dd10-49bb-9a89-2ec10a0c07b1.png",JumpUrl="",Rank=96  },
                new  CircleIcon{Title="精选好券",ImageUrl="sp_mall/6a/a9/wf/c7-4992-4d62-8a9e-8beac518d3af.png",JumpUrl="",Rank=95  },
                new CircleIcon{ Title="积分换礼",ImageUrl="sp_mall/6a/a9/wf/c7-4992-4d62-8a9e-8beac518d3af.png",JumpUrl="",Rank=94 },
                new CircleIcon{Title="直播大厅",ImageUrl="sp_mall/6a/a9/wf/c7-4992-4d62-8a9e-8beac518d3af.png",JumpUrl="",Rank=93 },
            };
            homeCustom.SquareIcons = new List<SquareIcon> {
            new SquareIcon{Title="品牌推荐",ImageUrl="sp_mall/63/m9/be/5f-2be0-48c4-86dc-2d6725002431.png",JumpUrl="",Rank=99 },
            new  SquareIcon{Title="精彩活动",ImageUrl="sp_mall/63/m9/be/5f-2be0-48c4-86dc-2d6725002431.png",JumpUrl="",Rank=98 }
            };
            homeCustom.FloatIcon = new FloatIcon { Title = "加入福利群", ImageUrl = "https://i1.mallcoo.cn/sp_mall/63m9be5f-2be0-48c4-86dc-2d6725002431_180x1_3_0_0.png", JumpUrl = "" };
            homeCustom.MallID = mallid;
            await baseBusiness.InsertHome(homeCustom);
            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> EditHome(long mallid, bool isGroup = false)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetHome(mallid);
            if (entity == null)
            {
                entity = new WYHomeCustom();
                entity.MallID = mallid;
            }
            if (isGroup)
                return View("GroupEditHome", entity);
            return View(entity);
        }
        public async Task<ActionResult> EditHotSearch(long mallid)
        {
            ViewBag.MallID = mallid;
            var list = await baseBusiness.GetHotSearchCustom(mallid);
            return View(list);
        }
        public async Task<ActionResult> EditSelection(long mallid)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetSelectionCustom(mallid);
            if (entity == null)
            {
                entity = new WYSelectionCustom();
                entity.MallID = mallid;
                entity.BrandModule = new Module();
                entity.BrandModule.SelectType = SelectType.GroupBuy;
                ViewBag.ShopList = "";
            }
            else
            {

                ViewBag.ShopList = JsonConvert.SerializeObject(entity.BrandModule.Shops.Select(s => new { ShopID = s.Id, ShopName = s.Name }));
                ViewBag.ShopIds = JsonConvert.SerializeObject(entity.BrandModule.Shops.Select(s => s.Id));
            }
            return View(entity);
        }
        [HttpPost]
        public async Task<ActionResult> SaveHome(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var entity = JsonConvert.DeserializeObject<WYHomeCustom>(postData);
            entity.UpdateTime = DateTime.Now;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            var res = await baseBusiness.SaveHome(entity);
            return Json(new { success = res });
        }
        [HttpPost]
        public async Task<ActionResult> SaveSelectionCustom(string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var entity = JsonConvert.DeserializeObject<WYSelectionCustom>(postData);
            entity.UpdateTime = DateTime.Now;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            var res = await baseBusiness.SaveSelectionCustom(entity);
            return Json(new { success = res });
        }
        [HttpPost]
        public async Task<ActionResult> SaveHotSearch(long mallId, string postData)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var list = JsonConvert.DeserializeObject<List<WYHotSearchCustom>>(postData);
            foreach (var entity in list)
            {
                entity.UpdateTime = DateTime.Now;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                entity.MallID = mallId;
            }
            var res = await baseBusiness.SaveHotSearch(list, mallId);
            return Json(new { success = res });
        }
        #endregion

        #region SAP营销产品关联券
        /// <summary>
        /// 标签列表
        /// </summary>
        /// <returns></returns>
        public ActionResult RelatedCouponList(long mallid = 11245)
        {
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest { 
                MallID = mallid
            });
            ViewBag.PrjMainID = mall.Data?.MainID ?? "E040203";
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> RelatedCouponListView(long mallId,string marketingProductID, string ruleNo, 
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await MarketingProductRelatedCouponBusiness.GetRelatedCouponList(mallId, marketingProductID,ruleNo, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }

        public async Task<ActionResult> EditRelatedCoupon(long mallId,long id = 0)
        {
            var entity = new MarketingProductRelatedCoupon { MallID = mallId };
            if (id > 0)
                entity = await MarketingProductRelatedCouponBusiness.GetEntity(id);
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = mallId
            });
            entity.PrjMainID = mall.Data?.MainID ?? "E040203";
            return View(entity);
        }


        [HttpPost]
        public async Task<ActionResult> SaveRelatedCoupon(MarketingProductRelatedCoupon entity)
        {
            var result = await baseBusiness.SaveRelatedCoupon(entity);
            return JsonResult(new { resultMsg = result });
        }
        


        /// <summary>
        /// 营销产品搜索
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SearchMarketingProductByKey(long mallId,string mainPrjID,
            string name,string schedulingID, int maxSelectSize = 10,string period = "")
        {
            var periods = period.Split('-');
            if(periods.Length!=2)
            {
                return Json(new
                {
                    code = 1,
                    data = new List<ItemModel> { new ItemModel { id = "", name = "" } }
                });
            }
            var dataListRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = mallId != 10652 ? 777 : 10652,
                Method = "WyMarketingPlans",
                Args = new List<string>() { mainPrjID, name ?? "" , schedulingID ??"", periods[0], periods[1]}
            })).ConfigureAwait(false);
            var sapModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SAPMarketingPlanModel>(dataListRes.Data);
            if(sapModel.MSGTY != "S")
            {
                sapModel.ITEM = new List<ITEM>();
            }
            var retList = new List<ItemModel> { new ItemModel { id = "", name="" } };
            retList.AddRange(sapModel.ITEM.Select(e => new ItemModel
            {
                id = e.ZHDPRNUM,
                name = e.ZHDPRNAM
            }));
            return Json(new
            {
                code = 1,
                data = retList
            });
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> UpdateRelatedCouponStatus(long id, int status)
        {
            var entity =  await MarketingProductRelatedCouponBusiness.GetEntity(id);
            if (entity == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            entity.UpdatorID = Identity.CMSUser.ID;
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                entity.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                entity.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                entity.IsDel = true;
            }
            await MarketingProductRelatedCouponBusiness.UpdateRelatedCouponStatus(entity);
            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 重新生成已核销券
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JsonResult> RefreshBindCoupon(long id)
        {
            var entity = await MarketingProductRelatedCouponBusiness.GetEntity(id);
            if (entity == null)
            {
                return JsonResult(new { success = false, message = "营销产品绑定已不存在!" });
            }

            await baseBusiness.RefreshBindCoupon(entity);
            //var res = await Mc.Custom.Client.APIClient.GetInstance.RefreshMarketingProductBindCoupon(new ClientApp.Service.ContractModel.XCWY.RefreshMarketingProductBindCouponByRelatedCouponIDRequest { 
            //    MallID = entity.MallID,
            //    RelatedCouponID = entity.ID
            //});
            //if(res.Code != 1)
            //{
            //    return JsonResult(new { success = false, message = res.Message });
            //}
            return JsonResult(new { success = true, message = "重新生成数据大约需5分钟，请耐心等候" });
        }
        


        /// <summary>
        /// 营销档期搜索
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SearchMarketingScheduleByKey(long mallId, string mainPrjID, string name, int maxSelectSize = 10)
        {
            var dataListRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = mallId != 10652 ? 777 : 10652,
                Method = "WyMarketingSchedule",
                Args = new List<string>() { mainPrjID, name ?? "" }
            })).ConfigureAwait(false);
            var sapModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SAPMarketingScheduleModel>(dataListRes.Data);
            if (sapModel.MSGTY != "S")
            {
                sapModel.ITEM = new List<ScheduleITEM>();
            }
            var retList = new List<ItemModel> { new ItemModel { id = "", name = "", periodList = new List<string>() } };
            retList.AddRange(sapModel.ITEM.Select(e => new ItemModel
            {
                id = e.ZHDPLNUM,
                name = e.ZHDPLNAM,
                periodList = e.PeriodList
            }));
            return Json(new
            {
                code = 1,
                data = retList
            });
        }


        /// <summary>
        /// 团购活动搜索
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SearchGroupOnByKey(long mallId,
            string name, int maxSelectSize = 10)
        {
            var tuanList = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new Tuan.API.ContractModel.TuanList.GetTuanList
            {
                MallID = mallId,
                pageIndex = 1,
                pageSize = maxSelectSize,
                paging = true,
                ShowLimit = false,
                ShowHide = true,
                TuanName = name
            });

            var retList = new List<ItemModel> { new ItemModel { id = "", name = "" } };
            if (tuanList.Code != 1 || tuanList.Data == null || tuanList.Data.Count == 0)
            {
                return Json(new
                {
                    code = 1,
                    data = retList
                });
            }
            retList.AddRange(tuanList.Data.Tuans.Select(e=>new ItemModel { 
                id = e.ID.ToString(),
                name = e.Name
            }));
            return Json(new
            {
                code = 1,
                data = retList
            });
        }


        #endregion

        /// <summary>
        /// 刷新已核销券信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ImportVerifyCoupons(long bid)
        {
            if (Request.Files.Count == 1)
            {
                var workbook = new HSSFWorkbook(Request.Files[0].InputStream);
                var sheet = workbook.GetSheetAt(0);
                // 查询绑定关系
                var releated = await MarketingProductRelatedCouponBusiness.GetEntity(bid);
                if(releated == null)
                {
                    return Json(new { Success = false, err = "操作的绑定关系数据有误" });
                }
                if (sheet.LastRowNum >= 1)
                {
                    var row = sheet.GetRow(1);
                    var couponRuleNo = row.GetCell(4).ToString();
                    if (couponRuleNo != releated.Coupon.RuleNo)
                    {
                        return Json(new { Success = false, err = "导入的券模板编号不匹配" });
                    }
                }
                new Task(async ()=> {
                    for (int i = 0; i < sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i + 1);
                        await Mc.Custom.Client.APIClient.GetInstance.MQCouponUseNotify(new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest
                        {
                            MallType = "WYGroupCouponUse",
                            Data = new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyModel
                            {
                                MallID = releated.MallID,
                                CVRID = releated.Coupon.RuleID,
                                Name = row.GetCell(6).ToString(),
                                SendTime = DateTime.Parse(row.GetCell(22).ToString()),
                                UserID = long.Parse(row.GetCell(15).ToString()),
                                VCode = row.GetCell(9).ToString(),
                            }
                        });
                    }
                }).Start();
            }
            return Json(new Models.ResponseModel() { Code = 1 });
        }
    }
}