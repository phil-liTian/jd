package com.jd.mallcoo.open.api.web.controllers.customization.ydyun.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.ydyun.AddRunningStoreDataParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.YDYunService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 跑步仓接口
 */
@Api(tags = "跑步仓接口")
@RestController
@RequestMapping("Customization/YDYun/V1")
public class RunningStoreController extends BaseController {

    @Autowired
    private YDYunService ydYunService;

    /**
     * 添加跑步仓数据
     *
     * @param param 跑步仓数据参数
     * @return 处理结果
     */
    @ApiOperation("添加跑步仓数据")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddRunningStoreData")
    public APIResponse<Boolean> addRunningStoreData(@RequestBody AddRunningStoreDataParam param) {

        if (param == null || param.getMallCardNo() == null || param.getMallCardNo().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return ydYunService.addRunningStoreData(basicInfo.getMallID(), param);
    }
}
