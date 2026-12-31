package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.annotations.MobileDesensitized;
import com.jd.mallcoo.custom.common.enums.hj.TaskAuditStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskRewardResultEnum;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetTaskAuditListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetTaskProgressListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.TaskConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.TaskProgressResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTaskProgress;
import org.apache.commons.lang3.StringUtils;
import org.apache.kafka.common.protocol.types.Field;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;


@Repository
public class HJTaskProgressRepository extends BaseIDRepository<HJTaskProgress> {


    public Pager<TaskProgressResponse> qryTaskProgressListPage(GetTaskProgressListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getTaskForm() != null && req.getTaskForm() > 0) {
            criteria.and("TaskForm").is(req.getTaskForm());
        }
        if (req.getAuditStatus() != null && req.getAuditStatus() >= 0) {
            criteria.and("AuditStatus").is(req.getAuditStatus());
        }
        if (req.getRewardResult() != null && req.getRewardResult() >= 0) {
            criteria.and("RewardResult").is(req.getRewardResult());
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) { //展示结束时间大于等于搜索开始时间
            criteria.and(DBConsts.UPDATE_TIME).gte(req.getTimeStart()).lte(req.getTimeEnd());
        }

        List<Criteria> orConditions = new ArrayList<>();
        // 处理 TaskNo 的 OR 条件
        if (StringUtils.isNotEmpty(req.getTaskNo())) {
            orConditions.add(
                    new Criteria().orOperator(
                            Criteria.where("TaskName").regex(".*" + req.getTaskNo() + ".*"),
                            Criteria.where("TaskNo").is(req.getTaskNo())
                    )
            );
        }
        // 处理 UserMobile 的 OR 条件
        if (StringUtils.isNotEmpty(req.getUserMobile())) {
            try {
                Long userId = Long.parseLong(req.getUserMobile());
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("UserId").is(userId),
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            } catch (NumberFormatException e) {
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            }
        }
        // 合并所有 OR 条件到主查询（AND 逻辑）
        if (!orConditions.isEmpty()) {
            criteria.andOperator(orConditions.toArray(new Criteria[0]));
        }

//        criteria.andOperator(taskOrCriteria, mobileOrCriteria);

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        return getPage(req.getPageIndex(), req.getPageSize(), query, TaskProgressResponse.class, null);


    }


    public Pager<TaskProgressResponse> qryTaskAuditListPage(GetTaskAuditListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (StringUtils.isNotEmpty(req.getRecordNo())) {
            criteria.and("RecordNo").is(req.getRecordNo());
        }
        if (req.getAuditStatus() != null) {
            if(req.getAuditStatus() >= 0){
                criteria.and("AuditStatus").is(req.getAuditStatus());
            }
        }else{
            criteria.and("AuditStatus").ne(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }

        if (req.getTaskForm() != null && req.getTaskForm() > 0) {
            criteria.and("TaskForm").is(req.getTaskForm());
        }
        List<Criteria> andCriteria = new ArrayList<>();

        if (StringUtils.isNotEmpty(req.getTaskNo())) {
            Criteria title = Criteria.where("TaskName").regex(".*" + req.getTaskNo() + ".*");
            Criteria taskNo = Criteria.where("TaskNo").is(req.getTaskNo());
//            criteria.orOperator(title, taskNo);
            Criteria taskNoOrCriteria = new Criteria().orOperator(title, taskNo);
            andCriteria.add(taskNoOrCriteria);
        }
        if (StringUtils.isNotEmpty(req.getAuditUser())) {
            Criteria auditorCriteria = Criteria.where("Auditor").regex(".*" + req.getAuditUser() + ".*");
            Criteria auditorIdCriteria;
            try {
                Long auditorId = Long.valueOf(req.getAuditUser());
                auditorIdCriteria = Criteria.where("AuditorID").is(auditorId);
            } catch (NumberFormatException e) {
                auditorIdCriteria = null;
            }
            if (auditorIdCriteria != null) {
//                criteria.orOperator(auditorIdCriteria, auditorCriteria);
                Criteria auditorOrCriteria = new Criteria().orOperator(auditorIdCriteria, auditorCriteria);
                andCriteria.add(auditorOrCriteria);
            } else {
                andCriteria.add(auditorCriteria);
            }
        }
        if (StringUtils.isNotEmpty(req.getUserMobile())) {
            Criteria mobileCriteria = Criteria.where("Mobile").is(req.getUserMobile());
            Criteria userIdCriteria;
            try {
                Long userId = Long.valueOf(req.getUserMobile());
                userIdCriteria = Criteria.where("UserId").is(userId);
            } catch (NumberFormatException e) {
                userIdCriteria = null;
            }
            if (userIdCriteria != null) {
//                criteria.orOperator(userIdCriteria, mobileCriteria);
                Criteria userMobileOrCriteria = new Criteria().orOperator(userIdCriteria, mobileCriteria);
                andCriteria.add(userMobileOrCriteria);
            } else {
                andCriteria.add(mobileCriteria);
            }
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            andCriteria.add(Criteria.where("UpdateTime").gte(req.getTimeStart()).lte(req.getTimeEnd()));
        }

        if (req.getAuditTimeStart() != null && req.getAuditTimeEnd() != null) {
            andCriteria.add(Criteria.where("AuditTime").gte(req.getAuditTimeStart()).lte(req.getAuditTimeEnd()));
        }

        if (!andCriteria.isEmpty()) {
            criteria.andOperator(andCriteria.toArray(new Criteria[0]));
        }


        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        return getPage(req.getPageIndex(), req.getPageSize(), query, TaskProgressResponse.class, null);

//        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//
//        return getPage(req.getPageIndex(), req.getPageSize(), criteria, TaskProgressResponse.class, sortFunction, null);
    }

    /**
     * 审核 任务，仅校验审核通过及无需审核
     * @param mallID
     * @param taskNo
     * @param userId
     * @param hasDay
     * @return
     */
    public Long getCount(long mallID, Long tpID, String taskNo, Long userId, boolean hasDay, LocalDateTime taskTime){
        List<Integer> rewardResultList = new ArrayList<>(){{
//            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(rewardResultList).and(DBConsts.ID).ne(tpID);
        if(hasDay && taskTime != null){
            var now= taskTime;
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }

        return count(userTaskWhere);
    }

    /**
     * 查询任务数量
     */
    public long getCountByTaskNo(long mallID, long userId, String taskNo, boolean hasDay, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        if(hasDay){
            var now= LocalDateTime.now();
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        //todo count 主表
        return count(userTaskWhere);
    }

    /**
     * 指定刷数据验证
     */
    public long getCountByTaskNoAndTime(long mallID, long userId, String taskNo, LocalDateTime bindTime, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        if(bindTime != null){
            var startTime= LocalDateTime.of(bindTime.getYear(),bindTime.getMonth(),bindTime.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        //todo count 主表
        return count(userTaskWhere);
    }


    /**
     * 查询任务数量、任务绿能
     */
    public long getEnergyByTaskNo(long mallID, long userId, String taskNo, boolean hasDay, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        if(hasDay){
            var now= LocalDateTime.now();
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        Long result = sum(userTaskWhere, "EnergyValue", HJTaskProgress::getEnergyValue, "UserId");
        return result != null ? result : 0L;
    }


}
