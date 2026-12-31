package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * 积分规则通用Service
 *
 * @author gelian
 * @date 2020/9/15 20:05
 */
@Service
public class BonusRuleService {

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 积分池的唯一标识入参校验
     *
     * @param projectId   项目Id
     * @param bonusPoolId 积分池Id
     * @return
     */
    public BizResult checkId(Long projectId, Long bonusPoolId) {
        if ((projectId == null || projectId < 0) && (bonusPoolId == null || bonusPoolId <= 0)) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        return new BizResult();
    }

    /**
     * 获取积分池Id
     *
     * @param projectId   项目Id
     * @param bonusPoolId 积分池Id
     * @return
     */
    public Long getBonusPoolId(Long projectId, Long bonusPoolId) {
        if (bonusPoolId != null && bonusPoolId > 0) {
            return bonusPoolId;
        }

        //获取项目对应的积分池Id
        return projectRepository.selectBonusPoolIdByProjectId(projectId);
    }
}
