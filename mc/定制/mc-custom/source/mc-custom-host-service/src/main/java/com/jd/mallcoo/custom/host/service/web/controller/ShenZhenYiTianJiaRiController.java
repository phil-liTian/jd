package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.szytjr.QueryMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.szytjr.QueryMallCardResponse;
import com.jd.mallcoo.custom.core.service.custom.SZYTJRService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/SZYTJR")
@Api(tags = "深圳益田假日广场")
public class ShenZhenYiTianJiaRiController extends BaseContoller {

    @Autowired
    private SZYTJRService szytjrService;

    @RequestMapping(value = "/GetMemberInfo", method = RequestMethod.POST)
    @ApiOperation("定制会员信息查询接口")
    public BizResult<QueryMallCardResponse> getMemberInfo(@RequestBody QueryMallCardRequest request) {
        return getResult(()->szytjrService.getMemberInfo(request));
    }

}
