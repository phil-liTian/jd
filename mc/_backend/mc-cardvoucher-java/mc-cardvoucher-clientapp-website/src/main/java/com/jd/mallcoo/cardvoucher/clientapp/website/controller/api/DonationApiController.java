package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.CreateDonationResponse;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model.CreateDonationModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model.GetDonationInfoByNoDTO;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.param.CreateDonationParam;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.param.GetDonationInfoByNoParam;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.param.ReceiveDonationParam;
import com.jd.mallcoo.cardvoucher.clientapp.service.objmapping.CouponDonationMapping;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.NodeConvertService;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.CreateDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.GetDonationInfoByNoRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.ReceiveDonationRequest;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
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
 * 券转赠API控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.DonationController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/donation/")
@Tag(name = "券转赠", description = "券转赠相关接口")
public class DonationApiController extends BaseApiController {

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private NodeConvertService nodeConvertService;

    /**
     * 创建转赠
     * 对应C#: DonationController.Create()
     *
     * @param request 接口入参 (CreateDonationParam)
     * @return 创建结果
     */
    @PostMapping("create")
    @Operation(summary = "创建转赠", description = "创建券转赠")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CreateDonationModel> create(@RequestBody CreateDonationParam request) {
        CreateDonationRequest param = new CreateDonationRequest();
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setCouponID(request.getCouponID());
        param.setVCode(request.getVCode());
        param.setUserID(getUID());

        ResultVO<CreateDonationModel> response = new ResultVO<>();
        CouponResult<CreateDonationResponse> res = couponClient.createDonation(param);
        response.code = res.getCode();
        response.msg = (res.getMessage());
        response.data = res.getData() == null ? null
                : new CreateDonationModel();
        if (res.getData() != null) {
            response.data.setDonationNo(res.getData().getDonationNo());
        }
        return response;
    }

    /**
     * 领取转赠
     * 对应C#: DonationController.Receive()
     *
     * @param request 请求参数 (ReceiveDonationParam)
     * @return 领取结果
     */
    @PostMapping("receive")
    @Operation(summary = "领取转赠", description = "领取券转赠")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO receive(@RequestBody ReceiveDonationParam request) {
        ResultVO response = new ResultVO<>();
        ReceiveDonationRequest param = new ReceiveDonationRequest();
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setUserID(getUID());
        param.setDonationNo(request.getDonationNo());
        CouponResult res = couponClient.receiveDonation(param);

        response.code = res.getCode();
        response.msg = res.getMessage();
        return response;
    }

    /**
     * 获取指定转赠信息
     * 对应C#: DonationController.GetByNo()
     *
     * @param request 接口入参 (GetDonationInfoByNoParam)
     * @return 转赠信息
     */
    @PostMapping("getByNo")
    @Operation(summary = "获取指定转赠信息", description = "根据转赠编号获取转赠信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public ResultVO<GetDonationInfoByNoDTO> getByNo(@RequestBody GetDonationInfoByNoParam request) {

        ResultVO<GetDonationInfoByNoDTO> response = new ResultVO<>();

        GetDonationInfoByNoRequest param = new GetDonationInfoByNoRequest();
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setDonationNo(request.getDonationNo());

        CouponResult<GetDonationInfoByNoModel> res = couponClient.getDonationInfoByNo(param);

        response.code = res.getCode();
        response.msg = res.getMessage();
        if (res.getData() != null) {

            response.data = CouponDonationMapping.INSTANCE.toGetDonationInfoByNoDTO(res.getData());
            //券类型描述处理
            CardVoucherType typeEnum = CommonEnum.getEnum(response.data.getDonationCouponInfo().getType(), CardVoucherType.class);
            if (typeEnum != null) {
                response.data.getDonationCouponInfo().setTypeDesc(typeEnum.getDesc());
            }
            Long uid = getUID();
            response.data.setIsLogin(uid != null && uid.longValue() > 0);
        }

        return response;
    }
}
