package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.DaemonsStartResult;
import com.jd.mallcoo.tuan.api.core.service.TuanRateLimiterService;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/Cache/")
public class CacheController {

    @Autowired
    private TuanRateLimiterService tuanRateLimiterService;

    @RequestMapping("DaemonsStart")
    @Operation(summary = "执行缓存")
    public ResultVO<DaemonsStartResult> serverTime() {
        return ResultVOUtil.success(tuanRateLimiterService.cacheStockLimit());
    }
}
