package com.jd.mallcoo.mall.service;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.crm.contract.client.CrmServiceClient;
import com.jd.mallcoo.crm.contract.request.GetGroupsRequest;
import com.jd.mallcoo.crm.contract.request.GetProjectByGroupIdsRequest;
import com.jd.mallcoo.crm.contract.request.GetSingleProjectRequest;
import com.jd.mallcoo.crm.contract.response.dto.GroupDTO;
import com.jd.mallcoo.crm.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.dao.MallGroupDao;
import com.jd.mallcoo.mall.dao.OrganizationDao;
import com.jd.mallcoo.mall.pojo.*;
import com.jd.mallcoo.mp.user.common.DeployModel;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DateUtils;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.collections4.ListUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.jackson.JsonObjectDeserializer;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/24 16:43
 */
@Service
public class OrganizationService {

    @Resource
    private CrmServiceClient crmClient;

    @Autowired
    private OrganizationDao organizationDao;

    @Autowired
    private MallDao mallDao;

    @Autowired
    private MallService mallService;

    @Autowired
    private MallGroupDao mallGroupDao;

    @Autowired
    private MallGroupDao shopDao;

    private final Logger logger = LoggerFactory.getLogger(OrganizationService.class);

    public List<GroupDTO> getGroups(GetGroupsRequest request) {
        String uId = UUID.randomUUID().toString();
        try {
            ResultVO<BizResult<List<GroupDTO>>> resultVO = crmClient.getGroups(request);
            if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
                return resultVO.data.getData();
            }
            return null;
        } catch (Exception ex) {
            logger.error("getGroups " + uId + "error,ex:" + ex.getMessage());
            throw ex;
        }
    }

    public void syncGroups(CMSUserDTO user) {
        if (DeployModel.isLocal()) {
            syncCrmGroups(user);
        } else {
            syncMpGroups(user);
        }
    }

    private void syncCrmGroups(CMSUserDTO user) {
        try {
            GetGroupsRequest request = new GetGroupsRequest();
            List<GroupDTO> list = getGroups(request);
            if (list != null && list.size() > 0) {
                List<Long> groupIds = list.stream().map(GroupDTO::getGroupId).collect(Collectors.toList());
                organizationDao.deleteAllGroups(groupIds);
                //organizationDao.recoveryOrgs(groupIds,1 );
                for (int i = 0; i < list.size(); i++) {
                    Long groupId = list.get(i).getGroupId();
                    String groupName = list.get(i).getGroupName();
                    addOrUpdateOrganization(groupId, user, groupId, groupName, 1);
                }
            }
        } catch (Exception ex) {
            throw ex;
        }
    }

    private void syncMpGroups(CMSUserDTO user) {
        try {
            List<MallGroup> list = mallGroupDao.getMultiMallGroupListByIds(null);
            if (list != null && list.size() > 0) {
                for (int i = 0; i < list.size(); i++) {
                    Long groupId = list.get(i).getId();
                    String groupName = list.get(i).getName();
                    addOrUpdateOrganization(groupId, user, groupId, groupName, 1);
                }
            }
        } catch (Exception ex) {
            throw ex;
        }
    }


    public void syncProjects(Long groupId, CMSUserDTO user) {
        if (DeployModel.isLocal()) {
            syncCrmProjects(groupId, user);
        } else {
            syncMpProjects(groupId, user);
        }
    }

    private void syncCrmProjects(Long groupId, CMSUserDTO user) {
        try {
            GetProjectByGroupIdsRequest request = new GetProjectByGroupIdsRequest();
            request.setGroupIds(Arrays.asList(groupId));
            List<ProjectDTO> list = getProjectByGroupIds(request);
            if (list != null && list.size() > 0) {
                List<Long> projectIds = list.stream().map(ProjectDTO::getProjectId).collect(Collectors.toList());
                organizationDao.deleteProjects(groupId, projectIds);
                //organizationDao.recoveryOrgs(projectIds,3 );
                for (int i = 0; i < list.size(); i++) {
                    Long projectId = list.get(i).getProjectId();
                    String projectName = list.get(i).getPjName();
                    addOrUpdateOrganization(groupId, user, projectId, projectName, 3);
                }
            }
        } catch (Exception ex) {
            throw ex;
        }
    }

    private void syncMpProjects(Long groupId, CMSUserDTO user) {
        try {
            List<Mall> list = mallDao.listMalls(null, Arrays.asList(groupId), null);
            if (list != null && list.size() > 0) {
                for (int i = 0; i < list.size(); i++) {
                    Long projectId = list.get(i).getId();
                    String projectName = list.get(i).getName();
                    addOrUpdateOrganization(groupId, user, projectId, projectName, 3);
                }
            }
        } catch (Exception ex) {
            throw ex;
        }
    }

    private void addOrUpdateOrganization(Long groupId, CMSUserDTO user, Long projectId, String projectName, Integer type) {
        Organization organization = organizationDao.findOne(projectId, type);
        if (organization == null) {
            organization = new Organization();
            organization.setGroupId(groupId);
            organization.setCode(projectId);
            organization.setName(projectName);
            organization.setIsDel(0);
            organization.setType(type);
            organization.setCreateTime(LocalDateTime.now());
            organization.setCreator(user.getName());
            organization.setCreatorId(user.getId());
            organizationDao.insert(organization);
        } else {
            boolean updateFlag = false;
            if (projectName != null && !projectName.equals(organization.getName())) {
                organization.setName(projectName);
                updateFlag = true;
            }
            if (organization.getIsDel() == 1) {
                updateFlag = true;
            }
            if (updateFlag) {
                organizationDao.update(organization);
            }
        }
    }

    public List<ProjectDTO> getUnassignedProjectByGroupIds(GetProjectByGroupIdsRequest request) {
        Long groupId = request.getGroupIds().get(0);
        List<Organization> list = organizationDao.getUnassignedProjectList(groupId);
        return list.stream().map(it -> {
            ProjectDTO dto = new ProjectDTO();
            dto.setProjectId(it.getCode());
            dto.setPjName(it.getName());
            return dto;
        }).collect(Collectors.toList());
    }

    public List<ProjectDTO> getProjectByGroupIds(GetProjectByGroupIdsRequest request) {
        String uId = UUID.randomUUID().toString();
        try {
            ResultVO<BizResult<List<ProjectDTO>>> resultVO = crmClient.getProjectByGroupIds(request);
            if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
                return resultVO.data.getData();
            }
            return null;
        } catch (Exception ex) {
            logger.error("getProjectByGroupIds " + uId + "error,ex:" + ex.getMessage());
            throw ex;
        }
    }

    public List<OrganizationProjectCityDTO> getProjectsGroupByCity(List<Long> includeIds) {
        if (DeployModel.isLocal()) {
            return getCrmProjectsGroupByCity(includeIds);
        } else {
            return getMpProjectsGroupByCity(includeIds);
        }
    }

    private List<OrganizationProjectCityDTO> getCrmProjectsGroupByCity(List<Long> includeIds) {
        List<ProjectDTO> list = getSingleProject();
        if (list == null || list.size() == 0) {
            return null;
        }
        if (includeIds != null && includeIds.size() > 0) {
            list = list.stream().filter(x -> includeIds.contains(x.getProjectId())).collect(Collectors.toList());
        }
        List<OrganizationProjectCityDTO> result = new ArrayList<>();
        for (ProjectDTO project : list) {
            if (project.getCity() == null || project.getCity().isBlank()) {
                project.setCity("其他");
            }
            buildProjectCityDTO(result, project.getCityId(), project.getCity(), project.getProjectId(), project.getPjName(), project.getGroupId());
        }
        return result;
    }

    private void buildProjectCityDTO(List<OrganizationProjectCityDTO> result, Long cityId, String city, Long projectId, String projectName, Long groupId) {
        Optional<OrganizationProjectCityDTO> option = result.stream().filter(x -> x.getName().equals(city)).findFirst();
        OrganizationProjectCityDTO dto;
        if (option.isPresent()) {
            dto = option.get();
        } else {
            dto = new OrganizationProjectCityDTO();
            dto.setId(cityId);
            dto.setName(city);
            dto.setLevel(0);
            result.add(dto);
        }
        var childRen = dto.getChildren();
        if (childRen == null) {
            childRen = new ArrayList<>();
            dto.setChildren(childRen);
        }
        var child = new OrganizationProjectCityDTO();
        child.setId(projectId);
        child.setName(projectName);
        child.setLevel(1);
        child.setGroupId(groupId);
        childRen.add(child);
    }

    private List<OrganizationProjectCityDTO> getMpProjectsGroupByCity(List<Long> includeIds) {
        List<Mall> list = mallDao.querySingleMall(null);
        if (list == null || list.size() == 0) {
            return null;
        }
        if (includeIds != null && includeIds.size() > 0) {
            list = list.stream().filter(x -> includeIds.contains(x.getId())).collect(Collectors.toList());
        }
        List<OrganizationProjectCityDTO> result = new ArrayList<>();
        for (Mall project : list) {
            if (project.getCity() == null || project.getCity().isBlank()) {
                project.setCity("其他");
            }
            buildProjectCityDTO(result, null, project.getCity(), project.getId(), project.getName(), project.getGroupId());

        }
        return result;
    }

    public List<ProjectDTO> getSingleProject() {
        try {
            ResultVO<BizResult<List<ProjectDTO>>> resultVO = crmClient.getSingleProject(new GetSingleProjectRequest());
            if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
                return resultVO.data.getData();
            }
            return null;
        } catch (Exception ex) {
            throw ex;
        }
    }

    public List<OrganizationProjectDTO> getProjectList(Long groupId) {
        List<Organization> list = organizationDao.getProjectList(groupId);
        if (list != null && list.size() > 0) {
            return getProjectChildren(groupId, list);
        }
        return null;
    }

    public List<Organization> getInnerGroups() {
        return organizationDao.getGroupList();
    }

    public List<OrganizationProjectOneLevelDTO> getProjectOneLevelList(Long groupId, List<Long> currentUserOrgIds, List<Long> includeIds) {
        var parent = organizationDao.getByCode(groupId, 1);
        List<Organization> list = organizationDao.getProjectList(groupId);
        if (includeIds != null && includeIds.size() > 0) {
            list = getInclude(list, includeIds);
            if (list.stream().noneMatch(x -> x.getId() == parent.getId())) {
                list.add(parent);
            }
        }
        List<OrganizationProjectOneLevelDTO> projects = getOrganizationProjectOneLevelDTOS(list);
        if (projects == null || projects.size() == 0) {
            return projects;
        }
        if (currentUserOrgIds != null && !currentUserOrgIds.isEmpty()) {
            for (var item : projects) {
                item.setDisabled(true);
                if (currentUserOrgIds.contains(parent.getId()) ||
                        currentUserOrgIds.contains(item.getParentId()) ||
                        currentUserOrgIds.contains(item.getId()) || item.getId() < 0) {
                    item.setDisabled(false);
                }
                if (item.getId() == parent.getId()) {
                    item.setDisabled(false);
                }
            }
        }
        //构造未分配分组
        List<Long> ids = projects.stream()
                .filter(it -> it.getParentId() != null && it.getParentId() < 0 && !it.isDisabled())
                .map(OrganizationProjectOneLevelDTO::getParentId)
                .collect(Collectors.toList());
        if (ids != null && ids.size() > 0) {
            Long aLong = ids.get(0);
            OrganizationProjectOneLevelDTO project = new OrganizationProjectOneLevelDTO();
            project.setId(aLong);
            project.setCode(aLong);
            project.setName("待分配项目");
            project.setLeaf(false);
            project.setParentId(-1 * aLong);
            project.setOrgType(2);
            project.setChildCount(ids.size());
            projects.add(project);
        }
        return projects;
    }

    public List<Organization> getInclude(List<Organization> list, List<Long> includeIds) {
        for (var id : includeIds) {
            var include = list.stream().filter(x -> x.getId() == id).findFirst();
            if (include.isPresent()) {
                var parentId = include.get().getParentId();
                if (parentId != null && parentId > 0 && !includeIds.contains(parentId)) {
                    includeIds.add(parentId);
                    return getInclude(list, includeIds);
                }
            }
        }
        return list.stream().filter(x -> includeIds.contains(x.getId())).collect(Collectors.toList());
    }

    public List<OrganizationProjectChildDTO> getProjectChildList(Long parentId,CMSUserDTO currentUser) {
        Organization organization = organizationDao.findOne(Math.abs(parentId));
        if (organization == null) {
            return null;
        }

        var includeIds=currentUser.getOrgIdList();
        if (!currentUser.getUserType().equals(1)) {
            var allowGroupIdList = currentUser.getGroupIdList();
            if(allowGroupIdList==null || allowGroupIdList.contains(organization.getGroupId())==false){
                throw new BizException(ExceptionEnum.NO_PERMISSION);
            }
        }


        List<Long> includeCodes = new ArrayList<>();
        List<OrganizationProjectChildDTO> children = null;
        List<OrganizationProjectChildDTO> unassignedChildren = null;
        if (parentId < 0 || organization.getType().equals(1)) {
            List<Organization> unassignedList = organizationDao.getUnassignedProjectList(organization.getGroupId());
            if (unassignedList != null) {
                if (includeIds != null && includeIds.size() > 0) {
                    List<Long> unassignedCodes = unassignedList.stream().filter(it -> includeIds.contains(it.getId())).map(Organization::getCode).collect(Collectors.toList());
                    includeCodes.addAll(unassignedCodes);
                }
                unassignedChildren = getUnassignedChildren(unassignedList);
            }
        }
        if (parentId > 0) {
            List<Organization> list = organizationDao.getProjectList(organization.getGroupId());
            if (list != null) {
                if (includeIds != null && includeIds.size() > 0) {
                    List<Long> codes = list.stream().filter(it -> includeIds.contains(it.getId())).map(Organization::getCode).collect(Collectors.toList());
                    includeCodes.addAll(codes);
                }
            }
            children = getChildren(organization.getId(), list);
        }
        if (children == null && unassignedChildren == null) {
            return null;
        } else {
            List<OrganizationProjectChildDTO> result = new ArrayList<>();
            if (children != null) {
                result.addAll(children);
            }
            if (unassignedChildren != null) {
                result.addAll(unassignedChildren);
            }
            if (includeCodes.size() > 0) {
                result = result.stream().filter(it -> includeCodes.contains(it.getCode())).collect(Collectors.toList());
            }
            return result;
        }
    }

    private List<OrganizationProjectChildDTO> getUnassignedChildren(List<Organization> organizationList) {
        return organizationList.stream().map(it -> {
            OrganizationProjectChildDTO project = new OrganizationProjectChildDTO();
            project.setCode(it.getCode());
            project.setName(it.getName());
            project.setParentName("");
            return project;
        }).collect(Collectors.toList());
    }

    private List<OrganizationProjectChildDTO> getChildren(Long parentId, List<Organization> organizationList) {
        if (organizationList == null || organizationList.size() == 0) {
            return null;
        }
        String parentName = Optional.ofNullable(organizationList.stream().filter(it -> it.getId() == parentId)
                .findFirst().get().getName()).orElse(null);
        List<OrganizationProjectChildDTO> projectList =
                organizationList.stream().filter(it -> it.getParentId() != null && it.getParentId().equals(parentId) && it.getType().equals(3))
                        .map(it -> {
                            OrganizationProjectChildDTO project = new OrganizationProjectChildDTO();
                            project.setCode(it.getCode());
                            project.setName(it.getName());
                            project.setParentName(parentName);
                            return project;
                        }).collect(Collectors.toList());
        List<Long> projectGroupList =
                organizationList.stream().filter(it -> it.getParentId() != null && it.getParentId().equals(parentId) && it.getType().equals(2))
                        .map(Organization::getId).collect(Collectors.toList());
        if (projectGroupList != null && projectGroupList.size() > 0) {
            for (Long id : projectGroupList) {
                List<OrganizationProjectChildDTO> children = getChildren(id, organizationList);
                projectList.addAll(children);
            }
        }
        return projectList;
    }

    private List<OrganizationProjectDTO> getProjectChildren(Long parentId, List<Organization> organizationList) {
        List<OrganizationProjectDTO> projectList =
                organizationList.stream().filter(it -> it.getParentId().equals(parentId)).map(it -> {
                    OrganizationProjectDTO project = new OrganizationProjectDTO();
                    project.setCode(it.getCode());
                    project.setName(it.getName());
                    project.setDesc(it.getDesc());
                    return project;
                }).collect(Collectors.toList());
        if (projectList != null && projectList.size() > 0) {
            for (OrganizationProjectDTO project : projectList) {
                List<OrganizationProjectDTO> children = getProjectChildren(project.getCode(), organizationList);
                project.setChildren(children);
            }
        }
        return projectList;
    }

    public OrganizationProjectDTO getProjectListByProjectId(Long projectId) {
        Organization organization = organizationDao.findOne(projectId, 0);
        if (organization == null) {
            return null;
        }
        List<Organization> list = organizationDao.getProjectList(organization.getGroupId());
        List<OrganizationProjectDTO> children = getProjectChildren(projectId, list);
        OrganizationProjectDTO project = new OrganizationProjectDTO();
        project.setCode(organization.getCode());
        project.setName(organization.getName());
        project.setDesc(organization.getDesc());
        project.setChildren(children);
        return getProjectParent(project, organization.getParentId(), list);
    }

    private OrganizationProjectDTO getProjectParent(OrganizationProjectDTO child, Long parentId, List<Organization> organizationList) {
        Organization organization = organizationList.stream().filter(it -> it.getCode().equals(parentId)).findFirst().orElse(null);
        if (organization == null) {
            return child;
        }
        OrganizationProjectDTO parent = new OrganizationProjectDTO();
        parent.setCode(organization.getCode());
        parent.setName(organization.getName());
        parent.setDesc(organization.getDesc());
        parent.setChildren(Arrays.asList(child));
        return getProjectParent(parent, organization.getParentId(), organizationList);
    }

    public Pager<OrganizationDTO> getAllProjectsByProjectId(Long parentId, String projectName,
                                                            Integer projectType, List<Long> includeIds, Integer pageIndex, Integer pageSize) {
        Pager<Organization> page = organizationDao.query(parentId, includeIds, pageIndex, pageSize, projectName, projectType);
        if (page.getData() == null) {
            return null;
        }
        List<OrganizationDTO> list = ModelConverter.toVos(page.getData(), OrganizationDTO.class);
        list.stream().forEach(it -> {
            LocalDateTime date = page.getData().stream().filter(m -> m.getCode().equals(it.getCode())).map(Organization::getCreateTime).findFirst().orElse(null);
            it.setCreateTime(DateUtils.asDate(date));
        });
        return new Pager<>(page.getPageIndex(), page.getPageSize(), page.getTotalCount(), list);
    }

    public List<OrganizationProjectSearchDTO> searchByKeyword(String keyword) {
        List<Organization> list = organizationDao.searchByKeyword(keyword);
        if (list == null || list.size() == 0) {
            return null;
        }
        return list.stream().map(it -> {
            OrganizationProjectSearchDTO dto = new OrganizationProjectSearchDTO();
            dto.setId(it.getId());
            dto.setCode(it.getCode());
            dto.setName(it.getName());
            dto.setDesc(it.getDesc());
            dto.setGroupId(it.getGroupId());
            dto.setLeaf(false);
            return dto;
        }).collect(Collectors.toList());
    }

    private List<OrganizationProjectOneLevelDTO> getOrganizationProjectOneLevelDTOS(List<Organization> list) {
        if (list == null || list.size() == 0) {
            return null;
        }
        return list.stream().map(it -> {
            OrganizationProjectOneLevelDTO dto = new OrganizationProjectOneLevelDTO();
            dto.setId(it.getId());
            dto.setCode(it.getCode());
            dto.setName(it.getName());
            dto.setDesc(it.getDesc());
            dto.setOrgType(it.getType());
            dto.setParentId(it.getParentId());
            if (it.getType().equals(3)) {
                dto.setLeaf(true);
                if (StringUtils.isEmpty(it.getParentId())) {
                    Long groupId = list.stream().filter(g -> g.getCode() != null
                            && g.getCode().equals(it.getGroupId()) && g.getType().equals(1))
                            .map(Organization::getId).findFirst().orElse(0L);
                    dto.setParentId(-1 * groupId);
                }
            } else {
                dto.setLeaf(false);
            }
            return dto;
        }).collect(Collectors.toList());
    }

    public void checkName(Organization organization) {
        if (organization.getId() > 0) {
            Organization orgOld = organizationDao.findOne(organization.getId());
            if (orgOld == null) {
                throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
            }
            organization.setType(orgOld.getType());
            organization.setGroupId(orgOld.getGroupId());
        }
        if (organization.getType().equals(2)) {
            Organization org = organizationDao.queryByNameAndGroupId(organization.getName().trim(), organization.getGroupId());
            if (org != null && org.getId() != organization.getId()) {
                throw new BizException(ExceptionEnum.PROJECT_GROUP_ALREADY_EXISTS);
            }
        }
    }

    public Boolean insert(Organization organization) {

        if (organization.getType().equals(2)) {
            ProjectGroup projectGroup = new ProjectGroup();
            projectGroup.setName(organization.getName());
            Long code = insertProjectGroup(projectGroup);
            if (code > 0) {
                organization.setCode(code);
            } else {
                return false;
            }
            return organizationDao.insert(organization);
        }
        if (organization.getType().equals(3)) {
            Organization db = organizationDao.findOne(organization.getCode(), 3);
            if (db == null || !StringUtils.isEmpty(db.getParentId())) {
                return false;
            }
            db.setParentId(organization.getParentId());
            db.setCreateTime(LocalDateTime.now());
            db.setCreator(organization.getCreator());
            db.setCreatorId(organization.getCreatorId());
            db.setSortNum(organization.getSortNum());
            return organizationDao.update(db);
        }
        return false;
    }

    public Long insertProjectGroup(ProjectGroup projectGroup) {
        return organizationDao.insertProjectGroup(projectGroup);
    }

    public Boolean update(Organization organization) {
        return organizationDao.update(organization);
    }

    public Boolean deleteById(Long id) {
        return organizationDao.deleteById(id);
    }

    /**
     * Id集合查询组织信息
     */
    public List<OrganizationDTO> getByIds(List<Long> orgIds) {
        var result = organizationDao.getByIds(orgIds);
        return ModelConverter.toVos(result, OrganizationDTO.class);
    }

    /**
     * 查询集团根节点
     */
    public OrganizationDTO getRoot(Long groupId) {
        var result = organizationDao.getByCode(groupId, 1);
        return ModelConverter.toVo(result, OrganizationDTO.class);
    }

    /**
     * 同步用户的组织信息
     */
    public void syncUserOrganization(CMSUser user) {
        try {
            var organizations = organizationDao.getOrganizationByGroupIds(user.getGroupIdList());
            var organizationIds = organizations.stream().map(EntityBase::getId).collect(Collectors.toList());
            var organizationMallIds = organizations.stream().filter(x -> x.getType() == 3).map(Organization::getCode).collect(Collectors.toList());

            //新的用户的组织
            var newOrganization = getNewOrganization(user.getOrgIdList(), organizations, 0);
            //新的用户的组织ID
            var newOrgIds = newOrganization.stream().map(Organization::getId).distinct().collect(Collectors.toList());
            var newOrgGroupCodes = newOrganization.stream().filter(x -> x.getType() == 1).map(Organization::getCode).collect(Collectors.toList());
            var newOrgName = newOrganization.stream().filter(x -> x.getType() == 1 || (x.getParentId() == null && !newOrgGroupCodes.contains(x.getGroupId())) ||
                    (x.getParentId() != null && !newOrgIds.contains((x.getParentId()))))
                    .map(Organization::getName).collect(Collectors.joining(","));

            var singleMallIds = user.getMallIdList().stream().filter(x -> !organizationMallIds.contains(x)).collect(Collectors.toList());
            String singleMallNames = "";
            if (singleMallIds.size() > 0) {
                var singleMalls = mallService.getMallListByIds(singleMallIds);
                if (singleMalls.size() > 0) {
                    singleMallNames = singleMalls.stream().map(MallSimpleDTO::getName).collect(Collectors.joining(","));
                }
            }
            if (!singleMallNames.isEmpty()) {
                newOrgName = newOrgName + ',' + singleMallNames;
            }
            //新的用户有组织的商场ID
            var newOrgMallIds = organizations.stream()
                    .filter(x -> x.getType() == 3 && (newOrgIds.contains(x.getId()) || newOrgIds.contains(x.getParentId()) || newOrgGroupCodes.contains(x.getGroupId())))
                    .map(Organization::getCode)
                    .collect(Collectors.toList());
            //新的用户的商场ID集合
            var newMallIds = ListUtils.union(singleMallIds, newOrgMallIds).stream().distinct().collect(Collectors.toList());
            user.setOrgIdList(newOrgIds);
            user.setOrgName(newOrgName);
            user.setMallIdList(newMallIds);
        } catch (Exception ignored) {
        }
    }

    //根据用户现有的组织ID和最新的组织架构关系计算出用户最新的组织信息
    public List<Organization> getNewOrganization(List<Long> orgIdList, List<Organization> orgList, int level) {
        List<Organization> result = new ArrayList<>();
        for (var orgId : orgIdList) {
            var org = orgList.stream().filter(x -> x.getId() == orgId).findFirst();
            if (org.isPresent()) {
                result.add(org.get());
                if (org.get().getType() == 1) {
                    var childIds = orgList.stream()
                            .filter(x -> (x.getParentId() != null && x.getParentId().equals(orgId)) || (x.getParentId() == null && x.getType() == 3 && x.getGroupId().equals(org.get().getGroupId())))
                            .map(Organization::getId)
                            .collect(Collectors.toList());
                    result = ListUtils.union(result, getNewOrganization(childIds, orgList, level + 1));
                }
                if (org.get().getType() == 2) {
                    var childIds = orgList.stream()
                            .filter(x -> (x.getParentId() != null && x.getParentId().equals(orgId)))
                            .map(Organization::getId)
                            .collect(Collectors.toList());
                    result = ListUtils.union(result, getNewOrganization(childIds, orgList, level + 1));
                }
            }
        }
        return result.stream().distinct().collect(Collectors.toList());
    }
}
