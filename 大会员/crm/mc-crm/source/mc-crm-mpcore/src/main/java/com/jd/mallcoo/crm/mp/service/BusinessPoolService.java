package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BusinessPoolTypeEnum;
import com.jd.mallcoo.crm.enums.OrganizeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.BusinessPoolMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Isolation;
import org.springframework.transaction.annotation.Propagation;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/**
 * 业务池服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@Service
public class BusinessPoolService {

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private MemberRepository memberRepository;

    /**
     * 删除业务池
     *
     * @param id 业务池id
     */
    public boolean delete(Long id) {
        BusinessPool businessPool = businessPoolRepository.selectById(id);
        if (businessPool == null) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS);
        }

        businessPool.setBizStatus(BizStatusEnum.DELETED.getCode());
        return businessPoolRepository.updateById(businessPool);
    }

    /**
     * 新增业务池（附带关联项目）
     *
     * @param groupId          集团id
     * @param name             业务池名称
     * @param businessPoolType 业务池类型
     * @param remark           描述
     * @param projectIds       业务池包含的项目id集合
     */
    public boolean insert(@NotNull Long groupId, @NotNull String name, @NotNull BusinessPoolTypeEnum businessPoolType, String remark, List<Long> projectIds) {
        Organize organize = organizeRepository.selectById(groupId);
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }
        if (organize.getBusinessPoolType() == OrganizeTypeEnum.MEMBER_AND_BONUS.getCode()) {
            //只能创建一个业务池，且业务池类型为 3
            if (!businessPoolType.equals(BusinessPoolTypeEnum.MEMBER_BONUS)) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_TYPE_ERROR_BY_ORGANIZE);
            }

            BusinessPoolPageParam param = new BusinessPoolPageParam();
            param.setGroupId(groupId);
            long count = businessPoolRepository.countSimpleBusinessPool(param);
            if (count > 0) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_ONLY_ONE);
            }
        }

        // 判断业务池名称是否重复
        if (businessPoolRepository.isExistByName(groupId, name)) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NAME_ALREADY_EXISTS);
        }

        BusinessPool businessPool = new BusinessPool();
        businessPool.setGroupId(groupId);
        businessPool.setBusinessType(businessPoolType.getCode());
        businessPool.setName(name);
        businessPool.setRemark(remark);
        businessPoolRepository.insert(businessPool);

        // 业务池下包含项目，需要修改项目对应的池id
        if (!CollectionUtils.isEmpty(projectIds)) {
            List<ProjectPoolInfo> poolInfos = buildProjectPoolInfos(businessPool.getId(), businessPoolType, businessPoolType, projectIds);
            projectRepository.updateBusinessPoolIdForeach(poolInfos);
        }

        return true;
    }

    /**
     * 查询业务池信息
     *
     * @param id 业务池id
     * @return
     */
    public BusinessPool get(Long id) {
        return businessPoolRepository.selectById(id);
    }

    /**
     * 查询业务池信息（包含项目集合信息）
     *
     * @param id 业务池id
     * @return
     */
    public BusinessPoolWrapper getBusinessPoolWrapper(Long id) {
        return businessPoolRepository.selectWrapperByPrimaryKey(id);
    }

    /**
     * 分页查询业务池列表（简单字段）
     *
     * @param pageParam 分页查询参数
     * @return
     */
    public Page<BusinessPoolSimple> listSimpleBusinessPools(BusinessPoolPageParam pageParam) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            pageParam.setAvailableGroupIds(currentUser.getGroupIdList());
        }

        List<BusinessPoolSimple> newList = new ArrayList<>();

        long totalCount = businessPoolRepository.countSimpleBusinessPool(pageParam);
        if (totalCount > 0) {
            List<BusinessPoolDataSimple> list = businessPoolRepository.selectSimpleBusinessPools(pageParam);
            newList = BusinessPoolMapping.INSTANCE.toSimpleList(list);
        }

        return new Page<>(pageParam.getPageIndex(), pageParam.getPageSize(), totalCount, newList);
    }

    /**
     * 查询集团下的业务池集合，包含项目列表
     *
     * @param groupId 集团id
     * @return
     */
    public List<BusinessPoolSimple> listSimpleBusinessPools(@NotNull Long groupId) {
        return businessPoolRepository.selectSimpleBusinessPoolsByGroupId(groupId);
    }

    /**
     * 查询集团下的业务池集合
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public List<BusinessPoolSimple2> listSimple2BusinessPools(@NotNull Long groupId, Long projectId) {
        return businessPoolRepository.selectSimple2BusinessPoolsByGroupId(groupId, projectId);
    }

    /**
     * 更新业务池（附带更新项目所属业务池）
     *
     * @param id               业务池id
     * @param name             业务池名称
     * @param businessPoolType 业务池类型
     * @param remark           描述
     * @param projectIds       业务池包含的项目id集合
     */
    @Transactional(propagation = Propagation.REQUIRED, isolation = Isolation.READ_COMMITTED, rollbackFor = Exception.class)
    public boolean update(Long id, String name, BusinessPoolTypeEnum businessPoolType, String remark, List<Long> projectIds) {
        BusinessPool businessPool = businessPoolRepository.selectById(id);
        if (businessPool == null) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        // 校验 projectIds 是否都是空业务池
        if (!CollectionUtils.isEmpty(projectIds)) {
            List<Project> originProjects = projectRepository.selectByGroupIdAndIds(businessPool.getGroupId(), projectIds);
            if (originProjects.size() != projectIds.size()) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_UPDATE_FAILED_PROJECT_IDS_INVALID.getCode(), MpBizCodeEnum.BUSINESS_POOL_UPDATE_FAILED_PROJECT_IDS_INVALID.getDesc());
            }
            if (!isValidProject(id, businessPoolType, originProjects)) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_UPDATE_FAILED_PROJECT_EXISTS_BUSINESS_POOL.getCode(), MpBizCodeEnum.BUSINESS_POOL_UPDATE_FAILED_PROJECT_EXISTS_BUSINESS_POOL.getDesc());
            }
        }

        BusinessPool updatedBusinessPool = new BusinessPool();
        updatedBusinessPool.setId(id);
        updatedBusinessPool.setBusinessType(businessPoolType.getCode());
        updatedBusinessPool.setName(name);
        updatedBusinessPool.setRemark(remark);
        businessPoolRepository.updateById(updatedBusinessPool);

        // 若更新了业务池对应的项目时，需要关联更新项目对应的业务池id字段
        List<ProjectPoolInfo> poolInfos = buildProjectPoolInfos(id, BusinessPoolTypeEnum.getEnum(businessPool.getBusinessType()), businessPoolType, projectIds);
        if (!CollectionUtils.isEmpty(poolInfos)) {
            projectRepository.updateBusinessPoolIdForeach(poolInfos);
        }

        return true;
    }

    private boolean isValidProject(Long businessPoolId, BusinessPoolTypeEnum businessPoolType, List<Project> originProjects) {
        return businessPoolType.equals(BusinessPoolTypeEnum.MEMBER) && originProjects.stream().allMatch(t -> t.getMemberPoolId() == 0 || t.getMemberPoolId().equals(businessPoolId))
                || businessPoolType.equals(BusinessPoolTypeEnum.BONUS) && originProjects.stream().allMatch(t -> t.getBonusPoolId() == 0 || t.getBonusPoolId().equals(businessPoolId))
                || businessPoolType.equals(BusinessPoolTypeEnum.MEMBER_BONUS) && (originProjects.stream().allMatch(t -> t.getMemberPoolId() == 0 || t.getMemberPoolId().equals(businessPoolId)) && originProjects.stream().allMatch(t -> t.getBonusPoolId() == 0 || t.getBonusPoolId().equals(businessPoolId)));
    }

    private List<ProjectPoolInfo> buildProjectPoolInfos(Long businessPoolId, BusinessPoolTypeEnum oldBusinessPoolType, BusinessPoolTypeEnum newBusinessPoolType, List<Long> projectIds) {
        /**
         * 	会员池改为积分池：
         * 		新选择的项目：设置积分池id
         * 		原池的项目：会员池id=0，设置积分池id
         * 		原池去掉的项目：会员池id=0
         * 	会员池改为会员积分池：
         * 		新选择的项目：设置积分池id，设置会员池id
         * 		原池的项目：设置积分池id，（设置会员池id）
         * 		原池去掉的项目：会员池id=0
         * 	积分池改为会员池：
         * 		新选择的项目：设置会员池id
         * 		原池的项目：积分池id=0，设置会员池id
         * 		原池去掉的项目：积分池id=0
         * 	积分池改为会员积分池：
         * 		新选择的项目：设置会员池id，设置积分池id
         * 		原池的项目：设置会员池id，（设置积分池id）
         * 		原池去掉的项目：积分池id=0
         * 	会员积分池改会员池：
         * 		新选择的项目：设置会员池id
         * 		原池的项目：积分池id=0，（设置会员池id）
         * 		原池去掉的项目：积分池id=0，会员池id=0
         * 	会员积分池改积分池：
         * 		新选择的项目：设置积分池id
         * 		原池的项目：会员池id=0，（设置积分池id）
         * 		原池去掉的项目：积分池id=0，会员池id=0
         */

        boolean isChangeBusinessPoolType = !oldBusinessPoolType.equals(newBusinessPoolType);

        // 查询业务池下的 originProjectIds
        List<Long> originProjectIds = projectRepository.selectIdsByBusinessPoolId(businessPoolId);

        List<ProjectPoolInfo> poolInfos = new ArrayList<>();

        // 新选择的项目
        Set<Long> newProjectIds = new HashSet<>();
        if (!CollectionUtils.isEmpty(projectIds)) {
            newProjectIds = new HashSet<>(projectIds);
            newProjectIds.removeAll(new HashSet<>(originProjectIds));
        }
        for (Long projectId : newProjectIds) {
            Long memberPoolId = BusinessPoolTypeEnum.MEMBER.equals(newBusinessPoolType) || BusinessPoolTypeEnum.MEMBER_BONUS.equals(newBusinessPoolType) ? businessPoolId : null;
            Long bonusPoolId = BusinessPoolTypeEnum.BONUS.equals(newBusinessPoolType) || BusinessPoolTypeEnum.MEMBER_BONUS.equals(newBusinessPoolType) ? businessPoolId : null;
            poolInfos.add(new ProjectPoolInfo(projectId, memberPoolId, bonusPoolId));
        }

        // 原池的项目
        Set<Long> oldProjectIds = new HashSet<>(originProjectIds);
        oldProjectIds.retainAll(new HashSet<>(projectIds));
        for (Long projectId : oldProjectIds) {
            Long memberPoolId = null;
            Long bonusPoolId = null;
            if (newBusinessPoolType.equals(BusinessPoolTypeEnum.MEMBER)) {
                memberPoolId = businessPoolId;
                bonusPoolId = isChangeBusinessPoolType ? 0L : null;
            }
            if (newBusinessPoolType.equals(BusinessPoolTypeEnum.BONUS)) {
                memberPoolId = isChangeBusinessPoolType ? 0L : null;
                bonusPoolId = businessPoolId;
            }
            if (newBusinessPoolType.equals(BusinessPoolTypeEnum.MEMBER_BONUS)) {
                memberPoolId = businessPoolId;
                bonusPoolId = businessPoolId;
            }
            poolInfos.add(new ProjectPoolInfo(projectId, memberPoolId, bonusPoolId));
        }

        // 去掉的项目
        Set<Long> reduceIds = new HashSet<>(originProjectIds);
        reduceIds.removeAll(new HashSet<>(projectIds));
        for (Long projectId : reduceIds) {
            Long memberPoolId = null;
            Long bonusPoolId = null;
            if (oldBusinessPoolType.equals(BusinessPoolTypeEnum.MEMBER)) {
                memberPoolId = 0L;
            }
            if (oldBusinessPoolType.equals(BusinessPoolTypeEnum.BONUS)) {
                bonusPoolId = 0L;
            }
            if (oldBusinessPoolType.equals(BusinessPoolTypeEnum.MEMBER_BONUS)) {
                memberPoolId = 0L;
                bonusPoolId = 0L;
            }
            poolInfos.add(new ProjectPoolInfo(projectId, memberPoolId, bonusPoolId));
        }

        return poolInfos;
    }

    /**
     * 分页查询用户的业务池列表（包含会员等级、可用积分）
     *
     * @param param 查询参数
     * @return
     */
    public Page<BusinessPoolWrapper2> getPageIncludeCardLevelAndBonus(BusinessPoolPageQuery2Param param) {
        long totalCount = businessPoolRepository.selectCountIncludeCardLevelAndBonus(param);
        List<BusinessPoolWrapper2> list = null;
        if (totalCount > 0) {
            List<BusinessPoolDataWrapper2> tempList = businessPoolRepository.selectListIncludeCardLevelAndBonus(param);
            for (BusinessPoolDataWrapper2 item : tempList) {

                item.setUserId(param.getUserId());

                if (BusinessPoolTypeEnum.isBonusPool(item.getBusinessType())) {
                    Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(param.getGroupId(), item.getId(), param.getUserId());
                    item.setBonus(bonus == null ? null : bonus.getBonus());
                }
                if (BusinessPoolTypeEnum.isMemberPool(item.getBusinessType())) {
                    Member member = memberRepository.selectOneByMemberPoolIdUserId(param.getUserId(), item.getId());
                    if (member == null) {
                        continue;
                    }

                    item.setCardNo(member.getCardNo());

                    MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(member.getMemberCardConfigId());
                    if (memberCardConfig == null) {
                        continue;
                    }

                    item.setMemberCardConfigId(memberCardConfig.getId());
                    item.setCardTitle(memberCardConfig.getTitle());
                    item.setCardLevel(memberCardConfig.getCardLevel());
                    item.setRegisterTime(member.getCreateTime());
                    item.setBizStatus(member.getBizStatus());
                }
            }
            list = BusinessPoolMapping.INSTANCE.toWrapper2List(tempList);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 通过项目id和业务池类型查询业务池及项目信息
     *
     * @param projectId        项目id
     * @param businessPoolType 业务池类型，1-会员池，2-积分池
     * @return
     */
    public BusinessPoolWrapper getBusinessPoolWrapperByProjectId(Long projectId, Integer businessPoolType) {
        return businessPoolRepository.selectWrapperByProjectId(projectId, businessPoolType);
    }
}
