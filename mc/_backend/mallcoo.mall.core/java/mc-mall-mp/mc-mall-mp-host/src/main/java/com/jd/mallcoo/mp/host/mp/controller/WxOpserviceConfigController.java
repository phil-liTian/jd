package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetAppSettingsRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.SetAppSettingsRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppSettingsModel;
import com.jd.mallcoo.mp.host.mp.contract.request.wxopservice.SetConfigRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.wxopservice.ConfigListResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.wxopservice.ConfigResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;

/**
 * 微信运营服务配置控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.WxOpserviceConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("WxOpserviceConfig/")
@Tag(name = "微信运营服务配置管理")
public class WxOpserviceConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(WxOpserviceConfigController.class);

    @Autowired
    private OPServiceClient opServiceClient;

    /**
     * 配置列表
     *
     * @return 列表页面
     */
    @GetMapping("ConfigList")
    @Operation(summary = "配置列表")
    public ApiResponse<ConfigListResponse> configList() {
        try {
            // 获取应用配置列表
            GetAppSettingsRequest request = new GetAppSettingsRequest();
            request.setMallID(getCurrentMallId());
            
            ResultVO<AppSettingsModel> result = opServiceClient.getAppSettings(request);

            ConfigListResponse response = new ConfigListResponse();
            List<ConfigListResponse.ConfigItemDto> configList = new ArrayList<>();

            if (result != null && result.code == 1 && result.data != null) {
                AppSettingsModel data = result.data;
                ConfigListResponse.ConfigItemDto item = new ConfigListResponse.ConfigItemDto();
                item.setConfigKey(data.getAppType() != null ? String.valueOf(data.getAppType()) : "");
                item.setConfigValue(data.getSettings());
                configList.add(item);
            }
            
            response.setConfigList(configList);
            response.setTotal((long) configList.size());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取配置列表失败", ex);
            return ApiResponse.fail("获取配置列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取配置
     *
     * @return 配置数据
     */
    @GetMapping("GetConfig")
    @Operation(summary = "获取配置")
    public ApiResponse<ConfigResponse> getConfig() {
        try {
            GetAppSettingsRequest request = new GetAppSettingsRequest();
            request.setMallID(getCurrentMallId());
            
            ResultVO<AppSettingsModel> result = opServiceClient.getAppSettings(request);

            ConfigResponse response = new ConfigResponse();
            if (result != null && result.code == 1 && result.data != null) {
                AppSettingsModel data = result.data;
                response.setConfigKey(data.getAppType() != null ? String.valueOf(data.getAppType()) : "");
                response.setConfigValue(data.getSettings());
            } else {
                response.setConfigKey("");
                response.setConfigValue("");
            }
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取配置失败", ex);
            return ApiResponse.fail("获取配置失败: " + ex.getMessage());
        }
    }

    /**
     * 设置配置
     *
     * @param request 配置请求
     * @return 设置结果
     */
    @PostMapping("SetCofig")
    @Operation(summary = "设置配置")
    public ApiResponse<Boolean> setCofig(@RequestBody SetConfigRequest request) {
        try {
            SetAppSettingsRequest setRequest = new SetAppSettingsRequest();
            setRequest.setMallID(getCurrentMallId());
            setRequest.setSettings(request.getConfigValue());
            
            // 从环境配置获取环境类型
            int envType = 0;
            try {
                String envTypeStr = WebConfig.getEnvironmentType();
                if (envTypeStr != null && !envTypeStr.isEmpty()) {
                    envType = Integer.parseInt(envTypeStr);
                }
            } catch (NumberFormatException e) {
                logger.warn("解析环境类型失败，使用默认值0");
            }
            setRequest.setAppType(envType);

            ResultVO<Boolean> result = opServiceClient.setAppSettings(setRequest);
            
            if (result != null && result.code == 1 && Boolean.TRUE.equals(result.data)) {
                logger.info("SetCofig success - configKey: {}, mallId: {}", request.getConfigKey(), request.getMallId());
                return ApiResponse.success(true);
            } else {
                String errMsg = result != null ? result.msg : "设置配置失败";
                logger.error("SetCofig failed - configKey: {}, mallId: {}, error: {}", 
                        request.getConfigKey(), request.getMallId(), errMsg);
                return ApiResponse.fail(errMsg);
            }
        } catch (Exception ex) {
            logger.error("设置配置失败", ex);
            return ApiResponse.fail("设置配置失败: " + ex.getMessage());
        }
    }
}
