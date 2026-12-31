package com.jd.mallcoo.crm.job;

import com.jd.mallcoo.crm.job.quartz.QuartzService;
import com.jd.mallcoo.crm.job.service.jobs.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.ApplicationListener;
import org.springframework.context.event.ContextRefreshedEvent;
import org.springframework.stereotype.Component;

@Component
public class MyApplicationListener implements ApplicationListener<ContextRefreshedEvent> {

    @Autowired
    private QuartzService service;

    private static final String NOTIFY_JOB = "notifyJob";

    private static final String LADDER_TASK_JOB = "ladderTaskJob";

    private static final String BONUS_ORDER_JOB = "BonusOrde~rJob";

    private static final String BONUS_CLEAR_JOB = "BonusClearJob";

    private static final String REPORT_EXPORT_GROUP = "ReportExportGroup";

    private static final String CONSUME_BONUS_UNLOCKED_GROUP = "UnlockGroup";

    @Override
    public void onApplicationEvent(ContextRefreshedEvent contextRefreshedEvent) {

        service.deleteJob("memberRegisterJob", NOTIFY_JOB);
        service.deleteJob("userInfoUpdateJob", NOTIFY_JOB);
        service.deleteJob("userStateChangeJob", NOTIFY_JOB);
        service.deleteJob("memberStateChangeJob", NOTIFY_JOB);
        service.deleteJob("mobileChangeJob", NOTIFY_JOB);
        service.deleteJob("userRiskTypeChangeJob", NOTIFY_JOB);
        service.deleteJob("gradeChangeJob", NOTIFY_JOB);
        service.deleteJob("smsJob", NOTIFY_JOB);
        service.deleteJob("memberDegradeRemindJob", NOTIFY_JOB);
        service.deleteJob("memberUpgradeRemindJob", NOTIFY_JOB);
        service.deleteJob("pointsClearAlertJob", NOTIFY_JOB);
        service.deleteJob("bonusChangeJob", NOTIFY_JOB);
        service.deleteJob("bonusChangeBizJob", NOTIFY_JOB);
        service.deleteJob("pointOverMaxJob", NOTIFY_JOB);
        service.deleteJob("riskReviewJob", NOTIFY_JOB);
        service.deleteJob("consumeBonusDiscardJob", NOTIFY_JOB);
        service.deleteJob("memberCardTypeChangeJob", NOTIFY_JOB);
        service.deleteJob("consumeBonusJob", NOTIFY_JOB);
        service.deleteJob("memberRetainEventJob", NOTIFY_JOB);
        service.deleteJob("bonusExDeadlineChangeEventJob", NOTIFY_JOB);

        service.addJob(MemberRegisterJob.class, "memberRegisterJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(UserInfoUpdateJob.class, "userInfoUpdateJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(UserStateChangeJob.class, "userStateChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MemberStateChangeJob.class, "memberStateChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MobileChangeJob.class, "mobileChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(GradeChangeJob.class, "gradeChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(SmsJob.class, "smsJob", NOTIFY_JOB, "0/5 * * * * ?", null);
        service.addJob(UserRiskTypeChangeJob.class, "userRiskTypeChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MemberDegradeRemindJob.class, "memberDegradeRemindJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MemberUpgradeRemindJob.class, "memberUpgradeRemindJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(PointsClearAlertJob.class, "pointsClearAlertJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(BonusChangeJob.class, "bonusChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(BonusChangeBizJob.class, "bonusChangeBizJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(PointOverMaxJob.class, "pointOverMaxJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(RiskReviewJob.class, "riskReviewJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(ConsumeBonusDiscardJob.class, "consumeBonusDiscardJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MemberCardTypeChangeJob.class, "memberCardTypeChangeJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(ConsumeBonusJob.class, "consumeBonusJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(MemberRetainEventJob.class, "memberRetainEventJob", NOTIFY_JOB, "0/1 * * * * ?", null);
        service.addJob(BonusExDeadlineChangeEventJob.class, "bonusExDeadlineChangeEventJob", NOTIFY_JOB, "0/1 * * * * ?", null);

        // 定时任务失败重发 定时任务，每秒执行一次
        service.deleteJob("eventResendJob", NOTIFY_JOB);
        service.addJob(EventResendJob.class, "eventResendJob", NOTIFY_JOB, "0/1 * * * * ?", null);

        // 定时任务删除旧数据 定时任务，每天凌晨4点到5点间，每1分钟执行一次
        service.deleteJob("eventRemoveJob", NOTIFY_JOB);
        service.addJob(EventRemoveJob.class, "eventRemoveJob", NOTIFY_JOB, "0 1-59 4 * * ? ", null);


        //region 升降级

        service.deleteJob("ladderMemberUpJob", LADDER_TASK_JOB);
        service.deleteJob("ladderMemberPreDeBackrollJob", LADDER_TASK_JOB);
        service.deleteJob("ladderMemberDeTaskJob", LADDER_TASK_JOB);
        service.deleteJob("ladderMemberPreDeTaskJob", LADDER_TASK_JOB);
        service.deleteJob("ladderMemberDeRemindJob", LADDER_TASK_JOB);
        service.deleteJob("reomoveMemberPreDeJob", LADDER_TASK_JOB);

        //升级job（每秒执行一次）
        service.addJob(LadderMemberUpJob.class, "ladderMemberUpJob", LADDER_TASK_JOB, "0/1 * * * * ?", null);
        //根据重算表重算预降级服务(每分钟执行一次)
        service.addJob(LadderMemberPreDeBackrollJob.class, "ladderMemberPreDeBackrollJob", LADDER_TASK_JOB, "0 0/1 * * * ?", null);
        //根据预降级表进行降级服务(每天凌晨0点执行)
        service.addJob(LadderMemberDeTaskJob.class, "ladderMemberDeTaskJob", LADDER_TASK_JOB, "0 0 0 * * ?", null);
        //根据Task表生产降级预计算（每秒执行一次）
        service.addJob(LadderMemberPreDeTaskJob.class, "ladderMemberPreDeTaskJob", LADDER_TASK_JOB, "0/1 * * * * ?", null);
        //预降级提醒服务(每天凌晨0点执行)
        service.addJob(LadderMemberDeRemindJob.class, "ladderMemberDeRemindJob", LADDER_TASK_JOB, "0 0 0 * * ?", null);
        //物理删除一个月以前的预降级逻辑删除数据(每天凌晨4点执行)
        service.addJob(ReomoveMemberPreDeJob.class, "reomoveMemberPreDeJob", LADDER_TASK_JOB, "0 0 4 * * ?", null);

        //endregion

        //region 积分订单

        service.deleteJob("bonusOrderImportBonusOrderJob", BONUS_ORDER_JOB);
        service.deleteJob("bonusOrderConsumerProductBonusJob", BONUS_ORDER_JOB);
        service.deleteJob("bonusOrderConsumerProductBonusJob2", BONUS_ORDER_JOB);
        service.deleteJob("bonusOrderUserBackrollJob", BONUS_ORDER_JOB);
        service.deleteJob("bonusOrderBasicBonusClearUpdateJob", BONUS_ORDER_JOB);
        service.deleteJob("bonusOrderInspectJob", BONUS_ORDER_JOB);

        //积分变更记录数据导入到积分订单任务表中(每秒执行一次)
        service.addJob(BonusOrderImportBonusOrderJob.class, "bonusOrderImportBonusOrderJob", BONUS_ORDER_JOB, "0/1 * * * * ?", null);
        //基础积分生产，积分使用，活动积分生产(每秒执行一次)
        service.addJob(BonusOrderConsumerProductBonusJob.class, "bonusOrderConsumerProductBonusJob", BONUS_ORDER_JOB, "0/1 * * * * ?", null);
        //基础积分生产，积分使用，活动积分生产(每秒执行一次)
        service.addJob(BonusOrderConsumerProductBonusJob2.class, "bonusOrderConsumerProductBonusJob2", BONUS_ORDER_JOB, "0/1 * * * * ?", null);
        //用户积分重算（每分钟执行一次）
        service.addJob(BonusOrderUserBackrollJob.class, "bonusOrderUserBackrollJob", BONUS_ORDER_JOB, "0 0/1 * * * ?", null);
        //基础积分清理计划更改（每天22点执行）
        service.addJob(BonusOrderBasicBonusClearUpdateJob.class, "bonusOrderBasicBonusClearUpdateJob", BONUS_ORDER_JOB, "0 0 2 * * ?", null);
        //预清零记录自动化检测（每10分钟执行一次）
        service.addJob(BonusOrderInspectJob.class, "bonusOrderInspectJob", BONUS_ORDER_JOB, "0 0/10 * * * ?", null);

        //endregion

        //region 积分清零

        service.deleteJob("BonusClearAddTaskBonusOrderClearRemindJob", BONUS_CLEAR_JOB);
        service.deleteJob("bonusClearBasicBonusClearJob", BONUS_CLEAR_JOB);
        service.deleteJob("bonusClearBonusClearTaskJob", BONUS_CLEAR_JOB);
        service.deleteJob("bonusClearBonusClearTaskJob2", BONUS_CLEAR_JOB);
        service.deleteJob("bonusClearRemindJob", BONUS_CLEAR_JOB);
        service.deleteJob("reomoveProjectExpireBonusJob", BONUS_CLEAR_JOB);

        //发送消息提醒任务(每天0点执行)
        service.addJob(BonusClearAddTaskBonusOrderClearRemindJob.class, "BonusClearAddTaskBonusOrderClearRemindJob", BONUS_CLEAR_JOB, "0 0 0 * * ?", null);
        //积分清零（每天凌晨执行）
        service.addJob(BonusClearBasicBonusClearJob.class, "bonusClearBasicBonusClearJob", BONUS_CLEAR_JOB, "0 0 0 * * ?", null);
        //积分清零任务表清零(每10秒钟执行)
        service.addJob(BonusClearBonusClearTaskJob.class, "bonusClearBonusClearTaskJob", BONUS_CLEAR_JOB, "0/10 * * * * ?", null);
//        //积分清零任务表清零(每30秒钟执行)
//        service.addJob(BonusClearBonusClearTaskJob2.class, "bonusClearBonusClearTaskJob2", BONUS_CLEAR_JOB, "0/30 * * * * ?", null);
        //发送消息提醒消息(每30秒执行)
        service.addJob(BonusClearRemindJob.class, "bonusClearRemindJob", BONUS_CLEAR_JOB, "0/30 * * * * ?", null);
        //物理删除预清零记录，UpdateTime为30天以前的
        service.addJob(ReomoveProjectExpireBonusJob.class, "reomoveProjectExpireBonusJob", BONUS_CLEAR_JOB, "0 0 3 * * ?", null);

        //endregion

        //region 积分对账单

        String reportFormsExportJobName = "CrmReportFormsExportJob";
        service.deleteJob(reportFormsExportJobName, REPORT_EXPORT_GROUP);
        // crm报表生成任务（每10s执行）
        service.addJob(CrmReportFormsExportJob.class, reportFormsExportJobName, REPORT_EXPORT_GROUP, "0/10 * * * * ?", null);

        //endregion

        // 退货退积分处理中任务（每5s执行）
        String consumeBonusUnlockedJobName = "ConsumeBonusUnlockedJob";
        service.deleteJob(consumeBonusUnlockedJobName, CONSUME_BONUS_UNLOCKED_GROUP);
        service.addJob(ConsumeBonusUnlockedJob.class, consumeBonusUnlockedJobName, CONSUME_BONUS_UNLOCKED_GROUP, "0/5 * * * * ?", null);
    }
}
