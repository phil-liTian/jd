package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.mp.common.cache.CommonCache;
import com.jd.mallcoo.mp.common.cache.UserCenterConfigCache;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetMallCardRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.MallCardModel;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.UserModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.GetCouponConfigRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetUserRequest;
import com.jd.mallcoo.mp.common.client.clientuser.ClientUserClient;
import com.jd.mallcoo.mp.common.client.message.MessageServiceClient;
import com.jd.mallcoo.mp.common.client.message.request.SendMessageRequest;
import com.jd.mallcoo.mp.common.client.message.request.UserAuth;
import com.jd.mallcoo.mp.common.client.opcservice.OPClient;
import com.jd.mallcoo.mp.common.client.opcservice.request.AliRequest;
import com.jd.mallcoo.mp.common.client.opcservice.response.AliResponseModel;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetPerQrCodeForMallRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrCodeModel;
import com.jd.mallcoo.mp.common.client.pms.PmsClient;
import com.jd.mallcoo.mp.common.client.pms.dto.request.UpdateMallRequest;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.common.enums.common.TableType;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.FaceBaseVendorType;
import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.utils.PagerUtil;
import com.jd.mallcoo.mp.host.mp.config.ServiceConfig;
import com.jd.mallcoo.mp.host.mp.model.MallExportDto;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import com.jd.mallcoo.mp.mp.contract.response.mapper.MallConfigMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;

import com.jd.mallcoo.mp.mp.contract.request.mall.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.mall.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.InternationalMobileCodeRepo;
import com.jd.mallcoo.mp.mp.contract.response.mapper.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallFloorPlanRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.RegionRepo;
import com.jd.mallcoo.mp.mp.core.business.maintenance.MaintenanceBusiness;
import com.jd.mallcoo.mp.mp.core.business.TodoViewBusiness;
import com.jd.mallcoo.mp.mp.core.business.IndexSummaryBusiness;
import com.jd.mallcoo.mp.mp.contract.response.TodoItem;
import com.jd.mallcoo.mp.common.client.coupon.CouponClient;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.OperatingCouponConfigRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponConfigModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponResponse;
import com.jd.mallcoo.mp.common.cache.UserCenterConfig;
import com.jd.mallcoo.mp.pojo.entity.other.Comment;
import com.jd.mallcoo.mp.pojo.entity.other.Template;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.mp.pojo.entity.index.News;
import com.jd.mallcoo.mp.host.mp.contract.response.project.OperationResponse;
import com.jd.mallcoo.mp.host.mp.annotation.IgnoreCheckMall;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.util.StringUtils;
import com.jd.mallcoo.mp.host.mp.Permission;
import org.springframework.web.bind.annotation.*;

import jakarta.servlet.http.HttpServletResponse;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 商场控制器，对应 .NET: Mc.Mall.MP.WebSite.Controllers.MallController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Mall/")
@Tag(name = "商场管理")
public class MallController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(MallController.class);

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    @Autowired
    private MaintenanceRepo maintenanceRepo;

    @Autowired
    private NewsRepo newsRepo;

    @Autowired
    private WeixinMpConfigRepo weixinMpConfigRepo;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private RegionRepo regionRepo;

    @Autowired
    private MallFloorPlanRepo mallFloorPlanRepo;

    @Autowired
    private ShopRepo shopRepo;

    @Autowired
    private MallCardSettingRepo mallCardSettingRepo;

    @Autowired
    private ExportExcelRepo exportExcelRepo;

    @Autowired
    private InternationalMobileCodeRepo internationalMobileCodeRepo;

    @Autowired
    private MallTagRepo mallTagRepo;

    @Autowired
    private MallQARepo mallQARepo;

    @Autowired
    private BzOperateLogRepo bzOperateLogRepo;

    @Autowired
    private IndexSummaryBusiness indexSummaryBusiness;

    @Autowired
    private CouponClient couponApiClient;

    @Autowired
    private MaintenanceBusiness maintenanceBiz;

    @Autowired
    private TodoViewBusiness todoViewBiz;

    @Autowired
    private TemplateRepo templateRepo;

    @Autowired
    private ProductModuleRepo productModuleRepo;

    @Autowired
    private ProductPackageRepo productPackageRepo;

    @Autowired
    private MallQAFastReplyRepo mallQAFastReplyRepo;

    @Autowired
    private MallLableRepo mallLableRepo;

    @Autowired
    private PmsClient pmsClient;

    @Autowired
    private CommonCache commonCache;

    @Autowired
    private CommentRepo commentRepo;

    @Autowired
    private ClientUserClient clientUserService;

    @Autowired
    private OPClient opClient;

    @Autowired
    private OPServiceClient opServiceClient;
    @Autowired
    private MessageServiceClient messageServiceClient;
    @Autowired
    private UserCenterConfigCache userCenterConfigCache;

    // 自助积分指南常量
    public static final String BONUS_GUIDE_CONST = "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<span style=\"font-family:'Arial Negreta', 'Arial Normal', Arial;font-weight: 700;\">拍照积分指南</span>\n" +
            "</p>";

    // MP后台首页部分商场展示不同首页内容
    @Value("${index.fs.mall-id-list:}")
    private String IndexFSMallIDList;

    // ==================== 商场首页 ====================

    /**
     * 商场首页V2
     */
    @GetMapping("IndexV2")
    @Operation(summary = "商场首页V2")
    public ApiResponse<MallIndexResponse> indexV2(@RequestParam(value = "mallId", required = false) Long mallId) {
        try {
            if (mallId == null || mallId <= 0) {
                mallId = getCurrentMallId();
            }
            
            // 查用户类型
            if (isShopUser()) {
                MallIndexResponse response = new MallIndexResponse();
                response.setRedirect("/Home/PermissionError");
                return ApiResponse.success(response);
            }

            MallIndexResponse response = new MallIndexResponse();
            response.setIsIndex(true);
            response.setIsMallUser(isMallPlatform());
            response.setIsShopUser(isShopPlatform());
            
            // 获取商场信息
            Mall mall = mallRepo.findById(mallId);
            if (mall != null) {
                response.setMall(MallMapper.INSTANCE.toDto(mall));
            }
            
            // 获取微信二维码
            String weixinqr = getWeixin(mallId);
            response.setWeixin(weixinqr != null ? weixinqr : "");
            
            // 获取维保信息
            Maintenance maintenance = maintenanceBiz.getByMallId(mallId);
            if (maintenance != null && maintenance.getId() > 0) {
                response.setMaintenance(MaintenanceMapper.INSTANCE.toDto(maintenance));
            }
            
            // 获取首页统计数据
            if (mallId > 0) {
                response.setIndexSummaryData(indexSummaryBusiness.getIndexSummaryData(mallId));
            }
            
            // 获取常用功能
            Template template = templateRepo.findByTemplateId("MP_MallIndex_CommonFunctions1");
            response.setCommonFunctions(TemplateMapper.INSTANCE.toDto(template));
            
            // 获取待处理事项
            response.setTodoItemList(todoViewBiz.getTodoItemByMallId(mallId));
            
            // 查App配置
            boolean isAppSetted = false;
            ProjectConfig projectConfig = projectConfigRepo.findByMallIdIn(Collections.singletonList(mallId));
            if (projectConfig != null) {
                isAppSetted = true;
            }
            response.setIsAppSetted(isAppSetted);
            
            // 获取新闻公告
            List<News> newFunctionList;
            List<TodoItem> todoItemList = todoViewBiz.getTodoItemByMallId(mallId);
            if (todoItemList == null || todoItemList.isEmpty()) {
                newFunctionList = newsRepo.getNoticeList("", null, false, Status.Normal, 1, 8, true);
            } else {
                newFunctionList = newsRepo.getNoticeList("", null, false, Status.Normal, 1, 3, true);
            }
            response.setNewsList(NewsMapper.INSTANCE.toDtoList(newFunctionList));
            
            // 查特殊商场ID列表
            boolean flag = false;
            if (!IndexFSMallIDList.isEmpty()) {
                List<Long> idList = Arrays.stream(IndexFSMallIDList.split(","))
                        .map(Long::parseLong)
                        .collect(Collectors.toList());
                flag = idList.contains(mallId);
            }
            
            if (flag) {
                Template template2 = templateRepo.findByTemplateId("MP_MallIndex_CommonFunctions2");
                response.setCommonFunctions(TemplateMapper.INSTANCE.toDto(template2));
                response.setView("IndexFS");
            } else {
                response.setView("Index");
            }
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("IndexV2 error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 商场首页V1
     */
    @GetMapping("IndexV1")
    @Operation(summary = "商场首页V1")
    public ApiResponse<MallIndexResponse> indexV1(@RequestParam("mallId") Long mallId) {
        try {
            MallIndexResponse response = new MallIndexResponse();
            response.setIndexSummaryData(indexSummaryBusiness.getIndexSummaryData(mallId));
            response.setView("IndexV1");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("IndexV1 error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 商场首页
     */
    @GetMapping("Index")
    @Operation(summary = "商场首页")
    public ApiResponse<MallSimpleResponse> index() {
        MallSimpleResponse response = new MallSimpleResponse();
        response.setView("Index");
        return ApiResponse.success(response);
    }

    // ==================== 商场列表 ====================

    /**
     * 商场列表页面
     */
    @GetMapping("List")
    @Operation(summary = "商场列表")
    public ApiResponse<MallListPageResponse> list() {
        try {
            MallListPageResponse response = new MallListPageResponse();
            response.setIsIndex(true);
            
            // 获取城市列表
            List<String> cityList = ServiceConfig.getCityList();
            if (cityList == null) {
                cityList = mallRepo.getListCity();
                ServiceConfig.setCityList(cityList);
            }
            response.setListCity(cityList);
            
            // 构建URL
            String env = getEnvironmentType();
            String url = String.format("http://cms.mp%s.mallcoo.cn/Mall/List/", env);
            response.setUrl(url);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("List error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 获取商场列表数据
     */
    @GetMapping("ListView")
    @Operation(summary = "获取商场列表")
    public ApiResponse<Pager<MallDTO>> listView(MallListRequest request) {
        try {
            List<Long> mallIDList = null;
            
            // 权限判断
            if (!isInnerUser() && !isSuperAdmin()) {
                List<Long> userMallList = getCurrentUserMallIDList();
                if (userMallList != null && !userMallList.isEmpty()) {
                    mallIDList = userMallList;
                } else {
                    Pager<MallDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>());
                    return ApiResponse.success(pager);
                }
            }
            
            // 查询商场列表
            List<Mall> mallList = mallRepo.getList(mallIDList, request.getCity(), request.getOnline(),
                    request.getStatus(), request.getMalltype(), request.getKeywords(),
                    request.getPageIndex(), request.getPageSize());
            long count = mallRepo.getCount(mallIDList, request.getCity(), request.getOnline(),
                    request.getStatus(), request.getMalltype(), request.getKeywords());
            
            // 使用Pager包装
            List<MallDTO> dtoList = MallMapper.INSTANCE.toDtoList(mallList);
            Pager<MallDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("ListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 修改商场状态
     */
    @PostMapping("UpdateMallStatus")
    @Operation(summary = "修改商场状态")
    public ApiResponse<Boolean> updateMallStatus(
            @RequestParam("mid") Long mid,
            @RequestParam("status") Integer status,
            @RequestParam(value = "remark", required = false) String remark) {
        try {
            Mall mall = mallRepo.findById(mid);
            if (mall == null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }
            
            // 增加操作记录
            BzOperateLog log = new BzOperateLog();
            log.setMallID(mall.getId());
            log.setMallName(mall.getName());
            log.setTableType(TableType.MALL.getCode());
            log.setBeforeStatus(mall.getStatus());
            log.setAfterStatus(status);
            log.setCreatorID(getCurrentUserId());
            log.setCreator(getCurrentUserName());
            Status oldStatusEnum = CommonEnum.getEnum(mall.getStatus(), Status.class);
            Status newStatusEnum = CommonEnum.getEnum(status, Status.class);
            log.setDesc("商场状态由" + oldStatusEnum.getDesc() + "变更为" + newStatusEnum.getDesc());
            log.setRemark(remark);
            bzOperateLogRepo.save(log);
            
            // 更新商场状态
            mall.setStatus(status);
            mall.setRemark(remark);
            mall.setUpdateTime(LocalDateTime.now());
            mall.setUpdator(getCurrentUserName());
            mall.setUpdatorID(getCurrentUserId());
            
            if (status == Status.Normal.getCode()) {
                mall.setLoss(1L);
            } else if (status == Status.Freezed.getCode()) {
                mall.setLoss(2L);
            }
            
            mallRepo.save(mall);
            
            // 同步维保状态
            maintenanceBiz.modifyMaintenanceMallStatus(mid, newStatusEnum, getCurrentUserId(), getCurrentUserName());
            
            // Java接口更新数据
            try {
                updateMallToJava(mall, status, null);
            } catch (Exception e) {
                logger.warn("UpdateMall Java接口调用失败: ", e);
            }
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("UpdateMallStatus error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 修改商场上线状态
     */
    @PostMapping("UpdateMallOnline")
    @Operation(summary = "修改商场上线状态")
    public ApiResponse<Boolean> updateMallOnline(@RequestParam("mid") Long mid) {
        try {
            Mall mallOpt = mallRepo.findById(mid);
            if (mallOpt == null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }

            mallOpt.setIsOnline(true);
            mallOpt.setUpdateTime(LocalDateTime.now());
            mallOpt.setUpdator(getCurrentUserName());
            mallOpt.setUpdatorID(getCurrentUserId());
            
            mallRepo.save(mallOpt);
            
            // Java接口更新数据
            try {
                UpdateMallRequest request = new UpdateMallRequest();
                request.setMallID(mallOpt.getId());
                request.setOnlineStatus(mallOpt.getIsOnline() != null && mallOpt.getIsOnline() ? 1 : 0);
                request.setUpdate(getCurrentUserName());
                request.setUpdateID(getCurrentUserId());
                pmsClient.updateMall(request);
            } catch (Exception e) {
                logger.warn("UpdateMallOnline Java接口调用失败: ", e);
            }
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("UpdateMallOnline error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 修改商场类型
     */
    @PostMapping("UpdateMallType")
    @Operation(summary = "修改商场类型")
    public ApiResponse<Boolean> updateMallType(
            @RequestParam("mid") Long mid,
            @RequestParam("type") Integer type) {
        try {
            Mall mallOpt = mallRepo.findById(mid);
            if (mallOpt == null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }

            mallOpt.setMallType(type);
            mallOpt.setUpdateTime(LocalDateTime.now());
            mallOpt.setUpdator(getCurrentUserName());
            mallOpt.setUpdatorID(getCurrentUserId());
            
            mallRepo.save(mallOpt);
            
            if (type == 1) {
                // 正式环境，增加维保记录
                Maintenance findMaintenance = maintenanceBiz.getByMallId(mid);
                if (findMaintenance == null) {
                    Maintenance maintenance = new Maintenance();
                    maintenance.setAddress(mallOpt.getAddress());
                    maintenance.setCity(mallOpt.getCity());
                    maintenance.setCreator(getCurrentUserName());
                    maintenance.setCreatorId(getCurrentUserId());
                    maintenance.setCreateTime(LocalDateTime.now());
                    maintenance.setExecuteTime(0L);
                    maintenance.setIsEmergencyDelay(false);
                    maintenance.setIsForcedDisuse(false);
                    maintenance.setMallId(mid);
                    maintenance.setMallName(mallOpt.getName());
                    maintenance.setAreaId(mallOpt.getSignAreaID() != null ? mallOpt.getSignAreaID() : 0);
                    maintenance.setStatus(MaintenanceStatus.None.getCode());
                    maintenance.setMallStatus(Status.Normal.getCode());
                    maintenance.setMallType(mallOpt.getMallType());
                    maintenanceBiz.maintenanceAdd(maintenance);
                }
            }
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("UpdateMallType error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 导出商场列表
     */
    @GetMapping("ExportMallListByCondition")
    @Operation(summary = "导出商场列表")
    public void exportMallListByCondition(
            @RequestParam(value = "city", required = false) String city,
            @RequestParam(value = "online", required = false) Integer online,
            @RequestParam(value = "status", required = false) Integer status,
            @RequestParam(value = "malltype", required = false) Integer mallType,
            @RequestParam(value = "keywords", required = false) String keywords,
            HttpServletResponse response) {
        try {
            List<Long> mallIDList = null;
            
            // 权限判断
            if (!isInnerUser() && !isSuperAdmin()) {
                List<Long> userMallList = getCurrentUserMallIDList();
                if (userMallList != null && !userMallList.isEmpty()) {
                    mallIDList = userMallList;
                } else {
                    response.getWriter().write("<script>alert('没有可以导出的数据')</script>");
                    return;
                }
            }
            
            int pageIndex = 1;
            int pageSize = 999999;
            List<Mall> list = mallRepo.getList(mallIDList, city, online, status, mallType, keywords, pageIndex, pageSize);
            
            if (list != null && !list.isEmpty()) {
                String title = "商场列表";
                String fileName = String.format("%s(%s).xls", title, LocalDateTime.now().toString().replace(":", "_"));
                
                // 导出Excel
                exportMallListToExcel(list, fileName, response);
            } else {
                response.getWriter().write("<script>alert('没有可以导出的数据')</script>");
            }
        } catch (Exception e) {
            logger.error("ExportMallListByCondition error: ", e);
        }
    }

    // ==================== 基础配置 ====================

    /**
     * 基础配置页面
     */
    @GetMapping("BasicSetting")
    @Operation(summary = "基础配置")
    public ApiResponse<MallBasicSettingResponse> basicSetting(
            @RequestParam(value = "mid", required = false) Long mid,
            @RequestParam(value = "mallID", required = false) Long mallID) {
        try {
            MallBasicSettingResponse response = new MallBasicSettingResponse();
            
            if (mid != null && mid > 0) {
                Mall mallOpt = mallRepo.findById(mid);
                if (mallOpt !=null) {
                    response.setMall(MallMapper.INSTANCE.toDto(mallOpt));
                }
            }
            
            if (mallID != null && mallID > 0) {
                Mall mallEntity = mallRepo.findById(mallID);
                if (mallEntity !=null) {

                    // 老版本数据兼容处理
                    if (mallEntity.getProvinceID() < 1 && mallEntity.getDistrict() != null && !mallEntity.getDistrict().isEmpty()) {
                        Region regionEn = regionRepo.getByName(mallEntity.getDistrict());
                        if (regionEn != null) {
                            mallEntity.setDistrictID(regionEn.getId());
                            mallEntity.setCityID(regionEn.getParentID());
                            // 查询省份信息
                            List<Region> regionList = regionRepo.getRegionListBySubsetID(regionEn.getId());
                            if (regionList != null && !regionList.isEmpty()) {
                                Region cityEn = regionList.stream()
                                        .filter(r -> r.getId().equals(regionEn.getParentID()))
                                        .findFirst()
                                        .orElse(null);
                                if (cityEn != null) {
                                    mallEntity.setProvinceID(cityEn.getParentID());
                                }
                            }
                        }
                    }
                    
                    response.setMall(MallMapper.INSTANCE.toDto(mallEntity));
                    
                    // 获取商场配置
                    MallConfig mallconfig = mallConfigRepo.findByMallID(mallID);
                    response.setMallConfig(MallConfigMapper.INSTANCE.toDto(mallconfig));
                    
                    // 卡券配置
                    try {
                        CouponResponse<CouponConfigModel> responseCC = couponApiClient.getCouponConfig(new GetCouponConfigRequest(){{setMallID(mallID);}});
                        if (responseCC.getCode() == 1) {
                            response.setCouponConfig(responseCC.getData());
                        }
                    } catch (Exception e) {
                        logger.warn("获取卡券配置失败: ", e);
                    }
                    
                    // 会员卡配置
                    MallCardSetting mallcardsetting = mallCardSettingRepo.findByMallID(mallID);
                    response.setMallCardSetting(MallCardSettingMapper.INSTANCE.toDto(mallcardsetting));
                }
            }
            
            // 获取省份列表
            List<Region> provinceList = regionRepo.findByDepthAndStatus(1, 1, 1);
            response.setProvinceList(RegionMapper.INSTANCE.toDtoList(provinceList));
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("BasicSetting error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 基础配置保存
     */
    @PostMapping("BasicSettingEdit")
    @Operation(summary = "基础配置保存")
    public ApiResponse<Boolean> basicSettingEdit(
            @RequestParam("formdata") String formdata,
            @RequestParam("formotherdata") String formotherdata,
            @RequestParam("Desc") String desc,
            @RequestParam(value = "useragreementcontent",required = false) String userAgreementContent,
            @RequestParam(value = "userAgreementDiyDesc",required = false) String userAgreementDiyDesc) {
        try {
            // 解析Mall数据
            MallDTO mall = JSON.parseObject(formdata, MallDTO.class);
            if (mall == null) {
                return ApiResponse.fail("参数错误");
            }
            
            Mall omallOpt = mallRepo.findById(mall.getId());
            if (omallOpt == null) {
                return ApiResponse.fail("商场不存在");
            }

            Mall omall = omallOpt;
            
            // 更新商场信息
            omall.setDesc(desc);
            omall.setName(mall.getName());
            omall.setEnName(mall.getEnName());
            omall.setProvinceID(mall.getProvinceID());
            omall.setProvince(mall.getProvince());
            omall.setCityID(mall.getCityID());
            omall.setDistrictID(mall.getDistrictID());
            omall.setCity(mall.getCity());
            omall.setDistrict(mall.getDistrict());
            omall.setAddress(mall.getAddress());
            omall.setLocation(LocMapper.INSTANCE.toEntity(mall.getLocation()));
            omall.setMapTopLeftLoc(LocMapper.INSTANCE.toEntity(mall.getMapTopLeftLoc()));
            omall.setMapBottomRightLoc(LocMapper.INSTANCE.toEntity(mall.getMapBottomRightLoc()));
            omall.setLogo(mall.getLogo());
            omall.setPhoto(mall.getPhoto());
            omall.setTelphone(mall.getTelphone());
            omall.setUpdateTime(LocalDateTime.now());
            omall.setUpdator(getCurrentUserName());
            omall.setUpdatorID(getCurrentUserId());
            
            mallRepo.save(omall);
            
            // Java接口更新数据
            try {
                Region city = regionRepo.findById(mall.getCityID());
                updateMallBasicToJava(omall, city);
            } catch (Exception e) {
                logger.warn("Java接口更新失败: ", e);
            }
            
            // 卡券配置
            CouponConfigModel ccModel = JSON.parseObject(formotherdata, CouponConfigModel.class);
            couponApiClient.operatingCouponConfig(CouponConfigMapper.INSTANCE.toRequest(ccModel));
            
            // MallConfig
            MallConfigDTO mallconfigdata = JSON.parseObject(formotherdata, MallConfigDTO.class);
            MallConfig mallconfig = mallConfigRepo.findByMallID(mallconfigdata.getMallID());
            
            if (mallconfig != null) {
                mallconfig.setContract(mallconfigdata.getContract());
                mallconfig.setRemark(mallconfigdata.getRemark());
                mallconfig.setHasPasswordForVerify(ccModel.getIsPwdForVerify());
                mallconfig.setPasswordForVerify(ccModel.getPassword());
                mallconfig.setIsCheckPhoneForLogin(mallconfigdata.getIsCheckPhoneForLogin());
                mallconfig.setIsComment(mallconfigdata.getIsComment());
                mallconfig.setIsAllowChangeMobile(mallconfigdata.getIsAllowChangeMobile());
                mallconfig.setIsRegVerifiCode(mallconfigdata.getIsRegVerifiCode());
                mallConfigRepo.update(mallconfig);
            } else {
                MallConfig mc = new MallConfig();
                mc.setMallID(mallconfigdata.getMallID());
                mc.setContract(mallconfigdata.getContract());
                mc.setRemark(mallconfigdata.getRemark());
                mc.setHasPasswordForVerify(ccModel.getIsPwdForVerify());
                mc.setPasswordForVerify(ccModel.getPassword());
                mc.setIsCheckPhoneForLogin(mallconfigdata.getIsCheckPhoneForLogin());
                mc.setIsComment(mallconfigdata.getIsComment());
                mc.setIsAllowChangeMobile(mallconfigdata.getIsAllowChangeMobile());
                mc.setIsRegVerifiCode(mallconfigdata.getIsRegVerifiCode());
                mallConfigRepo.insert(mc);
            }
            
//            // 缓存配置
//            try {
//                Boolean isRegVerifiCode = mallconfigdata.getIsRegVerifiCode();
//                commonCache.set(mallconfigdata.getMallID(), CommonCacheEnum.IsRegVerifiCode,
//                        String.valueOf(isRegVerifiCode != null ? isRegVerifiCode : false));
//            } catch (Exception e) {
//                logger.warn("缓存设置失败: ", e);
//            }
            
            // MallCardSetting
            MallCardSettingDTO mallcardsettingdata = JSON.parseObject(formotherdata, MallCardSettingDTO.class);

            // 根据 CRMType 设置 IsThirdCRM
            Integer crmType = mallcardsettingdata.getCrmType();
            if (crmType != null && (crmType == 2 || crmType == 4 || crmType == 5)) {
                mallcardsettingdata.setIsThirdCRM(true);
            } else {
                mallcardsettingdata.setIsThirdCRM(false);
            }

            MallCardSetting mallcardsetting = mallCardSettingRepo.findByMallID(mallcardsettingdata.getMallID());

            if (mallcardsetting != null) {
                mallcardsetting.setHaveAppPassword(mallcardsettingdata.getHaveAppPassword());
                mallcardsetting.setRegisterSuccessTip(mallcardsettingdata.getRegisterSuccessTip());
                mallcardsetting.setOpenSuccsessTip(mallcardsettingdata.getOpenSuccsessTip());
                mallcardsetting.setCardUseDesc(mallcardsettingdata.getCardUseDesc());
                mallcardsetting.setIsDefaultUserAgreementContent(mallcardsettingdata.getIsDefaultUserAgreementContent());
                mallcardsetting.setUserAgreementContent(userAgreementContent);
                mallcardsetting.setUserAgreementVersion(mallcardsettingdata.getUserAgreementVersion());
                mallcardsetting.setUserAgreementDiyDesc(userAgreementDiyDesc);
                mallcardsetting.setUseRegDesc(mallcardsettingdata.getUseRegDesc());
                mallcardsetting.setIsUserAccountLogout(mallcardsettingdata.getIsUserAccountLogout());
                mallcardsetting.setUpdateTime(LocalDateTime.now());
                mallcardsetting.setUpdator(getCurrentUserName());
                mallcardsetting.setUpdatorID(getCurrentUserId());
                mallCardSettingRepo.update(mallcardsetting.getId(), mallcardsetting);
            } else {
                // 创建新记录
                MallCardSetting mcs = new MallCardSetting();
                mcs.setMallID(mallcardsettingdata.getMallID());
                mcs.setHaveAppPassword(mallcardsettingdata.getHaveAppPassword());
                mcs.setRegisterSuccessTip(mallcardsettingdata.getRegisterSuccessTip());
                mcs.setOpenSuccsessTip(mallcardsettingdata.getOpenSuccsessTip());
                mcs.setCardUseDesc(mallcardsettingdata.getCardUseDesc());
                mcs.setIsDefaultUserAgreementContent(mallcardsettingdata.getIsDefaultUserAgreementContent());
                mcs.setUserAgreementContent(userAgreementContent);
                mcs.setUserAgreementVersion(mallcardsettingdata.getUserAgreementVersion());
                mcs.setUserAgreementDiyDesc(userAgreementDiyDesc);
                mcs.setUseRegDesc(mallcardsettingdata.getUseRegDesc());
                mcs.setIsUserAccountLogout(mallcardsettingdata.getIsUserAccountLogout());
                mcs.setUpdateTime(LocalDateTime.now());
                mcs.setUpdator(getCurrentUserName());
                mcs.setUpdatorID(getCurrentUserId());
                mallCardSettingRepo.insert(mcs);
            }

            // 清空城市缓存
            ServiceConfig.setCityList(null);

            // 修改维保基础数据
            try {
                maintenanceBiz.modifyByMallID(mall.getId(), mall.getName(), mall.getCity(), mall.getAddress());
            } catch (Exception e) {
                logger.warn("修改维保数据失败: ", e);
            }

            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("BasicSettingEdit error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 高级配置 ====================

    /**
     * 高级配置页面
     */
    @GetMapping("MallConfig")
    @Operation(summary = "高级配置")
    public ApiResponse<MallConfigResponse> mallConfig(@RequestParam(value = "mallID", required = false) Long mallID) {
        try {
            MallConfigResponse response = new MallConfigResponse();

            if (mallID != null && mallID > 0) {
                MallConfig mallconfig = mallConfigRepo.findByMallID(mallID);
                if (mallconfig != null && (mallconfig.getProductPackageCode() == null || mallconfig.getProductPackageCode().isEmpty())) {
                    mallconfig.setProductPackageCode("mallcooStandard");
                }
                response.setMallConfig(MallConfigMapper.INSTANCE.toDto(mallconfig));
                response.setMid(mallID);

                MallCardSetting mallcardsetting = mallCardSettingRepo.findByMallID(mallID);
                response.setMallCardSetting(MallCardSettingMapper.INSTANCE.toDto(mallcardsetting));
            }

            List<ProductModule> productmodulelist = productModuleRepo.findAll();
            response.setProductmodulelist(ProductModuleMapper.INSTANCE.toDtoList(productmodulelist));

            List<ProductPackage> productPackageList = productPackageRepo.findAll();
            response.setProductPackageList(ProductPackageMapper.INSTANCE.toDtoList(productPackageList));

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("MallConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存高级配置
     */
    @PostMapping("PostMallConfig")
    @Operation(summary = "保存高级配置")
    public ApiResponse<Boolean> postMallConfig(
            @RequestParam(value = "productModuleCodeList", required = false) String productModuleCodeList,
            @RequestParam(value = "formDataCard", required = false) String formDataCard,
            @RequestParam(value = "isChangeAccount", required = false) Boolean isChangeAccount,
            @RequestParam(value = "IsUseBlockMap", required = false) Boolean isUseBlockMap,
            @RequestParam(value = "crmSnsTypeList", required = false) String crmSnsTypeList,
            @RequestParam(value = "thirdMap", required = false) String thirdMap,
            @RequestParam(value = "liteAppPluginVersion", required = false) String liteAppPluginVersion,
            @RequestParam(value = "liteAppPluginAppID", required = false) String liteAppPluginAppID,
            @RequestParam(value = "liteAppPluginUrl", required = false) String liteAppPluginUrl,
            @RequestParam(value = "productPackageID", required = false) Long productPackageID,
            @RequestParam(value = "productPackageCode", required = false) String productPackageCode,
            @RequestParam(value = "isInternationalMobileNumber", required = false) Boolean isInternationalMobileNumber,
            @RequestParam(value = "mobileCodeList", required = false) String mobileCodeList,
            @RequestParam(value = "aliPaySnsTypeList", required = false) List<Integer> aliPaySnsTypeList,
            @RequestParam(value = "faceBaseVendorType", required = false) Integer faceBaseVendorType,
            @RequestParam(value = "oauthlogin", required = false) List<Integer> oauthlogin) {
        try {
            MallCardSettingDTO mallcardsettingdata = JSON.parseObject(formDataCard, MallCardSettingDTO.class);

            // 设置CRM类型
            Integer crmType = mallcardsettingdata.getCrmType();
            if (crmType != null && (crmType == 2 || crmType == 4 || crmType == 5)) {
                mallcardsettingdata.setIsThirdCRM(true);
            } else {
                mallcardsettingdata.setIsThirdCRM(false);
            }

            // 保存或更新会员卡设置
            MallCardSetting mallcardsetting = mallCardSettingRepo.findByMallID(mallcardsettingdata.getMallID());
            if (mallcardsetting != null) {
                mallcardsetting.setIsThirdCRM(mallcardsettingdata.getIsThirdCRM());
                mallcardsetting.setIsOpenCard(mallcardsettingdata.getIsOpenCard());
                mallcardsetting.setIsBingMallCard(mallcardsettingdata.getIsBingMallCard());
                mallcardsetting.setIsChangeMallCard(mallcardsettingdata.getIsChangeMallCard());
                mallcardsetting.setIsRegisterOpenCard(mallcardsettingdata.getIsRegisterOpenCard());
                mallcardsetting.setIsWXOpenCard(mallcardsettingdata.getIsWXOpenCard());
                mallcardsetting.setIsWXCreatUser(mallcardsettingdata.getIsWXCreatUser());
                mallcardsetting.setBindSearchType(mallcardsettingdata.getBindSearchType());
                mallcardsetting.setCrmType(mallcardsettingdata.getCrmType());
                mallcardsetting.setUpdateTime(LocalDateTime.now());
                mallcardsetting.setUpdator(getCurrentUserName());
                mallcardsetting.setUpdatorID(getCurrentUserId());
                mallCardSettingRepo.update(mallcardsetting.getId(), mallcardsetting);
            } else {
                MallCardSetting mcs = new MallCardSetting();
                mcs.setMallID(mallcardsettingdata.getMallID());
                mcs.setIsThirdCRM(mallcardsettingdata.getIsThirdCRM());
                mcs.setCrmType(mallcardsettingdata.getCrmType());
                mcs.setIsOpenCard(mallcardsettingdata.getIsOpenCard());
                mcs.setIsBingMallCard(mallcardsettingdata.getIsBingMallCard());
                mcs.setIsChangeMallCard(mallcardsettingdata.getIsChangeMallCard());
                mcs.setIsRegisterOpenCard(mallcardsettingdata.getIsRegisterOpenCard());
                mcs.setIsWXCreatUser(mallcardsettingdata.getIsWXCreatUser());
                mcs.setIsWXOpenCard(mallcardsettingdata.getIsWXOpenCard());
                mcs.setBindSearchType(mallcardsettingdata.getBindSearchType());
                mcs.setUpdateTime(LocalDateTime.now());
                mcs.setUpdator(getCurrentUserName());
                mcs.setUpdatorID(getCurrentUserId());
                mallCardSettingRepo.insert(mcs);
            }
            
            // 缓存配置
//            cacheUserCenterConfig(mallcardsettingdata);
//            commonCache.set(mallcardsettingdata.getMallID(), CommonCacheEnum.GetProductPackage, productPackageCode);
//
            // 保存或更新商场配置
            MallConfig mallconfig = mallConfigRepo.findByMallID(mallcardsettingdata.getMallID());
            boolean isAliPay = false;
            
            List<ProductModule> productmodulelist = productModuleRepo.findAll();
            
            if (mallconfig != null) {
                updateExistingMallConfig(mallconfig, productModuleCodeList, productmodulelist,
                        isChangeAccount, isUseBlockMap, productPackageID, productPackageCode,
                        crmSnsTypeList, aliPaySnsTypeList, isInternationalMobileNumber,
                        mobileCodeList, faceBaseVendorType, oauthlogin, thirdMap,
                        liteAppPluginVersion, liteAppPluginAppID, liteAppPluginUrl);
                mallconfig.setUpdator(getCurrentUserName());
                mallconfig.setUpdatorID(getCurrentUserId());
                 mallConfigRepo.update(mallconfig);  // 已通过 updateExistingMallConfig 更新
            } else {
                MallConfig mc = createNewMallConfig(mallcardsettingdata.getMallID(), productModuleCodeList,
                        productmodulelist, isChangeAccount, isUseBlockMap, productPackageID, productPackageCode,
                        crmSnsTypeList, aliPaySnsTypeList, isInternationalMobileNumber,
                        mobileCodeList, faceBaseVendorType, oauthlogin, thirdMap,
                        liteAppPluginVersion, liteAppPluginAppID, liteAppPluginUrl);
                mallConfigRepo.insert(mc);
            }
            
            // 支付宝订阅
            if (isAliPay) {
                AliRequest req = new AliRequest();
                req.setMallId(mallcardsettingdata.getMallID());
                ResultVO<AliResponseModel> result = opClient.tradeInfoSubscribe(req);

                if (result.code != 1 && result.data.getAliCode() != 40004) {
                    return ApiResponse.fail(result.msg);
                }
                
                if (result.code != 1 && result.data != null ) {
                    mallConfigRepo.updateKouBeiOrderFlow(mallcardsettingdata.getMallID(), result.data.getBody(), getCurrentUserName(), getCurrentUserId());
                }
            }
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("PostMallConfig error: ", e);
                return ApiResponse.fail("发生错误，请重试！" + e.getMessage());
        }
    }

    /**
     * 手机区号列表
     */
    @PostMapping("MobileCodeList")
    @Operation(summary = "手机区号列表")
    public ApiResponse<MobileCodeListResponse> mobileCodeList(@RequestParam(value = "mallID", defaultValue = "0") Long mallID) {
        try {
            String myMobileCodes = "";
            if (mallID <= 0) {
                mallID = getCurrentMallId();
            }
            
            List<InternationalMobileCode> list = internationalMobileCodeRepo.getList(new Query());
            MallConfig mallconfig = mallConfigRepo.findByMallID(mallID);
            
            if (mallconfig != null && mallconfig.getInternationalMobileIDList() != null 
                    && !mallconfig.getInternationalMobileIDList().isEmpty()) {
                myMobileCodes = mallconfig.getInternationalMobileIDList().stream()
                        .map(String::valueOf)
                        .collect(Collectors.joining(","));
            }
            
            if (myMobileCodes.isEmpty()) {
                myMobileCodes = "37";
            }
            
            MobileCodeListResponse response = new MobileCodeListResponse();
            response.setData(ModelConverter.convertList(list,InternationalMobileCodeDto.class));
            response.setSelData(myMobileCodes);
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("MobileCodeList error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 街区配置 ====================

    /**
     * 街区配置
     */
    @GetMapping("BlockConfig")
    @Operation(summary = "街区配置")
    public ApiResponse<BlockConfigResponse> blockConfig(@RequestParam("mallID") Long mallID) {
        try {
            BlockConfigResponse response = new BlockConfigResponse();
            Mall mallOpt = mallRepo.findById(mallID);
            if (mallOpt != null) {
                response.setMall(MallMapper.INSTANCE.toDto(mallOpt));
            }
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("BlockConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存街区配置
     */
    @PostMapping("EditBlockList")
    @Operation(summary = "保存街区配置")
    public ApiResponse<Boolean> editBlockList(
            @RequestParam("mallID") Long mallID,
            @RequestParam("blockdata") String blockdata) {
        try {
            Mall mallOpt = mallRepo.findById(mallID);
            if (mallOpt ==null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }
            
            Mall mall = mallOpt;
            List<Block> newBlockList = new ArrayList<>();
            
            if (blockdata != null && !blockdata.isEmpty()) {
                List<Block> blockList = JSON.parseObject(blockdata, new TypeReference<List<Block>>() {});
                
                if (blockList == null) {
                    return ApiResponse.fail("请按正确格式填写街区信息，街区ID必须是整数");
                }
                
                // 查ID重复
                long distinctCount = blockList.stream().mapToLong(Block::getId).distinct().count();
                if (distinctCount < blockList.size()) {
                    return ApiResponse.fail("街区ID不得重复");
                }
                
                // 查名称重复
                long nameDistinctCount = blockList.stream().map(Block::getName).distinct().count();
                if (nameDistinctCount < blockList.size()) {
                    return ApiResponse.fail("街区名称不得重复");
                }
                
                for (Block block : blockList) {
                    if (mall.getBlockList() != null) {
                        Optional<Block> existingBlock = mall.getBlockList().stream()
                                .filter(b -> b.getId().equals(block.getId()))
                                .findFirst();
                        if (existingBlock.isPresent()) {
                            block.setFloorList(existingBlock.get().getFloorList());
                        }
                    }
                    newBlockList.add(block);
                }
            }
            
            mall.setBlockList(newBlockList);
            mall.setUpdateTime(LocalDateTime.now());
            mall.setUpdatorID(getCurrentUserId());
            mall.setUpdator(getCurrentUserName());
            mallRepo.save(mall);
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("EditBlockList error: ", e);
            return ApiResponse.fail("街区ID必须是整数");
        }
    }

    /**
     * 街区楼层配置
     */
    @GetMapping("BlockFloorConfig")
    @Operation(summary = "街区楼层配置")
    public ApiResponse<BlockFloorConfigResponse> blockFloorConfig(@RequestParam("mallID") Long mallID) {
        try {
            Mall mallOpt = mallRepo.findById(mallID);
            BlockFloorConfigResponse response = new BlockFloorConfigResponse();
            response.setMall(MallMapper.INSTANCE.toDto(mallOpt));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("BlockFloorConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存街区楼层配置
     */
    @PostMapping("EditBlockFloorList")
    @Operation(summary = "保存街区楼层配置")
    public ApiResponse<Boolean> editBlockFloorList(
            @RequestParam("mallID") Long mallID,
            @RequestParam("blockID") Integer blockID,
            @RequestParam("floordata") String floordata) {
        try {
            Mall mallOpt = mallRepo.findById(mallID);
            if (mallOpt ==null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }
            
            Mall mall = mallOpt;
            
            if (floordata != null && !floordata.isEmpty()) {
                List<Floor> floorList = JSON.parseObject(floordata, new TypeReference<List<Floor>>() {});
                
                if (floorList == null) {
                    return ApiResponse.fail("请按正确格式填写楼层信息");
                }
                
                // 查名称重复
                long nameDistinctCount = floorList.stream().map(Floor::getName).distinct().count();
                if (nameDistinctCount < floorList.size()) {
                    return ApiResponse.fail("楼层不得重复");
                }
                
                Optional<Block> mallBlock = mall.getBlockList().stream()
                        .filter(b -> b.getId().equals(blockID))
                        .findFirst();
                
                if (mallBlock.isPresent()) {
                    mallBlock.get().setFloorList(floorList);
                }
            } else {
                // 清空楼层
                if (mall.getBlockList() != null && !mall.getBlockList().isEmpty()) {
                    for (Block item : mall.getBlockList()) {
                        item.setFloorList(null);
                    }
                }
            }
            
            mallRepo.save(mall);
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("EditBlockFloorList error: ", e);
            return ApiResponse.fail("请按正确格式填写楼层信息");
        }
    }

    /**
     * 获取街区楼层
     */
    @PostMapping("GetBlockFloor")
    @Operation(summary = "获取街区楼层")
    public ApiResponse<BlockFloorResponse> getBlockFloor(
            @RequestParam("mallID") Long mallID,
            @RequestParam("blockID") Integer blockID) {
        try {
            Mall mallOpt = mallRepo.findById(mallID);
            if (mallOpt ==null) {
                return ApiResponse.fail("参数错误，不存在此商场");
            }
            
            Mall mall = mallOpt;
            Optional<Block> blockOpt = mall.getBlockList().stream()
                    .filter(b -> b.getId().equals(blockID))
                    .findFirst();
            
            if (!blockOpt.isPresent()) {
                return ApiResponse.fail("该商场不存在此街区");
            }
            
            List<Floor> floorList = blockOpt.get().getFloorList();
            if (floorList != null) {
                floorList.sort(Comparator.comparingInt(Floor::getId));
            }
            
            BlockFloorResponse response = new BlockFloorResponse();
            response.setFloorList(ModelConverter.convertList(floorList, FloorDto.class));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("GetBlockFloor error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 评论管理 ====================

    /**
     * 评论管理
     */
    @GetMapping("Comment")
    @Operation(summary = "评论管理")
    public ApiResponse<CommentResponse> comment(@RequestParam("mallID") Long mallID) {
        try {
            List<Shop> shopList = shopRepo.getShopListAsync(mallID);
            
            CommentResponse response = new CommentResponse();
            response.setShopList(ModelConverter.convertList(shopList, ShopSimpleDto.class));
            response.setMallID(mallID);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("Comment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 评论列表
     */
    @RequestMapping(value = "CommentListView", method = {RequestMethod.GET, RequestMethod.POST})
    @Operation(summary = "评论列表")
    public ApiResponse<Pager<CommentDTO>> commentListView(
            @RequestParam(value = "mallId", required = false) Long mallId,
            @RequestParam(value = "type", required = false) Integer type,
            @RequestParam(value = "rid", required = false) Long rid,
            @RequestParam(value = "status", required = false) Integer status,
            @RequestParam(value = "beginTime", required = false) LocalDateTime beginTime,
            @RequestParam(value = "endTime", required = false) LocalDateTime endTime,
            @RequestParam(value = "isReply", required = false) Boolean isReply,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            CommentType commentType = type != null ? CommonEnum.getEnum(type, CommentType.class) : null;
            List<Comment> list = commentRepo.pageByConditions(mallId, commentType, rid, null, status, beginTime, endTime, isReply, pageIndex, pageSize);
            long count = commentRepo.countByConditions(mallId, commentType, rid, null, status, beginTime, endTime, isReply);
            
            // 使用Pager包装
            List<CommentDTO> dtoList = CommentMapper.INSTANCE.toDtoList(list);
            Pager<CommentDTO> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("CommentListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 对话列表
     */
    @PostMapping("DialogListView")
    @Operation(summary = "对话列表")
    public ApiResponse<Pager<CommentDTO>> dialogListView(
            @RequestParam("type") Integer type,
            @RequestParam("rid") Long rid,
            @RequestParam("uid") Long uid,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            CommentType commentType = type != null ? CommonEnum.getEnum(type, CommentType.class) : null;
            List<Comment> list = commentRepo.pageByConditions(null, commentType, rid, uid, 0, null, null, null, pageIndex, pageSize);
            long count = commentRepo.countByConditions(null, commentType, rid, uid, 0, null, null, null);
            
            // 使用Pager包装
            List<CommentDTO> dtoList = CommentMapper.INSTANCE.toDtoList(list);
            Pager<CommentDTO> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("DialogListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量回复评论
     */
    @PostMapping("BatchReplyComment")
    @Operation(summary = "批量回复评论")
    public ApiResponse<Boolean> batchReplyComment(
            @RequestParam("id") String id,
            @RequestParam("replyContent") String replyContent) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                for (String item : idList) {
                    long commentId = Long.parseLong(item);
                    if (commentId > 0) {
                        Comment comment = commentRepo.getById(commentId);
                        if (comment != null) {
                            comment.setIsReply(true);
                            comment.setReplyContent(replyContent);
                            comment.setReplyTime(LocalDateTime.now());
                            comment.setReplyUserID(getCurrentUserId());
                            comment.setReplyUser(getCurrentUserName());
                            commentRepo.updateReply(commentId, replyContent, getCurrentUserId(), getCurrentUserName());
                            flag = true;
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchReplyComment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量删除评论
     */
    @PostMapping("BatchDeleteComment")
    @Operation(summary = "批量删除评论")
    public ApiResponse<Boolean> batchDeleteComment(@RequestParam("id") String id) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                for (String item : idList) {
                    long commentId = Long.parseLong(item);
                    if (commentId > 0) {
                        Comment comment = commentRepo.getById(commentId);
                        if (comment !=null) {
                            commentRepo.deleteById(commentId, getCurrentUserName(), getCurrentUserId());
                            flag = true;
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchDeleteComment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量显示评论
     */
    @PostMapping("BatchResumedShowsComment")
    @Operation(summary = "批量显示评论")
    public ApiResponse<Boolean> batchResumedShowsComment(@RequestParam("id") String id) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                for (String item : idList) {
                    long commentId = Long.parseLong(item);
                    if (commentId > 0) {
                        Comment comment = commentRepo.getById(commentId);
                        if (comment != null) {
                            commentRepo.updateStatus(commentId, Status.Normal.getCode(), getCurrentUserName(), getCurrentUserId());
                            flag = true;
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchResumedShowsComment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 恢复显示评论
     */
    @PostMapping("ResumedShowsComment")
    @Operation(summary = "恢复显示评论")
    public ApiResponse<Boolean> resumedShowsComment(@RequestParam("id") Long id) {
        boolean flag = false;
        
        try {
            if (id > 0) {
                Comment comment = commentRepo.getById(id);
                if (comment !=null) {
                    commentRepo.updateStatus(id, Status.Normal.getCode(), getCurrentUserName(), getCurrentUserId());
                    flag = true;
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("ResumedShowsComment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 删除评论
     */
    @PostMapping("DeleteComment")
    @Operation(summary = "删除评论")
    public ApiResponse<Boolean> deleteComment(@RequestParam("id") Long id) {
        boolean flag = false;
        
        try {
            if (id > 0) {
                Comment comment = commentRepo.getById(id);
                if (comment !=null) {
                    commentRepo.deleteById(id, getCurrentUserName(), getCurrentUserId());
                    flag = true;
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("DeleteComment error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 反馈管理 ====================

    /**
     * 反馈管理列表
     */
    @GetMapping("MallQAList")
    @Operation(summary = "反馈管理")
    public ApiResponse<MallQAFastReplyInitResponse> mallQAList(@RequestParam("mallID") Long mallID) {
        try {
            List<MallQAFastReply> fastReplyList = mallQAFastReplyRepo.getList(mallID, 1, Integer.MAX_VALUE);
            MallQAFastReplyInitResponse response = new MallQAFastReplyInitResponse();
            response.setFastReplyList(MallQAFastReplyMapper.INSTANCE.toDtoList(fastReplyList));
            response.setMallID(mallID);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("MallQAList error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 反馈互动列表
     */
    @PostMapping("MallQAListView")
    @Operation(summary = "反馈互动列表")
    public ApiResponse<Pager<MallQADto>> mallQAListView(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam(value = "userKeyWord", required = false) String userKeyWord,
            @RequestParam(value = "beginTime", required = false) LocalDateTime beginTime,
            @RequestParam(value = "endTime", required = false) LocalDateTime endTime,
            @RequestParam(value = "isReply", required = false) Boolean isReply,
            @RequestParam("status") Integer status,
            @RequestParam("labDrop") Long labDrop,
            @RequestParam(value = "SourceType", defaultValue = "0") Integer sourceType,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            List<MallQA> list = mallQARepo.getList(mallID, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, sourceType, "", pageIndex, pageSize);
            long count = mallQARepo.getCount(mallID, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, sourceType, "");
            
            // 使用Pager包装分页数据
            List<MallQADto> dtoList = MallQAMapper.INSTANCE.toDtoList(list);
            Pager<MallQADto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("MallQAListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 添加反馈
     */
    @PostMapping("AddFeedback")
    @Operation(summary = "添加反馈")
    public ApiResponse<AddFeedbackResponse> addFeedback(
            @RequestParam(value = "mallId", required = false) Long mallId,
            @RequestParam("content") String content,
            @RequestParam(value = "phonNumber", defaultValue = "") String phonNumber,
            @RequestParam(value = "callName", defaultValue = "") String callName) {
        try {
            if (mallId == null || mallId <= 0) {
                mallId = getCurrentMallId();
            }
            if (content == null || content.isEmpty()) {
                AddFeedbackResponse response = new AddFeedbackResponse();
                response.setCode(-1);
                response.setMsg("内容不能为空");
                return ApiResponse.success(response);
            }
            
            MallQA mallQARequest = new MallQA();
            
            // 获取会员信息
            GetUserRequest reqUser = new GetUserRequest();
            reqUser.setMallID(mallId);
            reqUser.setMobile(phonNumber);
            ResultVO<UserModel> userResult = clientUserService.getUser(reqUser);
            
            // 获取会员卡信息
            GetMallCardRequest reqMallCard = new GetMallCardRequest();
            reqMallCard.setMallID(mallId);
            reqMallCard.setMobile(phonNumber);
            ResultVO<MallCardModel> resMallCard = clientUserService.getMallCard(reqMallCard);
            
            if (userResult.code == 1 && userResult.data != null) {
                mallQARequest.setUid(userResult.data.getID());
                mallQARequest.setUserNickName(userResult.data.getNickName());
                mallQARequest.setUserPhoto(userResult.data.getAvatar());
            } else {
                mallQARequest.setUid(0L);
                mallQARequest.setUserNickName("");
                mallQARequest.setUserPhoto("");
            }
            
            if (resMallCard.code == 1 && resMallCard.data != null) {
                mallQARequest.setUserCardNo(resMallCard.data.getCardNo());
            } else {
                mallQARequest.setUserCardNo("");
            }
            
            mallQARequest.setUserMobile(phonNumber);
            mallQARequest.setMallID(mallId);
            mallQARequest.setUserName(callName);
            mallQARequest.setContent(content);
            mallQARequest.setPhotoList(null);
            mallQARequest.setSourceType(2);
            mallQARequest.setCreateTime(LocalDateTime.now());
            mallQARequest.setStatus(Status.Normal.getCode());
            mallQARequest.setIsReply(false);
            mallQARequest.setIsRead(true);
            
            mallQARepo.insert(mallQARequest);
            AddFeedbackResponse response = new AddFeedbackResponse();
            response.setCode(1);
            response.setMsg("添加成功");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AddFeedback error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 添加回复
     */
    @PostMapping("AddMallQAAnswer")
    @Operation(summary = "添加回复")
    public ApiResponse<Boolean> addMallQAAnswer(@RequestParam("postData") String postData) {
        boolean flag = false;
        
        try {
            if (postData != null && !postData.isEmpty()) {
                MallQA model = JSON.parseObject(postData, MallQA.class);
                
                if (model.getId() > 0) {
                    MallQA mallQA = mallQARepo.findById(model.getId());
                    if (mallQA != null) {
                        mallQA.setIsRead(false);
                        mallQA.setIsReply(true);
                        mallQA.setReContent(model.getReContent());
                        mallQA.setRePhotoList(model.getRePhotoList());
                        mallQA.setReTime(LocalDateTime.now());
                        mallQA.setReUserID(getCurrentUserId());
                        mallQA.setReUserName(getCurrentUserName());
                        mallQARepo.update(mallQA);
                        flag = true;

                        // 发消息推送
                        sendFeedbackMessage(mallQA);
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("AddMallQAAnswer error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 删除反馈
     */
    @PostMapping("DeleteMallQA")
    @Operation(summary = "删除反馈")
    public ApiResponse<Boolean> deleteMallQA(@RequestParam("id") Long id) {
        boolean flag = false;
        
        try {
            if (id > 0) {
                MallQA mallQA = mallQARepo.findById(id);
                if (mallQA != null) {
                    mallQA.setStatus(Status.Deleted.getCode());
                    mallQA.setUpdateTime(LocalDateTime.now());
                    mallQA.setUpdatorID(getCurrentUserId());
                    mallQA.setUpdator(getCurrentUserName());
                    mallQARepo.updateStatus(id, Status.Deleted.getCode(), getCurrentUserId(), getCurrentUserName());
                    flag = true;
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("DeleteMallQA error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 显示反馈
     */
    @PostMapping("ResumedShowsMallQA")
    @Operation(summary = "显示反馈")
    public ApiResponse<Boolean> resumedShowsMallQA(@RequestParam("id") Long id) {
        boolean flag = false;
        
        try {
            if (id > 0) {
                MallQA mallQA = mallQARepo.findById(id);
                if (mallQA != null) {
                    mallQARepo.updateStatus(id, Status.Normal.getCode(), getCurrentUserId(), getCurrentUserName());
                    flag = true;
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("ResumedShowsMallQA error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量回复反馈
     */
    @PostMapping("BatchReplyMallQA")
    @Operation(summary = "批量回复反馈")
    public ApiResponse<Boolean> batchReplyMallQA(
            @RequestParam(value = "id", required = false) String id,
            @RequestParam(value = "ReContent", required = false) String reContent,
            @RequestParam(value = "rePhotoList", required = false) String rePhotoList) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                List<Photo> rPList = JSON.parseArray(rePhotoList, Photo.class);
                
                for (String item : idList) {
                    long qaId = Long.parseLong(item);
                    if (qaId > 0) {
                        MallQA mallQA = mallQARepo.findById(qaId);
                        if (mallQA != null) {
                            mallQA.setIsRead(false);
                            mallQA.setIsReply(true);
                            mallQA.setReContent(reContent);
                            mallQA.setRePhotoList(rPList);
                            mallQA.setReTime(LocalDateTime.now());
                            mallQA.setReUserID(getCurrentUserId());
                            mallQA.setReUserName(getCurrentUserName());
                            mallQARepo.update(mallQA);
                            flag = true;

                            // 发消息推送
                            sendFeedbackMessage(mallQA);
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchReplyMallQA error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量显示反馈
     */
    @PostMapping("BatchResumedShowsMallQA")
    @Operation(summary = "批量显示反馈")
    public ApiResponse<Boolean> batchResumedShowsMallQA(@RequestParam("id") String id) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                for (String item : idList) {
                    long qaId = Long.parseLong(item);
                    if (qaId > 0) {
                        MallQA mallQA = mallQARepo.findById(qaId);
                        if (mallQA != null) {
                            mallQARepo.updateStatus(qaId, Status.Normal.getCode(), getCurrentUserId(), getCurrentUserName());
                            flag = true;
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchResumedShowsMallQA error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量删除反馈
     */
    @PostMapping("BatchDeleteMallQA")
    @Operation(summary = "批量删除反馈")
    public ApiResponse<Boolean> batchDeleteMallQA(@RequestParam("id") String id) {
        boolean flag = false;
        
        try {
            String[] idList = id.split(";");
            if (idList.length > 0) {
                for (String item : idList) {
                    long qaId = Long.parseLong(item);
                    if (qaId > 0) {
                        MallQA mallQA = mallQARepo.findById(qaId);
                        if (mallQA != null) {
                            mallQARepo.updateStatus(qaId, Status.Deleted.getCode(), getCurrentUserId(), getCurrentUserName());
                            flag = true;
                        }
                    }
                }
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("BatchDeleteMallQA error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 评论回复
     */
    @PostMapping("CommentReply")
    @Operation(summary = "评论回复")
    public ApiResponse<OperationResponse> commentReply(@RequestParam("postData") String postData) {
        try {
            CommentReplyRequest request = JsonUtil.string2Obj(postData, CommentReplyRequest.class);
            if (request == null) {
                return ApiResponse.success(OperationResponse.fail("参数解析失败"));
            }

            Long commentId = request.getId();
            String replyContent = request.getReplyContent();

            Comment comment = commentRepo.getById(commentId);
            if (comment == null) {
                return ApiResponse.success(OperationResponse.fail("评论不存在"));
            }

            comment.setReplyContent(replyContent);
            comment.setReplyTime(LocalDateTime.now());
            comment.setReplyUserID(getCurrentUserId());
            comment.setReplyUser(getCurrentUserName());
            comment.setIsReply(true);

            commentRepo.updateReply(commentId, replyContent, getCurrentUserId(), getCurrentUserName());

            return ApiResponse.success(OperationResponse.success("回复成功"));
        } catch (Exception e) {
            logger.error("CommentReply error: ", e);
            return ApiResponse.success(OperationResponse.fail(e.getMessage()));
        }
    }

    // ==================== 快捷回复 ====================

    /**
     * 快捷回复列表
     */
    @GetMapping("MallQAFastReplyList")
    @Operation(summary = "快捷回复列表")
    public ApiResponse<MallQAFastReplyInitResponse> mallQAFastReplyList(@RequestParam("mallID") Long mallID) {
        MallQAFastReplyInitResponse response = new MallQAFastReplyInitResponse();
        response.setMallID(mallID);
        return ApiResponse.success(response);
    }

    /**
     * 快捷回复列表视图
     */
    @PostMapping("MallQAFastReplyListView")
    @Operation(summary = "快捷回复列表视图")
    public ApiResponse<Pager<MallQAFastReplyDto>> mallQAFastReplyListView(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            List<MallQAFastReply> list = mallQAFastReplyRepo.getList(mallID, pageIndex, pageSize);
            long count = mallQAFastReplyRepo.getCount(mallID);
            
            // 使用Pager包装分页数据
            List<MallQAFastReplyDto> dtoList = MallQAFastReplyMapper.INSTANCE.toDtoList(list);
            Pager<MallQAFastReplyDto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("MallQAFastReplyListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 新增/编辑快捷回复
     */
    @PostMapping("DoEditMallQAFastReply")
    @Operation(summary = "新增/编辑快捷回复")
    public ApiResponse<Boolean> doEditMallQAFastReply(@RequestParam("postData") String postData) {
        if (StringUtils.isEmpty(postData)) {
            return ApiResponse.fail("参数不能为空");
        }
        // 先转换为DTO
        MallQAFastReplyRequest request = JSON.parseObject(postData, MallQAFastReplyRequest.class);
        if (request == null) {
            return ApiResponse.fail("参数解析失败");
        }
        // 通过Mapper转换为Entity
        MallQAFastReply model = MallQAFastReplyMapper.INSTANCE.toEntity(request);

        try {
            boolean flag = false;

            // 查名称是否重复
            MallQAFastReply existingReply = mallQAFastReplyRepo.findByMallIdAndNameAndNotId(
                    model.getMallID(), model.getName(), model.getId());
            if (existingReply != null) {
                return ApiResponse.fail("回复名称已存在");
            }

            if (model.getId() != null && model.getId() > 0) {
                // 编辑 - 使用 update 方法更新指定字段
                mallQAFastReplyRepo.update(model.getId(), model.getName(), model.getContent(),
                        getCurrentUserId(), getCurrentUserName());
                flag = true;
            } else {
                // 新增 - 使用 insert 方法
                model.setCreatorID(getCurrentUserId());
                model.setCreator(getCurrentUserName());
                mallQAFastReplyRepo.insert(model);
                flag = true;
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("DoEditMallQAFastReply error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 查快捷回复名称是否存在
     */
    @GetMapping("CheckReplyNameIsExist")
    @Operation(summary = "查快捷回复名称是否存在")
    public ApiResponse<CheckReplyNameExistResponse> checkReplyNameIsExist(
            @RequestParam("id") Long id,
            @RequestParam(value = "mallId",required = false) Long mallId,
            @RequestParam("name") String name) {
        try{
            CheckReplyNameExistResponse response = new CheckReplyNameExistResponse();
            if (name != null && !name.isEmpty()) {
                MallQAFastReply model = mallQAFastReplyRepo.findByMallIdAndNameAndNotId(mallId, name, id);
                if (model != null) {
                    response.setSuccess(false);
                    response.setErr("回复名称已存在");
                    return ApiResponse.success(response);
                }
            }
            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("CheckReplyNameIsExist error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 删除快捷回复
     */
    @PostMapping("DoDelMallQAFastReply")
    @Operation(summary = "删除快捷回复")
    public ApiResponse<Boolean> doDelMallQAFastReply(
            @RequestParam("id") Long id,
            @RequestParam("mallId") Long mallId) {
        boolean flag = false;
        
        try {
            if (id > 0) {
                mallQAFastReplyRepo.deleteById(id, getCurrentUserId(), getCurrentUserName());
                flag = true;
            }
            return ApiResponse.success(flag);
        } catch (Exception e) {
            logger.error("DoDelMallQAFastReply error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 标签管理 ====================

    /**
     * 获取有标签的列表
     */
    @PostMapping("GetLabAll")
    @Operation(summary = "获取有标签的列表")
    public ApiResponse<LabAllResponse> getLabAll(@RequestParam("MallID") Long mallID) {
        try {
            if (mallID <= 0 ) {
                return ApiResponse.fail("参数异常");
            }
            List<MallLable> list = mallLableRepo.getListAll(mallID);
            LabAllResponse response = new LabAllResponse();
            response.setData(MallLableMapper.INSTANCE.toDtoList(list));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("GetLabAll error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存标签操作
     */
    @PostMapping("LabSaveOperation")
    @Operation(summary = "保存标签操作")
    public ApiResponse<Boolean> labSaveOperation(
            @RequestParam(value = "labNam", required = false) String labNam,
            @RequestParam("mallId") Long mallId,
            @RequestParam(value = "labRecovery", required = false) String labRecovery,
            @RequestParam(value = "delId", required = false) String delId) {
        try {
            if (mallId <= 0 || !mallId.equals(getCurrentMallId())) {
                return ApiResponse.fail("参数异常");
            }
            
            List<String> labNameList = labNam != null && !labNam.isEmpty() ? 
                    Arrays.asList(labNam.split(",")) : null;
            List<String> labRecoveryList = labRecovery != null && !labRecovery.isEmpty() ? 
                    Arrays.asList(labRecovery.split(",")) : null;
            List<String> delIdList = delId != null && !delId.isEmpty() ? 
                    Arrays.asList(delId.split(",")) : null;
            
            // 添加标签
            if (labNameList != null && !labNameList.isEmpty()) {
                for (String item : labNameList) {
                    List<MallLable> labs = mallLableRepo.getByName(item, mallId, true);
                    if (!labs.isEmpty()) {
                        return ApiResponse.fail("[" + item + "]标签已经存在，请重新填写或者恢复");
                    }
                    MallLable model = new MallLable();
                    model.setCreateTime(LocalDateTime.now());
                    model.setLableName(item);
                    model.setMallID(mallId);
                    model.setUpdateTime(LocalDateTime.now());
                    model.setUpdatorID(getCurrentUserId());
                    mallLableRepo.insert(model);
                }
            }
            
            // 恢复标签
            if (labRecoveryList != null && !labRecoveryList.isEmpty()) {
                for (String item : labRecoveryList) {
                    mallLableRepo.updateStatus(Long.parseLong(item), Status.Normal, getCurrentUserId());
                }
            }
            
            // 删除标签
            if (delIdList != null && !delIdList.isEmpty()) {
                for (String item : delIdList) {
                    mallLableRepo.updateStatus(Long.parseLong(item), Status.Deleted, getCurrentUserId());
                }
            }
            
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("LabSaveOperation error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 打标签
     */
    @PostMapping("Labelled")
    @Operation(summary = "打标签")
    public ApiResponse<Boolean> labelled(
            @RequestParam("MallId") Long mallId,
            @RequestParam("contentId") Long contentId,
            @RequestParam(value = "Ids",required = false) List<Long> ids) {
        try {
            if (mallId <= 0 || contentId <= 0) {
                return ApiResponse.fail("参数错误");
            }
            mallQARepo.updateLableID(contentId, ids);
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("Labelled error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 批量打标签
     */
    @PostMapping("Labelleds")
    @Operation(summary = "批量打标签")
    public ApiResponse<Boolean> labelleds(
            @RequestParam("MallId") Long mallId,
            @RequestParam("contentId") List<Long> contentId,
            @RequestParam("Ids") List<Long> ids) {
        try {
            if (contentId == null || contentId.isEmpty()) {
                return ApiResponse.fail("没有选择操作的数据");
            }
            
            List<MallQA> listMallQA = mallQARepo.getInById(contentId);
            if (listMallQA == null || listMallQA.isEmpty()) {
                return ApiResponse.fail("数据不存在或者被别人删除");
            }
            
            for (MallQA item : listMallQA) {
                List<Long> listLab = item.getLableID() == null ? 
                        ids : unionLists(item.getLableID(), ids);
                mallQARepo.updateLableID(item.getId(), listLab);
            }
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("Labelleds error: ", e);
            return ApiResponse.fail("未知异常!");
        }
    }

    // ==================== 其他方法 ====================

    /**
     * 刷新首页汇总数据
     */
    @PostMapping("RefreshIndexSummary")
    @Operation(summary = "刷新首页汇总数据")
    public ApiResponse<Boolean> refreshIndexSummary(@RequestParam("mallId") Long mallId) {
        try {
            indexSummaryBusiness.removeCache(mallId);
            return ApiResponse.success(true);
        } catch (Exception e) {
            logger.error("RefreshIndexSummary error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 查询商场状态变更日志
     */
    @GetMapping("FindStatusLog")
    @Operation(summary = "查询商场状态变更日志")
    public ApiResponse<StatusLogResponse> findStatusLog(@RequestParam("mid") Long mid) {
        try {
            List<BzOperateLog> logList = bzOperateLogRepo.findByMallIDOrderByIdDesc(mid);
            StatusLogResponse response = new StatusLogResponse();
            response.setLogList(StatusLogMapper.INSTANCE.toDtoList(logList));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("FindStatusLog error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 查是否有权限
     */
    @PostMapping("IsHasPermission")
    @Operation(summary = "查是否有权限")
    public ApiResponse<PermissionCheckResponse> isHasPermission(@RequestParam("mallId") Long mallID) {
        try {
            boolean isHasPermission = false;
            boolean flag = false;

            if (!IndexFSMallIDList.isEmpty()) {
                List<Long> idList = Arrays.stream(IndexFSMallIDList.split(","))
                        .map(Long::parseLong)
                        .collect(Collectors.toList());
                flag = idList.contains(mallID);
                if (flag) {
                    PermissionCheckResponse response = new PermissionCheckResponse();
                    response.setIsHasPermission(false);
                    return ApiResponse.success(response);
                }
            }

            isHasPermission = hasPermission(Permission.MALL_INDEX_V2);
            PermissionCheckResponse response = new PermissionCheckResponse();
            response.setIsHasPermission(isHasPermission);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("IsHasPermission error: ", e);
            PermissionCheckResponse response = new PermissionCheckResponse();
            response.setIsHasPermission(false);
            return ApiResponse.success(response);
        }
    }

    /**
     * 商场商户标签列表
     */
    @GetMapping("MallTagListView")
    @Operation(summary = "商场商户标签列表")
    public ApiResponse<Pager<MallTagDto>> mallTagListView(
            @RequestParam(value = "mallId", required = false) Long mallId,
            @RequestParam(value = "groupId", required = false) Long groupId,
            @RequestParam(value = "keyword", required = false) String keyword,
            @RequestParam(value = "tagType", required = false) Integer tagType,
            @RequestParam(value = "businessType", required = false) Integer businessType,
            @RequestParam("hasCommon") boolean hasCommon,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            List<MallTag> list = mallTagRepo.getList(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            long count = mallTagRepo.getCount(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            
            // 使用Pager包装分页数据
            List<MallTagDto> dtoList = MallTagMapper.INSTANCE.toDtoList(list);
            Pager<MallTagDto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
            
            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("MallTagListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存标签
     */
    @PostMapping("SaveMallTag")
    @Operation(summary = "保存标签")
    public ApiResponse saveMallTag(
            @RequestParam(value = "id", required = false) Long id,
            @RequestParam("name") String name,
            @RequestParam("mallId") Long mallId) {
            return  mallTagRepo.save(id, name, mallId, getCurrentUserId(), getCurrentUserName());
    }

    /**
     * 删除标签
     */
    @PostMapping("DeleteMallTag")
    @Operation(summary = "删除标签")
    public ApiResponse<DeleteMallTagResponse> deleteMallTag(@RequestParam(value = "id", required = false) Long id) {
        try {
            boolean deleteResult = mallTagRepo.delete(id, getCurrentUserId(), getCurrentUserName());
            DeleteMallTagResponse response = new DeleteMallTagResponse();
            response.setM(1);
            response.setD(deleteResult);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("DeleteMallTag error: ", e);
            DeleteMallTagResponse response = new DeleteMallTagResponse();
            response.setM(-1);
            response.setD(false);
            return ApiResponse.success(response);
        }
    }

    // ==================== 私有辅助方法 ====================

    private String getWeixin(Long mallID) {
        String url = "";
        if (mallID > 0) {
            try {
                GetPerQrCodeForMallRequest req = new GetPerQrCodeForMallRequest();
                req.setMallID(mallID);
                ResultVO<QrCodeModel> res = opServiceClient.getPerQrCodeForMall(req);
                
                if (res != null && res.code == 1 && res.data != null) {
                    url = res.data.getQrCodeUrl();
                }
            } catch (Exception e) {
                logger.warn("GetWeixin error: ", e);
            }
        }
        return url;
    }

    private void updateMallToJava(Mall mall, Integer status, Integer onlineStatus) {
        UpdateMallRequest request = new UpdateMallRequest();
        request.setMallID(mall.getId());
        if (status != null) {
            request.setStatus(status);
        }
        if (onlineStatus != null) {
            request.setOnlineStatus(onlineStatus);
        }
        request.setUpdate(getCurrentUserName());
        request.setUpdateID(getCurrentUserId());
        pmsClient.updateMall(request);
    }

    private void updateMallBasicToJava(Mall mall, Region city) {
        UpdateMallRequest request = new UpdateMallRequest();
        request.setMallID(mall.getId());
        request.setAddress(mall.getAddress());
        request.setCity(mall.getCity());
        request.setCityID(mall.getCityID());
        request.setDistrict(mall.getDistrict());
        request.setDistrictID(mall.getDistrictID());
        request.setEnName(mall.getEnName());
        if (mall.getLocation() != null) {
            request.setLatitude(mall.getLocation().getLatitude());
            request.setLongitude(mall.getLocation().getLongitude());
        }
        request.setMallName(mall.getName());
        request.setProvince(mall.getProvince());
        request.setProvinceID(mall.getProvinceID());
        if (city != null) {
            request.setCityLevel(city.getCityLevel());
        }
        request.setUpdate(getCurrentUserName());
        request.setUpdateID(getCurrentUserId());
        //todo 销控
        pmsClient.updateMall(request);
    }

    private void cacheUserCenterConfig(MallCardSettingDTO setting) {
        UserCenterConfig cache = new UserCenterConfig();
        cache.setMallId(setting.getMallID());
        cache.setIsBingMallCard(setting.getIsBingMallCard());
        cache.setIsChangeMallCard(setting.getIsChangeMallCard());
        cache.setIsOpenCard(setting.getIsOpenCard());
        cache.setIsRegisterOpenCard(setting.getIsRegisterOpenCard());
        cache.setIsThirdCRM(setting.getIsThirdCRM());
        cache.setCrmType(setting.getCrmType());
        cache.setIsWXCreatUser(setting.getIsWXCreatUser());
        cache.setIsWXOpenCard(setting.getIsWXOpenCard());
        cache.setBindSearchType(setting.getBindSearchType());
        userCenterConfigCache.setUserCenterConfigV2(cache);
    }

    private void updateExistingMallConfig(MallConfig mallconfig, String productModuleCodeList,
            List<ProductModule> productmodulelist, Boolean isChangeAccount, Boolean isUseBlockMap,
            Long productPackageID, String productPackageCode, String crmSnsTypeList,
            List<Integer> aliPaySnsTypeList, Boolean isInternationalMobileNumber,
            String mobileCodeList, Integer faceBaseVendorType, List<Integer> oauthlogin,
            String thirdMap, String liteAppPluginVersion, String liteAppPluginAppID, 
            String liteAppPluginUrl) {
        
        if (productModuleCodeList != null && !productModuleCodeList.isEmpty()) {
            List<String> codelist = parseCodeList(productModuleCodeList);
            List<ProductModule> pmlist = productmodulelist.stream()
                    .filter(x -> codelist.contains(x.getModuleCode()) && !"ThirdMap".equals(x.getModuleCode()))
                    .collect(Collectors.toList());
            
            if (codelist.contains("ThirdMap")) {
                ProductModule thirdMapObj = productmodulelist.stream()
                        .filter(x -> "ThirdMap".equals(x.getModuleCode()))
                        .findFirst()
                        .orElse(null);
                if (thirdMapObj != null) {
                    thirdMapObj.setModelUrl(thirdMap);
                    pmlist.add(thirdMapObj);
                }
            }
            
            if (codelist.contains("BaseNavigate2.0")) {
                ProductModule thirdMapObj = productmodulelist.stream()
                        .filter(x -> "BaseNavigate2.0".equals(x.getModuleCode()))
                        .findFirst()
                        .orElse(null);
                if (thirdMapObj != null) {
                    thirdMapObj.setModelUrl(thirdMap);
                    thirdMapObj.setLiteAppPluginVersion(liteAppPluginVersion);
                    thirdMapObj.setLiteAppPluginAppID(liteAppPluginAppID);
                    thirdMapObj.setLiteAppPluginUrl(liteAppPluginUrl);
                    pmlist.add(thirdMapObj);
                }
            }
            
            mallconfig.setProductModuleList(pmlist);
        } else {
            mallconfig.setProductModuleList(null);
        }
        
        mallconfig.setIsChangeAccount(isChangeAccount);
        mallconfig.setIsUseBlockMap(isUseBlockMap);
        mallconfig.setProductPackageID(productPackageID);
        mallconfig.setProductPackageCode(productPackageCode);
        
        // CRM SNS类型
        if (crmSnsTypeList != null && !crmSnsTypeList.isEmpty() && !"[]".equals(crmSnsTypeList)) {
            List<SNSType> snsTypeList = parseSnsTypeList(crmSnsTypeList);
            List<Integer> collect = snsTypeList.stream().map(SNSType::getCode).collect(Collectors.toList());
            mallconfig.setCrmSNSTypeList(collect);
        } else {
            mallconfig.setCrmSNSTypeList(null);
        }
        
        mallconfig.setAliPaySNSTypeList(aliPaySnsTypeList);
        mallconfig.setIsInternationalMobileNumber(isInternationalMobileNumber);
        
        // 国际手机区号
        if (mobileCodeList != null && !mobileCodeList.isEmpty() && !"[]".equals(mobileCodeList)) {
            List<Long> mobileCodeIDList = parseMobileCodeList(mobileCodeList);
            mallconfig.setInternationalMobileIDList(mobileCodeIDList);
        } else {
            mallconfig.setInternationalMobileIDList(null);
        }
        
        mallconfig.setFaceBaseVendorType(faceBaseVendorType);
        mallconfig.setOauthLogin(oauthlogin);
    }

    private MallConfig createNewMallConfig(Long mallID, String productModuleCodeList,
            List<ProductModule> productmodulelist, Boolean isChangeAccount, Boolean isUseBlockMap,
            Long productPackageID, String productPackageCode, String crmSnsTypeList,
            List<Integer> aliPaySnsTypeList, Boolean isInternationalMobileNumber,
            String mobileCodeList, Integer faceBaseVendorType, List<Integer> oauthlogin,
            String thirdMap, String liteAppPluginVersion, String liteAppPluginAppID,
            String liteAppPluginUrl) {
        
        MallConfig mc = new MallConfig();
        mc.setMallID(mallID);
        
        if (productModuleCodeList != null && !productModuleCodeList.isEmpty()) {
            List<String> codelist = parseCodeList(productModuleCodeList);
            List<ProductModule> pmlist = productmodulelist.stream()
                    .filter(x -> codelist.contains(x.getModuleCode()) && !"ThirdMap".equals(x.getModuleCode()))
                    .collect(Collectors.toList());
            
            if (codelist.contains("ThirdMap")) {
                ProductModule thirdMapObj = productmodulelist.stream()
                        .filter(x -> "ThirdMap".equals(x.getModuleCode()))
                        .findFirst()
                        .orElse(null);
                if (thirdMapObj != null) {
                    thirdMapObj.setModelUrl(thirdMap);
                    pmlist.add(thirdMapObj);
                }
            }
            
            if (codelist.contains("BaseNavigate2.0")) {
                ProductModule thirdMapObj = productmodulelist.stream()
                        .filter(x -> "BaseNavigate2.0".equals(x.getModuleCode()))
                        .findFirst()
                        .orElse(null);
                if (thirdMapObj != null) {
                    thirdMapObj.setModelUrl(thirdMap);
                    thirdMapObj.setLiteAppPluginVersion(liteAppPluginVersion);
                    thirdMapObj.setLiteAppPluginAppID(liteAppPluginAppID);
                    thirdMapObj.setLiteAppPluginUrl(liteAppPluginUrl);
                    pmlist.add(thirdMapObj);
                }
            }
            
            mc.setProductModuleList(pmlist);
        }
        
        // CRM SNS类型
        if (crmSnsTypeList != null && !crmSnsTypeList.isEmpty() && !"[]".equals(crmSnsTypeList)) {
            List<SNSType> snsTypeList = parseSnsTypeList(crmSnsTypeList);
            List<Integer> collect = snsTypeList.stream().map(SNSType::getCode).collect(Collectors.toList());
            mc.setCrmSNSTypeList(collect);
        }
        
        mc.setIsChangeAccount(isChangeAccount);
        mc.setIsUseBlockMap(isUseBlockMap);
        mc.setProductPackageID(productPackageID);
        mc.setProductPackageCode(productPackageCode);
        mc.setIsInternationalMobileNumber(isInternationalMobileNumber);
        
        // 国际手机区号
        if (mobileCodeList != null && !mobileCodeList.isEmpty() && !"[]".equals(mobileCodeList)) {
            List<Long> mobileCodeIDList = parseMobileCodeList(mobileCodeList);
            mc.setInternationalMobileIDList(mobileCodeIDList);
        }
        
        mc.setFaceBaseVendorType(faceBaseVendorType);
        mc.setOauthLogin(oauthlogin);
        
        return mc;
    }

    private List<String> parseCodeList(String productModuleCodeList) {
        String temp = productModuleCodeList.substring(1, productModuleCodeList.length() - 1).replace("\"", "");
        return Arrays.asList(temp.split(","));
    }

    private List<SNSType> parseSnsTypeList(String crmSnsTypeList) {
        String temp = crmSnsTypeList.substring(1, crmSnsTypeList.length() - 1).replace("\"", "");
        return Arrays.stream(temp.split(","))
                .map(x -> SNSType.valueOf(x.trim()))
                .collect(Collectors.toList());
    }

    private List<Long> parseMobileCodeList(String mobileCodeList) {
        String temp = mobileCodeList.substring(1, mobileCodeList.length() - 1).replace("\"", "");
        return Arrays.stream(temp.split(","))
                .map(Long::parseLong)
                .collect(Collectors.toList());
    }

    private void sendFeedbackMessage(MallQA mallQA) {
        try {
            Map<String, String> parameters = new HashMap<>();
            parameters.put("questionTime", mallQA.getCreateTime().toString());
            parameters.put("question", mallQA.getContent());
            parameters.put("answerTime", mallQA.getReTime().toString());
            parameters.put("answer", mallQA.getReContent());
            
            if (mallQA.getUid() > 0) {
                // 推送消息
                SendMessageRequest request = new SendMessageRequest();
                request.setModule("feedback");
                request.setEvent("repeat");
                request.setMallId(mallQA.getMallID());
                request.setParameters(parameters);
                UserAuth userAuth = new UserAuth();
                userAuth.setUserId(mallQA.getUid());
                request.setUserAuth(userAuth);
                messageServiceClient.msgSend(request);
            } else if (mallQA.getUserMobile() != null && !mallQA.getUserMobile().isEmpty()) {
                // 只发短信
                SendMessageRequest request = new SendMessageRequest();
                request.setModule("feedback");
                request.setEvent("repeat");
                request.setMallId(mallQA.getMallID());
                request.setParameters(parameters);
                UserAuth userAuth = new UserAuth();
                userAuth.setMobile(mallQA.getUserMobile());
                request.setUserAuth(userAuth);
                messageServiceClient.msgSend(request);
            }
        } catch (Exception e) {
            logger.warn("SendFeedbackMessage error: ", e);
        }
    }

    private List<Long> unionLists(List<Long> list1, List<Long> list2) {
        Set<Long> set = new HashSet<>(list1);
        set.addAll(list2);
        return new ArrayList<>(set);
    }

    // ==================== 模拟方法（需要实际实现） ====================

    private boolean isShopPlatform() {
        // 查当前用户是否为店铺平台用户
        return isShopUser();
    }

    private String getEnvironmentType() {
        // TODO: 获取当前环境类型
        String env = System.getProperty("EnvironmentType", "0");
        switch (env) {
            case "0":
                return "-t";
            case "1":
                return "-p";
            case "2":
                return "";
            default:
                return "-t";
        }
    }

    private void exportMallListToExcel(List<Mall> list, String fileName, HttpServletResponse response) {
        try {
            // 转换为导出DTO列表
            List<MallExportDto> exportList = list.stream().map(mall -> {
                MallExportDto dto = new MallExportDto();
                dto.setId(mall.getId());
                dto.setName(mall.getName());
                dto.setEnName(mall.getEnName());
                dto.setAddress(mall.getAddress());
                dto.setCity(mall.getCity());
                dto.setDistrict(mall.getDistrict());
                dto.setTelphone(mall.getTelphone());
                
                // 设置经纬度
                if (mall.getLocation() != null) {
                    dto.setLongitude(mall.getLocation().getLongitude());
                    dto.setLatitude(mall.getLocation().getLatitude());
                }
                
                dto.setLogo(mall.getLogo());
                dto.setStatus(mall.getStatus() != null ? Status.fromCode(mall.getStatus()).getDesc() :"");
                dto.setOnline(mall.getIsOnline() ? "已上线" : "待上线");
                dto.setMallType(mall.getMallType());
                dto.setCreateTime(mall.getCreateTime() != null ? mall.getCreateTime().toString() : "");
                dto.setUpdateTime(mall.getUpdateTime() != null ? mall.getUpdateTime().toString() : "");
                dto.setDesc(mall.getDesc());
                return dto;
            }).collect(Collectors.toList());

            // 设置响应头
            response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            response.setCharacterEncoding("utf-8");
            fileName = java.net.URLEncoder.encode(fileName, "UTF-8").replaceAll("\\+", "%20");
            response.setHeader("Content-disposition", "attachment;filename*=utf-8''" + fileName);

            // 使用EasyExcel写入
            com.alibaba.excel.EasyExcel.write(response.getOutputStream(), MallExportDto.class)
                    .sheet("商场列表")
                    .doWrite(exportList);

            logger.info("商场列表导出成功，共 {} 条记录", exportList.size());
        } catch (Exception e) {
            logger.error("商场列表导出失败", e);
            try {
                response.getWriter().write("<script>alert('导出失败：" + e.getMessage() + "')</script>");
            } catch (Exception ex) {
                logger.error("写入错误响应失败", ex);
            }
        }
    }

    // ==================== DTO转换方法 ====================

    // ==================== 高级配置 ====================

    /**
     * 高级配置页面
     * 对应 .NET: AdvancedConfig (line 1386)
     */
    @GetMapping("AdvancedConfig")
    @Operation(summary = "高级配置页面")
    public ApiResponse<AdvancedConfigResponse> advancedConfig(
            @RequestParam(value = "mid", required = false) Long mid) {
        try {
            AdvancedConfigResponse response = new AdvancedConfigResponse();
            Long mallID = mid;

            if (mallID != null && mallID > 0) {
                // 获取商场配置
                MallConfig mallconfig = mallConfigRepo.findByMallID(mallID);
                response.setMallConfig(MallConfigMapper.INSTANCE.toDto(mallconfig));
                response.setMid(mallID);

                // 卡券配置
                try {
                    CouponResponse<CouponConfigModel> responseCC = couponApiClient.getCouponConfig(
                            new GetCouponConfigRequest() {{ setMallID(mallID); }});
                    if (responseCC.getCode() == 1) {
                        response.setCouponConfig(responseCC.getData());
                    }
                } catch (Exception e) {
                    logger.warn("获取卡券配置失败: ", e);
                }

                // 会员卡配置
                MallCardSetting mallCardSetting = mallCardSettingRepo.findByMallID(mallID);
                response.setMallCardSetting(MallCardSettingMapper.INSTANCE.toDto(mallCardSetting));
            }

            // 获取产品模块列表
            List<ProductModule> productmodulelist = productModuleRepo.findAll();
            response.setProductModuleList(ProductModuleMapper.INSTANCE.toDtoList(productmodulelist));

            // 获取产品包列表
            List<ProductPackage> productPackageList = productPackageRepo.findAll();
            response.setProductPackageList(ProductPackageMapper.INSTANCE.toDtoList(productPackageList));

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AdvancedConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 保存高级配置
     * 对应 .NET: PostAdvancedConfig (line 1427)
     */
    @PostMapping("PostAdvancedConfig")
    @Operation(summary = "保存高级配置")
    public ApiResponse<Map<String, Object>> postAdvancedConfig(
            @RequestParam("productModuleCodeList") String productModuleCodeList,
            @RequestParam("formdata") String formdata,
            @RequestParam("issupwebnavi") Boolean issupwebnavi,
            @RequestParam("ishavemaproute") Boolean ishavemaproute,
            @RequestParam("productPackageID") Long productPackageID,
            @RequestParam("productPackageCode") String productPackageCode) {
        try {
            boolean success = true;
            String err = "";

            CouponConfigModel ccModel = JSON.parseObject(formdata, CouponConfigModel.class);

            // 调用卡券接口
            try {
                OperatingCouponConfigRequest configRequest = new OperatingCouponConfigRequest();
                configRequest.setMallID(ccModel.getMallID());
                configRequest.setIsVerifyPhone(ccModel.getIsVerifyPhone());
                configRequest.setIsWXAPN(ccModel.getIsWXAPN());
                configRequest.setIsWXCoupon(false);
                configRequest.setTypeList(ccModel.getTypeList());
                couponApiClient.operatingCouponConfig(configRequest);
            } catch (Exception ex) {
                success = false;
                err = "卡券接口发生错误，" + ex.toString();
            }

            // 更新或插入商场配置
            MallConfig mallconfig = mallConfigRepo.findByMallID(ccModel.getMallID());
            if (mallconfig != null) {
                // 更新
                if (productModuleCodeList != null && !productModuleCodeList.isEmpty()) {
                    String temp1 = productModuleCodeList.substring(1, productModuleCodeList.length() - 1).replace("\"", "");
                    List<String> codelist = Arrays.asList(temp1.split(","));
                    List<ProductModule> productmodulelist = productModuleRepo.findAll();
                    mallconfig.setProductModuleList(
                            productmodulelist.stream()
                                    .filter(x -> codelist.contains(x.getModuleCode()))
                                    .collect(Collectors.toList())
                    );
                } else {
                    mallconfig.setProductModuleList(null);
                }
                mallconfig.setHasPasswordForVerify(ccModel.getIsPwdForVerify());
                mallconfig.setPasswordForVerify(ccModel.getPassword());
                mallconfig.setIsSupWebNavi(issupwebnavi);
                mallconfig.setIsHaveMapRoute(ishavemaproute);
                mallconfig.setProductPackageID(productPackageID);
                mallconfig.setProductPackageCode(productPackageCode);
                mallConfigRepo.save(mallconfig);
            } else {
                // 插入
                MallConfig mc = new MallConfig();
                mc.setMallID(ccModel.getMallID());
                if (productModuleCodeList != null && !productModuleCodeList.isEmpty()) {
                    String temp1 = productModuleCodeList.substring(1, productModuleCodeList.length() - 1).replace("\"", "");
                    List<String> codelist = Arrays.asList(temp1.split(","));
                    List<ProductModule> productmodulelist = productModuleRepo.findAll();
                    mc.setProductModuleList(
                            productmodulelist.stream()
                                    .filter(x -> codelist.contains(x.getModuleCode()))
                                    .collect(Collectors.toList())
                    );
                }
                mc.setHasPasswordForVerify(ccModel.getIsPwdForVerify());
                mc.setPasswordForVerify(ccModel.getPassword());
                mc.setIsSupWebNavi(issupwebnavi);
                mc.setIsHaveMapRoute(ishavemaproute);
                // 初始化自助积分全局配置
                mc.setBonusGuide(BONUS_GUIDE_CONST);
                mc.setIsUserInfo(false);
                mc.setIsScanBonus(true);
                mc.setIsPhotoBonus(true);
                mc.setGuideCopy("");
                mc.setProductPackageID(productPackageID);
                mc.setProductPackageCode(productPackageCode);
                mallConfigRepo.insert(mc);
            }

            Map<String, Object> result = new HashMap<>();
            result.put("success", success);
            result.put("err", err);
            return ApiResponse.success(result);
        } catch (Exception e) {
            logger.error("PostAdvancedConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 审核配置页面
     * 对应 .NET: AuditConfig (line 1524)
     */
    @GetMapping("AuditConfig")
    @Operation(summary = "审核配置页面")
    public ApiResponse<AuditConfigResponse> auditConfig(
            @RequestParam(value = "mid", required = false) Long mid) {
        try {
            AuditConfigResponse response = new AuditConfigResponse();
            Long mallID = mid;

            if (mallID != null) {
                // 获取商场配置
                MallConfig mallconfig = mallConfigRepo.findByMallID(mallID);
                response.setMallConfig(MallConfigMapper.INSTANCE.toDto(mallconfig));
                response.setMid(mallID);

                // 卡券配置
                try {
                    CouponResponse<CouponConfigModel> responseCC = couponApiClient.getCouponConfig(
                            new GetCouponConfigRequest() {{ setMallID(mallID); }});
                    if (responseCC.getCode() == 1) {
                        response.setCouponConfig(responseCC.getData());
                    }
                } catch (Exception ex) {
                    logger.warn("获取卡券配置失败: ", ex);
                }

                // 会员卡配置
                MallCardSetting mallCardSetting = mallCardSettingRepo.findByMallID(mallID);
                response.setMallCardSetting(MallCardSettingMapper.INSTANCE.toDto(mallCardSetting));
            }

            // 获取产品模块列表
            List<ProductModule> productmodulelist = productModuleRepo.findAll();
            response.setProductModuleList(ProductModuleMapper.INSTANCE.toDtoList(productmodulelist));

            // 获取产品包列表
            List<ProductPackage> productPackageList = productPackageRepo.findAll();
            response.setProductPackageList(ProductPackageMapper.INSTANCE.toDtoList(productPackageList));

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("AuditConfig error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 用户商场QA ====================

    /**
     * 用户商场QA列表
     * 对应 .NET: UserMallQAList (line 2592)
     */
    @GetMapping("UserMallQAList")
    @Operation(summary = "用户商场QA列表")
    public ApiResponse<UserMallQAResponse> userMallQAList(
            @RequestParam("mallID") Long mallID,
            @RequestParam("uid") Long uid,
            @RequestParam("userNickName") String userNickName,
            @RequestParam("id") Long id) {
        try {
            UserMallQAResponse response = new UserMallQAResponse();

            MallQA data = mallQARepo.findById(id);
            String strUsrname = "";
            if (data.getUserName() != null && !data.getUserName().isEmpty()
                    && data.getUserMobile() != null && !data.getUserMobile().isEmpty()) {
                strUsrname = data.getUserName() + "(" + data.getUserMobile() + ")";
            } else if (data.getUserName() != null && !data.getUserName().isEmpty()) {
                strUsrname = data.getUserName();
            } else if (data.getUserMobile() != null && !data.getUserMobile().isEmpty()) {
                strUsrname = "(" + data.getUserMobile() + ")";
            }
            response.setPhone(data.getUserMobile());
            response.setMallID(mallID);
            response.setUid(uid);
            response.setUserNickName(strUsrname);

            List<MallQAFastReply> fastReplyList = mallQAFastReplyRepo.getListByMallIdAndIsDel(mallID, false);
            response.setFastReplyList(MallQAFastReplyMapper.INSTANCE.toDtoList(fastReplyList));

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("UserMallQAList error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 用户商场QA列表视图
     * 对应 .NET: UserMallQAListView (line 2735)
     */
    @PostMapping("UserMallQAListView")
    @Operation(summary = "用户商场QA列表视图")
    public ApiResponse<Pager<MallQADto>> userMallQAListView(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam("uid") Long uid,
            @RequestParam(value = "phone", defaultValue = "") String phone,
            @RequestParam(value = "pageIndex", defaultValue = "1") int pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") int pageSize) {
        try {
            Long finalUid = uid <= 0 ? null : uid;

            List<MallQA> list = mallQARepo.getList(mallID, finalUid, "", null, null, null, 1, -999L, 0, phone, pageIndex, pageSize);
            long count = mallQARepo.getCount(mallID, finalUid, "", null, null, null, 1, -999L, 0, phone);

            // 使用Pager包装分页数据
            List<MallQADto> dtoList = MallQAMapper.INSTANCE.toDtoList(list);
            Pager<MallQADto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);

            return ApiResponse.success(pager);
        } catch (Exception e) {
            logger.error("UserMallQAListView error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 导出商场QA
     * 对应 .NET: ExportMallQAByCondition (line 3141)
     */
    @GetMapping("ExportMallQAByCondition")
    @Operation(summary = "导出商场QA")
    public ApiResponse<ExportMallQAResponse> exportMallQAByCondition(
            @RequestParam(value = "mallid", required = false) Long mallid,
            @RequestParam("userKeyWord") String userKeyWord,
            @RequestParam(value = "beginTime", required = false) LocalDateTime beginTime,
            @RequestParam(value = "endTime", required = false) LocalDateTime endTime,
            @RequestParam(value = "isReply", required = false) Boolean isReply,
            @RequestParam("status") int status,
            @RequestParam("labDrop") Long labDrop,
            @RequestParam("SourceType") int sourceType) {
        try {
            ExportMallQAResponse response = new ExportMallQAResponse();

            Long finalMallId = mallid != null ? mallid : getCurrentMallId();
            int count = mallQARepo.getCount(finalMallId, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, sourceType, "");

            if (count > 0) {
                // 创建导出任务
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.setUid(getCurrentUserId());
                exportexcel.setMallID(finalMallId);
                exportexcel.setExportType(ExportExcelType.MALL_QA_LIST.getCode());
                // 设置过滤条件
                Map<String, Object> filterExp = new HashMap<>();
                filterExp.put("MallID", finalMallId);
                filterExp.put("ApplyTimeStart", beginTime != null ? beginTime.toString() : "");
                filterExp.put("ApplyTimeEnd", endTime != null ? endTime.toString() : "");
                filterExp.put("IsReply", isReply != null ? isReply.toString() : "");
                filterExp.put("UserKeyWord", userKeyWord);
                filterExp.put("Status", status);
                exportexcel.setFilterExp(JSON.toJSONString(filterExp));
                exportexcel.setExportExcelStatus(ExportExcelStatus.EXPORT_IN.getCode());
                exportexcel.setExportInTime(LocalDateTime.now());
                exportExcelRepo.insert(exportexcel);

                // 异步导出处理
                exportMallQAAsync(finalMallId, userKeyWord, beginTime, endTime, isReply, status, labDrop, sourceType, exportexcel.getId());

                response.setSuccess(true);
                response.setMess("请等待一段时间后去下载中心下载");
            } else {
                response.setSuccess(false);
                response.setMess("没有可导出的数据");
            }

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("ExportMallQAByCondition error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    private void exportMallQAAsync(Long mallId, String userKeyWord, LocalDateTime beginTime, LocalDateTime endTime,
                                   Boolean isReply, int status, Long labDrop, int sourceType, Long exportId) {
        // 异步导出逻辑
        try {
            int pageSize = 10000;
            int count = mallQARepo.getCount(mallId, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, sourceType, "");
            int pageCount = (int) Math.ceil((double) count / pageSize);

            // TODO: 实现具体的导出逻辑
            // 这里简化处理，实际应该生成Excel并上传到OSS

            exportExcelRepo.updateStatus(exportId, ExportExcelStatus.EXPORT_SUCCESS.getCode(), "","");
        } catch (Exception e) {
            logger.error("ExportMallQAAsync error: ", e);
            exportExcelRepo.updateStatus(exportId, ExportExcelStatus.FAILURE.getCode(), e.getMessage(),"");
        }
    }

    // ==================== 标签管理 ====================

    /**
     * 检查标签是否为空
     * 对应 .NET: labIsNull (line 3366)
     */
    @GetMapping("labIsNull")
    @Operation(summary = "检查标签是否为空")
    public ApiResponse<LabIsNullResponse> labIsNull(
            @RequestParam("labName") String labName,
            @RequestParam("mallId") Long mallId) {
        try {
            LabIsNullResponse response = new LabIsNullResponse();

            if (labName == null || labName.isEmpty() || mallId <= 0 || !mallId.equals(getCurrentMallId())) {
                response.setSuccess(false);
                response.setMsg("参数异常");
                return ApiResponse.success(response);
            }

            List<MallLable> labNameList = mallLableRepo.getByName(labName, mallId, true);
            if (!labNameList.isEmpty()) {
                MallLable first = labNameList.get(0);
                if (first.getStatus() == Status.Deleted.getCode()) {
                    response.setSuccess(false);
                    response.setMsg("您之前创建过" + labName + ",是否恢复?");
                    response.setCode(401);
                    response.setData(first);
                } else if (first.getStatus() == Status.Normal.getCode()) {
                    response.setSuccess(false);
                    response.setMsg(labName + "标签已经存在,请重新填写");
                    response.setCode(402);
                    response.setData(labName);
                }
            } else {
                response.setSuccess(true);
                response.setMsg("操作成功");
                response.setData(labName);
            }

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("labIsNull error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 恢复标签
     * 对应 .NET: RestoreLab (line 3390)
     */
    @PostMapping("RestoreLab")
    @Operation(summary = "恢复标签")
    public ApiResponse<Map<String, Object>> restoreLab(
            @RequestParam("labID") Long labID,
            @RequestParam("mallId") Long mallId) {
        try {
            Map<String, Object> result = new HashMap<>();

            if (labID <= 0 || mallId <= 0 || !mallId.equals(getCurrentMallId())) {
                result.put("success", false);
                result.put("msg", "参数异常");
                return ApiResponse.success(result);
            }

            MallLable model = mallLableRepo.findById(labID);
            if (model == null) {
                result.put("success", false);
                result.put("msg", "标签不存在了,或已经被物理删除");
                return ApiResponse.success(result);
            }

            mallLableRepo.updateStatus(labID, Status.Normal, getCurrentUserId());

            result.put("success", true);
            result.put("data", model);
            return ApiResponse.success(result);
        } catch (Exception e) {
            logger.error("RestoreLab error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 删除标签
     * 对应 .NET: LableDel (line 3409)
     */
    @PostMapping("LableDel")
    @Operation(summary = "删除标签")
    public ApiResponse<Map<String, Object>> lableDel(
            @RequestParam("MallId") Long mallId,
            @RequestParam("Id") Long id) {
        try {
            Map<String, Object> result = new HashMap<>();

            if (id <= 0 || mallId <= 0 || !mallId.equals(getCurrentMallId())) {
                result.put("success", false);
                result.put("data", "");
                result.put("msg", "参数异常");
                return ApiResponse.success(result);
            }

            mallLableRepo.updateStatus(id, Status.Deleted, getCurrentUserId());

            result.put("success", true);
            result.put("data", "");
            result.put("msg", "");
            return ApiResponse.success(result);
        } catch (Exception e) {
            logger.error("LableDel error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 获取标签模型
     * 对应 .NET: GetLableModel (line 3419)
     */
    @GetMapping("GetLableModel")
    @Operation(summary = "获取标签模型")
    public ApiResponse<Map<String, Object>> getLableModel(
            @RequestParam("sid") Long sid) {
        try {
            Map<String, Object> result = new HashMap<>();

            if (sid <= 0) {
                result.put("success", false);
                result.put("data", "");
                result.put("msg", "参数异常");
                return ApiResponse.success(result);
            }

            MallQA model = mallQARepo.findById(sid);
            result.put("success", true);
            result.put("data", model.getLableID());
            result.put("msg", "");
            return ApiResponse.success(result);
        } catch (Exception e) {
            logger.error("GetLableModel error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 快速回复 ====================

    /**
     * 初始化快速回复数据
     * 对应 .NET: InitMallQAFastReplyData (line 3632)
     */
    @GetMapping("InitMallQAFastReplyData")
    @Operation(summary = "初始化快速回复数据")
    public ApiResponse<InitMallQAFastReplyDataResponse> initMallQAFastReplyData(
            @RequestParam("mallId") Long mallId) {
        try {
            InitMallQAFastReplyDataResponse response = new InitMallQAFastReplyDataResponse();

            if (mallId > 0) {
                List<MallQAFastReply> list = new ArrayList<>();
                List<MallQAFastReply> dataList = addMallQAFastReplyListData(mallId);
                list.addAll(dataList);

                if (!list.isEmpty()) {
                    mallQAFastReplyRepo.insertBatch(list);
                }
            } else {
                List<Mall> mallList = mallRepo.findByStatus(Status.Normal.getCode());
                if (mallList != null && !mallList.isEmpty()) {
                    List<MallQAFastReply> list = new ArrayList<>();

                    for (Mall item : mallList) {
                        List<MallQAFastReply> dataList = addMallQAFastReplyListData(item.getId());
                        if (dataList != null && !dataList.isEmpty()) {
                            list.addAll(dataList);
                        }
                    }

                    if (!list.isEmpty()) {
                        mallQAFastReplyRepo.insertBatch(list);
                    }
                }
            }

            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("InitMallQAFastReplyData error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    private List<MallQAFastReply> addMallQAFastReplyListData(Long mallId) {
        List<MallQAFastReply> list = new ArrayList<>();
        Long userId = getCurrentUserId();
        String userName = getCurrentUserName();

        MallQAFastReply entity1 = new MallQAFastReply();
        entity1.setMallID(mallId);
        entity1.setName("稍后联系");
        entity1.setContent("您好，稍后我们将联系您，请您保持电话畅通！");
        entity1.setCreatorID(userId);
        entity1.setCreator(userName);
        entity1.setUpdatorID(userId);
        entity1.setUpdator(userName);
        entity1.setIsDel(false);

        MallQAFastReply model1 = mallQAFastReplyRepo.findByMallIdAndNameAndContent(mallId, entity1.getName(), entity1.getContent());
        if (model1 == null) {
            list.add(entity1);
        }

        MallQAFastReply entity2 = new MallQAFastReply();
        entity2.setMallID(mallId);
        entity2.setName("投诉反馈");
        entity2.setContent("您好，您反馈的问题已收到，会尽快核实并处理，对于给您造成的困扰，我们深表歉意！");
        entity2.setCreatorID(userId);
        entity2.setCreator(userName);
        entity2.setUpdatorID(userId);
        entity2.setUpdator(userName);
        entity2.setIsDel(false);

        MallQAFastReply model2 = mallQAFastReplyRepo.findByMallIdAndNameAndContent(mallId, entity2.getName(), entity2.getContent());
        if (model2 == null) {
            list.add(entity2);
        }

        MallQAFastReply entity3 = new MallQAFastReply();
        entity3.setMallID(mallId);
        entity3.setName("建议反馈");
        entity3.setContent("您好，您的建议已收到，会反馈给相关部门，非常感谢您！");
        entity3.setCreatorID(userId);
        entity3.setCreator(userName);
        entity3.setUpdatorID(userId);
        entity3.setUpdator(userName);
        entity3.setIsDel(false);

        MallQAFastReply model3 = mallQAFastReplyRepo.findByMallIdAndNameAndContent(mallId, entity3.getName(), entity3.getContent());
        if (model3 == null) {
            list.add(entity3);
        }

        MallQAFastReply entity4 = new MallQAFastReply();
        entity4.setMallID(mallId);
        entity4.setName("联系客服");
        entity4.setContent("您好，您可以拨打我们的客服电话");
        entity4.setCreatorID(userId);
        entity4.setCreator(userName);
        entity4.setUpdatorID(userId);
        entity4.setUpdator(userName);
        entity4.setIsDel(false);

        MallQAFastReply model4 = mallQAFastReplyRepo.findByMallIdAndNameAndContent(mallId, entity4.getName(), entity4.getContent());
        if (model4 == null) {
            list.add(entity4);
        }

        return list;
    }

    // ==================== 提示页面 ====================

    /**
     * 商场提示页面
     * 对应 .NET: MallTips (line 3755)
     */
    @GetMapping("MallTips")
    @Operation(summary = "商场提示页面")
    @IgnoreCheckMall
    public ApiResponse<MallTipsResponse> mallTips(
            @RequestParam("mallID") Long mallID) {
        try {
            MallTipsResponse response = new MallTipsResponse();

            // 根据商场ID获取维保信息
            int mallType = 0;
            Maintenance maintenanceEn = maintenanceBiz.getByMallId(mallID);
            if (maintenanceEn != null && maintenanceEn.getId() > 0) {
                if (maintenanceEn.getIsForcedDisuse()
                        || (maintenanceEn.getStatus() & MaintenanceStatus.DEACTIVATED.getCode()) == MaintenanceStatus.DEACTIVATED.getCode()) {
                    // 已停用
                    mallType = 1;
                } else if ((maintenanceEn.getStatus() & MaintenanceStatus.EXPIRED.getCode()) == MaintenanceStatus.EXPIRED.getCode()
                        && !maintenanceEn.getIsEmergencyDelay()) {
                    // 已过期，未紧急延期
                    mallType = 2;
                } else if ((maintenanceEn.getStatus() & MaintenanceStatus.EXPIRED.getCode()) == MaintenanceStatus.EXPIRED.getCode()
                        && maintenanceEn.getIsEmergencyDelay()) {
                    // 已紧急延期
                    mallType = 3;
                } else if (!maintenanceEn.getIsNotRelationStartTime()
                        && maintenanceEn.getStartTime().isAfter(LocalDateTime.now())) {
                    // 维保开始时间未到
                    mallType = 4;
                    response.setStartTime(maintenanceEn.getStartTime().toString());
                }

                if (mallType != 1 && mallType != 2) {
                    if ((maintenanceEn.getStatus() & MaintenanceStatus.None.getCode()) != MaintenanceStatus.None.getCode()
                            && maintenanceEn.getEndTime().isBefore(LocalDateTime.now())) {
                        if (maintenanceEn.getIsEmergencyDelay()) {
                            mallType = 3;
                        } else {
                            mallType = 2;
                        }
                    }
                }
            }

            response.setMallType(mallType);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("MallTips error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 商场标签 ====================

    /**
     * 获取所有商场标签
     * 对应 .NET: MallTagListAll (line 3971)
     */
    @GetMapping("MallTagListAll")
    @Operation(summary = "获取所有商场标签")
    @IgnoreCheckMall
    public ApiResponse<List<MallTagDto>> mallTagListAll(
            @RequestParam(value = "mallId", required = false) Long mallId,
            @RequestParam(value = "groupId", required = false) Long groupId,
            @RequestParam(value = "keyword", defaultValue = "") String keyword,
            @RequestParam(value = "tagType", required = false) Integer tagType,
            @RequestParam(value = "businessType", required = false) Integer businessType,
            @RequestParam(value = "hasCommon", defaultValue = "false") boolean hasCommon) {
        try {

            List<MallTag> list = mallTagRepo.getList(mallId, groupId, keyword, tagType, businessType, hasCommon, 1, 99999);

            return ApiResponse.success(MallTagMapper.INSTANCE.toDtoList(list));
        } catch (Exception e) {
            logger.error("MallTagListAll error: ", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 获取人脸识别基准厂商枚举列表
     */
    @GetMapping("FaceBaseVendorTypeList")
    @Operation(summary = "人脸识别基准厂商枚举")
    @IgnoreCheckMall
    public ApiResponse<List<Map<String, Object>>> getFaceBaseVendorTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(FaceBaseVendorType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }

}
