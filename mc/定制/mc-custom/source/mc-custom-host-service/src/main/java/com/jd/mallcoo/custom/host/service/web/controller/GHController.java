package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.dto.gh.BatchAddShopResult;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.request.gh.BatchAddShopRequest;
import com.jd.mallcoo.custom.contract.request.gh.UpdateShopStatusRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.service.custom.GHService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author liuxiaoqing45
 * @date 2024-08-15
 */
@RestController
@ApiOperation("光环")
@RequestMapping("GH")
public class GHController extends BaseContoller{
    @Autowired
    private GHService ghService;

    @Autowired
    private ClientUser clientUser;

    /**
     * 开绑卡事件
     *
     * @return
     */
    @RequestMapping(value = "/MQOpenOrBindingMallCard", method = RequestMethod.POST)
    @ApiOperation("开绑卡事件推送")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return ghService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 车场缴费事件推送
     * @param request
     * @return
     */
    @RequestMapping(value = "/MQPayParkFee", method = RequestMethod.POST)
    @ApiOperation("车场缴费事件推送")
    public BizResult MQPayParkFee(@RequestBody MQPayParkFeeRequest request){
        return ghService.MQPayParkFee(request);
    }

    /**
     * 消费积分事件
     * @param request
     * @return
     */
    @RequestMapping(value = "/MQConsumeBonus", method = RequestMethod.POST)
    @ApiOperation("消费积分事件推送")
    public BizResult MQConsumeBonus(@RequestBody MQConsumeBonus request) {
        return ghService.MQConsumeBonus(request);
    }
    /**
     * 批量新增公约商户
     * @param request
     * @return
     */
    @RequestMapping(value = "/BatchAddShop", method = RequestMethod.POST)
    @ApiOperation("批量新增公约商户")
    public  BizResult<BatchAddShopResult> batchAddShop(@RequestBody BatchAddShopRequest request) {
        return ghService.batchAddShop(request);
    }

    /**
     * 更新公约商户状态
     * @param request
     * @return
     */
    @RequestMapping(value = "/UpdateShopStatus", method = RequestMethod.POST)
    @ApiOperation("更新公约商户状态")
    public  BizResult updateShopStatus(@RequestBody UpdateShopStatusRequest request){
        return ghService.updateShopStatus(request);
    }

    /**
     * 卡等级变更事件(保证业主卡的卡等级不被降级)
     */
    @PostMapping(value = "/MQ/MQGradeChange")
    @ApiOperation("卡等级变更事件(保证业主卡的卡等级不被降级)")
    public ResultVO MQGradeChange(@RequestBody MQGradeChangeModel request){
        return ghService.MQGradeChange(request);
    }
}
