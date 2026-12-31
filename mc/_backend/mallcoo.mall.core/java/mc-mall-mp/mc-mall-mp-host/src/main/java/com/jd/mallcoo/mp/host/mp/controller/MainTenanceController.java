package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.host.mp.contract.request.maintenance.*;
import com.jd.mallcoo.mp.host.mp.contract.response.maintenance.*;
import com.jd.mallcoo.mp.host.mp.model.EditMaintenanceRequest;
import com.jd.mallcoo.mp.host.mp.model.MaintenanceAuditRequest;
import com.jd.mallcoo.mp.mp.core.business.maintenance.MaintenanceBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MaintenanceHistoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MaintenanceRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.mp.pojo.entity.maintenance.MaintenanceHistory;
import com.jd.mallcoo.mp.mp.contract.dto.MaintenanceViewModel;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 维保管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MainTenanceController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("MainTenance/")
@Tag(name = "维保管理")
public class MainTenanceController extends BaseController {

    @Autowired
    private MaintenanceRepo maintenanceRepo;

    @Autowired
    private MaintenanceHistoryRepo maintenanceHistoryRepo;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private MaintenanceBusiness maintenanceBusiness;

    /**
     * 维保列表页面
     *
     * @param request 请求参数
     * @return 维保列表页面响应
     */
    @GetMapping("List")
    @CheckPermission(Permission.MAINTENANCE_LIST)
    @Operation(summary = "维保列表")
    public ApiResponse<ListPageResponse> list(@ModelAttribute ListRequest request) {
        ListPageResponse response = new ListPageResponse();
        response.setViewName("List");
        // 获取维保列表数据
        MaintenanceStatus status = CommonEnum.getEnum(request.getStatus(),MaintenanceStatus.class);
        LocalDateTime stopStartTime = parseDateTime(request.getStopStartTime());
        LocalDateTime stopEndTime = parseDateTime(request.getStopEndTime());
        
        var result = maintenanceBusiness.getMaintenanceList(
            request.getAreaId(),
            request.getIsEmergencyDelay(),
            status,
            request.getMallId(),
            stopStartTime,
            stopEndTime,
            request.getMallType(),
            request.getPageIndex(),
            request.getPageSize()
        );
        
        response.setList(result.getList());
        response.setTotal(result.getTotal());
        response.setPageIndex(request.getPageIndex());
        response.setPageSize(request.getPageSize());
        return ApiResponse.success(response);
    }
    
    private LocalDateTime parseDateTime(String dateTimeStr) {
        if (dateTimeStr == null || dateTimeStr.isEmpty()) {
            return null;
        }
        try {
            return LocalDateTime.parse(dateTimeStr, DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        } catch (Exception e) {
            try {
                return LocalDateTime.parse(dateTimeStr + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            } catch (Exception ex) {
                return null;
            }
        }
    }

    /**
     * 维保列表数据
     *
     * @param request 请求参数
     * @return 维保列表视图响应
     */
    @PostMapping("ListView")
    @CheckPermission(Permission.MAINTENANCE_LIST)
    @Operation(summary = "维保列表数据")
    public ApiResponse<ListViewResponse> listView(@ModelAttribute ListViewRequest request) {
        ListViewResponse response = new ListViewResponse();
        response.setViewName("ListView");
        
        // 获取维保列表数据
        MaintenanceStatus status = CommonEnum.getEnum(request.getStatus(),MaintenanceStatus.class);
        LocalDateTime stopStartTime = parseDateTime(request.getStopStartTime());
        LocalDateTime stopEndTime = parseDateTime(request.getStopEndTime());
        
        var result = maintenanceBusiness.getMaintenanceList(
            request.getAreaCode(),
            request.getIsEmergencyDelay(),
            status,
            request.getMallID(),
            stopStartTime,
            stopEndTime,
            request.getMallType(),
            request.getPageIndex(),
            request.getPageSize()
        );
        
        response.setList(result.getList());
        response.setTotal(result.getTotal());
        response.setPageIndex(request.getPageIndex());
        response.setPageSize(request.getPageSize());
        return ApiResponse.success(response);
    }

    /**
     * 维保历史列表页面
     *
     * @param request 请求参数
     * @return 维保历史列表页面响应
     */
    @GetMapping("HistoryList")
    @Operation(summary = "维保历史列表")
    public ApiResponse<HistoryListPageResponse> historyList(@ModelAttribute HistoryListRequest request) {
        HistoryListPageResponse response = new HistoryListPageResponse();
        response.setViewName("HistoryList");
        
        // 查询维保历史
        LocalDateTime beginTime = parseDateTime(request.getBeginTime());
        LocalDateTime endTime = parseDateTime(request.getEndTime());
        
        List<MaintenanceHistory> historyList = maintenanceHistoryRepo.getList(
            request.getMid(),
            request.getStatus(),
            beginTime,
            endTime,
            request.getPageIndex(),
            request.getPageSize()
        );
        long count = maintenanceHistoryRepo.getCount(request.getMid(), request.getStatus(), beginTime, endTime);
        
        response.setHistoryList(historyList);
        response.setTotal(count);
        response.setPageIndex(request.getPageIndex());
        response.setPageSize(request.getPageSize());
        return ApiResponse.success(response);
    }

    /**
     * 维保历史列表数据
     *
     * @param request 请求参数
     * @return 维保历史列表视图响应
     */
    @GetMapping("HistoryListView")
    @Operation(summary = "维保历史列表数据")
    public ApiResponse<HistoryListViewResponse> historyListView(@ModelAttribute HistoryListViewRequest request) {
        HistoryListViewResponse response = new HistoryListViewResponse();
        response.setViewName("HistoryListView");
        
        // 查询维保历史
        LocalDateTime beginTime = parseDateTime(request.getBeginTime());
        LocalDateTime endTime = parseDateTime(request.getEndTime());
        
        List<MaintenanceHistory> historyList = maintenanceHistoryRepo.getList(
            request.getMid(),
            request.getStatus(),
            beginTime,
            endTime,
            request.getPageIndex(),
            request.getPageSize()
        );
        long count = maintenanceHistoryRepo.getCount(request.getMid(), request.getStatus(), beginTime, endTime);
        
        response.setMaintenanceHistoryList(historyList);
        response.setTotal(count);
        response.setPageIndex(request.getPageIndex());
        response.setPageSize(request.getPageSize());
        return ApiResponse.success(response);
    }

    /**
     * 导入维保信息
     *
     * @return 操作结果
     */
    @PostMapping("ImportMaintenance")
    @CheckPermission(Permission.MAINTENANCE_IMPORT)
    @Operation(summary = "导入维保信息")
    public ApiResponse<Boolean> importMaintenance() {
        return ApiResponse.success(true);
    }

    /**
     * 导出维保历史
     *
     * @param mid 商场ID
     * @param status 状态
     * @param beginTime 开始时间
     * @param endTime 结束时间
     */
    @GetMapping("ExportMaintenanceHistory")
    @Operation(summary = "导出维保历史")
    public void exportMaintenanceHistory(
            @RequestParam(value = "mid", required = false) Long mid,
            @RequestParam(value = "status", required = false) String status,
            @RequestParam(value = "beginTime", required = false) String beginTime,
            @RequestParam(value = "endTime", required = false) String endTime) {
    }

    /**
     * 导出维保管理数据
     *
     * @param txtMallID 商场ID
     * @param selStatus 状态
     * @param isEmergencyDelay 是否紧急延期
     * @param selAreaCode 区域代码
     * @param stopStartTime 停用开始时间
     * @param stopEndTime 停用结束时间
     * @param mallType 商场类型
     */
    @GetMapping("ExportMaintenance")
    @Operation(summary = "导出维保管理")
    public void exportMaintenance(
            @RequestParam(value = "txt_MallID", required = false) Long txtMallID,
            @RequestParam(value = "sel_Status", required = false) Integer selStatus,
            @RequestParam(value = "isEmergencyDelay", required = false) Boolean isEmergencyDelay,
            @RequestParam(value = "sel_AreaCode", required = false) String selAreaCode,
            @RequestParam(value = "stopStartTime", required = false) String stopStartTime,
            @RequestParam(value = "stopEndTime", required = false) String stopEndTime,
            @RequestParam(value = "mallType", required = false) Integer mallType) {
    }

    /**
     * 申请紧急延期
     *
     * @param mid 维保ID
     * @param endTime 结束时间
     * @return 操作结果
     */
    @PostMapping("ApplyUrgentForDelay")
    @Operation(summary = "申请紧急延期")
    public ApiResponse<Boolean> applyUrgentForDelay(
            @RequestParam("mid") Long mid,
            @RequestParam("endTime") String endTime) {
        try {
            LocalDateTime endDateTime = LocalDateTime.parse(endTime, DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            boolean result = maintenanceBusiness.urgentExpired(mid, endDateTime);
            return ApiResponse.success(result);
        } catch (Exception e) {
            return ApiResponse.fail("申请紧急延期失败：" + e.getMessage());
        }
    }

    /**
     * 强制停用
     *
     * @param id 维保ID
     * @param remark 备注
     * @return 操作结果
     */
    @PostMapping("ForcedDisuse")
    @CheckPermission(Permission.MAINTENANCE_FORCED_DISUSE)
    @Operation(summary = "强制停用")
    public ApiResponse<Boolean> forcedDisuse(
            @RequestParam("id") Long id,
            @RequestParam("remark") String remark) {
        try {
            boolean result = maintenanceBusiness.forcedDisuse(id);
            return ApiResponse.success(result);
        } catch (Exception e) {
            return ApiResponse.fail("强制停用失败：" + e.getMessage());
        }
    }

    /**
     * 强制开启
     *
     * @param id 维保ID
     * @param remark 备注
     * @return 操作结果
     */
    @PostMapping("ForcedOpening")
    @CheckPermission(Permission.MAINTENANCE_FORCED_DISUSE)
    @Operation(summary = "强制开启")
    public ApiResponse<Boolean> forcedOpening(
            @RequestParam("id") Long id,
            @RequestParam("remark") String remark) {
        try {
            boolean result = maintenanceBusiness.forcedOpening(id);
            return ApiResponse.success(result);
        } catch (Exception e) {
            return ApiResponse.fail("强制开启失败：" + e.getMessage());
        }
    }

    /**
     * 编辑维保
     *
     * @param id 维保ID
     * @return 操作结果
     */
    @GetMapping("EditMaintenance")
    @Operation(summary = "编辑维保")
    public ApiResponse<EditMaintenanceResponse> editMaintenance(@RequestParam("id") Long id) {
        EditMaintenanceResponse response = new EditMaintenanceResponse();
        response.setViewName("EditMaintenance");
        response.setMaintenanceId(id);
        
        // 获取维保详情
        Maintenance maintenance = maintenanceBusiness.getById(id);
        if (maintenance != null) {
            EditMaintenanceResponse.MaintenanceInfo info = new EditMaintenanceResponse.MaintenanceInfo();
            info.setId(maintenance.getId());
            info.setMallId(maintenance.getMallId());
            info.setStatus(maintenance.getStatus());
            response.setMaintenance(info);
            response.setSuccess(true);
        } else {
            response.setSuccess(false);
            response.setMessage("维保记录不存在");
        }
        return ApiResponse.success(response);
    }

    /**
     * 保存编辑
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("EditSave")
    @Operation(summary = "保存编辑")
    public ApiResponse<Boolean> editSave(@RequestBody EditMaintenanceRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            Maintenance maintenance = maintenanceBusiness.getById(request.getId());
            if (maintenance == null) {
                return ApiResponse.fail("维保记录不存在");
            }
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            maintenance.setStartTime(request.getStartTime());
            maintenance.setEndTime(request.getEndTime());
            maintenance.setOnlineTime(request.getOnlineTime());
            maintenance.setPeriod(request.getPeriod());
            maintenance.setLinkMan(request.getLinkMan());
            maintenance.setMobile(request.getMobile());
            maintenance.setEmail(request.getEmail());
            maintenance.setGrade(request.getGrade());
            maintenance.setRenewal(request.getRenewal());
            maintenance.setAmount(request.getAmount());
            maintenance.setMaintenancer(request.getMaintenancer());
            maintenance.setOperator(request.getOperator());
            maintenance.setAreaId(request.getAreaCode());
            maintenance.setUpdatorId(userId);
            maintenance.setUpdator(userName);
            maintenance.setUpdateTime(LocalDateTime.now());
            boolean result = maintenanceBusiness.maintenanceModify(maintenance);
            return ApiResponse.success(result);
        } catch (Exception e) {
            return ApiResponse.fail("保存编辑失败：" + e.getMessage());
        }
    }

    /**
     * 保存正常状态编辑
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("EditNormalSave")
    @Operation(summary = "保存正常状态编辑")
    public ApiResponse<Boolean> editNormalSave(@RequestBody EditMaintenanceRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            Maintenance maintenance = maintenanceBusiness.getById(request.getId());
            if (maintenance == null) {
                return ApiResponse.fail("维保记录不存在");
            }
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();
            maintenance.setStartTime(request.getStartTime());
            maintenance.setEndTime(request.getEndTime());
            maintenance.setOnlineTime(request.getOnlineTime());
            maintenance.setPeriod(request.getPeriod());
            maintenance.setLinkMan(request.getLinkMan());
            maintenance.setMobile(request.getMobile());
            maintenance.setEmail(request.getEmail());
            maintenance.setGrade(request.getGrade());
            maintenance.setRenewal(request.getRenewal());
            maintenance.setAmount(request.getAmount());
            maintenance.setMaintenancer(request.getMaintenancer());
            maintenance.setOperator(request.getOperator());
            maintenance.setAreaId(request.getAreaCode());
            maintenance.setUpdatorId(userId);
            maintenance.setUpdator(userName);
            maintenance.setUpdateTime(LocalDateTime.now());
            boolean result = maintenanceBusiness.maintenanceModify(maintenance);
            return ApiResponse.success(result);
        } catch (Exception e) {
            return ApiResponse.fail("保存正常状态编辑失败：" + e.getMessage());
        }
    }

    /**
     * 申请续保
     *
     * @param request 续保请求
     * @return 操作结果
     */
    @PostMapping("ApplyForRenewal")
    @Operation(summary = "申请续保")
    public ApiResponse<Boolean> applyForRenewal(@RequestBody MaintenanceAuditRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            MaintenanceHistory history = new MaintenanceHistory();
            history.setMaintenanceId(request.getId());
            history.setOperationType(1); // 1=续保
            history.setUnitCount(request.getUnitCount());
            history.setRemark(request.getRemark());
            history.setCreaterId(getCurrentUserId());
            history.setCreater(getCurrentUserName());
            history.setCreateTime(LocalDateTime.now());
            
            var result = maintenanceBusiness.applyRenewal(history, request.getRemark(), request.getContractNumber());
            if (result.getHistory() != null && result.getMessage().isEmpty()) {
                return ApiResponse.success(true);
            } else {
                return ApiResponse.fail(result.getMessage());
            }
        } catch (Exception e) {
            return ApiResponse.fail("申请续保失败：" + e.getMessage());
        }
    }

    /**
     * 续保审核
     *
     * @param request 审核请求
     * @return 操作结果
     */
    @PostMapping("RenewalAudit")
    @Operation(summary = "续保审核")
    public ApiResponse<Boolean> renewalAudit(@RequestBody MaintenanceAuditRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            Maintenance maintenance = new Maintenance();
            maintenance.setId(request.getId());
            maintenance.setUpdatorId(getCurrentUserId());
            maintenance.setUpdator(getCurrentUserName());
            maintenance.setUpdateTime(LocalDateTime.now());
            
            var result = maintenanceBusiness.maintenanceAudit(maintenance, request.getAuditResult(), 
                                                             request.getDesc(), request.getHistoryID());
            return ApiResponse.success(result.isSuccess());
        } catch (Exception e) {
            return ApiResponse.fail("续保审核失败：" + e.getMessage());
        }
    }

    /**
     * 申请延期
     *
     * @param request 延期请求
     * @return 操作结果
     */
    @PostMapping("ApplyForDelay")
    @Operation(summary = "申请延期")
    public ApiResponse<Boolean> applyForDelay(@RequestBody MaintenanceAuditRequest request) {
        try {
            if (request == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            MaintenanceHistory history = new MaintenanceHistory();
            history.setMaintenanceId(request.getId());
            history.setOperationType(2); // 2=延期
            history.setUnitCount(request.getUnitCount());
            history.setRemark(request.getRemark());
            history.setCreaterId(getCurrentUserId());
            history.setCreater(getCurrentUserName());
            history.setCreateTime(LocalDateTime.now());
            
            var result = maintenanceBusiness.applyRenewal(history, request.getRemark(), request.getContractNumber());
            if (result.getHistory() != null && result.getMessage().isEmpty()) {
                return ApiResponse.success(true);
            } else {
                return ApiResponse.fail(result.getMessage());
            }
        } catch (Exception e) {
            return ApiResponse.fail("申请延期失败：" + e.getMessage());
        }
    }

    /**
     * 延期审核
     *
     * @param request 审核请求
     * @return 操作结果
     */
    @PostMapping("ExpiredAudit")
    @Operation(summary = "延期审核")
    public ApiResponse<Boolean> expiredAudit(@RequestBody MaintenanceAuditRequest request) {
        try {
            if (request == null || request.getId() == null) {
                return ApiResponse.fail("请求参数不能为空");
            }
            Maintenance maintenance = new Maintenance();
            maintenance.setId(request.getId());
            maintenance.setUpdatorId(getCurrentUserId());
            maintenance.setUpdator(getCurrentUserName());
            maintenance.setUpdateTime(LocalDateTime.now());
            
            var result = maintenanceBusiness.expiredAudit(maintenance, request.getAuditResult(), 
                                                         request.getDesc(), request.getHistoryID());
            return ApiResponse.success(result.isSuccess());
        } catch (Exception e) {
            return ApiResponse.fail("延期审核失败：" + e.getMessage());
        }
    }

    /**
     * 根据ID获取维保
     *
     * @param id 维保ID
     * @return 操作结果
     */
    @GetMapping("GetByID")
    @Operation(summary = "根据ID获取维保")
    public ApiResponse<GetByIDResponse> getByID(@RequestParam("id") Long id) {
        GetByIDResponse response = new GetByIDResponse();
        response.setViewName("GetByID");
        response.setMaintenanceId(id);
        
        Maintenance maintenance = maintenanceBusiness.getById(id);
        if (maintenance != null) {
            GetByIDResponse.MaintenanceInfo info = new GetByIDResponse.MaintenanceInfo();
            info.setId(maintenance.getId());
            info.setMallId(maintenance.getMallId());
            info.setStatus(maintenance.getStatus());
            response.setMaintenanceInfo(info);
            response.setSuccess(true);
        } else {
            response.setSuccess(false);
            response.setMessage("维保记录不存在");
        }
        return ApiResponse.success(response);
    }
}
