package com.jd.mallcoo.mp.host.mp.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.region.RegionEditRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.region.RegionListPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.region.RegionListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.region.RegionSaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.region.RegionSyncSaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.OperationResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.region.RegionEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.region.RegionListPageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.region.RegionListViewResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.region.RegionSaveResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.region.RegionSyncConfigResponse;
import com.jd.mallcoo.mp.host.mp.model.WebRegion;
import com.jd.mallcoo.mp.mp.contract.response.mapper.RegionMapper;
import com.jd.mallcoo.mp.mp.contract.response.mapper.RegionSyncConfigMapper;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RegionSynchronizationRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.SPRegionRepo;
import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.pojo.entity.basic.RegionSynchronization;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.web.bind.annotation.*;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.net.HttpURLConnection;
import java.net.URL;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 省市区管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.RegionController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Region/")
@Tag(name = "省市区管理")
public class RegionController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(RegionController.class);

    private final ObjectMapper objectMapper = new ObjectMapper();

    @Autowired
    private SPRegionRepo spRegionRepo;

    @Autowired
    private RegionSynchronizationRepo regionSyncRepo;

    /**
     * 省市区列表页面
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("RegionList")
    @Operation(summary = "省市区列表")
    @CheckPermission(Permission.REGION_LIST)
    public ApiResponse<RegionListPageResponse> regionList(@ModelAttribute RegionListPageRequest request) {
        try {
            RegionListPageResponse response = new RegionListPageResponse();

            // 获取省份列表（depth=1, status=1）
            List<Region> provinceList = spRegionRepo.findListByDepth(1, 1);
            response.setRegions(RegionMapper.INSTANCE.toDtoList(provinceList));

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取省市区列表页面失败", ex);
            return ApiResponse.fail("获取省市区列表页面失败: " + ex.getMessage());
        }
    }

    /**
     * 省市区列表视图
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("RegionListView")
    @Operation(summary = "省市区列表视图")
    @CheckPermission(Permission.REGION_LIST)
    public ApiResponse<Pager<RegionDto>> regionListView(@ModelAttribute RegionListViewRequest request) {
        try {
            // 查询列表数据
            List<Region> list = spRegionRepo.findListByCondition(
                request.getProvince(),
                request.getCity(),
                request.getKeyword(),
                request.getStatus(),
                request.getDepth(),
                request.getPageIndex(),
                request.getPageSize()
            );

            long count = spRegionRepo.countByCondition(
                request.getProvince(),
                request.getCity(),
                request.getKeyword(),
                request.getStatus(),
                request.getDepth()
            );

            // 转换为 DTO 并构建分页结果
            List<RegionDto> dtoList = RegionMapper.INSTANCE.toDtoList(list);
            Pager<RegionDto> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), count, dtoList);

            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取省市区列表视图失败", ex);
            return ApiResponse.fail("获取省市区列表视图失败: " + ex.getMessage());
        }
    }

    /**
     * 更新区域状态
     *
     * @param regionid 区域ID
     * @param status 状态
     * @return 操作结果
     */
    @PostMapping("UpdateMallStatus")
    @Operation(summary = "更新区域状态")
    @CheckPermission(Permission.REGION_EDIT)
    public ApiResponse<OperationResponse> updateMallStatus(
            @RequestParam("regionid") Long regionid,
            @RequestParam("status") Integer status) {
        try {
            Region region = spRegionRepo.getById(regionid);
            if (region == null) {
                return ApiResponse.success(OperationResponse.fail("参数错误，不存在此省市区数据"));
            }

            spRegionRepo.updateStatus(regionid, status);
            
            return ApiResponse.success(OperationResponse.success());
        } catch (Exception ex) {
            logger.error("更新区域状态失败", ex);
            return ApiResponse.success(OperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 更改是否已开发城市
     *
     * @param id 区域ID
     * @param hasDeveloped 是否已开发
     * @return 操作结果
     */
    @PostMapping("ChangeHasDeveloped")
    @Operation(summary = "更改是否已开发城市")
    @CheckPermission(Permission.REGION_LIST)
    public ApiResponse<OperationResponse> changeHasDeveloped(
            @RequestParam("id") Long id,
            @RequestParam("hasDeveloped") Boolean hasDeveloped) {
        try {
            Region region = spRegionRepo.getById(id);

            if (region == null) {
                return ApiResponse.success(OperationResponse.fail("区域不存在"));
            }

            if (region.getDepth() != 2) {
                return ApiResponse.success(OperationResponse.fail("区域级别不是市级，请检查数据"));
            }

            spRegionRepo.updateDevelopStatus(id, hasDeveloped);
            
            return ApiResponse.success(OperationResponse.success());
        } catch (Exception ex) {
            logger.error("更改开发状态失败", ex);
            return ApiResponse.success(OperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 修改城市等级
     *
     * @param id 区域ID
     * @param cityLevel 城市等级
     * @return 操作结果
     */
    @PostMapping("ChangeCityLevel")
    @Operation(summary = "修改城市等级")
    @CheckPermission(Permission.REGION_LIST)
    public ApiResponse<OperationResponse> changeCityLevel(
            @RequestParam("id") Long id,
            @RequestParam("cityLevel") Integer cityLevel) {
        try {
            Region region = spRegionRepo.getById(id);

            if (region == null) {
                return ApiResponse.success(OperationResponse.fail("区域不存在"));
            }

            if (region.getDepth() != 2) {
                return ApiResponse.success(OperationResponse.fail("区域级别不是市级，请检查数据"));
            }

            spRegionRepo.updateCityLevel(id, cityLevel);
            
            return ApiResponse.success(OperationResponse.success());
        } catch (Exception ex) {
            logger.error("修改城市等级失败", ex);
            return ApiResponse.success(OperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 编辑区域
     *
     * @param request 请求参数
     * @return 视图数据
     */
    @GetMapping("RegionEdit")
    @Operation(summary = "编辑区域")
    public ApiResponse<RegionEditResponse> regionEdit(@ModelAttribute RegionEditRequest request) {
        try {
            RegionEditResponse response = new RegionEditResponse();
            Long regionId = request.getRegionId();

            response.setIsAdd(0);
            response.setTitle("新增区域数据");
            response.setRegionProvinceID(0L);
            response.setRegionCityID(0L);

            if (regionId != null && regionId > 0) {
                response.setIsAdd(1);
                response.setTitle("编辑区域数据");

                Region regionEntity = spRegionRepo.getById(regionId);

                if (regionEntity != null) {
                    response.setRegion(RegionMapper.INSTANCE.toDto(regionEntity));

                    if (regionEntity.getDepth() == 2) {
                        // 选择了市
                        response.setRegionProvinceID(regionEntity.getParentID());
                        Region regionParent = spRegionRepo.getById(regionEntity.getParentID());
                        if (regionParent != null) {
                            response.setRegionProvinceName(regionParent.getName());
                        }
                    } else if (regionEntity.getDepth() == 3) {
                        // 选择了区
                        // 查询区所属市
                        Region cityRegion = spRegionRepo.getById(regionEntity.getParentID());
                        if (cityRegion != null) {
                            response.setRegionCityID(cityRegion.getId());
                            response.setRegionCityName(cityRegion.getName());

                            // 查询市所属省
                            Region provinceRegion = spRegionRepo.getById(cityRegion.getParentID());
                            if (provinceRegion != null) {
                                response.setRegionProvinceID(provinceRegion.getId());
                                response.setRegionProvinceName(provinceRegion.getName());
                            }
                        }
                    }
                }
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取区域编辑页面失败", ex);
            return ApiResponse.fail("获取区域编辑页面失败: " + ex.getMessage());
        }
    }

    /**
     * 保存区域
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("RegionSave")
    @Operation(summary = "保存区域")
    public ApiResponse<RegionSaveResponse> regionSave(@RequestBody RegionSaveRequest request) {
        try {
            RegionSaveRequest.RegionEntity entity = request.getEntity();

            if (entity == null || entity.getId() == null || entity.getId() < 1
                    || entity.getName() == null || entity.getName().isEmpty()) {
                return ApiResponse.success(RegionSaveResponse.fail("区域ID与区域名称不能为空"));
            }

            // 根据深度校验父类ID
            switch (entity.getDepth()) {
                case 1:
                    break;
                case 2:
                case 3:
                    if (entity.getParentID() == null || entity.getParentID() < 1) {
                        return ApiResponse.success(RegionSaveResponse.fail("请选择所属父类"));
                    }
                    break;
            }

            // 查询编号是否存在
            Region regionEn = spRegionRepo.getById(entity.getId());

            int isAdd = Integer.parseInt(request.getIsAdd());
            long beforRegionID = Long.parseLong(request.getBeforRegionID());

            if (isAdd == 0) {
                // 新增
                if (regionEn != null) {
                    return ApiResponse.success(RegionSaveResponse.fail("区域ID已存在"));
                }

                if (entity.getId() < 100000 || entity.getId() > 999999) {
                    return ApiResponse.success(RegionSaveResponse.fail("区域ID【" + entity.getId() + "】不正确,只能六位数"));
                }

                Region newRegion = new Region();
                newRegion.setId(entity.getId());
                newRegion.setName(entity.getName());
                newRegion.setParentID(entity.getParentID());
                newRegion.setDepth(entity.getDepth());
                newRegion.setStatus(1);
                newRegion.setCreateTime(LocalDateTime.now());
                newRegion.setVerson(2);

                spRegionRepo.insert(newRegion);
            } else {
                // 修改
                if (entity.getId() != beforRegionID) {
                    return ApiResponse.success(RegionSaveResponse.fail("区域ID【" + beforRegionID + "】不能被修改"));
                }

                if (regionEn == null) {
                    return ApiResponse.success(RegionSaveResponse.fail("区域ID不存在"));
                }

                // 更新实体字段
                regionEn.setName(entity.getName());
                regionEn.setParentID(entity.getParentID());
                regionEn.setDepth(entity.getDepth());

                spRegionRepo.updateRegion(regionEn);
            }

            return ApiResponse.success(RegionSaveResponse.success());
        } catch (Exception ex) {
            logger.error("保存区域失败", ex);
            return ApiResponse.success(RegionSaveResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 获取腾讯地址URL
     *
     * @return 操作结果
     */
    @GetMapping("GetTengXunUrl")
    @Operation(summary = "获取腾讯地址URL")
    public ApiResponse<RegionSyncConfigResponse> getTengXunUrl() {
        try {
            // 查询同步配置
            Query query = new Query();
            RegionSynchronization syncRegion = regionSyncRepo.getMongoTemplate().findOne(query, RegionSynchronization.class);
            if (syncRegion == null) {
                syncRegion = new RegionSynchronization();
            }

            RegionSyncConfigResponse response = new RegionSyncConfigResponse();
            response.setData(RegionSyncConfigMapper.INSTANCE.toDto(syncRegion));

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取腾讯地址URL失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 保存区域同步配置
     *
     * @param entity 同步配置实体
     * @return 操作结果
     */
    @PostMapping("RegionSyncSave")
    @Operation(summary = "保存区域同步配置")
    public ApiResponse<OperationResponse> regionSyncSave(@RequestBody RegionSyncSaveRequest entity) {
        try {
            Query query = new Query();
            RegionSynchronization syncRegion = regionSyncRepo.getMongoTemplate().findOne(query, RegionSynchronization.class);
            
            if (syncRegion != null && syncRegion.getId() != null && syncRegion.getId() > 0) {
                // 修改
                syncRegion.setRegionUrl(entity.getRegionUrl());
                syncRegion.setUpdator(getCurrentUserName());
                syncRegion.setUpdatorID(getCurrentUserId());
                syncRegion.setUpdateTime(LocalDateTime.now());
                regionSyncRepo.save(syncRegion);
            } else {
                // 新增
                RegionSynchronization newSync = new RegionSynchronization();
                newSync.setRegionUrl(entity.getRegionUrl());
                newSync.setCreateTime(LocalDateTime.now());
                newSync.setCreator(getCurrentUserName());
                newSync.setCreatorID(getCurrentUserId());
                newSync.setUpdator(getCurrentUserName());
                newSync.setUpdatorID(getCurrentUserId());
                newSync.setUpdateTime(LocalDateTime.now());
                regionSyncRepo.insert(newSync);
            }
            
            return ApiResponse.success(OperationResponse.success());
        } catch (Exception ex) {
            logger.error("保存区域同步配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 同步腾讯数据
     *
     * @return 操作结果
     */
    @PostMapping("SynchronizationData")
    @Operation(summary = "同步腾讯数据")
    public ApiResponse<OperationResponse> synchronizationData() {
        try {
            // 查询同步配置
            Query query = new Query();
            RegionSynchronization syncRegion = regionSyncRepo.getMongoTemplate().findOne(query, RegionSynchronization.class);
            
            if (syncRegion == null || syncRegion.getId() == null || syncRegion.getId() < 1 
                    || syncRegion.getRegionUrl() == null || syncRegion.getRegionUrl().isEmpty()) {
                return ApiResponse.success(OperationResponse.fail("地址数据不存在"));
            }
            
            try {
                // 获取腾讯地址的JSON数据
                URL url = new URL(syncRegion.getRegionUrl());
                HttpURLConnection connection = (HttpURLConnection) url.openConnection();
                connection.setRequestMethod("GET");
                connection.setConnectTimeout(10000);
                connection.setReadTimeout(10000);
                
                BufferedReader reader = new BufferedReader(new InputStreamReader(connection.getInputStream(), "UTF-8"));
                StringBuilder responseBuilder = new StringBuilder();
                String line;
                while ((line = reader.readLine()) != null) {
                    responseBuilder.append(line);
                }
                reader.close();
                
                String jsonStr = responseBuilder.toString();
                
                // 解析JSON数据
                Map<String, Object> jsonMap = JsonUtil.string2Obj(jsonStr, new TypeReference<Map<String, Object>>() {});
                
                // 获取result数据
                Object resultObj = jsonMap.get("result");
                List<List<WebRegion>> resultList = objectMapper.convertValue(resultObj, new TypeReference<List<List<WebRegion>>>() {});
                
                // 转换数据
                List<WebRegion> totalRegionList = new ArrayList<>();
                if (resultList != null && !resultList.isEmpty()) {
                    for (List<WebRegion> item : resultList) {
                        totalRegionList.addAll(item);
                    }
                }
                
                // 获取现有数据库中的数据
                List<Region> mongoRegionData = spRegionRepo.listAll();

                // 判断数据是否初始更新过，如果没有则更新所有数据版本
                boolean hasNormalData = mongoRegionData.stream().anyMatch(x -> x.getStatus() != null && x.getStatus() == 1);
                if (!hasNormalData) {
                    spRegionRepo.updateAllStatusAndVersion();
                    mongoRegionData = spRegionRepo.listAll();
                }
                
                // 计算版本号
                int version = 1;
                Region firstNormal = mongoRegionData.stream()
                        .filter(x -> x.getStatus() != null && x.getStatus() == 1)
                        .findFirst()
                        .orElse(null);
                if (firstNormal != null && firstNormal.getVerson() != null) {
                    version = firstNormal.getVerson() + 1;
                }
                
                // 查询数据源中存在而数据库中没有的数据 新增
                List<WebRegion> webRegionList = new ArrayList<>();
                List<Region> mongoRegionData1 = mongoRegionData.stream()
                        .filter(x -> x.getStatus() != null && x.getStatus() == 1)
                        .collect(Collectors.toList());
                
                for (WebRegion item : totalRegionList) {
                    Region findEn = mongoRegionData1.stream()
                            .filter(x -> x.getId().equals(item.getId()))
                            .findFirst()
                            .orElse(null);
                    if (findEn == null) {
                        webRegionList.add(item);
                    }
                }
                
                // 分组数据
                List<Region> depth1RegionList = new ArrayList<>();
                List<Region> depth2RegionList = new ArrayList<>();
                List<Region> depth3RegionList = new ArrayList<>();
                
                for (WebRegion item : webRegionList) {
                    Region regionEntity = new Region();
                    regionEntity.setCreateTime(LocalDateTime.now());
                    regionEntity.setStatus(1);
                    regionEntity.setVerson(version);
                    regionEntity.setName(item.getFullname());
                    regionEntity.setId(item.getId());
                    
                    String idStr = String.valueOf(item.getId());
                    if (idStr.endsWith("0000")) {
                        // 一级菜单（省）
                        regionEntity.setDepth(1);
                        regionEntity.setParentID(0L);
                        depth1RegionList.add(regionEntity);
                    } else if (idStr.endsWith("00")) {
                        // 二级菜单（市）
                        regionEntity.setDepth(2);
                        String regionParentId = idStr.substring(0, 2) + "0000";
                        regionEntity.setParentID(Long.valueOf(regionParentId));
                        depth2RegionList.add(regionEntity);
                    } else {
                        // 三级菜单（区）
                        regionEntity.setDepth(3);
                        String regionParentId = idStr.substring(0, 4) + "00";
                        regionEntity.setParentID(Long.valueOf(regionParentId));
                        depth3RegionList.add(regionEntity);
                    }
                }
                
                // 批量插入数据
                if (!depth1RegionList.isEmpty()) {
                    spRegionRepo.insertBatch(depth1RegionList);
                }
                if (!depth2RegionList.isEmpty()) {
                    spRegionRepo.insertBatch(depth2RegionList);
                }
                if (!depth3RegionList.isEmpty()) {
                    spRegionRepo.insertBatch(depth3RegionList);
                }
                
                // 处理腾讯没有的数据（置为删除状态）
                List<Long> tengXunNoHaveIdList = new ArrayList<>();
                for (Region item : mongoRegionData1) {
                    WebRegion findEn = totalRegionList.stream()
                            .filter(x -> x.getId().equals(item.getId()))
                            .findFirst()
                            .orElse(null);
                    if (findEn == null) {
                        // 排除特定数据（北京市、上海市等以100结尾的二级市数据）
                        if (!item.getId().toString().endsWith("100")) {
                            tengXunNoHaveIdList.add(item.getId());
                        }
                    }
                }
                
                // 批量更新腾讯没有的数据为删除状态
                if (!tengXunNoHaveIdList.isEmpty()) {
                    spRegionRepo.updateStatusByIdList(tengXunNoHaveIdList, version);
                }
                
            } catch (Exception ex) {
                logger.error("同步腾讯数据失败", ex);
                return ApiResponse.success(OperationResponse.fail(ex.getMessage()));
            }
            
            return ApiResponse.success(OperationResponse.success());
        } catch (Exception ex) {
            logger.error("同步腾讯数据失败", ex);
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