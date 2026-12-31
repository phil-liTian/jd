package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.contract.response.config.ConfigCenterResponse;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.annotation.*;

/**
 * 配置中心控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Config/")
@Tag(name = "配置中心")
public class ConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ConfigController.class);

    /**
     * 配置中心
     *
     * @param mallID 商场ID
     * @return 配置中心数据
     */
    @GetMapping("ConfigCenter")
    @Operation(summary = "配置中心")
    public ApiResponse<ConfigCenterResponse> configCenter(@RequestParam Long mallID) {
        try {
            ConfigCenterResponse response = new ConfigCenterResponse();
            response.setMallID(mallID);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取配置中心数据失败", ex);
            return ApiResponse.fail("获取配置中心数据失败: " + ex.getMessage());
        }
    }
}
