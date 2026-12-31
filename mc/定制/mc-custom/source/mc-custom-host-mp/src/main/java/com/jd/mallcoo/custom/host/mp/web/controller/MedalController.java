package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.MedalService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
@RestController
@RequestMapping("Medal")
@Api(tags = "勋章")
public class MedalController {
    @Autowired
    private MedalService medalService;

    @ApiOperation("根据条件分页获取商场下的勋章列表")
    @RequestMapping(value = "/GetMedalList", method = RequestMethod.POST)
    public ResultVO getMedalList(@RequestBody MedalRequest request) {
        return  medalService.getMedalList(request);
    }
}
