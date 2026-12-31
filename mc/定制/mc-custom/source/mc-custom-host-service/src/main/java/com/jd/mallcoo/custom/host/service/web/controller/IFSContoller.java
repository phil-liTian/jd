package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.discount.*;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.ifs.ManZengDeduction;
import com.jd.mallcoo.custom.core.service.custom.IFSManZengDeductionService;
import com.jd.mallcoo.custom.core.service.custom.IFSService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/IFS")
@Api(tags = "IFS服务")
public class IFSContoller extends  BaseContoller {
    @Autowired
    private IFSManZengDeductionService ifsManZengDeductionService;

    @Autowired
    private IFSService ifsService;

    @RequestMapping(value = "/manzeng", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车商场管理列表分页查询")
    public BizResult<Boolean> manzeng(@RequestBody ManZengDeduction request) {
        return  getResult(x->ifsManZengDeductionService.manzeng(x),request);
    }

    //region
    /**
     * 获取勋章优惠
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetMedalDiscounts", method = RequestMethod.POST)
    @ApiOperation("获取勋章优惠")
    public ResultVO getMedalDiscounts(@RequestBody GetStandardRightsRequest request)
    {
        return ifsService.getMedalDiscounts(request);
    }

    /**
     * 核销优惠
     * @param request
     * @return
     */
    @RequestMapping(value = "/DeductMedalDiscountsByGift", method = RequestMethod.POST)
    @ApiOperation("核销勋章优惠")
    public ResultVO deductMedalDiscountsByGift(@RequestBody DeductStandardRightsRequest request) {
        return ifsService.deductMedalDiscounts(request,4);
    }

    /**
     * 核销优惠
     * @param request
     * @return
     */
    @RequestMapping(value = "/DeductMedalDiscountsByActivity", method = RequestMethod.POST)
    @ApiOperation("核销勋章优惠")
    public ResultVO deductMedalDiscountsByActivity(@RequestBody DeductStandardRightsRequest request) {
        return ifsService.deductMedalDiscounts(request,3);
    }
    /**
     * 回滚勋章优惠
     * @param request
     * @return
     */
    @RequestMapping(value = "/RollbackMedalDiscounts", method = RequestMethod.POST)
    @ApiOperation("回滚勋章优惠")
    public  ResultVO RollbackMedalDiscounts(@RequestBody RollbackStandardRightsRequest request)
    {
        return ifsService.RollbackMedalDiscounts(request);
    }
    //endregion


    /**
     * 销售数据上报同步至第三方
     * @param request
     * @return
     */
    @PostMapping(value = "/MQ/SalesReport")
    @ApiOperation("销售数据上报同步")
    public  ResultVO salesReport(@RequestBody List<MQSalesReportRequest> request)
    {
        return ifsService.salesReport(request);
    }

    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    @PostMapping(value = "/MQ/MQBindAndUnBindCar")
    @ApiOperation("绑定车牌和解绑车牌推送")
    public ResultVO MQBindAndUnBindCar(@RequestBody MQBindAndUnBindCarRequest request){
        return ifsService.MQBindAndUnBindCar(request);
    }

    /**
     * 卡等级变更事件
     */
    @PostMapping(value = "/MQ/MQGradeChange")
    @ApiOperation("卡等级变更事件")
    public ResultVO MQGradeChange(@RequestBody MQGradeChangeModel request){
        return ifsService.MQGradeChange(request);
    }

    /**
     * 执行科拓固定车
     * @return
     */
    @PostMapping(value = "/ExecuteCarCard")
    @ApiOperation("执行科拓固定车")
    public BizResult executeCarCard(){
        return ifsService.executeFixedCar();
    }

    /**
     * 执行科拓固定车
     * @return
     */
    @PostMapping(value = "/RetryPlateNo")
    @ApiOperation("科拓固定车（车牌重新执行）")
    public BizResult retryPlateNo(@RequestParam("mallId") Long mallId,@RequestParam("plateNo") String plateNo){
        return ifsService.retryPlateNo(mallId,plateNo);
    }

    /**
     * 消费积分推送
     * @param request
     * @return
     */
    @PostMapping("MQConsumeBonus")
    public BizResult MQConsumeBonus(@RequestBody MQConsumeBonusRequest request)
    {
       return ifsService.MQConsumeBonus(request);
    }
    /**
     * 退货退积分
     * @param request
     * @return
     */
    @PostMapping("MQReturnBonus")
    public  BizResult MQReturnBonus(@RequestBody MQReturnBonusHistoryRequest request)
    {
        return ifsService.MQReturnBonus(request);
    }

}
