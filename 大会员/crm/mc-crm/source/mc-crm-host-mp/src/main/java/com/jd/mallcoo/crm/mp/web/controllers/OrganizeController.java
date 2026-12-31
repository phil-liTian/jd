package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.OrganizeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.OrganizeInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.OrganizePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.OrganizeUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeBaseDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OrganizeBase;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimple;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimplePageParam;
import com.jd.mallcoo.crm.mp.objmapping.OrganizeMapping;
import com.jd.mallcoo.crm.mp.service.OrganizeService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 集团控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@RestController
@Api(tags = "集团")
@CheckMaint("XTCRM3.0")
public class OrganizeController {

    @Resource
    private OrganizeService organizeService;

    /**
     * 新增集团
     *
     * @param request 新增参数
     * @return
     */
    @PostMapping("/organize/insert")
    @CheckPermission(PermissionList.GROUP_EDIT)
    @ApiOperation("新增集团")
    public BizResult insert(@RequestBody @Validated OrganizeInsertRequest request) {
        if (request.getBusinessPoolType().equals(OrganizeTypeEnum.MEMBER_AND_BONUS.getCode())) {
            if (StringUtils.isBlank(request.getBusinessPoolName())) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NAME_NOT_NULL_FOR_ORGANIZE_IS_MEMBER_AND_BONUS);
            }
        }

        boolean success = organizeService.insert(request.getName(), request.getBusinessPoolType(), request.getOgDesc(), request.getBusinessPoolName());
        return new BizResult(success);
    }

    /**
     * 更新集团
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/organize/update")
    @CheckPermission(PermissionList.GROUP_EDIT)
    @ApiOperation("更新集团")
    public BizResult<Boolean> update(@RequestBody @Validated OrganizeUpdateRequest request) {
        boolean success = organizeService.update(request.getId(), request.getName(), request.getOgDesc());
        return new BizResult(success);
    }

    /**
     * 查询集团
     *
     * @param id 集团id
     * @return
     */
    @GetMapping("/organize")
    @CheckPermission(PermissionList.GROUP_LIST)
    @ApiOperation("查询集团")
    @ApiImplicitParam(dataType = "query", name = "id", value = "集团id", required = true)
    public BizResult<OrganizeDTO> getById(@RequestParam @Min(1) Long id) {
        Organize organize = organizeService.getOrganize(id);
        OrganizeDTO dto = OrganizeMapping.INSTANCE.toDTO(organize);

        return new BizResult<>(dto);
    }

    /**
     * 分页查询集团集合
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/organizes/page")
    @CheckPermission(PermissionList.GROUP_LIST)
    @ApiOperation("分页查询集团集合")
    public BizResult<Page<OrganizeSimpleDTO>> listSimpleOrganizes(@RequestBody @Validated OrganizePageQueryRequest request) {
        OrganizeSimplePageParam param = OrganizeMapping.INSTANCE.toPageParam(request);
        Page<OrganizeSimple> data = organizeService.listSimpleOrganizes(param);
        Page<OrganizeSimpleDTO> response = OrganizeMapping.INSTANCE.toPageResponse(data);

        return new BizResult<>(response);
    }

    /**
     * 查询用户所有集团列表
     *
     * @return
     */
    @GetMapping("/organize/all")
    @CheckPermission
    @ApiOperation("查询用户所有集团列表")
    public BizResult<List<OrganizeBaseDTO>> listAllOrganizes() {
        List<OrganizeBase> list = organizeService.listAllOrganizes();
        List<OrganizeBaseDTO> dto = OrganizeMapping.INSTANCE.toDTO(list);
        return new BizResult<>(dto);
    }
}
