package com.jd.mallcoo.open.api.web.controllers.dev;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.dev.model.AppModel;
import com.jd.mallcoo.open.api.web.model.dev.param.GetAppListParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.dev.DevService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 开发者
 * 访问量很少，一年才100次左右
 */
@Slf4j
@RestController
@RequestMapping("/Dev/V1")
@Api(tags = "开发者接口")
public class DevController extends BaseController {

    @Autowired
    private DevService devService;

    /**
     * 获取应用列表
     * @param param 参数
     * @return 应用列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/AppList")
    @ApiOperation(value = "获取应用列表", notes = "获取应用列表，访问量很少，一年才100次左右")
    public APIResponse<List<AppModel>> getAppList(@RequestBody(required = false) GetAppListParam param) {
        // 参数验证
        if (param != null && param.getMallID() != null && param.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用服务获取应用列表
        Long devID = basicInfo.getDevID();
        Long mallID = param != null ? param.getMallID() : null;
        return devService.getAppList(devID, mallID).join();
    }
}
