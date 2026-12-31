using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.ExportProviders
{
    /// <summary>
    /// 企微配置
    /// </summary>
    [DependencyIoc(typeof(EnterpriseConfigExportProvider))]
    public class EnterpriseConfigExportProvider : ExportProvider<EnterpriseConfigViewModel>
    {
        readonly IEnterpriseConfigRepository _repository;
        readonly Log _log=null;
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            {"ID","ID" } ,
            { "配置名称","Name" } ,
            { "展示开始时间","ShowBeginTimeDesc" } ,
            { "展示结束时间","ShowEndTimeDesc" } ,
            { "状态","StatusDesc"} ,
            { "操作人","Updator" } ,
            { "操作时间","UpdateTime"} 
        };
        public EnterpriseConfigExportProvider() : base(new Log(nameof(EnterpriseConfigExportProvider)))
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IEnterpriseConfigRepository>();
        }

        protected override async Task<List<EnterpriseConfigViewModel>> GetList(string queryModel, int pageIndex, int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<EnterpriseConfigQueryModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list = await _repository.GetConfigListByQueryModel(model, pageIndex, limit);
            //实体转换
            var configList = new List<EnterpriseConfigViewModel>();
            if (list.Count > 0)
            {
                configList = list.Select(o => o.ToSub<EnterpriseConfigViewModel, EnterpriseConfig>()).ToList();
                foreach (var item in configList)
                {
                    item.StatusDesc = item.Status.Description();
                    item.ShowBeginTimeDesc = item.PeriodType== Enum.PeriodType.LongTerm ? "长期有效" : item.ShowBeginTime.ToString("yyyy-MM-dd HH:mm");
                    item.ShowEndTimeDesc = item.PeriodType == Enum.PeriodType.LongTerm ? "长期有效" : item.ShowEndTime.ToString("yyyy-MM-dd HH:mm");
                }
            }
            return configList;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "企微配置";
        }
    }
}
