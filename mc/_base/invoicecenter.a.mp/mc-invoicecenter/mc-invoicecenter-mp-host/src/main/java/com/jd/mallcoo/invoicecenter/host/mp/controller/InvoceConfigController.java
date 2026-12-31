package com.jd.mallcoo.invoicecenter.host.mp.controller;

import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;
import com.jd.mallcoo.invoicecenter.host.mp.Permission;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.*;
import com.jd.mallcoo.invoicecenter.mp.contract.response.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.pms.contract.filter.NotCheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.mp.core.service.InvoceConfigService;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;
import java.util.function.ToIntFunction;

/**
 * @author : penghaiqing3
 * @date : 2023/8/14 14:20
 * @desc : 开票配置管理
 */
@RestController
@Api(tags = "发票配置")
@RequestMapping("InvoiceConfig")
@CheckMaint("YYSCinvoicecenter")
public class InvoceConfigController {

    @Autowired
    private InvoceConfigService invoceConfigService;

    //region 查询发票配置
    /**
     * 分页获取发票配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getInvoiceConfigPage")
    @ApiOperation("分页获取发票配置")
    @CheckPermission(Permission.InvoiceConfig)
    public BizResult<Pager<InvoiceConfigDto>> getInvoiceConfigPage(@RequestBody InvoiceConfigPageRequest request) {
        return invoceConfigService.getInvoiceConfigPage(request);
    }

    /**
     * 更改开票配置状态
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/changeInvoiceConfigStatus")
    @ApiOperation("更改开票配置状态")
    public BizResult changeInvoiceConfigStatus(@RequestBody ChangeStatusRequest<Long> request) {
        return invoceConfigService.changeInvoiceConfigStatus(request);
    }

    /**
     * 省市区数据查询
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/regionList")
    @NotCheckMaint()
    public BizResult<List<RegionDto>> regionList(@RequestBody RegionListRequest request) {
        return invoceConfigService.regionList(request);
    }


    /**
     * 查询项目配置的发票信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getInvoiceConfig")
    @ApiOperation("查询项目配置的发票信息")
    public BizResult<InvoiceConfigEditDto> getInvoiceConfig(@RequestBody GetInvoiceConfigRequest request) {
        return invoceConfigService.getInvoiceConfig(request);
    }
    //endregion

    //region 保存开票配置
    /**
     * 保存发票渠道开票配置信息
     * @param request
     * @return
     */
    @PostMapping(value = "/saveCompany")
    @ApiOperation("保存发票渠道开票配置信息")
    @CheckPermission(Permission.InvoiceConfig)
    public BizResult<InvoiceConfigEditDto> saveCompany(@RequestBody SaveCompanyInvoiceRequest request) {
        return invoceConfigService.saveCompany(request);
    }


    /**
     * 保存开票配置信息
     * @param request
     * @return
     */
    @PostMapping(value = "/saveInvoiceConfig")
    @ApiOperation("保存开票配置信息")
    @CheckPermission(Permission.InvoiceConfig)
    public BizResult saveInvoiceConfig(@RequestBody SaveInvoiceConfigRequest request) {
        return invoceConfigService.saveInvoiceConfig(request);
    }
    //endregion

    //region 其他接口
    @PostMapping(value = "/enumList")
    @NotCheckMaint()
    public BizResult<List<EnumModel>> enumList(@RequestBody EnumListRequest request){
        Class<?> aClass = null;
        List<EnumModel> enumModels = new ArrayList<>();
        try {
            aClass = Class.forName("com.jd.mallcoo.invoicecenter.common.enums."+request.getEnumName());
        } catch (ClassNotFoundException e) {
            return new BizResult<>(enumModels);
        }

        if (CommonEnum.class.isAssignableFrom(aClass)) {
            var enumConstants = (CommonEnum[]) aClass.getEnumConstants();

            Arrays.stream(enumConstants).sorted(Comparator.comparingInt(value -> Math.abs(value.getCode())))
                    .forEach(e -> {
                        enumModels.add(new EnumModel(e.getCode(), e.getDesc()));
                    });
        }
        return new BizResult<>(enumModels);
    }

    /**
     * 刷新字段
     * @return
     */
    @PostMapping("RefreshConfigField")
    @NotCheckMaint()
    public BizResult RefreshConfigField(@RequestBody RefreshFieldRequest request){
        return invoceConfigService.RefreshConfigField(request);
    }
    //endregion

    //region 开票商品信息
    @PostMapping(value = "/saveGoodsConfig")
    @ApiOperation("保存开票商品")
    @CheckPermission(Permission.GoodsConfigManager)
    public BizResult saveGoodsConfig(@RequestBody SaveGoodsConfigRequest request) {
        return invoceConfigService.saveGoodsConfig(request);
    }

    @PostMapping(value = "/getGoodsConfig")
    @ApiOperation("查询开票商品")
    public BizResult<GoodsConfigDto> getGoodsConfig(@RequestBody BaseIdRequest<Long> request) {
        return invoceConfigService.getGoodsConfig(request);
    }
    //endregion

}
