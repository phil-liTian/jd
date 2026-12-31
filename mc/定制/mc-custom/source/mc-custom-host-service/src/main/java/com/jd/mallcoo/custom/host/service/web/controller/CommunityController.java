package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.request.community.CalculationThermalValueRequest;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.custom.CommunityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2022-09-30
 */
@RestController
@RequestMapping("/Community")
@Api(tags = "社群")
public class CommunityController extends  BaseContoller {
    @Autowired
    private CommunityService communityService;

    @Autowired
    private AsyncService asyncService;

    /**
     * 刷数据
     *
     * @return
     */
    @PostMapping(value = "/BrushData")
    @ApiOperation("刷新数量等数据")
    public BizResult BrushData(@RequestBody BaseRequest request) {
        return communityService.BrushData(request);
    }

    /**
     * 刷塘管理中评论管理字段
     *
     * @return
     */
    @PostMapping(value = "/BrushManageCommentField")
    @ApiOperation("刷塘管理中评论管理字段")
    public BizResult<Long> BrushManageCommentField(@RequestBody BaseRequest request) {
        return communityService.BrushManageCommentField(request);
    }

    /**
     * 第一次批量刷新频道数据
     * 将旧的标签刷成频道
     *
     * @return
     */
    @PostMapping(value = "/BrushRefreshChannel")
    @ApiOperation("第一次批量刷新频道数据（将旧的标签刷成频道）")
    public BizResult BrushRefreshChannel(@RequestBody BaseRequest request) {
        return communityService.BrushRefreshChannel(request);
    }

    //region 重算

    /**
     * 刷新塘关系
     *
     * @return
     */
    @PostMapping(value = "/BrushCircleRelationship")
    @ApiOperation("刷新塘关系")
    public BizResult BrushCircleRelationship(@RequestBody BaseRequest request) {
        return communityService.BrushCircleRelationship(request);
    }

    /**
     * 重算帖子数据
     *
     * @return
     */
    @PostMapping(value = "/RerunArticleCount")
    @ApiOperation("重算帖子数据")
    public BizResult rerunArticleCount(@RequestBody IdRequest request) {
        return communityService.rerunArticleCount(request);
    }

    /**
     * 重算塘数据
     *
     * @return
     */
    @PostMapping(value = "/RerunCircleCount")
    @ApiOperation("重算塘数据")
    public BizResult rerunCircleCount(@RequestBody IdRequest request) {
        return communityService.rerunCircleCount(request);
    }

    /**
     * 重算频道数据
     *
     * @return
     */
    @PostMapping(value = "/RerunChannelCount")
    @ApiOperation("重算频道数据")
    public BizResult rerunChannelCount(@RequestBody IdRequest request) {
        return communityService.rerunChannelCount(request);
    }

    /**
     * 重算话题数据
     *
     * @return
     */
    @PostMapping(value = "/RerunTopicCount")
    @ApiOperation("重算话题数据")
    public BizResult rerunTopicCount(@RequestBody IdRequest request) {
        return communityService.rerunTopicCount(request);
    }

    /**
     * 重算用户数据
     *
     * @return
     */
    @PostMapping(value = "/RerunUserCount")
    @ApiOperation("重算用户数据")
    public BizResult rerunUserCount(@RequestBody IdRequest request) {
        return communityService.rerunUserCount(request);
    }

    /**
     * 首次计算热力值
     *
     * @return
     */
    @PostMapping(value = "/CalculationThermalValue")
    @ApiOperation("首次计算热力值")
    public BizResult calculationThermalValue(@RequestBody  CalculationThermalValueRequest request){
         return communityService.calculationThermalValue(request);
    }

    /**
     * 频道热力值
     * @param request
     * @return
     */
    @PostMapping(value = "/ThermalValueByChannelJob")
    @ApiOperation("首次计算热力值")
    public BizResult thermalValueByChannelJob(@RequestBody BaseMallIDRequest request){
        asyncService.asyncDo(() ->{
            communityService.thermalValueByChannelJob(request.getMallID());
        });
        return new BizResult<>();
    }

    /**
     * 塘热力值
     * @param request
     * @return
     */
    @PostMapping(value = "/ThermalValueByCircleJob")
    @ApiOperation("塘热力值")
    public BizResult thermalValueByCircleJob(@RequestBody BaseMallIDRequest request){
        asyncService.asyncDo(() ->{
            communityService.thermalValueByCircleJob(request.getMallID());
        });
        return new BizResult<>();
    }

    /**
     * 批量刷新UpdateArticleTime字段
     * @param request
     * @return
     */
    @PostMapping(value = "/BrushUpdateArticleTimeFile")
    @ApiOperation("批量刷新UpdateArticleTime字段")
    public BizResult BrushUpdateArticleTimeFile(@RequestBody BaseMallIDRequest request){
        return communityService.BrushUpdateArticleTimeFile(request);
    }
    //endregion


    //region 定时程序
    /**
     * 计算热力值的定时程序
     * @return
     */
    @PostMapping(value = "/ThermalValueJob")
    @ApiOperation("计算热力值的定时程序")
    public BizResult thermalValueJob(@RequestBody BaseRequest request) {
        return communityService.thermalValueJob(request);
    }


    //endregion
}
