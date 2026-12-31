package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.BatchImportCommunityRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.CommunityInfoListRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.ComponentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.UpdateCommunityInfoRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.RenHengService;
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
 * @date 2022-07-13
 */
@RestController
@Api(tags = "仁恒定制")
@RequestMapping("RenHeng")
public class RenHengController extends BaseController{
    @Autowired
    private RenHengService renHengService;

    /**
     * 获取组件配置
     * @param request
     * @return
     */
    @ApiOperation("获取组件配置")
    @PostMapping(value = "/GetComponentConfig")
    public BizResult getComponentConfig(@RequestBody BaseMallIDRequest request) {
        return renHengService.getComponentConfig(request);
    }

    /**
     * 获取组件配置
     * @param request
     * @return
     */
    @ApiOperation("获取组件配置")
    @PostMapping(value = "/UpdateComponentConfig")
    public BizResult updateComponentConfig(@RequestBody ComponentConfigRequest request) {
        return renHengService.updateComponentConfig(request);
    }

    //region 我的社区
    /**
     * 分页获取社区
     *
     * @param request
     * @return
     */
    @ApiOperation("社区列表")
    @PostMapping(value = "/GetCommunityInfoList")
    public BizResult getCommunityInfoList(@RequestBody CommunityInfoListRequest request) {
        return renHengService.getCommunityInfoList(request);
    }

    /**
     * 编辑社区
     *
     * @return
     */
    @ApiOperation("编辑社区")
    @PostMapping(value = "/UpdateCommunityInfo")
    public BizResult updateCommunityInfo(@RequestBody UpdateCommunityInfoRequest request) {
        return renHengService.updateCommunityInfo(request);
    }

    /**
     * 批量导入社区
     *
     * @return
     */
    @ApiOperation("批量导入社区")
    @PostMapping(value = "/BatchImportCommunityInfo")
    public BizResult batchImportCommunityInfo(@RequestBody BatchImportCommunityRequest request) {
        return renHengService.batchImportCommunityInfo(request);
    }

    /**
     * 删除社区
     * @param request
     * @return
     */
    @ApiOperation("删除社区")
    @PostMapping(value = "/DeleteCommunityInfo")
    public BizResult deleteCommunityInfo(@RequestBody  IdRequest request){
        return renHengService.deleteCommunityInfo(request);
    }
    //endregion
}
