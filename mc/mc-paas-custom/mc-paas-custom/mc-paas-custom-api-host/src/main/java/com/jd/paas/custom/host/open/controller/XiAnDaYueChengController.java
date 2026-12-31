package com.jd.paas.custom.host.open.controller;


import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.base.BasePageV1Request;
import com.jd.paas.custom.api.contract.request.xadyc.MemberDiscountRequest;
import com.jd.paas.custom.api.contract.response.xadyc.GetFreeSpaceNumByMallIDListResponse;
import com.jd.paas.custom.api.contract.response.xadyc.MemberDiscountResponse;
import com.jd.paas.custom.api.core.client.park.dto.GetFreeSpaceNumByMallIDResponse;
import com.jd.paas.custom.api.core.service.XiAnDaYueChengService;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.utils.BizResultUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("XADYC")
public class XiAnDaYueChengController{
    @Autowired
    private XiAnDaYueChengService xiAnDaYueChengService;

    @PostMapping("freeSpaceNum")
    public BizResult<GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse>> freeSpaceNum(@RequestBody BaseMallIdRequest request) {
        return BizResultUtil.success(xiAnDaYueChengService.GetFreeSpaceNumByMallID(request));
    }
    @PostMapping("getMemberDiscount")
    public BizResult<Pager<MemberDiscountResponse>> getMemberDiscount(@RequestBody BasePageV1Request<MemberDiscountRequest> request) {
        return BizResultUtil.success(xiAnDaYueChengService.getMemberDiscount(request));
    }

}
