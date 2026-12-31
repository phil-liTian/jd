package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.contract.response.map.MapFacilityMapper;
import com.jd.mallcoo.mp.contract.response.map.MapFacilityDto;
import com.jd.mallcoo.mp.contract.response.map.FacilityIndexMapper;
import com.jd.mallcoo.mp.host.mp.contract.request.map.FacilityModelDto;
import com.jd.mallcoo.mp.host.mp.contract.request.map.FacilitySortDto;
import com.jd.mallcoo.mp.host.mp.contract.request.map.FacilitySortRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilityConfigResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilityConfigEditResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilityConfigEditSaveResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilityIndexResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilityIndexDataResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.FacilitySortResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.SetFacilityConfigStateResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.map.SetFacilityDataResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MapFacilityRepo;
import com.jd.mallcoo.mp.pojo.entity.MapFacility;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 地图设施 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MapController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Map/")
@Tag(name = "地图设施")
public class MapController extends BaseController {

    @Autowired
    private MapFacilityRepo mapFacilityRepo;

    /**
     * 设施首页
     *
     * @param mallId 商场ID
     * @return 页面信息
     */
    @GetMapping("FacilityIndex")
    @Operation(summary = "设施首页")
    @CheckPermission(Permission.MAP_FACILITY_CONFIG)
    public ApiResponse<FacilityIndexResponse> facilityIndex(@RequestParam(value = "mallId", required = false) Long mallId) {
        try {
            Long targetMallId = mallId != null ? mallId : getCurrentMallId();
            
            FacilityIndexResponse response = new FacilityIndexResponse();
            response.setMallId(targetMallId);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取设施首页页面失败", e);
            return ApiResponse.fail("获取设施首页页面失败: " + e.getMessage());
        }
    }

    /**
     * 获取设施首页数据
     *
     * @param mallId 商场ID
     * @return 操作结果
     */
    @GetMapping("GetFacilityIndexData")
    @Operation(summary = "获取设施首页数据")
    @CheckPermission(Permission.MAP_FACILITY_CONFIG)
    public ApiResponse<FacilityIndexDataResponse> getFacilityIndexData(@RequestParam("mallId") Long mallId) {
        try {
            List<MapFacility> list;
            List<MapFacility> facilityList = mapFacilityRepo.findListByMallId(mallId);

            if (facilityList != null && !facilityList.isEmpty()) {
                list = facilityList;
            } else {
                // 获取默认设施列表
                list = mapFacilityRepo.findListByMallIdAndIsDefault();
            }

            FacilityIndexDataResponse response = new FacilityIndexDataResponse();
            response.setMallId(mallId);
            response.setFacilityList(FacilityIndexMapper.INSTANCE.toDtoList(list));
            response.setSuccess(true);
            response.setMessage("");

            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取设施首页数据失败", e);
            return ApiResponse.fail("获取设施首页数据失败: " + e.getMessage());
        }
    }

    /**
     * 设置设施数据
     *
     * @param modelList 设施模型列表
     * @param mallId 商场ID
     * @return 操作结果
     */
    @PostMapping("SetFacilityData")
    @Operation(summary = "设置设施数据")
    @CheckPermission(Permission.MAP_FACILITY_CONFIG)
    public ApiResponse<SetFacilityDataResponse> setFacilityData(
            @RequestBody List<FacilityModelDto> modelList,
            @RequestParam("mallId") Long mallId) {
        try {
            Long targetMallId = mallId;
            if (targetMallId == null || targetMallId <= 0 || !targetMallId.equals(getCurrentMallId())) {
                targetMallId = getCurrentMallId();
            }
            
            // 获取原有数据
            List<MapFacility> existingList = mapFacilityRepo.findListByMallId(targetMallId);
            
            List<FacilityModelDto> pendingList = new ArrayList<>();
            if (modelList != null && !modelList.isEmpty()) {
                pendingList.addAll(modelList);
            }
            
            // 处理已有数据
            for (MapFacility item : existingList) {
                FacilityModelDto matchDto = pendingList.stream()
                        .filter(x -> x.getId().equals(item.getId()))
                        .findFirst()
                        .orElse(null);
                
                if (matchDto != null) {
                    // 编辑
                    item.setIconForMap(matchDto.getImg2());
                    item.setIconForSearch(matchDto.getImg1());
                    item.setMallId(targetMallId);
                    item.setMallName(getCurrentUserNickName());
                    item.setName(matchDto.getName());
                    item.setSortNum(matchDto.getSort());
                    item.setClassId(matchDto.getClassId());
                    item.setUpdateTime(LocalDateTime.now());
                    item.setUpdator(getCurrentUserName());
                    item.setUpdatorId(getCurrentUserId());
                    
                    mapFacilityRepo.updateById(item.getId(), item);
                    pendingList.remove(matchDto);
                } else {
                    // 删除
                    mapFacilityRepo.deleteById(item.getId());
                }
            }
            
            // 添加新数据
            if (!pendingList.isEmpty()) {
                for (FacilityModelDto item : pendingList) {
                    MapFacility m = new MapFacility();
                    m.setClassId(item.getClassId());
                    m.setCreateTime(LocalDateTime.now());
                    m.setCreator(getCurrentUserName());
                    m.setCreatorId(getCurrentUserId());
                    m.setIconForMap(item.getImg2());
                    m.setIconForSearch(item.getImg1());
                    m.setIsDefault(false);
                    m.setMallId(targetMallId);
                    m.setMallName(getCurrentUserNickName());
                    m.setName(item.getName());
                    m.setSortNum(item.getSort());
                    m.setStatus(1);
                    
                    mapFacilityRepo.insert(m);
                }
            }
            
            SetFacilityDataResponse response = new SetFacilityDataResponse();
            response.setCode(1);
            response.setMsg("操作成功");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("设置设施数据失败", e);
            return ApiResponse.fail("设置设施数据失败: " + e.getMessage());
        }
    }

    /**
     * 设施配置页面
     *
     * @return 页面信息
     */
    @GetMapping("FacilityConfig")
    @Operation(summary = "设施配置页面")
    @CheckPermission(Permission.ADMIN_MAP_FACILITY_CONFIG)
    public ApiResponse<FacilityConfigResponse> facilityConfig() {
        try {
            List<MapFacility> list = mapFacilityRepo.findListByMallId(0L);
            if (list == null || list.isEmpty()) {
                list = new ArrayList<>();
            }
            
            FacilityConfigResponse response = new FacilityConfigResponse();
            response.setFacilityList(MapFacilityMapper.INSTANCE.toDtoList(list));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取设施配置页面失败", e);
            return ApiResponse.fail("获取设施配置页面失败: " + e.getMessage());
        }
    }

    /**
     * 设施配置编辑
     *
     * @param id 设施ID
     * @return 页面信息
     */
    @GetMapping("FacilityConfigEdit")
    @Operation(summary = "设施配置编辑")
    @CheckPermission(Permission.ADMIN_MAP_FACILITY_CONFIG)
    public ApiResponse<FacilityConfigEditResponse> facilityConfigEdit(@RequestParam(value = "id", defaultValue = "-999") Long id) {
        try {
            MapFacility model = new MapFacility();
            model.setIsDefault(true);
            
            if (id != null && id > 0) {
                MapFacility existing = mapFacilityRepo.getById(id);
                if (existing != null) {
                    model = existing;
                }
            }
            
            FacilityConfigEditResponse response = new FacilityConfigEditResponse();
            response.setFacility(MapFacilityMapper.INSTANCE.toDto(model));
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("获取设施配置编辑页面失败", e);
            return ApiResponse.fail("获取设施配置编辑页面失败: " + e.getMessage());
        }
    }

    /**
     * 保存设施配置
     *
     * @param model 设施模型
     * @return 操作结果
     */
    @PostMapping("FacilityConfigEditSave")
    @Operation(summary = "保存设施配置")
    @CheckPermission(Permission.ADMIN_MAP_FACILITY_CONFIG)
    public ApiResponse<FacilityConfigEditSaveResponse> facilityConfigEditSave(@RequestBody MapFacility model) {
        try {
            if (model.getId() != null && model.getId() > 0) {
                // 更新
                MapFacility existing = mapFacilityRepo.findById(model.getId());
                if (existing == null) {
                    return ApiResponse.fail("数据不存在");
                }
                
                existing.setUpdateTime(LocalDateTime.now());
                existing.setUpdator(getCurrentUserName());
                existing.setUpdatorId(getCurrentUserId());
                existing.setClassId(model.getClassId());
                existing.setIconForMap(model.getIconForMap());
                existing.setIconForSearch(model.getIconForSearch());
                existing.setIsDefault(model.getIsDefault());
                
                mapFacilityRepo.updateById(existing.getId(), existing);
                
                FacilityConfigEditSaveResponse response = new FacilityConfigEditSaveResponse();
                response.setCode(1);
                response.setMsg("操作成功");
                return ApiResponse.success(response);
            } else {
                // 新增
                model.setCreateTime(LocalDateTime.now());
                model.setCreator(getCurrentUserName());
                model.setCreatorId(getCurrentUserId());
                model.setMallId(0L);
                model.setMallName("");
                model.setSortNum(mapFacilityRepo.getMaxSort() + 1);
                model.setStatus(1);
                
                mapFacilityRepo.insert(model);
                
                if (model.getId() != null && model.getId() > 0) {
                    FacilityConfigEditSaveResponse response = new FacilityConfigEditSaveResponse();
                    response.setCode(1);
                    response.setMsg("操作成功");
                    return ApiResponse.success(response);
                }
            }
            
            return ApiResponse.fail("操作失败");
        } catch (Exception e) {
            logger.error("保存设施配置失败", e);
            return ApiResponse.fail("保存设施配置失败: " + e.getMessage());
        }
    }

    /**
     * 设置设施配置状态
     *
     * @param id 设施ID
     * @param state 状态
     * @return 操作结果
     */
    @PostMapping("SetFacilityConfigState")
    @Operation(summary = "设置设施配置状态")
    @CheckPermission(Permission.ADMIN_MAP_FACILITY_CONFIG)
    public ApiResponse<SetFacilityConfigStateResponse> setFacilityConfigState(
            @RequestParam("id") Long id,
            @RequestParam("state") Integer state) {
        try {
            if (id == null || id <= 0 || state == null || state < 0) {
                SetFacilityConfigStateResponse response = new SetFacilityConfigStateResponse();
                response.setCode(-1);
                response.setMsg("参数错误！");
                return ApiResponse.success(response);
            }
            
            MapFacility model = mapFacilityRepo.getById(id);
            if (model == null) {
                SetFacilityConfigStateResponse response = new SetFacilityConfigStateResponse();
                response.setCode(-1);
                response.setMsg("数据不存在！");
                return ApiResponse.success(response);
            }
            
            model.setStatus(state);
            mapFacilityRepo.updateById(model.getId(), model);
            
            SetFacilityConfigStateResponse response = new SetFacilityConfigStateResponse();
            response.setCode(1);
            response.setMsg("操作成功！");
            response.setFacilityId(id);
            response.setState(state);
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("设置设施配置状态失败", e);
            return ApiResponse.fail("设置设施配置状态失败: " + e.getMessage());
        }
    }

    /**
     * 设施排序
     *
     * @param listSort 排序列表
     * @return 操作结果
     */
    @PostMapping("FacilitySort")
    @Operation(summary = "设施排序")
    @CheckPermission(Permission.ADMIN_MAP_FACILITY_CONFIG)
    public ApiResponse<FacilitySortResponse> facilitySort(@RequestBody FacilitySortRequest request) {
        try {
            List<FacilitySortDto> listSort = request.getListSort();
            if (listSort == null || listSort.isEmpty()) {
                FacilitySortResponse response = new FacilitySortResponse();
                response.setCode(-1);
                response.setMsg("参数错误");
                return ApiResponse.success(response);
            }
            
            for (FacilitySortDto item : listSort) {
                if (item.getSid() == null) {
                    continue;
                }
                MapFacility model = mapFacilityRepo.getById(item.getSid());
                if (model != null) {
                    model.setSortNum(item.getSort());
                    mapFacilityRepo.updateById(model.getId(), model);
                }
            }
            
            FacilitySortResponse response = new FacilitySortResponse();
            response.setCode(1);
            response.setMsg("操作成功");
            return ApiResponse.success(response);
        } catch (Exception e) {
            logger.error("设施排序失败", e);
            return ApiResponse.fail("设施排序失败: " + e.getMessage());
        }
    }
}
