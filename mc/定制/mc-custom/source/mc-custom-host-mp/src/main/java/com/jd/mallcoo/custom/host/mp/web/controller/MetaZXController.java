package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.request.metazx.OldMemberPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.metazx.UpdateMemberRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.MetaZXService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
@RestController
@RequestMapping("MetaZX")
@Api(tags = "Meta ZX相关定制")
public class MetaZXController extends BaseController{
    @Autowired
    private MetaZXService metaZXService;

    /**
     * 获取旧会员数据
     * @param request
     * @return
     */
    @ApiOperation("获取旧会员数据")
    @RequestMapping(value = "/GetPageList", method = RequestMethod.POST)
    //@CheckPermission(PermissionList.META_ZX_OLD_MEMBER)
    public BizResult getPageList(@RequestBody OldMemberPageListRequest request)
    {
        return metaZXService.getPageList(request);
    }

    /**
     * 导入数据
     * @param request
     * @return
     */
    @ApiOperation("导入数据")
    @RequestMapping(value = "/UpdateMember", method = RequestMethod.POST)
    //@CheckPermission(PermissionList.META_ZX_OLD_MEMBER)
    public BizResult updateMember(@RequestBody UpdateMemberRequest request){
        return metaZXService.updateMember(request);
    }

}
