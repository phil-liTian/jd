package com.jd.mallcoo.open.mp.web.controllers;


import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mallservice.contract.service.GetMallSimListRequest;
import com.jd.mallcoo.mallservice.contract.service.dto.MallBriDTO;
import com.jd.mallcoo.mallservice.contract.service.dto.MallGroupBriDTO;
import com.jd.mallcoo.mallservice.contract.service.dto.MallSimDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author xingyuyang
 * @date 20210810
 */
@Api(tags = "项目基础服务接口")
@RestController
@RequestMapping("/mallService")
public class MallServiceController {

    @Autowired
    private MallServiceClient mallServiceClient;

    @ApiOperation("查询项目列表（用于下拉列表）")
    @PostMapping("/getMallBriList")
    public BizResult<List<MallBriDTO>> getMallBriList() {

        var result = mallServiceClient.getMallBriList();
        if (result.code == 1) {
            return result.data;
        } else {
            return BizResultBuilder.Fail("调用MallService接口失败");
        }
    }

    @ApiOperation("查询项目列表（用于下拉列表）")
    @PostMapping("/getMallBriListByGroupId")
    public BizResult<List<MallSimDTO>> getMallBriListByGroupId(@RequestBody @Validated GetMallSimListRequest request) {

        var result = mallServiceClient.getMallSimList(request);
        if (result.code == 1) {
            return result.data;
        } else {
            return BizResultBuilder.Fail("调用MallService接口失败");
        }
    }

    @ApiOperation("查询集团列表（用于下拉列表）")
    @PostMapping("/getGroupBriList")
    public BizResult<List<MallGroupBriDTO>> getGroupBriList() {

        var result = mallServiceClient.getGroupBriList();
        if (result.code == 1) {
            return result.data;
        } else {
            return BizResultBuilder.Fail("调用MallService接口失败");
        }
    }
}
