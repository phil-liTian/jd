package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.DeGradeTimeConditionEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.enums.RunStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.CheckValidBizService;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.MemberPoolConfigMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import com.jd.mallcoo.crm.pojo.MemberPreDeRetryTask;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 会员池配置服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Service
public class MemberPoolConfigService {

    @Resource
    private MemberPoolConfigService self;

    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private MemberPreDeRetryTaskRepository memberPreDeRetryTaskRepository;

    @Resource
    private GradeChangeRuleRepository gradeChangeRuleRepository;

    @Resource
    private CheckValidBizService checkValidBizService;


    /**
     * 查询会员池配置（额外返回会员池名称和包含的项目）
     *
     * @param memberPoolId 会员池id
     * @return
     */
    public MemberPoolConfigWrapper getWrapperByMemberPoolId(Long memberPoolId) {
        BusinessPool businessPool = businessPoolRepository.selectById(memberPoolId);
        if (businessPool == null || businessPool.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS);
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (memberPoolConfig == null) {
            memberPoolConfig = new MemberPoolConfig();
            memberPoolConfig.setIsCardnoDefault(1);
            memberPoolConfig.setFiscalStartMonth(1);
        }

        List<ProjectBase> projectBases = projectRepository.selectSimpleProjectByBusinessPoolId(memberPoolId);

        MemberPoolConfigWrapper wrapper = MemberPoolConfigMapping.INSTANCE.toWrapper(memberPoolConfig);
        wrapper.setProjects(projectBases);
        wrapper.setMemberPoolId(businessPool.getId());
        wrapper.setMemberPoolName(businessPool.getName());

        return wrapper;
    }

    public MemberPoolConfigDTO getByMemberPoolId(Long memberPoolId) {
        BusinessPool businessPool = businessPoolRepository.selectById(memberPoolId);
        if (businessPool == null || businessPool.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS);
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (memberPoolConfig == null) {
            memberPoolConfig = new MemberPoolConfig();
            memberPoolConfig.setIsCardnoDefault(1);
            memberPoolConfig.setFiscalStartMonth(1);
        }

        return MemberPoolConfigMapping.INSTANCE.toDTO(memberPoolConfig);
    }

    /**
     * 新增或更新会员池配置
     *
     * @param param 新增参数
     * @return
     */
    public boolean update(@NotNull Long groupId, Long projectId, MemberPoolConfigUpdateParam param) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        if (param.getId() == null || param.getId() == 0) {
            return self.insertCore(param);
        }
        return self.updateCore(param);
    }

    @Transactional(rollbackFor = RuntimeException.class)
    public boolean insertCore(MemberPoolConfigUpdateParam param) throws BizException {
        MemberPoolConfig config = memberPoolConfigRepository.selectByMemberPoolId(param.getMemberPoolId());
        if (config != null) {
            throw new BizException(MpBizCodeEnum.MEMBER_POOL_CONFIG_ALREADY_EXISTS);
        }

        MemberPoolConfig insertConfig = MemberPoolConfigMapping.INSTANCE.toMemberPoolConfig(param);
        memberPoolConfigRepository.insert(insertConfig);

        MemberPreDeRetryTask memberPreDeRetryTask = new MemberPreDeRetryTask();
        memberPreDeRetryTask.setGroupId(insertConfig.getGroupId());
        memberPreDeRetryTask.setMemberPoolId(insertConfig.getMemberPoolId());
        memberPreDeRetryTask.setRunStatus(RunStatusEnum.NONE.getCode());
        return memberPreDeRetryTaskRepository.insert(memberPreDeRetryTask);
    }

    @Transactional(rollbackFor = RuntimeException.class)
    public boolean updateCore(MemberPoolConfigUpdateParam param) {
        MemberPoolConfig config = memberPoolConfigRepository.selectById(param.getId());
        if (config == null || config.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_POOL_CONFIG_NOT_EXISTS);
        }

        boolean isFiscalStartMonth = false;
        if (!config.getFiscalStartMonth().equals(param.getFiscalStartMonth())) {
            List<GradeChangeRuleWrapper> rules = gradeChangeRuleRepository.selectByMemberPoolId(config.getMemberPoolId());
            List<GradeChangeRuleWrapper> deRules = rules.stream().filter(t -> t.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(deRules)) {
                for (GradeChangeRuleWrapper deRule : deRules) {
                    List<GradeConditionSimple> gradeConditions = deRule.getGradeConditions();
                    if (CollectionUtils.isEmpty(gradeConditions)) {
                        continue;
                    }

                    for (GradeConditionSimple gradeCondition : gradeConditions) {
                        if (gradeCondition.getDegradeCondition() != null &&
                                gradeCondition.getDegradeCondition().equals(DeGradeTimeConditionEnum.FISCALYEAR.getCode())) {
                            isFiscalStartMonth = true;
                            break;
                        }
                    }
                }
            }
        }

        // 只要降级计算开关的值改变，就要插入等级重算任务
        if (isFiscalStartMonth || !param.getIsDegradeCalculate().equals(config.getIsDegradeCalculate())) {
            MemberPreDeRetryTask memberPreDeRetryTask = memberPreDeRetryTaskRepository.selectOneByRunStatus(config.getGroupId(), config.getMemberPoolId(), RunStatusEnum.NONE.getCode());
            if (memberPreDeRetryTask == null) {
                memberPreDeRetryTask = new MemberPreDeRetryTask();
                memberPreDeRetryTask.setGroupId(config.getGroupId());
                memberPreDeRetryTask.setMemberPoolId(config.getMemberPoolId());
                memberPreDeRetryTask.setRunStatus(RunStatusEnum.NONE.getCode());
                memberPreDeRetryTaskRepository.insert(memberPreDeRetryTask);
            }
        }

        config.setMemberPoolId(param.getMemberPoolId());
        config.setIsCardnoDefault(param.getIsCardnoDefault());
        config.setCardnoPre(param.getCardnoPre());
        config.setCardnoLength(param.getCardnoLength());
        config.setFiscalStartMonth(param.getFiscalStartMonth());
        config.setIsAutoUpgrade(param.getIsAutoUpgrade());
        config.setIsAutoDegrade(param.getIsAutoDegrade());
        config.setIsDegradeCalculate(param.getIsDegradeCalculate());
        config.setIsCustomizedUpgrade(param.getIsCustomizedUpgrade());
        config.setCustomizedUrl(param.getCustomizedUrl());

        return memberPoolConfigRepository.updateById(config);
    }
}
