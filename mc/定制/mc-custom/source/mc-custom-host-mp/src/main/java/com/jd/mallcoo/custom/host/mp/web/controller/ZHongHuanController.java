package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ReserveParkingSpaceConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ReserveOrderRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.UpdateReserveParkingSpaceConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.ZHongHuanService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ZhongHuanShopRecommendedDishesDto;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesSaveRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesShopRequest;

/**
 * @author liuxiaoqing45
 * @date 2025/11/12
 */
@RestController
@RequestMapping("/ZHongHuan/")
@Api(tags = "中环")
public class ZHongHuanController extends BaseController{

    @Autowired
    private ZHongHuanService zHongHuanService;

    /**
     * 获取配置
     * @param request 查询条件
     * @return 返回配置内容
     */
    @RequestMapping(value = "ReserveParkingSpace/GetConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZHONG_HUAN_RESERVE_PARKING_SPACE)
    public BizResult<ReserveParkingSpaceConfigDto> getReserveParkingSpaceConfig(@RequestBody BaseMallIDRequest request){
        return zHongHuanService.getReserveParkingSpaceConfig(request);
    }


    /**
     * 更新信息
     * @return 返回配置内容
     */
    @RequestMapping(value = "ReserveParkingSpace/UpdateConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZHONG_HUAN_RESERVE_PARKING_SPACE)
    public BizResult<ReserveParkingSpaceConfigDto> updateReserveParkingSpaceConfig(@RequestBody UpdateReserveParkingSpaceConfigRequest request){
        return zHongHuanService.updateReserveParkingSpaceConfig(request);
    }

    /**
     * 获取订单
     * @return
     */
    @RequestMapping(value = "ReserveParkingSpace/GetOrderPageList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZHONG_HUAN_RESERVE_PARKING_SPACE)
    public BizResult getReserveOrderList(@RequestBody ReserveOrderRequest request){
        return zHongHuanService.getReserveOrderList(request);
    }

    /**
     * 获取日志
     * @param request 入参
     * @return 出参
     */
    @RequestMapping(value = "ReserveParkingSpace/GetReserveOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ZHONG_HUAN_RESERVE_PARKING_SPACE)
    public BizResult<List<OperateLogDto>> getReserveOrderLogs(@RequestBody BaseIdRequest request)
    {
        return zHongHuanService.getReserveOrderLogs(request);
    }

    @RequestMapping(value = "ShopRecommendedDishes/GetPageList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)
    public BizResult<Pager<ZhongHuanShopRecommendedDishesDto>> getShopRecommendedDishesPageList(@RequestBody ZhongHuanShopRecommendedDishesPageRequest request) {
        return zHongHuanService.getShopRecommendedDishesPageList(request);
    }

    @RequestMapping(value = "ShopRecommendedDishes/GetDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)
    public BizResult<ZhongHuanShopRecommendedDishesDto> getShopRecommendedDishesDetail(@RequestBody BaseIdRequest request) {
        return zHongHuanService.getShopRecommendedDishesDetail(request);
    }

    @RequestMapping(value = "ShopRecommendedDishes/CheckShop", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)
    public BizResult<Boolean> checkShopRecommendedDishes(@RequestBody ZhongHuanShopRecommendedDishesShopRequest request) {
        return zHongHuanService.checkShopRecommendedDishes(request);
    }

    @RequestMapping(value = "ShopRecommendedDishes/Save", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)
    public BizResult<ZhongHuanShopRecommendedDishesDto> saveShopRecommendedDishes(@RequestBody ZhongHuanShopRecommendedDishesSaveRequest request) {
        return zHongHuanService.saveShopRecommendedDishes(request);
    }

    @RequestMapping(value = "ShopRecommendedDishes/Delete", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)
    public BizResult<Boolean> deleteShopRecommendedDishes(@RequestBody BaseIdRequest request) {
        return zHongHuanService.deleteShopRecommendedDishes(request);
    }
}
