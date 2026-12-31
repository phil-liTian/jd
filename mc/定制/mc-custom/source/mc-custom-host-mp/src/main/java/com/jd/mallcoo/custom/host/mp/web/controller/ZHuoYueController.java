package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhuoyue.*;
import com.jd.mallcoo.custom.mpcore.client.user.dto.UserExpiredBounsModel;
import com.jd.mallcoo.custom.mpcore.service.custom.ZHuoYueService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
@RestController
@RequestMapping("/ZHuoYue/")
@Api(tags = "卓悦")
public class ZHuoYueController extends  BaseController  {
    @Autowired
    private ZHuoYueService zHuoYueService;
    /**
     * 获取用户和会员信息
     * @param request
     * @return
     */
    @PostMapping(value = "GetUserAndMallCard")
    @ApiOperation("获取用户和会员信息")
    public BizResult getUserAndMallCard(@RequestBody SelectUserAndMallCardRequest request) {
        return  zHuoYueService.getUserAndMallCard(request);
    }

    /**
     * 获取清零积分
     * @param request
     * @return
     */
    @PostMapping(value = "GetUserExpiredBouns")
    @ApiOperation("获取清零积分")
    public BizResult<UserExpiredBounsModel> getUserExpiredBouns(@RequestBody BaseIdRequest request){
        return  zHuoYueService.getUserExpiredBouns(request);
    }

    /**
     * 升降级规则
     * @param request
     * @return
     */
    @PostMapping(value = "GetMallCardUpCondition")
    @ApiOperation("升降级规则")
    public BizResult getMallCardUpCondition(@RequestBody BaseIdRequest request){
        return  zHuoYueService.getMallCardUpCondition(request);
    }

    /**
     * 预降级记录
     * @param request
     * @return
     */
    @PostMapping(value = "GetMallCardPreDeCondition")
    @ApiOperation("预降级记录")
    public BizResult getMallCardPreDeCondition(@RequestBody BaseIdRequest request){
        return  zHuoYueService.getMallCardPreDeCondition(request);
    }

    /**
     * 预降级记录
     * @param request
     * @return
     */
    @PostMapping(value = "GetUserTags")
    @ApiOperation("获取BI标签")
    public BizResult getUserTags(@RequestBody UserTagsRequest request){
        return  zHuoYueService.getUserTags(request.getId(),request.getMallID(),request.isGroup());
    }

    /**
     * 更新会员附属信息
     * @return
     */
    @PostMapping(value = "UpdateMemberExt")
    @ApiOperation("更新会员附属信息")
    public BizResult updateMemberExt(@RequestBody UpdateMemberExtRequest request){
        return  zHuoYueService.updateMemberExt(request);
    }

    /**
     * 更新搜索发现
     * @param request
     * @return
     */
    @PostMapping(value = "UpdateSearchFound")
    @ApiOperation("更新")
    public BizResult updateSearchFound(@RequestBody UpdateSearchFoundRequest request){
        return  zHuoYueService.updateSearchFound(request);
    }

    /**
     * 获取搜索发现列表
     * @param request
     * @return
     */
    @PostMapping(value = "GetSearchFoundList")
    @ApiOperation("获取列表")
    public BizResult getSearchFoundList(@RequestBody  SearchFoundListRequest request){
        return  zHuoYueService.getSearchFoundList(request);
    }

    /**
     * 获取搜索发现列表
     * @param request
     * @return
     */
    @PostMapping(value = "getSearchFound")
    @ApiOperation("获取搜索发现列表")
    public BizResult getSearchFound(@RequestBody  BaseIdRequest request){
        return  zHuoYueService.getSearchFound(request);
    }

    /**
     * 更新状态
     * @return
     */
    @PostMapping(value = "UpdateSearchFoundStatus")
    @ApiOperation("更新状态")
    public  BizResult updateSearchFoundStatus(@RequestBody  UpdateSearchFoundStatusRequest request){
        return  zHuoYueService.updateSearchFoundStatus(request);
    }
}
