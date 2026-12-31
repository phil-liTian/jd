package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.host.mp.dto.GetRightsSetRequest;
import com.jd.mallcoo.mp.host.mp.model.GetRightsSetHasEditResponse;
import com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.annotation.*;

/**
 * 优惠核心配置接口
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Controllers.ActivityConfigController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("ActivityConfig/")
@Tag(name = "优惠核心配置")
public class ActivityConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ActivityConfigController.class);

    /**
     * 获取优惠配置
     *
     * @param request 请求参数
     * @return 优惠配置响应
     */
    @PostMapping("GetDiscountSet")
    @Operation(summary = "获取优惠配置")
    public GetRightsSetHasEditResponse getDiscountSet(@RequestBody GetRightsSetRequest request) {
        GetRightsSetHasEditResponse res = new GetRightsSetHasEditResponse();
        com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel data = new RightsSetParamModel();
        
        if (request == null) {
            res.setCode(-1);
            res.setMessage("参数错误");
            return res;
        }
        
        res.setData(data);
        return res;
    }
}
