package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectShopDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectShopSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ShopDTO;
import com.jd.mallcoo.crm.mp.objmapping.ShopMapping;
import com.jd.mallcoo.crm.mp.service.ShopService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.mp.web.interceptor.FileType;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.util.List;

/**
 * 商户管理
 *
 * @author gelian
 * @date 2020/9/18 20:22
 */
@RestController
@Api(tags = "商户管理")
@CheckMaint("XTCRM3.0")
public class ShopController {

    @Autowired
    private ShopService shopService;

    /**
     * 根据项目获取所有可用商户基础信息列表
     *
     * @param request
     * @return
     */
    @PostMapping("/shop/getbaselist")
    @CheckPermission
    @ApiOperation("根据项目获取所有可用商户基础信息列表")
    public BizResult<List<ShopSimple>> getList(@RequestBody @Validated GetShopListRequest request) {
        return shopService.getList(request);
    }

    /**
     * 查询集团下的可用商户基础信息列表
     *
     * @param request
     * @return
     */
    @PostMapping("/shop/getbaselist/group")
    @CheckPermission
    @ApiOperation("查询集团下的可用商户基础信息列表")
    public BizResult<List<ProjectShopSimpleDTO>> getGroupShopList(@RequestBody @Validated GetGroupShopListRequest request) {
        return shopService.getGroupShopList(request);
    }

    /**
     * 分页查询商户列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/shop/page")
    @CheckPermission(PermissionList.SHOP_LIST)
    @ApiOperation("分页查询商户列表")
    public BizResult<Page<ShopDTO>> getPage(@RequestBody @Validated ShopPageQueryRequest request) {
        Page<Shop> data = shopService.getPage(request);
        Page<ShopDTO> dto = ShopMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 更新状态
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/shop/updatebizstatus")
    @CheckPermission(PermissionList.SHOP_EDIT)
    @ApiOperation("更新状态")
    public BizResult<Boolean> updateBizStatus(@RequestBody @Validated ShopBizStatusUpdateRequest request) {
        boolean success = shopService.updateBizStatus(request.getId(), request.getBizStatus());
        return new BizResult<>(success);
    }

    /**
     * 更新状态
     *
     * @param id 商户id
     * @return
     */
    @PostMapping("/shop/delete")
    @CheckPermission(PermissionList.SHOP_DELETE)
    @ApiOperation("更新状态")
    @ApiImplicitParam(dataType = "query", name = "id", value = "商户id", required = true)
    public BizResult<Boolean> delete(@RequestParam Long id) {
        boolean success = shopService.updateBizStatus(id, BizStatusEnum.DELETED.getCode());
        return new BizResult<>(success);
    }

    /**
     * 新增或更新商户
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/shop/insertorupdate")
    @CheckPermission(PermissionList.SHOP_EDIT)
    @ApiOperation("新增或更新商户")
    public BizResult<Boolean> insertOrUpdate(@RequestBody @Validated ShopInsertOrUpdateRequest request) {
        boolean success = shopService.insertOrUpdate(request);
        return new BizResult(success);
    }

    /**
     * 查询商户
     *
     * @param id 商户id
     * @return
     */
    @GetMapping("/shop/getbyid")
    @CheckPermission(PermissionList.SHOP_LIST)
    @ApiOperation("查询商户")
    @ApiImplicitParam(dataType = "query", name = "id", value = "商户id", required = true)
    public BizResult<ShopDTO> getShop(@RequestParam Long id) {
        Shop shop = shopService.getShopById(id);
        ShopDTO dto = ShopMapping.INSTANCE.toDTO(shop);
        return new BizResult<>(dto);
    }

    /**
     * 通过快速查询号查询商户列表
     *
     * @param groupId             集团id
     * @param projectId           项目id
     * @param shopNameOrSearchNum 快速查询号
     * @return
     */
    @GetMapping("/shop/byshpnameorsearchnum")
    @CheckPermission
    @ApiOperation("通过商户名或快速查询号查询商户列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true),
            @ApiImplicitParam(dataType = "query", name = "shopNameOrSearchNum", value = "商户名或快速查询号", required = true)
    })
    public BizResult<List<ShopDTO>> getShopBySearchNum(@RequestParam Long groupId, @RequestParam Long projectId, @RequestParam String shopNameOrSearchNum) {
        List<Shop> shops = shopService.getShopByShopNameOrSearchNum(groupId, projectId, shopNameOrSearchNum);
        List<ShopDTO> dto = ShopMapping.INSTANCE.toListDTO(shops);
        return new BizResult<>(dto);
    }

    @PostMapping("/shop/upload")
    @CheckPermission(PermissionList.SHOP_IMPORT)
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入商户")
    public BizResult uploadShop(MultipartFile file, @RequestHeader Long groupId, @RequestHeader Long projectId) throws IOException {
        if (file == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请上传文件");
        }

        InputStream inputStream = file.getInputStream();
        shopService.uploadShops(groupId, projectId, inputStream);
        return new BizResult();
    }

    /**
     * 导出商户列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/shop/export")
    @CheckPermission(PermissionList.SHOP_EXPORT)
    @ApiOperation("导出商户列表")
    public BizResult ExportShopList(@RequestBody @Validated ShopPageQueryRequest request) {
        var success = shopService.ExportShopList(request);
        return new BizResult(success);
    }

    @PostMapping("/shop/sync")
    @CheckPermission(PermissionList.SHOP_SYNC)
    @ApiOperation("同步商户至用户中心")
    public BizResult sync2UserCenter(@RequestBody @Validated SyncShopRequest request) {
        return shopService.sync(request);
    }

    @GetMapping("/shop/memberpool/list")
    @CheckPermission
    @ApiOperation("查询会员池下的项目及商户")
    public BizResult<List<ProjectShopDTO>> getMemberPoolShops(@RequestParam("memberPoolId") Long memberPoolId) {
        return shopService.getMemberPoolShops(memberPoolId);
    }

    @GetMapping("/shop/bonuspool/list")
    @CheckPermission
    @ApiOperation("查询积分池下的项目及商户")
    public BizResult<List<ProjectShopDTO>> getBonusPoolShops(@RequestParam("bonusPoolId") Long bonusPoolId) {
        return shopService.getBonusPoolShops(bonusPoolId);
    }
}
