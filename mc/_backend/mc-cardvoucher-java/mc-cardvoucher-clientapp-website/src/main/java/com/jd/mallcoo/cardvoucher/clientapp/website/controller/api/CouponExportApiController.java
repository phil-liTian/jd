package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.bind.model.BindUserByVCodeModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.bind.param.BindUserByVCodeParam;
import com.jd.mallcoo.cardvoucher.clientapp.service.objmapping.CouponBindUserMapping;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.NodeConvertService;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券码导出API控制器
 * 提供券码绑定用户能力，供导出券码后领取绑定使用。
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/couponExport/")
@Tag(name = "券码导出", description = "券码导出相关接口")
public class CouponExportApiController extends BaseApiController {

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private NodeConvertService nodeConvertService;

    /**
     * 券码绑定用户
     *
     * @param request 接口入参 (BindUserByVCodeParam)
     * @return 绑定结果（券ID / 发券方NodeID）
     */
    @PostMapping("bindUserByVCode")
    @Operation(summary = "券码绑定用户", description = "根据券码将当前登录用户绑定到券上（券需未使用、未过期、未绑定用户），返回券ID与发券方NodeID")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<BindUserByVCodeModel> bindUserByVCode(@RequestBody BindUserByVCodeParam request) {
        com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.BindUserByVCodeParam param =
                new com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.BindUserByVCodeParam();
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setVCode(request.getVCode());
        param.setUserID(getUID());

        ResultVO<BindUserByVCodeModel> response = new ResultVO<>();
        CouponResult<com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.BindUserByVCodeModel> res =
                couponClient.bindUserByVCode(param);
        response.code = res.getCode();
        response.msg = res.getMessage();
        response.data = res.getData() == null ? null
                : CouponBindUserMapping.INSTANCE.toBindUserByVCodeModel(res.getData());
        return response;
    }
}
