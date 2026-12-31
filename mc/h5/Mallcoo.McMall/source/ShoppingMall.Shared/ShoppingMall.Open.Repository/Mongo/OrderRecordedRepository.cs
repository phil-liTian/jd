using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Repository
{
    /// <summary>
    /// 订单记录表
    /// </summary>
    public class OrderRecordedRepository : ShoppingMallOpenBaseRepository_Mongo<OrderRecorded, string>
    {
        /// <summary>
        /// 支付完成新增订单记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public OrderRecorded AddOrderRecorded(OrderRecorded model)
        {
            base.Insert(model);
            if (!string.IsNullOrEmpty(model.ID))
            {
                return model;
            }
            else
            {
                return null;
            }
        }

        //public List<OrderRecorded> GetAll()
        //{
        //    return this.GetList(r => r.IsProcessed == false && r.ExecuteCount > 0).ToList();
        //}

        public List<OrderRecorded> GetList_Search(long mid,DateTime? startTime, DateTime? endTime, string orderNo, int pageSize, int pageIndex,out long orCount)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.IsProcessed == false && x.ExecuteCount > 0);
            if (startTime.HasValue)
            {
                filter = Filter.And(Filter.Where(x => x.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(Filter.Where(x => x.CreateTime <= endTime));
            }
            if (!string.IsNullOrWhiteSpace(orderNo))
            {
                filter = Filter.And(Filter.Where(x => x.OrderNo == orderNo));
            }
            orCount = this.Count(filter: filter);
            var sort = Sort.Descending(x => x.CreateTime);
            return this.GetList(filter: filter, sort: sort, limit: pageSize, skip: ((pageIndex - 1) * pageSize));
        }

        public void Send()
        {
            //this.Update(r => r.IsProcessed == false && r.ExecuteCount > 0, r => r.Set(t => t.ExecuteCount, 0), MongoDB.Driver.UpdateFlags.Multi);
            this.UpdateMany(r => r.IsProcessed == false && r.ExecuteCount > 0, r => r.Set(t => t.ExecuteCount, 0));
        }


        public void Send(string id)
        {
            //this.Update(r => r.ID == id, r => r.Set(t => t.ExecuteCount, 0));
            this.UpdateOne(r => r.ID == id, r => r.Set(t => t.ExecuteCount, 0));
        }
    }
}
