package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.*;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftActivityResponse;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftCouponInfoResponse;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftExchangeOrderResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.DLSDGCService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.util.List;

@RestController
@RequestMapping("/DLSDGC")
@Api(tags = "大连时代广场相关定制后台接口")
public class DLSDGCMpController extends BaseController{

    @Autowired
    private DLSDGCService dlsdgcService;

    @ApiOperation("查询积分兑换活动列表")
    @RequestMapping(value = "/GetGiftActivityList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT)
    public BizResult<Pager<GiftActivityResponse>> getGiftActivityList(@RequestBody GiftActivityListRequest request){
        return dlsdgcService.getGiftActivityList(request);
    }

    @ApiOperation("修改积分兑换活动状态")
    @RequestMapping(value = "/ChangeGiftActivityStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> changeGiftActivityStatus(@RequestBody @Valid ChangeGiftActivityRequest request){
        return dlsdgcService.changeGiftActivityStatus(request);
    }

    @ApiOperation("保存积分兑换活动配置")
    @RequestMapping(value = "/SaveGiftActivityConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> saveGiftActivityConfig(@RequestBody @Valid SaveGiftActivityRequest request){
        return dlsdgcService.saveGiftActivityConfig(request);
    }


    @ApiOperation("查询积分兑换活动详情")
    @RequestMapping(value = "/GetGiftActivityDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<GiftActivityResponse> getGiftActivityDetail(@RequestBody GiftActivityDetailRequest request){
        return dlsdgcService.getGiftActivityDetail(request);
    }

    @ApiOperation("查询礼品券列表")
    @RequestMapping(value = "/GetGiftCouponList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Pager<GiftCouponInfoResponse>> getGiftCouponList(@RequestBody GiftCouponInfoListRequest request){
        return dlsdgcService.getGiftCouponList(request);
    }

    @ApiOperation("删除礼品券")
    @RequestMapping(value = "/DeleteGiftCouponStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> deleteGiftCouponStatus(@RequestBody @Valid ChangeGiftActivityRequest request){
        return dlsdgcService.deleteGiftCouponStatus(request);
    }


    @ApiOperation("查询兑换订单列表")
    @RequestMapping(value = "/GetGiftExchangeOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT)
    public BizResult<Pager<GiftExchangeOrderResponse>> getGiftExchangeOrderList(@RequestBody GiftExchangeOrderListRequest request){
        return dlsdgcService.getGiftExchangeOrderList(request);
    }


    @ApiOperation("保存礼品券配置")
    @RequestMapping(value = "/SaveGiftCouponInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> saveGiftCouponInfo(@RequestBody @Valid SaveGiftCouponInfoRequest request){
        return dlsdgcService.saveGiftCouponInfo(request);
    }

    @ApiOperation("更新礼品信息配置")
    @RequestMapping(value = "/UpdateGiftInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> updateGiftInfo(@RequestBody @Valid SaveGiftCouponInfoRequest request){
        return dlsdgcService.updateGiftInfo(request);
    }

    @ApiOperation("更新礼品券投放数量")
    @RequestMapping(value = "/UpdateGiftCouponPutInNum", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<Boolean> updateGiftCouponPutInNum(@RequestBody @Valid SaveGiftCouponInfoRequest request){
        return dlsdgcService.updateGiftCouponPutInNum(request);
    }


    /**
     * 获取保级记录操作日志
     * @param request
     * @return
     */
    @ApiOperation("获取保级记录操作日志")
    @PostMapping("/GetGiftExchangeOrderLogs")
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public BizResult<List<OperateLogDto>> getGiftExchangeOrderLogs(@RequestBody IdRequest request)
    {
        return  dlsdgcService.getGiftExchangeOrderLogs(request);
    }
    @ApiOperation("订单导出")
    @GetMapping("/ExportExchangeOrder")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_EDIT)
    public ResponseEntity<byte[]> exportExchangeOrder(GiftExchangeOrderListRequest req) throws Exception {
        req.setPageIndex(0);
        Pager<GiftExchangeOrderResponse> data = dlsdgcService.getGiftExchangeOrderList(req).getData();
        return export(data.getData(), GiftExchangeOrderResponse.class, "积分换礼订单信息");
    }

    /**
     * 获取可参与积分
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetUsableBonus", method = RequestMethod.POST)
    @ApiOperation("获取可参与积分")
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_DO)
    public BizResult<Double> getUsableBonus(@RequestBody UsableBonusRequest request)
    {
        return new BizResult<>(dlsdgcService.getUsableBonus(request));
    }

    /**
     * 获取可参与积分及礼品兑换券信息
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetGiftCouponInfo", method = RequestMethod.POST)
    @ApiOperation("获取可参与积分及礼品兑换券信息")
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_DO)
    public BizResult<GiftActivityResponse> getGiftCouponInfo(
            @RequestBody UsableBonusRequest request) {

        return new BizResult<>(dlsdgcService.getGiftCouponInfo(request));
    }

    /**
     * 兑换并核销
     * @param request
     * @return
     */
    @RequestMapping(value = "/DoExchangeGift", method = RequestMethod.POST)
    @ApiOperation("兑换并核销")
    @CheckPermission(PermissionList.DLSDGC_EXCHANGE_GIFT_DO)
    public BizResult<Boolean> doExchangeGift(
            @RequestBody DoExchangeGiftRequest request) {

        return new BizResult<>(dlsdgcService.doExchangeGift(request));
    }

}
