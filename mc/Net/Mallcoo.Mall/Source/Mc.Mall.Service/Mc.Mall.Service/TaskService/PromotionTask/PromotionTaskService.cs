using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    class PromotionTaskService
    {
        /// <summary>
        /// 执行job
        /// </summary>
        /// <returns></returns>
        public static async Task PromotionJob()
        {
            await ActivityStart();
        }

        /// <summary>
        /// 活动-活动开始提醒推送Job。消息中心1.0模板消息已下线，不再通过 TemplateMessageService 推送。
        /// </summary>
        /// <returns></returns>
        public static Task ActivityStart()
        {
            return Task.CompletedTask;
        }
    }
}
