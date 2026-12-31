package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.CheckUseDistRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.CheckUseDistModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.CheckUseDistParam;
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
 * 券检查控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.CouponCheckController
 * @author mallcoo
 */
/*@RestController
@RequestMapping("api/couponcheck/")
@Tag(name = "券检查", description = "券检查相关接口")
public class CouponCheckController extends BaseApiController {

    @Autowired
    private CouponClient couponClient;
    */


    // 对应后台功能已注释
    /*
    @PostMapping("checkUseDist")
    @Operation(summary = "用户指定券与商场距离校验", description = "用户指定券与商场距离校验")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CheckUseDistModel> checkUseDist(@RequestBody CheckUseDistParam request) {
        ResultVO<CheckUseDistModel> response = new ResultVO<>();

        CheckUseDistRequest param=new CheckUseDistRequest();
        param.setMallID(request.getMallID());
        param.setVcodeList(request.getVcodeList());
        param.setCouponIDList(request.getCouponIDList());
        param.setLoc(request.getLoc());
        param.setUserID(getUID());


        CouponResult<CheckUseDistModel> res= couponClient.checkUseDist(param);
        response.code=res.getCode();
        response.data=res.getData();
        response.msg=res.getMessage();
        return response;
    }
    */
/*}*/
