package com.jd.mallcoo.custom.host.open.web.controller;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.xinghe.BindCarDto;
import com.jd.mallcoo.custom.contract.dto.xinghe.ShoppingMallListDetailsDto;
import com.jd.mallcoo.custom.contract.dto.xinghe.ShoppingMallListDto;
import com.jd.mallcoo.custom.contract.dto.xinghe.UsualProblemDto;
import com.jd.mallcoo.custom.contract.request.common.ComponentRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.*;
import com.jd.mallcoo.custom.core.service.custom.XingHeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
@RestController
@RequestMapping("/XingHeAPI")
@Api(tags = "星河集团接口")
public class XingHeController {
    @Autowired
    private XingHeService xingHeService;

    /**
     * 获取商户团购列表
     * @return
     */
    @PostMapping("GetShopTuanList")
    @ApiOperation("获取商户团购列表")
    public BizResult getShopTuanList(@RequestBody ShopTuanListRequest request)  {
        return xingHeService.getShopTuanList(request);
    }

    /**
     * 获取组件内容
     * @return
     */
    @PostMapping("GetComponent")
    @ApiOperation("获取组件内容")
    public Object getComponent(@RequestBody ComponentRequest request) throws JsonProcessingException {
        return xingHeService.getComponent(request);
    }

    //region 常见问题
    /**
     * 获取问题
     *
     * @param request
     * @return
     */
    @PostMapping("GetUsualProblemList")
    @ApiOperation("获取问题")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<UsualProblemDto>> getUsualProblemList(@RequestBody UsualProblemListRequest request) {
        return xingHeService.getUsualProblemList(request);
    }

    /**
     * 评价回答
     * @return
     */
    @PostMapping("EvaluateAnswer")
    @ApiOperation("评价回答")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult evaluateAnswer(@RequestBody EvaluateAnswerRequest request){
        return xingHeService.evaluateAnswer(request);
    }
    //endregion

    //region 榜单
    /**
     * 获取榜单
     * @return
     */
    @PostMapping("GetBillboardList")
    @ApiOperation("获取榜单")
    public BizResult<List<ShoppingMallListDto>> getBillboardList(@RequestBody BaseMallIDRequest request){
        return xingHeService.getBillboardList(request);
    }

    /**
     * 获取榜单详情
     * @return
     */
    @PostMapping("GetBillboardDetails")
    @ApiOperation("获取榜单详情")
    public BizResult<List<ShoppingMallListDetailsDto>> getBillboardDetails(@RequestBody IdRequest request){
        return xingHeService.getBillboardDetails(request);
    }
    //endregion
    //region 绑定车牌
    /**
     * 绑定车牌
     * @return
     */
    @PostMapping("BindCar")
    @ApiOperation("绑定车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult bindCar(@RequestBody BindAndUnBindCarRequest request){
        return xingHeService.bindCar(request);
    }

    /**
     * 解绑车牌
     * @return
     */
    @PostMapping("UnBindCar")
    @ApiOperation("解绑车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult unBindCar(@RequestBody BindAndUnBindCarRequest request){
        return xingHeService.unBindCar(request);
    }

    /**
     * 获取当前集团下绑定的车牌号
     * @return
     */
    @PostMapping("GetBindCar")
    @ApiOperation("获取当前集团下绑定的车牌号")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BindCarDto> getBindCar(@RequestBody BaseMallIDRequest request) {
        return xingHeService.getBindCar(request);
    }


    @PostMapping("ChangeBindCar")
    @ApiOperation("换绑")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult changeBindCar(@RequestBody ChangeBindCarRequest request){
        return xingHeService.changeBindCar(request);
    }
    //endregion
    //region POC
    /**
     * IMS 发消息
     */
    @PostMapping("IMSSendMessage")
    @ApiOperation("IMS 发消息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult sendMessage(@RequestBody BaseUserIdRequest request){
        return xingHeService.sendMessage(request);
    }

    //endregion
    @PostMapping("FreeParkingByPlateNo")
    @ApiOperation("获取山姆券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult   freeParkingByPlateNo(@RequestBody FreeParkingByPlateNoRequest request){
        return xingHeService.freeParkingByPlateNo(request);
    }
}
