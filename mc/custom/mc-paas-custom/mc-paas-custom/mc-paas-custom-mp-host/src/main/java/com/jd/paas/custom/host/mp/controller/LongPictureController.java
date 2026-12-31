package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.LongPicturePageListRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.UpdateLongPictureRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.UpdateLongPictureStatusRequest;
import com.jd.paas.custom.mp.contract.response.longPicture.LongPictureDto;
import com.jd.paas.custom.mp.core.service.LongPictureService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@RestController
@RequestMapping("/LongPicture")
@Api(tags = "长瀑布流")
public class LongPictureController {

    @Autowired
    private LongPictureService longPictureService;
    /**
     * 分页获取数据
     * @param request
     * @return
     */
    @ApiOperation("分页获取数据")
    @RequestMapping(value = "/GetLongPicturePageList", method = RequestMethod.POST)
    //@CheckPermission(Permission.Long_Picture)
    public BizResult<Pager<LongPictureDto>> getLongPicturePageList(@RequestBody LongPicturePageListRequest request) {
        return longPictureService.getLongPicturePageList(request);
    }

    /**
     * 获取详情
     * @param request
     * @return
     */
    @ApiOperation("获取详情")
    @RequestMapping(value = "/GetLongPicture", method = RequestMethod.POST)
    //@CheckPermission(Permission.Long_Picture)
    public  BizResult<LongPictureDto> getLongPicture(@RequestBody GetByIdAndMallIdRequest request) {
        return longPictureService.getLongPicture(request);
    }

    /**
     * 更新状态
     * @return
     */
    @ApiOperation("更新状态")
    @RequestMapping(value = "/UpdateLongPictureStatus", method = RequestMethod.POST)
    //@CheckPermission(Permission.Long_Picture)
    public BizResult updateLongPictureStatus(@RequestBody  UpdateLongPictureStatusRequest request){
        return longPictureService.updateLongPictureStatus(request);
    }

    /**
     * 编辑
     * @return
     */
    @ApiOperation("编辑")
    @RequestMapping(value = "/UpdateLongPicture", method = RequestMethod.POST)
    //@CheckPermission(Permission.Long_Picture)
    public BizResult updateLongPicture(@RequestBody UpdateLongPictureRequest request){
        return longPictureService.updateLongPicture(request);
    }
}
