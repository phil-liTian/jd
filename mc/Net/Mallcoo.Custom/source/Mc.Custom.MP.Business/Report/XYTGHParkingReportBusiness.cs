using Mc.Custom.Entity.CustomReport;
using Mc.Custom.MP.Repository.CustomReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Report
{
    public class XYTGHParkingReportBusiness
    {
        XYTGHParkingReportConfigRepository parkingReportConfigRepository => MongoDB.Repository.RepositoryContainer.Resolve<XYTGHParkingReportConfigRepository>();
        //XYTGHParkingReportConfigTRepository parkingReportConfigTRepository => MongoDB.Repository.RepositoryContainer.Resolve<XYTGHParkingReportConfigTRepository>();
        //public async Task DeleteTAll()
        //{
        //    await parkingReportConfigTRepository.DeleteManyAsync(o => o.ID > -1);
        //}
        public async Task<XYTGHParkingReportConfigItem> GetConfigItem(long mallId, long id, string title)
        {
            var config = await parkingReportConfigRepository.GetAsync(o => o.MallID == mallId && o.IsDel == false && o.ID == id);
            if (config != null)
            {
                if (config.ConfigItems.Exists(o => o.Title == title))
                {
                    return config.ConfigItems.Find(o => o.Title == title);
                }
            }
            return null;
        }

        public async Task<List<XYTGHParkingReportConfig>> GetConfigs(long mallId, DateTime startDate, DateTime endDate)
        {
            return await parkingReportConfigRepository.GetListAsync(mallId, startDate, endDate);
        }
        public async Task<List<XYTGHParkingReportConfig>> GetConfigs(long mallId)
        {
            return await parkingReportConfigRepository.GetListAsync(o => o.MallID == mallId && o.IsDel == false);
        }
        public async Task<XYTGHParkingReportConfig> GetConfigAsync(long mallId, long id)
        {
            return await parkingReportConfigRepository.GetAsync(o => o.MallID == mallId && o.ID == id && o.IsDel == false);
        }
        public async Task<List<XYTGHParkingReportConfigItem>> GetConfigItemsAsync(long mallId, long id)
        {
            var config = await parkingReportConfigRepository.GetAsync(o => o.MallID == mallId && o.ID == id && o.IsDel == false);
            if (config != null)
            {
                return config.ConfigItems.OrderByDescending(o => o.Rank).ToList();
            }
            return null;
        }
        public async Task SaveConfig(XYTGHParkingReportConfig config)
        {
            config.ConfigItems = config.ConfigItems.OrderByDescending(o => o.Rank).ToList();
            await parkingReportConfigRepository.SaveOne(config);
        }
        public async Task DeleteConfig(XYTGHParkingReportConfig config)
        {
            await parkingReportConfigRepository.DeleteOne(config);
        }

        public async Task SaveConfigs(List<XYTGHParkingReportConfig> configs)
        {
            if (configs != null && configs.Count > 0)
            {
                foreach (var config in configs)
                {
                    await parkingReportConfigRepository.SaveOne(config);
                }
            }
        }
    }
}
