package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.contract.dto.shangjia.ParkBindPlateNoModel;
import com.jd.mallcoo.custom.contract.dto.shangjia.ParkBindPlateNoRequest;
import com.jd.mallcoo.custom.contract.dto.shangjia.PhotoPointConfigResponse;
import com.jd.mallcoo.custom.core.service.custom.ShangJiaService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "尚嘉中心")
@RequestMapping("ShangJia")
public class ShangJiaController extends BaseController {

    @Autowired
    private ShangJiaService shangJiaService;

    @RequestMapping(value = "/GetUserPlateNo", method = RequestMethod.POST)
    @ApiOperation("获取用户车牌信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<ParkBindPlateNoModel>> getUserPlateNo(
            @RequestBody BaseUserIdRequest request) {
        return getResult(x -> shangJiaService.getUserPlateNo(x), request);
    }


    @RequestMapping(value = "/BindPlateNo", method = RequestMethod.POST)
    @ApiOperation("绑定车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> bindPlateNo(
            @RequestBody ParkBindPlateNoRequest request) {
        return getResult(x -> shangJiaService.bindPlateNo(x), request);
    }

    @RequestMapping(value = "/getShopConfig", method = RequestMethod.POST)
    @ApiOperation("获取拍照积分配置")
    public BizResult<PhotoPointConfigResponse> getShopConfig(@RequestBody IdRequest request) {
        return getResult(x -> shangJiaService.getShopConfig(x), request);
    }


}
