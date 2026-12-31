package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.mp.contract.dto.MallInit2Request;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.mall.MallRegApplyBusiness;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 商场初始化控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Controllers.MallInitController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/MallInit/")
@Tag(name = "商场初始化")
public class MallInitController extends BaseController {

    @Autowired
    private MallRegApplyBusiness mallRegApplyBusiness;

    /**
     * 初始化商场（PMS调用）
     *
     * @param request 初始化请求
     * @return 初始化结果
     */
    @PostMapping("Index")
    @Operation(summary = "初始化商场")
    public ApiResponse<Boolean> index(@RequestBody MallInit2Request request) {
        MallRegApplyBusiness.MallInitResult result = mallRegApplyBusiness.mallInit2(
            request.getMallID(),
            null, // pageJsonSettings 使用默认值
            request.isTest(),
            request.getCrmType(),
            request.getUserID(),
            request.getUserName()
        );
        
        if (result.isSuccess()) {
            return ApiResponse.success(true);
        } else {
            return ApiResponse.fail(result.getMessage());
        }
    }
}
