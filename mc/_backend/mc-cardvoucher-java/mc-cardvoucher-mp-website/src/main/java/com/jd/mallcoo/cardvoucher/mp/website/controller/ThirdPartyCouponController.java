package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListResponse;
import com.jd.mallcoo.cardvoucher.mp.service.info.ThirdPartyVCodeV2Service;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 第三方券V2管理接口
 * <p>
 * 查询 ThirdPartyVCode 表，整体采用 V2 方式：DTO 直传 V2 Repository（SqlMapper + XML），
 * 导出查询条件以 {@code JsonUtil.serialize(request)} 记录。业务逻辑下沉至
 * {@link ThirdPartyVCodeV2Service}，控制器仅做委派。
 */
@RestController
@RequestMapping("/thirdpartycoupon/v2")
@Tag(name = "第三方券V2", description = "第三方券管理接口")
public class ThirdPartyCouponController {

    private final ThirdPartyVCodeV2Service tpvV2Service;
    private final WebConfig webConfig;

    public ThirdPartyCouponController(ThirdPartyVCodeV2Service tpvV2Service,
                                      WebConfig webConfig) {
        this.tpvV2Service = tpvV2Service;
        this.webConfig = webConfig;
    }

    @PostMapping("/list")
    @Operation(summary = "分页查询第三方券列表")
    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_LIST)
    public BizResult<ThirdPartyVCodeListResponse> list(@RequestBody ThirdPartyVCodeListRequest req) {
        ThirdPartyVCodeListResponse response = tpvV2Service.getList(req);
        return BizResultUtil.success(response);
    }

    @PostMapping("/export")
    @Operation(summary = "导出第三方券")
    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_EXPORT)
    public BizResult<?> export(@RequestBody ThirdPartyVCodeListRequest req) {
        return tpvV2Service.export(req, webConfig.getSearchMinuteInt());
    }
}
