using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Entity.Lease;
using MongoDB.Repository;
using Mc.PayCenter.Protocol;
using Mc.Custom.MP.Repository;
using Mc.Custom.Enum.Deposit;
using Mc.Custom.Entity.Deposit;

namespace Mc.Custom.Service.HostWins.Job
{
    public class DepositJob : IJob
    {
        private string updator = "定制站点服务";
        private long updatorID = 0;
        DepositPayListRepository depositPayRepository => RepositoryContainer.Resolve<DepositPayListRepository>();
        DepositConfigRepository depositConfigRepository => RepositoryContainer.Resolve<DepositConfigRepository>();
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {

            var configs = await depositConfigRepository.GetListAsync(o => o.MallID > 0);
            foreach (var config in configs)
            {
                //处理未支付订单
                await NotPayOrder(config);
            }
        }

        private async Task NotPayOrder(DepositConfig config)
        {
            var tagTime = DateTime.Now.AddMinutes(-15);
            var orders = await depositPayRepository.GetListAsync(o => o.MallID == config.MallID && o.Status == DepositPayStatus.WaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付订单
                if (order.CreateTime.HasValue)
                {
                    if (order.CreateTime.Value < tagTime)
                    {
                        order.Status = DepositPayStatus.Cancel;
                        if (order.Logs == null)
                        {
                            order.Logs = new List<DepositPayOrderRecordLog>();
                        }
                        order.Logs.Add(new DepositPayOrderRecordLog()
                        {
                            Operation = $"业务系统 ---> 支付超时，订单状态变更为:已取消",
                            UpdatorID = updatorID,
                            Updator = updator,
                            UpdateTime = DateTime.Now
                        });
                        await depositPayRepository.ChangeStatusByOrderNoAsync(order);
                    }
                }
               
            }
        }




    }
}
