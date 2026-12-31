package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.RuleEditJoinPartTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券模板变更适用商场任务 - 仓储
 * 对应 C#: RuleEditJoinPartTaskRepositoryAsync
 */
@Repository
public class RuleEditJoinPartTaskRepository extends ExtCardVoucherBaseRepository<RuleEditJoinPartTask, Long> {

    /**
     * 新增一条任务
     *
     * @param entity 任务实体
     */
    public void add(RuleEditJoinPartTask entity) {
        insert(entity);
    }

    /**
     * 查看指定任务是否已存在
     *
     * @param groupID 集团ID
     * @param cvrID   券模板ID
     * @return true：存在，false：不存在
     */
    public boolean isExists(long groupID, long cvrID) {
        QueryWrapper<RuleEditJoinPartTask> qw = new QueryWrapper<>();
        qw.eq("GroupID", groupID).eq("CVRID", cvrID);
        return count(qw) > 0;
    }

    /**
     * 获取一批待执行的任务
     *
     * @param limit 获取的数据条数
     * @return 任务列表
     */
    public List<RuleEditJoinPartTask> getWait(int limit) {
        QueryWrapper<RuleEditJoinPartTask> qw = new QueryWrapper<>();
        qw.ge("CVRID", 0);
        return getList(qw, limit);
    }

    /**
     * 完成任务
     *
     * @param id 任务ID
     */
    public void finish(Long id) {
        QueryWrapper<RuleEditJoinPartTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        delete(qw);
    }
}
