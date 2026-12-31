package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetInfoGroupRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetInfoGroupResponse;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetInfoGroupModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.GetInfoGroupParam;
import com.jd.mallcoo.cardvoucher.clientapp.service.objmapping.GetInfoGroupMapping;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.NodeConvertService;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 券信息控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.CouponInfoController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/couponinfo/")
@Tag(name = "券信息", description = "券信息展示相关接口")
public class CouponInfoController extends BaseApiController {

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private GetInfoGroupMapping getInfoGroupMapping;

    @Autowired
    private NodeConvertService nodeConvertService;

    /**
     * 根据发券订单/券码集合，获取对应的券信息整合
     * 对应C#: CouponInfoController.GetInfoGroup()
     *
     * @param request 接口入参 (GetInfoGroupParam)
     * @return 券信息列表
     */
    @PostMapping("getInfoGroup")
    @Operation(summary = "根据发券订单/券码集合获取券信息整合", description = "根据发券订单/券码集合获取券信息整合")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResponseModel<List<GetInfoGroupModel>, Integer> getInfoGroup(@RequestBody GetInfoGroupParam request) {
        ResponseModel<List<GetInfoGroupModel>, Integer> response = new ResponseModel<>();
        GetInfoGroupRequest param = new GetInfoGroupRequest();
        param.Header = request.Header;
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setBusinessIDList(request.getBusinessIDList());
        param.setRuleNo(request.getRuleNo());
        param.setUserID(getUID());

        CouponResult<List<GetInfoGroupResponse>> result = couponClient.getInfoGroup(param);

        response.setCode(result.getCode());
        response.setData(getInfoGroupMapping.toModelList(result.getData()));
        response.setMessage(result.getMessage());
        return response;
    }
}
