package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.request.park.GetNodeCarInfoRequest;
import com.jd.mallcoo.custom.contract.response.park.GetNodeCarInfoResponse;
import com.jd.mallcoo.custom.core.service.custom.ParkService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 车场接口
 */
@RestController
@RequestMapping("/Park")
@Api(tags = "车场接口")
public class ParkController extends BaseController {

    @Autowired
    private ParkService parkService;

    @PostMapping("GetNodeCarInfo")
    @ApiOperation("根据通道获取当前车辆信息")
    public BizResult<GetNodeCarInfoResponse> getNodeCarInfo(@RequestBody GetNodeCarInfoRequest request) {
        return getResult(r -> parkService.getNodeCarInfo(r), request);
    }
}
