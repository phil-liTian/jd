using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Job.Service;
using Mallcoo.Mall.Repository;
using Mc.Mall.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.Mall.Task.Core.Province
{
	/// <summary>
	/// 定时更新省市区数据
	/// </summary>
	public class UpdateRegionService
	{
		#region 初始化
		/// <summary>
		/// 生成二维码
		/// </summary>
		private static Mallcoo.Mall.Job.Service.GenerateQRCodeService createCodeSer = new Mallcoo.Mall.Job.Service.GenerateQRCodeService();

		/// <summary>
		/// 详细
		/// </summary>
		private static SmallTicketQrCodeInfoService ticketInfoSer = new SmallTicketQrCodeInfoService();

		/// <summary>
		/// 投放点
		/// </summary>
		private static DeliveryPointService dpSer = new DeliveryPointService();

		/// <summary>
		/// 小票二维码存储
		/// </summary>
		private static SmallTicketQrCodeInfoService ticketInfo = new SmallTicketQrCodeInfoService();

		/// <summary>
		/// 省市区数据
		/// </summary>
		private SPRegionRepo regionRepo
		{
			get
			{
				return RepositoryContainer.Resolve<SPRegionRepo>();
			}
		}

		#endregion

		#region 启动

		/// <summary>
		/// 启动
		/// </summary>
		/// <returns></returns>
		public void Invok()
		{
			try
			{
				Console.WriteLine("MallTask is Start");
				updateRegion().ConfigureAwait(false);
				Console.WriteLine("MallTask is Stop");

				setTaskAtFixedTime();
			}
			catch (Exception ex)
			{
			}

		}

		#endregion

		/// <summary>
		/// 设置定时任务
		/// </summary>
		private void setTaskAtFixedTime()
		{
			DateTime now = DateTime.Now;
			DateTime oneOClock = DateTime.Today.AddDays(-DateTime.Today.Day).AddDays(25); //每月25号凌晨凌晨12：00
			if (now > oneOClock)
			{
				oneOClock = oneOClock.AddMonths(1);
			}
			long msUntilFour = (long)((oneOClock - now).TotalMilliseconds);

			var t = new System.Threading.Timer(doTask);
			t.Change(msUntilFour, Timeout.Infinite);
		}

		//要执行的任务
		private void doTask(object state)
		{
			Console.WriteLine("MallTask is Start");
			//执行功能...
			updateRegion().ConfigureAwait(false);

			Console.WriteLine("MallTask is Stop");

			//再次设定
			setTaskAtFixedTime();
		}
		/// <summary>
		/// 更新省市区
		/// </summary>
		/// </summary>
		private async System.Threading.Tasks.Task updateRegion()
		{
			try
			{
				var sig =Mc.Util.EncryptHelper.MD5EncryptTo32("/ws/district/v1/list?key=" + ConfigHelper.TengXunMapKey + ConfigHelper.TengXunMapSecretKey);
				var url = ConfigHelper.TengXunMapRealmName + ConfigHelper.TengXunMapWebServiceAPIPath + "?key=" + ConfigHelper.TengXunMapKey + "&sig=" + sig;

				HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
				webRequest.Method = "GET";
				var webResponse = (WebResponse)webRequest.GetResponse();
				var streamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);

				var str = streamReader.ReadToEnd();
				//JObject jo = (JObject)JsonConvert.DeserializeObject(str);
				//JArray array = (JArray)jo["result"];

				var list = JsonConvert.DeserializeObject<Models.TengXunRegionModel>(str);


				//查询转换数据
				var totalRegionList = new List<Models.WebRegion>();
				if (list.result.Count > 0)
				{
					foreach (var item in list.result)
					{
						totalRegionList.AddRange(item);
					}
				}
				//获取现有数据库中的数据【删除、冻结、正常的都查询出来】
				var mongoRegionData = await regionRepo.GetRegionList();

				int verson = mongoRegionData.OrderByDescending(x => x.Verson).FirstOrDefault().Verson;
				// 每次更新版本号增加1
				verson = verson + 1;
				#region 查询数据中存在而腾讯数据源没有的 

				var tengXunNoHaveList = new List<Region>();

				//判断数据库中有腾讯没有时，只管正常的数据
				var mongoRegionData1 = mongoRegionData.FindAll(x => x.Status == 1);

				foreach (var item in mongoRegionData1)
				{
					var findEn = totalRegionList.Find(x => x.id == item.ID);
					if (findEn == null)
					{
						#region 没找到 说明腾讯数据源中没有
						//去除几个特定的数据后 把库中有而腾讯没有的数据设置为删除状态 北京市、上海市、天京市等已100结尾的二级市数据
						if (!item.ID.ToString().EndsWith("100"))
						{
							tengXunNoHaveList.Add(item);
						}
						#endregion
					}
					else if (item.Name != findEn.fullname)
					{//本地数据和腾讯数据名称不一样的话修改本地数据
						await regionRepo.ModifyName(item.ID, findEn.fullname, verson);
					}
				}

				#region 把腾讯没有数据中的数据置为删除状态
				if (tengXunNoHaveList.Count > 0)
				{
					//说明有数据更新 把数据置为删除状态
					var idList = tengXunNoHaveList.Select(o => o.ID).ToList();

					await regionRepo.Modify_Status_ByIDList(idList: idList, verson: verson);
				}
				#endregion

				#endregion

				#region 查询数据库中没有而数据源有的数据 新增

				#region 查询数据库中没有而数据源有的数据 
				var webRegionList = new List<Models.WebRegion>();
				// 查询url数据中存在而数据库中不存在的数据
				foreach (var item in totalRegionList)
				{
					var findEn = mongoRegionData.Find(x => x.ID == item.id);
                    if (findEn == null)
                    {
                        webRegionList.Add(item);
                    }
                    else if(findEn.Status == -1) 
                    {
                        await regionRepo.UpdateStatus(item.id,1);
                    }
				}
				#endregion

				#region 分组数据
				//需要插入到数据库中 如何分组呢
				//共同点：id长度都是固定的6位
				//第一类：id以0000结尾 父类ParentID 等于0  为一级菜单 
				//第二类：id以00结尾 父类ParentID 等于 此id的前两位加上四个0  为二级菜单 
				//其他类：父类ParentID 等于此id前4位加上两个0 为三级菜单

				var depth1RegionList = new List<Region>();
				var depth2RegionList = new List<Region>();
				var depth3RegionList = new List<Region>();
				var regionEntity = new Region();
				bool isAdd = true;
				var regionParentId = string.Empty;
				foreach (var item in webRegionList)
				{
					isAdd = true;
					regionEntity = new Region();
					regionEntity.CreateTime = DateTime.Now;
					regionEntity.Status = 1;
					regionEntity.Verson = verson;
					if (isAdd && item.id.ToString().EndsWith("0000"))
					{
						regionEntity.Depth = 1;
						regionEntity.ID = item.id;
						regionEntity.Name = item.fullname;
						regionEntity.ParentID = 0;
						depth1RegionList.Add(regionEntity);
						isAdd = false;
					}
					else if (isAdd && item.id.ToString().EndsWith("00"))
					{
						regionEntity.Depth = 2;
						regionEntity.ID = item.id;
						regionEntity.Name = item.fullname;
						regionParentId = item.id.ToString().Substring(0, 2) + "0000";
						regionEntity.ParentID = Convert.ToInt64(regionParentId);
						depth2RegionList.Add(regionEntity);
						isAdd = false;
					}
					else
					{
						regionEntity.Depth = 3;
						regionEntity.ID = item.id;
						regionEntity.Name = item.fullname;
						regionParentId = item.id.ToString().Substring(0, 4) + "00";
						regionEntity.ParentID = Convert.ToInt64(regionParentId);
						depth3RegionList.Add(regionEntity);

						isAdd = false;
					}
				}
				#endregion

				#region 插入数据
				//需插入的数据
				if (depth1RegionList != null && depth1RegionList.Count > 0)
				{
					#region 数据在数据库中存在但是是非正常状态  暂时忽略
					var idList = depth1RegionList.Select(o => o.ID).ToList();
					// 若新增的数据是数据库中非正常的状态数据，则更新状态
					var mongoHasDataList = mongoRegionData.FindAll(x => idList.Contains(x.ID));
					if (mongoHasDataList != null && mongoHasDataList.Count > 0)
					{
						//数据源中取数据
						var urlList = totalRegionList.FindAll(x => idList.Contains(x.id));
						if (urlList != null && urlList.Count > 0)
						{
							foreach (var item in urlList)
							{
								await regionRepo.Modify_RegionVersion_ByID(id: item.id, name: item.fullname, status: 1, verson: verson);
							}
						}
						//去除已经存在的非正常数据（前面已更新），
						foreach (var item in mongoHasDataList)
						{
							depth1RegionList.Remove(item);
						}
						if (depth1RegionList != null && depth1RegionList.Count > 0)
						{
							await regionRepo.InsertBatchAsync( depth1RegionList);
						}
					}
					else
					{
						await regionRepo.InsertBatchAsync(depth1RegionList);
					}
					#endregion

				}
				if (depth2RegionList != null && depth2RegionList.Count > 0)
				{
					await regionRepo.InsertBatchAsync( depth2RegionList);
				}
				if (depth3RegionList != null && depth3RegionList.Count > 0)
				{
					await regionRepo.InsertBatchAsync(depth3RegionList);
				}
				#endregion

				#endregion
			}
			catch (Exception ex)
			{
			}

		}


	}

}
