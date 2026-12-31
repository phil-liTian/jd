package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhuoYueService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-02-13
 */
@RestController
@RequestMapping("ZhuoYue")
public class ZhuoYueController extends BaseController{
    @Autowired
    private ZhuoYueService zhuoYueService;

    /**
     * 获取搜索发现列表
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSearchFoundList", method = RequestMethod.POST)
    @ApiOperation("获取搜索发现")
    public BizResult getSearchFoundList(@RequestBody BaseMallIDRequest request) {
        return zhuoYueService.getSearchFoundList(request);
    }
}
