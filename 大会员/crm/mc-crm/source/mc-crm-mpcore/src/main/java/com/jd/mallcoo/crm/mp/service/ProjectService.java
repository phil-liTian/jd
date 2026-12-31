package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BusinessPoolTypeEnum;
import com.jd.mallcoo.crm.enums.OrganizeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * 项目服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@Service
public class ProjectService {

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ProjectService self;

    public Project getById(Long projectId) {
        Project project = projectRepository.getById(projectId);
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return null;
        }

        return project;
    }

    /**
     * 新建项目（附带新建集团、业务池），有集团名称、业务池名称、项目名称的检验
     *
     * @param param 新建项目参数
     */
    public BizResult insert(ProjectInsertParam param) {
        // 当 groupId 不为 null 时，视为选择现有集团和业务池
        if (param.getGroupId() != null) {
            doCheckGroupId(param.getGroupId());
            // 判断项目名称是否重复
            doCheckProjectName(param.getPjName());
            // 判断会员积分池名称是否重复
            if (StringUtils.isNotEmpty(param.getBusinessPoolName())) {
                doCheckBusinessPoolName(param.getGroupId(), param.getBusinessPoolName());
            } else {
                doCheckBusinessPool(param.getMemberPoolId());
                doCheckBusinessPool(param.getBonusPoolId());
            }
        } else {
            // 判断集团名称是否重复
            doCheckGroupName(param.getPjName());
        }

        return self.insertCore(param);
    }


    /**
     * 新建项目（附带新建集团、业务池）
     *
     * @param param 新建项目参数
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public BizResult insertCore(ProjectInsertParam param) {
        if (param.getGroupId() == null) {
            doInsertOrganize(param);
            doInsertBusinessPool(param, param.getPjName());
        } else {
            Organize organize = organizeRepository.selectById(param.getGroupId());
            if (organize == null) {
                throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
            }
            organize.setIsEmpty(0);
            organize.setIsMultiProject(1);
            organizeRepository.updateById(organize);
            if (canInsertNewBusinessPool(param.getBusinessPoolName(), organize.getBusinessPoolType())) {
                doInsertBusinessPool(param, param.getBusinessPoolName());
            }
        }

        Project project = ProjectMapping.INSTANCE.toProject(param);
        projectRepository.insert(project);

        return new BizResult(project.getId());
    }

    /**
     * 查询集团下的项目集合
     *
     * @param groupId          集团id
     * @param businessPoolType 业务池类型，项目必须无对应的业务池
     * @param businessPoolId   业务池id，编辑时传入，新增时为 null
     * @return
     */
    public List<ProjectBase> listSimpleProjects(Long groupId, Integer businessPoolType, Long businessPoolId) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> projectIds = null;
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            projectIds = currentUser.getMallIdList();
        }
        List<ProjectBase> projects = projectRepository.selectBaseProjects(groupId, businessPoolType, projectIds);

        if (businessPoolId != null) {
            BusinessPoolWrapper poolWrapper = businessPoolRepository.selectWrapperByPrimaryKey(businessPoolId);
            if (poolWrapper.getBusinessType().equals(businessPoolType) && poolWrapper != null) {
                projects.addAll(poolWrapper.getProjects());
            }
        }

        return projects;
    }

    /**
     * 查询所有项目
     *
     * @return
     */
    public List<ProjectBase> listAllSimpleProjects() {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> projectIds = null;
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            projectIds = currentUser.getMallIdList();
        }

        return projectRepository.selectAllSimpleProjects(projectIds);
    }

    /**
     * 分页查询项目集合
     *
     * @param pageParam 查询参数
     * @return
     */
    public Page<ProjectSimple> listSimpleProjects(ProjectSimplePageParam pageParam) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            pageParam.setAvailableProjectIds(Optional.ofNullable(currentUser.getMallIdList()).orElse(new ArrayList<>()));
        }

        long totalCount = projectRepository.countSimpleProject(pageParam);
        List<ProjectSimple> projects = null;
        if (totalCount > 0) {
            projects = projectRepository.selectSimpleProjects(pageParam);
        }
        return new Page<>(pageParam.getPageIndex(), pageParam.getPageSize(), totalCount, projects);
    }

    /**
     * 查询项目，包含集团名称、会员池名称、积分池名称
     *
     * @param id 项目id
     * @return
     */
    public ProjectWrapper getWrapperProject(Long id) {
        Project project = projectRepository.selectById(id);
        if (project == null) {
            return null;
        }

        ProjectWrapper projectWrapper = ProjectMapping.INSTANCE.toWrapper(project);
        if (project.getGroupId() != null && project.getGroupId() > 0) {
            Organize organize = organizeRepository.selectById(project.getGroupId());
            projectWrapper.setGroupName(Optional.ofNullable(organize).map(t -> t.getName()).orElse(null));
        }
        if (project.getMemberPoolId() != null && project.getMemberPoolId() > 0) {
            BusinessPool memberPool = businessPoolRepository.selectById(project.getMemberPoolId());
            projectWrapper.setMemberPoolName(Optional.ofNullable(memberPool).map(t -> t.getName()).orElse(null));
        }
        if (project.getBonusPoolId() != null && project.getBonusPoolId() > 0) {
            BusinessPool bonusPool = businessPoolRepository.selectById(project.getBonusPoolId());
            projectWrapper.setBonusPoolName(Optional.ofNullable(bonusPool).map(t -> t.getName()).orElse(null));
        }

        return projectWrapper;
    }

    /**
     * 更新项目
     *
     * @param param 更新参数
     * @return
     */
    public BizResult update(@NotNull ProjectUpdateParam param) {
        Project project = ProjectMapping.INSTANCE.toProject(param);
        projectRepository.updateById(project);

        return new BizResult();
    }

    public Page<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam param) {
        long totalCount = projectRepository.getMallCountByQuery(param);
        if (totalCount == 0) {
            return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, new ArrayList<>());
        }
        List<GroupProjectDTO> list = projectRepository.getMallListByQuery(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    private boolean canInsertNewBusinessPool(String businessPoolName, Integer businessPoolType) {
        return !businessPoolType.equals(OrganizeTypeEnum.MEMBER_AND_BONUS.getCode()) && StringUtils.isNotEmpty(businessPoolName);
    }

    private void doCheckGroupName(String groupName) {
        boolean exist = organizeRepository.isExistByName(groupName);
        if (exist) {
            throw new BizException(MpBizCodeEnum.GROUP_NAME_ALREADY_EXISTS);
        }
    }

    private void doCheckProjectName(String projectName) throws BizException {
        boolean exist = projectRepository.isExistByName(projectName);
        if (exist) {
            throw new BizException(MpBizCodeEnum.PROJECT_NAME_ALREADY_EXISTS);
        }
    }

    private void doInsertBusinessPool(ProjectInsertParam param, String businessPoolName) throws BizException {
        // 新建会员积分池
        BusinessPool businessPool = new BusinessPool();
        businessPool.setGroupId(param.getGroupId());
        businessPool.setBusinessType(BusinessPoolTypeEnum.MEMBER_BONUS.getCode());
        businessPool.setName(businessPoolName);
        businessPoolRepository.insert(businessPool);
        param.setMemberPoolId(businessPool.getId());
        param.setBonusPoolId(businessPool.getId());
    }

    private void doCheckBusinessPoolName(Long groupId, String name) throws BizException {
        if (businessPoolRepository.isExistByName(groupId, name)) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NAME_ALREADY_EXISTS);
        }
    }

    private void doCheckBusinessPool(Long poolId) {
        if (poolId == null) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_ID_CANNOT_NULL);
        }
        BusinessPool pool = businessPoolRepository.selectById(poolId);
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS);
        }
    }

    private void doCheckGroupId(Long groupId) {
        Organize organize = organizeRepository.selectById(groupId);
        if (organize == null || organize.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }
    }

    private void doInsertOrganize(ProjectInsertParam param) {
        Organize organize = new Organize();
        organize.setName(param.getPjName());
        organize.setBusinessPoolType(OrganizeTypeEnum.MEMBER_AND_BONUS_FOR_PROJECT.getCode());
        organize.setIsEmpty(0);
        organizeRepository.insert(organize);
        param.setGroupId(organize.getId());
    }
}
