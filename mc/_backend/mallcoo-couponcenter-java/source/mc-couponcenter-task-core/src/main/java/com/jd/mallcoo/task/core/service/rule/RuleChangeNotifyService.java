package com.jd.mallcoo.task.core.service.rule;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.common.component.MqClientConfig;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.taskz.RuleChangeNotifyTask;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.RuleChangeNotifyMqModel;
import com.jd.mallcoo.task.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.task.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.task.core.repository.taskz.RuleChangeNotifyTaskRepository;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 渠道券模板变更发送通知事件任务service
 */
@Service
public class RuleChangeNotifyService {

    /**
     * 各渠道券模板变更通知任务表 仓储
     */
    @Autowired
    private RuleChangeNotifyTaskRepository ruleChangeNotifyTaskRep;

    /**
     * 券中心券模板仓储
     */
    @Autowired
    private CouponRuleRepository couponRuleRep;

    /**
     * 投放仓储
     */
    @Autowired
    private PutInCouponManageRepository putInCouponManageRep;

    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Autowired
    private MqClientConfig mqClientConfig;

    /**
     * 每批次获取的任务数量
     */
    private static final int LIMIT = 10;

    /**
     * 任务最大执行次数
     */
    private static final int MAX_COUNT = 3;

    /**
     * 渠道券模板变更发送通知事件
     *
     * @return JobResponse
     */
    public JobResponse<String> sendNotify() {
        // 获取一批待执行的任务
        List<RuleChangeNotifyTask> taskList = ruleChangeNotifyTaskRep.getBatchWait(LIMIT, MAX_COUNT);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<String>().ok("暂无待处理任务");
        }

        // 获取其对应的券中心模板信息
        var platformLookup = taskList.stream()
                .collect(Collectors.groupingBy(
                        RuleChangeNotifyTask::getPlatformType,
                        Collectors.mapping(RuleChangeNotifyTask::getPlatformID, Collectors.toList())
                ));

        List<CouponRule> couponRuleList = couponRuleRep.getListByPlatformIDs(platformLookup);

        for (RuleChangeNotifyTask task : taskList) {
            CouponRule couponRule = couponRuleList.stream()
                    .filter(x -> x.getPlatformID() == task.getPlatformID() && x.getPlatformType() == task.getPlatformType())
                    .findFirst()
                    .orElse(null);

            if (couponRule == null) {
                ruleChangeNotifyTaskRep.finish(task.getId(), 3, "未找到对应券中心模板");
                continue;
            }

            boolean sendResult = sendToMQ(task, couponRule);

            // 结束此任务
            int taskStatus = sendResult ? 2 : 3;
            ruleChangeNotifyTaskRep.finish(task.getId(), taskStatus, "执行结束");
        }

        return new JobResponse<String>().ok(String.format("执行完成，本次共处理 %d 条任务", taskList.size()));
    }

    /**
     * 发送mq消息
     *
     * @param task 任务
     * @param rule 规则
     * @return 是否发送成功
     */
    private boolean sendToMQ(RuleChangeNotifyTask task, CouponRule rule) {
        RuleChangeNotifyMqModel mqModel = new RuleChangeNotifyMqModel();
        mqModel.setGroupID(rule.getGroupID());
        mqModel.setMallID(rule.getMallID());
        mqModel.setPlatformType(rule.getPlatformType());
        mqModel.setRuleID(rule.getId());
        mqModel.setRuleNo(rule.getRuleNo());
        mqModel.setPICIDList(List.of());
        mqModel.setChangeTime(task.getCreateTime());

        // 获取其对应的所有投放业务PICID集合
        List<PutInCouponManage> picmList = putInCouponManageRep.getPicListByRule(rule.getId());
        mqModel.setPICIDList(picmList.stream()
                .map(PutInCouponManage::getPutInChannelID)
                .distinct()
                .collect(Collectors.toList()));

        rabbitTemplate.convertAndSend(mqClientConfig.getRabbitMqExchange(), mqClientConfig.getRuleChangeNotifyRouteKey(), JSONUtil.toJsonStr(mqModel));
        return true;
    }
}