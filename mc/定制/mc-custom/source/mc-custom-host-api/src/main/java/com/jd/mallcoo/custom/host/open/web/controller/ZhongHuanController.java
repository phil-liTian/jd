package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ReserveOrderDto;
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ReserveParkingSpaceConfigDto;
import com.jd.mallcoo.custom.contract.request.gh.SendSmSCodeRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.CancelReserveRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ReserveOrderListRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ReserveRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhongHuanService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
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
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ZhongHuanRecommendedDishDto;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesRequest;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
@RestController
@Api(tags = "中环")
@RequestMapping("ZhongHuan")
public class ZhongHuanController extends BaseController{

    @Autowired
    private ZhongHuanService zhongHuanService;


    /**
     *获取配置
     * @return 返回配置信息
     */
    @RequestMapping(value = "/ReserveParkingSpace/GetConfig", method = RequestMethod.POST)
    @ApiOperation("获取配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ReserveParkingSpaceConfigDto> getReserveParkingSpaceConfig(@RequestBody BaseMallIDRequest request){
        return zhongHuanService.getReserveParkingSpaceConfig(request);
    }

    /**
     *获取配置
     * @return 返回配置信息
     */
    @RequestMapping(value = "/ReserveParkingSpace/Reserve", method = RequestMethod.POST)
    @ApiOperation("预约车位")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> reserve(@RequestBody ReserveRequest request){
        return zhongHuanService.reserve(request);
    }

    /**
     * 获取预约订单
     * @return
     */
    @RequestMapping(value = "/ReserveParkingSpace/GetOrderList", method = RequestMethod.POST)
    @ApiOperation("获取预约订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult<List<ReserveOrderDto>>   getReserveOrderList(@RequestBody ReserveOrderListRequest request){
        return zhongHuanService.getReserveOrderList(request);
    }

    /**
     *发送验证码
     * @param request
     * @return
     */
    @RequestMapping(value = "/ReserveParkingSpace/SendSmSCode", method = RequestMethod.POST)
    @ApiOperation("发送验证码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO sendSmSCode(@RequestBody SendSmSCodeRequest request){
        return zhongHuanService.sendSmSCode(request);
    }

    /**
     * 取消预约
     * @return
     */
    @RequestMapping(value = "/ReserveParkingSpace/CancelReserve", method = RequestMethod.POST)
    @ApiOperation("取消预约")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult cancelReserve(@RequestBody CancelReserveRequest request) {
        return zhongHuanService.cancelReserve(request);
    }

    @RequestMapping(value = "/ShopRecommendedDishes/GetList", method = RequestMethod.POST)
    @ApiOperation("获取商户推荐菜")
    public BizResult<List<ZhongHuanRecommendedDishDto>> getShopRecommendedDishesList(
            @RequestBody ZhongHuanShopRecommendedDishesRequest request) {
        return zhongHuanService.getShopRecommendedDishesList(request);
    }
}
