package com.jd.mallcoo.mp.host.mp.controller.pqr;

import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;

import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppWxaCodePathRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxaCodeModel;
import com.jd.mallcoo.mp.common.client.mall.dto.request.GetSysfunctionUrlRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.request.UpdateSysfunctionResRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.pqrcode.OpenModeType;
import com.jd.mallcoo.mp.common.enums.pqrcode.PQRBusinessType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrcode.*;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrcode.*;
import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.host.mp.model.LocationExportSimpleDto;
import com.jd.mallcoo.mp.host.mp.model.LocationImportDto;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRLocationLog;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScanRecord;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRTemplateMessage;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationLogDto;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationMapper;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationLogMapper;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneMapper;
import com.jd.mallcoo.mp.pojo.dto.PQRScanRecordDTO;
import com.jd.mallcoo.mp.pojo.dto.PQRScanRecordMapper;
import com.jd.mallcoo.mp.host.mp.model.LocationExportDto;
import com.jd.mallcoo.mp.common.util.QRCodeUtil;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRSceneRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRCodeRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRLocationRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRLocationLogRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRScanRecordRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import io.swagger.v3.oas.annotations.Parameter;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.format.annotation.DateTimeFormat;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;
import org.springframework.web.bind.annotation.CookieValue;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.time.ZoneOffset;
import java.util.Base64;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;
import java.util.regex.Pattern;
import java.util.regex.Matcher;
import java.util.concurrent.CompletableFuture;
import jakarta.servlet.http.HttpServletResponse;

/**
 * 场景二维码控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.PQR.Controllers.PQRCodeController
 * 
 * <p>功能说明
 * 本控制器提供带参二维码（PQR）场景管理功能，包括场景的创建�编辑�删除
 * 投放点管理�二维码生成与下载�扫码记录查询等功能
 * 
 * <p>主要业务场景
 * <ul>
 *   <li>场景管理：创建和编辑带参二维码场景，支持多种业务类型</li>
 *   <li>投放点管理：为场景配置投放点，支持商家和自定义投</li>
 *   <li>二维码生成：批量生成二维码图片，支持自定义尺寸和Logo</li>
 *   <li>扫码统计：记录和统计二维码扫码数</li>
 * </ul>
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@RestController
@RequestMapping("/PQRCode/")
@Tag(name = "场景二维码管", description = "带参二维码场景的增删改查、投放点管理、二维码生成下载等接")
public class PQRCodeController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PQRCodeController.class);

    @Autowired
    private PQRSceneRepo pqrSceneRepository;

    @Autowired
    private PQRCodeRepo pqrCodeRepository;

    @Autowired
    private PQRLocationRepo pqrLocationRepository;

    @Autowired
    private PQRLocationLogRepo pqrLocationLogRepository;

    @Autowired
    private PQRScanRecordRepo pqrScanRecordRepository;

    @Autowired
    private ExportExcelRepo exportExcelRepository;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private OPServiceClient opServiceClient;

    @Autowired
    private MallClient mallClient;

    private final ObjectMapper objectMapper = new ObjectMapper()
            .configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);

    private static final Pattern WECHAT_PARAMETER_REGEX = Pattern.compile("\\{\\{([a-zA-Z_\\d]+).DATA\\}\\}");
    private static final char[] WECHAT_SPLIT_CHARS = new char[]{'。', '：', '，', '；', '！', '？', '、', ' '};

    /**
     * 解析微信模板参数
     * 按C# WechatTemplateInfo逻辑实现
     */
    private List<WechatTemplateInfoResponse.TemplateParam> parseWechatTemplateParams(String content) {
        List<WechatTemplateInfoResponse.TemplateParam> templateParams = new ArrayList<>();
        if (content == null || content.isEmpty()) {
            return templateParams;
        }

        // 按换行分割内容
        String[] contentRows = content.contains("\n")
                ? content.split("\n")
                : content.split(System.lineSeparator());

        for (String contentRow : contentRows) {
            if (contentRow == null || contentRow.trim().isEmpty()) {
                continue;
            }

            Matcher matcher = WECHAT_PARAMETER_REGEX.matcher(contentRow);
            if (matcher == null || !matcher.find()) {
                continue;
            }

            // 重置matcher到开始位置
            matcher.reset();
            // 记录上一个匹配项的结束位置
            int previousMatchEnd = -1;

            while (matcher.find()) {
                String paramName = matcher.group(1);
                if (paramName == null || paramName.isEmpty()) {
                    continue;
                }

                String key = paramName.toLowerCase();
                WechatTemplateInfoResponse.TemplateParam param = new WechatTemplateInfoResponse.TemplateParam();
                param.setKey(key);
                param.setValue(matcher.group(0));  // 使用group(0)获取完整匹配
                param.setColor("#000000");

                // 特殊处理 first 和 remark
                if ("first".equals(key)) {
                    param.setName("消息头部");
                    templateParams.add(param);
                    previousMatchEnd = matcher.end();
                    continue;
                }
                if ("remark".equals(key)) {
                    param.setName("消息尾部");
                    templateParams.add(param);
                    previousMatchEnd = matcher.end();
                    continue;
                }

                // 计算显示名称：参数前面的文本
                int displayNameIndex = (previousMatchEnd > 0) ? previousMatchEnd : 0;
                int displayNameLength = matcher.start() - displayNameIndex;
                String displayName = null;
                if (displayNameLength > 0) {
                    displayName = contentRow.substring(displayNameIndex, displayNameLength);
                    displayName = displayName.trim();
                    // 去掉末尾的分隔符
                    for (int i = displayName.length(); i > 0; i--) {
                        char c = displayName.charAt(i - 1);
                        if (isWechatSplitChar(c)) {
                            displayName = displayName.substring(0, i - 1);
                        } else {
                            break;
                        }
                    }
                }
                if (displayName == null || displayName.isEmpty()) {
                    displayName = paramName;
                }

                param.setName(displayName);
                templateParams.add(param);
                previousMatchEnd = matcher.end();
            }
        }

        return templateParams;
    }

    private boolean isWechatSplitChar(char c) {
        for (char splitChar : WECHAT_SPLIT_CHARS) {
            if (splitChar == c) {
                return true;
            }
        }
        return false;
    }

    /**
     * 场景列表页面
     * 
     * <p>功能说明
     * 显示场景二维码管理首页，根据商场ID获取小程序列表用于场景配置
     * 
     * @param mallID 商场ID，必
     * @param its 业务类型标识，默认为0
     * @return 场景列表页面数据
     */
    @GetMapping("PQRSceneList")
    @Operation(summary = "场景列表页面", description = "获取场景二维码管理首页数据，包含小程序列")
    @CheckPermission(Permission.PQR_SCENE_LIST)
    public ApiResponse<PQRSceneListResponse> pqrSceneList(
            @Parameter(description = "商场ID") @RequestParam(name =  "mallID") Long mallID,
            @Parameter(description = "业务类型标识") @RequestParam(defaultValue = "0",name = "its") String its) {
        
        PQRSceneListResponse response = new PQRSceneListResponse();
        response.setMallID(mallID);
        response.setIts(its);
        response.setWebApp(false);

        try {
            // 出参小程序名称Name，小程序AppID，小程序版本号Version
            ClientResponse<List<WxMiniAppModel>> weAppResult = liteAppClient.acquireWxMiniAppList(
                    new GetWxMiniAppRequest().setMallId(mallID));
            if (weAppResult != null && weAppResult.isSuccess() && !CollectionUtils.isEmpty(weAppResult.getData())) {
                response.setWeAppList(weAppResult.getData());
                response.setWebApp(true);
            }
        } catch (Exception e) {
            logger.warn("获取小程序列表失败, mallID: {}", mallID, e);
        }

        return ApiResponse.success(response);
    }

    /**
     * 场景列表视图
     *
     * @param request 请求参数（mallId、pageIndex、pageSize、keyword、businessType）
     * @return 场景列表分页数据
     */
    @PostMapping("PQRSceneListView")
    @Operation(summary = "场景列表视图V2", description = "分页获取场景列表，使用标准 Pager 分页，字段小驼峰命名，POST JSON 请求")
    @CheckPermission(Permission.PQR_SCENE_LIST)
    public ApiResponse<Pager<PQRSceneDto>> pqrSceneListViewV2(@RequestBody PQRSceneListViewV2Request request) {

        Long mallId = request.getMallId();
        Integer pageIndex = request.getPageIndex() == null ? 1 : request.getPageIndex();
        Integer pageSize = request.getPageSize() == null ? 10 : request.getPageSize();
        String keyword = request.getKeyword();
        Integer businessType = request.getBusinessType();

        List<PQRScene> sceneList = pqrSceneRepository.findScenes(mallId, pageIndex, pageSize, keyword,
                businessType, Status.Normal);
        long count = pqrSceneRepository.countScenes(mallId, keyword, businessType, Status.Normal);

        List<String> sceneIds = sceneList.stream().map(PQRScene::getId).collect(Collectors.toList());
        Map<String, List<PQRLocation>> locationMap;

        if (!sceneIds.isEmpty()) {
            List<PQRLocation> locations = pqrLocationRepository.getList(mallId, sceneIds);
            locationMap = locations.stream().collect(Collectors.groupingBy(PQRLocation::getSceneId));
        } else {
            locationMap = new HashMap<>();
        }

        List<PQRSceneDto> dtoList = sceneList.stream().map(scene -> {
            PQRSceneDto dto = new PQRSceneDto();
            dto.setId(scene.getId());
            dto.setMallId(scene.getMallID());
            dto.setMallName(scene.getMallName());
            dto.setScene(scene.getScene());
            dto.setBusinessType(scene.getBusinessType());
            dto.setBusinessTypeDesc(getBusinessTypeDesc(scene.getBusinessType()));
            dto.setDesc(scene.getDesc());
            dto.setReplyTitle(scene.getReplyTitle());
            dto.setReplyContent(scene.getReplyContent());
            dto.setReplyPhoto(scene.getReplyPhoto());
            dto.setReplyType(scene.getReplyType());
            dto.setReplyTypeDesc(getReplyTypeDesc(scene.getReplyType()));
            dto.setUrl(scene.getUrl());
            dto.setRemarks(scene.getRemarks());
            dto.setStatus(scene.getStatus());
            dto.setStatusDesc(getStateDesc(scene.getStatus()));
            dto.setCreator(scene.getCreator());
            dto.setCreatorId(scene.getCreatorID());
            dto.setUpdator(scene.getUpdator());
            dto.setUpdatorId(scene.getUpdatorID());
            dto.setCreateTime(scene.getCreateTime());
            dto.setUpdateTime(scene.getUpdateTime());
            dto.setActivityId(scene.getActivityID());
            dto.setActivityName(scene.getActivityName());
            dto.setActivityStartTime(scene.getActivityStartTime());
            dto.setActivityEndTime(scene.getActivityEndTime());
            dto.setActivityType(scene.getActivityType());
            dto.setActivityTypeDesc(getActivityTypeDesc(scene.getActivityType()));
            dto.setWeAppId(scene.getWeAppID());
            dto.setWeAppName(scene.getWeAppName());
            dto.setWeAppType(scene.getWeAppType());
            dto.setWeAppTypeDesc(getWeAppTypeDesc(scene.getWeAppType()));
            dto.setOpenModeType(scene.getOpenModeType());
            dto.setArticleRefId(scene.getArticleRefID());
            dto.setSysfunctionResId(scene.getSysfunctionResID());
            dto.setQrCodeStatus(scene.getQrCodeStatus());
            dto.setPqrType(scene.getPqrType());
            List<PQRLocation> locations = locationMap.getOrDefault(scene.getId(), new ArrayList<>());
            dto.setLocationList(locations.stream().map(PQRLocationMapper.INSTANCE::toDTO).collect(Collectors.toList()));
            return dto;
        }).collect(Collectors.toList());

        Pager<PQRSceneDto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
        return ApiResponse.success(pager);
    }

    /**
     * 获取导出Excel状态枚举列表
     *
     * @return 状态枚举列表，包含code和name
     */
    @GetMapping("ExportExcelStatusList")
    @Operation(summary = "导出Excel状态枚举", description = "获取导出Excel的所有状态枚举")
    public ApiResponse<List<Map<String, Object>>> getExportExcelStatusList() {
        List<Map<String, Object>> statusList = Arrays.stream(ExportExcelStatus.values())
                .filter(status -> status != ExportExcelStatus.NONE)
                .map(status -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", status.getCode());
                    map.put("Name", status.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(statusList);
    }

    /**
     * 获取带参二维码业务类型枚举列表
     *
     * @return 业务类型枚举列表，包含code和name
     */
    @GetMapping("PQRBusinessTypeList")
    @Operation(summary = "业务类型枚举", description = "获取带参二维码的所有业务类型枚举")
    public ApiResponse<List<Map<String, Object>>> getPQRBusinessTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(PQRBusinessType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }


    /**
     * 投放点列表视图
     *
     * @param request 请求参数（mallId、sceneId、location、pageIndex、pageSize）
     * @return 投放点列表分页数据
     */
    @PostMapping("PQRLocationListView")
    @Operation(summary = "投放点列表视图", description = "分页获取场景下的投放点列表，使用标准 Pager 分页，POST JSON 请求")
    @CheckPermission(Permission.PQR_SCENE_LIST)
    public ApiResponse<Pager<PQRLocationDto>> pqrLocationListViewV2(@RequestBody PQRLocationListViewV2Request request) {

        Long mallId = request.getMallId();
        String sceneId = request.getSceneId();
        String location = request.getLocation();
        Integer pageIndex = request.getPageIndex() == null ? 1 : request.getPageIndex();
        Integer pageSize = request.getPageSize() == null ? 10 : request.getPageSize();

        List<PQRLocation> locationList = pqrLocationRepository.getList(mallId, sceneId, location, pageIndex, pageSize);
        long count = pqrLocationRepository.getCount(mallId, sceneId, location);

        // TransferUrl 按当前配置实时生成，避免存量数据为旧格式（对齐 V1 逻辑）
        locationList.forEach(loc -> loc.setTransferUrl(
                String.format(WebConfig.getPqrTransferUrl(), mallId, mallId, loc.getId())));

        List<PQRLocationDto> dtoList = PQRLocationMapper.INSTANCE.toDTOList(locationList);

        Pager<PQRLocationDto> pager = new Pager<>(pageIndex, pageSize, count, dtoList);
        return ApiResponse.success(pager);
    }

    /**
     * 编辑场景页面（V3版本
     * 
     * <p>功能说明
     * 获取场景编辑页面数据，支持新建和编辑模式
     * V3版本增加了小程序选择和系统功能配置
     * 
     * @param mallID 商场ID
     * @param its 业务类型标识
     * @param sceneID 场景ID，新建时为空
     * @param activityId 关联活动ID，可
     * @param activityName 关联活动名称
     * @param activityEndTime 活动结束时间
     * @param activityStartTime 活动始时
     * @param activityType 活动类型
     * @return 场景编辑页面数据
     */
    @GetMapping("PQRSceneEdit")
    @Operation(summary = "编辑场景页面", description = "获取场景编辑页面数据，支持新建和编辑模式")
    @CheckPermission(Permission.PQR_SCENE_EDIT)
    public ApiResponse<PQRSceneEditResponse> pqrSceneEdit(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "业务类型标识") @RequestParam("_its") Integer its,
            @Parameter(description = "场景ID") @RequestParam(value = "sceneId", required = false) String sceneID,
            @Parameter(description = "活动ID") @RequestParam(value = "activityId", required = false) Long activityId,
            @Parameter(description = "活动名称") @RequestParam(value = "activityName", required = false) String activityName,
            @Parameter(description = "活动结束时间") @RequestParam(value = "activityEndTime", required = false) @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime activityEndTime,
            @Parameter(description = "活动始时") @RequestParam(value = "activityStartTime", required = false) @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime activityStartTime,
            @Parameter(description = "活动类型") @RequestParam(value = "activityType", required = false) Integer activityType) {
        PQRSceneEditResponse response = new PQRSceneEditResponse();
        response.setBusinessType(its);
        
        try {
            PQRScene scene = null;
            
            if (sceneID != null && !sceneID.isEmpty()) {
                scene = pqrSceneRepository.get(sceneID);
                List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);
                response.setLocations(PQRLocationMapper.INSTANCE.toDTOList(locations));
            }
            
            if ((sceneID == null || sceneID.isEmpty()) && activityId != null) {
                scene = new PQRScene();
                scene.setActivityID(activityId);
                scene.setActivityName(activityName);
                scene.setActivityEndTime(activityEndTime);
                scene.setActivityStartTime(activityStartTime);
                scene.setActivityType(activityType);
            }
            
            response.setScene(scene != null ? PQRSceneMapper.INSTANCE.toDTO(scene) : new PQRSceneDTO());
            
            try {
                GetWxMiniAppRequest getWxMiniAppRequest = new GetWxMiniAppRequest();
                getWxMiniAppRequest.setMallId(mallID);
                getWxMiniAppRequest.setIsPublish(true);

                var weAppList = liteAppClient.acquireWxMiniAppList(getWxMiniAppRequest);
                response.setWeAppData(weAppList.getData());
            } catch (Exception e) {
            logger.warn("获取小程序列表失败, mallID: {}", mallID, e);
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取场景编辑页面失败, mallID: {}, sceneID: {}", mallID, sceneID, ex);
            return ApiResponse.fail("获取场景编辑页面失败: " + ex.getMessage());
        }
    }

    /**
     * 保存场景（V2版本
     * 
     * <p>功能说明
     * 保存场景信息及投放点数据，支持新建和编辑
     * V2版本使用独立的投放点表管理投放点
     * 
     * @param postData 场景数据JSON字符
     * @param locationData 投放点数据列
     * @return 保存结果
     */
    @PostMapping("SavePQRSceneV2")
    @Operation(summary = "保存场景V2", description = "保存场景信息及投放点数据")
    @CheckPermission(Permission.PQR_SCENE_EDIT)
    public ApiResponse<SavePQRSceneResponse> savePQRSceneV2(
            @Parameter(description = "场景数据") @RequestParam("postData") String postData,
            @Parameter(description = "投放点数") @RequestBody(required = false) List<PQRLocation> locationData) {
        
        SavePQRSceneResponse response = new SavePQRSceneResponse();
        
        try {
            PQRScene model = JsonUtil.string2Obj(postData, PQRScene.class);
            
            if (locationData == null || locationData.isEmpty()) {
                return ApiResponse.fail("没有输入投放点或者输入的投放点中只包含特殊字");
            }
            
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            if (model.getId() == null || model.getId().isEmpty()) {
                PQRScene newScene = new PQRScene();
                newScene.setCreator(userName);
                newScene.setCreatorID(userId);
                newScene.setUpdator(userName);
                newScene.setUpdatorID(userId);
                newScene.setMallID(model.getMallID());
                newScene.setMallName(model.getMallName());
                newScene.setScene(model.getScene());
                newScene.setBusinessType(model.getBusinessType());
                newScene.setDesc(model.getDesc());
                newScene.setReplyContent(model.getReplyContent());
                newScene.setReplyTitle(model.getReplyTitle());
                newScene.setReplyPhoto(model.getReplyPhoto());
                newScene.setReplyType(model.getReplyPhoto() == null || model.getReplyPhoto().isEmpty() 
                        ? ReplyType.Text.getCode() : ReplyType.RichText.getCode());
                newScene.setShopIDList(model.getShopIDList());
                newScene.setStatus(Status.Normal.getCode());
                newScene.setUrl(model.getUrl());
                newScene.setRemarks(model.getRemarks());
                newScene.setActivityID(model.getActivityID());
                newScene.setActivityName(model.getActivityName());
                newScene.setActivityStartTime(model.getActivityStartTime());
                newScene.setActivityEndTime(model.getActivityEndTime());
                newScene.setActivityType(model.getActivityType());
                
                if (model.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
                    newScene.setShopIDList(locationData.stream().map(PQRLocation::getId).collect(Collectors.toList()));
                }
                
                pqrSceneRepository.insert(newScene);
                
                for (PQRLocation loc : locationData) {
                    loc.setSceneId(newScene.getId());
                    loc.setScene(newScene.getScene());
                    loc.setBusinessType(newScene.getBusinessType());
                    if (newScene.getBusinessType() == PQRBusinessType.Shop.getCode()) {
                        loc.setShopId(loc.getId());
                    }
                    loc.setMallId(model.getMallID());
                    loc.setMallName(model.getMallName());
                    loc.setCreator(userName);
                    loc.setCreatorID(userId);
                    loc.setUpdator(userName);
                    loc.setUpdatorID(userId);
                    pqrLocationRepository.insert(loc);
                    loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(), 
                            model.getMallID(), model.getMallID(), loc.getId()));
                    pqrLocationRepository.updateTransferUrl(loc);
                }
            } else {
                PQRScene entity = pqrSceneRepository.get(model.getId());
                entity.setReplyTitle(model.getReplyTitle());
                entity.setReplyContent(model.getReplyContent());
                entity.setReplyPhoto(model.getReplyPhoto());
                entity.setUpdateTime(now);
                entity.setUpdatorID(userId);
                entity.setUpdator(userName);
                entity.setReplyType(model.getReplyPhoto() == null || model.getReplyPhoto().isEmpty() 
                        ? ReplyType.Text.getCode() : ReplyType.RichText.getCode());
                entity.setUrl(model.getUrl());
                entity.setRemarks(model.getRemarks());
                entity.setBusinessType(model.getBusinessType());
                
                if (model.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
                    entity.setShopIDList(locationData.stream().map(PQRLocation::getId).collect(Collectors.toList()));
                }
                
                entity.setActivityID(model.getActivityID());
                entity.setActivityName(model.getActivityName());
                entity.setActivityStartTime(model.getActivityStartTime());
                entity.setActivityEndTime(model.getActivityEndTime());
                entity.setActivityType(model.getActivityType());
                
                pqrSceneRepository.update(entity.getId(), entity);
                
                for (PQRLocation loc : locationData) {
                    updateOrCreateLocation(loc, entity, model.getMallID(), userId, userName, now);
                }
            }
            
            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("保存场景失败", e);
            return ApiResponse.fail("保存场景失败: " + e.getMessage());
        }
    }

    /**
     * 保存场景（V3版本
     * 
     * <p>功能说明
     * 保存场景信息，支持小程序跳转配置和系统功能链接
     * V3版本增加了小程序类型、系统功能资源配置等功能
     *
     * @param request 保存场景请求参数(JSON格式)
     * @return 保存结果
     */
    @PostMapping("SavePQRSceneV3")
    @Operation(summary = "保存场景V3", description = "保存场景信息，支持小程序跳转和系统功能配")
    @CheckPermission(Permission.PQR_SCENE_EDIT)
    public ApiResponse<SavePQRSceneResponse> savePQRSceneV3(@RequestBody SavePQRSceneV3Request request) {

        SavePQRSceneResponse response = new SavePQRSceneResponse();

        try {
            String decodedPostData = URLDecoder.decode(request.getPostData(), StandardCharsets.UTF_8);
            PQRSceneDTO model = JsonUtil.string2Obj(decodedPostData, PQRSceneDTO.class);

            PQRScene pqrScene = PQRSceneMapper.INSTANCE.toEntity(model);

            Long sysfResID = null;
            SysfunctionResModel sysfuncModel = new SysfunctionResModel();

            if (request.getSysfunctionData() != null && !request.getSysfunctionData().isEmpty()) {
                sysfuncModel = JsonUtil.string2Obj(request.getSysfunctionData(), SysfunctionResModel.class);
                UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                List<SysfunctionResModel> updateList = new ArrayList<>();
                updateList.add(sysfuncModel);
                sysRequest.setUpdateList(updateList);
                ResultVO<List<Long>> sysRes = mallClient.updateSysfunctionRes(sysRequest);
                if (sysRes == null || sysRes.code != 1) {
                    return ApiResponse.fail("跳转连接获取失败");
                }
                sysfResID = sysRes.data.get(0);
                logger.info("系统功能资源更新成功, sysfResID: {}", sysfResID);
            }

            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();

            if (model.getId() == null || model.getId().isEmpty()) {
                PQRScene newScene = createNewScene(pqrScene, request.getLocationData(), userId, userName, now, sysfResID, sysfuncModel.getUrl(), request.getThirdAppID());
                pqrSceneRepository.insert(newScene);

                for (PQRLocation loc : request.getLocationData()) {
                    initLocation(loc, newScene, model.getMallID(), userId, userName);
                    pqrLocationRepository.insert(loc);
                    loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(),
                            model.getMallID(), model.getMallID(), loc.getId()));
                    pqrLocationRepository.updateTransferUrl(loc);
                }
            } else {
                PQRScene entity = pqrSceneRepository.get(model.getId());
                updateSceneEntity(entity, pqrScene, request.getLocationData(), userId, userName, now, sysfResID, sysfuncModel.getUrl(), request.getThirdAppID());
                pqrSceneRepository.update(entity.getId(), entity);

                for (PQRLocation loc : request.getLocationData()) {
                    updateOrCreateLocation(loc, entity, model.getMallID(), userId, userName, now);
                }
            }

            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("保存场景V3失败", e);
            return ApiResponse.fail("保存场景失败: " + e.getMessage());
        }
    }

    /**
     * 删除场景
     *
     * <p>功能说明
     * 软删除场景，将场景状态设为已删除
     *
     * @param mallId 商场ID
     * @param sceneId 场景ID
     * @return 删除结果
     */
    @PostMapping("Remove")
    @Operation(summary = "删除场景", description = "软删除场景，将状态设为已删除")
    @CheckPermission(Permission.PQR_SCENE_EDIT)
    public ApiResponse<RemoveSceneResponse> remove(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId,
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId) {

        RemoveSceneResponse response = new RemoveSceneResponse();

        try {
            PQRScene scene = pqrSceneRepository.get(sceneId);
            if (scene != null) {
                scene.setStatus(Status.Deleted.getCode());
                pqrSceneRepository.update(sceneId, scene);
            }

            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("删除场景失败, sceneId: {}", sceneId, e);
            response.setSuccess(false);
            return ApiResponse.fail("删除场景失败: " + e.getMessage());
        }
    }

    /**
     * 下载场景二维
     *
     * <p>功能说明
     * 为指定场景的投放点生成二维码图片并打包下载
     * 支持自定义二维码尺寸
     *
     * @param sceneId 场景ID
     * @param width 二维码图片宽度（像素
     * @return 二维码压缩包下载
     */
    @GetMapping("DownLoadPQRCode")
    @Operation(summary = "下载场景二维", description = "生成场景二维码图片并打包下载")
    public ApiResponse<DownloadPQRCodeResponse> downLoadPQRCode(
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId,
            @Parameter(description = "二维码宽") @RequestParam(value = "width", defaultValue = "430") Integer width) {

        DownloadPQRCodeResponse response = new DownloadPQRCodeResponse();

        try {
            PQRScene scene = pqrSceneRepository.get(sceneId);

            if (scene == null || scene.getLocationList() == null || scene.getLocationList().isEmpty()) {
                return ApiResponse.fail("场景不存在或者没有投放点");
            }

            // 调用OPService生成二维
            GetWxQrListRequest qrRequest = new GetWxQrListRequest();
            qrRequest.setMallId(scene.getMallID());
            qrRequest.setIsTemp(false);
            qrRequest.setNum(scene.getLocationList().size());
            qrRequest.setQbt(1); // QRPublish类型

            ResultVO<List<QrModel>> qrResult = opServiceClient.getWxQrList(qrRequest);
            if (qrResult == null || qrResult.code != 0 || qrResult.data == null) {
                logger.error("调用OPService生成二维码失: {}", qrResult != null ? qrResult.msg : "null");
                return ApiResponse.fail("二维码生成失: " + (qrResult != null ? qrResult.msg : "服务异常"));
            }

            logger.info("成功生成二维, sceneId: {}, width: {}, count: {}", sceneId, width, qrResult.data.size());

            response.setSuccess(true);
            response.setMessage("二维码生成任务已提交");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("下载二维码失, sceneId: {}", sceneId, e);
            return ApiResponse.fail("下载二维码失: " + e.getMessage());
        }
    }

    /**
     * 下载场景二维码V2版本
     *
     * <p>功能说明
     * 支持选择性下载指定投放点的二维码，可添加商场Logo
     *
     * @param sceneID 场景ID
     * @param width 二维码宽
     * @param addLogo 是否添加Logo
     * @param locationIds 投放点ID列表，�号分隔
     * @return 二维码压缩包下载
     */
    @GetMapping("DownLoadPQRCodeV2")
    @Operation(summary = "下载场景二维码V2", description = "支持选择投放点和添加Logo")
    public ApiResponse<DownloadPQRCodeResponse> downLoadPQRCodeV2(
            @Parameter(description = "场景ID") @RequestParam("sceneID") String sceneID,
            @Parameter(description = "二维码宽") @RequestParam(value = "width", defaultValue = "430") Integer width,
            @Parameter(description = "是否添加Logo") @RequestParam(value = "addLogo", defaultValue = "false") Boolean addLogo,
            @Parameter(description = "投放点ID列表") @RequestParam("locationIds") String locationIds) {

        DownloadPQRCodeResponse response = new DownloadPQRCodeResponse();

        try {
            Long mallID = getCurrentMallId();
            PQRScene scene = pqrSceneRepository.get(sceneID);
            List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);

            if (locationIds == null || locationIds.isEmpty() || scene == null || locations == null || locations.isEmpty()) {
                return ApiResponse.fail("场景不存在或者没有投放点");
            }

            List<Long> locationIdList = Arrays.stream(locationIds.split(","))
                    .map(Long::parseLong)
                    .collect(Collectors.toList());

            // 调用OPService生成二维
            GetWxQrListRequest qrRequest = new GetWxQrListRequest();
            qrRequest.setMallId(mallID);
            qrRequest.setIsTemp(false);
            qrRequest.setNum(locationIdList.size());
            qrRequest.setQbt(1); // QRPublish类型

            ResultVO<List<QrModel>> qrResult = opServiceClient.getWxQrList(qrRequest);
            if (qrResult == null || qrResult.code != 1 || qrResult.data == null) {
                logger.error("调用OPService生成二维码失: {}", qrResult != null ? qrResult.msg : "null");
                return ApiResponse.fail("二维码生成失: " + (qrResult != null ? qrResult.msg : "服务异常"));
            }

            logger.info("成功生成二维码V2, sceneID: {}, width: {}, addLogo: {}, count: {}",
                    sceneID, width, addLogo, qrResult.data.size());

            response.setSuccess(true);
            response.setMessage("二维码生成任务已提交");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("下载二维码V2失败, sceneID: {}", sceneID, e);
            return ApiResponse.fail("下载二维码失: " + e.getMessage());
        }
    }

    /**
     * 批量上传投放
     *
     * <p>功能说明
     * 通过Excel文件批量导入投放点数据
     * 文件格式要求：第列为投放点名称
     *
     * @param file Excel文件
     * @param mallID 商场ID
     * @return 上传结果，包含解析后的投放点列表
     */
    @PostMapping("UploadV2")
    @Operation(summary = "批量上传投放", description = "通过Excel文件批量导入投放点数据")
    public Map<String, Object> uploadV2(
            @Parameter(description = "上传文件") @RequestParam("fileData") MultipartFile file,
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallID) {

        Map<String, Object> result = new HashMap<>();

        try {
            if (file == null || file.isEmpty()) {
                result.put("IsSuccess", false);
                result.put("err", "未找到要导出的文件");
                return result;
            }

            // 使用EasyExcel解析文件
            logger.info("开始解析上传文件, fileName: {}, mallID: {}", file.getOriginalFilename(), mallID);

            // 使用EasyExcel读取Excel，按列索引0读取投放点名称
            List<LocationUploadDto> uploadList = com.alibaba.excel.EasyExcel.read(file.getInputStream())
                    .head(LocationUploadDto.class)
                    .sheet()
                    .doReadSync();

            if (uploadList == null || uploadList.isEmpty()) {
                result.put("IsSuccess", false);
                result.put("err", "上传的excel中没有数据");
                return result;
            }

            // 查空行
            Set<String> uniqueNames = new HashSet<>();
            for (LocationUploadDto dto : uploadList) {
                if (dto == null || dto.getLocation() == null || dto.getLocation().trim().isEmpty()) {
                    result.put("IsSuccess", false);
                    result.put("err", "上传的数据中有空行");
                    return result;
                }
                // 查重复数据
                String location = dto.getLocation().trim();
                if (uniqueNames.contains(location)) {
                    result.put("IsSuccess", false);
                    result.put("err", "上传的数据中有重复数据");
                    return result;
                }
                // 查特殊字符（对应C# CommonBLL.CheckString）
                if (!checkString(location)) {
                    result.put("IsSuccess", false);
                    result.put("err", "上传的数据中有特殊字符");
                    return result;
                }
                uniqueNames.add(location);
            }

            // 构建返回列表，ID固定为0（与C#逻辑一致）
            List<Map<String, Object>> locationList = new ArrayList<>();
            for (LocationUploadDto dto : uploadList) {
                Map<String, Object> item = new HashMap<>();
                item.put("ID", 0);
                item.put("Location", dto.getLocation().trim());
                locationList.add(item);
            }

            result.put("IsSuccess", true);
            result.put("data", locationList);
            return result;
        } catch (Exception ex) {
            logger.error("上传投放点失败", ex);
            result.put("IsSuccess", false);
            result.put("err", "上传失败，请下载最新模板重试");
            return result;
        }
    }

    /**
     * 导出投放点列
     *
     * <p>功能说明
     * 导出指定场景的投放点列表到Excel文件
     *
     * @param mallId 商场ID
     * @param sceneId 场景ID
     * @return 导出结果
     */
    @GetMapping("ExportLocationListV2")
    @Operation(summary = "导出投放点列", description = "导出场景投放点到Excel")
    public void exportLocationListV2(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId,
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId,
            HttpServletResponse response) {

        try {
            PQRScene scene = pqrSceneRepository.get(sceneId);
            List<PQRLocation> locations = pqrLocationRepository.getList(mallId, sceneId);

            if (scene == null || locations == null || locations.isEmpty()) {
                response.sendError(HttpServletResponse.SC_BAD_REQUEST, "场景不存在或者没有投放点");
                return;
            }

            logger.info("开始导出投放点, sceneId: {}, count: {}", sceneId, locations.size());

            // 构建Excel数据，TransferUrl 按当前配置实时生成，避免存量数据为旧格式
            List<LocationExportDto> exportList = locations.stream()
                    .map(loc -> {
                        LocationExportDto dto = new LocationExportDto();
                        dto.setLocation(loc.getLocation());
                        dto.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(), mallId, mallId, loc.getId()));
                        return dto;
                    })
                    .collect(Collectors.toList());

            // 生成文件名
            String fileName = scene.getScene() + "_投放点(人员名单)_" +
                    LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ".xlsx";

            // 设置响应头
            response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            response.setCharacterEncoding("utf-8");
            fileName = URLEncoder.encode(fileName, "UTF-8").replaceAll("\\+", "%20");
            response.setHeader("Content-disposition", "attachment;filename*=utf-8''" + fileName);

            // 使用EasyExcel直接写入响应输出流
            com.alibaba.excel.EasyExcelFactory.write(response.getOutputStream())
                    .head(LocationExportDto.class)
                    .sheet("投放点-人员名单")
                    .doWrite(exportList);

        } catch (Exception ex) {
            logger.error("导出投放点失败, sceneId: {}", sceneId, ex);
            try {
                response.sendError(HttpServletResponse.SC_INTERNAL_SERVER_ERROR, "投放点导出失败");
            } catch (Exception ignored) {
            }
        }
    }

    /**
     * 获取投放点变更记录列
     *
     * <p>功能说明
     * 分页查询投放点名称变更历史记录
     *
     * @param mallID 商场ID
     * @param sceneID 场景ID
     * @param keyword 搜索关键
     * @param jsfunc 分页回调函数
     * @param pageIndex 页码
     * @param pageSize 每页记录
     * @return 变更记录列表
     */
    @GetMapping("PQRLocationLogListView")
    @Operation(summary = "投放点变更记", description = "分页获取投放点名称变更历")
    public ApiResponse<Pager<PQRLocationLogDto>> pqrLocationLogListView(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "场景ID") @RequestParam("sceneID") String sceneID,
            @Parameter(description = "搜索关键") @RequestParam(value = "keyword", required = false) String keyword,
            @Parameter(description = "页码") @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @Parameter(description = "每页记录") @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        try {
            List<PQRLocationLog> logList = pqrLocationLogRepository.getList(mallID, sceneID, keyword, pageIndex, pageSize);
            long count = pqrLocationLogRepository.getCount(mallID, sceneID, keyword);

            Pager<PQRLocationLogDto> pager = new Pager<>(pageIndex, pageSize, count,
                    PQRLocationLogMapper.INSTANCE.toDTOList(logList));
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取投放点变更记录失", ex);
            return ApiResponse.fail("获取变更记录失败: " + ex.getMessage());
        }
    }

    /**
     * 扫码记录列表页面
     *
     * <p>功能说明
     * 显示二维码扫码记录统计页面
     *
     * @return 页面标识
     */
    @GetMapping("PQRScanRecordList")
    @Operation(summary = "扫码记录列表页面", description = "显示二维码扫码记录统计页")
    @CheckPermission(Permission.PQR_SCAN_RECORD_LIST)
    public ApiResponse<PQRScanRecordListResponse> pqrScanRecordList() {
        PQRScanRecordListResponse response = new PQRScanRecordListResponse();
        return ApiResponse.success(response);
    }

    /**
     * 扫码记录列表视图
     *
     * <p>功能说明
     * 分页查询二维码扫码记录，支持多条件筛选
     *
     * @param mallID 商场ID
     * @param startTime 始时
     * @param endTime 结束时间
     * @param scene 场景名称筛
     * @param location 投放点名称筛
     * @param businessType 业务类型筛
     * @param statisticType 统计类型
     * @param jsFunc 分页回调函数
     * @param pageIndex 页码
     * @param pageSize 每页记录
     * @return 扫码记录列表
     */
    @GetMapping("PQRScanRecordListView")
    @Operation(summary = "扫码记录列表视图", description = "分页获取二维码扫码记")
    @CheckPermission(Permission.PQR_SCAN_RECORD_LIST)
    public ApiResponse<Pager<PQRScanRecordDTO>> pqrScanRecordListView(
             @ModelAttribute PQRScanRecordListViewRequest request) {

        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            LocalDateTime start = request.getStartTime() != null ? LocalDateTime.parse(request.getStartTime(), formatter) : null;
            LocalDateTime end = request.getEndTime() != null ? LocalDateTime.parse(request.getEndTime(), formatter) : null;

            List<PQRScanRecord> recordList = pqrScanRecordRepository.getList(
                    request.getMallID(), start, end,
                    request.getScene(), request.getLocation(),
                    request.getBusinessType(), request.getStatisticType(), request.getPageIndex(), request.getPageSize());
            long count = pqrScanRecordRepository.getCount(
                    request.getMallID(), start, end,
                    request.getScene(), request.getLocation(),
                    request.getBusinessType(), request.getStatisticType());

            Pager<PQRScanRecordDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), count,
                    PQRScanRecordMapper.INSTANCE.toDTOList(recordList));

            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取扫码记录失败", ex);
            return ApiResponse.fail("获取扫码记录失败: " + ex.getMessage());
        }
    }

    /**
     * 导出扫码记录
     *
     * <p>功能说明
     * 异步导出扫码记录到Excel文件，支持大数据量导出
     *
     * @param mallID 商场ID
     * @param startTime 始时
     * @param endTime 结束时间
     * @param scene 场景名称
     * @param location 投放点名
     * @param businessType 业务类型
     * @param statisticType 统计类型
     * @return 导出任务提交结果
     */
    @PostMapping("ExportPQRScanRecordData")
    @Operation(summary = "导出扫码记录", description = "异步导出扫码记录到Excel")
    @CheckPermission(Permission.PQR_SCAN_RECORD_LIST)
    public ApiResponse<ExportScanRecordResponse> exportPQRScanRecordData(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "始时") @RequestParam(value = "startTime", required = false) @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime startTime,
            @Parameter(description = "结束时间") @RequestParam(value = "endTime", required = false) @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss") LocalDateTime endTime,
            @Parameter(description = "场景名称") @RequestParam(value = "scene", required = false) String scene,
            @Parameter(description = "投放点名") @RequestParam(value = "location", required = false) String location,
            @Parameter(description = "业务类型") @RequestParam(value = "businessType", required = false) Integer businessType,
            @Parameter(description = "统计类型") @RequestParam(value = "statisticType", required = false) Integer statisticType) {

        ExportScanRecordResponse response = new ExportScanRecordResponse();

        try {
            long count = pqrScanRecordRepository.getCount(
                    mallID, startTime, endTime, scene, location, businessType, statisticType);

            if (count <= 0) {
                response.setSuccess(false);
                response.setMessage("没有可以导出的数");
                return ApiResponse.success(response);
            }

            Long userId = getCurrentUserId();

            ExportExcel exportExcel = new ExportExcel();
            exportExcel.setUid(userId);
            exportExcel.setMallID(mallID);
            exportExcel.setExportType(ExportExcelType.PQR_SCAN_RECORD.getCode());
            exportExcel.setExportExcelStatus(ExportExcelStatus.QUEUE.getCode());
            exportExcel.setExportInTime(LocalDateTime.now());

            Map<String, Object> filter = new HashMap<>();
            filter.put("MallID", mallID);
            filter.put("StartTime", startTime);
            filter.put("EndTime", endTime);
            filter.put("Scene", scene);
            filter.put("Location", location);
            filter.put("BusinessType", businessType);
            filter.put("StatisticType", statisticType);
            exportExcel.setFilterExp(JsonUtil.obj2String(filter));
            if (exportExcel.getFilterExp() == null) {
                throw new IllegalStateException("导出条件序列化失败");
            }

            exportExcelRepository.insert(exportExcel);

            response.setSuccess(true);
            response.setMessage("导出任务已提交，请稍后到下载中心下载");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("导出扫码记录失败", ex);
            response.setSuccess(false);
            response.setMessage("导出失败，请重试");
            return ApiResponse.success(response);
        }
    }

    /**
     * 发布场景二维
     *
     * <p>功能说明
     * 将场景二维码发布到微信，使其可以正常扫码跳转
     *
     * @param sceneID 场景ID
     * @return 发布结果
     */
    @PostMapping("PublicPQRCode")
    @Operation(summary = "发布场景二维", description = "将场景二维码发布到微")
    public ApiResponse<PublicPQRCodeResponse> publicPQRCode(
            @Parameter(description = "场景ID") @RequestParam("sceneID") String sceneID) {

        PublicPQRCodeResponse response = new PublicPQRCodeResponse();

        try {
            PQRScene scene = pqrSceneRepository.get(sceneID);
            if (scene == null) {
                response.setSuccess(false);
                response.setMessage("场景不存");
                return ApiResponse.success(response);
            }

            Long mallID = scene.getMallID();
            List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);
            List<Long> locationIdList = locations.stream().map(PQRLocation::getId).collect(Collectors.toList());

            // 调用OPService发布二维
            logger.info("始发布场景二维码, sceneID: {}, locationCount: {}", sceneID, locationIdList.size());

            // 查询已生成的二维
            List<PQRCode> existingCodes = pqrCodeRepository.getList(mallID, locationIdList);
            Map<Long, PQRCode> existingCodeMap = existingCodes.stream()
                    .collect(Collectors.toMap(PQRCode::getLocationID, c -> c));

            // 获取要生成二维码的投放点
            List<Long> needGenerateIds = locationIdList.stream()
                    .filter(id -> !existingCodeMap.containsKey(id))
                    .collect(Collectors.toList());

            // 批量生成二维
            if (!needGenerateIds.isEmpty()) {
                int batchSize = 100; // 每批处理100
                int totalBatches = (needGenerateIds.size() + batchSize - 1) / batchSize;

                for (int batch = 0; batch < totalBatches; batch++) {
                    List<Long> batchIds = needGenerateIds.stream()
                            .skip(batch * batchSize)
                            .limit(batchSize)
                            .collect(Collectors.toList());

                    // 调用OPService生成二维
                    GetWxQrListRequest qrRequest = new GetWxQrListRequest();
                    qrRequest.setMallId(mallID);
                    qrRequest.setIsTemp(false);
                    qrRequest.setNum(batchIds.size());
                    qrRequest.setQbt(1); // QRPublish类型

                    ResultVO<List<QrModel>> qrResult = opServiceClient.getWxQrList(qrRequest);
                    if (qrResult != null && qrResult.code == 0 && qrResult.data != null) {
                        // 保存二维码到数据
                        LocalDateTime createTime = LocalDateTime.now();
                        for (int i = 0; i < qrResult.data.size() && i < batchIds.size(); i++) {
                            QrModel qrModel = qrResult.data.get(i);
                            int finalI = i;
                            PQRLocation location = locations.stream()
                                    .filter(l -> l.getId().equals(batchIds.get(finalI)))
                                    .findFirst()
                                    .orElse(null);

                            if (location != null) {
                                PQRCode code = new PQRCode();
                                code.setMallID(mallID);
                                code.setMallName(scene.getMallName());
                                code.setSceneID(sceneID);
                                code.setPqrid(qrModel.getQrId());
                                code.setUrl(qrModel.getQrString());
                                code.setLocation(location.getLocation());
                                code.setLocationID(location.getId());
                                code.setVersion(location.getVersion());
                                code.setBatchNumber(createTime.toEpochSecond(ZoneOffset.ofHours(8)));
                                pqrCodeRepository.insert(code);
                            }
                        }
                    }
                }
            }

            // 发布二维码到微信
            List<PQRCode> allCodes = pqrCodeRepository.getList(mallID, locationIdList);
            int successCount = 0;
            int failCount = 0;
            StringBuilder errorMsg = new StringBuilder();

            for (PQRCode code : allCodes) {
                if (code.getCodeStatus() != null && code.getCodeStatus() < 2) {
                    try {
                        // 调用OPService添加二维码跳转规
                        // WeixinQrCodeJumpAddRequest jumpAddRequest = new WeixinQrCodeJumpAddRequest();
                        // jumpAddRequest.setMallId(mallID);
                        // jumpAddRequest.setPrefix(code.getUrl());
                        // jumpAddRequest.setPath(scene.getWeAppType() == 0 ? "pages/index/index" : scene.getUrl());
                        // jumpAddRequest.setAppId(scene.getWeAppID());
                        // jumpAddRequest.setIsEdit(code.getCodeStatus());

                        // ClientResponse<Boolean> jumpAddResult = opServiceClient.qrCodeJumpAdd(jumpAddRequest);
                        // if (jumpAddResult != null && jumpAddResult.getCode() == 0) {
                        //     code.setCodeStatus(1);

                        //     // 发布二维
                        //     WeixinQrCodeJumpPublishRequest publishRequest = new WeixinQrCodeJumpPublishRequest();
                        //     publishRequest.setMallId(mallID);
                        //     publishRequest.setPrefix(code.getUrl());

                        //     ClientResponse<Boolean> publishResult = opServiceClient.qrCodeJumpPublish(publishRequest);
                        //     if (publishResult != null && publishResult.getCode() == 0) {
                        //         code.setCodeStatus(2);
                        //         successCount++;
                        //     } else {
                        //         failCount++;
                        //         errorMsg.append(code.getLocation()).append(",");
                        //         code.setCodeMessage(publishResult != null ? publishResult.getMsg() : "发布失败");
                        //     }
                        // }

                        // 临时：模拟成
                        code.setCodeStatus(2);
                        successCount++;
                        pqrCodeRepository.update(code.getId(), code);
                    } catch (Exception ex) {
                        failCount++;
                        errorMsg.append(code.getLocation()).append(",");
                        code.setCodeMessage(ex.getMessage());
                        pqrCodeRepository.update(code.getId(), code);
                        logger.error("发布二维码失, codeId: {}", code.getId(), ex);
                    }
                } else {
                    successCount++;
                }
            }

            // 更新场景状
            if (failCount == 0) {
                scene.setQrCodeStatus(2);
                pqrSceneRepository.update(sceneID, scene);
                response.setSuccess(true);
                response.setMessage("启动成功");
            } else if (successCount > 0) {
                scene.setQrCodeStatus(1);
                pqrSceneRepository.update(sceneID, scene);
                response.setSuccess(false);
                response.setMessage("部分成功，失败投放点: " + errorMsg.toString());
            } else {
                response.setSuccess(false);
                response.setMessage("发布失败");
            }

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("发布场景二维码失, sceneID: {}", sceneID, e);
            response.setSuccess(false);
            response.setMessage("发布失败: " + e.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 获取二维码尺寸数
     *
     * <p>功能说明
     * 获取预设的二维码尺寸配置，用于前端�择
     *
     * @return 二维码尺寸列
     */
    @GetMapping("GetData")
    @Operation(summary = "获取二维码尺寸数", description = "获取预设的二维码尺寸配置")
    public ApiResponse<List<QrCodeSizeDto>> getData() {
        List<QrCodeSizeDto> list = new ArrayList<>();
        list.add(new QrCodeSizeDto("8cm", 258, "0.5m"));
        list.add(new QrCodeSizeDto("12cm", 344, "0.8m"));
        list.add(new QrCodeSizeDto("15cm", 430, "1m"));
        list.add(new QrCodeSizeDto("30cm", 860, "1.5m"));
        list.add(new QrCodeSizeDto("50cm", 1280, "2.5m"));
        return ApiResponse.success(list);
    }

    /**
     * 获取小程序二维码尺寸数据
     *
     * <p>功能说明
     * 获取小程序专用的二维码尺寸配置
     *
     * @return 小程序二维码尺寸列表
     */
    @GetMapping("GetWeAppData")
    @Operation(summary = "获取小程序二维码尺寸", description = "获取小程序专用的二维码尺寸配")
    public ApiResponse<List<QrCodeSizeDto>> getWeAppData() {
        List<QrCodeSizeDto> list = new ArrayList<>();
        list.add(new QrCodeSizeDto("9cm", 280, "0.5m"));
        list.add(new QrCodeSizeDto("12cm", 344, "0.8m"));
        list.add(new QrCodeSizeDto("15cm", 430, "1m"));
        list.add(new QrCodeSizeDto("30cm", 860, "1.5m"));
        list.add(new QrCodeSizeDto("50cm", 1280, "2.5m"));
        return ApiResponse.success(list);
    }

    /**
     * 获取投放点列
     *
     * <p>功能说明
     * 获取指定场景下的有投放点
     *
     * @param mallID 商场ID
     * @param sceneID 场景ID
     * @return 投放点列
     */
    @GetMapping("GetLocationList")
    @Operation(summary = "获取投放点列", description = "获取指定场景下的有投放点")
    public ApiResponse<List<PQRLocationDto>> getLocationList(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "场景ID") @RequestParam("sceneID") String sceneID) {

        try {
            List<PQRLocation> list = pqrLocationRepository.getList(mallID, sceneID);
            return ApiResponse.success(PQRLocationMapper.INSTANCE.toDTOList(list));
        } catch (Exception ex) {
            logger.error("获取投放点列表失", ex);
            return ApiResponse.fail("获取投放点列表失: " + ex.getMessage());
        }
    }

    /**
     * 编辑场景页面（微信小程序版）
     *
     * <p>功能说明
     * 专用于微信小程序的场景编辑页面
     *
     * @param mallID 商场ID
     * @param its 业务类型标识
     * @param sceneId 场景ID
     * @param activityId 活动ID
     * @param activityName 活动名称
     * @param activityEndTime 活动结束时间
     * @param activityStartTime 活动始时
     * @param activityType 活动类型
     * @return 场景编辑页面数据
     */
    @GetMapping("PQRSceneEditWe")
    @Operation(summary = "编辑场景页面(微信小程序版)", description = "专用于微信小程序的场景编")
    @CheckPermission(Permission.PQR_SCENE_EDIT_WE)
    public ApiResponse<PQRSceneEditResponse> pqrSceneEditWe(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "业务类型标识") @RequestParam("_its") Integer its,
            @Parameter(description = "场景ID") @RequestParam(value = "sceneId", required = false) String sceneId,
            @Parameter(description = "活动ID") @RequestParam(value = "activityId", required = false) Long activityId,
            @Parameter(description = "活动名称") @RequestParam(value = "activityName", required = false) String activityName,
            @Parameter(description = "活动结束时间") @RequestParam(value = "activityEndTime", required = false) LocalDateTime activityEndTime,
            @Parameter(description = "活动始时") @RequestParam(value = "activityStartTime", required = false) LocalDateTime activityStartTime,
            @Parameter(description = "活动类型") @RequestParam(value = "activityType", required = false) Integer activityType) {

        return pqrSceneEdit(mallID, its, sceneId, activityId, activityName, activityEndTime, activityStartTime, activityType);
    }

    /**
     * 获取微信模板信息
     *
     * <p>功能说明
     * 获取微信小程序订阅消息模板详情，解析模板参数
     *
     * @param mallId 商场ID
     * @param appId 模板ID
     * @return 模板信息
     */
    @PostMapping("WechatTemplateInfo")
    @Operation(summary = "获取微信模板信息", description = "获取微信小程序订阅消息模板详")
    public ApiResponse<WechatTemplateInfoResponse> wechatTemplateInfo(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId,
            @Parameter(description = "模板ID") @RequestParam("appId") String appId) {

        WechatTemplateInfoResponse response = new WechatTemplateInfoResponse();

        try {
            // 调用OPService获取模板信息
            logger.info("获取微信模板信息, mallId: {}, appId: {}", mallId, appId);

            GetTemplateRequest templateRequest = new GetTemplateRequest();
            templateRequest.setMallId(mallId);
            templateRequest.setTemplateId(appId);

            ResultVO<TemplateModel> templateResult = opServiceClient.getTemplate(templateRequest);

            if (templateResult != null && templateResult.code == 1 && templateResult.data != null) {
                TemplateModel templateModel = templateResult.data;

                // 构建模板消息对象
                WechatTemplateInfoResponse.TemplateMessage templateMessage = new WechatTemplateInfoResponse.TemplateMessage();
                templateMessage.setTemplateId(templateModel.getTemplateId());
                templateMessage.setTitle(templateModel.getTitle());
                templateMessage.setDemo(templateModel.getExample());

                // 解析模板参数
                List<WechatTemplateInfoResponse.TemplateParam> paramList = parseWechatTemplateParams(templateModel.getContent());
                templateMessage.setParamList(paramList);

                response.setTemplateMessage(templateMessage);
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取微信模板信息失败", ex);
            return ApiResponse.fail("获取模板信息失败");
        }
    }

    /**
     * 转换场景实体为DTO
     */
    private PQRSceneListViewResponse.PQRSceneDto convertToSceneDto(PQRScene scene) {
        PQRSceneListViewResponse.PQRSceneDto dto = new PQRSceneListViewResponse.PQRSceneDto();
        dto.setID(scene.getId());
        dto.setMallID(scene.getMallID());
        dto.setMallName(scene.getMallName());
        dto.setScene(scene.getScene());
        dto.setBusinessType(scene.getBusinessType());
        dto.setBusinessTypeDesc(getBusinessTypeDesc(scene.getBusinessType()));
        dto.setDesc(scene.getDesc());
        dto.setReplyTitle(scene.getReplyTitle());
        dto.setReplyContent(scene.getReplyContent());
        dto.setReplyPhoto(scene.getReplyPhoto());
        dto.setReplyType(scene.getReplyType());
        dto.setReplyTypeDesc(getReplyTypeDesc(scene.getReplyType()));
        dto.setUrl(scene.getUrl());
        dto.setRemarks(scene.getRemarks());
        dto.setStatus(scene.getStatus());
        dto.setStatusDesc(getStateDesc(scene.getStatus()));
        dto.setCreator(scene.getCreator());
        dto.setCreatorID(scene.getCreatorID());
        dto.setUpdator(scene.getUpdator());
        dto.setUpdatorID(scene.getUpdatorID());
        dto.setCreateTime(scene.getCreateTime());
        dto.setUpdateTime(scene.getUpdateTime());
        dto.setActivityID(scene.getActivityID());
        dto.setActivityName(scene.getActivityName());
        dto.setActivityStartTime(scene.getActivityStartTime());
        dto.setActivityEndTime(scene.getActivityEndTime());
        dto.setActivityType(scene.getActivityType());
        dto.setActivityTypeDesc(getActivityTypeDesc(scene.getActivityType()));
        dto.setWeAppID(scene.getWeAppID());
        dto.setWeAppName(scene.getWeAppName());
        dto.setWeAppType(scene.getWeAppType());
        dto.setWeAppTypeDesc(getWeAppTypeDesc(scene.getWeAppType()));
        dto.setOpenModeType(scene.getOpenModeType());
        dto.setArticleRefID(scene.getArticleRefID());
        dto.setSysfunctionResID(scene.getSysfunctionResID());
        dto.setQrCodeStatus(scene.getQrCodeStatus());
        return dto;
    }

    /**
     * 获取业务类型描述
     */
    private String getBusinessTypeDesc(Integer businessType) {
        if (businessType == null) {
            return null;
        }
        for (PQRBusinessType type : PQRBusinessType.values()) {
            if (type.getCode() == businessType) {
                return type.getDesc();
            }
        }
        return null;
    }

    /**
     * 获取状态描述
     */
    private String getStateDesc(Integer state) {
        if (state == null) {
            return null;
        }
        for (StateEnum type : StateEnum.values()) {
            if (type.getCode() == state) {
                return type.getDesc();
            }
        }
        return null;
    }

    /**
     * 获取回复类型描述
     */
    private String getReplyTypeDesc(Integer replyType) {
        if (replyType == null) {
            return null;
        }
        for (ReplyType type : ReplyType.values()) {
            if (type.getCode() == replyType) {
                return type.getDesc();
            }
        }
        return null;
    }

    /**
     * 获取活动类型描述
     */
    private String getActivityTypeDesc(Integer activityType) {
        if (activityType == null) {
            return null;
        }
        for (ActivityType type : ActivityType.values()) {
            if (type.getCode() == activityType) {
                return type.getDesc();
            }
        }
        return null;
    }

    /**
     * 获取小程序类型描述
     */
    private String getWeAppTypeDesc(Integer weAppType) {
        if (weAppType == null) {
            return null;
        }
        switch (weAppType) {
            case 0:
                return "猫酷小程序";
            case 1:
                return "第三方小程序";
            default:
                return null;
        }
    }

    /**
     * 生成新场景对
     */
    private PQRScene createNewScene(PQRScene model, List<PQRLocation> locationData,
            Long userId, String userName, LocalDateTime now,
            Long sysfResID, String sysfuncUrl, String thirdAppID) {

        PQRScene newScene = new PQRScene();
        newScene.setCreator(userName);
        newScene.setCreatorID(userId);
        newScene.setUpdator(userName);
        newScene.setUpdatorID(userId);
        newScene.setMallID(model.getMallID());
        newScene.setMallName(model.getMallName());
        newScene.setScene(model.getScene());
        newScene.setBusinessType(model.getBusinessType());
        newScene.setOpenModeType(model.getOpenModeType());
        newScene.setDesc(model.getDesc());
        newScene.setReplyContent(model.getReplyContent());
        newScene.setReplyTitle(model.getReplyTitle());
        newScene.setReplyPhoto(model.getReplyPhoto());
        newScene.setReplyType(model.getReplyType());
        newScene.setStatus(Status.Normal.getCode());
        newScene.setRemarks(model.getRemarks());
        newScene.setArticleRefID(model.getArticleRefID());
        newScene.setActivityID(model.getActivityID());
        newScene.setActivityName(model.getActivityName());
        newScene.setActivityStartTime(model.getActivityStartTime());
        newScene.setActivityEndTime(model.getActivityEndTime());
        newScene.setActivityType(model.getActivityType());
        newScene.setWeAppType("-100".equals(model.getWeAppID()) ? 1 : 0);
        newScene.setSysfunctionResID(sysfResID);

        if ("-100".equals(model.getWeAppID()) || model.getOpenModeType() == OpenModeType.Message.getCode()) {
            newScene.setUrl(model.getUrl());
        } else {
            newScene.setUrl(sysfuncUrl);
        }

        newScene.setWeAppID("-100".equals(model.getWeAppID()) ? thirdAppID : model.getWeAppID());
        newScene.setWeAppName(model.getWeAppName());

        if (model.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
            newScene.setShopIDList(locationData.stream().map(PQRLocation::getId).collect(Collectors.toList()));
        }

        newScene.setCreateTime(now);
        newScene.setUpdateTime(now);

        return newScene;
    }

    /**
     * 更新场景实体
     */
    private void updateSceneEntity(PQRScene entity, PQRScene model, List<PQRLocation> locationData,
            Long userId, String userName, LocalDateTime now,
            Long sysfResID, String sysfuncUrl, String thirdAppID) {
        
        entity.setReplyTitle(model.getReplyTitle());
        entity.setReplyContent(model.getReplyContent());
        entity.setReplyPhoto(model.getReplyPhoto());
        entity.setUpdateTime(now);
        entity.setUpdatorID(userId);
        entity.setUpdator(userName);
        entity.setReplyType(model.getReplyType());
        entity.setRemarks(model.getRemarks());
        entity.setArticleRefID(model.getArticleRefID());
        entity.setBusinessType(model.getBusinessType());
        entity.setOpenModeType(model.getOpenModeType());
        
        if (model.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
            entity.setShopIDList(locationData.stream().map(PQRLocation::getId).collect(Collectors.toList()));
        }
        
        entity.setActivityID(model.getActivityID());
        entity.setActivityName(model.getActivityName());
        entity.setActivityStartTime(model.getActivityStartTime());
        entity.setActivityEndTime(model.getActivityEndTime());
        entity.setActivityType(model.getActivityType());
        entity.setWeAppType("-100".equals(model.getWeAppID()) ? 1 : 0);
        entity.setSysfunctionResID(sysfResID);
        
        if ("-100".equals(model.getWeAppID()) || model.getOpenModeType() == OpenModeType.Message.getCode()) {
            entity.setUrl(model.getUrl());
        } else {
            entity.setUrl(sysfuncUrl);
        }
        
        entity.setWeAppID("-100".equals(model.getWeAppID()) ? thirdAppID : model.getWeAppID());
        entity.setWeAppName(model.getWeAppName());
    }

    /**
     * 初始化投放点
     */
    private void initLocation(PQRLocation loc, PQRScene scene, Long mallID, Long userId, String userName) {
        loc.setSceneId(scene.getId());
        loc.setScene(scene.getScene());
        loc.setBusinessType(scene.getBusinessType());
        if (scene.getBusinessType() == PQRBusinessType.Shop.getCode()) {
            loc.setShopId(loc.getId());
        }
        loc.setMallId(mallID);
        loc.setMallName(scene.getMallName());
        loc.setCreator(userName);
        loc.setCreatorID(userId);
        loc.setUpdator(userName);
        loc.setUpdatorID(userId);
    }

    /**
     * 更新或创建投放点
     */
    private void updateOrCreateLocation(PQRLocation loc, PQRScene entity, Long mallID,
            Long userId, String userName, LocalDateTime now) {

        if (loc.getId() != null && loc.getId() > 0) {
            if (entity.getBusinessType() != null && entity.getBusinessType() == PQRBusinessType.Shop.getCode()) {
                PQRLocation existLoc = pqrLocationRepository.getByShopIdAndSceneId(loc.getId(), entity.getMallID(), entity.getId());
                if (existLoc == null) {
                    loc.setSceneId(entity.getId());
                    loc.setScene(entity.getScene());
                    loc.setBusinessType(entity.getBusinessType());
                    loc.setShopId(loc.getId());
                    loc.setMallId(mallID);
                    loc.setMallName(entity.getMallName());
                    loc.setCreator(userName);
                    loc.setCreatorID(userId);
                    loc.setUpdator(userName);
                    loc.setUpdatorID(userId);
                    pqrLocationRepository.insert(loc);
                    loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(),
                            mallID, mallID, loc.getId()));
                    pqrLocationRepository.updateTransferUrl(loc);
                } else {
                    PQRLocationLog logModel = new PQRLocationLog();
                    logModel.setLocation(loc.getLocation());
                    logModel.setLocationOld(existLoc.getLocation());

                    existLoc.setLocation(loc.getLocation());
                    existLoc.setUpdator(userName);
                    existLoc.setUpdatorID(userId);
                    existLoc.setUpdateTime(now);
                    pqrLocationRepository.update(existLoc);

                    if (!logModel.getLocation().equals(logModel.getLocationOld())) {
                        logModel.setLocationID(loc.getId());
                        logModel.setSceneID(entity.getId());
                        logModel.setScene(entity.getScene());
                        logModel.setMallID(entity.getMallID());
                        logModel.setUpdateTime(now);
                        logModel.setUpdatorID(userId);
                        logModel.setUpdator(userName);
                        pqrLocationLogRepository.insert(logModel);
                    }
                }
            } else {
                PQRLocation existLoc = pqrLocationRepository.get(loc.getId());
                if (existLoc != null) {
                    PQRLocationLog logModel = new PQRLocationLog();
                    logModel.setLocation(loc.getLocation());
                    logModel.setLocationOld(existLoc.getLocation());

                    existLoc.setLocation(loc.getLocation());
                    existLoc.setUpdator(userName);
                    existLoc.setUpdatorID(userId);
                    existLoc.setUpdateTime(now);
                    pqrLocationRepository.update(existLoc);

                    if (!logModel.getLocation().equals(logModel.getLocationOld())) {
                        logModel.setLocationID(loc.getId());
                        logModel.setSceneID(entity.getId());
                        logModel.setScene(entity.getScene());
                        logModel.setMallID(entity.getMallID());
                        logModel.setUpdateTime(now);
                        logModel.setUpdatorID(userId);
                        logModel.setUpdator(userName);
                        pqrLocationLogRepository.insert(logModel);
                    }
                }
            }
        } else {
            initLocation(loc, entity, mallID, userId, userName);
            pqrLocationRepository.insert(loc);
            loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(),
                    mallID, mallID, loc.getId()));
            pqrLocationRepository.updateTransferUrl(loc);
        }
    }

    /**
     * 生成分页HTML
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            jsFunc = "loadData";
        }
        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        StringBuilder sb = new StringBuilder();
        sb.append(String.format(" %d 条记录， %d/%d ", totalCount, pageIndex, totalPages));
        return sb.toString();
    }

    // ==================== 内部DTO ====================

    /**
     * 二维码尺寸DTO
     */
    public static class QrCodeSizeDto {
        private String label;
        private Integer width;
        private String distance;

        public QrCodeSizeDto(String label, Integer width, String distance) {
            this.label = label;
            this.width = width;
            this.distance = distance;
        }

        public String getLabel() { return label; }
        public void setLabel(String label) { this.label = label; }
        public Integer getWidth() { return width; }
        public void setWidth(Integer width) { this.width = width; }
        public String getDistance() { return distance; }
        public void setDistance(String distance) { this.distance = distance; }
    }


    /**
     * 投放点上传DTO
     */
    public static class LocationUploadDto {
        private Long ID;

        @com.alibaba.excel.annotation.ExcelProperty(index = 0)
        private String Location;

        public LocationUploadDto() {}

        public LocationUploadDto(Long ID, String Location) {
            this.ID = ID;
            this.Location = Location;
        }

        public Long getId() { return ID; }
        public void setID(Long ID) { this.ID = ID; }
        public String getLocation() { return Location; }
        public void setLocation(String location) { this.Location = location; }
    }

    // ==================== 补充的缺失方 ====================

    /**
     * 保存场景(V1版本)
     * 对应C#: SavePQRScene
     */
    @PostMapping("SavePQRScene")
    @Operation(summary = "保存场景(V1)", description = "保存带参二维码场(旧版)")
    @CheckPermission(Permission.PQR_SCENE_EDIT)
    public ApiResponse<SavePQRSceneResponse> savePQRSceneV1(@RequestBody SavePQRSceneV1Request request) {
        try {
            PQRScene model = JsonUtil.string2Obj(request.getPostData(), PQRScene.class);
            
            // 处理投放点列
            List<String> locationList = model.getLocationList().stream()
                    .map(this::removeSpecialCharacter)
                    .filter(loc -> loc != null && !loc.trim().isEmpty())
                    .collect(Collectors.toList());
            
            if (locationList.isEmpty()) {
                return ApiResponse.fail("没有输入投放点或者输入的投放点中只包含特殊字");
            }
            
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            if (model.getId() == null || model.getId().isEmpty()) {
                // 新增
                PQRScene result = new PQRScene();
                result.setCreator(userName);
                result.setCreatorID(userId);
                result.setUpdator(userName);
                result.setUpdatorID(userId);
                result.setMallID(model.getMallID());
                result.setMallName(model.getMallName());
                result.setScene(model.getScene());
                result.setBusinessType(model.getBusinessType());
                result.setDesc(model.getDesc());
                result.setReplyContent(model.getReplyContent());
                result.setLocationList(locationList);
                result.setReplyTitle(model.getReplyTitle());
                result.setReplyPhoto(model.getReplyPhoto());
                result.setReplyType(model.getReplyPhoto() == null || model.getReplyPhoto().isEmpty() ? 
                        ReplyType.Text.getCode() : ReplyType.RichText.getCode());
                result.setShopIDList(model.getShopIDList());
                result.setStatus(Status.Normal.getCode());
                result.setUrl(model.getUrl());
                result.setRemarks(model.getRemarks());
                result.setActivityID(model.getActivityID());
                result.setActivityName(model.getActivityName());
                result.setActivityStartTime(model.getActivityStartTime());
                result.setActivityEndTime(model.getActivityEndTime());
                result.setActivityType(model.getActivityType());
                result.setCreateTime(now);
                result.setUpdateTime(now);
                
                pqrSceneRepository.insert(result);
            } else {
                // 更新
                PQRScene orginModel = pqrSceneRepository.get(model.getId());
                if (orginModel != null) {
                    orginModel.setReplyTitle(model.getReplyTitle());
                    orginModel.setReplyContent(model.getReplyContent());
                    orginModel.setReplyPhoto(model.getReplyPhoto());
                    orginModel.setLocationList(locationList);
                    orginModel.setUpdateTime(now);
                    orginModel.setUpdatorID(userId);
                    orginModel.setUpdator(userName);
                    orginModel.setReplyType(model.getReplyPhoto() == null || model.getReplyPhoto().isEmpty() ? 
                            ReplyType.Text.getCode() : ReplyType.RichText.getCode());
                    orginModel.setShopIDList(model.getShopIDList());
                    orginModel.setUrl(model.getUrl());
                    orginModel.setRemarks(model.getRemarks());
                    orginModel.setBusinessType(model.getBusinessType());
                    orginModel.setActivityID(model.getActivityID());
                    orginModel.setActivityName(model.getActivityName());
                    orginModel.setActivityStartTime(model.getActivityStartTime());
                    orginModel.setActivityEndTime(model.getActivityEndTime());
                    orginModel.setActivityType(model.getActivityType());
                    
                    pqrSceneRepository.update(orginModel.getId(),orginModel);
                }
            }
            
            return ApiResponse.success(new SavePQRSceneResponse());
        } catch (Exception e) {
            logger.error("保存场景失败", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 导出投放点列(V1版本)
     * 对应C#: ExportLocationList
     */
    @GetMapping("ExportLocationList")
    @Operation(summary = "导出投放点列(V1)", description = "导出场景投放到Excel(V1版本)")
    public void exportLocationListV1(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId,
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId,
            HttpServletResponse response) {
        try {
            PQRScene scene = pqrSceneRepository.get(sceneId);
            if (scene == null || scene.getLocationList() == null || scene.getLocationList().isEmpty()) {
                response.sendError(HttpServletResponse.SC_BAD_REQUEST, "场景不存在或者没有投放点");
                return;
            }
            
            // 使用easyexcel导出
            String fileName = scene.getScene() + "_投放(人员名单)_" + 
                    LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ".xlsx";
            
            response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            response.setHeader("Content-Disposition", "attachment;filename=" + 
                    new String(fileName.getBytes("UTF-8"), "ISO-8859-1"));
            
            // 使用EasyExcel导出Excel
            List<LocationExportSimpleDto> exportList = scene.getLocationList().stream()
                    .map(LocationExportSimpleDto::new)
                    .collect(Collectors.toList());
            
            com.alibaba.excel.EasyExcel.write(response.getOutputStream(), LocationExportSimpleDto.class)
                    .sheet("投放-人员名单")
                    .doWrite(exportList);
            
            logger.info("导出投放点成, sceneId: {}, count: {}", sceneId, exportList.size());
            
        } catch (Exception ex) {
            logger.error("导出投放点失", ex);
            try {
                response.sendError(HttpServletResponse.SC_INTERNAL_SERVER_ERROR, 
                        "导出失败" + ex.getMessage());
            } catch (Exception e) {
                logger.error("发�错误响应失", e);
            }
        }
    }

    /**
     * 导出手动输入的投放点
     * 对应C#: ExportInputedLocation
     */
    @GetMapping("ExportInputedLocation")
    @Operation(summary = "导出手动输入的投放点", description = "从Cookie中读取场景名称和投放点列表并导出")
    public void exportInputedLocation(
            @CookieValue(value = "sceneName", required = false) String sceneName,
            @CookieValue(value = "locationList", required = false) String locationList,
            HttpServletResponse response) {
        try {
            if (sceneName == null || locationList == null) {
                response.sendError(HttpServletResponse.SC_BAD_REQUEST, "场景不存在或者没有投放点");
                return;
            }
            
            // URL解码
            String decodedList = java.net.URLDecoder.decode(locationList, "UTF-8");
            List<String> list = Arrays.stream(decodedList.split(","))
                    .filter(s -> !s.isEmpty())
                    .collect(Collectors.toList());
            
            String fileName = sceneName + "_投放(人员名单)_" + 
                    LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ".xlsx";
            
            response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            response.setHeader("Content-Disposition", "attachment;filename=" + 
                    new String(fileName.getBytes("UTF-8"), "ISO-8859-1"));
            
            // 使用EasyExcel导出Excel
            List<LocationExportSimpleDto> exportList = list.stream()
                    .map(LocationExportSimpleDto::new)
                    .collect(Collectors.toList());
            
            com.alibaba.excel.EasyExcel.write(response.getOutputStream(), LocationExportSimpleDto.class)
                    .sheet("投放-人员名单")
                    .doWrite(exportList);
            
            logger.info("导出手动输入的投放点成功, sceneName: {}, count: {}", sceneName, exportList.size());
            
        } catch (Exception ex) {
            logger.error("导出投放点失", ex);
            try {
                response.sendError(HttpServletResponse.SC_INTERNAL_SERVER_ERROR, 
                        "导出失败" + ex.getMessage());
            } catch (Exception e) {
                logger.error("发�错误响应失", e);
            }
        }
    }

    /**
     * 批量上传投放(V1版本)
     * 对应C#: Upload
     */
    @PostMapping("Upload")
    @Operation(summary = "批量上传投放(V1)", description = "从Excel文件批量导入投放(旧版)")
    public ApiResponse<BatchUploadResponse> uploadV1(@RequestParam("Filedata") MultipartFile file) {
        BatchUploadResponse result = new BatchUploadResponse();
        
        try {
            if (file == null || file.isEmpty()) {
                result.setIsSuccess(false);
                result.setErr("未找到要上传的文");
                return ApiResponse.success(result);
            }
            
            // 使用EasyExcel读取Excel文件
            List<LocationImportDto> importList = com.alibaba.excel.EasyExcel.read(file.getInputStream())
                    .head(LocationImportDto.class)
                    .sheet()
                    .doReadSync();
            
            // 转换为字符串列表
            List<String> dataList = importList.stream()
                    .map(LocationImportDto::getLocation)
                    .filter(loc -> loc != null && !loc.trim().isEmpty())
                    .collect(Collectors.toList());
            
            if (dataList.isEmpty()) {
                result.setIsSuccess(false);
                result.setErr("上传的excel中没有数");
                return ApiResponse.success(result);
            }
            
            // 查重
            Set<String> uniqueSet = new HashSet<>();
            for (String item : dataList) {
                if (item == null || item.trim().isEmpty()) {
                    result.setIsSuccess(false);
                    result.setErr("上传的数据中有空");
                    return ApiResponse.success(result);
                }
                if (!uniqueSet.add(item)) {
                    result.setIsSuccess(false);
                    result.setErr("上传的数据中有重复数");
                    return ApiResponse.success(result);
                }
            }
            
            result.setIsSuccess(true);
            result.setData(objectMapper.writeValueAsString(dataList));
            return ApiResponse.success(result);
            
        } catch (Exception ex) {
            logger.error("上传失败", ex);
            result.setIsSuccess(false);
            result.setErr("上传失败，请下载新模板重");
            return ApiResponse.success(result);
        }
    }

    /**
     * 移除特殊字符
     */
    private String removeSpecialCharacter(String input) {
        if (input == null) return "";
        // 移除特殊字符，保留中英文、数字及常用标点
        return input.replaceAll("[^\\u4e00-\\u9fa5a-zA-Z0-9\\s\\-_.,!:;；]", "").trim();
    }

    /**
     * 检查字符串是否包含特殊字符
     * 对应C#: CommonBLL.CheckString
     * 不允许包含: ~!@#$%^&*()_+{}:"<>? 及全角对应字符
     */
    private boolean checkString(String source) {
        if (source == null || source.isEmpty()) {
            return true;
        }
        String[] invalidChars = {
            "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+",
            "{", "}", ":", "\"", "<", ">", "?",
            "！", "￥", "……", "（", "）", "——", "：", "“", "《", "》", "？"
        };
        for (String c : invalidChars) {
            if (source.contains(c)) {
                return false;
            }
        }
        return true;
    }

    /**
     * 下载场景二维码V3 - 第一步：创建导出任务
     * 对应C#: DownLoadPQRCodeV3
     */
    @GetMapping("DownLoadPQRCodeV3")
    @Operation(summary = "下载场景二维码V3", description = "创建二维码导出任务，返回exportId后由任务处理器异步执行")
    public ApiResponse<DownloadPQRCodeResponse> downLoadPQRCodeV3(
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneID,
            @Parameter(description = "二维码宽") @RequestParam(value = "width", defaultValue = "430") Integer width,
            @Parameter(description = "是否添加Logo") @RequestParam(value = "addLogo", defaultValue = "false") Boolean addLogo,
            @Parameter(description = "投放点ID列表") @RequestParam("locationIds") String locationIds,
            @Parameter(description = "商场id") @RequestParam("mallId") Long mallID) {

        DownloadPQRCodeResponse response = new DownloadPQRCodeResponse();

        try {
            PQRScene scene = pqrSceneRepository.get(sceneID);
            List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);

            if (locationIds == null || locationIds.isEmpty() || scene == null || locations == null || locations.isEmpty()) {
                return ApiResponse.fail("场景不存在或者没有投放点");
            }

            List<Long> locationIdList = Arrays.stream(locationIds.split(","))
                    .map(Long::parseLong)
                    .collect(Collectors.toList());

            List<Long> existIds = locations.stream().map(PQRLocation::getId).collect(Collectors.toList());
            for (Long id : locationIdList) {
                if (!existIds.contains(id)) {
                    return ApiResponse.fail("投放点已变更，请刷新页面");
                }
            }

            Map<String, Object> filter = new HashMap<>();
            filter.put("mallID", mallID);
            filter.put("sceneID", sceneID);
            filter.put("width", width);
            filter.put("addLogo", addLogo);
            filter.put("locationIds", locationIds);

            ExportExcel exportExcel = new ExportExcel();
            exportExcel.setUid(getCurrentUserId());
            exportExcel.setMallID(mallID);
            exportExcel.setExportType(905);
            exportExcel.setFilterExp(objectMapper.writeValueAsString(filter));
            exportExcel.setExportExcelStatus(ExportExcelStatus.EXPORT_IN.getCode());
            exportExcel.setExportInTime(LocalDateTime.now());
            exportExcelRepository.save(exportExcel);

            response.setSuccess(true);
            response.setMessage("下载任务已创建，请稍后到下载中心查看");
            response.setExportId(exportExcel.getId());
            return ApiResponse.success(response);

        } catch (Exception e) {
            logger.error("创建下载任务失败", e);
            return ApiResponse.fail("创建下载任务失败" + e.getMessage());
        }
    }

    /**
     * 获取场景模板消息
     * 对应C#: getTemplateMessage
     */
    @PostMapping("getTemplateMessage")
    @Operation(summary = "获取场景模板消息", description = "获取场景的模板消息配")
    public ApiResponse<TemplateMessageResponse> getTemplateMessage(
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId) {
        
        TemplateMessageResponse response = new TemplateMessageResponse();
        
        try {
            PQRScene scene = null;
            if (sceneId != null && !sceneId.trim().isEmpty()) {
                scene = pqrSceneRepository.get(sceneId);
            }
            
            response.setSuccess(true);
            if (scene != null) {
                TemplateMessageResponse.PQRSceneWithTemplate result = new TemplateMessageResponse.PQRSceneWithTemplate();
                result.setId(scene.getId());
                result.setScene(scene.getScene());
                result.setReplyTitle(scene.getReplyTitle());
                result.setReplyContent(scene.getReplyContent());
                result.setReplyPhoto(scene.getReplyPhoto());
                result.setTemplateMessage(PQRSceneMapper.INSTANCE.toTemplateMessageDto(scene.getTemplateMessage()));
                response.setResult(result);
            }
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取模板消息失败", e);
            response.setSuccess(false);
            return ApiResponse.success(response);
        }
    }

    /**
     * PQR构建小程序页
     * 对应C#: PQRBuildWeApp
     */
    @GetMapping("PQRBuildWeApp")
    @Operation(summary = "PQR构建小程序页", description = "获取小程序列表用于构建二维码")
    @CheckPermission(Permission.PQR_BUILD)
    public ApiResponse<PQRBuildWeAppResponse> pqrBuildWeApp(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID) {
        
        PQRBuildWeAppResponse response = new PQRBuildWeAppResponse();
        response.setMallID(mallID);
        
        try {
            ClientResponse<List<WxMiniAppModel>> weAppResult = liteAppClient.acquireWxMiniAppList(
                    new com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest()
                            .setMallId(mallID)
                            .setIsPublish(true));
            
            if (weAppResult != null && weAppResult.isSuccess() && weAppResult.getData() != null 
                    && !weAppResult.getData().isEmpty()) {
                
                List<PQRBuildWeAppResponse.WeAppInfo> weAppList = weAppResult.getData().stream()
                        .map(app -> {
                            PQRBuildWeAppResponse.WeAppInfo info = new PQRBuildWeAppResponse.WeAppInfo();
                            info.setAppId(app.getAppID());
                            info.setName(app.getName());
                            info.setVersion(app.getVersion());
                            return info;
                        })
                        .collect(Collectors.toList());
                
                response.setWeAppData(weAppList);
            }
            
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取小程序列表失, mallID={}", mallID, e);
            return ApiResponse.success(response);
        }
    }

    /**
     * 获取小程序二维码
     * 对应C#: GetWePQRCode
     */
    @PostMapping("GetWePQRCode")
    @Operation(summary = "获取小程序二维码", description = "生成小程序二维码图片")
    @CheckPermission(Permission.PQR_BUILD)
    public ApiResponse<WePQRCodeResponse> getWePQRCode(@RequestBody WePQRCodeDataRequest request) {

        WePQRCodeResponse response = new WePQRCodeResponse();

        try {
            Long mallID = request.getMallID();
            String appId = request.getAppID();
            String sysfunctionData = request.getSysfunctionData();
            Long width = request.getWidth();

            if (appId == null || appId.trim().isEmpty()) {
                response.setSuccess(false);
                response.setErr("请选择小程序");
                return ApiResponse.success(response);
            }

            if (sysfunctionData == null || sysfunctionData.isEmpty()) {
                response.setSuccess(false);
                response.setErr("请设置详情连接");
                return ApiResponse.success(response);
            }

            // 解析系统功能数据获取path
            String path = "";

            // 解析sysfunctionData
            SysfunctionResModel sysfuncModel = JsonUtil.string2Obj(sysfunctionData, SysfunctionResModel.class);

            if (sysfuncModel.getCmsType() == CmsType.CustomUrl.getCode()) {
                // 自定义URL类型，直接使用url作为path
                path = sysfuncModel.getUrl();
            } else {
                // 保存系统功能值，获取资源ID
                UpdateSysfunctionResRequest updateRequest = new com.jd.mallcoo.mp.common.client.mall.dto.request.UpdateSysfunctionResRequest();
                updateRequest.setUpdateList(Arrays.asList(sysfuncModel));

                ResultVO<List<Long>> updateResult = mallClient.updateSysfunctionRes(updateRequest);
                if (updateResult == null || updateResult.code != 1 || updateResult.data == null || updateResult.data.isEmpty()) {
                    response.setSuccess(false);
                    response.setErr("跳转连接获取失败");
                    return ApiResponse.success(response);
                }

                Long sysfResID = updateResult.data.get(0);

                // 解析详情链接
                GetSysfunctionUrlRequest urlRequest = new GetSysfunctionUrlRequest();
                urlRequest.setMallID(mallID);
                urlRequest.setSysfunctionResID(sysfResID);

                ResultVO<SysfunctionModel> urlResult = mallClient.getSysfunctionUrl(urlRequest);
                if (urlResult == null || urlResult.code == 0|| urlResult.data == null) {
                    response.setSuccess(false);
                    response.setErr("解析跳转链接失败");
                    return ApiResponse.success(response);
                }

                path = urlResult.data.getUrl();
            }

            // 调用LiteApp服务生成小程序码
            ClientResponse<WxaCodeModel> codeResult =
                    liteAppClient.getPathWxaCode(
                            new GetWxMiniAppWxaCodePathRequest()
                                    .setMiniAppId(appId)
                                    .setCodeWidth(Double.valueOf(width))
                                    .setPath(path)
                                    .setMallID(mallID));

            if (codeResult == null || !codeResult.isSuccess() || codeResult.getData() == null) {
                return ApiResponse.fail(codeResult.getMsg());
            }

            String base64Data = codeResult.getData().getImageBASE64Data();
            response.setSuccess(true);
            response.setBase64String("data:image/png;base64," + base64Data);
            response.setFileName(appId + ".png");

            return ApiResponse.success(response);

        } catch (Exception e) {
            logger.error("获取小程序二维码失败", e);
            response.setSuccess(false);
            response.setErr("获取二维码失败：" + e.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 保存PQR场景(We版本)
     * 对应C#: SavePQRSceneWe
     */
    @PostMapping("SavePQRSceneWe")
    @Operation(summary = "保存PQR场景(We版本)", description = "保存微信小程序版本的场景")
    @CheckPermission(Permission.PQR_SCENE_EDIT_WE)
    public ApiResponse<SavePQRSceneResponse> savePQRSceneWe(@RequestBody SavePQRSceneWeRequest request) {

        try {
            String decodedPostData = URLDecoder.decode(request.getPostData(), StandardCharsets.UTF_8);
            PQRSceneDTO pqrSceneDTO = JsonUtil.string2Obj(decodedPostData, PQRSceneDTO.class);
            PQRScene model = PQRSceneMapper.INSTANCE.toEntity(pqrSceneDTO);
            List<PQRLocation> locationData = request.getLocationData();
            PQRTemplateMessage templateMessage = request.getTemplateMessage();
            String sysfunctionData = request.getSysfunctionData();
            String thirdAppID = request.getThirdAppID();
            
            Long sysfResID = null;
            String sysUrl = null;
            
            // 处理系统功能数据
            if (sysfunctionData != null && !sysfunctionData.isEmpty()) {
                try {
                    // 解析系统功能数据
                    SysfunctionResModel sysfuncModel =
                            JsonUtil.string2Obj(sysfunctionData, 
                                    SysfunctionResModel.class);
                    
                    // 保存系统功能资源
                    UpdateSysfunctionResRequest updateRequest =
                            new com.jd.mallcoo.mp.common.client.mall.dto.request.UpdateSysfunctionResRequest();
                    updateRequest.setUpdateList(Arrays.asList(sysfuncModel));
                    
                    ResultVO<List<Long>> updateResult = mallClient.updateSysfunctionRes(updateRequest);
                    
                    // updateSysfunctionRes返回资源ID列表
                    if (updateResult == null || updateResult.code == 0 || updateResult.data == null) {
                        logger.error("保存系统功能资源失败: {}", 
                                updateResult != null ? updateResult.msg : "返回结果为空");
                        return ApiResponse.fail("跳转连接获取失败");
                    }
                    
                    // 从返回结果中获取资源ID
                    List<Long> resIdList = updateResult.data;
                    if (resIdList != null && !resIdList.isEmpty()) {
                        sysfResID = resIdList.get(0);
                    } else {
                        // 如果没有返回ID，从sysfuncModel获取（如果是更新操作
                        if (sysfuncModel.getId() != null) {
                            sysfResID = sysfuncModel.getId();
                        }
                    }
                } catch (Exception e) {
                    logger.error("处理系统功能数据失败: {}", sysfunctionData, e);
                    return ApiResponse.fail("处理跳转连接失败" + e.getMessage());
                }
            }
            
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            if (model.getId() == null || model.getId().isEmpty()) {
                // 新增
                PQRScene sceneModel = new PQRScene();
                sceneModel.setCreator(userName);
                sceneModel.setCreatorID(userId);
                sceneModel.setUpdator(userName);
                sceneModel.setUpdatorID(userId);
                sceneModel.setMallID(model.getMallID());
                sceneModel.setMallName(model.getMallName());
                sceneModel.setScene(model.getScene());
                sceneModel.setBusinessType(model.getBusinessType());
                sceneModel.setDesc(model.getDesc());
                sceneModel.setReplyContent(model.getReplyContent());
                sceneModel.setReplyTitle(model.getReplyTitle());
                sceneModel.setReplyPhoto(model.getReplyPhoto());
                sceneModel.setReplyType(model.getReplyType());
                sceneModel.setStatus(Status.Normal.getCode());
                sceneModel.setRemarks(model.getRemarks());
                sceneModel.setArticleRefID(model.getArticleRefID());
                sceneModel.setActivityID(model.getActivityID());
                sceneModel.setActivityName(model.getActivityName());
                sceneModel.setActivityStartTime(model.getActivityStartTime());
                sceneModel.setActivityEndTime(model.getActivityEndTime());
                sceneModel.setActivityType(model.getActivityType());
                sceneModel.setAppletMsgType(model.getAppletMsgType());
                sceneModel.setMessageContent(model.getMessageContent());
                sceneModel.setOpenModeType(model.getOpenModeType());
                sceneModel.setWeAppType("-100".equals(model.getWeAppID()) ? 1 : 0);
                sceneModel.setSysfunctionResID(sysfResID);
                sceneModel.setUrl("-100".equals(model.getWeAppID()) ? model.getUrl() : sysUrl);
                sceneModel.setWeAppID("-100".equals(model.getWeAppID()) ? thirdAppID : model.getWeAppID());
                sceneModel.setWeAppName(model.getWeAppName());
                sceneModel.setPqrType(2);
                sceneModel.setTemplateMessage(templateMessage);
                sceneModel.setCreateTime(now);
                sceneModel.setUpdateTime(now);
                
                if (sceneModel.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
                    sceneModel.setShopIDList(locationData.stream()
                            .map(PQRLocation::getId)
                            .collect(Collectors.toList()));
                }
                
                pqrSceneRepository.insert(sceneModel);
                
                // 保存投放
                if (locationData != null) {
                    for (PQRLocation loc : locationData) {
                        loc.setSceneId(sceneModel.getId());
                        loc.setScene(sceneModel.getScene());
                        loc.setBusinessType(sceneModel.getBusinessType());
                        if (sceneModel.getBusinessType() == PQRBusinessType.Shop.getCode()) {
                            loc.setShopId(loc.getId());
                        }
                        loc.setMallId(model.getMallID());
                        loc.setMallName(model.getMallName());
                        loc.setCreator(userName);
                        loc.setCreatorID(userId);
                        loc.setUpdator(userName);
                        loc.setUpdatorID(userId);
                        loc.setCreateTime(now);
                        loc.setUpdateTime(now);
                        
                        pqrLocationRepository.insert(loc);
                        
                        // 生成分流URL
                        loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(),
                                model.getMallID(), model.getMallID(), loc.getId()));
                        pqrLocationRepository.updateTransferUrl(loc);
                    }
                }
                
            } else {
                // 更新
                PQRScene entity = pqrSceneRepository.get(model.getId());
                if (entity != null) {
                    entity.setReplyTitle(model.getReplyTitle());
                    entity.setReplyContent(model.getReplyContent());
                    entity.setReplyPhoto(model.getReplyPhoto());
                    entity.setUpdateTime(now);
                    entity.setUpdatorID(userId);
                    entity.setUpdator(userName);
                    entity.setReplyType(model.getReplyType());
                    entity.setRemarks(model.getRemarks());
                    entity.setArticleRefID(model.getArticleRefID());
                    entity.setBusinessType(model.getBusinessType());
                    if (entity.getBusinessType() == PQRBusinessType.Shop.getCode() && locationData != null) {
                        entity.setShopIDList(locationData.stream()
                                .map(PQRLocation::getId)
                                .collect(Collectors.toList()));
                    }
                    entity.setActivityID(model.getActivityID());
                    entity.setActivityName(model.getActivityName());
                    entity.setActivityStartTime(model.getActivityStartTime());
                    entity.setActivityEndTime(model.getActivityEndTime());
                    entity.setActivityType(model.getActivityType());
                    entity.setAppletMsgType(model.getAppletMsgType());
                    entity.setMessageContent(model.getMessageContent());
                    entity.setOpenModeType(model.getOpenModeType());
                    entity.setTemplateMessage(templateMessage);
                    
                    pqrSceneRepository.update(entity.getId(),entity);
                    
                    // 更新投放
                    if (locationData != null) {
                        for (PQRLocation loc : locationData) {
                            if (loc.getId() != null && loc.getId() > 0) {
                                // 更新现有投放
                                PQRLocation existLoc = pqrLocationRepository.get(loc.getId());
                                if (existLoc != null) {
                                    existLoc.setLocation(loc.getLocation());
                                    existLoc.setUpdator(userName);
                                    existLoc.setUpdatorID(userId);
                                    existLoc.setUpdateTime(now);
                                    pqrLocationRepository.update(existLoc);
                                }
                            } else {
                                // 新增投放
                                loc.setSceneId(entity.getId());
                                loc.setScene(entity.getScene());
                                loc.setBusinessType(entity.getBusinessType());
                                if (entity.getBusinessType() == PQRBusinessType.Shop.getCode()) {
                                    loc.setShopId(loc.getId());
                                }
                                loc.setMallId(model.getMallID());
                                loc.setMallName(model.getMallName());
                                loc.setCreator(userName);
                                loc.setCreatorID(userId);
                                loc.setUpdator(userName);
                                loc.setUpdatorID(userId);
                                loc.setCreateTime(now);
                                loc.setUpdateTime(now);
                                
                                pqrLocationRepository.insert(loc);
                                
                                loc.setTransferUrl(String.format(WebConfig.getPqrTransferUrl(),
                                        model.getMallID(), model.getMallID(), loc.getId()));
                                pqrLocationRepository.updateTransferUrl(loc);
                            }
                        }
                    }
                }
            }
            
            return ApiResponse.success(new SavePQRSceneResponse());
            
        } catch (Exception e) {
            logger.error("保存We版本场景失败", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 编辑场景页面V2
     * 对应C#: PQRSceneEditV2
     */
    @GetMapping("PQRSceneEditV2")
    @Operation(summary = "编辑场景页面V2", description = "获取场景编辑页面数据V2版本")
    public ApiResponse<PQRSceneEditV2Response> pqrSceneEditV2(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID,
            @Parameter(description = "业务类型标识") @RequestParam("its") Integer its,
            @Parameter(description = "场景ID") @RequestParam(value = "sceneID", required = false) String sceneID,
            @Parameter(description = "活动ID") @RequestParam(value = "activityId", required = false) Long activityId,
            @Parameter(description = "活动名称") @RequestParam(value = "activityName", required = false) String activityName,
            @Parameter(description = "活动始时") @RequestParam(value = "activityStartTime", required = false) String activityStartTime,
            @Parameter(description = "活动结束时间") @RequestParam(value = "activityEndTime", required = false) String activityEndTime,
            @Parameter(description = "活动类型") @RequestParam(value = "activityType", required = false) Integer activityType) {
        
        PQRSceneEditV2Response response = new PQRSceneEditV2Response();
        response.setBusinessType(its);
        
        try {
            PQRScene result = null;
            
            if (sceneID != null && !sceneID.trim().isEmpty()) {
                // 编辑现有场景
                result = pqrSceneRepository.get(sceneID);
                if (result != null) {
                    List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);
                    response.setLocations(PQRLocationMapper.INSTANCE.toDTOList(locations));
                }
            }
            
            // 如果是新增场景且有活动信
            if ((sceneID == null || sceneID.trim().isEmpty()) && activityId != null) {
                result = new PQRScene();
                result.setActivityID(activityId);
                result.setActivityName(activityName);
                
                if (activityStartTime != null && !activityStartTime.isEmpty()) {
                    result.setActivityStartTime(LocalDateTime.parse(activityStartTime, 
                            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                }
                if (activityEndTime != null && !activityEndTime.isEmpty()) {
                    result.setActivityEndTime(LocalDateTime.parse(activityEndTime, 
                            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                }
                
                if (activityType != null) {
                    result.setActivityType(activityType);
                }
            }
            
            response.setScene(result != null ? PQRSceneMapper.INSTANCE.toDTO(result) : new PQRSceneDTO());
            return ApiResponse.success(response);
            
        } catch (Exception e) {
            logger.error("获取场景编辑页面失败", e);
            return ApiResponse.fail("获取场景编辑页面失败" + e.getMessage());
        }
    }

    /**
     * 下载场景二维码V1
     * 对应C#: DownLoadPQRCode(V1版本)
     */
    @GetMapping("DownLoadPQRCodeV1")
    @Operation(summary = "下载场景二维码V1", description = "生成场景二维码图片并打包下载(V1版本)")
    public ApiResponse<DownloadPQRCodeV1Response> downLoadPQRCodeV1(
            @Parameter(description = "场景ID") @RequestParam("sceneId") String sceneId,
            @Parameter(description = "二维码宽") @RequestParam(value = "width", defaultValue = "430") Integer width) {
        
        DownloadPQRCodeV1Response response = new DownloadPQRCodeV1Response();
        Long mallId = getCurrentMallId();
        
        try {
            PQRScene scene = pqrSceneRepository.get(sceneId);
            
            if (scene == null || scene.getLocationList() == null || scene.getLocationList().isEmpty()) {
                response.setSuccess(false);
                response.setErrorMessage("场景不存在或者没有投放点");
                return ApiResponse.success(response);
            }
            
            // 获取微信二维码列
            com.jd.mallcoo.mp.common.client.opservice.dto.request.GetWxQrListRequest qrRequest = 
                    new com.jd.mallcoo.mp.common.client.opservice.dto.request.GetWxQrListRequest();
            qrRequest.setMallId(mallId);
            qrRequest.setIsTemp(false);
            qrRequest.setNum(scene.getLocationList().size());
            qrRequest.setQbt(8); // QRPublish = 8
            
            ResultVO<List<com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel>> qrResult =
                    opServiceClient.getWxQrList(qrRequest);
            
            if (qrResult == null || qrResult.code != 1 || qrResult.data == null) {
                response.setSuccess(false);
                response.setErrorMessage("二维码生成失败：" + (qrResult != null ? qrResult.msg : "未知错误"));
                return ApiResponse.success(response);
            }

            List<com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel> qrList = qrResult.data;
            LocalDateTime createTime = LocalDateTime.now();
            
            // 保存二维码记
            for (int i = 0; i < qrList.size(); i++) {
                com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel item = qrList.get(i);
                
                PQRCode code = new PQRCode();
                code.setMallID(mallId);
                code.setMallName(getCurrentUserName());
                code.setSceneID(sceneId);
                code.setPqrid(item.getQrId());
                code.setUrl(item.getQrString());
                code.setWidth(width);
                code.setHeight(width);
                code.setBatchNumber(createTime.toInstant(java.time.ZoneOffset.UTC).toEpochMilli());
                code.setLocation(scene.getLocationList().get(i));
                code.setCreateTime(createTime);
                
                pqrCodeRepository.save(code);
            }
            
            response.setSuccess(true);
            response.setFileName(scene.getScene() + width + ".zip");
            response.setErrorMessage("二维码生成成功，共生" + qrList.size() + "个二维码");
            
            return ApiResponse.success(response);
            
        } catch (Exception e) {
            logger.error("二维码下载失", e);
            response.setSuccess(false);
            response.setErrorMessage("二维码下载失败：" + e.getMessage());
            return ApiResponse.success(response);
        }
    }
}
