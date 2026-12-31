package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;

@RestController
@RequestMapping("/Common/")
public class CommonController {

    /**
     * 获取服务器时间
     */
    @RequestMapping("ServerTime")
    @Operation(summary = "获取服务器时间")
    public ResultVO<Long> serverTime() {
        var time = TimeUtil.convertDateTimeInt(LocalDateTime.now());
        return ResultVOUtil.success(time);
        //return ResultVOUtil.success(System.currentTimeMillis());
    }


}
