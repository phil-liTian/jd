using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.Mall.Mp.Console
{
    public class MallService
    {

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }
        private static SPRegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPRegionRepo>();
            }
        }
        private static MaintenanceRepo maintenanceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        private static void LogError(string message)
        {
            var path = System.AppDomain.CurrentDomain.BaseDirectory + "表格数据检测" + DateTime.Now.ToString("yyyyMMddHH") + ".txt";
            File.AppendAllText(path, "\r\n" + message);
        }

        public static async Task UpdateMall()
        {
            System.Console.WriteLine("第一步更新商场数据程序开始...");

            var fileName = ConfigurationManager.AppSettings["CreateMallExamineOrder"];
            var filePath = Path.Combine(AppContext.BaseDirectory, fileName);
            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误，无法读取到相关的数据...");
                return;
            }

            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                try
                {
                    var row = dt.Rows[i];

                    if (string.IsNullOrEmpty(row["MallID"].ToString()))
                    {
                        System.Console.WriteLine("第{0}行的MallID没填写\n", i + 2);
                        continue;
                    }

                    var mall = await mallRepo.GetAsync(t => t.ID == Convert.ToInt64(row["MallID"]));
                    if (mall == null)
                    {
                        System.Console.WriteLine("MallID:" + row["MallID"].ToString() + "不存在");
                        continue;
                    }

                    if (!string.IsNullOrEmpty(row["SignAreaName"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("1");
                        var basicData = list.Find(t => t.Name == row["SignAreaName"].ToString());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.SignAreaID = Convert.ToInt64(basicData.Code);
                            mall.SignAreaName = basicData.Name;
                        }
                        else
                        {
                            mall.SignAreaID = 0;
                            mall.SignAreaName = "";
                        }
                    }
                    if (!string.IsNullOrEmpty(row["AreaName"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("1");
                        var basicData = list.Find(t => t.Name == row["AreaName"].ToString());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.AreaID = Convert.ToInt64(basicData.Code);
                            mall.AreaName = basicData.Name;
                        }
                        else
                        {
                            System.Console.WriteLine("MallID:" + mall.ID + "的AreaName:" + row["AreaName"].ToString() + "无效");
                        }
                    }
                    if (!string.IsNullOrEmpty(row["CityAreaName"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("12");
                        var basicData = list.Find(t => t.Name == row["CityAreaName"].ToString());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.CityAreaID = Convert.ToInt64(basicData.Code);
                            mall.CityAreaName = basicData.Name;
                        }
                        else
                        {
                            System.Console.WriteLine("MallID:" + mall.ID + "的CityAreaName:" + row["CityAreaName"].ToString() + "无效");
                        }
                    }
                    if (!string.IsNullOrEmpty(row["ProjectTypeName"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("13");
                        var basicData = list.Find(t => t.Name == row["ProjectTypeName"].ToString());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.ProjectTypeID = Convert.ToInt64(basicData.Code);
                            mall.ProjectTypeName = basicData.Name;
                        }
                        else
                        {
                            System.Console.WriteLine("MallID:" + mall.ID + "的ProjectTypeName:" + row["ProjectTypeName"].ToString() + "无效");
                        }
                    }
                    if (!string.IsNullOrEmpty(row["ProjectLevelName"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("14");
                        var basicData = list.Find(t => t.Name == row["ProjectLevelName"].ToString());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.ProjectLevelID = Convert.ToInt64(basicData.Code);
                            mall.ProjectLevelName = basicData.Name;
                        }
                        else
                        {
                            System.Console.WriteLine("MallID:" + mall.ID + "的ProjectLevelName:" + row["ProjectLevelName"].ToString() + "无效");
                        }
                    }
                    mall.Products = new List<long>();
                    if (!string.IsNullOrEmpty(row["Products"].ToString()))
                    {
                        var list = await basicDataRepo.GetBasicDataList("16");
                        List<string> productList = new List<string>(row["Products"].ToString().Split(','));
                        foreach (var item in productList)
                        {
                            var basicData = list.Find(t => t.Name == item);
                            if (basicData != null && basicData.ID > 0)
                            {
                                mall.Products.Add(Convert.ToInt64(basicData.Code));
                            }
                        }
                    }
                    mall.BusinessManager = row["BusinessManager"].ToString();
                    mall.ProjectManager = row["ProjectManager"].ToString();
                    mall.CustomerManager = row["CustomerManager"].ToString();
                    mall.Manager = row["Manager"].ToString();
                    mall.ManagerPosition = row["ManagerPosition"].ToString();
                    mall.ManagerMobile = row["ManagerMobile"].ToString();
                    mall.ManagerEmail = row["ManagerEmail"].ToString();
                    mall.Contacts = row["Contacts"].ToString();
                    mall.ContactsPosition = row["ContactsPosition"].ToString();
                    mall.ContactsMobile = row["ContactsMobile"].ToString();
                    mall.ContactsEmail = row["ContactsEmail"].ToString();
                    mall.MallArea = row["MallArea"].ToString();
                    DateTime? openTime = null;
                    if (!string.IsNullOrEmpty(row["OpenTime"].ToString()))
                    {
                        try
                        {
                            openTime = Convert.ToDateTime(row["OpenTime"].ToString());
                            mall.OpenTime = openTime;
                        }
                        catch (Exception e)
                        {
                            System.Console.WriteLine("MallID:" + mall.ID + "的OpenTime:" + row["OpenTime"].ToString() + "时间类型无效");
                        }
                    }
                    long? loss = null;
                    if (!string.IsNullOrEmpty(row["Loss"].ToString()))
                    {
                        switch (row["Loss"].ToString())
                        {
                            case "未流失":
                                loss = 1;
                                break;
                            case "已流失":
                                loss = 2;
                                break;
                            case "潜在流失":
                                loss = 3;
                                break;
                            default:
                                break;
                        }
                    }

                    mall.Loss = loss;
                    mall.LossReason = row["LossReason"].ToString();
                    mall.LossType = row["LossType"].ToString();
                    mall.ThirdSupplier = row["ThirdSupplier"].ToString();

                    await mallRepo.FindOneAndUpdateAsync(t => t.ID == mall.ID, mall);

                    if (mall.SignAreaID.HasValue)
                    {
                        await maintenanceRepo.ModifyAreaID(mall.ID, mall.SignAreaID.Value);
                    }
                    System.Console.WriteLine(i + "行MallID:" + mall.ID + "更新成功");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(dt.Rows[i].ToString() + "异常：" + e.Message + ";" + e.StackTrace);
                }

            }

            System.Console.WriteLine("第一步更新商场数据程序结束...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("————————————————————————————————————————————");

            await UpdateCityLevel();


        }

        public static async Task UpdateCityLevel()
        {

            System.Console.WriteLine("第二步更新城市等级程序启动...");
            var fileName = ConfigurationManager.AppSettings["CityLevel"];
            var filePath = Path.Combine(AppContext.BaseDirectory, fileName);
            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误，无法读取到相关的数据...");
                return;
            }
            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];
                if (string.IsNullOrEmpty(row["City"].ToString()))
                {
                    System.Console.WriteLine("第{0}行的城市没填写\n", i + 2);
                    continue;
                }
                if (string.IsNullOrEmpty(row["CityLevel"].ToString()))
                {
                    System.Console.WriteLine("第{0}行的城市等级没填写\n", i + 2);
                    continue;
                }
                int? CityLevel = null;
                switch (row["CityLevel"].ToString())
                {
                    case "一线城市":
                        CityLevel = 1;
                        break;
                    case "二线城市":
                        CityLevel = 2;
                        break;
                    case "三线城市":
                        CityLevel = 3;
                        break;
                    case "四线城市":
                        CityLevel = 4;
                        break;
                    case "五线城市":
                        CityLevel = 5;
                        break;
                    default:
                        break;
                }
                var region = await regionRepo.GetAsync(t => t.Depth == 2 && t.Name.Contains(row["City"].ToString()));
                var filter = SPRegionRepo.Update.Set(t => t.CityLevel, CityLevel);
                if (region != null && region.ID > 0)
                {
                    await regionRepo.FindOneAndUpdateAsync(t => t.ID == region.ID, filter);
                    System.Console.WriteLine("城市:" + row["City"].ToString() + "更新成功");
                }
                else
                {
                    System.Console.WriteLine("找不到城市:" + row["City"].ToString() + "的信息");
                    continue;

                }

            }

            System.Console.WriteLine("第二步更新城市等级程序结束...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("...");
            System.Console.WriteLine("————————————————————————————————————————————");

            await UpdateMainTenance();
        }


        public static async Task UpdateMainTenance()
        {

            System.Console.WriteLine("更新维保数据程序启动...");

            await maintenanceRepo.DeleteManyAsync(t => t.MallType == 2);
            System.Console.WriteLine("更新维保数据程序成功...");

            System.Console.WriteLine("更新维保数据程序结束...");
        }


        public static async Task UpdateMallOptionInfo()
        {
            var fileName = ConfigurationManager.AppSettings["UpdateMallOptionInfo"];
            var filePath = Path.Combine(AppContext.BaseDirectory, fileName);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "全量", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误，无法读取到相关的数据...");
                return;
            }
            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");

            //省市区
            var Regions = await regionRepo.GetAll();
            //区域
            var AreaList = await basicDataRepo.GetBasicDataList("1");
            //城市片区  华西区域Code=3
            var CityAreaList = await basicDataRepo.GetBasicDataList("12");
            //项目分级

            var ProjectTypeList = await basicDataRepo.GetBasicDataList("13");
            //项目能级
            var ProjectLevelList = await basicDataRepo.GetBasicDataList("14");
            //产品线
            var ProductList = await basicDataRepo.GetBasicDataList("16");

            List<Entity.Mall> updateMallList = new List<Entity.Mall>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string hang = string.Format("第{0}行,( 商场ID={1})：", i + 2, dt.Rows[i]["商场ID"].ToString());
                var message = string.Empty;
                try
                {
                    var row = dt.Rows[i];
                    var mallId = Convert.ToInt64(row["商场ID"].ToString());
                    var mall = await mallRepo.GetAsync(t => t.ID == mallId);
                    if (mall == null)
                    {
                        message = string.Format("第{0}行，商场ID【{1}】不存在", i + 2, mallId);
                        System.Console.WriteLine(message);
                        LogError(message);
                        continue;
                        //mall = new Entity.Mall();
                    }

                    mall.Name = row["商场名称"].ToString();

                    var provinceName = row["省市"].ToString();
                    if (!string.IsNullOrEmpty(provinceName))
                    {
                        var region = Regions.Find(t => t.Name == provinceName.Trim() && t.Depth == 1);
                        if (region != null && region.ID > 0)
                        {
                            mall.ProvinceID = Convert.ToInt64(region.ID);
                            mall.Province = region.Name;
                        }
                        else
                        {
                            message += string.Format("省市【{0}】无效", provinceName) + ",";
                        }
                    }

                    var cityName = row["城市"].ToString();
                    if (!string.IsNullOrEmpty(cityName))
                    {
                        var region = Regions.Find(t => t.Name == cityName.Trim() && t.Depth == 2);
                        if (region != null && region.ID > 0)
                        {
                            mall.CityID = Convert.ToInt64(region.ID);
                            mall.City = region.Name;
                        }
                        else
                        {
                            message += string.Format("城市【{0}】无效", cityName) + ",";
                        }
                    }

                    //var cityLevel = row["城市等级"].ToString();

                    var districtName = row["区县"].ToString();
                    if (!string.IsNullOrWhiteSpace(districtName))
                    {
                        var region = Regions.Find(t => t.Name == districtName.Trim() && t.Depth == 3);
                        if (region != null && region.ID > 0)
                        {
                            mall.DistrictID = Convert.ToInt64(region.ID);
                            mall.District = region.Name;
                        }
                        else
                        {
                            message += string.Format("区县【{0}】无效", districtName) + ",";
                        }
                    }

                    mall.Address = row["商场地址"].ToString();

                    var signArea = row["签约区域"].ToString();
                    if (!string.IsNullOrEmpty(signArea))
                    {
                        var basicData = AreaList.Find(t => t.Name == signArea.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.SignAreaID = Convert.ToInt64(basicData.Code);
                            mall.SignAreaName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("签约区域【{0}】无效", signArea) + ",";
                        }
                    }

                    var signCityArea = row["签约片区"].ToString();
                    if (!string.IsNullOrEmpty(signCityArea))
                    {
                        var basicData = CityAreaList.Find(t => t.Name == signCityArea.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.SignCityAreaID = Convert.ToInt64(basicData.Code);
                            mall.SignCityAreaName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("签约片区【{0}】无效", signCityArea) + ",";
                        }
                    }

                    var areaName = row["运营区域"].ToString();
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        var basicData = AreaList.Find(t => t.Name == areaName.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.AreaID = Convert.ToInt64(basicData.Code);
                            mall.AreaName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("运营区域【{0}】无效", areaName) + ","; ;
                            System.Console.WriteLine(message);
                            LogError(message);
                            continue;
                        }
                    }

                    var cityAreaName = row["运营片区"].ToString();
                    if (!string.IsNullOrEmpty(cityAreaName))
                    {
                        var basicData = CityAreaList.Find(t => t.Name == cityAreaName.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.CityAreaID = Convert.ToInt64(basicData.Code);
                            mall.CityAreaName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("运营片区【{0}】无效", cityAreaName) + ",";
                        }
                    }

                    var projectTypeName = row["项目分级"].ToString();
                    if (!string.IsNullOrEmpty(projectTypeName))
                    {
                        var basicData = ProjectTypeList.Find(t => t.Name == projectTypeName.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.ProjectTypeID = Convert.ToInt64(basicData.Code);
                            mall.ProjectTypeName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("项目分级【{0}】无效", projectTypeName) + ",";
                        }
                    }

                    var projectLevelName = row["项目能级"].ToString();
                    if (!string.IsNullOrEmpty(projectLevelName))
                    {
                        var basicData = ProjectLevelList.Find(t => t.Name == projectLevelName.Trim());
                        if (basicData != null && basicData.ID > 0)
                        {
                            mall.ProjectLevelID = Convert.ToInt64(basicData.Code);
                            mall.ProjectLevelName = basicData.Name;
                        }
                        else
                        {
                            message += string.Format("项目能级【{0}】无效", projectTypeName) + ",";
                        }
                    }

                    var products = row["购买产品线"].ToString();
                    var ProductIdList = new List<long>();
                    if (!string.IsNullOrEmpty(products))
                    {
                        if (mall.Products == null) mall.Products = new List<long>();
                        List<string> productList = new List<string>(products.Split(','));
                        foreach (var item in productList)
                        {
                            var basicData = ProductList.Find(t => t.Name == item);
                            if (basicData != null && basicData.ID > 0)
                            {
                                mall.Products.Add(Convert.ToInt64(basicData.Code));
                            }
                            else
                            {
                                message += string.Format("购买产品线【{0}】无效", item) + ",";
                            }
                        }
                    }

                    mall.MaintenanceRenewal = row["续费情况"].ToString();
                    var maintenanceOnlineTimeStr = row["系统上线时间"].ToString();
                    if (!string.IsNullOrWhiteSpace(maintenanceOnlineTimeStr))
                    {
                        DateTime maintenanceOnlineTime;
                        if (DateTime.TryParse(maintenanceOnlineTimeStr.Trim(), out maintenanceOnlineTime))
                        {
                            mall.MaintenanceOnlineTime = maintenanceOnlineTime;
                        }
                        else
                        {
                            message += string.Format("系统上线时间【{0}】格式不正确", maintenanceOnlineTimeStr) + ",";
                        }
                    }


                    var serviceEndTimeStr = row["服务到期时间"].ToString();
                    if (!string.IsNullOrWhiteSpace(serviceEndTimeStr))
                    {
                        DateTime serviceEndTime;
                        if (DateTime.TryParse(serviceEndTimeStr.Trim(), out serviceEndTime))
                        {
                            mall.ServiceEndTime = serviceEndTime;
                        }
                        else
                        {
                            message += string.Format("服务到期时间【{0}】格式不正确", serviceEndTimeStr) + ",";
                        }
                    }


                    mall.BusinessManager = row["商务经理"].ToString();
                    mall.ProjectManager = row["项目经理"].ToString();
                    mall.CustomerManager = row["客户经理"].ToString();
                    mall.Manager = row["客户负责人"].ToString();
                    mall.ManagerPosition = row["负责人职位"].ToString();
                    mall.ManagerMobile = row["负责人电话"].ToString();
                    mall.ManagerEmail = row["负责人邮箱"].ToString();
                    mall.Contacts = row["客户对接人"].ToString();
                    mall.ContactsPosition = row["对接人职位"].ToString();
                    mall.ContactsMobile = row["对接人电话"].ToString();
                    mall.ContactsEmail = row["对接人邮箱"].ToString();
                    mall.MallArea = row["商场面积"].ToString();

                    var openTimeStr = row["开业时间"].ToString();
                    if (!string.IsNullOrWhiteSpace(openTimeStr))
                    {
                        DateTime openTime;
                        if (DateTime.TryParse(openTimeStr.Trim(), out openTime))
                        {
                            mall.OpenTime = openTime;
                        }
                        else
                        {
                            message += string.Format("开业时间【{0}】格式不正确", openTimeStr) + ",";
                        }
                    }


                    var lossStr = row["流失情况"].ToString();
                    if (!string.IsNullOrEmpty(lossStr))
                    {
                        switch (lossStr)
                        {
                            case "未流失":
                                mall.Loss = 1;
                                break;
                            case "已流失":
                                mall.Loss = 2;
                                break;
                            case "潜在流失":
                                mall.Loss = 3;
                                break;
                            default:
                                break;
                        }
                    }
                    var lossTimeStr = row["流失时间"].ToString();
                    if (!string.IsNullOrWhiteSpace(lossTimeStr))
                    {
                        DateTime lossTime;
                        if (DateTime.TryParse(lossTimeStr.Trim(), out lossTime))
                        {
                            mall.LossTime = lossTime;
                        }
                        else
                        {
                            message += string.Format("流失时间【{0}】格式不正确", lossTimeStr) + ",";
                        }
                    }


                    mall.LossReason = row["流失原因"].ToString();

                    var lossType = row["流失原因分类"].ToString();
                    if (!string.IsNullOrEmpty(lossType))
                    {
                        switch (lossType)
                        {
                            case "被收购":
                                mall.LossTypeID = 1;
                                break;
                            case "倒闭":
                                mall.LossTypeID = 2;
                                break;
                            case "更换供应商":
                                mall.LossTypeID = 3;
                                break;
                            case "经营问题":
                                mall.LossTypeID = 4;
                                break;
                            case "未知原因":
                                mall.LossType = "";
                                mall.LossTypeID = 5;
                                break;
                            case "项目夭折":
                                mall.LossTypeID = 6;
                                break;
                            case "资金断裂":
                                mall.LossTypeID = 8;
                                break;
                            case "自建平台":
                                mall.LossTypeID = 9;
                                break;
                            default:
                                mall.LossTypeID = 0;
                                break;
                        }
                        mall.LossType = lossType;
                    }

                    mall.ThirdSupplier = row["更换供应商"].ToString();


                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        System.Console.WriteLine(hang + message);
                        LogError(hang + message);
                        continue;
                    }
                    else
                    {
                        updateMallList.Add(mall);
                        //System.Console.WriteLine("第{0}行数据组装完毕...", i + 2);
                        continue;
                    }


                }
                catch (Exception e)
                {
                    message = hang + string.Format("出现异常 Message:【{0}】 StackTrace:【{1}】", e.Message, e.StackTrace);
                    System.Console.WriteLine(message);
                    LogError(message);
                    continue;
                }
            }

            //System.Console.WriteLine("数据组装完毕，按Y开始执行...");

            //var r = System.Console.ReadLine();

            //if (r.Equals("Y"))
            //{
            foreach (var mall in updateMallList)
            {
                await mallRepo.FindOneAndUpdateAsync(t => t.ID == mall.ID, mall);

                if (mall.SignAreaID.HasValue)
                {
                    //await maintenanceRepo.ModifyAreaID(mall.ID, mall.SignAreaID.Value);
                }
                System.Console.WriteLine("商场【{0}】【{1}】更新成功", mall.ID, mall.Name);
            }
            //}
        }

        public static async Task UpdateMallOptionInfo2()
        {
            var fileName = ConfigurationManager.AppSettings["UpdateMallOptionInfo"];
            var filePath = Path.Combine(AppContext.BaseDirectory, fileName);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "全量", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误，无法读取到相关的数据...");
                return;
            }
            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");

            //省市区
            var Regions = await regionRepo.GetAll();

            List<Entity.Mall> updateMallList = new List<Entity.Mall>();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string hang = string.Format("第{0}行,( 商场ID={1})：", i + 2, dt.Rows[i]["商场ID"].ToString());
                var message = string.Empty;
                try
                {
                    var row = dt.Rows[i];
                    var mallId = Convert.ToInt64(row["商场ID"].ToString());
                    var mall = await mallRepo.GetAsync(t => t.ID == mallId);
                    if (mall == null)
                    {
                        message = string.Format("第{0}行，商场ID【{1}】不存在", i + 2, mallId);
                        System.Console.WriteLine(message);
                        LogError(message);
                        continue;
                    }

                    var cityName = row["城市"].ToString();
                    if (!string.IsNullOrEmpty(cityName))
                    {
                        var region = Regions.Find(t => t.Name == cityName.Trim() && t.Depth == 2);
                        if (region != null && region.ID > 0)
                        {
                            mall.CityID = Convert.ToInt64(region.ID);
                            mall.City = region.Name;
                        }
                        else
                        {
                            message += string.Format("城市【{0}】无效", cityName) + ",";
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        System.Console.WriteLine(hang + message);
                        LogError(hang + message);
                        continue;
                    }
                    else
                    {
                        updateMallList.Add(mall);
                        System.Console.WriteLine("第{0}行数据组装完毕", i + 2);
                        continue;
                    }


                }
                catch (Exception e)
                {
                    message = hang + string.Format("出现异常 Message:【{0}】 StackTrace:【{1}】", e.Message, e.StackTrace);
                    System.Console.WriteLine(message);
                    LogError(message);
                    continue;
                }
            }


            foreach (var mall in updateMallList)
            {
                await mallRepo.UpdateOneAsync(filterExp: t => t.ID == mall.ID,
                    update: MallRepo.Update.Set(x => x.CityID, mall.CityID).Set(x => x.City, mall.City));

                System.Console.WriteLine("商场【{0}】【{1}】更新成功", mall.ID, mall.Name);
            }

        }
    }
}
