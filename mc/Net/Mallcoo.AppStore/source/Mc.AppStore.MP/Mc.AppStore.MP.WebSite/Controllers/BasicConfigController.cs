using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using Mc.AppStore.MP.Business;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.MP.WebSite.Filters;
using Mc.AppStore.MP.WebSite.Util;

namespace Mc.AppStore.MP.WebSite.Controllers
{
	public class BasicConfigController : BaseController
	{
		private static PlugInRepository plugInRepo = MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();

		[CheckPermission(PermissionList.PlugInBasicConfigManger)]
		public async Task<ActionResult> Index()
		{
			var config = await BasicConfigBusiness.GetFirst();
			var plugunList = await plugInRepo.GetListAsync();
			if (config != null)
			{
				List<PluginType> listTwo = new List<PluginType>();
				listTwo.AddRange(config.PluginTypeList);
				config.PluginTypeList = listTwo.Where(x => x.ParentID == null || x.ParentID == "").ToList();
				if (config.HotPluginList!=null && config.HotPluginList.Count>0) 
				{
					config.HotPluginList.ForEach(e =>
					{
						if (plugunList.Where(x => x.ID == e.PluginID).ToList().Count>0) 
						{
							e.PluginName = plugunList.Where(x => x.ID == e.PluginID).ToList().FirstOrDefault().Name;
						}
						
					});
				}
				
			}

			return View(config ?? new BasicConfig());
		}

		/// <summary>
		/// 保存配置
		/// </summary>
		/// <param name="config"></param>
		/// <returns></returns>
		public async Task<JsonResult> DoSave(BasicConfig config)
		{

			#region 生成ID
			if (config.PluginTypeList != null && config.PluginTypeList.Count > 0)
			{
				config.PluginTypeList.ForEach(e =>
				{
					if (string.IsNullOrEmpty(e.ID))
					{
						e.ID = Guid.NewGuid().ToString().Replace("-", "");
					}
				});
			}

			if (config.ScrollPictureList != null && config.ScrollPictureList.Count > 0)
			{
				config.ScrollPictureList.ForEach(e =>
				{
					if (string.IsNullOrEmpty(e.ID))
					{
						e.ID = Guid.NewGuid().ToString().Replace("-", "");
					}
				});
			}

			if (config.HotPluginList != null && config.HotPluginList.Count > 0)
			{
				config.HotPluginList.ForEach(e =>
				{
					if (string.IsNullOrEmpty(e.ID))
					{
						e.ID = Guid.NewGuid().ToString().Replace("-", "");
					}
				});
			}
			#endregion
			if (config.HotPluginList != null && config.HotPluginList.Count > 9)
			{
				return Json(new { success = false, message = "热门推荐最多配置9条" });
			}

			if (string.IsNullOrEmpty(config.ID))// 新增
			{
				config.Creator = Identity.CMSUser.Name;
				config.CreatorID = Identity.CMSUser.ID;
				config.CreateTime = DateTime.Now;
				config.UpdatorID = Identity.CMSUser.ID;
				config.Updator = Identity.CMSUser.Name;
				config.UpdateTime = DateTime.Now;

				await BasicConfigBusiness.Add(config);
			}
			else
			{
				var oConfig = await BasicConfigBusiness.Get(config.ID);
				if (oConfig == null)
				{
					return Json(new { success = false, message = "配置不存在" });
				}
				List<PluginType> listAll = new List<PluginType>();

				var d = oConfig.PluginTypeList.Where(x => x.ParentID != null && x.ParentID != "").ToList();
				listAll.AddRange(d);

				listAll.AddRange(config.PluginTypeList);

				oConfig.PluginTypeList = listAll;
				oConfig.ScrollPictureList = config.ScrollPictureList;
				oConfig.HotPluginList = config.HotPluginList;

				//return Json(new { success = true });

				if (oConfig.BuyToolTip != config.BuyToolTip)
				{
					// 批量修改应用的购买提示语
					await PlugInBusiness.UpdateAllBuyDesc(config.BuyToolTip);

					oConfig.BuyToolTip = config.BuyToolTip;
				}

				oConfig.UpdatorID = Identity.CMSUser.ID;
				oConfig.Updator = Identity.CMSUser.Name;
				oConfig.UpdateTime = DateTime.Now;
				await BasicConfigBusiness.Update(oConfig);
			}
			return Json(new { success = true });
		}

		/// <summary>
		/// 一级分类删除
		/// </summary>
		/// <param name="typeId"></param>
		/// <returns></returns>
		public async Task<JsonResult> IsPluginTypeUsed(string typeId, string id)
		{
			if (string.IsNullOrEmpty(typeId) || string.IsNullOrEmpty(id))
			{
				return JsonResult(new { success = false, message = "无效的类型ID" });
			}
			var config = await BasicConfigBusiness.Get(id);
			if (config == null)
			{
				return Json(new { success = false, message = "配置不存在" });
			}
			var d = config.PluginTypeList.Where(x => x.ParentID == typeId).FirstOrDefault();
			if (d != null)
			{
				return JsonResult(new { success = false, message = "删除失败，该分类下已有应用或二级分类" });
			}

			if (await PlugInBusiness.IsUsedPluginType(typeId))
			{
				return JsonResult(new { success = false, message = "删除失败，该分类下已有应用或二级分类" });
			}
			return JsonResult(new { success = true });
		}


		[CheckPermission(PermissionList.PlugInBasicConfigManger)]
		public async Task<ActionResult> TwoType(string Id, string tId)
		{
			var config = await BasicConfigBusiness.Get(Id);
			if (config == null)
			{
				return Json(new { success = false, message = "配置不存在" });
			}
			var onePluginTypeModel = config.PluginTypeList.Where(x => x.ID == tId).FirstOrDefault();
			if (onePluginTypeModel == null)
			{
				return Json(new { success = false, message = "一级分类不存在或者被删除" });
			}

			ViewBag.TypeId = tId;

			var TwoPluginTypeList = config.PluginTypeList.Where(x => x.ParentID == onePluginTypeModel.ID).ToList();
			return PartialView("TwoType", TwoPluginTypeList);
		}



		[CheckPermission(PermissionList.PlugInBasicConfigManger)]
		public async Task<ActionResult> TwoEdit(string Id, string tId, List<PluginType> listPlugin)
		{
			if (string.IsNullOrEmpty(tId))
			{
				return Json(new { success = false, message = "请先添加一级分类" });
			}
			//if (listPlugin == null || listPlugin.Count <= 0)
			//{
			//	return Json(new { success = false, message = "分类名称不能为空" });
			//}
			if (listPlugin!=null && listPlugin.Count>0) {
				listPlugin.ForEach(e =>
				{
					if (string.IsNullOrEmpty(e.ID))
					{
						e.ID = Guid.NewGuid().ToString().Replace("-", "");
					}
				});
			}

			var config = await BasicConfigBusiness.Get(Id);
			if (config == null)
			{
				return Json(new { success = false, message = "配置不存在" });
			}
			var one = config.PluginTypeList.Where(x => x.ID == tId).FirstOrDefault();
			//如果一级分类不存在 不允许添加二级
			if (one == null)
			{
				return Json(new { success = false, message = "一级分类不存在或者被删除" });
			}
			List<PluginType> listTwo = new List<PluginType>();
			var NoThisData = config.PluginTypeList.Where(x => x.ParentID != tId);

			listTwo.AddRange(NoThisData);
			if (listPlugin!=null && listPlugin.Count>0) {
				listTwo.AddRange(listPlugin);
			}
			

			config.PluginTypeList = listTwo;
			await BasicConfigBusiness.Update(config);
			return Json(new { success = true, message = "操作成功", parentId = tId });
		}


		/// <summary>
		/// 二级分类删除
		/// </summary>
		/// <param name="typeId"></param>
		/// <returns></returns>
		[CheckPermission(PermissionList.PlugInBasicConfigManger)]
		public async Task<ActionResult> TwoDel(string typeId)
		{
			if (string.IsNullOrEmpty(typeId))
			{
				return JsonResult(new { success = false, message = "无效的类型ID" });
			}
			if (await PlugInBusiness.IsUsedTwoPluginType(typeId))
			{
				return JsonResult(new { success = false, message = "删除失败，该分类下已有应用" });
			}
			return JsonResult(new { success = true });
		}

		[CheckPermission(PermissionList.PlugInList)]
		public async Task<ActionResult> PluginList()
		{
			var config = await BasicConfigBusiness.GetFirst();
			ViewBag.PluginTypeList = config.PluginTypeList ?? new List<PluginType>();
			return View();
		}

		public async Task<ActionResult> PluginListView(string name, string pluginTypeID, string twoPluginTypeID, PlugInStatus? status, string sortBy, string sortDir, string jsFunc, int pageIndex = 1, int pageSize = 10)
		{
			var result = await PlugInBusiness.GetPluginList(twoPluginTypeID, name, status, pluginTypeID, sortBy, sortDir, pageIndex, pageSize);

			ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item1, jsFunc + "({0})");
			return View(result.Item2);
		}



	}
}