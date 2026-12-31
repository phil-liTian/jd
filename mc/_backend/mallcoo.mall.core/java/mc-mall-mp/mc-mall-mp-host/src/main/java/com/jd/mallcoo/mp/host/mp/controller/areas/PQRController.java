package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.jd.mallcoo.mp.mp.contract.pqr.PQRLinkRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.pqr.PqrLinkModel;
import com.jd.mallcoo.mp.mp.contract.response.pqr.PqrLinkResponse;
import com.jd.mallcoo.mp.mp.core.business.pqr.PqrBusiness;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 带参二维码API控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Controllers.PQRController
 *
 * <p>功能说明：
 * 本控制器提供带参二维码的链接处理功能，用于处理扫码后的跳转逻辑。
 * 
 * <p>主要业务场景：
 * <ul>
 *   <li>链接处理：处理带参二维码扫描后的链接跳转</li>
 *   <li>扫码统计：记录用户扫码行为数据</li>
 * </ul>
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@RestController
@RequestMapping("API/PQR/")
@Tag(name = "带参二维码API", description = "带参二维码相关接口")
public class PQRController {

    private static final Logger logger = LoggerFactory.getLogger(PQRController.class);

    @Autowired
    private PqrBusiness pqrBusiness;

    /**
     * 带参二维码-链接处理
     *
     * <p>功能说明：
     * 处理带参二维码扫描后的链接跳转。
     * 根据商场ID、投放点ID和小程序OpenID获取跳转URL。
     * 
     * <p>处理流程：
     * <ol>
     *   <li>验证请求参数有效性</li>
     *   <li>根据投放点ID查询投放点信息</li>
     *   <li>根据场景ID查询场景配置</li>
     *   <li>插入扫码记录到数据库</li>
     *   <li>根据场景配置生成跳转URL</li>
     * </ol>
     *
     * @param request PQR链接请求，包含商场ID、投放点ID、小程序OpenID
     * @return PQR链接响应，包含跳转URL
     */
    @PostMapping("PQRLinkDeal")
    @Operation(summary = "带参二维码链接处理", description = "处理带参二维码扫描后的链接跳转")
    public ApiResponse<PqrLinkModel> pqrLinkDeal(@RequestBody PQRLinkRequest request) {
        try {
            Long mallID = request.getMallID();
            String locationID = request.getLocationID();
            String miniProgramOpenID = request.getMiniProgramOpenID();

            logger.info("处理PQR链接, mallID: {}, locationID: {}, openID: {}",
                    mallID, locationID, miniProgramOpenID);

            // 调用PqrBusiness处理业务逻辑
            PqrLinkResponse businessResponse = pqrBusiness.pqrLinkDeal(mallID, locationID, miniProgramOpenID, false);

            if (businessResponse.getCode() != null && businessResponse.getCode() == 1) {
                return ApiResponse.success(businessResponse.getData());
            } else {
                return ApiResponse.fail(businessResponse.getMessage());
            }
        } catch (Exception ex) {
            logger.error("处理PQR链接失败", ex);
            return ApiResponse.fail("处理失败: " + ex.getMessage());
        }
    }
}
