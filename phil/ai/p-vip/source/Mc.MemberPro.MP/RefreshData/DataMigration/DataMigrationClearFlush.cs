using Mc.MemberPro.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.DataMigration
{
    /// <summary>
    /// 清理刷数据程序
    /// </summary>
    public class DataMigrationClearFlush
    {
        /// <summary>
        /// 付费会员仓储
        /// </summary>
        private readonly MemberPlusRepo memberPlusRep;

        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly OrderRepo orderRep;

        /// <summary>
        /// 订单过期任务表仓储
        /// </summary>
        private readonly OrderExpireTaskRepository orderExpireTaskRep;

        public DataMigrationClearFlush(MemberPlusRepo memberPlusRepo, OrderRepo orderRepo, OrderExpireTaskRepository orderExpireTaskRepository)
        {
            this.memberPlusRep = memberPlusRepo;
            this.orderRep = orderRepo;
            this.orderExpireTaskRep = orderExpireTaskRepository;
        }

        public async Task Start()
        {
            Console.WriteLine("开始清理数据");
            Console.WriteLine("本次清理条件为 x => x.MallID == 12643 && x.Creator == \"数据迁移\" && x.CreateTime <= DateTime.Parse(\"2023-08-16 06:00:00\")");

            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("开始清理 付费会员 数据");
            var deleteMemberFilter = MemberPlusRepo.Filter.Where(x => x.MallID == 12643 && x.Creator == "数据迁移" && x.CreateTime <= DateTime.Parse("2023-08-16 06:00:00"));
            var memberResult = await memberPlusRep.DeleteManyAsync(deleteMemberFilter, MongoDB.Driver.WriteConcern.Acknowledged);
            Console.WriteLine("付费会员数据清理完成，本次共清理 {0} 条数据", memberResult.DeletedCount);


            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("开始清理 订单 数据");
            var deleteOrderFilter = OrderRepo.Filter.Where(x => x.MallID == 12643 && x.Creator == "数据迁移" && x.CreateTime <= DateTime.Parse("2023-08-16 06:00:00"));
            var orderResult = await orderRep.DeleteManyAsync(deleteOrderFilter, MongoDB.Driver.WriteConcern.Acknowledged);
            Console.WriteLine("订单数据清理完成，本次共清理 {0} 条数据", orderResult.DeletedCount);

            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("开始清理 订单过期任务表 数据");
            var deleteOrderExpireTaskFilter = OrderExpireTaskRepository.Filter.Where(x => x.MallID == 12643 && x.CreateTime <= DateTime.Parse("2023-08-16 06:00:00") && x.CreateTime >= DateTime.Parse("2023-08-16 00:30:00"));
            var orderExpireTaskResult = await orderExpireTaskRep.DeleteManyAsync(deleteOrderExpireTaskFilter, MongoDB.Driver.WriteConcern.Acknowledged);
            Console.WriteLine("订单过期任务表数据清理完成，本次共清理 {0} 条数据", orderExpireTaskResult.DeletedCount);

            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("恭喜，本次数据全部清理完成");
        }
    }
}
