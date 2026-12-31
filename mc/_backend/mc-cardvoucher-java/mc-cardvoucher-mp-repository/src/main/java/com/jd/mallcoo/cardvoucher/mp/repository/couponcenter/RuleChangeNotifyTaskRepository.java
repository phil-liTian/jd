package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.jd.mallcoo.cardvoucher.entity.couponcenter.RuleChangeNotifyTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 券中心 - 各渠道券模板变更通知任务表仓储
 * 对应 C#: RuleChangeNotifyTaskRepository
 */
@Repository
public class RuleChangeNotifyTaskRepository extends CouponCenterBaseRepository<RuleChangeNotifyTask, Long> {

    /**
     * 新增一条数据
     *
     * @param entity 任务实体
     * @return 创建的任务实体
     */
    public RuleChangeNotifyTask add(RuleChangeNotifyTask entity) {
        insert(entity);
        return entity;
    }

    /**
     * 新增一条数据
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @param cvrID   券规则ID
     * @param cvrNo   券规则编号
     * @return 创建的任务实体
     */
    public RuleChangeNotifyTask add(long groupID, long mallID, long cvrID, String cvrNo) {
        RuleChangeNotifyTask entity = new RuleChangeNotifyTask();
        entity.setGroupID(groupID);
        entity.setMallID(mallID);
        entity.setPlatformType(1); // PLATFORMTYPE_VALUE = 1
        entity.setPlatformID(cvrID);
        entity.setPlatformRuleNo(cvrNo);
        entity.setTaskStatus(1);
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdateTime(LocalDateTime.now());
        return add(entity);
    }

    /**
     * 新增一条数据（V2，基于组织架构节点）
     *
     * @param nodeID 组织架构节点ID
     * @param cvrID  券规则ID
     * @param cvrNo  券规则编号
     * @return 创建的任务实体
     */
    public RuleChangeNotifyTask add(long nodeID, long cvrID, String cvrNo) {
        RuleChangeNotifyTask entity = new RuleChangeNotifyTask();
        entity.setNodeID(nodeID);
        entity.setPlatformType(1); // PLATFORMTYPE_VALUE = 1
        entity.setPlatformID(cvrID);
        entity.setPlatformRuleNo(cvrNo);
        entity.setTaskStatus(1);
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdateTime(LocalDateTime.now());
        return add(entity);
    }
}
