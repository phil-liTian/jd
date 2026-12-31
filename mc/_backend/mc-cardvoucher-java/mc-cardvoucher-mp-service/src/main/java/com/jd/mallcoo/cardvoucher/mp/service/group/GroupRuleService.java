package com.jd.mallcoo.cardvoucher.mp.service.group;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.grouprule.IsJoinMallCanUpdateModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.task.RuleEditJoinPartTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.RuleEditJoinPartTaskRepository;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;


/**
 * 集团券模板Service
 * 对应 C#: GroupRuleService (Mc.CardVoucher.MP.Service.Group)
 */
@Service
public class GroupRuleService {

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private RuleEditJoinPartTaskRepository ruleEditJoinPartTaskRepository;

    /**
     * 判断指定集团券已发券数量是否超过限制
     *
     * @param groupID                集团ID
     * @param cvrID                  券模板ID
     * @param maxJoinMallLimitCount  最大已发券数量限制
     * @return true：可以变更适用商场，false：不能变更
     */
    public Result<IsJoinMallCanUpdateModel> isJoinMallCanUpdate(long groupID, long cvrID, int maxJoinMallLimitCount) {
        IsJoinMallCanUpdateModel model = new IsJoinMallCanUpdateModel();
        Result<IsJoinMallCanUpdateModel> result = new Result<>();
        if (groupID <= 0 || cvrID <= 0) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }
        model.setCvridList(new ArrayList<>());
        model.getCvridList().add(cvrID);

        // 获取其分配出去的所有券模板的ID
        List<CardVoucherRule> distribRuleList = cardVoucherRuleRepository.getAllDistribIDByGroupRuleID(groupID, cvrID);
        if (distribRuleList != null && !distribRuleList.isEmpty()) {
            for (CardVoucherRule rule : distribRuleList) {
                model.getCvridList().add(rule.getId());
            }
        }

        // 获取其发出去的所有券的数量（包含所有分配的券模板发放的数量）
        model.setSendCount(cardVoucherInfoRepository.getCountByCVRID(model.getCvridList()));
        // 比对，看是否能做修改
        model.setIsCanUpdate(model.getSendCount() <= maxJoinMallLimitCount);
        result.setData(model);
        return result;
    }

    /**
     * 券模板适用商场变更任务保存
     *
     * @param groupID        集团ID
     * @param cvrID          当前券模板ID
     * @param updateCVRIDList 要修改的券模板ID集合
     */
    public void addJoinUpdateTask(long groupID, long cvrID, List<Long> updateCVRIDList) {
        // 有则不用新增
        boolean taskIsExists = ruleEditJoinPartTaskRepository.isExists(groupID, cvrID);
        if (taskIsExists) {
            return;
        }

        // 新增一条修改任务
        RuleEditJoinPartTask entity = new RuleEditJoinPartTask();
        entity.setGroupID(groupID);
        entity.setCvrID(cvrID);
        entity.setUpdateCvrIDList(updateCVRIDList);
        entity.setCreateTime(LocalDateTime.now());

        ruleEditJoinPartTaskRepository.add(entity);
    }


}
