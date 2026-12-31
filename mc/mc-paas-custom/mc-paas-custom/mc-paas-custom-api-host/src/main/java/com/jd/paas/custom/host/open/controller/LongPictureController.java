package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.request.longPicture.GetLongPictureRequest;
import com.jd.paas.custom.api.contract.response.longpicture.LongPictureDto;
import com.jd.paas.custom.api.core.service.LongPictureService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@RestController
@RequestMapping("LongPicture")
@Api(tags = "瀑布流")
public class LongPictureController {
    @Autowired
    private LongPictureService longPictureService;

    /**
     * 获取瀑布流
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetLongPictureList", method = RequestMethod.POST)
    @ApiOperation("获取瀑布流")
    public BizResult<List<LongPictureDto>> GetLongPictureList(@RequestBody GetLongPictureRequest request) {
       return longPictureService.GetLongPictureList(request);
    }
}
