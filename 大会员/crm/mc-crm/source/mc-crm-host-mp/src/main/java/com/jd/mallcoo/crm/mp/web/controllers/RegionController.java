package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.response.dto.RegionSimpleDTO;
import com.jd.mallcoo.crm.mp.domain.RegionSimple;
import com.jd.mallcoo.crm.mp.objmapping.RegionMapping;
import com.jd.mallcoo.crm.mp.service.RegionService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 行政区域
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@RestController
@Api(tags = "行政区域")
@CheckMaint("XTCRM3.0")
public class RegionController {

    @Resource
    private RegionService regionService;

    /**
     * 查询指定层级的行政区域
     *
     * @param depth 行政层级，1-省,2-市,3-区
     * @return
     */
    @GetMapping("regions/bydepth")
    @CheckPermission
    @ApiOperation("查询指定层级的行政区域")
    @ApiImplicitParam(dataType = "query", name = "depth", value = "行政层级，1-省,2-市,3-区", required = true)
    public BizResult<List<RegionSimpleDTO>> getRegionsByDepth(@RequestParam Integer depth) {
        List<RegionSimple> regions = regionService.getRegionsByDepth(depth);
        List<RegionSimpleDTO> dto = RegionMapping.INSTANCE.toDTO(regions);

        return new BizResult<>(dto);
    }

    /**
     * 通过父节点id查询子节点行政区域
     *
     * @param parentId 父节点id
     * @return
     */
    @GetMapping("regions/byparentid")
    @CheckPermission
    @ApiOperation("通过父节点id查询子节点行政区域")
    @ApiImplicitParam(dataType = "query", name = "parentId", value = "父节点id，传0可查询所有省", required = true)
    public BizResult<List<RegionSimpleDTO>> getRegionsByParentId(@RequestParam @NotNull Long parentId) {
        List<RegionSimple> regions = regionService.getRegionsByParentId(parentId);
        List<RegionSimpleDTO> dto = RegionMapping.INSTANCE.toDTO(regions);

        return new BizResult<>(dto);
    }

    /**
     * 查询所有行政区域
     *
     * @return
     */
    @GetMapping("regions")
    @CheckPermission
    @ApiOperation("查询所有行政区域")
    public BizResult<List<RegionSimpleDTO>> getAll() {
        List<RegionSimple> regions = regionService.getAll();
        List<RegionSimpleDTO> dto = RegionMapping.INSTANCE.toDTO(regions);

        return new BizResult<>(dto);
    }
}
