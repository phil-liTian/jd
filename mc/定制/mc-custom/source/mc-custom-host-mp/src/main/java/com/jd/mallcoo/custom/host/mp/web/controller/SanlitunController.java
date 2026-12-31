package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListResponse;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.SavemedalConfigRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.SanlitunService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;
import retrofit2.http.Body;
import retrofit2.http.POST;
import retrofit2.http.Url;

import java.lang.reflect.Method;
import java.util.List;

@RestController
@RequestMapping("/Sanlitun")
@Api(tags = "三里屯后台接口")
public class SanlitunController extends BaseController {
    @Autowired
    private SanlitunService sanlitunService;

    @ApiOperation("勋章列表")
    @RequestMapping(value = "/medalConfigList",method = RequestMethod.POST)
    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<Pager<MedalConfigListResponse>> medalConfigList(@RequestBody MedalConfigListRequest request) {
        return getResult(x -> sanlitunService.medalConfigList(x), request);
    }
    @ApiOperation("所有配置的勋章")
    @RequestMapping(value = "/allMedalIds",method = RequestMethod.POST)
    @CheckPermission(PermissionList.SANLITUN_Medal)
    public BizResult<List<Long>> allMedalIds(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> sanlitunService.allMedalIds(x), request);
    }

    @ApiOperation("保存勋章")
    @CheckPermission(PermissionList.SANLITUN_Medal)
    @RequestMapping(value = "/savemedalConfig",method = RequestMethod.POST)
    public BizResult<Boolean> savemedalConfig(@RequestBody SavemedalConfigRequest request) {
        return getResult(x -> sanlitunService.savemedalConfig(x), request);
    }

    @ApiOperation("删除勋章")
    @CheckPermission(PermissionList.SANLITUN_Medal)
    @RequestMapping(value = "/delmedalConfig",method = RequestMethod.POST)
    public BizResult<Boolean> delmedalConfig(@RequestBody IdRequest request) {
        return getResult(x -> sanlitunService.delmedalConfig(x), request);
    }

    @ApiOperation("勋章详情")
    @CheckPermission(PermissionList.SANLITUN_Medal)
    @RequestMapping(value = "/medalConfigDetail",method = RequestMethod.POST)
    public BizResult<MedalConfigListResponse> medalConfigDetail(@RequestBody IdRequest request) {
        return getResult(x -> sanlitunService.medalConfigDetail(x), request);
    }

}
