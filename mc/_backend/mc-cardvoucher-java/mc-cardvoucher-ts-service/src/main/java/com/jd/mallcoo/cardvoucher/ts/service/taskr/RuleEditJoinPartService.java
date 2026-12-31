package com.jd.mallcoo.cardvoucher.ts.service.taskr;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.task.RuleEditJoinPartTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.RuleEditJoinPartTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 券模板变更适用商场任务
 * 对应 C#: RuleEditJoinPartService
 */
@Slf4j
@Service
public class RuleEditJoinPartService {

    @Autowired
    private RuleEditJoinPartTaskRepository rejrTaskRepository;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    /**
     * 每批次获取的任务条数
     */
    private static final int LIMIT = 20;

    /**
     * 每批次修改的券数据数量
     */
    private static final int BATCH_UPDATE_COUNT = 2000;

    /**
     * 启动任务处理
     *
     * @return 处理结果
     */
//    public JobResponse<String> start() {
//        // 获取一批需要处理的任务
//        List<RuleEditJoinPartTask> taskList = rejrTaskRepository.getWait(LIMIT);
//        if (taskList == null || taskList.isEmpty()) {
//            return JobResponse.ok(null, "未找到需执行的任务");
//        }
//
//        // 获取任务对应的券模板
//        List<Long> cvrIds = taskList.stream()
//                .map(RuleEditJoinPartTask::getCvrID)
//                .distinct()
//                .collect(Collectors.toList());
//        List<CardVoucherRule> ruleList = cardVoucherRuleRepository.getListByIdList(cvrIds);
//
//        for (RuleEditJoinPartTask task : taskList) {
//            CardVoucherRule rule = ruleList.stream()
//                    .filter(r -> r.getId()==(task.getCvrID()))
//                    .findFirst()
//                    .orElse(null);
//
//            if (rule != null) {
//                joinMallIdUpdate(task, rule);
//            }
//
//            rejrTaskRepository.finish(task.getId());
//        }
//
//        return JobResponse.ok(null, String.format("本次共处理 %d 条任务", taskList.size()));
//    }

    /**
     * 变更适用商场
     *
     * @param task 任务实体
     * @param rule 券模板实体
     */
    private void joinMallIdUpdate(RuleEditJoinPartTask task, CardVoucherRule rule) {
        // 获取券模板对应的所有券ID
        List<CardVoucherInfo> couponList = cardVoucherInfoRepository.getIdsByCvrIds(task.getUpdateCvrIDList());
        if (couponList.isEmpty()) {
            return;
        }
        List<Long> couponIds = couponList.stream()
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());

        // 获取JoinMallIDList
        List<Long> joinMallIdList = rule.getJoinMallList().stream()
                .map(jm -> jm.getId())
                .collect(Collectors.toList());

        // 分批次刷新券数据
        List<Long> subCouponIds = new ArrayList<>(BATCH_UPDATE_COUNT);
        for (int i = 0; i < couponIds.size(); i++) {
            subCouponIds.add(couponIds.get(i));

            if (subCouponIds.size() == BATCH_UPDATE_COUNT || i == (couponIds.size() - 1)) {
                cardVoucherInfoRepository.updateJoinMallIdList(subCouponIds, joinMallIdList);
                subCouponIds.clear();
            }
        }
    }
}
