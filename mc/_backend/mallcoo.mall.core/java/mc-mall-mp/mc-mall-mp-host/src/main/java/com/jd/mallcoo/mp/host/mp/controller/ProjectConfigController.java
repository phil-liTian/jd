package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.BusinessType;
import com.jd.mallcoo.mp.common.enums.CRMType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.project.InsertUpdateGroupBusinessPoolRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.project.InsertUpdateGroupProjectRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.project.InsertUpdateMallSubGroupRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.project.UpdateProjectConfigMallGroupRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.project.*;
import com.jd.mallcoo.mp.mp.contract.dto.GroupProjectRequest;
import com.jd.mallcoo.mp.mp.contract.dto.GroupProjectResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.service.MalllService;
import com.jd.mallcoo.mp.pojo.entity.MallCardSetting;
import com.jd.mallcoo.mp.pojo.entity.MallConfig;
import com.jd.mallcoo.mp.pojo.entity.UserBusinessPool;
import com.jd.mallcoo.mp.pojo.entity.app.AppInfo;
import com.jd.mallcoo.mp.pojo.entity.app.AppVersion_SP;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectApp;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.pojo.entity.group.MallSubGroup;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 项目配置控制器 - 集团商场配置
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ProjectConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("ProjectConfig/")
@Tag(name = "项目配置管理")
public class ProjectConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ProjectConfigController.class);

    // Repository 注入
    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ProjectConfigRepo projectConfigRepository;

    @Autowired
    private AppInfoRepo appInfoRepo;

    @Autowired
    private ProjectAppRepo projectAppRepo;

    @Autowired
    private AppVersionRepo appVersionRepo;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    @Autowired
    private MallCardSettingRepo mallCardSettingRepo;

    @Autowired
    private UserBusinessPoolRepo userBusinessPoolRepo;

    @Autowired
    private MallGroupRepo mallGroupRepo;

    @Autowired
    private MallSubGroupRepo mallSubGroupRepo;

    @Autowired
    private MalllService malllService;

    // ========== 集团商场配置 ==========

    /**
     * 集团商场配置列表
     *
     * @return 列表页面
     */
    @GetMapping("ProjectConfigList")
    @Operation(summary = "集团商场配置列表")
    @CheckPermission(Permission.PROJECT_CONFIG_LIST)
    ApiResponse<Map<String, Object>> projectConfigList() {
        try {
            Map<String, Object> response = new HashMap<>();
            
            List<Mall> mallList = malllService.getMallList();
            response.put("mallList", mallList);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团商场配置列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团商场配置列表视图
     *
     * @param mallId    商场Id
     * @param name      名称
     * @param pageIndex 页码
     * @param pageSize  页大小
     * @return 列表数据
     */
    @GetMapping("ProjectConfigListView")
    @Operation(summary = "集团商场配置列表视图")
    @CheckPermission(Permission.PROJECT_CONFIG_LIST)
    public ApiResponse<Map<String, Object>> projectConfigListView(
            @RequestParam(required = false) @Parameter(description = "商场Id") Long mallId,
            @RequestParam(required = false) @Parameter(description = "名称") String name,
            @RequestParam(defaultValue = "1") @Parameter(description = "页码") int pageIndex,
            @RequestParam(defaultValue = "10") @Parameter(description = "页大小") int pageSize) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            List<ProjectConfig> list = projectConfigRepository.getList(mallId, name, pageIndex, pageSize);
            response.put("list", list);
            
            long count = projectConfigRepository.getCount(mallId, name);
            response.put("pager", getJumperForAjax(pageIndex, pageSize, (int)count, "ProjectConfigListView({0})"));
            
            if (list != null && !list.isEmpty()) {
                List<Long> pcIdList = list.stream().map(ProjectConfig::getId).collect(Collectors.toList());
                Query groupQuery = new Query(
                    Criteria.where("ProjectConfigId").in(pcIdList)
                        .and("Status").is(Status.Normal.getCode())
                );
                List<MallGroup> mallGroupList = mallGroupRepo.getMongoTemplate().find(groupQuery, MallGroup.class);
                response.put("MallGroupList", mallGroupList);
            }
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<Mall> malllist = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            Map<Long, Mall> mallDic = malllist.stream()
                .collect(Collectors.toMap(
                    Mall::getId,
                    m -> m,
                    (m1, m2) -> m1
                ));
            response.put("mallDic", mallDic);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团商场配置列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团商场配置编辑
     *
     * @param id Id
     * @return 编辑页面数据
     */
    @GetMapping("ProjectConfigEdit")
    @Operation(summary = "集团商场配置编辑")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> projectConfigEdit(
            @RequestParam @Parameter(description = "Id") Long id) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            ProjectConfig projectConfig = projectConfigRepository.findById(id);
            response.put("projectconfig", projectConfig);
            
            MallGroup mallGroup = null;
            if (projectConfig != null) {
                Query groupQuery = new Query(Criteria.where("ProjectConfigId").is(projectConfig.getId()));
                mallGroup = mallGroupRepo.getMongoTemplate().findOne(groupQuery, MallGroup.class);
            }
            response.put("mallgroup", mallGroup);
            
            Query mallQuery = new Query();
            Criteria mallCriteria = Criteria.where("Status").ne(Status.Deleted.getCode());
            if (mallGroup != null) {
                mallCriteria = mallCriteria.orOperator(
                    Criteria.where("GroupId").isNull(),
                    Criteria.where("GroupId").is(0L),
                    Criteria.where("GroupId").is(mallGroup.getId())
                );
            }
            mallQuery.addCriteria(mallCriteria);
            mallQuery.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "Id"
            ));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());
            
            if (mallGroup != null) {
                Query subGroupQuery = new Query(
                    Criteria.where("GroupId").is(mallGroup.getId())
                        .and("Status").ne(Status.Deleted.getCode())
                );
                subGroupQuery.with(org.springframework.data.domain.Sort.by(
                    org.springframework.data.domain.Sort.Direction.DESC, "Id"
                ));
                List<MallSubGroup> mallSubGrouplist = mallSubGroupRepo.getMongoTemplate().find(subGroupQuery, MallSubGroup.class);
                response.put("mallSubGroupList", mallSubGrouplist != null ? mallSubGrouplist : new ArrayList<>());
            } else {
                response.put("mallSubGroupList", new ArrayList<>());
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团商场配置编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("ProjectConfigEdit2")
    @Operation(summary = "集团商场配置编辑V2")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> projectConfigEdit2(
            @RequestParam @Parameter(description = "Id") Long id) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            ProjectConfig projectConfig = projectConfigRepository.findById(id);
            response.put("projectconfig", projectConfig);
            
            MallGroup mallGroup = null;
            if (projectConfig != null) {
                Query groupQuery = new Query(Criteria.where("ProjectConfigId").is(projectConfig.getId()));
                mallGroup = mallGroupRepo.getMongoTemplate().findOne(groupQuery, MallGroup.class);
            }
            response.put("mallgroup", mallGroup);
            
            Query mallQuery = new Query(Criteria.where("Status").ne(Status.Deleted.getCode()));
            mallQuery.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "Id"
            ));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团商场配置编辑V2失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    // ========== 集团项目业务池 ==========

    /**
     * 集团项目业务池编辑V2
     *
     * @param gId 集团Id
     * @return 编辑页面
     */
    @GetMapping("ProjectConfigEditV2")
    @Operation(summary = "集团项目业务池编辑V2")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<Map<String, Object>> projectConfigEditV2(
            @RequestParam(required = false) @Parameter(description = "集团Id") Long gId) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            if (gId != null) {
                MallGroup mallGroup = mallGroupRepo.findById(gId);
                response.put("mallGroup", mallGroup);
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团项目业务池编辑V2失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团业务池列表
     *
     * @param gId 集团Id
     * @return 列表页面
     */
    @GetMapping("GroupBusinessPoolList")
    @Operation(summary = "集团业务池列表")
    @CheckPermission(Permission.GROUP_BUSINESS_POOL_LIST)
    public ApiResponse<Map<String, Object>> groupBusinessPoolList(
            @RequestParam @Parameter(description = "集团Id") Long gId) {
        try {
            Map<String, Object> response = new HashMap<>();
            response.put("GroupID", gId);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团业务池列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团业务池列表视图
     *
     * @param gId       集团Id
     * @param pageIndex 页码
     * @param pageSize  页大小
     * @return 列表数据
     */
    @GetMapping("GroupBusinessPoolListView")
    @Operation(summary = "集团业务池列表视图")
    @CheckPermission(Permission.GROUP_BUSINESS_POOL_LIST)
    public ApiResponse<Map<String, Object>> groupBusinessPoolListView(
            @RequestParam @Parameter(description = "集团Id") Long gId,
            @RequestParam(defaultValue = "1") @Parameter(description = "页码") int pageIndex,
            @RequestParam(defaultValue = "10") @Parameter(description = "页大小") int pageSize) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            Query poolQuery = new Query(Criteria.where("GroupId").is(gId));
            poolQuery.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
            List<UserBusinessPool> list = userBusinessPoolRepo.getMongoTemplate().find(poolQuery, UserBusinessPool.class);
            response.put("list", list);
            
            long count = userBusinessPoolRepo.getMongoTemplate().count(
                new Query(Criteria.where("GroupId").is(gId)), UserBusinessPool.class
            );
            response.put("pager", getJumperForAjax(pageIndex, pageSize, (int)count, "GroupBusinessPoolListView({0})"));
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<Mall> malllist = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            Map<Long, Mall> mallDic = malllist.stream()
                .collect(Collectors.toMap(
                    Mall::getId,
                    m -> m,
                    (m1, m2) -> m1
                ));
            response.put("mallDic", mallDic);
            response.put("GroupID", gId);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团业务池列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团业务池编辑
     *
     * @param gId    集团Id
     * @param poolId 业务池Id
     * @return 编辑页面
     */
    @GetMapping("GroupBusinessPoolEdit")
    @Operation(summary = "集团业务池编辑")
    @CheckPermission(Permission.GROUP_BUSINESS_POOL_EDIT)
    public ApiResponse<Map<String, Object>> groupBusinessPoolEdit(
            @RequestParam @Parameter(description = "集团Id") Long gId,
            @RequestParam(required = false) @Parameter(description = "业务池Id") Long poolId) {
        try {
            Map<String, Object> response = new HashMap<>();

            // 获取集团信息
            MallGroup mallGroup = mallGroupRepo.findById(gId);
            response.put("mallGroup", mallGroup);

            // 获取商场列表
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            if (mallGroup != null) {
                mallQuery.addCriteria(Criteria.where("GroupId").in(null, 0L, mallGroup.getId()));
            }
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());

            // 获取业务池信息
            if (poolId != null) {
                UserBusinessPool businessPool = userBusinessPoolRepo.findById(poolId);
                response.put("businessPool", businessPool);
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团业务池编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    // ========== 集团项目管理 ==========

    /**
     * 集团项目列表
     *
     * @param gId 集团Id
     * @return 列表页面
     */
    @GetMapping("GroupProjectList")
    @Operation(summary = "集团项目列表")
    @CheckPermission(Permission.GROUP_PROJECT_LIST)
    public ApiResponse<Map<String, Object>> groupProjectList(
            @RequestParam @Parameter(description = "集团Id") Long gId) {
        try {
            Map<String, Object> response = new HashMap<>();
            response.put("GroupID", gId);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团项目列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 集团项目列表视图
     *
     * @param gId       集团Id
     * @param pageIndex 页码
     * @param pageSize  页大小
     * @return 列表数据
     */
    @GetMapping("GroupProjectListView")
    @Operation(summary = "集团项目列表视图")
    @CheckPermission(Permission.GROUP_PROJECT_LIST)
    public ApiResponse<Map<String, Object>> groupProjectListView(
            @RequestParam @Parameter(description = "集团Id") Long gId,
            @RequestParam(defaultValue = "1") @Parameter(description = "页码") int pageIndex,
            @RequestParam(defaultValue = "10") @Parameter(description = "页大小") int pageSize) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            Query mallQuery = new Query(Criteria.where("GroupId").is(gId));
            mallQuery.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            
            Query poolQuery = new Query(
                Criteria.where("GroupId").is(gId)
                    .and("Status").is(Status.Normal.getCode())
            );
            List<UserBusinessPool> userBusinessPoolList = userBusinessPoolRepo.getMongoTemplate().find(poolQuery, UserBusinessPool.class);
            
            List<GroupProjectResponse> groupProjectList = new ArrayList<>();
            for (Mall mall : mallList) {
                GroupProjectResponse project = new GroupProjectResponse();
                project.setId(mall.getId());
                project.setName(mall.getName());
                project.setPrivateCRMMallID(mall.getPrivateCRMMallID());
                project.setMainID(mall.getMainID());
                project.setMemberPoolName(getBusinessPoolName(userBusinessPoolList, mall.getId(), 1));
                project.setBonusPoolName(getBusinessPoolName(userBusinessPoolList, mall.getId(), 2));
                groupProjectList.add(project);
            }
            response.put("list", groupProjectList);
            
            long count = mallRepository.getMongoTemplate().count(
                new Query(Criteria.where("GroupId").is(gId)), Mall.class
            );
            response.put("pager", getJumperForAjax(pageIndex, pageSize, (int)count, "GroupProjectListView({0})"));
            response.put("GroupID", gId);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团项目列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }


    /**
     * 获取业务池名称
     */
    private String getBusinessPoolName(List<UserBusinessPool> userBusinessPoolList, Long projectId, int poolType) {
        if (userBusinessPoolList == null || userBusinessPoolList.isEmpty()) {
            return "";
        }
        
        switch (poolType) {
            case 1: // 会员池
                UserBusinessPool memberPool = userBusinessPoolList.stream()
                    .filter(x -> x.getIdList() != null && x.getIdList().contains(projectId))
                    .filter(x -> x.getBusinessType() == BusinessType.MemberPool.getValue() 
                        || x.getBusinessType() == BusinessType.MemberBonusPool.getValue())
                    .findFirst()
                    .orElse(null);
                return memberPool != null ? memberPool.getName() : "";
                
            case 2: // 积分池
                UserBusinessPool bonusPool = userBusinessPoolList.stream()
                    .filter(x -> x.getIdList() != null && x.getIdList().contains(projectId))
                    .filter(x -> x.getBusinessType() == BusinessType.BonusPool.getValue()
                        || x.getBusinessType() == BusinessType.MemberBonusPool.getValue())
                    .findFirst()
                    .orElse(null);
                return bonusPool != null ? bonusPool.getName() : "";
                
            default:
                return "";
        }
    }

    /**
     * 集团项目编辑
     *
     * @param gId       集团Id
     * @param projectId 项目Id
     * @return 编辑页面
     */
    @GetMapping("GroupProjectEdit")
    @Operation(summary = "集团项目编辑")
    @CheckPermission(Permission.GROUP_PROJECT_EDIT)
    public ApiResponse<Map<String, Object>> groupProjectEdit(
            @RequestParam @Parameter(description = "集团Id") Long gId,
            @RequestParam(required = false) @Parameter(description = "项目Id") Long projectId) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            MallGroup mallGroup = mallGroupRepo.findById(gId);
            response.put("mallGroup", mallGroup);
            
            Query poolQuery = new Query(
                Criteria.where("GroupId").is(gId)
                    .and("Status").is(Status.Normal.getCode())
            );
            List<UserBusinessPool> allBusinessPoolList = userBusinessPoolRepo.getMongoTemplate().find(poolQuery, UserBusinessPool.class);
            
            response.put("memberBonusPoolList",
                allBusinessPoolList.stream()
                    .filter(x -> x.getBusinessType() == BusinessType.MemberBonusPool.getValue())
                    .collect(Collectors.toList())
            );
            response.put("memberPoolList",
                allBusinessPoolList.stream()
                    .filter(x -> x.getBusinessType() == BusinessType.MemberPool.getValue())
                    .collect(Collectors.toList())
            );
            response.put("bonusPoolList",
                allBusinessPoolList.stream()
                    .filter(x -> x.getBusinessType() == BusinessType.BonusPool.getValue())
                    .collect(Collectors.toList())
            );
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            mallQuery.addCriteria(Criteria.where("GroupId").in(null, 0L, gId));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());
            
            if (projectId != null) {
                Mall project = mallRepository.findById(projectId);
                if (project != null) {
                    Map<String, Object> projectEdit = new HashMap<>();
                    projectEdit.put("ID", project.getId());
                    projectEdit.put("Name", project.getName());
                    projectEdit.put("PrivateCRMMallID", project.getPrivateCRMMallID());
                    projectEdit.put("MainID", project.getMainID());
                    projectEdit.put("MemberBonusPoolID", getBusinessPoolId(allBusinessPoolList, project.getId(), BusinessType.MemberBonusPool));
                    projectEdit.put("MemberPoolID", getBusinessPoolId(allBusinessPoolList, project.getId(), BusinessType.MemberPool));
                    projectEdit.put("BonusPoolID", getBusinessPoolId(allBusinessPoolList, project.getId(), BusinessType.BonusPool));
                    response.put("Project", projectEdit);
                }
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取集团项目编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取业务池Id
     */
    private Long getBusinessPoolId(List<UserBusinessPool> businessPoolList, Long projectId, BusinessType businessType) {
        if (businessPoolList == null || businessPoolList.isEmpty()) {
            return 0L;
        }
        
        UserBusinessPool businessPool = businessPoolList.stream()
            .filter(x -> x.getIdList() != null && x.getIdList().contains(projectId))
            .filter(x -> x.getBusinessType() == businessType.getValue())
            .findFirst()
            .orElse(null);
        
        return businessPool != null ? businessPool.getId() : 0L;
    }

    // ========== 更新接口 ==========

    /**
     * 更新项目配置商场分组
     *
     * @param request 请求参数
     * @return 更新结果
     */
    @PostMapping("UpdateProjectConfigMallGroup")
    @Operation(summary = "更新项目配置商场分组")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<OperationResponse> updateProjectConfigMallGroup(
            @RequestBody @Parameter(description = "请求参数") UpdateProjectConfigMallGroupRequest request) {
        try {
            if (request == null || request.getGroupName() == null || request.getGroupName().isEmpty()) {
                return ApiResponse.success(OperationResponse.fail("请输入集团名称"));
            }
            
            Long groupId = request.getGroupId();
            if (groupId == null || groupId == 0) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }
            
            // 获取集团
            MallGroup mallGroupObj = mallGroupRepo.findById(groupId);
            if (mallGroupObj == null || mallGroupObj.getStatus() == Status.Deleted.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }
            
            // 获取项目配置
            ProjectConfig projectConfig = projectConfigRepository.findById(mallGroupObj.getProjectConfigID());
            if (projectConfig == null || projectConfig.getStatus() == Status.Deleted.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }
            
            // 检查单项目集团限制
            if (projectConfig.getIdList() != null && projectConfig.getIdList().size() > 1 && request.getProjectType() == 1) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，该集团下包含多个项目，不能设置为单项目集团"));
            }
            
            // 更新项目配置
            projectConfig.setName(request.getGroupName());
            projectConfig.setUpdatorId(getCurrentUserId());
            projectConfig.setUpdator(getCurrentUserName());
            projectConfig.setUpdateTime(LocalDateTime.now());
            projectConfigRepository.save(projectConfig);
            
            // 更新集团
            mallGroupObj.setName(request.getGroupName());
            mallGroupObj.setDesc(request.getDesc());
            mallGroupObj.setPrivateCRMGroupID(request.getPrivateCRMGroupId());
            mallGroupObj.setProjectType(request.getProjectType());
            mallGroupObj.setUpdatorID(getCurrentUserId());
            mallGroupObj.setUpdator(getCurrentUserName());
            mallGroupObj.setUpdateTime(LocalDateTime.now());
            mallGroupRepo.save(mallGroupObj);
            
            // 更新子集团
            Query subGroupQuery = new Query(
                Criteria.where("GroupId").is(mallGroupObj.getId())
                    .and("Status").ne(Status.Deleted.getCode())
            );
            Update subGroupUpdate = new Update()
                .set("GroupName", request.getGroupName())
                .set("UpdatorId", getCurrentUserId())
                .set("Updator", getCurrentUserName())
                .set("UpdateTime", LocalDateTime.now());
            mallSubGroupRepo.getMongoTemplate().updateMulti(subGroupQuery, subGroupUpdate, MallSubGroup.class);
            
            // 更新商场
            Query mallQuery = new Query(
                Criteria.where("GroupId").is(mallGroupObj.getId())
                    .and("Status").ne(Status.Deleted.getCode())
            );
            Update mallUpdate = new Update()
                .set("GroupName", request.getGroupName())
                .set("UpdatorId", getCurrentUserId())
                .set("Updator", getCurrentUserName())
                .set("UpdateTime", LocalDateTime.now());
            mallRepository.getMongoTemplate().updateMulti(mallQuery, mallUpdate, Mall.class);
            
            return ApiResponse.success(OperationResponse.success("修改成功！"));
        } catch (Exception ex) {
            logger.error("更新项目配置商场分组失败", ex);
            return ApiResponse.success(OperationResponse.fail("更新失败: " + ex.getMessage()));
        }
    }

    /**
     * 插入或更新集团业务池
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("InsertUpdateGroupBusinessPool")
    @Operation(summary = "插入或更新集团业务池")
    @CheckPermission(Permission.GROUP_BUSINESS_POOL_EDIT)
    public ApiResponse<OperationResponse> insertUpdateGroupBusinessPool(
            @RequestBody @Parameter(description = "请求参数") InsertUpdateGroupBusinessPoolRequest request) {
        try {
            if (request == null || request.getName() == null || request.getName().isEmpty()) {
                return ApiResponse.success(OperationResponse.fail("请输入业务池名称"));
            }
            
            // 获取集团
            MallGroup mallGroupObj = mallGroupRepo.findById(request.getGroupId());
            if (mallGroupObj == null || mallGroupObj.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团不存在"));
            }
            
            // 获取项目配置
            ProjectConfig projectConfig = projectConfigRepository.findById(mallGroupObj.getProjectConfigID());
            if (projectConfig == null || projectConfig.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团项目关联不存在"));
            }
            
            // TODO: 业务池类型校验逻辑（根据CRM类型）
            
            String resultMsg;
            Long mallSubGroupId = 0L;
            String mallSubGroupName = "";
            
            if (request.getBusinessPoolId() != null && request.getBusinessPoolId() > 0) {
                // 更新业务池
                UserBusinessPool businessPool = userBusinessPoolRepo.findById(request.getBusinessPoolId());
                if (businessPool == null || businessPool.getStatus() != Status.Normal.getCode()) {
                    return ApiResponse.success(OperationResponse.fail("参数错误，业务池不存在"));
                }
                
                businessPool.setName(request.getName());
                businessPool.setBusinessType(request.getBusinessType());
                businessPool.setPrivateCRMBusinessPoolId(request.getPrivateCrmBusinessPoolId());
                businessPool.setIdList(request.getIdList());
                businessPool.setUpdatorID(getCurrentUserId());
                businessPool.setUpdator(getCurrentUserName());
                businessPool.setUpdateTime(LocalDateTime.now());
                userBusinessPoolRepo.save(businessPool);
                
                // 更新子集团
                Query subGroupQuery = new Query(Criteria.where("BusinessPoolId").is(businessPool.getId()));
                MallSubGroup mallSubGroup = mallSubGroupRepo.getMongoTemplate().findOne(subGroupQuery, MallSubGroup.class);
                if (mallSubGroup != null) {
                    mallSubGroupId = mallSubGroup.getId();
                    mallSubGroupName = businessPool.getName();
                    mallSubGroup.setName(businessPool.getName());
                    mallSubGroup.setUpdatorID(getCurrentUserId());
                    mallSubGroup.setUpdator(getCurrentUserName());
                    mallSubGroup.setUpdateTime(LocalDateTime.now());
                    mallSubGroupRepo.save(mallSubGroup);
                }
                
                resultMsg = "修改成功！";
            } else {
                // 新增业务池
                UserBusinessPool businessPool = new UserBusinessPool();
                businessPool.setName(request.getName());
                businessPool.setGroupID(request.getGroupId());
                businessPool.setBusinessType(request.getBusinessType());
                businessPool.setPrivateCRMBusinessPoolId(request.getPrivateCrmBusinessPoolId());
                businessPool.setIdList(request.getIdList());
                businessPool.setStatus(Status.Normal.getCode());
                businessPool.setCreatorID(getCurrentUserId());
                businessPool.setCreator(getCurrentUserName());
                businessPool.setCreateTime(LocalDateTime.now());
                userBusinessPoolRepo.insert(businessPool);
                
                // 创建子集团（如果是会员池或会员积分池）
                if (businessPool.getBusinessType() == BusinessType.MemberPool.getValue() 
                        || businessPool.getBusinessType() == BusinessType.MemberBonusPool.getValue()) {
                    MallSubGroup mallSubGroup = new MallSubGroup();
                    mallSubGroup.setGroupID(mallGroupObj.getId());
                    mallSubGroup.setGroupName(mallGroupObj.getName());
                    mallSubGroup.setName(businessPool.getName());
                    mallSubGroup.setProjectConfigID(projectConfig.getId());
                    mallSubGroup.setBusinessPoolID(businessPool.getId());
                    mallSubGroup.setCreatorID(getCurrentUserId());
                    mallSubGroup.setCreator(getCurrentUserName());
                    mallSubGroupRepo.insert(mallSubGroup);
                    
                    mallSubGroupId = mallSubGroup.getId();
                    mallSubGroupName = mallSubGroup.getName();
                }
                
                resultMsg = "添加成功！";
            }
            
            // 更新商场的集团信息
            if (request.getIdList() != null && !request.getIdList().isEmpty()) {
                Query mallQuery = new Query(
                    Criteria.where("Id").in(request.getIdList())
                        .and("Status").is(Status.Normal.getCode())
                );
                Update mallUpdate = new Update()
                    .set("GroupId", request.getGroupId())
                    .set("SubGroupId", mallSubGroupId)
                    .set("SubGroupName", mallSubGroupName)
                    .set("UpdatorId", getCurrentUserId())
                    .set("Updator", getCurrentUserName())
                    .set("UpdateTime", LocalDateTime.now());
                mallRepository.getMongoTemplate().updateMulti(mallQuery, mallUpdate, Mall.class);
                
                // 更新项目配置的IdList
                List<Long> newIdList = exceptList(projectConfig.getIdList(), request.getIdList());
                if (!newIdList.isEmpty()) {
                    projectConfig.getIdList().addAll(newIdList);
                    projectConfig.setUpdatorId(getCurrentUserId());
                    projectConfig.setUpdator(getCurrentUserName());
                    projectConfig.setUpdateTime(LocalDateTime.now());
                    projectConfigRepository.save(projectConfig);
                }
            }
            
            return ApiResponse.success(OperationResponse.success(resultMsg));
        } catch (Exception ex) {
            logger.error("插入或更新集团业务池失败", ex);
            return ApiResponse.success(OperationResponse.fail("操作失败: " + ex.getMessage()));
        }
    }

    /**
     * 差集列表
     */
    private List<Long> exceptList(List<Long> list1, List<Long> list2) {
        List<Long> result = new ArrayList<>();
        if (list2 == null || list2.isEmpty()) {
            return result;
        }
        if (list1 == null) {
            return new ArrayList<>(list2);
        }
        for (Long Id : list2) {
            if (!list1.contains(Id)) {
                result.add(Id);
            }
        }
        return result;
    }

    /**
     * 插入或更新集团项目
     */
    @PostMapping("InsertUpdateGroupProject")
    @Operation(summary = "插入或更新集团项目")
    @CheckPermission(Permission.GROUP_PROJECT_EDIT)
    public ApiResponse<OperationResponse> insertUpdateGroupProject(
            @RequestBody GroupProjectRequest request) {
        try {
            if (request == null) {
                return ApiResponse.success(OperationResponse.fail("参数错误"));
            }

            // 获取集团和项目配置
            MallGroup mallGroupObj = mallGroupRepo.findById(request.getGroupId());
            if (mallGroupObj == null || mallGroupObj.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团不存在"));
            }

            ProjectConfig projectConfig = projectConfigRepository.findById(mallGroupObj.getProjectConfigID());
            if (projectConfig == null || projectConfig.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团项目关联不存在"));
            }

            // 单项目集团校验
            if (mallGroupObj.getProjectType() == 1) {
                long otherCount = projectConfig.getIdList().stream()
                        .filter(Id -> !Id.equals(request.getProjectId()))
                        .count();
                if (otherCount > 0) {
                    return ApiResponse.success(OperationResponse.fail(
                            String.format("参数错误，集团【%s】为单项目集团，只能添加一个项目", mallGroupObj.getName())));
                }
            }

            // 获取项目
            Mall project = mallRepository.findById(request.getProjectId());
            if (project == null || project.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，请选择项目"));
            }

            // 获取所有业务池
            Query poolQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<UserBusinessPool> allUserBusinessPool = userBusinessPoolRepo.getMongoTemplate().find(poolQuery, UserBusinessPool.class);

            // 获取业务池
            Long mallSubGroupId = 0L;
            String mallSubGroupName = "";
            UserBusinessPool memberPool = null;
            UserBusinessPool memberBonusPool = null;

            if (request.getMemberPoolId() != null && request.getMemberPoolId() > 0) {
                memberPool = allUserBusinessPool.stream()
                        .filter(x -> x.getId().equals(request.getMemberPoolId()) && x.getBusinessType() == BusinessType.MemberPool.getValue())
                        .findFirst().orElse(null);
                if (memberPool != null) {
                    Query subQuery = new Query(Criteria.where("BusinessPoolId").is(memberPool.getId()));
                    MallSubGroup subGroup = mallSubGroupRepo.getMongoTemplate().findOne(subQuery, MallSubGroup.class);
                    if (subGroup != null) {
                        mallSubGroupId = subGroup.getId();
                        mallSubGroupName = subGroup.getName();
                    }
                }
            }

            if (request.getMemberBonusPoolId() != null && request.getMemberBonusPoolId() > 0) {
                memberBonusPool = allUserBusinessPool.stream()
                        .filter(x -> x.getId().equals(request.getMemberBonusPoolId()) && x.getBusinessType() == BusinessType.MemberBonusPool.getValue())
                        .findFirst().orElse(null);
                if (memberBonusPool != null) {
                    Query subQuery = new Query(Criteria.where("BusinessPoolId").is(memberBonusPool.getId()));
                    MallSubGroup subGroup = mallSubGroupRepo.getMongoTemplate().findOne(subQuery, MallSubGroup.class);
                    if (subGroup != null) {
                        mallSubGroupId = subGroup.getId();
                        mallSubGroupName = subGroup.getName();
                    }
                }
            }

            // 主数据Id重复校验
            if (request.getMainId() != null && !request.getMainId().isEmpty()) {
                Query mainQuery = new Query(Criteria.where("Id").ne(request.getProjectId())
                        .and("GroupId").is(request.getGroupId())
                        .and("MainId").is(request.getMainId())
                        .and("Status").is(Status.Normal.getCode()));
                Mall existingMall = mallRepository.getMongoTemplate().findOne(mainQuery, Mall.class);
                if (existingMall != null) {
                    return ApiResponse.success(OperationResponse.fail("参数错误，该集团下已存在主数据系统项目Id"));
                }
            }

            // CRM类型校验
            if (mallGroupObj.getCrmType() != CRMType.PrivateGroupCRM3.getValue()) {
                if (request.getMemberPoolId() != null && request.getMemberPoolId() > 0
                        || request.getBonusPoolId() != null && request.getBonusPoolId() > 0) {
                    return ApiResponse.success(OperationResponse.fail("参数错误，该集团CRM类型下的项目只能选择会员积分池"));
                }
            } else if (request.getMemberBonusPoolId() != null && request.getMemberBonusPoolId() > 0) {
                if ((request.getMemberPoolId() != null && request.getMemberPoolId() > 0)
                        || (request.getBonusPoolId() != null && request.getBonusPoolId() > 0)) {
                    return ApiResponse.success(OperationResponse.fail("参数错误，该集团CRM类型下的项目只能选择会员积分池或会员池、积分池"));
                }
            }

            // 更新项目
            project.setGroupID(request.getGroupId());
            project.setSubGroupID(mallSubGroupId);
            project.setSubGroupName(mallSubGroupName);
            project.setPrivateCRMMallID(request.getPrivateCRMMallId());
            project.setMainID(request.getMainId());
            project.setUpdatorID(getCurrentUserId());
            project.setUpdator(getCurrentUserName());
            project.setUpdateTime(LocalDateTime.now());
            mallRepository.save(project);

            // 更新项目配置IdList
            if (!projectConfig.getIdList().contains(request.getProjectId())) {
                projectConfig.getIdList().add(request.getProjectId());
                projectConfig.setUpdatorId(getCurrentUserId());
                projectConfig.setUpdator(getCurrentUserName());
                projectConfig.setUpdateTime(LocalDateTime.now());
                projectConfigRepository.save(projectConfig);
            }

            // 更新业务池关联
            List<UserBusinessPool> updateList = getUpdateBusinessPoolList(allUserBusinessPool, request);
            for (UserBusinessPool item : updateList) {
                userBusinessPoolRepo.save(item);
            }

            return ApiResponse.success(OperationResponse.success("保存成功!"));
        } catch (Exception ex) {
            logger.error("插入或更新集团项目失败", ex);
            return ApiResponse.success(OperationResponse.fail("操作失败: " + ex.getMessage()));
        }
    }

    /**
     * 获取需要更新的业务池列表
     */
    private List<UserBusinessPool> getUpdateBusinessPoolList(List<UserBusinessPool> allUserBusinessPool, GroupProjectRequest req) {
        List<UserBusinessPool> updateList = new ArrayList<>();
        Long projectId = req.getProjectId();

        updateBusinesses(allUserBusinessPool, updateList, projectId, req.getMemberBonusPoolId(), BusinessType.MemberBonusPool);
        updateBusinesses(allUserBusinessPool, updateList, projectId, req.getMemberPoolId(), BusinessType.MemberPool);
        updateBusinesses(allUserBusinessPool, updateList, projectId, req.getBonusPoolId(), BusinessType.BonusPool);

        return updateList;
    }

    private void updateBusinesses(List<UserBusinessPool> allUserBusinessPool, List<UserBusinessPool> updateList,
                                    Long projectId, Long poolId, BusinessType businessType) {
        UserBusinessPool oldPool = allUserBusinessPool.stream()
                .filter(x -> x.getIdList() != null && x.getIdList().contains(projectId) && x.getBusinessType() == businessType.getValue())
                .findFirst().orElse(null);

        if (oldPool == null || !oldPool.getId().equals(poolId)) {
            UserBusinessPool newPool = allUserBusinessPool.stream()
                    .filter(x -> x.getId().equals(poolId) && x.getBusinessType() == businessType.getValue())
                    .findFirst().orElse(null);
            if (newPool != null) {
                newPool.getIdList().add(projectId);
                updateList.add(newPool);
            }
            if (oldPool != null) {
                oldPool.getIdList().remove(projectId);
                updateList.add(oldPool);
            }
        }
    }

    /**
     * 移除集团项目
     */
    @PostMapping("RemoveGroupProject")
    @Operation(summary = "移除集团项目")
    @CheckPermission(Permission.GROUP_PROJECT_EDIT)
    public ApiResponse<OperationResponse> removeGroupProject(
            @RequestParam Long groupId,
            @RequestParam Long projectId) {
        try {
            // 校验参数
            MallGroup mallGroupObj = mallGroupRepo.findById(groupId);
            if (mallGroupObj == null || mallGroupObj.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团不存在"));
            }

            ProjectConfig projectConfig = projectConfigRepository.findById(mallGroupObj.getProjectConfigID());
            if (projectConfig == null || projectConfig.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，集团项目关联不存在"));
            }

            Mall project = mallRepository.findById(projectId);
            if (project == null || project.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数错误，请选择项目"));
            }

            // 移除业务池中的项目
            Query poolQuery = new Query(Criteria.where("GroupId").is(groupId)
                    .and("IdList").in(projectId)
                    .and("Status").is(Status.Normal.getCode()));
            List<UserBusinessPool> businessPoolList = userBusinessPoolRepo.getMongoTemplate().find(poolQuery, UserBusinessPool.class);
            for (UserBusinessPool item : businessPoolList) {
                item.getIdList().remove(projectId);
                item.setUpdatorID(getCurrentUserId());
                item.setUpdator(getCurrentUserName());
                item.setUpdateTime(LocalDateTime.now());
                userBusinessPoolRepo.save(item);
            }

            // 移除项目配置中的项目
            projectConfig.getIdList().remove(projectId);
            projectConfig.setUpdatorId(getCurrentUserId());
            projectConfig.setUpdator(getCurrentUserName());
            projectConfig.setUpdateTime(LocalDateTime.now());
            projectConfigRepository.save(projectConfig);

            // 移除项目中的集团Id
            project.setGroupID(0L);
            project.setSubGroupID(0L);
            project.setGroupName("");
            project.setSubGroupName("");
            project.setUpdatorID(getCurrentUserId());
            project.setUpdator(getCurrentUserName());
            project.setUpdateTime(LocalDateTime.now());
            mallRepository.save(project);

            return ApiResponse.success(OperationResponse.success("移除成功！"));
        } catch (Exception ex) {
            logger.error("移除集团项目失败", ex);
            return ApiResponse.success(OperationResponse.fail("操作失败: " + ex.getMessage()));
        }
    }

    /**
     * 插入或更新子集团
     */
    @PostMapping("InsertUpdateMallSubGroup")
    @Operation(summary = "插入或更新子集团")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<OperationResponse> insertUpdateMallSubGroup(
            @RequestBody InsertUpdateMallSubGroupRequest request) {
        try {
            if (request == null || request.getName() == null || request.getName().isEmpty()) {
                return ApiResponse.success(OperationResponse.fail("请输入子集团名称"));
            }

            if (request.getId() != null && request.getId() != 0) {
                // 更新
                MallSubGroup mallSubGroupObj = mallSubGroupRepo.findById(request.getId());
                if (mallSubGroupObj == null || mallSubGroupObj.getStatus() == Status.Deleted.getCode()) {
                    return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
                }

                ProjectConfig projectConfig = projectConfigRepository.findById(mallSubGroupObj.getProjectConfigID());
                if (projectConfig == null || projectConfig.getStatus() == Status.Deleted.getCode()) {
                    return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
                }

                // 检查商场是否已在其他子集团
                if (request.getMallIdList() != null && !request.getMallIdList().isEmpty()) {
                    Query checkQuery = new Query(Criteria.where("Id").in(request.getMallIdList())
                            .and("SubGroupId").ne(request.getId())
                            .and("SubGroupId").ne(0L)
                            .and("SubGroupId").ne(null));
                    List<Mall> existingMalls = mallRepository.getMongoTemplate().find(checkQuery, Mall.class);
                    if (existingMalls != null && !existingMalls.isEmpty()) {
                        String mallNames = existingMalls.stream().map(Mall::getName).collect(Collectors.joining(","));
                        return ApiResponse.success(OperationResponse.fail(
                                String.format("商场\"%s\" 已存在其他的子集团中", mallNames)));
                    }
                }

                mallSubGroupObj.setName(request.getName());
                mallSubGroupObj.setUpdateTime(LocalDateTime.now());
                mallSubGroupObj.setUpdator(getCurrentUserName());
                mallSubGroupObj.setUpdatorID(getCurrentUserId());
                mallSubGroupRepo.save(mallSubGroupObj);

                // 更新商场关联
                if (request.getMallIdList() != null) {
                    // 清除原有关联
                    Query clearQuery = new Query(Criteria.where("SubGroupId").is(mallSubGroupObj.getId()));
                    Update clearUpdate = new Update()
                            .set("SubGroupId", 0L)
                            .set("SubGroupName", "")
                            .set("UpdatorId", getCurrentUserId())
                            .set("Updator", getCurrentUserName())
                            .set("UpdateTime", LocalDateTime.now());
                    mallRepository.getMongoTemplate().updateMulti(clearQuery, clearUpdate, Mall.class);

                    // 设置新关联
                    if (!request.getMallIdList().isEmpty()) {
                        Query setQuery = new Query(Criteria.where("Id").in(request.getMallIdList()));
                        Update setUpdate = new Update()
                                .set("SubGroupId", mallSubGroupObj.getId())
                                .set("SubGroupName", mallSubGroupObj.getName())
                                .set("UpdatorId", getCurrentUserId())
                                .set("Updator", getCurrentUserName())
                                .set("UpdateTime", LocalDateTime.now());
                        mallRepository.getMongoTemplate().updateMulti(setQuery, setUpdate, Mall.class);
                    }
                }

                return ApiResponse.success(OperationResponse.success("修改成功！"));
            } else {
                // 新增
                ProjectConfig projectConfig = projectConfigRepository.findById(request.getProjectConfigId());
                if (projectConfig == null || projectConfig.getStatus() == Status.Deleted.getCode()) {
                    return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
                }

                // 检查商场是否已在其他子集团
                if (request.getMallIdList() != null && !request.getMallIdList().isEmpty()) {
                    Query checkQuery = new Query(Criteria.where("Id").in(request.getMallIdList())
                            .and("SubGroupId").ne(0L)
                            .and("SubGroupId").ne(null));
                    List<Mall> existingMalls = mallRepository.getMongoTemplate().find(checkQuery, Mall.class);
                    if (existingMalls != null && !existingMalls.isEmpty()) {
                        String mallNames = existingMalls.stream().map(Mall::getName).collect(Collectors.joining(","));
                        return ApiResponse.success(OperationResponse.fail(
                                String.format("商场\"%s\" 已存在其他的子集团中", mallNames)));
                    }
                }

                MallGroup objmallGroup = mallGroupRepo.findById(projectConfig.getId());
                if (objmallGroup == null) {
                    return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
                }

                LocalDateTime dt = LocalDateTime.now();
                MallSubGroup mallSubGroupObj = new MallSubGroup();
                mallSubGroupObj.setName(request.getName());
                mallSubGroupObj.setUpdateTime(dt);
                mallSubGroupObj.setUpdator(getCurrentUserName());
                mallSubGroupObj.setUpdatorID(getCurrentUserId());
                mallSubGroupObj.setCreatorID(getCurrentUserId());
                mallSubGroupObj.setCreator(getCurrentUserName());
                mallSubGroupObj.setCreateTime(dt);
                mallSubGroupObj.setStatus(Status.Normal.getCode());
                mallSubGroupObj.setGroupID(objmallGroup.getId());
                mallSubGroupObj.setGroupName(objmallGroup.getName());
                mallSubGroupObj.setProjectConfigID(projectConfig.getId());
                mallSubGroupRepo.insert(mallSubGroupObj);

                // 关联商场
                if (request.getMallIdList() != null && !request.getMallIdList().isEmpty()) {
                    Query setQuery = new Query(Criteria.where("Id").in(request.getMallIdList()));
                    Update setUpdate = new Update()
                            .set("SubGroupId", mallSubGroupObj.getId())
                            .set("SubGroupName", mallSubGroupObj.getName())
                            .set("UpdatorId", getCurrentUserId())
                            .set("Updator", getCurrentUserName())
                            .set("UpdateTime", LocalDateTime.now());
                    mallRepository.getMongoTemplate().updateMulti(setQuery, setUpdate, Mall.class);
                }

                return ApiResponse.success(OperationResponse.success("添加成功！"));
            }
        } catch (Exception ex) {
            logger.error("插入或更新子集团失败", ex);
            return ApiResponse.success(OperationResponse.fail("操作失败: " + ex.getMessage()));
        }
    }

    /**
     * 删除子集团
     */
    @PostMapping("SubGroupDelete")
    @Operation(summary = "删除子集团")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<OperationResponse> subGroupDelete(
            @RequestParam Long subGroupId,
            @RequestParam Long projectConfigId) {
        try {
            if (subGroupId == null || subGroupId == 0 || projectConfigId == null || projectConfigId == 0) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }

            MallSubGroup mallSubGroup = mallSubGroupRepo.findById(subGroupId);
            if (mallSubGroup == null || mallSubGroup.getStatus() == Status.Deleted.getCode()) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }

            if (!mallSubGroup.getProjectConfigID().equals(projectConfigId)) {
                return ApiResponse.success(OperationResponse.fail("参数输入错误，请重新输入"));
            }

            // 逻辑删除
            mallSubGroup.setStatus(Status.Deleted.getCode());
            mallSubGroup.setUpdator(getCurrentUserName());
            mallSubGroup.setUpdatorID(getCurrentUserId());
            mallSubGroup.setUpdateTime(LocalDateTime.now());
            mallSubGroupRepo.save(mallSubGroup);

            // 清除商场关联
            Query mallQuery = new Query(Criteria.where("SubGroupId").is(subGroupId));
            Update mallUpdate = new Update()
                    .set("SubGroupId", 0L)
                    .set("SubGroupName", "")
                    .set("UpdatorId", getCurrentUserId())
                    .set("Updator", getCurrentUserName())
                    .set("UpdateTime", LocalDateTime.now());
            mallRepository.getMongoTemplate().updateMulti(mallQuery, mallUpdate, Mall.class);

            return ApiResponse.success(OperationResponse.success("删除成功！"));
        } catch (Exception ex) {
            logger.error("删除子集团失败", ex);
            return ApiResponse.success(OperationResponse.fail("操作失败: " + ex.getMessage()));
        }
    }

    /**
     * 保存项目配置
     */
    @PostMapping("DoSaveProjectConfig")
    @Operation(summary = "保存项目配置")
    @CheckPermission(Permission.PROJECT_CONFIG_EDIT)
    public ApiResponse<Boolean> doSaveProjectConfig(
            @RequestParam String data) {
        try {
            // 解析JSON数据
            ProjectConfig mcc = JsonUtil.string2Obj(data, ProjectConfig.class);
            if (mcc == null) {
                return ApiResponse.fail("参数错误");
            }

            // 去重校验
            if (mcc.getIdList() != null && !mcc.getIdList().isEmpty()) {
                List<Long> dlist = mcc.getIdList().stream().distinct().collect(Collectors.toList());
                if (dlist.size() != mcc.getIdList().size()) {
                    return ApiResponse.fail("商场配置重复！");
                }
            }

            if (mcc.getId() != null && mcc.getId() > 0) {
                // 更新
                return updateProjectConfig(mcc);
            } else {
                // 新增
                return insertProjectConfig(mcc);
            }
        } catch (Exception ex) {
            logger.error("保存项目配置失败", ex);
            return ApiResponse.fail("保存失败: " + ex.getMessage());
        }
    }

    private ApiResponse<Boolean> updateProjectConfig(ProjectConfig mcc) {
        try {
            // 检查商场是否已在其他配置中
            if (mcc.getIdList() != null) {
                for (Long mId : mcc.getIdList()) {
                    List<ProjectConfig> pcList = projectConfigRepository.getList(mId, (String) null, 1, 100);
                    if (pcList != null && !pcList.isEmpty()) {
                        List<ProjectConfig> tempList = pcList.stream()
                                .filter(x -> !x.getId().equals(mcc.getId()))
                                .collect(Collectors.toList());
                        if (!tempList.isEmpty()) {
                            Mall mall = mallRepository.findById(mId);
                            return ApiResponse.fail(String.format("商场\"%s\"已在其它集团商场中配置！",
                                    mall != null ? mall.getName() : mId));
                        }
                    }
                }
            }

            ProjectConfig omcc = projectConfigRepository.findById(mcc.getId());
            if (omcc == null) {
                return ApiResponse.fail("配置不存在");
            }

            // 设置集团商场标记
            List<Long> dlist = mcc.getIdList() != null ? mcc.getIdList() : new ArrayList<>();
            if (dlist.size() > 1) {
                // 集团商场
                Query configQuery = new Query(Criteria.where("Id").in(dlist));
                Update configUpdate = new Update().set("IsGroup", true);
                mallConfigRepo.getMongoTemplate().updateMulti(configQuery, configUpdate, MallConfig.class);

                Update cardUpdate = new Update().set("IsWXCreatUser", false);
                mallCardSettingRepo.getMongoTemplate().updateMulti(configQuery, cardUpdate, MallCardSetting.class);

                // 处理移除的商场
                if (omcc.getIdList() != null) {
                    List<Long> unrepeatList = omcc.getIdList().stream()
                            .filter(x -> !dlist.contains(x))
                            .collect(Collectors.toList());
                    if (!unrepeatList.isEmpty()) {
                        Query unQuery = new Query(Criteria.where("Id").in(unrepeatList));
                        Update unUpdate = new Update().set("IsGroup", false);
                        mallConfigRepo.getMongoTemplate().updateMulti(unQuery, unUpdate, MallConfig.class);
                    }
                }
            }

            // 更新配置
            omcc.setName(mcc.getName());
            omcc.setIdList(dlist);
            omcc.setUpdatorId(getCurrentUserId());
            omcc.setUpdator(getCurrentUserName());
            omcc.setUpdateTime(LocalDateTime.now());
            projectConfigRepository.save(omcc);

            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("更新项目配置失败", ex);
            return ApiResponse.fail("更新失败: " + ex.getMessage());
        }
    }

    private ApiResponse<Boolean> insertProjectConfig(ProjectConfig mcc) {
        try {
            // 检查商场是否已在其他配置中
            if (mcc.getIdList() != null) {
                for (Long mId : mcc.getIdList()) {
                    List<ProjectConfig> pcList = projectConfigRepository.getList(mId, (String) null, 1, 100);
                    if (pcList != null && !pcList.isEmpty()) {
                        Mall mall = mallRepository.findById(mId);
                        return ApiResponse.fail(String.format("商场\"%s\"已在其它集团商场中配置！",
                                mall != null ? mall.getName() : mId));
                    }
                }
            }

            // 新增配置
            mcc.setStatus(Status.Normal.getCode());
            mcc.setCreatorId(getCurrentUserId());
            mcc.setCreator(getCurrentUserName());
            mcc.setCreateTime(LocalDateTime.now());
            mcc.setUpdatorId(getCurrentUserId());
            mcc.setUpdator(getCurrentUserName());
            mcc.setUpdateTime(LocalDateTime.now());
            projectConfigRepository.insert(mcc);

            // 设置集团商场标记
            List<Long> dlist = mcc.getIdList() != null ? mcc.getIdList() : new ArrayList<>();
            if (dlist.size() > 1) {
                Query configQuery = new Query(Criteria.where("Id").in(dlist));
                Update configUpdate = new Update().set("IsGroup", true);
                mallConfigRepo.getMongoTemplate().updateMulti(configQuery, configUpdate, MallConfig.class);

                Update cardUpdate = new Update().set("IsWXCreatUser", false);
                mallCardSettingRepo.getMongoTemplate().updateMulti(configQuery, cardUpdate, MallCardSetting.class);
            }

            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("新增项目配置失败", ex);
            return ApiResponse.fail("新增失败: " + ex.getMessage());
        }
    }

    // APP配置相关方法简化实现
    @GetMapping("AppInfoList")
    @Operation(summary = "APP配置列表")
    public ApiResponse<AppInfoListResponse> appInfoList() {
        AppInfoListResponse response = new AppInfoListResponse();
        response.setDataSourceDict(new ArrayList<>());
        return ApiResponse.success(response);
    }

    @GetMapping("AppInfoListView")
    @Operation(summary = "APP配置列表视图")
    public ApiResponse<Map<String, Object>> appInfoListView(
            @RequestParam(required = false) Long Id,
            @RequestParam(required = false) Long projectAppId,
            @RequestParam(defaultValue = "1") int pageIndex,
            @RequestParam(defaultValue = "10") int pageSize) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            List<AppInfo> list = appInfoRepo.getList(Id, projectAppId, pageIndex, pageSize);
            response.put("list", list);
            
            long count = appInfoRepo.getCount(Id, projectAppId);
            response.put("pager", getJumperForAjax(pageIndex, pageSize, (int)count, "AppInfoListView({0})"));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP配置列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("AppInfoEdit")
    @Operation(summary = "APP配置编辑")
    public ApiResponse<Map<String, Object>> appInfoEdit(
            @RequestParam(required = false) Long id) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            if (id != null) {
                ProjectApp projectApp = projectAppRepo.findById(id);
                response.put("projectapp", projectApp);
            }
            
            List<ProjectConfig> projectconfiglist = projectConfigRepository.getList((Long) null, (String) null, 1, 1000);
            response.put("projectconfiglist", projectconfiglist);
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            mallQuery.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "Id"
            ));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP配置编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @PostMapping("DoSaveAppInfo")
    @Operation(summary = "保存APP配置")
    public ApiResponse<OperationResponse> doSaveAppInfo(
            @RequestParam String data,
            @RequestParam(required = false) String certificatelist,
            @RequestParam(required = false) String certificate1,
            @RequestParam(required = false) String certificate2,
            @RequestParam(required = false) String certificate3,
            @RequestParam(required = false) String certificate4) {
        return ApiResponse.success(OperationResponse.success(""));
    }

    @PostMapping("ChangeDeleteStatus_AI")
    @Operation(summary = "删除APP配置")
    public ApiResponse<Boolean> changeDeleteStatusAI(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeEnabledStatus_AI")
    @Operation(summary = "启用APP配置")
    public ApiResponse<Boolean> changeEnabledStatusAI(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeDisabledStatus_AI")
    @Operation(summary = "禁用APP配置")
    public ApiResponse<Boolean> changeDisabledStatusAI(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @GetMapping("ProjectAppList")
    @Operation(summary = "APP信息配置关联列表")
    public ApiResponse<Map<String, Object>> projectAppList() {
        try {
            Map<String, Object> response = new HashMap<>();
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            mallQuery.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "Id"
            ));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP信息配置关联列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("ProjectAppListView")
    @Operation(summary = "APP信息配置关联列表视图")
    public ApiResponse<Map<String, Object>> projectAppListView(
            @RequestParam(required = false) Long mallId,
            @RequestParam(required = false) String name,
            @RequestParam(defaultValue = "1") int pageIndex,
            @RequestParam(defaultValue = "10") int pageSize) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            List<ProjectApp> list = projectAppRepo.getList(mallId, name, pageIndex, pageSize);
            response.put("list", list);
            
            long count = projectAppRepo.getCount(mallId, name);
            response.put("pager", getJumperForAjax(pageIndex, pageSize, (int)count, "ProjectAppListView({0})"));
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<Mall> malllist = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            Map<Long, Mall> mallDic = malllist.stream()
                .collect(Collectors.toMap(
                    Mall::getId,
                    m -> m,
                    (m1, m2) -> m1
                ));
            response.put("mallDic", mallDic);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP信息配置关联列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("ProjectAppEdit")
    @Operation(summary = "APP信息配置关联编辑")
    public ApiResponse<Map<String, Object>> projectAppEdit(
            @RequestParam(required = false) Long id) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            if (id != null) {
                ProjectApp projectApp = projectAppRepo.findById(id);
                response.put("projectapp", projectApp);
            }
            
            List<ProjectConfig> projectconfiglist = projectConfigRepository.getList((Long) null, (String) null, 1, 1000);
            response.put("projectconfiglist", projectconfiglist);
            
            Query mallQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            mallQuery.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.ASC, "Id"
            ));
            List<Mall> mallList = mallRepository.getMongoTemplate().find(mallQuery, Mall.class);
            response.put("mallList", mallList != null ? mallList : new ArrayList<>());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP信息配置关联编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @PostMapping("DoSaveProjectApp")
    @Operation(summary = "保存APP信息配置关联")
    public ApiResponse<OperationResponse> doSaveProjectApp(@RequestParam String data) {
        return ApiResponse.success(OperationResponse.success(""));
    }

    @PostMapping("ChangeDeleteStatus_PA")
    @Operation(summary = "删除APP信息配置关联")
    public ApiResponse<Boolean> changeDeleteStatusPA(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeEnabledStatus_PA")
    @Operation(summary = "启用APP信息配置关联")
    public ApiResponse<Boolean> changeEnabledStatusPA(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeDisabledStatus_PA")
    @Operation(summary = "禁用APP信息配置关联")
    public ApiResponse<Boolean> changeDisabledStatusPA(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @GetMapping("AppVersionList")
    @Operation(summary = "APP版本配置列表")
    public ApiResponse<Map<String, Object>> appVersionList() {
        try {
            Map<String, Object> response = new HashMap<>();
            
            Map<String, String> dataSourceDict = new HashMap<>();
            dataSourceDict.put("1", "iOS");
            dataSourceDict.put("2", "Android");
            response.put("DataSourceDict", dataSourceDict);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP版本配置列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("AppVersionListView")
    @Operation(summary = "APP版本配置列表视图")
    public ApiResponse<AppVersionListViewResponse> appVersionListView(
            @RequestParam(required = false) Integer appDataSource,
            @RequestParam(defaultValue = "1") int pageIndex,
            @RequestParam(defaultValue = "10") int pageSize) {
        AppVersionListViewResponse response = new AppVersionListViewResponse();
        response.setList(new ArrayList<>());
        return ApiResponse.success(response);
    }

    @GetMapping("AppVersionEdit")
    @Operation(summary = "APP版本配置编辑")
    public ApiResponse<Map<String, Object>> appVersionEdit(
            @RequestParam(required = false) Long id) {
        try {
            Map<String, Object> response = new HashMap<>();
            
            if (id != null) {
                AppVersion_SP appVersion = appVersionRepo.findById(id);
                response.put("appversion", appVersion);
            }
            
            Query appInfoQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<AppInfo> appinfolist = appInfoRepo.getMongoTemplate().find(appInfoQuery, AppInfo.class);
            response.put("appinfolist", appinfolist);
            
            Query projectAppQuery = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
            List<ProjectApp> projectapplist = projectAppRepo.getMongoTemplate().find(projectAppQuery, ProjectApp.class);
            response.put("projectapplist", projectapplist);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取APP版本配置编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @PostMapping("DoSaveAppVersion")
    @Operation(summary = "保存APP版本配置")
    public ApiResponse<OperationResponse> doSaveAppVersion(@RequestParam String data) {
        return ApiResponse.success(OperationResponse.success(""));
    }

    @PostMapping("ChangeDeleteStatus_AV")
    @Operation(summary = "删除APP版本配置")
    public ApiResponse<Boolean> changeDeleteStatusAV(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeEnabledStatus_AV")
    @Operation(summary = "启用APP版本配置")
    public ApiResponse<Boolean> changeEnabledStatusAV(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    @PostMapping("ChangeDisabledStatus_AV")
    @Operation(summary = "禁用APP版本配置")
    public ApiResponse<Boolean> changeDisabledStatusAV(@RequestParam Integer Id) {
        return ApiResponse.success(true);
    }

    // 项目配置状态变更方法
    @PostMapping("ChangeDeleteStatus_PC")
    @Operation(summary = "删除项目配置")
    public ApiResponse<Boolean> changeDeleteStatusPC(@RequestParam Integer Id) {
        try {
            ProjectConfig config = projectConfigRepository.findById(Long.valueOf(Id));
            if (config != null) {
                config.setStatus(Status.Deleted.getCode());
                config.setUpdatorId(getCurrentUserId());
                config.setUpdator(getCurrentUserName());
                config.setUpdateTime(LocalDateTime.now());
                projectConfigRepository.save(config);
            }
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("删除项目配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @PostMapping("ChangeEnabledStatus_PC")
    @Operation(summary = "启用项目配置")
    public ApiResponse<Boolean> changeEnabledStatusPC(@RequestParam Integer Id) {
        try {
            ProjectConfig config = projectConfigRepository.findById(Long.valueOf(Id));
            if (config != null) {
                config.setStatus(Status.Normal.getCode());
                config.setUpdatorId(getCurrentUserId());
                config.setUpdator(getCurrentUserName());
                config.setUpdateTime(LocalDateTime.now());
                projectConfigRepository.save(config);
            }
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("启用项目配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @PostMapping("ChangeDisabledStatus_PC")
    @Operation(summary = "禁用项目配置")
    public ApiResponse<Boolean> changeDisabledStatusPC(@RequestParam Integer Id) {
        try {
            ProjectConfig config = projectConfigRepository.findById(Long.valueOf(Id));
            if (config != null) {
                config.setStatus(Status.Freezed.getCode());
                config.setUpdatorId(getCurrentUserId());
                config.setUpdator(getCurrentUserName());
                config.setUpdateTime(LocalDateTime.now());
                projectConfigRepository.save(config);
            }
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("禁用项目配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 生成分页HTML
     */
    private String getJumperForAjax(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        int pageCount = (int) Math.ceil((double) totalCount / pageSize);
        if (pageCount <= 1) return "";

        StringBuilder sb = new StringBuilder();
        sb.append("<div class='pagination'>");

        // 上一页
        if (pageIndex > 1) {
            sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex - 1))).append("\">上一页</a>");
        }

        // 页码
        int startPage = Math.max(1, pageIndex - 2);
        int endPage = Math.min(pageCount, pageIndex + 2);

        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                sb.append("<span class='current'>").append(i).append("</span>");
            } else {
                sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(i))).append("\">").append(i).append("</a>");
            }
        }

        // 下一页
        if (pageIndex < pageCount) {
            sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex + 1))).append("\">下一页</a>");
        }

        sb.append("<span>共 ").append(totalCount).append(" 条</span>");
        sb.append("</div>");

        return sb.toString();
    }
}