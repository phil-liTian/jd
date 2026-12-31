package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseCodeDTO;
import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseProjectManagementQuery;
import com.jd.mallcoo.custom.core.service.custom.AdvertiseService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Description 广告投放
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:37
 **/
@RestController
@Api(tags = "广告投放")
@RequestMapping("/advertise")
public class AdvertiseController extends BaseController {

    @Autowired
    private AdvertiseService advertiseService;

    @ApiOperation("判断项目[+小程序]是否开启广告投放")
    @PostMapping(value = "/checkProjectAdvertiseStatus")
    public BizResult<Boolean> checkProjectAdvertiseStatus(@RequestBody AdvertiseProjectManagementQuery request) {
        return getResult(x -> advertiseService.checkProjectAdvertiseStatus(x), request);
    }

    @ApiOperation("根据项目+小程序AppID查询广告投放信息")
    @PostMapping(value = "/getProjectAdvertise")
    public BizResult<AdvertiseCodeDTO> getProjectAdvertise(@RequestBody AdvertiseProjectManagementQuery request) {
        return getResult(x -> advertiseService.getProjectAdvertise(x), request);
    }

}
