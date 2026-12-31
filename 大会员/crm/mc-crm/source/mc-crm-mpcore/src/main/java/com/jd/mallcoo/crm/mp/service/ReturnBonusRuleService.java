package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.GetReturnBonusRuleRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.UpdateReturnBonusRuleRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ReturnBonusRuleDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.ReturnBonusRuleRepository;
import com.jd.mallcoo.crm.pojo.ReturnBonusRule;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;

/**
 * @author gelian
 * @date 2020/9/8 10:31
 */
@Service
public class ReturnBonusRuleService {

    @Resource
    private ReturnBonusRuleRepository returnBonusRuleRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 获取指定项目下的退货退积分规则
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<ReturnBonusRuleDTO> getByProject(GetReturnBonusRuleRequest request) {
        ReturnBonusRule returnBonusRule = returnBonusRuleRepository.selectOneByProject(request.getGroupId(), request.getProjectId());
        if (returnBonusRule == null) {
            returnBonusRule = new ReturnBonusRule();
            returnBonusRule.setDayLimit(30);
            returnBonusRule.setMinBonus(new BigDecimal(0));
        }

        ReturnBonusRuleDTO returnBonusRuleDTO = BonusRuleMapping.INSTANCE.toReturnBonusRuleDTO(returnBonusRule);
        return new BizResult<>(returnBonusRuleDTO);
    }

    /**
     * 编辑 退货退积分规则
     *
     * @param request
     * @return
     */
    public BizResult updateReturnBonusRule(UpdateReturnBonusRuleRequest request) {
        //新增
        if (request.getId() == null || request.getId() <= 0) {
            return insert(request);
        } else {
            return update(request);
        }
    }

    /**
     * 新增 退货退积分规则
     *
     * @param request
     * @return
     */
    private BizResult insert(UpdateReturnBonusRuleRequest request) {
        ReturnBonusRule returnBonusRule = returnBonusRuleRepository.selectOneByProject(request.getGroupId(), request.getProjectId());
        if (returnBonusRule != null) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "添加失败，项目下已有退货退积分规则");
        }

        returnBonusRule = new ReturnBonusRule();
        returnBonusRule.setGroupId(request.getGroupId());
        returnBonusRule.setProjectId(request.getProjectId());
        returnBonusRule.setBonusPoolId(projectRepository.selectBonusPoolIdByProjectId(request.getProjectId()));
        returnBonusRule.setDayLimit(request.getDayLimit());
        returnBonusRule.setMinBonus(request.getMinBonus());

        returnBonusRuleRepository.insert(returnBonusRule);

        return new BizResult();
    }

    /**
     * 修改 退货退积分规则
     *
     * @param request
     * @return
     */
    private BizResult update(UpdateReturnBonusRuleRequest request) {
        ReturnBonusRule returnBonusRule = returnBonusRuleRepository.selectById(request.getId());
        if (returnBonusRule == null || returnBonusRule.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "退货退积分规则不存在");
        }

        returnBonusRule.setDayLimit(request.getDayLimit());
        returnBonusRule.setMinBonus(request.getMinBonus());

        returnBonusRuleRepository.updateById(returnBonusRule);

        return new BizResult();
    }
}
