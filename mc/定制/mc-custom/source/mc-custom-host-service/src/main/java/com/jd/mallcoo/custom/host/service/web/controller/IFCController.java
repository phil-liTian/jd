package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.ifc.StafferResignRequest;
import com.jd.mallcoo.custom.core.service.custom.IFCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-05-26
 */
@RestController
@RequestMapping("/IFC")
@Api(tags = "IFC")
public class IFCController extends BaseContoller{

    @Autowired
    private IFCService ifcService;
    /**
     * 员工离职
     * @param request
     * @return
     */
    @RequestMapping(value = "/StafferResign", method = RequestMethod.POST)
    @ApiOperation("员工离职")
    public BizResult stafferResign(@RequestBody StafferResignRequest request){
         return ifcService.stafferResign(request);
    }
}
