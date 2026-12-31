package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.MpSendMsgGroupTask;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;

/**
 * 后台发券结束后的给用户发送消息聚合任务表 仓储
 * 对应 C#: MpSendMsgGroupTaskRepository
 */
@Repository
public class MpSendMsgGroupTaskRepository extends ExtCardVoucherBaseRepository<MpSendMsgGroupTask, Long> {

    /**
     * 需要处理的任务状态
     */
    private List<Integer> needHandleTaskStatusList = Arrays.asList(TaskStatusEnum.Wait.getCode(), TaskStatusEnum.Fail.getCode());

    /**
     * 添加一条数据
     *
     * @param nodeID    组织架构节点ID
     * @param mppicrID  发券规则ID
     */
    public void add(long nodeID, long mppicrID) {
        MpSendMsgGroupTask entity = new MpSendMsgGroupTask();
        entity.setNodeID(nodeID);
        entity.setMpPutInCouponRuleID(mppicrID);
        entity.setTaskStatus(0);
        entity.setCount(0);
        entity.setExecTime(LocalDateTime.now());
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdateTime(LocalDateTime.now());

        insert(entity);
    }

    /**
     * 获取一条待处理任务
     *
     * @param maxCount 最大重试次数
     * @return 任务实体
     */
    public MpSendMsgGroupTask getWait(int maxCount) {
        QueryWrapper<MpSendMsgGroupTask> qw = new QueryWrapper<>();
        qw.in("TaskStatus", needHandleTaskStatusList)
                .lt("`Count`", maxCount)
                .le("ExecTime", LocalDateTime.now())
                .ge("CreateTime", LocalDateTime.now().minusDays(3));

        UpdateWrapper<MpSendMsgGroupTask> uw = new UpdateWrapper<>();
        uw.in("TaskStatus", needHandleTaskStatusList)
                .lt("`Count`", maxCount)
                .le("ExecTime", LocalDateTime.now())
                .ge("CreateTime", LocalDateTime.now().minusDays(3))
                .setSql("`Count` = `Count` + 1")
                .set("ExecTime", LocalDateTime.now().plusMinutes(2))
                .set("`Desc`", "任务执行中")
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 结束任务
     *
     * @param id          任务ID
     * @param desc        描述
     * @param taskStatus  任务状态
     * @param execTime    执行时间
     */
    public void finish(long id, String desc, int taskStatus, LocalDateTime execTime) {
        UpdateWrapper<MpSendMsgGroupTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("TaskStatus", taskStatus)
                .set("`Desc`", desc)
                .set("UpdateTime", LocalDateTime.now());

        if (execTime != null) {
            uw.set("ExecTime", execTime);
        }

        updateOne(uw);
    }
}
