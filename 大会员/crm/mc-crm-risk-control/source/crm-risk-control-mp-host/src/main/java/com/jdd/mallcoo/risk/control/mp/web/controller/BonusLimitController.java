package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.BonusLimitService;
import com.jdd.mallcoo.risk.control.mp.contract.request.BonusLimitUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.BonusLimitDTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
@Api(tags = "积分上限规则")
@RestController
public class BonusLimitController {
    @Autowired
    private BonusLimitService bonusLimitService;

    @GetMapping("/bonuslimit/getlist/byproject")
    @ApiOperation("获取指定项目下的积分上限规则配置")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true)
    })
    @CheckPermission
    public BizResult<List<BonusLimitDTO>> getLimits(@RequestParam Long projectId) {
        List<BonusLimitDTO> list = bonusLimitService.getBonusLimitList(projectId);
        return new BizResult<>(list);
    }

    @PostMapping("/bonuslimit/update")
    @ApiOperation("编辑积分上限规则")
    @CheckPermission(Permission.BONUS_LIMIT_EDIT)
    public BizResult updateLimit(@RequestBody @Validated BonusLimitUpdateRequest request) {
        bonusLimitService.updateLimit(request);
        return new BizResult();
    }
}
