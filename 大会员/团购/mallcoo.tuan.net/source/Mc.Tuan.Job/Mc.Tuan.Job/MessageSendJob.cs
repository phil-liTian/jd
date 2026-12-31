//using Mc.MessageCenter.Protocol.Std;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.Tuan.Job
{
    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(MessageSendJob))]
    public class MessageSendJob : DistributeJob
    {
        readonly IGroupMsgRepository _repository;
        static bool _running = false;
        static Log _log = new Log(nameof(MessageSendJob));
        public MessageSendJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupMsgRepository>();
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var list = await _repository.GetPreTask(100);
                if (list.Any())
                {
                    Task.WaitAll(list.Select(DoWork).ToArray());
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }
        }

        async Task DoWork(SendGroupMsgTask task)
        {
            try
            {
                //var request = new TemplateMessage
                //{
                //    BusinessId = "group",
                //    BusinessModuleId = "group",
                //    BusinessNodeId = "groupstart",
                //    MallId = (int)task.MallId,
                //    UserId = task.UserId,
                //    Parameters = new Dictionary<string, string>
                //    {
                //        { "mid",task.MallId.ToString()},
                //        { "tid",task.TuanId.ToString()},
                //        {"tuanname",task.TuanName },
                //        {"username",task.UserName },
                //        {"begintime",task.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") }
                //    }
                //};
                //var response = Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.Send(request);

                //await _repository.IncremCount(task, TaskState.Success);

                //这边做2.0的消息中心
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Event = "groupstart",
                    MallId = task.MallId,
                    Module = "group",
                    Order = new MessageCenter2.Client.Std.contract.OrderCollection() { },
                    Parameters = new Dictionary<string, string>()
                    {
                        { "mid",task.MallId.ToString()},
                        { "tid",task.TuanId.ToString()},
                        {"tuanname",task.TuanName },
                        {"username",task.UserName },
                        {"begintime",task.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") }
                    },
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
                        UserId = task.UserId
                    }
                });
                await _repository.IncremCount(task, TaskState.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                await _repository.IncremCount(task, errMsg: ex.Message);
            }
        }
    }
}
