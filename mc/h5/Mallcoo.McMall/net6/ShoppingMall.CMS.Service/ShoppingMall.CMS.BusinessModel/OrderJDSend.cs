using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderJDSend
    {
        public long OrderID { get; set; }

        public int WaybillCount { get; set; }

        public decimal Weight { get; set; }

        public decimal Volume { get; set; }

        public DateTime? PickUpStartTime { get; set; }

        public DateTime? PickUpEndTime { get; set; }

        public DateTime? ExpectFinishTime { get; set; }

        public int GoodsType { get; set; }

        public long MallID { get; set; }

        public OrderJDSend()
        {
            Weight = 1;
            Volume = 1;
        }

        public void Vaild()
        {
            if (this.OrderID <= 0)
            {
                throw new Exception("订单编号不存在");
            }

            else if (WaybillCount <= 0)
            {
                throw new Exception("请输入包裹数量");
            }
            //else if (Weight<=0)
            //{
            //    throw new Exception("请输入重量");
            //}
            //else if (Volume<=0)
            //{
            //    throw new Exception("请输入体积");
            //}
            else if (PickUpStartTime == DateTime.MinValue)
            {
                throw new Exception("请选择预约提货时间开始");
            }
            //else if (PickUpEndTime == DateTime.MinValue)
            //{
            //    throw new Exception("请选择预约提货结束时间");
            //}
            else if (PickUpStartTime < DateTime.Now)
            {
                throw new Exception("时间已过期，请重新选择");
            }

            //用户未选择期望配送时段，自动按预约提货时间+2小小时
            else if (ExpectFinishTime == DateTime.MinValue)
            {
                ExpectFinishTime = this.PickUpStartTime.Value.AddHours(2);
            }
        }
    }

    public class OrderJDSendCancel
    {
        public long OrderID { get; set; }
        
        public long MallID { get; set; }
        public void Vaild()
        {
            if (this.OrderID <= 0)
            {
                throw new Exception("订单编号不存在");
            }
        }
    }
}
