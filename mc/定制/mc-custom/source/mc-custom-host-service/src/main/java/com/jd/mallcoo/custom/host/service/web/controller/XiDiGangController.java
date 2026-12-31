package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.contract.request.xidigang.ConfirmStatusRequest;
import com.jd.mallcoo.custom.contract.request.xidigang.GetSettlementByShopIdRequest;
import com.jd.mallcoo.custom.contract.request.xidigang.GetSettlementDetailRequest;
import com.jd.mallcoo.custom.contract.response.hjactivity.GetQueueConfigResponse;
import com.jd.mallcoo.custom.contract.response.xidigang.XDGSettlementDetailRes;
import com.jd.mallcoo.custom.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.core.service.custom.XiDiGangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.util.List;


@RestController
@RequestMapping("/XiDiGang/")
@Api(tags = "熙地港Service接口")
public class XiDiGangController extends BaseContoller{
    @Autowired
    private XiDiGangService xiDiGangService;


    //region OA API
    @RequestMapping(value = "/OA/GetSettlementByShopId", method = RequestMethod.POST)
    @ApiOperation("查询结算单列表")
    public BizResult<List<XDGSettlementListRes>> GetSettlementByShopId(@RequestBody GetSettlementByShopIdRequest request) {
        return getResult(()->xiDiGangService.getSettlementByShopId(request));
    }

    @RequestMapping(value = "/OA/SettlementDetail", method = RequestMethod.POST)
    @ApiOperation("获取结算单券核销详情")
    public BizResult<XDGSettlementDetailRes> SettlementDetail(@RequestBody @Valid GetSettlementDetailRequest request) {
        return getResult(()->xiDiGangService.settlementDetail(request));
    }


    @RequestMapping(value = "/OA/ConfirmStatus", method = RequestMethod.POST)
    @ApiOperation("确认结算单状态")
    public BizResult<Boolean> ConfirmStatus(@RequestBody ConfirmStatusRequest request) {
        return  getResult(()->xiDiGangService.confirmStatus(request));
    }
    //endregion oa api

    //region 定时任务
    @PostMapping(value = "/SettlementJob")
    @ApiOperation("结算单截止定时任务")
    public BizResult<Boolean> SettlementJob() {
        xiDiGangService.settlementJob();
        return new BizResult(true);
    }
    //endregion

}
