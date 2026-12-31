package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.crm.contract.request.GetProjectByGroupIdsRequest;
import com.jd.mallcoo.crm.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.dao.MallGroupDao;
import com.jd.mallcoo.mall.dao.OrganizationDao;
import com.jd.mallcoo.mall.pojo.*;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DateUtils;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import org.apache.commons.collections4.ListUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/24 16:43
 */
@Service
public class OrganizationService {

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

    public void syncToday() {
        syncGroup(1);
        syncMall(1);
    }

    /**
     * 获取集团下待分配的项目列表
     */
    public List<ProjectDTO> getUnassignedProjectByGroupIds(GetProjectByGroupIdsRequest request) {
        Long groupId = request.getGroupIds().get(0);
        List<Organization> list = organizationDao.getUnassignedList(groupId);
        return list.stream().map(it -> {
            ProjectDTO dto = new ProjectDTO();
            dto.setProjectId(it.getCode());
            dto.setPjName(it.getName());
            return dto;
        }).collect(Collectors.toList());
    }

    /**
     * 查询单项目商场
     *
     * @param includeIds
     * @return
     */
    public List<OrganizationProjectCityDTO> getProjectsGroupByCity(List<Long> includeIds) {

        var singleMallGroupList = mallGroupDao.getListByProjectType(1);
        if (CollectionUtils.isEmpty(singleMallGroupList)) {
            return new ArrayList<>();
        }
        var singleMallGroupIdList = singleMallGroupList.stream().map(x -> x.getId()).collect(Collectors.toList());
        List<Mall> list = mallDao.querySingleMall(singleMallGroupIdList, includeIds);
        if (list == null || list.size() == 0) {
            return new ArrayList<>();
        }
        List<OrganizationProjectCityDTO> result = new ArrayList<>();
        for (Mall mall : list) {
            if (mall.getCity() == null || mall.getCity().isBlank()) {
                mall.setCity("其他");
            }
            buildProjectCityDTO(result, null, mall.getCity(), mall.getId(), mall.getName(), mall.getGroupId());
        }
        return result;
    }

    /**
     * 构建城市分组的单项目组织架构
     */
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

    /**
     * 获取所有集团级组织架构（集团级）
     */
    public List<OrganizationNodeDTO> getGroupOrgList(List<Long> includeIds) {
        List<Organization> list = organizationDao.getGroupOrgList();
        if (includeIds != null && includeIds.size() > 0) {
            list = list.stream()
                    .filter(it -> includeIds.contains(it.getCode()))
                    .collect(Collectors.toList());
        }
        return list.stream().map(it -> {
            OrganizationNodeDTO dto = new OrganizationNodeDTO();
            dto.setId(it.getId());
            dto.setCode(it.getCode());
            dto.setName(it.getName());
            dto.setLeaf(false);
            return dto;
        }).collect(Collectors.toList());
    }

    /**
     * 获取集团下组织架构结构信息
     */
    public List<OrganizationNodeDTO> getChildOrgList(Long groupId, List<Long> currentUserOrgIds, List<Long> includeIds) {
        var parent = organizationDao.getByCode(groupId, 1);
        List<Organization> list = organizationDao.getListByGroup(groupId);
        if (includeIds != null && includeIds.size() > 0) {
            list = getInclude(list, includeIds);
            if (list.stream().noneMatch(x -> x.getId() == parent.getId())) {
                list.add(parent);
            }
        }
        //先同步  在查询
        syncMallByGroup(groupId);
        List<OrganizationNodeDTO> projects = getOrganizationNodeDTOS(list);
        if (projects.size() == 0) {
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
                .filter(it -> it.getParentId() != null && it.getParentId() < 0)
                .map(OrganizationNodeDTO::getParentId)
                .collect(Collectors.toList());

        if (ids.size() > 0) {
            Long aLong = ids.get(0);
            OrganizationNodeDTO project = new OrganizationNodeDTO();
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

    public List<OrganizationProjectChildDTO> getProjectChildList(Long parentId) {
        Organization organization = organizationDao.getById(Math.abs(parentId));
        if (organization == null) {
            return null;
        }
        List<OrganizationProjectChildDTO> children = null;
        List<OrganizationProjectChildDTO> unassignedChildren = null;
        if (parentId < 0 || organization.getType().equals(1)) {
            List<Organization> unassignedList = organizationDao.getUnassignedList(organization.getGroupId());
            unassignedChildren = getUnassignedChildren(unassignedList);
        }
        if (parentId > 0) {
            List<Organization> list = organizationDao.getListByGroup(organization.getGroupId());
            children = getChildren(organization.getId(), list);
        }
        if (children == null && unassignedChildren == null) {
            return null;
        } else {
            List<OrganizationProjectChildDTO> result = new ArrayList<>();
            if (children != null && children.size() > 0) {
                result.addAll(children);
            }
            if (unassignedChildren != null && unassignedChildren.size() > 0) {
                result.addAll(unassignedChildren);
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
        String parentName = organizationList.stream().filter(it -> it.getId() == parentId)
                .findFirst().get().getName();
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
        Organization organization = organizationDao.getByCode(projectId, 0);
        if (organization == null) {
            return null;
        }
        List<Organization> list = organizationDao.getListByGroup(organization.getGroupId());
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
                                                            Integer projectType, Integer pageIndex, Integer pageSize) {
        Pager<Organization> page = organizationDao.query(parentId, pageIndex, pageSize, projectName, projectType);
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

    /**
     * 关键子搜索
     */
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

    private List<OrganizationNodeDTO> getOrganizationNodeDTOS(List<Organization> list) {
        if (list == null || list.size() == 0) {
            return null;
        }
        return list.stream().map(it -> {
            OrganizationNodeDTO dto = new OrganizationNodeDTO();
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

    /**
     * 校验项目组重名
     */
    public void checkName(Organization organization) {

        if (organizationDao.checkName(organization.getId(), organization.getName().trim(), organization.getGroupId())) {
            throw new BizException(ExceptionEnum.PROJECT_GROUP_ALREADY_EXISTS);
        }
    }

    /**
     * 新增项目、项目组
     */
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
            Organization db = organizationDao.getByCode(organization.getCode(), 3);
            if (db == null || !StringUtils.isEmpty(db.getParentId())) {
                return false;
            }
            db.setParentId(organization.getParentId());
            db.setUpdateTime(LocalDateTime.now());
            db.setUpdator(organization.getCreator());
            db.setUpdatorId(organization.getCreatorId());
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

            if (user.getOrgIdList() == null || user.getOrgIdList().size() == 0) {
                return;
            }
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
                    singleMallNames = singleMalls.stream().map(x -> x.getName()).collect(Collectors.joining(","));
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

    /**
     * 同步集团组织
     *
     * @param period period null:5分钟   1：当天   2：一月内  9：所有
     */
    public void syncGroup(Integer period) {
        var startTime = LocalDateTime.now().minusMinutes(5);
        if (period != null) {
            if (period == 1) startTime = LocalDate.now().atTime(0, 0, 0);
            if (period == 2) startTime = LocalDate.now().minusDays(30).atTime(0, 0, 0);
            if (period == 9) startTime = null;
        }
        var groupList = mallGroupDao.getListByUpdateTime(startTime);
        if (groupList == null || groupList.size() == 0) return;

        var groupIdList = groupList.stream().map(x -> x.getId()).collect(Collectors.toList());
        var orgList = organizationDao.getGroupOrgList(groupIdList);
        var updateList = new ArrayList<Organization>();
        var addList = new ArrayList<Organization>();

        for (var group : groupList) {
            var status = group.getStatus();
            var first = orgList.stream().filter(x -> x.getGroupId().equals(group.getId())).findFirst();
            if (first.isPresent()) {
                var org = first.get();
                if (group.getProjectType() == 1 || status != org.getStatus() || !group.getName().equals(org.getName())) {
                    org.setName(group.getName());
                    org.setStatus(group.getStatus());
                    if (org.getStatus() == -1 || group.getProjectType() == 1) {
                        org.setIsDel(1);
                        org.setStatus(-1);
                    } else {
                        org.setIsDel(0);
                        org.setStatus(1);
                    }
                    updateList.add(org);
                }
            } else {
                var organization = new Organization();
                organization.setGroupId(group.getId());
                organization.setCode(group.getId());
                organization.setName(group.getName());
                if (organization.getStatus() == -1 || group.getProjectType() == 1) {
                    organization.setIsDel(1);
                    organization.setStatus(-1);
                } else {
                    organization.setIsDel(0);
                    organization.setStatus(1);
                }
                organization.setType(1);
                organization.setCreateTime(LocalDateTime.now());
                organization.setUpdateTime(LocalDateTime.now());
                addList.add(organization);
            }
        }
        if (updateList.size() > 0) {
            organizationDao.batchUpdate(updateList);
        }
        if (addList.size() > 0) {
            organizationDao.batchInsert(addList);
        }
    }

    /**
     * 同步项目组织
     *
     * @param period period null:5分钟   1：当天   2：一月内  9：所有
     */
    public void syncMall(Integer period) {

        var startTime = LocalDateTime.now().minusMinutes(5);
        if (period != null) {
            if (period == 1) startTime = LocalDate.now().atTime(0, 0, 0);
            if (period == 2) startTime = LocalDate.now().minusDays(30).atTime(0, 0, 0);
            if (period == 9) startTime = null;
        }
        var mallList = mallDao.getListByUpdateTime(startTime);
        if (mallList == null || mallList.size() == 0) return;

        var mallIdList = mallList.stream().map(x -> x.getId()).collect(Collectors.toList());
        var orgList = organizationDao.getMallOrgList(mallIdList);
        var updateList = new ArrayList<Organization>();
        var addList = new ArrayList<Organization>();
        for (var mall : mallList) {
            var status = mall.getStatus();
            var first = orgList.stream().filter(x -> x.getCode().equals(mall.getId())).findFirst();
            if (first.isPresent()) {
                var org = first.get();
                if (status != org.getStatus() || !mall.getName().equals(org.getName()) || !mall.getGroupId().equals(org.getGroupId())) {
                    org.setName(mall.getName());
                    org.setGroupId(mall.getGroupId());
                    org.setStatus(mall.getStatus());
                    if (org.getStatus() == -1) {
                        org.setIsDel(1);
                    } else {
                        org.setIsDel(0);
                    }
                    updateList.add(org);
                }
            } else if (status != -1) {
                var organization = new Organization();
                organization.setGroupId(mall.getGroupId());
                organization.setCode(mall.getId());
                organization.setName(mall.getName());
                organization.setIsDel(0);
                organization.setStatus(1);
                organization.setType(3);
                organization.setCreateTime(LocalDateTime.now());
                organization.setUpdateTime(LocalDateTime.now());
                addList.add(organization);
            }
        }
        if (updateList.size() > 0) {
            organizationDao.batchUpdate(updateList);
        }
        if (addList.size() > 0) {
            organizationDao.batchInsert(addList);
        }
    }

    /**
     * 同步一个集团下的项目组织
     */
    public void syncMallByGroup(Long groupId) {

        var mallList = mallDao.getAllByGroupID(groupId);
        if (mallList == null || mallList.size() == 0) return;

        var mallIdList = mallList.stream().map(x -> x.getId()).collect(Collectors.toList());
        var orgList = organizationDao.getMallOrgList(mallIdList);
        var updateList = new ArrayList<Organization>();
        var addList = new ArrayList<Organization>();
        for (var mall : mallList) {
            var status = mall.getStatus();
            var first = orgList.stream().filter(x -> x.getCode().equals(mall.getId())).findFirst();
            if (first.isPresent()) {
                var org = first.get();
                if (status != org.getStatus() || !mall.getName().equals(org.getName()) || !mall.getGroupId().equals(org.getGroupId())) {
                    org.setName(mall.getName());
                    org.setGroupId(mall.getGroupId());
                    org.setStatus(mall.getStatus());
                    if (org.getStatus() == -1) {
                        org.setIsDel(1);
                    } else {
                        org.setIsDel(0);
                    }
                    updateList.add(org);
                }
            } else if (status != -1) {
                var organization = new Organization();
                organization.setGroupId(mall.getGroupId());
                organization.setCode(mall.getId());
                organization.setName(mall.getName());
                organization.setIsDel(0);
                organization.setStatus(1);
                organization.setType(3);
                organization.setCreateTime(LocalDateTime.now());
                organization.setUpdateTime(LocalDateTime.now());
                addList.add(organization);
            }
        }
        if (updateList.size() > 0) {
            organizationDao.batchUpdate(updateList);
        }
        if (addList.size() > 0) {
            organizationDao.batchInsert(addList);
        }
    }
}
