package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.enums.hj.TaskAuditStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetTaskProgressListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetTaskProgressResponse;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetUserInviteResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTaskProgress;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.DayOfWeek;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.time.temporal.TemporalAdjusters;
import java.util.ArrayList;
import java.util.List;


@Repository
public class HJTaskProgressRepository extends BaseIDRepository<HJTaskProgress> {

    public List<HJTaskProgress> getTaskProgressList(long mallID, long userId, List<String> taskNoList){
        List<Integer> rewardResultList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").in(taskNoList)
                .and("UserId").is(userId).and("AuditStatus").in(rewardResultList).and(DBConsts.IS_DEL).ne(true);

        return mongoTemplate.find(new Query(userTaskWhere), HJTaskProgress.class);
    }

    public long getTimeReadingTask(long mallID, long userId, long pageId, String taskNo){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("AchievementValue").is(String.valueOf(pageId)).and("UserId").is(userId).and("AuditStatus").in(auditStatusList)
                .and("TaskForm").is(TaskFormEnum.TimedReading.getCode());

        return count(userTaskWhere);
    }

    public long getInviteNewHelp(long mallID, long userId, long inviteUID, String taskNo){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("AchievementValue").is(String.valueOf(userId)).and("UserId").is(inviteUID).and("AuditStatus").in(auditStatusList).and("TaskForm").is(TaskFormEnum.Invite.getCode());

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
        //todo  count 主表
        return count(userTaskWhere, true);
    }

    /**
     * 查询周任务数量
     */
    public long getWeekCountByTaskNo(long mallID, long userId, String taskNo, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        var now= LocalDateTime.now();
//        var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
//        var endTime= startTime.plusDays(1);
        // 获取时间范围
        LocalDateTime weekStart = now.with(TemporalAdjusters.previousOrSame(DayOfWeek.MONDAY))
                .truncatedTo(ChronoUnit.DAYS); // 直接截断到天
        LocalDateTime weekEnd = weekStart.plusWeeks(1);

        Criteria endTimeWhere = Criteria.where("CreateTime").gte(weekStart);
        Criteria startTimeWhere = Criteria.where("CreateTime").lt(weekEnd);
        userTaskWhere.andOperator(startTimeWhere, endTimeWhere);

        //todo  count 主表
        return count(userTaskWhere, true);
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


    /**
     * 查询指定任务，指定商户，用户提交次数
     */
    public long getCountByShopID(long mallID, long userId, String shopId, String taskNo, boolean hasDay, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);
        userTaskWhere.orOperator(
                Criteria.where("AchievementValueDes").is(shopId),
                Criteria.where("AchievementValueRemark").is(shopId)
        );

        if(hasDay){
            var now= LocalDateTime.now();
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        //todo  count 主表
        return count(userTaskWhere, true);
    }

    /**
     * 查询关联任务完成数量
     */
    public List<HJTaskProgress> getTaskProgressByAchievementValue(long mallID, long userId, String taskNo, List<String> refIDs, boolean hasDay, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo).and("AchievementValue").in(refIDs)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        if(hasDay){
            var now= LocalDateTime.now();
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        return query(userTaskWhere);
    }

    /**
     * 查询 扫码 打卡 关联任务完成数量
     */
    public List<HJTaskProgress> getTaskProgressByCheckIDList(long mallID, long userId, String taskNo, List<String> checkIDs, boolean hasDay, Integer taskForm){
        List<Integer> auditStatusList = new ArrayList<>(){{
            add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
            add(TaskAuditStatusEnum.SUCCESS.getCode());
            add(TaskAuditStatusEnum.NO_AUDIT.getCode());
        }};
        Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(mallID).and("TaskNo").is(taskNo).and("AchievementValueDes").in(checkIDs)
                .and("UserId").is(userId).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskForm);

        if(hasDay){
            var now= LocalDateTime.now();
            var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var endTime= startTime.plusDays(1);
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
            userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
        }
        return query(userTaskWhere);
    }


    public Pager<GetUserInviteResponse> qryUserInviteListPage(GetEnergyRankListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("TaskClassification").is(TaskClassificationEnum.Invite.getCode())
                .and("TaskForm").is(TaskFormEnum.Invite.getCode()).and("AuditStatus").is(TaskAuditStatusEnum.NO_AUDIT.getCode())
                .and("UserId").is(req.getUserId());

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetUserInviteResponse.class, sortFunction, null);
    }



    public Pager<GetTaskProgressResponse.TaskProgressModel> qryTaskProgressListPage(GetTaskProgressListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserId").is(req.getUserId()).and("TaskForm").is(req.getTaskForm());

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetTaskProgressResponse.TaskProgressModel.class, sortFunction, null);
    }

}


