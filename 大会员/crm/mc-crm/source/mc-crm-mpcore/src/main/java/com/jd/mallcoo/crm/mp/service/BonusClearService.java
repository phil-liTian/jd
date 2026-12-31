package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.BonusClearRulesRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.DeleteBonusClearRuleRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRuleDTO;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRuleRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRuleDTO;
import com.jd.mallcoo.crm.mp.domain.BonusClearRuleWrapper;
import com.jd.mallcoo.crm.mp.domain.UpdateBonusClearUpVersionParam;
import com.jd.mallcoo.crm.mp.objmapping.BonusClearRuleMapping;
import com.jd.mallcoo.crm.mp.repository.BonusClearRuleRepository;
import com.jd.mallcoo.crm.mp.repository.BonusOrderBasicClearTaskRepository;
import com.jd.mallcoo.crm.mp.repository.BonusOrderLockTaskRepository;
import com.jd.mallcoo.crm.mp.repository.CrmReportFormsExportRepository;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import com.jd.mallcoo.crm.pojo.BonusOrderLockTask;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 积分清零规则 Service
 *
 * @author gelian
 * @date 2020/9/1 18:25
 */
@Service
public class BonusClearService {

    @Autowired
    private BonusClearService bonusClearService;

    /**
     * 积分清零规则表仓储实例
     */
    @Autowired
    private BonusClearRuleRepository bonusClearRuleRepository;

    @Autowired
    private AutoIncrementBiz autoIncrementBiz;

    @Autowired
    private BonusRuleService bonusRuleService;

    @Autowired
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;

    @Autowired
    private BonusOrderBasicClearTaskRepository bonusOrderBasicClearTaskRepository;

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    /**
     * 查询所有积分清零规则列表
     *
     * @param request
     * @return
     */
    public BizResult<List<BonusClearRuleDTO>> getBonusClearRules(BonusClearRulesRequest request) {
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if (checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkIdResult;
        }

        List<BonusClearRuleWrapper> ruleList = bonusClearRuleRepository.selectListBybusinessPoolId(request.getGroupId(), request.getProjectId(), request.getBonusPoolId());

        if (ruleList == null) {
            return new BizResult<>();
        }

        List<BonusClearRuleDTO> ruleDTOList = BonusClearRuleMapping.INSTANCE.toSimpleDTOList(ruleList);
        return new BizResult<>(ruleDTOList);
    }

    /**
     * 删除指定的积分清零规则
     *
     * @param request
     * @return
     */
    public BizResult deleteBonusClearRule(DeleteBonusClearRuleRequest request) {
        BonusClearRule bonusClearRule = new BonusClearRule();
        bonusClearRule.setId(request.getId());
        bonusClearRule.setBizStatus(BizStatusEnum.DELETED.getCode());

        bonusClearRuleRepository.updateById(bonusClearRule);

        bonusClearRule = bonusClearRuleRepository.getById(request.getId());

        //操作积分清零任务表
        String id = "BasicBonusClearUpdate_" + bonusClearRule.getBonusPoolId();
        BonusOrderLockTask objSelect = bonusOrderLockTaskRepository.selectById(id);
        if (objSelect == null) {
            objSelect = new BonusOrderLockTask();
            objSelect.setId(id);
            objSelect.setGroupId((bonusClearRule.getGroupId() == null ? 0 : bonusClearRule.getGroupId()));
            objSelect.setValueStr("");
            objSelect.setValueLong(1L);
            objSelect.setBizStatus(BizStatusEnum.NORMAL.getCode());
            bonusOrderLockTaskRepository.insert(objSelect);
        } else {
            objSelect.setUpdateTime(LocalDateTime.now());
            objSelect.setValueStr("");
            objSelect.setValueLong(1L);
            bonusOrderLockTaskRepository.updateById(objSelect);
        }

        return new BizResult();
    }


    //region 更新积分清零规则

    /**
     * 更新积分清零规则
     *
     * @param request
     * @return
     */
    public BizResult updateBonusClearRule(UpdateBonusClearRuleRequest request) {
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if (checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkIdResult;
        }

        //正在进行积分清零任务，不能修改积分规则
        if (bonusOrderBasicClearTaskRepository.getCount(request.getBonusPoolId()) > 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "正在进行清零任务，不能修改清零规则！");
        }
        var myId = "BasicBonusClearUpdate_" + request.getBonusPoolId();
        BonusOrderLockTask myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            var updateTimeLock = myObj.getUpdateTime().toLocalDate().atTime(22, 0, 0);
            if (updateTimeLock.isBefore(LocalDateTime.now())) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "正在进行积分订单清零积分计算，不能修改清零规则！");
            }
        }
        //正在生成CRM报表，不能修改清零规则
        long crmReportFormsExportRepositoryCount = crmReportFormsExportRepository.getCount(request.getBonusPoolId());
        if (crmReportFormsExportRepositoryCount > 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "正在生成CRM报表，不能修改清零规则！");
        }

        if (!clearTimeCheck(request.getBonusClearRules())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "清零日期不能相同");
        }
        if (!clearEndTimeCheck(request.getBonusClearRules())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "不得清除清零日期7天以内的积分");
        }
        if (!clearTimeCheck2(request.getBonusClearRules())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "清零时间请设置在当前时间的7天以后");
        }

        //将相关数据变更写入数据库中
        return bonusClearService.update(request);
    }

    /**
     * 重复清零日期验证
     *
     * @param updateDTOList 更新规则数据集合
     * @return
     */
    private boolean clearTimeCheck(List<UpdateBonusClearRuleDTO> updateDTOList) {
        long clearTimeDistinctCount = updateDTOList.stream().map(p -> p.getClearTime()).distinct().count();
        if (clearTimeDistinctCount < updateDTOList.size()) {
            return false;
        }
        return true;
    }

    /**
     * 截止时间与清除时间校验
     *
     * @param updateDTOList 更新规则数据集合
     * @return
     */
    private boolean clearEndTimeCheck(List<UpdateBonusClearRuleDTO> updateDTOList) {
        for (UpdateBonusClearRuleDTO updateDTO : updateDTOList) {
            LocalDateTime clearEndTime = updateDTO.getClearEndTime().minusYears((updateDTO.getClearYear() - 1)).plusDays(7);
            if (updateDTO.getClearTime().isBefore(clearEndTime)) {
                return false;
            }
        }
        return true;
    }

    private boolean clearTimeCheck2(List<UpdateBonusClearRuleDTO> updateDTOList) {
        for (UpdateBonusClearRuleDTO updateDTO : updateDTOList) {
            LocalDateTime clearTime = LocalDateTime.of(LocalDateTime.now().getYear(), updateDTO.getClearTime().getMonthValue(), updateDTO.getClearTime().getDayOfMonth(), updateDTO.getClearTime().getHour(), updateDTO.getClearTime().getMinute(), updateDTO.getClearTime().getSecond());
            if (clearTime.isBefore(LocalDateTime.now())) {
                clearTime = clearTime.plusYears(1);
            }
            LocalDateTime myTime = LocalDateTime.now().plusDays(7);
            if (myTime.isAfter(clearTime) || myTime.equals(clearTime)) {
                return false;
            }
        }
        return true;
    }


    //@Transactional(rollbackFor = Exception.class)
    public BizResult update(UpdateBonusClearRuleRequest request) {
        Long bonusPoolId = bonusRuleService.getBonusPoolId(request.getProjectId(), request.getBonusPoolId());
        boolean isUpdateVersion = false;
        for (UpdateBonusClearRuleDTO updateDTO : request.getBonusClearRules()) {
            if (updateDTO.getId() == null || updateDTO.getId() < 1) {
                isUpdateVersion = true;

                BonusClearRule entity = new BonusClearRule();
                entity.setGroupId(request.getGroupId());
                entity.setBonusPoolId(bonusPoolId);
                entity.setClearTime(updateDTO.getClearTime());
                entity.setClearYear(updateDTO.getClearYear());
                entity.setClearEndTime(updateDTO.getClearEndTime());
                entity.setUpVersion(1L);

                bonusClearRuleRepository.insert(entity);
            } else {
                BonusClearRule rule = bonusClearRuleRepository.selectById(updateDTO.getId());
                if (rule == null) {
                    return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "参数错误，不存在该数据");
                }

                if (!(rule.getClearEndTime().getMonthValue() == updateDTO.getClearEndTime().getMonthValue()
                        && rule.getClearEndTime().getDayOfMonth() == updateDTO.getClearEndTime().getDayOfMonth()
                        && rule.getClearYear().equals(updateDTO.getClearYear())
                        && rule.getClearTime().getMonthValue() == updateDTO.getClearTime().getMonthValue()
                        && rule.getClearTime().getDayOfMonth() == updateDTO.getClearTime().getDayOfMonth())) {
                    isUpdateVersion = true;
                    BonusClearRule entity = new BonusClearRule();
                    entity.setId(updateDTO.getId());
                    entity.setClearTime(updateDTO.getClearTime());
                    entity.setClearYear(updateDTO.getClearYear());
                    entity.setClearEndTime(updateDTO.getClearEndTime());

                    bonusClearRuleRepository.updateById(entity);
                }
            }
            if (isUpdateVersion) {
                long myUpdateVersion = autoIncrementBiz.getUpdateVersion(bonusPoolId);

                UpdateBonusClearUpVersionParam updateParam = new UpdateBonusClearUpVersionParam();
                updateParam.setGroupId(request.getGroupId());
                updateParam.setProjectId(request.getProjectId());
                updateParam.setBonusPoolId(bonusPoolId);
                updateParam.setUpVersion((int) myUpdateVersion);
                bonusClearRuleRepository.updateUpVersion(updateParam);

                //操作积分清零任务表
                String id = "BasicBonusClearUpdate_" + bonusPoolId;
                BonusOrderLockTask objSelect = bonusOrderLockTaskRepository.selectById(id);
                if (objSelect == null) {
                    objSelect = new BonusOrderLockTask();
                    objSelect.setId(id);
                    objSelect.setGroupId((request.getGroupId() == null ? 0 : request.getGroupId()));
                    objSelect.setValueStr("");
                    objSelect.setValueLong(1L);
                    objSelect.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    bonusOrderLockTaskRepository.insert(objSelect);
                } else {
                    objSelect.setUpdateTime(LocalDateTime.now());
                    objSelect.setValueStr("");
                    objSelect.setValueLong(1L);
                    bonusOrderLockTaskRepository.updateById(objSelect);
                }
            }
        }

        return new BizResult();
    }
    //endregion
}
