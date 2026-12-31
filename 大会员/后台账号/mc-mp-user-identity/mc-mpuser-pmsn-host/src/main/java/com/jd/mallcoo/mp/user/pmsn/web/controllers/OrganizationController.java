package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.crm.contract.request.GetProjectByGroupIdsRequest;
import com.jd.mallcoo.crm.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.mall.pojo.Organization;
import com.jd.mallcoo.mall.service.OrganizationService;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.GetOrganizationGroupRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.InsertProjectRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.QueryOrganizationRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.service.UserService;
import com.mongodb.lang.Nullable;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/23 14:15
 */
@RestController
@RequestMapping("/organization")
public class OrganizationController {

   @Autowired
   private OrganizationService organizationService;

   @Autowired
   private UserService userService;

   private CMSUserDTO currentUser() {
      return AuthContextUtil.getCurrentUser();
   }

   /**
    * 查询所有集团
    *
    * @param
    * @return
    */
   //@CheckPermission(PermissionList.OrganizationList)
   @ApiOperation("获取集团列表")
   @GetMapping("/group/list")
   public List<OrganizationProjectOneLevelDTO> getGroups() throws InterruptedException {
      CMSUserDTO user = AuthContextUtil.getCurrentUser();
      UserTypeEnum userTypeEnum = UserTypeEnum.getEnum(user.getUserType());
      if (!userTypeEnum.isInnerUser() && !userTypeEnum.isGroupType()) {
         return null;
      } else {
         organizationService.syncGroups(user);
         Thread.sleep(500);
         return getOrganizationProjectOneLevelDTOS(user.getGroupIdList());
      }
   }

   private List<OrganizationProjectOneLevelDTO> getOrganizationProjectOneLevelDTOS(List<Long> includeIds) {
      List<Organization> list = organizationService.getInnerGroups();
      if (includeIds != null && includeIds.size() > 0) {
         list = list.stream()
                 .filter(it -> includeIds.contains(it.getCode()))
                 .collect(Collectors.toList());
      }
      return list.stream().map(it -> {
         OrganizationProjectOneLevelDTO dto = new OrganizationProjectOneLevelDTO();
         dto.setId(it.getId());
         dto.setCode(it.getCode());
         dto.setName(it.getName());
         dto.setLeaf(false);
         return dto;
      }).collect(Collectors.toList());
   }

   /**
    * 查询所有集团
    *
    * @param
    * @return
    */
   @ApiOperation("获取集团列表(内部)")
   @GetMapping("/group/innerList")
   public List<OrganizationProjectOneLevelDTO> getInnerGroups(@RequestParam("userId") @Nullable Long userId) {
      var includeGroupIds = currentUser().getGroupIdList();
      var userType = currentUser().getUserType();
      if (userId != null && userId > 0) {
         var user = userService.getEditUserById(userId);
         if (user != null) {
            includeGroupIds = user.getGroupIdList();
            userType = user.getUserType();
         }
      }
      UserTypeEnum userTypeEnum = UserTypeEnum.getEnum(userType);
      if (!userTypeEnum.isInnerUser() && !userTypeEnum.isGroupType()) {
         return null;
      } else {
         return getOrganizationProjectOneLevelDTOS(includeGroupIds);
      }
   }

   /**
    * 查询集团下所有项目、项目组
    *
    * @param
    * @return
    */
   //@CheckPermission(PermissionList.OrganizationList)
   @ApiOperation("查询集团下所有项目、项目组")
   @GetMapping("/project/list/{groupId}")
   public List<OrganizationProjectOneLevelDTO> getProjects(@PathVariable("groupId") Long groupId) throws InterruptedException {
      organizationService.syncProjects(groupId, currentUser());
      Thread.sleep(500);

      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
      if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
         var allowGroupIdList = currentUser.getGroupIdList();
         if(allowGroupIdList==null || allowGroupIdList.contains(groupId)==false){
            throw new BizException(ExceptionEnum.NO_PERMISSION);
         }
      }

      return organizationService.getProjectOneLevelList(groupId,currentUser().getOrgIdList(),currentUser().getOrgIdList());
   }

   /**
    * 查询集团下所有项目、项目组
    *
    * @param
    * @return
    */
   @ApiOperation("查询集团下所有项目、项目组")
   @GetMapping("/project/innerList/{groupId}")
   public List<OrganizationProjectOneLevelDTO> getInnerProjects(@PathVariable("groupId") Long groupId, @RequestParam("userId") @Nullable Long userId) {
      if (userId != null && userId > 0) {
         var user = userService.getEditUserById(userId);
         if (user != null) {
            return organizationService.getProjectOneLevelList(groupId,null, user.getOrgIdList());
         }
      }
      return organizationService.getProjectOneLevelList(groupId, currentUser().getOrgIdList(),null);
   }

   /**
    * 查询所有子项目
    *
    * @param
    * @return
    */
   //@CheckPermission(PermissionList.OrganizationList)
   @ApiOperation("查询所有子项目")
   @GetMapping("/project/childList/{parentId}")
   public List<OrganizationProjectChildDTO> getChildProjects(@PathVariable("parentId") Long parentId) {
      CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

      return organizationService.getProjectChildList(parentId, currentUser);

   }


   /**
    * 查询某个项目/项目组所在树
    *
    * @param
    * @return
    */
   @GetMapping("/project/listTree/{projectId}")
   public OrganizationProjectDTO getProjectsTreeByProjectId(@PathVariable("projectId") Long projectId) {
      return organizationService.getProjectListByProjectId(projectId);
   }

   /**
    * 查询集团下所有项目、项目组
    *
    * @param request 查询参数
    * @return
    */
   @CheckPermission(PermissionList.OrganizationList)
   @ApiOperation("关键字搜索集团下所有项目、项目组")
   @PostMapping("/project/search")
   public List<OrganizationProjectSearchDTO> getByKeyword(
           @RequestBody @Validated GetOrganizationGroupRequest request) {
      return organizationService.searchByKeyword(request.getKeyword());
   }


   /**
    * 查询某个项目/项目组所有子元素
    *
    * @param
    * @return
    */
   @CheckPermission(PermissionList.OrganizationList)
   @ApiOperation("根据parentId查询列表页")
   @PostMapping("/project/listAll/{projectId}")
   public Pager<OrganizationDTO> getAllProjectsByProjectId(@PathVariable("projectId") Long projectId,
                                                           @RequestBody QueryOrganizationRequest request) {
      return organizationService.getAllProjectsByProjectId(projectId, request.getProjectName(),
              request.getProjectType(),currentUser().getOrgIdList(), request.getPageIndex(), request.getPageSize());
   }

   /**
    * 查询单项目(按城市分组)
    */
   @ApiOperation("查询单项目(按城市分组)")
   @GetMapping("/project/getByCity")
   public List<OrganizationProjectCityDTO> getProjectsGroupByCity(@RequestParam("userId") @Nullable Long userId) {
      var includeMallIds = currentUser().getMallIdList();
      if (userId != null && userId > 0) {
         var user = userService.getEditUserById(userId);
         if (user != null) {
            includeMallIds = user.getMallIdList();
         }
      }
      return organizationService.getProjectsGroupByCity(includeMallIds);
   }

   /**
    * 根据集团list查询商场
    *
    * @param
    * @return
    */
   @ApiOperation("根据集团Id查询商场")
   @PostMapping("/project/getProjectByGroupIds")
   public List<ProjectDTO> getProjectByGroupIds(@RequestBody GetProjectByGroupIdsRequest request) {
      return organizationService.getUnassignedProjectByGroupIds(request);
   }

   /**
    * 新增项目
    *
    * @param request 新增项目请求参数
    */
   @CheckPermission(PermissionList.OrganizationEdit)
   @ApiOperation("新增项目")
   @PostMapping("/project/insert")
   public boolean insertProject(@RequestBody @Validated InsertProjectRequest request) {

      CMSUserDTO user = AuthContextUtil.getCurrentUser();
      Organization organization = ModelConverter.toVo(request, Organization.class);
      organizationService.checkName(organization);
      organization.setIsDel(0);
      organization.setCreateTime(LocalDateTime.now());
      organization.setCreator(user.getName());
      organization.setCreatorId(user.getId());
      return organizationService.insert(organization);
   }

   /**
    * 更新项目
    *
    * @param id
    * @param request
    * @return
    */
   @CheckPermission(PermissionList.OrganizationEdit)
   @ApiOperation("更新项目")
   @PostMapping("/project/update/{Id}")
   public boolean updateProject(@PathVariable("Id") Long id,
                                @RequestBody @Validated InsertProjectRequest request) {

      CMSUserDTO user = AuthContextUtil.getCurrentUser();
      Organization organization = ModelConverter.toVo(request, Organization.class);
      organization.setUpdateTime(LocalDateTime.now());
      organization.setUpdator(user.getName());
      organization.setUpdatorId(user.getId());
      organization.setId(id);
      organizationService.checkName(organization);
      return organizationService.update(organization);
   }

   /**
    * 删除项目
    *
    * @param id 删除项目请求参数
    */
   @CheckPermission(PermissionList.OrganizationEdit)
   @ApiOperation("删除项目")
   @PostMapping("/project/delete/{Id}")
   public boolean deleteProject(@PathVariable("Id") Long id) {

      return organizationService.deleteById(id);
   }

   /**
    * 根据Code查询
    */
   @PostMapping("/getByIds")
   public List<OrganizationDTO> getByIds(@RequestBody GetOrganizationGroupRequest request) {
      return organizationService.getByIds(request.getOrgIds());
   }
}
