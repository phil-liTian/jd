using System;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    public static class MemberReimplementationService
    {
        public static Task<ResponseModel> ExecuteAsync(int batchSize = 100) =>
            new MemberReimplementationExecutor(new MemberReimplementationDataRepo(), UserAuthService.LoginOut).ExecuteAsync(batchSize);
    }

    public class MemberReimplementationExecutor
    {
        private readonly IMemberReimplementationStore store;
        private readonly Func<string, Task<ResponseModel>> logout;
        private readonly Func<DateTime> clock;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public MemberReimplementationExecutor(IMemberReimplementationStore store, Func<string, Task<ResponseModel>> logout,
            Func<DateTime> clock = null)
        {
            this.store = store;
            this.logout = logout;
            this.clock = clock ?? (() => DateTime.UtcNow);
        }

        public async Task<ResponseModel> ExecuteAsync(int batchSize)
        {
            if (batchSize < 1 || batchSize > 100) return new ResponseModel { Code = -1, Message = "批量大小须为1至100" };
            MemberReimplementationTask task = null;
            try
            {
                task = await store.ClaimAsync(clock());
                if (task == null) return new ResponseModel { Code = 1, Message = "没有可执行任务" };
                var deadline = clock().AddSeconds(40);
                if (!CanContinue(deadline) || !await store.RenewAsync(task, clock())) return LostLease();
                if (task.Phase < 2)
                {
                    using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(40));
                    task = await store.CleanBatchAsync(task, batchSize, cancellation.Token);
                }
                else
                {
                    var users = await store.GetUsersAsync(task, batchSize);
                    foreach (var user in users)
                    {
                        if (!CanContinue(deadline)) break;
                        if (!await store.RenewAsync(task, clock())) return LostLease();
                        if (string.IsNullOrEmpty(user.Token)) task.EmptyTokens++;
                        else
                        {
                            var succeeded = false;
                            try { succeeded = (await logout(user.Token))?.Code == 1; }
                            catch (Exception ex)
                            {
                                Log.Error("会员重新实施退出登录异常 TaskID={0} MallID={1} UserID={2} ExceptionType={3}",
                                    task.ID, task.MallID, user.ID, ex.GetType().Name);
                            }
                            if (succeeded) task.LogoutSucceeded++;
                            else
                            {
                                task.LogoutFailed++;
                                if (task.FailedUserSamples.Count < 20) task.FailedUserSamples.Add(user.ID);
                                Log.Error("会员重新实施退出登录失败 TaskID={0} MallID={1} UserID={2}", task.ID, task.MallID, user.ID);
                            }
                        }
                        task.UserCursor = user.ID;
                        task.UsersProcessed++;
                        if (!await store.SaveAsync(task, clock(), false)) return LostLease();
                    }
                    if (users.Count == 0)
                    {
                        task.State = task.LogoutFailed == 0 ? MemberReimplementationState.Completed : MemberReimplementationState.CompletedWithErrors;
                        task.Active = false;
                        task.LastError = task.LogoutFailed == 0 ? null : $"退出登录失败{task.LogoutFailed}人，请按任务ID查询日志处理";
                    }
                }
                if (!await store.SaveAsync(task, clock(), true)) return LostLease();
                Log.Info("会员重新实施批次完成 TaskID={0} MallID={1} Phase={2} UsersProcessed={3} LogoutFailed={4}",
                    task.ID, task.MallID, task.Phase, task.UsersProcessed, task.LogoutFailed);
                return new ResponseModel { Code = task.LogoutFailed > 0 ? -1 : 1, Message = $"任务{task.ID}本批次完成，退出失败{task.LogoutFailed}人" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "会员重新实施批次失败 TaskID={0} MallID={1}", task?.ID, task?.MallID);
                if (task != null)
                {
                    try { await store.FailAsync(task, clock()); }
                    catch (Exception recordError) { Log.Error(recordError, "会员重新实施失败状态保存失败 TaskID={0}", task.ID); }
                }
                return new ResponseModel { Code = -1, Message = "重新实施批次失败，请检查任务记录和日志" };
            }
        }

        private bool CanContinue(DateTime deadline) => clock() < deadline;
        private static ResponseModel LostLease() => new ResponseModel { Code = -1, Message = "任务租约已失效，本次停止处理" };
    }
}
