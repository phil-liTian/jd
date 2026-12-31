package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.discount.RightsRuleDto;
import com.jd.mallcoo.custom.contract.dto.ifs.BabyInfoResponse;
import com.jd.mallcoo.custom.contract.dto.ifs.BathSaveBabyInfoRequest;
import com.jd.mallcoo.custom.contract.dto.ifs.MedalDiscountOrderRequest;
import com.jd.mallcoo.custom.contract.dto.ifs.MedalDiscountsRequest;
import com.jd.mallcoo.custom.core.service.custom.IFSService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@Api(tags = "IFS-API接口")
@RequestMapping("/IFS")
public class IFSController extends BaseController{
    @Autowired
    private IFSService ifsService;

    @PostMapping("SaveBabyInfo")
    public BizResult<Boolean> saveBabyInfo(@RequestBody BathSaveBabyInfoRequest request){
        return getResult(x->ifsService.saveBabyInfo(x),request);

    }

    @PostMapping("queryBabyinfoList")
    public BizResult<List<BabyInfoResponse>> queryBabyinfoList(@RequestBody BaseUserIdRequest request){
        return getResult(x->ifsService.queryBabyinfoList(x),request);

    }

    /**
     * 获取优惠
     * @param request
     * @return
     */
    @PostMapping("GetMedalDiscounts")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO getMedalDiscounts(@RequestBody MedalDiscountsRequest request)
    {
        return ifsService.getMedalDiscounts(request);
    }

    /**
     * 获取优惠抵扣订单
     * @return
     */
    @PostMapping("GetMedalDiscountOrder")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO getMedalDiscountOrder(@RequestBody MedalDiscountOrderRequest request){
        return ifsService.getMedalDiscountOrder(request);
    }
}
