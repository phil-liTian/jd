package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.UserActiveInsertRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserActiveWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.UserActiveWrapper;
import com.jd.mallcoo.crm.mp.objmapping.UserActiveMapping;
import com.jd.mallcoo.crm.mp.service.UserActiveService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 用户激活项目
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@RestController
@Api(tags = "用户激活项目")
@CheckMaint("XTCRM3.0")
public class UserActiveController {

    @Resource
    private UserActiveService userActiveService;

    /**
     * 查询用户激活的项目列表
     *
     * @param userId 用户id
     * @return
     */
    @GetMapping("/useractive/list")
    @CheckPermission
    @ApiOperation("查询用户激活的项目列表")
    @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = true)
    public BizResult<List<UserActiveWrapperDTO>> getUserActives(@RequestParam @Min(1) Long userId) {
        List<UserActiveWrapper> list = userActiveService.getUserActiveWrapper(userId);
        List<UserActiveWrapperDTO> dto = UserActiveMapping.INSTANCE.toDTO(list);

        return new BizResult<>(dto);
    }

    /**
     * 新增用户激活项目
     *
     * @param request 新增参数
     * @return
     */
    @PostMapping("useractive/insert")
    @CheckPermission
    @ApiOperation("新增用户激活项目")
    public BizResult insertUserActive(@RequestBody @Validated UserActiveInsertRequest request) {
        userActiveService.insert(request.getUserId(), request.getGroupId(), request.getProjectId());
        return new BizResult<>();
    }
}
