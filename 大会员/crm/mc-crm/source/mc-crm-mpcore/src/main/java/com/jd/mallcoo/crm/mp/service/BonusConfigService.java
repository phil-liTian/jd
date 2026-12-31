package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.enums.BonusLimitSettingEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.model.BonusExDeadLineChangeEvent;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetBonusConfigDetailRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusConfigRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusConfigDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusConfigMapping;
import com.jd.mallcoo.crm.mp.repository.BonusConfigRepository;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 消费积分规则service
 *
 * @author gelian
 * @date 2020/9/4 9:53
 */
@Service
public class BonusConfigService {

    @Autowired
    private BonusConfigRepository bonusConfigRepository;

    @Autowired
    private BonusRuleService bonusRuleService;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    /**
     * 获取指定积分池对应的消费积分规则配置信息
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<BonusConfigDTO> getDetail(GetBonusConfigDetailRequest request) {
        BonusConfig bonusConfig = bonusConfigRepository.selectByPoolOrProject(request.getGroupId(), request.getProjectId(), request.getBonusPoolId());
        if (bonusConfig == null) {
            bonusConfig = new BonusConfig();
            bonusConfig.setBonusExDeadline(7);
            bonusConfig.setBonusLimitSetting(BonusLimitSettingEnum.CONSUME_ZERO_OTHER_REJECT.getCode());
        }

        BonusConfigDTO bonusConfigDTO = BonusConfigMapping.INSTANCE.toDTO(bonusConfig);
        return new BizResult<>(bonusConfigDTO);
    }

    /**
     * 编辑消费积分规则
     *
     * @param request 接口入参
     * @return
     */
    public BizResult updateById(UpdateBonusConfigRequest request) {
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if (checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkIdResult;
        }
        //重复新增校验
        updateRepeatCheck(request);

        Long bonusPoolId = bonusRuleService.getBonusPoolId(request.getProjectId(), request.getBonusPoolId());
        request.setBonusPoolId(bonusPoolId);

        //消费积分修改时主键ID处理
        getUpdateId(request);

        //修改
        if (request.getId() != null && request.getId() > 0) {
            BonusConfig bonusConfig = new BonusConfig();
            bonusConfig.setId(request.getId());
            bonusConfig.setGroupId(request.getGroupId());
            bonusConfig.setBonusPoolId(bonusPoolId);
            bonusConfig.setBonusExDeadline(request.getBonusExDeadline());
            bonusConfig.setBonusLimitSetting(request.getBonusLimitSetting());
            bonusConfig.setBonusLowerLimitSwitch(request.isBonusLowerLimitSwitch());
            bonusConfig.setBonusLowerLimit(request.getBonusLowerLimit());

            bonusConfigRepository.updateById(bonusConfig);
        } else {   //新增
            BonusConfig bonusConfig = new BonusConfig();
            bonusConfig.setGroupId(request.getGroupId());
            bonusConfig.setBonusPoolId(bonusPoolId);
            bonusConfig.setBonusExDeadline(request.getBonusExDeadline());
            bonusConfig.setBonusLimitSetting(request.getBonusLimitSetting());
            bonusConfig.setBonusLowerLimitSwitch(request.isBonusLowerLimitSwitch());
            bonusConfig.setBonusLowerLimit(request.getBonusLowerLimit());
            bonusConfigRepository.insert(bonusConfig);
        }

        sendEvent(request);

        return new BizResult();
    }

    private void sendEvent(UpdateBonusConfigRequest request) {
        //发送积分兑换期限变更时，发送事件
        if (request.getBonusExDeadline() != null) {
            BonusExDeadLineChangeEvent event = new BonusExDeadLineChangeEvent();
            event.setGroupId(request.getGroupId());
            event.setProjectId(0L);
            event.setBonusPoolId(request.getBonusPoolId());
            event.setBonusExDeadline(request.getBonusExDeadline());
            messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT)
                    .save(event);
        }
    }

    /**
     * 消费积分修改ID处理
     *
     * @param request
     */
    private void getUpdateId(UpdateBonusConfigRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            BonusConfig bonusConfig = bonusConfigRepository.selectByPoolOrProject(request.getGroupId(), request.getProjectId(), request.getBonusPoolId());
            if (bonusConfig != null) {
                request.setId(bonusConfig.getId());
            }
        }
    }

    /**
     * 重复新增校验
     *
     * @param request
     */
    private void updateRepeatCheck(UpdateBonusConfigRequest request) {
        if (request.getId() != null && request.getId() > 0) {
            return;
        }

        BonusConfig bonusConfig = bonusConfigRepository.selectByPoolOrProject(request.getGroupId(), request.getProjectId(), request.getBonusPoolId());
        if (bonusConfig != null) {
            request.setId(bonusConfig.getId());
        }
    }
}
