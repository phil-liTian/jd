using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.Repository;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.Business
{
    public class MemberReimplementationBusiness
    {
        private MemberReimplementationTaskRepo Tasks => RepositoryContainer.Resolve<MemberReimplementationTaskRepo>();
        private MallRepo Malls => RepositoryContainer.Resolve<MallRepo>();

        public async Task<MemberReimplementationTask> PreviewAsync(long mallId, MemberReimplementationOperation operation, DevConfigUser actor)
        {
            if (mallId <= 0 || !MemberReimplementationRules.IsValid(operation) || actor == null || actor.ID <= 0)
                throw new ArgumentException("请选择有效的项目和操作");
            var mall = await Malls.GetAsync(t => t.ID == mallId, readPreference: ReadPreference.Primary);
            if (mall == null) throw new ArgumentException("项目不存在");
            var task = new MemberReimplementationTask
            {
                ID = Guid.NewGuid().ToString("N"), MallID = mall.ID, MallName = mall.Name, Operation = operation,
                OperatorID = actor.ID, Operator = actor.Account
            };
            await new MemberReimplementationDataRepo(Tasks).CaptureAsync(task);
            task.CreateTimeUtc = DateTime.UtcNow;
            return task;
        }

        public async Task<string> StartAsync(MemberReimplementationTask preview, DevConfigUser actor, string confirmation, string reason, bool acknowledged)
        {
            var now = DateTime.UtcNow;
            var error = MemberReimplementationRules.ValidateConfirmation(preview, actor?.ID ?? 0, confirmation, reason, acknowledged);
            if (error != null) return error;
            if (preview.OperatorID != actor.ID || MemberReimplementationRules.IsPreviewExpired(preview.CreateTimeUtc, now))
                return "预览已过期或登录账号已改变，请重新预览";
            var mall = await Malls.GetAsync(t => t.ID == preview.MallID, readPreference: ReadPreference.Primary);
            if (mall == null || mall.Name != preview.MallName) return "项目资料已改变，请重新选择项目并预览";
            preview.Operator = actor.Account;
            preview.Reason = reason.Trim();
            preview.CreateTimeUtc = now;
            preview.UpdateTimeUtc = now;
            preview.LeaseUntilUtc = now;
            preview.Active = true;
            preview.State = MemberReimplementationState.Pending;
            preview.Actions.Add(Action("开始", actor, reason, now));
            await new MemberReimplementationDataRepo(Tasks).CaptureAsync(preview);
            return await Tasks.CreateAsync(preview);
        }

        public async Task<string> ControlAsync(string taskId, DevConfigUser actor, string confirmation, string reason, bool acknowledged, bool cancel)
        {
            var task = await Tasks.GetAsync(taskId, readPreference: ReadPreference.Primary);
            if (task == null || actor == null || actor.ID <= 0) return "任务不存在或登录已失效";
            var now = DateTime.UtcNow;
            var error = MemberReimplementationRules.ValidateConfirmation(task, actor.ID, confirmation, reason, acknowledged);
            if (error != null)
                return cancel ? "取消任务也需核对项目并填写1至500字符原因；已执行的数据不会恢复" : error;
            return await Tasks.ControlAsync(task, cancel, Action(cancel ? "取消" : "继续", actor, reason, now))
                ? null : "任务正在执行、已结束或状态已改变，请刷新后重试";
        }

        private static MemberReimplementationAction Action(string action, DevConfigUser actor, string reason, DateTime now) =>
            new MemberReimplementationAction { Action = action, OperatorID = actor.ID, Operator = actor.Account, Reason = reason.Trim(), TimeUtc = now };
    }
}
