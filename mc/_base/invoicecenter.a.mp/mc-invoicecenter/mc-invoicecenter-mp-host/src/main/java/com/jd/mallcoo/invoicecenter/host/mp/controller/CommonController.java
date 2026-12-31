package com.jd.mallcoo.invoicecenter.host.mp.controller;

import com.jd.mallcoo.invoicecenter.common.utils.BizResultUtil;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.GetExtConfigRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.MallClient;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.GetMallListRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 15:05
 * @desc : 文件描述
 */
@RestController
@Api(tags = "基础信息管理")
@RequestMapping("Common")
public class CommonController {

    @Autowired
    private MallClient mallClient;

    @PostMapping(value = "/getMallList")
    @ApiOperation("查询项目信息")
    public BizResult<List<MallInfoModel>> getMallList() {
        var mallList = mallClient.GetMallList(new GetMallListRequest(true,10000));
        return BizResultUtil.success(mallList.getData());
    }
}
