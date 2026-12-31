using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Job.Desensitization;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.ExportProviders
{
    [DependencyIoc(typeof(GroupOrderExportProvider))]
    public class GroupOrderExportProvider : ExportProvider<GroupViewModel>
    {
        readonly IGroupFoundRepository _repository;
        readonly Log _log;
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            {"拼单单号","GroupOrderId" } ,
            { "开团时间","OpenGroupTimeDesc" } ,
            { "成团时间","FoundGroupSuccessTimeDesc" } ,
            { "团购ID","TuanId" } ,
            { "拼团商品名称","TuanName"} ,
            { "拼主用户名","NickName" } ,
            { "拼主手机号","Mobile"} ,
            { "成团所需人数","GroupPeopleNumber" } ,
            { "参团人数","OfferedNumber" } ,
            { "是否有拼主价","HasMasterPriceDesc"  } ,
            { "成团方式","FoundGroupWayDesc"  } ,
            { "拼单状态","GroupStatusDesc" } 
        };
        public GroupOrderExportProvider() : base(new Log(nameof(GroupOrderExportProvider)))
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupFoundRepository>();
        }

        protected override async Task<List<GroupViewModel>> GetList(string queryModel, int pageIndex, int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<GroupOrderQueryModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list = await _repository.GetGroupOrdersByQueryModel(model, pageIndex, limit);
            //实体转换
            var groupList = new List<GroupViewModel>();
            if (list.Count > 0)
            {
                var desensitizationModel = DesensitizationUtil.GetUserDesensitization(userId);

                groupList = list.Select(o => o.ToSub<GroupViewModel, GroupFound>()).ToList();
                foreach (var item in groupList)
                {
                    item.GroupOrderId = "PT" + item.ID.ToString().PadLeft(8, '0');
                    item.GroupStatusDesc = GetGroupStatusDesc(item.GroupStatus);
                    item.OpenGroupTimeDesc = item.OpenGroupTime == DateTime.MinValue ? "--" : item.OpenGroupTime.ToString("yyyy-MM-dd HH:mm:ss");
                    item.FoundGroupSuccessTimeDesc = item.FormSuccessTime == DateTime.MinValue ? "--" : item.FormSuccessTime.ToString("yyyy-MM-dd HH:mm:ss");
                    item.HasMasterPriceDesc = item.HasMasterPriceType.HasValue ? item.HasMasterPriceType.GetDescription() : "--";
                    item.FoundGroupWayDesc = item.FoundGroupWay.HasValue ? item.FoundGroupWay.GetDescription() : "--";
                    try
                    {
                        item.NickName = DesensitizationUtil.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: desensitizationModel.IsNickName);
                        item.Mobile = DesensitizationUtil.ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                    }
                    catch { }
                }
            }
            return groupList;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "拼单";
        }

        /// <summary>
        /// 获取拼团状态描述
        /// </summary>
        /// <param name="groupStatus"></param>
        /// <param name="orderRefundStatus"></param>
        /// <returns></returns>
        private string GetGroupStatusDesc(Enum.GroupStatus groupStatus)
        {
            string groupStatusDesc = "--";
            switch (groupStatus)
            {
                case GroupStatus.WaitOpen:
                case GroupStatus.Spelling:
                    groupStatusDesc = GroupStatus.Spelling.GetDescription();
                    break;
                case GroupStatus.SpellSuccess:
                    groupStatusDesc = GroupStatus.SpellSuccess.GetDescription();
                    break;
                case GroupStatus.SpellFailed:
                    groupStatusDesc = GroupStatus.SpellFailed.GetDescription();
                    break;
                default:
                    groupStatusDesc = "--";
                    break;
            }
            return groupStatusDesc;
        }
    }
}
