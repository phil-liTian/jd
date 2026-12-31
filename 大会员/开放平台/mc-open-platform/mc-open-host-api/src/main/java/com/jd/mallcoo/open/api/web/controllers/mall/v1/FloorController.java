package com.jd.mallcoo.open.api.web.controllers.mall.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 商场楼层接口
 */
@Api(tags = "商场楼层接口")
@RestController
@RequestMapping("Mall/Floor/V1")
public class FloorController extends BaseController {

    /**
     * 获取楼层列表
     * @return 楼层列表
     */
    @ApiOperation("获取楼层列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/List")
    public APIResponse<Void> getList() {
        // C#源码中此方法也返回null，保持一致
        return null;
    }
}
