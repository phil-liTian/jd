package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.yunshanfu.YunShanFuDoEditRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.yunshanfu.YunShanFuIndexResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 云闪付应用配置控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.YunShanFuAppConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("YunShanFuAppConfig/")
@Tag(name = "云闪付应用配置管理")
public class YunShanFuAppConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(YunShanFuAppConfigController.class);

    @Autowired
    private OPServiceClient opServiceClient;

    /**
     * 首页
     *
     * @param mallID 商场ID
     * @return 配置数据
     */
    @GetMapping("Index")
    @Operation(summary = "首页")
    @CheckPermission(Permission.YUN_SHAN_FU_APP_CONFIG_EDIT)
    public ApiResponse<YunShanFuIndexResponse> index(
            @RequestParam @Parameter(description = "商场ID") Long mallID) {
        
        Long currentMallId = getCurrentMallId();
        if (currentMallId == null || currentMallId <= 0) {
            return ApiResponse.fail("mallID参数为空");
        }
        
        try {
            GetAppConfigsRequest request = new GetAppConfigsRequest();
            request.setMallID(currentMallId);
            
            var res = opServiceClient.getAppConfigs(request);
            
            YunShanFuIndexResponse response = new YunShanFuIndexResponse();
            if (res != null && res.code == 1 && res.data != null && !res.data.isEmpty()) {
                AppConfigModel config = res.data.get(0);
                response.setId(config.getId());
                response.setAppId(config.getAppId());
                response.setAppName(config.getAppName());
                response.setIsAuthorized(config.getId() != null && config.getId() > 0);
            } else {
                response.setIsAuthorized(false);
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取云闪付应用配置失败", ex);
            return ApiResponse.fail("获取配置失败: " + ex.getMessage());
        }
    }

    /**
     * 编辑配置
     *
     * @param request 配置请求
     * @return 保存结果
     */
    @PostMapping("DoEdit")
    @Operation(summary = "编辑配置")
    @CheckPermission(Permission.YUN_SHAN_FU_APP_CONFIG_EDIT)
    public ApiResponse<Boolean> doEdit(@RequestBody YunShanFuDoEditRequest request) {
        
        if (request == null || request.getModel() == null) {
            return ApiResponse.fail("参数有误");
        }
        
        try {
            SaveAppConfigRequest req = new SaveAppConfigRequest();
            req.setId(request.getModel().getId());
            req.setAppId(request.getModel().getAppId());
            req.setAppName(request.getModel().getAppName());
            req.setUpdator(getCurrentUserName());
            req.setUpdatorID(getCurrentUserId());
            
            var res = opServiceClient.saveAppConfig(req);
            
            if (res != null && res.code == 1 && res.data != null && res.data) {
                return ApiResponse.success(true);
            } else {
                return ApiResponse.fail(res != null ? res.msg : "保存失败");
            }
        } catch (Exception ex) {
            logger.error("保存配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 删除配置
     *
     * @param id    配置ID
     * @param appId 应用ID
     * @return 删除结果
     */
    @PostMapping("DoDel")
    @Operation(summary = "删除配置")
    @CheckPermission(Permission.YUN_SHAN_FU_APP_CONFIG_EDIT)
    public ApiResponse<Boolean> doDel(
            @RequestParam @Parameter(description = "配置ID") Long id,
            @RequestParam @Parameter(description = "应用ID") String appId) {
        
        Long mallID = getCurrentMallId();
        
        try {
            UpdateAppConfigStatusRequest req = new UpdateAppConfigStatusRequest();
            req.setPlatForm("YunShanFu");
            req.setMallID(mallID);
            req.setId(id);
            req.setAppId(appId);
            req.setStatus(-1); // Deleted
            req.setUpdator(getCurrentUserName());
            req.setUpdatorID(getCurrentUserId());
            
            var res = opServiceClient.updateAppConfigStatus(req);
            
            if (res != null && res.code == 1 && res.data != null && res.data) {
                return ApiResponse.success(true);
            } else {
                return ApiResponse.fail(res != null ? res.msg : "删除失败");
            }
        } catch (Exception ex) {
            logger.error("删除配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }
}
