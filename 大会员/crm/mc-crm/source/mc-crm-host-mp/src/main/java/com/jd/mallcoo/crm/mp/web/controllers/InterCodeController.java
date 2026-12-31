package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.GetMallListByQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.ProjectMapping;
import com.jd.mallcoo.crm.mp.service.InterMobileCodeService;
import com.jd.mallcoo.crm.mp.service.ProjectService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.InterMobileCode;
import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 国际手机号库
 *
 * @author wangchongfei
 * @date 2024-03-25
 */
@RestController
@Api(tags = "国际手机号库")
public class InterCodeController {

    @Resource
    private InterMobileCodeService interMobileCodeService;

    /**
     * 获取所有的国际手机号code
     * @return
     */
    @GetMapping("interMobileCode/getAll")
    @CheckPermission
    @ApiOperation("获取所有的国际手机号code")
    public BizResult<List<InterMobileCode>> interMobileCodeService() {
        List<InterMobileCode> projects = interMobileCodeService.getAll();
        return new BizResult<>(projects);
    }
}
