package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.QueryMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.QueryMallCardResponse;
import com.jd.mallcoo.custom.contract.request.henglong.HasConsumeByUserIDRequest;
import com.jd.mallcoo.custom.core.service.custom.HengLongService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/henglong")
@Api(tags = "恒隆服务")
public class HengLongController extends  BaseContoller {
    @Autowired
    private HengLongService hengLongService;

    @RequestMapping(value = "/queryMallCard", method = RequestMethod.POST)
    @ApiOperation("恒隆查询会员信息")
    public BizResult<QueryMallCardResponse> queryMallCard(@RequestBody QueryMallCardRequest request) {
        return  getResult(x->hengLongService.queryMallCard(x),request);
    }


    /**
     * 判断是否有消费
     * @return
     */
    @RequestMapping(value = "/GetHasConsumeByUserID", method = RequestMethod.POST)
    @ApiOperation("判断是否有消费")
    public BizResult<Boolean>  getHasConsumeByUserID(@RequestBody HasConsumeByUserIDRequest request){
        return  hengLongService.getHasConsumeByUserID(request);
    }

    /**
     * 券核销通知
     * 接收券核销通知，通过 trdApiClient.AnyMallCard-RedeemCoupon 通知第三方
     */
    @RequestMapping(value = "/MQ/UseCoupon", method = RequestMethod.POST)
    @ApiOperation("券核销通知")
    public BizResult UseCoupon(@RequestBody MQUseCouponRequest request) {
        return hengLongService.useCoupon(request);
    }
}
