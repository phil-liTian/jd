package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.common.client.mall.dto.request.GetRegionListRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.response.RegionModel;
import com.jd.mallcoo.mp.common.enums.ApplyState;
import com.jd.mallcoo.mp.common.utils.PagerUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.mallregapply.*;
import com.jd.mallcoo.mp.host.mp.contract.response.mallregapply.*;
import com.jd.mallcoo.mp.host.mp.model.AuditInfoRequest;
import com.jd.mallcoo.mp.mp.core.business.mall.MallRegApplyBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.pojo.entity.AuditHistory;
import com.jd.mallcoo.mp.pojo.entity.UserBusinessPool;
import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.mp.contract.response.mapper.MallMapper;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.ArrayList;
import java.util.List;

/**
 * 商场注册申请控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MallRegApplyController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("MallRegApply/")
@Tag(name = "商场注册申请")
public class MallRegApplyController extends BaseController {

    @Autowired
    private MallApplyRepo mallApplyRepo;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private OperationLogRepo operationLogRepo;

    @Autowired
    private PromotionCategoryRepo promotionCategoryRepo;

    @Autowired
    private MallGroupRepo mallGroupRepo;

    @Autowired
    private BasicDataRepo basicDataRepo;

    @Autowired
    private SPRegionRepo spRegionRepo;

    @Autowired
    private AuditHistoryRepo auditHistoryRepo;

    @Autowired
    private UserBusinessPoolRepo userBusinessPoolRepo;

    @Autowired
    private com.jd.mallcoo.mp.mp.core.business.mall.MallRegApplyBusiness mallRegApplyBusiness;

    @Autowired
    private MallClient mallClient;

    /**
     * 商场申请列表页面
     *
     * @return 页面信息
     */
    @GetMapping("List")
    @Operation(summary = "商场申请列表")
    @CheckPermission(Permission.MALL_REG_APPLY_LIST)
    public ApiResponse<ListPageResponse> list() {
        try {
            ListPageResponse response = new ListPageResponse();
            // 获取城市列表（Depth=2）
            response.setCityList(spRegionRepo.findListByDepth(2, 1));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取商场申请列表页面失败", e);
            return ApiResponse.fail("获取商场申请列表页面失败: " + e.getMessage());
        }
    }

    /**
     * 获取商场申请列表数据
     *
     * @param request 请求参数
     * @return 列表数据
     */
    @GetMapping("ListView")
    @Operation(summary = "获取商场申请列表")
    @CheckPermission(Permission.MALL_REG_APPLY_LIST)
    public ApiResponse<ListViewResponse> listView(@ModelAttribute ListViewRequest request) {
        try {
            ListViewResponse response = new ListViewResponse();
            response.setViewName("ListView");
            
            // 转换申请状态枚举
            ApplyState applyState = null;
            if (request.getApplystate() != null) {
                applyState = ApplyState.fromCode(request.getApplystate());
            }
            
            // 转换时间
            LocalDateTime beginTime = null;
            LocalDateTime endTime = null;
            if (request.getBegintime() != null) {
                beginTime = request.getBegintime().toInstant().atZone(ZoneId.systemDefault()).toLocalDateTime();
            }
            if (request.getEndtime() != null) {
                endTime = request.getEndtime().toInstant().atZone(ZoneId.systemDefault()).toLocalDateTime();
            }
            
            // 查询列表
            List<MallApply> list = mallApplyRepo.getList(
                applyState, 
                request.getMallname(), 
                beginTime, 
                endTime, 
                request.getMallcity(),
                request.getPageIndex(), 
                request.getPageSize()
            );
            
            // 查询总数
            int count = mallApplyRepo.getCount(
                applyState, 
                request.getMallname(), 
                beginTime, 
                endTime, 
                request.getMallcity()
            );
            
            response.setMallApplyList(list);
            response.setTotalCount((long) count);
            
            // 生成分页器HTML
            String pager = PagerUtil.getJumperForAjax(
                request.getPageIndex(), 
                request.getPageSize(), 
                count, 
                request.getJsFunc() + "({0})"
            );
            response.setPager(pager);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取商场申请列表数据失败", e);
            return ApiResponse.fail("获取商场申请列表数据失败: " + e.getMessage());
        }
    }

    /**
     * 新建商场页面
     *
     * @param request 请求参数
     * @return 编辑页面数据
     */
    @GetMapping("ApplyInfoEdit")
    @Operation(summary = "新建商场页面")
    @CheckPermission(Permission.MALL_REG_APPLY_EDIT)
    public ApiResponse<ApplyInfoEditResponse> applyInfoEdit(@ModelAttribute ApplyInfoEditRequest request) {
        try {
            ApplyInfoEditResponse response = new ApplyInfoEditResponse();
            response.setViewName("ApplyInfoEdit");
            response.setTitle("新建商场");
            
            MallApply mallApply = null;
            
            // 加载现有 MallApply（如果传了 id）
            if (request.getId() != null && request.getId() > 0) {
                mallApply = mallApplyRepo.findById(request.getId());
                if (mallApply != null) {
                    // 兼容老数据：通过名称查询地区并设置 ID
                    if ((mallApply.getMallProvinceID() == null || mallApply.getMallProvinceID() < 1) 
                            && mallApply.getMallDistrict() != null && !mallApply.getMallDistrict().isEmpty()) {
                        Region region = spRegionRepo.getByName(mallApply.getMallDistrict());
                        if (region != null) {
                            mallApply.setMallDistrictID(region.getId());
                            mallApply.setMallCityID(Long.valueOf(region.getParentID()));
                            // 查询省份信息
                            GetRegionListRequest req = new GetRegionListRequest();
                            req.setParentID(region.getId());
                            ClientResponse<List<RegionModel>> result = mallClient.getRegionListBySubsetID(req);
                            if (result != null && result.getData() != null && !result.getData().isEmpty()) {
                                RegionModel province = result.getData().get(0);
                                mallApply.setMallProvinceID(province.getID());
                            }
                        }
                    }
                }
            }
            
            // 如果是新建，创建空的 MallApply 对象
            if (mallApply == null) {
                mallApply = new MallApply();
            }
            
            response.setMallApply(mallApply);
            
            // 查询审核历史
            if (request.getId() != null && request.getId() > 0) {
                List<AuditHistory> auditHistoryList = auditHistoryRepo.getListByMallApplyID(request.getId());
                // 审核历史可以存储在响应对象中，如果需要可以添加字段
            }
            
            // 查询省份列表（Depth=1, Status=1）
            List<Region> provinceList = spRegionRepo.findListByDepth(1, 1);
            response.setProvinceList(provinceList);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取新建商场页面数据失败", e);
            return ApiResponse.fail("获取新建商场页面数据失败: " + e.getMessage());
        }
    }

    /**
     * 创建商场工单页面
     *
     * @param request 请求参数
     * @return 编辑页面数据
     */
    @GetMapping("ApplyInfoEditV2")
    @Operation(summary = "创建商场工单")
    @CheckPermission(Permission.MALL_REG_APPLY_EDIT)
    public ApiResponse<ApplyInfoEditV2Response> applyInfoEditV2(@ModelAttribute ApplyInfoEditV2Request request) {
        try {
            ApplyInfoEditV2Response response = new ApplyInfoEditV2Response();
            response.setViewName("ApplyInfoEditV2");
            response.setTitle("创建商场工单");
            
            MallApply mallApply = null;
            
            // 加载现有 MallApply（如果传了 id）
            if (request.getId() != null && request.getId() > 0) {
                mallApply = mallApplyRepo.findById(request.getId());
                if (mallApply != null) {
                    // 兼容老数据：通过名称查询地区并设置 ID
                    if ((mallApply.getMallProvinceID() == null || mallApply.getMallProvinceID() < 1) 
                            && mallApply.getMallDistrict() != null && !mallApply.getMallDistrict().isEmpty()) {
                        Region region = spRegionRepo.getByName(mallApply.getMallDistrict());
                        if (region != null) {
                            mallApply.setMallDistrictID(region.getId());
                            mallApply.setMallCityID(Long.valueOf(region.getParentID()));
                            // 查询省份信息
                            GetRegionListRequest req = new GetRegionListRequest();
                            req.setParentID(region.getId());
                            ClientResponse<List<RegionModel>> result = mallClient.getRegionListBySubsetID(req);
                            if (result != null && result.getData() != null && !result.getData().isEmpty()) {
                                RegionModel province = result.getData().get(0);
                                mallApply.setMallProvinceID(province.getID());
                            }
                        }
                    }
                }
            }
            
            // 如果是新建，创建空的 MallApply 对象
            if (mallApply == null) {
                mallApply = new MallApply();
            }
            
            response.setMallApply(mallApply);
            
            // 查询基础数据：
            // 签约区域列表（Code="1"）
            response.setProvinceList(basicDataRepo.getBasicDataList("1"));
            // 签约城市片区列表（Code="12"）
            response.setProjectTypeList(basicDataRepo.getBasicDataList("12"));
            // 项目类型列表（Code="13"）
            response.setProjectLevelList(basicDataRepo.getBasicDataList("13"));
            
            // 如果需要可以添加更多的基础数据列表到响应中
            // Code="14" 项目能级列表
            // Code="16" 购买产品列表
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取创建商场工单页面数据失败", e);
            return ApiResponse.fail("获取创建商场工单页面数据失败: " + e.getMessage());
        }
    }

    /**
     * 保存申请信息
     *
     * @param data 数据
     * @return 操作结果
     */
    @PostMapping("SaveApplyInfo")
    @Operation(summary = "保存申请信息")
    @CheckPermission(Permission.MALL_REG_APPLY_EDIT)
    public ApiResponse<SaveApplyInfoResponse> saveApplyInfo(@RequestParam("data") String data) {
        try {
            // 使用 FastJSON 解析为 MallApply 对象
            MallApply mallApply = JSON.parseObject(data, MallApply.class);
            
            Long mid = 0L;

            CMSUserDTO currentUser = getCurrentUser();
            
            // 如果是新建（ID=0 或 null）
            if (mallApply.getId() == null || mallApply.getId() == 0) {
                // 创建 Mall 对象
                Mall mall = new Mall();
                mall.setName(mallApply.getMallName());
                mall.setEnName(mallApply.getMallEnName());
                mall.setLogo(mallApply.getLogo());
                mall.setTelphone(mallApply.getMallTelphone());
                mall.setAddress(mallApply.getMallAddress());
                mall.setCity(mallApply.getMallCity());
                mall.setCityID(mallApply.getMallCityID());
                mall.setProvince(mallApply.getMallProvince());
                mall.setProvinceID(mallApply.getMallProvinceID());
                mall.setDistrict(mallApply.getMallDistrict());
                mall.setDistrictID(mallApply.getMallDistrictID());
                mall.setMallType(mallApply.getMallType());
                mall.setLocation(mallApply.getLocation());
                mall.setMapZoom(mallApply.getMapZoom());
                

                if (currentUser != null) {
                    mall.setCreatorID(currentUser.getId());
                    mall.setCreator(currentUser.getName());
                }
                mall.setCreateTime(LocalDateTime.now());
                
                // 保存 Mall
                mallRepository.insert(mall);
                mid = mall.getId();
                
                // 设置 MallApply 的 MallID
                mallApply.setMallID(mid);
                
                // 如果是正式环境（MallType=1）：创建 MallApply 记录
                if (mallApply.getMallType() == 1) {
                    // 设置申请信息
                    mallApply.setApplyTime(LocalDateTime.now());
                    if (currentUser != null) {
                        mallApply.setApplyerID(currentUser.getId());
                        mallApply.setApplyer(currentUser.getName());
                    }
                    mallApply.setApplyState(ApplyState.UnReview.getCode());
                    
                    mallApplyRepo.insert(mallApply);
                } else {
                    // 如果是测试环境（MallType=2）：调用 mallInit 初始化
                    MallRegApplyBusiness.MallInitResult initResult = mallRegApplyBusiness.mallInit(
                            true, mid, mallApply.getId(), null, 
                            currentUser != null ? currentUser.getId() : 0, 
                            currentUser != null ? currentUser.getName() : "");
                    
                    if (!initResult.isSuccess()) {
                        return ApiResponse.success(SaveApplyInfoResponse.fail(initResult.getMessage()));
                    }
                    
                    // 成功后更新 MallApply 状态
                    mallApply.setApplyTime(LocalDateTime.now());
                    if (currentUser != null) {
                        mallApply.setApplyerID(currentUser.getId());
                        mallApply.setApplyer(currentUser.getName());
                    }
                    mallApply.setApplyState(ApplyState.Pass.getCode());
                    
                    mallApplyRepo.insert(mallApply);
                }
            } else {
                // 如果是编辑（ID>0）
                MallApply existingApply = mallApplyRepo.findById(mallApply.getId());
                if (existingApply == null) {
                    return ApiResponse.success(SaveApplyInfoResponse.fail("申请记录不存在"));
                }
                
                mid = existingApply.getMallID();
                
                // 更新 MallApply 记录
                mallApply.setUpdateTime(LocalDateTime.now());
                if (currentUser != null) {
                    mallApply.setUpdatorID(currentUser.getId());
                    mallApply.setUpdator(currentUser.getName());
                }
                mallApplyRepo.save(mallApply);
                
                // 更新 Mall 记录
                Mall mall = mallRepository.findById(mid);
                if (mall != null) {
                    mall.setName(mallApply.getMallName());
                    mall.setEnName(mallApply.getMallEnName());
                    mall.setLogo(mallApply.getLogo());
                    mall.setTelphone(mallApply.getMallTelphone());
                    mall.setAddress(mallApply.getMallAddress());
                    mall.setCity(mallApply.getMallCity());
                    mall.setCityID(mallApply.getMallCityID());
                    mall.setProvince(mallApply.getMallProvince());
                    mall.setProvinceID(mallApply.getMallProvinceID());
                    mall.setDistrict(mallApply.getMallDistrict());
                    mall.setDistrictID(mallApply.getMallDistrictID());
                    mall.setMallType(mallApply.getMallType());
                    mall.setLocation(mallApply.getLocation());
                    mall.setMapZoom(mallApply.getMapZoom());
                    mall.setUpdateTime(LocalDateTime.now());
                    if (currentUser != null) {
                        mall.setUpdatorID(currentUser.getId());
                        mall.setUpdator(currentUser.getName());
                    }
                    mallRepository.save(mall);
                }
            }
            
            SaveApplyInfoResponse response = SaveApplyInfoResponse.success(mid);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("保存申请信息失败", e);
            return ApiResponse.fail("保存申请信息失败: " + e.getMessage());
        }
    }

    /**
     * 审核商场页面
     *
     * @param request 请求参数
     * @return 编辑页面数据
     */
    @GetMapping("AuditInfoEdit")
    @Operation(summary = "审核商场页面")
    @CheckPermission(Permission.MALL_REG_APPLY_AUDIT)
    public ApiResponse<AuditInfoEditResponse> auditInfoEdit(@ModelAttribute AuditInfoEditRequest request) {
        try {
            AuditInfoEditResponse response = new AuditInfoEditResponse();
            response.setViewName("AuditInfoEdit");
            response.setTitle("审核商场");

            CMSUserDTO currentUser = getCurrentUser();
            // 加载 MallApply
            if (request.getId() != null && request.getId() > 0) {
                MallApply mallApply = mallApplyRepo.findById(request.getId());
                if (mallApply != null) {
                    response.setMallApply(mallApply);
                    
                    // 查询对应的 Mall 信息
                    if (mallApply.getMallID() != null && mallApply.getMallID() > 0) {
                        Mall mall = mallRepository.findById(mallApply.getMallID());
                        response.setMall(mall);
                    }
                    
                    // 查询审核历史
                    List<AuditHistory> auditHistoryList = auditHistoryRepo.getListByMallApplyID(request.getId());
                    // 审核历史可以存储在响应对象中，如果需要可以添加字段
                }
            }
            
            // 设置当前用户名（供前端使用）
            if (currentUser != null) {
                // 可以将当前用户信息存储在响应中
            }
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取审核商场页面数据失败", e);
            return ApiResponse.fail("获取审核商场页面数据失败: " + e.getMessage());
        }
    }

    /**
     * 审核商场页面V2
     *
     * @param request 请求参数
     * @return 编辑页面数据
     */
    @GetMapping("AuditInfoEditV2")
    @Operation(summary = "审核商场页面V2")
    public ApiResponse<AuditInfoEditV2Response> auditInfoEditV2(@ModelAttribute AuditInfoEditV2Request request) {
        try {
            AuditInfoEditV2Response response = new AuditInfoEditV2Response();
            response.setViewName("AuditInfoEditV2");
            response.setTitle("审核商场V2");
            
            // 加载 MallApply 和审核历史
            if (request.getId() != null && request.getId() > 0) {
                MallApply mallApply = mallApplyRepo.findById(request.getId());
                if (mallApply != null) {
                    response.setMallApply(mallApply);
                    
                    // 查询对应的 Mall 信息
                    if (mallApply.getMallID() != null && mallApply.getMallID() > 0) {
                        Mall mall = mallRepository.findById(mallApply.getMallID());
                        response.setMall(mall);
                    }
                    
                    // 查询审核历史
                    List<AuditHistory> auditHistoryList = auditHistoryRepo.getListByMallApplyID(request.getId());
                    // 审核历史可以存储在响应对象中，如果需要可以添加字段
                }
            }
            
            // 查询基础数据列表
            // 签约区域列表（Code="1"）
            // 签约城市片区列表（Code="12"）
            // 项目类型列表（Code="13"）
            // 项目能级列表（Code="14"）
            // 购买产品列表（Code="16"）
            
            // 查询正常状态的集团列表
            // mallGroupRepo.findByStatusAndProjectType(Status.Normal.getCode(), ...);
            
            // 查询正常状态的业务池列表
            // userBusinessPoolRepo.findByStatus(Status.Normal.getCode());
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取审核商场页面V2数据失败", e);
            return ApiResponse.fail("获取审核商场页面V2数据失败: " + e.getMessage());
        }
    }

    /**
     * 保存审核信息
     *
     * @param mid 商场ID
     * @param auditAdvice 审核建议
     * @param applyState 申请状态
     * @param param 参数
     * @return 操作结果
     */
    @PostMapping("SaveAuditInfo")
    @Operation(summary = "保存审核信息")
    public ApiResponse<SaveAuditInfoResponse> saveAuditInfo(
            @RequestParam("mid") Long mid,
            @RequestParam("auditAdvice") String auditAdvice,
            @RequestParam("applyState") Integer applyState,
            @RequestBody AuditInfoRequest param) {
        try {
            // 获取商场申请信息
            MallApply mallApply = mallApplyRepo.findById(mid);
            if (mallApply == null) {
                return ApiResponse.success(SaveAuditInfoResponse.fail("商场申请记录不存在"));
            }
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            // 更新 MallApply 审核信息
            mallApply.setApplyState(applyState);
            mallApply.setAuditTime(LocalDateTime.now());
            mallApply.setAuditerID(userId);
            mallApply.setAuditer(userName);

            // 根据 applyState 处理不同逻辑
            ApplyState state = ApplyState.fromCode(applyState);
            if (state != null) {
                switch (state) {
                    case SaleManagerReviewed:
                        // 销管已审核，更新运营区域
                        if (param != null) {
                            mallApply.setAreaID(param.getAreaID());
                            mallApply.setAreaName(param.getAreaName());
                            mallApply.setCityAreaID(param.getCityAreaID());
                            mallApply.setCityAreaName(param.getCityAreaName());
                            mallApply.setProjectManager(param.getProjectManager());
                            mallApply.setCustomerManager(param.getCustomerManager());
                        }
                        break;
                    case ProjectReviewed:
                        // 项目已审核，更新项目经理
                        if (param != null) {
                            mallApply.setProjectManager(param.getProjectManager());
                            mallApply.setCustomerManager(param.getCustomerManager());
                        }
                        break;
                    case Pass:
                        // 运营已审核（通过），处理复杂的集团CRM逻辑
                        if (param != null) {
                            // 更新项目信息
                            mallApply.setProjectType(param.getProjectType());
                            mallApply.setGroupID(param.getGroupID());
                            mallApply.setAddGroupName(param.getAddGroupName());
                            mallApply.setGroupCRMType(param.getGroupCRMType());
                            mallApply.setPrivateCRMGroupID(param.getPrivateCRMGroupID());
                            mallApply.setDesc(param.getDesc());
                            mallApply.setPrivateCRMMallID(param.getPrivateCRMMallID());
                            mallApply.setMainID(param.getMainID());
                            mallApply.setUserBusinessBonusPoolID(param.getUserBusinessBonusPoolID());
                            mallApply.setUserBusinessMemberBonusPoolID(param.getUserBusinessMemberBonusPoolID());
                            mallApply.setMemberBonusOrMemberPoolID(param.getMemberBonusOrMemberPoolID());
                            mallApply.setUserBusinessMemberPoolName(param.getUserBusinessMemberPoolName());
                            mallApply.setUserBusinessBonusPoolName(param.getUserBusinessBonusPoolName());
                            mallApply.setUserBusinessMemberBonusPoolName(param.getUserBusinessMemberBonusPoolName());
                            mallApply.setGroupBonusType(param.getGroupBonusType());
                            mallApply.setBusinessPoolType(param.getBusinessPoolType());

                            // 调用 mallInit 初始化商场
                            MallRegApplyBusiness.MallInitResult initResult = mallRegApplyBusiness.mallInit(
                                    false, mallApply.getMallID(), mallApply.getId(), null,
                                    userId, userName);

                            if (!initResult.isSuccess()) {
                                return ApiResponse.success(SaveAuditInfoResponse.fail(initResult.getMessage()));
                            }

                            // 更新 Mall 信息
                            Mall mall = mallRepository.findById(mallApply.getMallID());
                            if (mall != null) {
                                mall.setGroupID(param.getGroupID());
                                mall.setProjectTypeID(Long.valueOf(param.getProjectType()));
                                mall.setUpdateTime(LocalDateTime.now());
                                mall.setUpdatorID(userId);
                                mall.setUpdator(userName);
                                mallRepository.save(mall);
                            }
                        }
                        break;
                    case Reject:
                        // 驳回，不需要额外处理
                        break;
                    default:
                        break;
                }
            }

            // 保存更新后的 MallApply
            mallApply.setUpdateTime(LocalDateTime.now());
            mallApply.setUpdatorID(userId);
            mallApply.setUpdator(userName);
            mallApplyRepo.save(mallApply);

            // 创建审核历史记录
            AuditHistory auditHistory = new AuditHistory();
            auditHistory.setMallApplyID(mallApply.getId());
            auditHistory.setApplyState(applyState);
            auditHistory.setAuditAdvice(auditAdvice);
            auditHistory.setAuditerID(userId);
            auditHistory.setAuditer(userName);
            auditHistory.setAuditTime(LocalDateTime.now());
            auditHistoryRepo.insert(auditHistory);

            SaveAuditInfoResponse response = SaveAuditInfoResponse.success();
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("保存审核信息失败", e);
            return ApiResponse.fail("保存审核信息失败: " + e.getMessage());
        }
    }

    /**
     * 获取商场申请信息
     *
     * @param id 申请ID
     * @return 操作结果
     */
    @PostMapping("GetMallApply")
    @Operation(summary = "获取商场申请信息")
    public ApiResponse<GetMallApplyResponse> getMallApply(@RequestParam("id") Long id) {
        try {
            // 根据 id 查询 MallApply
            MallApply mallApply = mallApplyRepo.findById(id);
            if (mallApply == null) {
                return ApiResponse.success(GetMallApplyResponse.fail("申请记录不存在"));
            }

            // 如果有关联 GroupID，查询集团信息并设置 GroupIDType 和 GroupIDBonusType
            if (mallApply.getGroupID() != null && mallApply.getGroupID() > 0) {
                MallGroup group = mallGroupRepo.findById(mallApply.getGroupID());
                if (group != null) {
                    mallApply.setGroupIDType(group.getCrmType());
                    mallApply.setGroupIDBonusType(group.getGroupBonusType());
                }
            }

            GetMallApplyResponse response = GetMallApplyResponse.success(mallApply);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取商场申请信息失败", e);
            return ApiResponse.fail("获取商场申请信息失败: " + e.getMessage());
        }
    }

    /**
     * 获取集团对应的会员积分池列表
     *
     * @param groupID 集团ID
     * @return 操作结果
     */
    @PostMapping("getUserBusinessPoolByGroupID")
    @Operation(summary = "获取集团会员积分池列表")
    public ApiResponse<GetUserBusinessPoolResponse> getUserBusinessPoolByGroupID(@RequestParam("groupID") Long groupID) {
        try {
            // 根据 groupID 查询 UserBusinessPool 列表
            // 使用 UserBusinessPoolRepo 继承的基础查询方法
            List<UserBusinessPool> userBusinessPoolList = new ArrayList<>();
            
            if (groupID != null && groupID > 0) {
                // 查询所有 UserBusinessPool 记录
                List<UserBusinessPool> allPools = userBusinessPoolRepo.getList(new Query());
                // 过滤出与指定 GroupID 相关的记录
                for (UserBusinessPool pool : allPools) {
                    if (pool.getGroupID() != null && pool.getGroupID().equals(groupID)) {
                        userBusinessPoolList.add(pool);
                    }
                }
            }

            GetUserBusinessPoolResponse response = GetUserBusinessPoolResponse.success(userBusinessPoolList);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取集团会员积分池列表失败", e);
            return ApiResponse.fail("获取集团会员积分池列表失败: " + e.getMessage());
        }
    }
}
