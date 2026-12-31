package com.jd.mallcoo.mp.host.mp.controller;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.host.mp.model.OperationExportDto;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.mp.core.business.maintenance.MaintenanceBusiness;
import com.jd.mallcoo.mp.mp.core.business.mall.MallBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.OperationLogRepo;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.mp.contract.dto.OperationViewModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.operation.OperationListResponse;
import com.jd.mallcoo.mp.mp.contract.response.operation.OperationListViewResponse;
import com.jd.mallcoo.mp.mp.contract.response.operation.OperationEditResponse;
import com.jd.mallcoo.mp.host.mp.model.ModifyOperation;
import com.jd.mallcoo.mp.host.mp.model.OperationRequest;
import com.jd.mallcoo.mp.host.mp.model.OperationSeniorRequest;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.other.OperationLog;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 运营管理控制
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.OperationController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Operation/")
@Tag(name = "运营管理")
public class OperationController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(OperationController.class);

    // Service
    @Autowired
    private MaintenanceBusiness maintenanceBusiness;

    @Autowired
    private MallBusiness mallBusiness;

    // Repository
    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private BasicDataRepo basicDataRepository;

    @Autowired
    private ExportExcelRepo exportExcelRepo;

    @Autowired
    private OperationLogRepo operationLogRepo;

    // 模拟 ServiceConfig.cityList
    private static final List<String> CITY_LIST = Arrays.asList(
        "北京", "上海", "广州", "深圳", "杭州", "南京", "武汉", "成都", "重庆", "西安"
    );

    /**
     * 运营列表页面
     *
     * @return 页面数据
     */
    @GetMapping("List")
    @Operation(summary = "运营列表页面")
    public ApiResponse<OperationListResponse> list() {
        OperationListResponse response = new OperationListResponse();
        
        try {
            // 获取城市列表
            response.setListCity(CITY_LIST);
            
            // 获取商场ID列表
            List<Mall> mallList = mallRepo.getList();
            List<Long> mallIdList = mallList.stream()
                .map(Mall::getId)
                .collect(Collectors.toList());
            response.setMallIDList(mallIdList);
            
            // 获取基础数据列表
            // 1 - 区域列表
            List<BasicData> areaList = basicDataRepository.getBasicDataList("1");
            response.setAreaList(areaList);
            
            // 12 - 城市片区
            List<BasicData> cityAreaList = basicDataRepository.getBasicDataList("12");
            response.setCityAreaList(cityAreaList);
            
            // 13 - 项目分级
            List<BasicData> projectTypeList = basicDataRepository.getBasicDataList("13");
            response.setProjectTypeList(projectTypeList);
            
            // 14 - 项目能级
            List<BasicData> projectLevelList = basicDataRepository.getBasicDataList("14");
            response.setProjectLevelList(projectLevelList);
            
            // 16 - 产品
            List<BasicData> productList = basicDataRepository.getBasicDataList("16");
            response.setProductList(productList);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取运营列表页面数据失败", ex);
            return ApiResponse.fail("获取运营列表页面数据失败: " + ex.getMessage());
        }
    }

    /**
     * 运营列表视图
     *
     * @param param 请求参数
     * @return 列表数据
     */
    @PostMapping("ListView")
    @CheckPermission(Permission.OPERATION_LIST)
    @Operation(summary = "运营列表视图")
    public ApiResponse<OperationListViewResponse> listView(@RequestBody OperationRequest param) {
        if (param == null) {
            return ApiResponse.fail("参数错误");
        }
        
        try {
            // 查询商场列表
            List<Mall> mallList = getMallListForOperation(param);
            
            // 转换为视图模
            List<OperationViewModel> viewModelList = convertToViewModel(mallList);
            
            // 生成分页信息
            int total = viewModelList.size();
            int start = (param.getPageIndex() - 1) * param.getPageSize();
            int end = Math.min(start + param.getPageSize(), total);
            
            List<OperationViewModel> pageList = start < total 
                ? viewModelList.subList(start, end) 
                : new ArrayList<>();
            
            OperationListViewResponse response = new OperationListViewResponse();
            response.setList(pageList);
            response.setTotal(total);
            response.setPageIndex(param.getPageIndex());
            response.setPageSize(param.getPageSize());
            response.setPager(generatePager(param.getPageIndex(), param.getPageSize(), total, param.getStrFunc()));
            
            // 获取产品
            List<BasicData> productList = basicDataRepository.getBasicDataList("16");
            response.setProductList(productList);
            response.setSuccess(true);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取运营列表视图失败", ex);
            return ApiResponse.fail("查询失败: " + ex.getMessage());
        }
    }

    /**
     * 高级运营列表视图
     *
     * @param param 高级请求参数
     * @return 列表数据
     */
    @PostMapping("ListSeniorView")
    @CheckPermission(Permission.OPERATION_LIST)
    @Operation(summary = "高级运营列表视图")
    public ApiResponse<OperationListViewResponse> listSeniorView(@RequestBody OperationSeniorRequest param) {
        if (param == null) {
            return ApiResponse.fail("参数错误");
        }
        
        try {
            // 查询商场列表（高级查询）
            List<Mall> mallList = getSeniorMallListForOperation(param);
            
            // 转换为视图模
            List<OperationViewModel> viewModelList = convertToViewModel(mallList);
            
            // 生成分页信息
            int total = viewModelList.size();
            int start = (param.getPageIndex() - 1) * param.getPageSize();
            int end = Math.min(start + param.getPageSize(), total);
            
            List<OperationViewModel> pageList = start < total 
                ? viewModelList.subList(start, end) 
                : new ArrayList<>();
            
            OperationListViewResponse response = new OperationListViewResponse();
            response.setList(pageList);
            response.setTotal(total);
            response.setPageIndex(param.getPageIndex());
            response.setPageSize(param.getPageSize());
            response.setPager(generatePager(param.getPageIndex(), param.getPageSize(), total, param.getStrFunc()));
            
            // 获取产品
            List<BasicData> productList = basicDataRepository.getBasicDataList("16");
            response.setProductList(productList);
            response.setSuccess(true);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取高级运营列表视图失败", ex);
            return ApiResponse.fail("查询失败: " + ex.getMessage());
        }
    }

    /**
     * 编辑展示
     *
     * @param id 商场编号
     * @return 商场信息
     */
    @GetMapping("Edit")
    @Operation(summary = "编辑展示")
    public ApiResponse<OperationEditResponse> edit(@RequestParam Long id) {
        if (id == null || id <= 0) {
            return ApiResponse.fail("参数错误");
        }
        
        try {
            // 获取商场信息
            Mall mall = mallRepo.get(id);
            if (mall == null) {
                return ApiResponse.fail("商场不存");
            }
            
            // 如果流失类型为空，设置流失类型ID0
            if (mall.getLossType() == null || mall.getLossType().trim().isEmpty()) {
                mall.setLossTypeID(0);
            }
            
            // 获取基础数据列表
            List<BasicData> areaList = basicDataRepository.getBasicDataList("1");
            List<BasicData> cityAreaList = basicDataRepository.getBasicDataList("12");
            List<BasicData> projectTypeList = basicDataRepository.getBasicDataList("13");
            List<BasicData> projectLevelList = basicDataRepository.getBasicDataList("14");
            List<BasicData> productList = basicDataRepository.getBasicDataList("16");
            
            OperationEditResponse response = new OperationEditResponse();
            response.setMall(mall);
            response.setAreaList(areaList);
            response.setCityAreaList(cityAreaList);
            response.setProjectTypeList(projectTypeList);
            response.setProjectLevelList(projectLevelList);
            response.setProductList(productList);
            response.setSuccess(true);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商场编辑信息失败", ex);
            return ApiResponse.fail("查询失败: " + ex.getMessage());
        }
    }

    /**
     * 修改保存
     *
     * @param param 修改参数
     * @return 操作结果
     */
    @PostMapping("ModifyOperation")
    @Operation(summary = "修改保存")
    public ApiResponse<Boolean> modifyOperation(@RequestBody ModifyOperation param) {
        if (param == null || param.getId() == null) {
            return ApiResponse.fail("参数错误");
        }
        
        try {
            // 获取商场信息
            Mall mall = mallRepo.get(param.getId());
            if (mall == null) {
                return ApiResponse.fail("商场不存");
            }
            
            // 更新商场信息
            updateMallFromModifyOperation(mall, param);
            
            // 保存更新
            mallRepo.save(mall);
            
            // 记录操作日志
            OperationLog operationLog = new OperationLog();
            operationLog.setMallID(param.getId());
            operationLog.setOperatingID(getCurrentUserId());
            operationLog.setOperatingName(getCurrentUserName());
            operationLog.setOperationType(2);
            operationLog.setTableName("Mall");
            operationLog.setContentBefore(null);
            operationLog.setContentAfter(param);
            operationLog.setOperatingTime(LocalDateTime.now());

            operationLogRepo.insert(operationLog);
            
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("修改运营信息失败", ex);
            return ApiResponse.fail("保存失败: " + ex.getMessage());
        }
    }

    /**
     * 更新流失情况
     *
     * @return 操作结果
     */
    @PostMapping("UpdateLoss")
    @CheckPermission(Permission.UPDATE_LOSS)
    @Operation(summary = "更新流失情况")
    public ApiResponse<Boolean> updateLoss() {
        try {
            // 获取有正式商场列
            List<Mall> mallList = mallRepo.findListByStatusAndMallType(Status.Normal.getCode(), 1);
            
            int updatedCount = 0;
            LocalDateTime now = LocalDateTime.now();
            
            for (Mall item : mallList) {
                // 维保到期60天以  未标记为潜在流失(3) -> 已流(2)
                if (item.getMaintenanceEndTime() != null && 
                    !item.getMaintenanceEndTime().equals(LocalDateTime.MIN) &&
                    item.getMaintenanceEndTime().isBefore(now.minusDays(60)) &&
                    (item.getLoss() == null || item.getLoss() != 3)) {
                    
                    item.setLoss(2L); // 已流
                    item.setLossTime(now);
                    updatedCount++;
                } else {
                    if (item.getStatus() != null && item.getStatus() == Status.Normal.getCode() && 
                        (item.getLoss() == null || item.getLoss() != 3)) {
                        // 状态正常，未标记为潜在流失 -> 未流失(1)
                        item.setLoss(1L); // 未流
                        updatedCount++;
                    } else if (item.getStatus() != null && item.getStatus() == Status.Freezed.getCode()) {
                        // 商场冻结 -> 已流(2)
                        item.setLoss(2L); // 已流
                        item.setLossTime(now);
                        updatedCount++;
                    }
                }
            }
            
            // 批量保存
            for (Mall mall : mallList) {
                mallRepo.save(mall);
            }
            
            logger.info("更新流失情况成功，共更新 {} 个商", updatedCount);
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("更新流失情况失败", ex);
            return ApiResponse.fail("更新失败: " + ex.getMessage());
        }
    }

    /**
     * 运营管理导出
     *
     * @param queryType 查询类型 (1=普通查询, 2=高级查询)
     * @param param1 普通查询参数
     * @param param2 高级查询参数
     * @return 导出结果
     */
    @PostMapping("DownOperation")
    @CheckPermission(Permission.EXPORT_OPERATION)
    @Operation(summary = "运营管理导出")
    public ApiResponse<Boolean> downOperation(
            @RequestParam Integer queryType,
            @RequestBody(required = false) OperationRequest param1,
            @RequestBody(required = false) OperationSeniorRequest param2) {
        
        try {
            // 获取产品
            List<BasicData> productList = basicDataRepository.getBasicDataList("16");
            
            // 根据 queryType 获取不同的商场列
            List<OperationViewModel> list = new ArrayList<>();
            
            if (queryType == 1 && param1 != null) {
                // 普通查询
                List<Mall> mallList = getMallListForOperation(param1);
                // 设置大页码获取所有数
                param1.setPageIndex(1);
                param1.setPageSize(9999999);
                list = convertToViewModel(mallList);
            } else if (queryType == 2 && param2 != null) {
                // 高级查询
                List<Mall> mallList = getSeniorMallListForOperation(param2);
                param2.setPageIndex(1);
                param2.setPageSize(9999999);
                list = convertToViewModel(mallList);
            }
            
            if (list.isEmpty()) {
                return ApiResponse.fail("没有可以导出的数");
            }
            
            // 插入下载表记
            ExportExcel exportExcel = new ExportExcel();
            exportExcel.setUid(getCurrentUserId());
            exportExcel.setMallID(0L);
            exportExcel.setExportType(1); // ExportExcelType.OperationList
            exportExcel.setFilterExp("");
            exportExcel.setExportExcelStatus(ExportExcelStatus.EXPORT_IN.getCode());
            exportExcel.setExportInTime(LocalDateTime.now());
            exportExcelRepo.insert(exportExcel);
            
            // 生成Excel文件（异步处理）
            final Long exportId = exportExcel.getId();
            final List<OperationViewModel> exportList = list;
            final List<BasicData> productDataList = productList;
            
            // 异步执行导出任务
            new Thread(() -> {
                try {
                    processExportOperation(exportId, exportList, productDataList);
                } catch (Exception ex) {
                    logger.error("导出运营管理数据生成文件失败", ex);
                    exportExcelRepo.updateStatus(
                        exportId,
                        ExportExcelStatus.FAILURE.getCode(),
                        "生成失败，异常原因：" + ex.getMessage() + "",
                        null
                    );
                }
            }).start();
            
            return ApiResponse.success(true);
            
        } catch (Exception ex) {
            logger.error("导出运营管理数据失败", ex);
            return ApiResponse.fail("导出失败，请重试");
        }
    }
    
    /**
     * 处理导出任务
     */
    private void processExportOperation(Long exportId, List<OperationViewModel> list, List<BasicData> productList) throws Exception {
        String title = "运营管理列表";
        LocalDateTime dt = LocalDateTime.now();
        String dateStr = dt.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        String fileName = dateStr + "运营管理列表.xlsx";
        
        // 创建临时目录
        String tempDir = System.getProperty("java.io.tmpdir") + "/operation/" + exportId + "/";
        java.nio.file.Files.createDirectories(java.nio.file.Paths.get(tempDir));
        
        String filePath = tempDir + fileName;
        
        // 转换为导出DTO
        List<OperationExportDto> exportDtoList = convertToExportDtoList(list, productList);
        
        // 生成Excel文件
        com.alibaba.excel.EasyExcel.write(filePath, OperationExportDto.class)
            .sheet("运营管理列表")
            .doWrite(exportDtoList);
        
        // 压缩文件
        String zipFileName = title + dateStr + ".zip";
        String zipFilePath = System.getProperty("java.io.tmpdir") + "/operation/" + zipFileName;
        zipFile(filePath, zipFilePath);
        
        // 删除临时Excel文件
        java.nio.file.Files.deleteIfExists(java.nio.file.Paths.get(filePath));
        java.nio.file.Files.deleteIfExists(java.nio.file.Paths.get(tempDir));
        
        // TODO: 上传到OSS（这里简化处理，实际应该调用OSS客户端）
        String downloadUrl = "/download/operation/" + zipFileName;
        
        // 更新导出状为成功
        exportExcelRepo.updateStatus(
            exportId,
            ExportExcelStatus.EXPORT_SUCCESS.getCode(),
            "导出成功",
            downloadUrl
        );
        
        logger.info("运营管理导出成功，导出ID：{}，文件：{}", exportId, zipFileName);
    }
    
    /**
     * 压缩文件
     */
    private void zipFile(String sourceFilePath, String zipFilePath) throws Exception {
        try (java.util.zip.ZipOutputStream zos = new java.util.zip.ZipOutputStream(
                new java.io.FileOutputStream(zipFilePath))) {
            java.nio.file.Path sourcePath = java.nio.file.Paths.get(sourceFilePath);
            String fileName = sourcePath.getFileName().toString();
            
            zos.putNextEntry(new java.util.zip.ZipEntry(fileName));
            java.nio.file.Files.copy(sourcePath, zos);
            zos.closeEntry();
        }
    }
    
    /**
     * 转换为导出DTO列表
     */
    private List<OperationExportDto> convertToExportDtoList(List<OperationViewModel> list, List<BasicData> productList) {
        return list.stream().map(item -> {
            OperationExportDto dto = new OperationExportDto();
            dto.setId(item.getId());
            dto.setName(item.getName());
            dto.setProvince(item.getProvince());
            dto.setCity(item.getCity());
            dto.setCityLevel(getCityLevelText(item.getCityLevel()));
            dto.setDistrict(item.getDistrict());
            dto.setAddress(item.getAddress());
            dto.setSignAreaName(item.getSignAreaName());
            dto.setSignCityAreaName(item.getSignCityAreaName());
            dto.setAreaName(item.getAreaName());
            dto.setCityAreaName(item.getCityAreaName());
            dto.setProjectTypeName(item.getProjectTypeName());
            dto.setProjectLevelName(item.getProjectLevelName());
            dto.setProduct(getProductText(item.getProducts(), productList));
            dto.setMaintenanceRenewal(item.getMaintenanceRenewal());
            dto.setMaintenanceOnlineTime(item.getMaintenanceOnlineTime() != null ? 
                item.getMaintenanceOnlineTime().toString() : "");
            dto.setServiceEndTime(item.getServiceEndTime());
            dto.setBusinessManager(item.getBusinessManager());
            dto.setProjectManager(item.getProjectManager());
            dto.setCustomerManager(item.getCustomerManager());
            dto.setManager(item.getManager());
            dto.setManagerPosition(item.getManagerPosition());
            dto.setManagerMobile(item.getManagerMobile());
            dto.setManagerEmail(item.getManagerEmail());
            dto.setContacts(item.getContacts());
            dto.setContactsPosition(item.getContactsPosition());
            dto.setContactsMobile(item.getContactsMobile());
            dto.setContactsEmail(item.getContactsEmail());
            dto.setMallArea(item.getMallArea());
            dto.setOpenTime(LocalDateTimeUtil.formatNormal(item.getOpenTime()));
            dto.setLoss(getLossText(item.getLoss()));
            dto.setLossTime(item.getLossTime() != null ? item.getLossTime().toString() : "");
            dto.setLossReason(item.getLossReason());
            dto.setLossType(item.getLossType());
            dto.setThirdSupplier(item.getThirdSupplier());
            return dto;
        }).collect(Collectors.toList());
    }
    
    /**
     * 获取城市等级文本
     */
    private String getCityLevelText(Integer cityLevel) {
        if (cityLevel == null) return "";
        switch (cityLevel) {
            case 1: return "一线城市";
            case 2: return "二线城市";
            case 3: return "三线城市";
            case 4: return "四线城市";
            case 5: return "五线城市";
            default: return "";
        }
    }
    
    /**
     * 获取产品线文本
     */
    private String getProductText(List<Long> products, List<BasicData> productList) {
        if (products == null || products.isEmpty() || productList == null) return "";
        StringBuilder sb = new StringBuilder();
        for (Long productId : products) {
            BasicData product = productList.stream()
                .filter(p -> productId.equals(Long.valueOf(p.getCode())))
                .findFirst()
                .orElse(null);
            if (product != null) {
                if (sb.length() > 0) sb.append(",");
                sb.append(product.getName());
            }
        }
        return sb.toString();
    }
    
    /**
     * 获取流失情况文本
     */
    private String getLossText(Long loss) {
        if (loss == null) return "";
        switch (loss.intValue()) {
            case 1: return "未流失";
            case 2: return "已流失";
            case 3: return "潜在流失";
            default: return "";
        }
    }

    // ============ 私有方法 ============

    /**
     * 获取商场列表（普通查询）
     */
    private List<Mall> getMallListForOperation(OperationRequest param) {
        // 这里应该根据参数过滤商场列表
        // 简化实现，返回所有商场
        List<Mall> allMalls = mallRepo.getList();
        
        return allMalls.stream()
            .filter(mall -> {
                if (param.getMallID() != null && !param.getMallID().equals(mall.getId())) {
                    return false;
                }
                if (param.getAreaID() != null && !param.getAreaID().equals(mall.getAreaID())) {
                    return false;
                }
                if (param.getProjectTypeID() != null && !param.getProjectTypeID().equals(mall.getProjectTypeID())) {
                    return false;
                }
                if (param.getProjectLevelID() != null && !param.getProjectLevelID().equals(mall.getProjectLevelID())) {
                    return false;
                }
                if (param.getLoss() != null && !param.getLoss().equals(mall.getLoss())) {
                    return false;
                }
                return true;
            })
            .collect(Collectors.toList());
    }

    /**
     * 获取商场列表（高级查询）
     */
    private List<Mall> getSeniorMallListForOperation(OperationSeniorRequest param) {
        // 高级查询逻辑
        List<Mall> allMalls = mallRepo.getList();
        
        return allMalls.stream()
            .filter(mall -> {
                if (param.getMallID() != null && !param.getMallID().equals(mall.getId())) {
                    return false;
                }
                if (param.getCity() != null && !param.getCity().isEmpty() && 
                    (mall.getCity() == null || !mall.getCity().contains(param.getCity()))) {
                    return false;
                }
                if (param.getMallStatus() != null && !param.getMallStatus().equals(mall.getStatus())) {
                    return false;
                }
                if (param.getKeywords() != null && !param.getKeywords().isEmpty()) {
                    String keywords = param.getKeywords().toLowerCase();
                    boolean match = (mall.getName() != null && mall.getName().toLowerCase().contains(keywords)) ||
                                   (mall.getAddress() != null && mall.getAddress().toLowerCase().contains(keywords));
                    if (!match) return false;
                }
                if (param.getAreaID() != null && !param.getAreaID().equals(mall.getAreaID())) {
                    return false;
                }
                if (param.getCityAreaID() != null && !param.getCityAreaID().equals(mall.getCityAreaID())) {
                    return false;
                }
                if (param.getProjectTypeID() != null && !param.getProjectTypeID().equals(mall.getProjectTypeID())) {
                    return false;
                }
                if (param.getProjectLevelID() != null && !param.getProjectLevelID().equals(mall.getProjectLevelID())) {
                    return false;
                }
                if (param.getLoss() != null && !param.getLoss().equals(mall.getLoss())) {
                    return false;
                }
                return true;
            })
            .collect(Collectors.toList());
    }

    /**
     * 转换为视图模
     */
    private List<OperationViewModel> convertToViewModel(List<Mall> mallList) {
        if (mallList == null) return new ArrayList<>();
        
        return mallList.stream().map(mall -> {
            OperationViewModel vm = new OperationViewModel();
            vm.setId(mall.getId());
            vm.setName(mall.getName());
            vm.setAddress(mall.getAddress());
            vm.setCity(mall.getCity());
            vm.setProvince(mall.getProvince());
            vm.setDistrict(mall.getDistrict());
            vm.setStatus(mall.getStatus());
            vm.setCreateTime(mall.getCreateTime());
            
            // 组织结构
            vm.setSignAreaID(mall.getSignAreaID());
            vm.setSignAreaName(mall.getSignAreaName());
            vm.setSignCityAreaID(mall.getSignCityAreaID());
            vm.setSignCityAreaName(mall.getSignCityAreaName());
            vm.setAreaID(mall.getAreaID());
            vm.setAreaName(mall.getAreaName());
            vm.setCityAreaID(mall.getCityAreaID());
            vm.setCityAreaName(mall.getCityAreaName());
            vm.setProjectTypeID(mall.getProjectTypeID());
            vm.setProjectTypeName(mall.getProjectTypeName());
            vm.setProjectLevelID(mall.getProjectLevelID());
            vm.setProjectLevelName(mall.getProjectLevelName());
            vm.setProducts(mall.getProducts());
            
            // 联系人信
            vm.setBusinessManager(mall.getBusinessManager());
            vm.setProjectManager(mall.getProjectManager());
            vm.setCustomerManager(mall.getCustomerManager());
            vm.setManager(mall.getManager());
            vm.setManagerPosition(mall.getManagerPosition());
            vm.setManagerMobile(mall.getManagerMobile());
            vm.setManagerEmail(mall.getManagerEmail());
            vm.setContacts(mall.getContacts());
            vm.setContactsPosition(mall.getContactsPosition());
            vm.setContactsMobile(mall.getContactsMobile());
            vm.setContactsEmail(mall.getContactsEmail());
            
            // 流失信息
            vm.setLoss(mall.getLoss());
            vm.setLossTime(mall.getLossTime());
            vm.setLossReason(mall.getLossReason());
            vm.setLossTypeID(mall.getLossTypeID());
            vm.setLossType(mall.getLossType());
            vm.setThirdSupplier(mall.getThirdSupplier());
            
            // 维保信息
            vm.setServiceEndTime(mall.getServiceEndTime());
            vm.setMaintenanceRenewal(mall.getMaintenanceRenewal());
            vm.setMallArea(mall.getMallArea());
            vm.setOpenTime(mall.getOpenTime());
            
            return vm;
        }).collect(Collectors.toList());
    }

    /**
     * 更新商场信息
     */
    private void updateMallFromModifyOperation(Mall mall, ModifyOperation param) {
        mall.setAreaID(param.getAreaID());
        mall.setAreaName(param.getAreaName());
        mall.setCityAreaID(param.getCityAreaID());
        mall.setCityAreaName(param.getCityAreaName());
        mall.setProjectTypeID(param.getProjectTypeID());
        mall.setProjectTypeName(param.getProjectTypeName());
        mall.setProjectLevelID(param.getProjectLevelID());
        mall.setProjectLevelName(param.getProjectLevelName());
        mall.setProducts(param.getProducts());
        mall.setProductDesc(param.getProductDesc());
        mall.setBusinessManager(param.getBusinessManager());
        mall.setProjectManager(param.getProjectManager());
        mall.setCustomerManager(param.getCustomerManager());
        mall.setManager(param.getManager());
        mall.setManagerPosition(param.getManagerPosition());
        mall.setManagerMobile(param.getManagerMobile());
        mall.setManagerEmail(param.getManagerEmail());
        mall.setContacts(param.getContacts());
        mall.setContactsPosition(param.getContactsPosition());
        mall.setContactsMobile(param.getContactsMobile());
        mall.setContactsEmail(param.getContactsEmail());
        mall.setLoss(param.getLoss());
        mall.setLossTime(param.getLossTime());
        mall.setLossReason(param.getLossReason());
        mall.setLossTypeID(param.getLossTypeID());
        mall.setLossType(param.getLossType());
        mall.setThirdSupplier(param.getThirdSupplier());
        mall.setServiceEndTime(param.getServiceEndTime());
        mall.setMallArea(param.getMallArea());
        mall.setOpenTime(param.getOpenTime());
        mall.setUpdateTime(LocalDateTime.now());
    }

    /**
     * 生成分页HTML
     */
    private String generatePager(int pageIndex, int pageSize, int total, String strFunc) {
        int totalPages = (int) Math.ceil((double) total / pageSize);
        if (totalPages <= 1) return "";
        
        StringBuilder pager = new StringBuilder();
        pager.append("<div class='pagination'>");
        
        // 上一
        if (pageIndex > 1) {
            pager.append("<a href='javascript:").append(strFunc.replace("{0}", String.valueOf(pageIndex - 1)))
                 .append("'>上一</a>");
        }
        
        // 页码
        int startPage = Math.max(1, pageIndex - 2);
        int endPage = Math.min(totalPages, pageIndex + 2);
        
        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                pager.append("<span class='current'>").append(i).append("</span>");
            } else {
                pager.append("<a href='javascript:").append(strFunc.replace("{0}", String.valueOf(i)))
                     .append("'>").append(i).append("</a>");
            }
        }
        
        // 下一
        if (pageIndex < totalPages) {
            pager.append("<a href='javascript:").append(strFunc.replace("{0}", String.valueOf(pageIndex + 1)))
                 .append("'>下一</a>");
        }
        
        pager.append("</div>");
        return pager.toString();
    }
}
