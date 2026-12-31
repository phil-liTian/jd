using Mc.Coupon.API.ClientCode;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Xml.Linq;

namespace Mc.Tuan.Job.ExportProviders
{
    [DependencyIoc(typeof(TuanListExportProvider))]
    public class TuanListExportProvider : ExportProvider<TuanOfferModel>
    {
        readonly ITuanRepository _tuanRep;
        readonly ICategoryRepository _categoryRep;
        public TuanListExportProvider():base(new Log(nameof(TuanListExportProvider)))
        {
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _categoryRep = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
        }
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            { "团购ID","TuanID" } ,
            { "团购名称","TuanName" } ,
            { "排序权重","Weight" } ,
            { "团购分类","CategoryName" } ,
            { "团购类型","TuanType"} ,
            { "团购价","Price" } ,
            { "拼团价","GroupPrice" } ,
            { "是否支持积分抵扣","IsAllowScoreDeduct"} ,
            { "是否支持分账","EnableShareProfit"} ,
            { "是否支持退款","CanRefund" } ,
            { "库存","Stock" } ,
            { "展示开始时间","ShowBeginTime"  } ,
            { "展示结束时间","ShowEndTime"  } ,
            { "团购生效时间","BeginTime" } ,
            { "团购失效时间","EndTime" } ,
            { "拼团有效期(分钟)","GroupExpire" } ,
            { "特殊标签","Remarks" } 
        };

        protected override async Task<List<TuanOfferModel>> GetList(string queryModel,int pageIndex,int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<TuanListQueryModel>(queryModel);
            if(model == null)
                throw new Exception(string.Format(ExportConst.ArgumentNull,queryModel));
            var tuanList = await _tuanRep.GetTuanListByModel(model, pageIndex, limit);
            return await GetOfferList(tuanList);
        }

        async Task<List<TuanOfferModel>> GetOfferList(List<TuanOffer> tuanlist)
        {
            var list = new List<TuanOfferModel>();
            TuanOfferModel model;
            if (tuanlist != null && tuanlist.Count > 0)
            {
                var categoryIdList = tuanlist.Select(o => o.CategoryId).Distinct().ToList();
                if (categoryIdList.Any())
                {
                    var tuanCategories = await _categoryRep.GetByIds(categoryIdList);
                    foreach(var item in tuanlist)
                    {
                        model = new TuanOfferModel()
                        {
                            TuanID = item.ID,
                            TuanName = item.Name,
                            Weight = item.Weight,
                            TuanType = item.Type.GetDesc(),
                            Price = item.Price>0?(item.Price+""):"",
                            GroupPrice = item.GroupPrice>0 ? (item.GroupPrice + "") : "",
                            IsAllowScoreDeduct = item.IsAllowScoreDeduct ? "是" : "否",
                            EnableShareProfit = (item.EnableShareProfit.HasValue && item.EnableShareProfit.Value) ? "是" : "否",
                            CanRefund = item.CanRefund? "是" : "否",
                            Stock = item.Stock,
                            ShowBeginTime = item.ShowBeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ShowEndTime = item.ShowEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            BeginTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            GroupExpire = item.GroupExpire>0?item.GroupExpire.ToString():"",
                            Remarks = GetRemarks(item.Remarks)
                        };
                        var tuanCategory = tuanCategories.Find(x => x.ID == item.CategoryId);
                        if(tuanCategory != null && tuanCategory.ID > 0)
                        {
                            model.CategoryName = tuanCategory.Name;
                        }
                        list.Add(model);
                    }
                }
            }
            return list;
        }

        private string GetRemarks(List<Remark> remarks)
        {
            var remark = "";
            if(remarks != null && remarks.Count > 0)
            {
                try
                {
                    remark = string.Join(",", remarks.OrderBy(x => x.Order).ToList().Select(o => o.Text).ToList());
                }
                catch
                {

                }
            }
            return remark;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "团购列表";
        }
    }
}
