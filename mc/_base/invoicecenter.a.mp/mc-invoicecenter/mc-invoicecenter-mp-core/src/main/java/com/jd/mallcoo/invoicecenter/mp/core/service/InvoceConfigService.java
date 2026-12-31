package com.jd.mallcoo.invoicecenter.mp.core.service;
import java.math.BigDecimal;

import com.jd.mallcoo.invoicecenter.common.enums.DataTypeEnum;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.*;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.dto.RegisterCompanyDto;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.BasicDataConfigRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.GoodsConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.RealPropertyRentInfo;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.TaxCompany;

import com.google.common.collect.Lists;
import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.*;
import com.jd.mallcoo.invoicecenter.mp.contract.request.*;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.TrdMallCardClient;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.dto.SignTokenDto;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.request.AnyRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.request.CheckTokenRequest;
import com.jd.mallcoo.invoicecenter.mp.core.client.trdhttp.response.AnyResponse;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.RegionRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:07
 * @desc : 发票开票配置service
 */
@Service
public class InvoceConfigService extends BaseService {

    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;
    @Autowired
    private RegionRepository regionRepository;
    @Autowired
    private TrdMallCardClient trdMallCardClient;
    @Autowired
    private BasicDataConfigRepository basicDataConfigRepository;

    /**
     * 需要校验token渠道
     */
    private static List<Integer> needCheckTokenPlats = new ArrayList<Integer>() {
        {
            add(1);
            add(3);
            add(6);
            add(8);
        }
    };


    public BizResult<Pager<InvoiceConfigDto>> getInvoiceConfigPage(InvoiceConfigPageRequest request) {
        var criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId())
                .and(DBConst.IS_DEL).ne(true);
        var query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConst.ID));
        var result = invoiceConfigRepository.getPageData(query, request.getPageIndex(),
                request.getPageSize());
        var configDtoList = new ArrayList<InvoiceConfigDto>();
        for (var config : result.getT2()) {
            InvoiceConfigDto invoiceConfigDto = new InvoiceConfigDto();
            invoiceConfigDto.setBusinessType(config.getBusinessTypeName());
            invoiceConfigDto.setBusinessTypeCode(config.getBusinessType());
            invoiceConfigDto.setPlatform(config.getPlatformName());
            invoiceConfigDto.setPlatformCode(config.getPlatform());
            invoiceConfigDto.setBusinessNumber(config.getBusinessNumber());
            invoiceConfigDto.setSalesTaxName(config.getSalesTaxName());
            invoiceConfigDto.setSalesTaxNo(config.getSalesTaxNo());
            invoiceConfigDto.setSalesTaxPhone(config.getSalesTaxPhone());
            invoiceConfigDto.setCreateTime(config.getCreateTime());
            invoiceConfigDto.setUpdator(config.getUpdator());
            invoiceConfigDto.setUpdateTime(config.getUpdateTime());
            invoiceConfigDto.setId(config.getId());
            invoiceConfigDto.setStatus(config.getStatus());
            invoiceConfigDto.setShortName(config.getSalesTaxShorter());

            configDtoList.add(invoiceConfigDto);
        }
        return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), result.getT1(),
                configDtoList));
    }

    public BizResult changeInvoiceConfigStatus(ChangeStatusRequest<Long> request) {
        InvoiceConfig config = invoiceConfigRepository.getEntityByMallIdAndId(request.getMallId(), request.getId());
        if (config == null)
            return BizResultUtil.fail(0, "修改的信息已不存在");
        // 生成代理对象
        config = config.ProxyClass();
        defaultVal(config);
        if (request.getStatus() == -1) {
            config.setDel(true);
        } else {
            config.setStatus(request.getStatus());
        }
        invoiceConfigRepository.updateOne(config.getId(), config.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult<List<RegionDto>> regionList(RegionListRequest request) {
        Criteria criteria = new Criteria();
        if (request.getAreaLevel() != null) {
            criteria.and("AreaLevel").is(request.getAreaLevel());
        }
        if(request.getParentID()!=null)
            criteria.and("ParentID").is(request.getParentID());
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "Sort"));
        List<RegionDto> areaLevels = regionRepository.getList(query, RegionDto.class);
        return new BizResult<>(areaLevels);
    }

    public BizResult<InvoiceConfigEditDto> getInvoiceConfig(GetInvoiceConfigRequest request) {
        var criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId())
                .and(DBConst.IS_DEL).ne(true);
        if (request.getId() != null && request.getId() > 0)
            criteria = criteria.and(DBConst.ID).is(request.getId());
        if (request.getBusinessType() != null && request.getPlatform() != null)
            criteria = criteria.and("BusinessType").is(request.getBusinessType())
                    .and("Platform").is(request.getPlatform());
        if (StringUtils.isNotBlank(request.getBusinessNumber())) {
            criteria = criteria.and("BusinessNumber").is(request.getBusinessNumber());
        }
        var config = invoiceConfigRepository.get(new Query(criteria));
        if (config != null) {
            // 转换对象
            var cnf = ModelConverterUtil.toVo(config,
                    InvoiceConfigEditDto.class, (AdviceConvert<InvoiceConfig, InvoiceConfigEditDto>) (o, o2) -> {
                        o2.setBusinessTypeInt(o.getBusinessType());
                        o2.setPlatformInt(o.getPlatform());
                        o2.setMallid(o.getMallID());
                        if (o.isTimeLimited()) {
                            if (o.getTimeLimitedType() == 1) {
                                o2.setTimeLimitedValue(o.getTimeLimitedValue());
                                o2.setStimeLimitedValue(1);
                            } else {
                                o2.setStimeLimitedValue(o.getTimeLimitedValue());
                                o2.setTimeLimitedValue(1);
                            }
                        }
                    });
            if(cnf.getRealPropertyRentInfo() == null)
                cnf.setRealPropertyRentInfo(new RealPropertyRentInfoDto());
            if(cnf.getCompany()!=null&&cnf.getCompany().getInvoicingTypes() == null)
            {
                cnf.getCompany().setInvoicingTypes(new ArrayList<>());
            }
            return BizResultUtil.success(cnf);
        }
        throw new BizException("发票配置不存在");
    }

    /**
     * 保存开票配置信息
     *
     * @param request
     * @return
     */
    public BizResult<InvoiceConfigEditDto> saveCompany(SaveCompanyInvoiceRequest request) {

        /*var basicDataList  =basicDataConfigRepository.getList(Criteria.where(DBConst.IS_DEL).ne(true));

        var configList = invoiceConfigRepository.getList(Criteria.where(DBConst.IS_DEL).ne(true));

        for (InvoiceConfig config: configList) {
            try {
                int businessType = config.getBusinessType();
                int platform = config.getPlatform();
                BasicDataConfig bus = basicDataList.stream().filter(e ->e.getDataValue() == businessType && e.getDataType() == DataTypeEnum.InvoiceBusiness).findFirst().get();
                BasicDataConfig plat = basicDataList.stream().filter(e ->e.getDataValue() == platform && e.getDataType() == DataTypeEnum.PlateForm).findFirst().get();
                config = config.ProxyClass();
                config.setBusinessTypeName(bus.getDataName());
                config.setPlatformName(plat.getDataName());
                invoiceConfigRepository.updateOne(config.getId(), config.getChangeMap());
            }catch (Exception ex){}
        }*/

        // 1.判断该业务是否已存在
        var criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallid())
                .and(DBConst.IS_DEL).ne(true).and("BusinessType").is(request.getBusinessTypeInt());
        if (request.getId() != null && request.getId() > 0)
            criteria = criteria.and(DBConst.ID).ne(request.getId());
        if (StringUtils.isNotBlank(request.getBusinessNumber())) {
            criteria = criteria.and("BusinessNumber").is(request.getBusinessNumber());
        }
        var exist = invoiceConfigRepository.exist(new Query(criteria));
        var businessTypeConfig =  basicDataConfigRepository.get(new Query(Criteria.where("dataType").is(1)
                .and("dataValue").is(request.getBusinessTypeInt()).and(DBConst.IS_DEL).ne(true)));
        if (exist) {
            var msg = String.format("(%s)在本项目已有信息配置，请前往修改",
                    businessTypeConfig.getDataName());
            if (StringUtils.isNotBlank(request.getBusinessNumber())) {
                msg = String.format("(%s:%s)在本项目已有信息配置，请前往修改",
                        businessTypeConfig.getDataName(), request.getBusinessNumber());
            }
            return BizResultUtil.fail(msg);
        }
        //
        InvoiceConfig invoiceConfig = new InvoiceConfig();
        if (request.getId()!=null && request.getId() > 0) {
            invoiceConfig = invoiceConfigRepository.get(request.getId());
            invoiceConfig = invoiceConfig.ProxyClass();
        }

        invoiceConfig.setMallID(request.getMallid());
        invoiceConfig.setAccount(request.getAccount());
        invoiceConfig.setSecret(request.getSecret());
        invoiceConfig.setSaltValue(request.getSaltValue());
        invoiceConfig.setPlatformCode(request.getPlatformCode());
        // company
        if (request.getCompany() != null) {
            TaxCompany taxCompany = ModelConverterUtil.toVo(request.getCompany(), TaxCompany.class);
            invoiceConfig.setCompany(taxCompany);
        }
        // 不动产
        invoiceConfig.setRealPropertyRentInfo(new RealPropertyRentInfo());
        if(request.getRealPropertyRentInfo()!=null)
        {
            RealPropertyRentInfo rentInfo = ModelConverterUtil.toVo(request.getRealPropertyRentInfo(), RealPropertyRentInfo.class);
            invoiceConfig.setRealPropertyRentInfo(rentInfo);
        }

        invoiceConfig.setSalesTaxName(request.getSalesTaxName());
        invoiceConfig.setSalesTaxNo(request.getSalesTaxNo());
        invoiceConfig.setBusinessNumber(request.getBusinessNumber());
        invoiceConfig.setInvoiceDesc(request.getInvoiceDesc());
        invoiceConfig.setTaxVersion(request.getTaxVersion());
        invoiceConfig.setDel(false);
        invoiceConfig.setEmail(true);

        var platformConfig =  basicDataConfigRepository.get(new Query(Criteria.where("dataType").is(2)
                .and("dataValue").is(request.getPlatformInt()).and(DBConst.IS_DEL).ne(true)));
        invoiceConfig.setPlatform(request.getPlatformInt());
        invoiceConfig.setPlatformName(platformConfig.getDataName());
        invoiceConfig.setBusinessType(request.getBusinessTypeInt());
        invoiceConfig.setBusinessTypeName(businessTypeConfig.getDataName());
        invoiceConfig.setStatus(0);
        var checkResult = preCheck(invoiceConfig,platformConfig);
        if (checkResult.getBizCode() != 1) {
            return BizResultUtil.fail(checkResult.getMsg());
        }
        invoiceConfig.setStatus(1);
        defaultVal(invoiceConfig);
        if (request.getId() != null && request.getId() > 0) {
            invoiceConfigRepository.updateOne(request.getId(), invoiceConfig.getChangeMap());
        } else {
            invoiceConfigRepository.save(invoiceConfig);
        }
        invoiceConfig = invoiceConfigRepository.getPrimary(invoiceConfig.getId());
        var cnf = ModelConverterUtil.toVo(invoiceConfig,
                InvoiceConfigEditDto.class, (AdviceConvert<InvoiceConfig, InvoiceConfigEditDto>) (o, o2) -> {
                    o2.setBusinessTypeInt(o.getBusinessType());
                    o2.setPlatformInt(o.getPlatform());
                    o2.setMallid(o.getMallID());
                    if (o.isTimeLimited()) {
                        if (o.getTimeLimitedType() == 1) {
                            o2.setTimeLimitedValue(o.getTimeLimitedValue());
                            o2.setStimeLimitedValue(1);
                        } else {
                            o2.setStimeLimitedValue(o.getTimeLimitedValue());
                            o2.setTimeLimitedValue(1);
                        }
                    }
                });
        return BizResultUtil.success(cnf);
    }

    private BizResult preCheck(InvoiceConfig invoiceConfig, BasicDataConfig basicConfig) {
        if (needCheckTokenPlats.contains(invoiceConfig.getPlatform())) {
            // 校验token
            AnyRequest anyRequest = new AnyRequest();
            anyRequest.setMethod("GetToken");
            anyRequest.setMallID(basicConfig.getTrdMallID());
            // 参数
            CheckTokenRequest checkTokenRequest = new CheckTokenRequest();
            checkTokenRequest.setMid(invoiceConfig.getMallID());
            checkTokenRequest.setAppId(invoiceConfig.getAccount());
            checkTokenRequest.setAppSecret(invoiceConfig.getSecret());
            anyRequest.setArgs(Lists.newArrayList(JsonUtil.obj2String(checkTokenRequest)));
            AnyResponse anyResponse = trdMallCardClient.AnyMallCard(anyRequest);
            if (anyResponse.getCode() != 1) {
                invoiceConfig.setValidate(false);
                return BizResultUtil.fail(anyResponse.getMessage());
            }
            if (invoiceConfig.getPlatform() == 1
                    || invoiceConfig.getPlatform() == 8) {
                var data = anyResponse.getFormatData(SignTokenDto.class);
                invoiceConfig.setSalesTaxName(data.getNsrmc());
                invoiceConfig.setSalesTaxNo(data.getNsrsbh());
            }

        }
        else if(invoiceConfig.getPlatform() == 2)
        {
            if(invoiceConfig.getCompany()==null
                    ||StringUtils.isBlank(invoiceConfig.getSalesTaxName())
                    ||StringUtils.isBlank(invoiceConfig.getSalesTaxNo()))
            {
                return BizResultUtil.fail("纳税人或纳税人识别号不能为空");
            }
            // 入参
            var company = invoiceConfig.getCompany();
            RegisterCompanyDto registerCompanyDto = new RegisterCompanyDto();
            registerCompanyDto.setSalesTaxNo(invoiceConfig.getSalesTaxNo());
            registerCompanyDto.setSalesTaxName(invoiceConfig.getSalesTaxName());
            registerCompanyDto.setLegalName(company.getLegalName());
            registerCompanyDto.setLinkMan(company.getLinkMan());
            registerCompanyDto.setLinkEmail(company.getLinkEmail());
            registerCompanyDto.setLinkMobile(company.getLinkMobile());
            registerCompanyDto.setRegionCode(company.getRegionCode());
            registerCompanyDto.setCityName(company.getCityName());
            registerCompanyDto.setAddress(company.getAddress());
            registerCompanyDto.setPhotoBase64(company.getPhotoBase64());

            // 校验token
            AnyRequest anyRequest = new AnyRequest();
            anyRequest.setMethod("RegisterCompany");

            anyRequest.setMallID(basicConfig.getTrdMallID());
            // 参数
            anyRequest.setArgs(Lists.newArrayList(JsonUtil.obj2String(registerCompanyDto)));
            AnyResponse anyResponse = trdMallCardClient.AnyMallCard(anyRequest);
            if (anyResponse.getCode() != 1) {
                invoiceConfig.setValidate(false);
                return BizResultUtil.fail(anyResponse.getMessage());
            }
        }
        invoiceConfig.setValidate(true);
        invoiceConfig.setStatus(1);
        return BizResultUtil.success();
    }

    /**
     * 保存开票配置信息
     *
     * @param request
     * @return
     */
    public BizResult saveInvoiceConfig(SaveInvoiceConfigRequest request) {
        InvoiceConfig invoiceConfig = invoiceConfigRepository.getEntityByMallIdAndId(request.getMallId(), request.getId());
        if (invoiceConfig == null)
            return BizResultUtil.fail("发票配置信息有误");
        invoiceConfig = invoiceConfig.ProxyClass();
        invoiceConfig.setSalesTaxShorter(request.getSalesTaxShorter());
        invoiceConfig.setSalesTaxPhone(request.getSalesTaxPhone());
        invoiceConfig.setMaxInvoiceAmount(request.getMaxInvoiceAmount());
        invoiceConfig.setTimeLimited(request.isTimeLimited());
        invoiceConfig.setTimeLimitedType(request.getTimeLimitedType());
        invoiceConfig.setTimeLimitedValue(request.getTimeLimitedValue());
        if (request.isTimeLimited() && request.getTimeLimitedType() == 2) {
            invoiceConfig.setTimeLimitedValue(request.getStimeLimitedValue());
        }

        invoiceConfig.setOpenRemark(request.isOpenRemark());
        invoiceConfig.setRemark("");
        if(request.isOpenRemark()){
            invoiceConfig.setRemark(request.getRemark());
        }

        invoiceConfig.setEmail(request.isEmail());
        invoiceConfig.setSMS(request.isSms());
        invoiceConfig.setWeChat(request.isWeChat());
        invoiceConfig.setAlipay(request.isAlipay());
        invoiceConfig.setWxInvoiceConfig(null);
        defaultVal(invoiceConfig);
        invoiceConfigRepository.updateOne(request.getId(), invoiceConfig.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult RefreshConfigField(RefreshFieldRequest request) {
        var basicDataList = basicDataConfigRepository.getList(new Query(Criteria.where(DBConst.IS_DEL).ne(true)));
        for (BasicDataConfig dataconfig: basicDataList) {
            if(dataconfig.getDataType() == DataTypeEnum.PlateForm)//plateform
            {
                Update update = new Update();
                update.set("PlatformName", dataconfig.getDataName());
                Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                        .and("PlatformName").isNull().and("Platform").is(dataconfig.getDataValue());
                invoiceConfigRepository.updateMany(new Query(criteria),  update);
            }
            else{
                Update update = new Update();
                update.set("BusinessTypeName", dataconfig.getDataName());
                Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                        .and("BusinessTypeName").isNull().and("BusinessType").is(dataconfig.getDataValue());
                invoiceConfigRepository.updateMany(new Query(criteria), update);
            }
        }
        return BizResultUtil.success();
    }

    public BizResult saveGoodsConfig(SaveGoodsConfigRequest request) {
        InvoiceConfig invoiceConfig = invoiceConfigRepository.getEntityByMallIdAndId(request.getMallId(), request.getConfigId());
        if (invoiceConfig == null)
            return BizResultUtil.fail("发票配置信息有误");
        invoiceConfig = invoiceConfig.ProxyClass();
        GoodsConfig goodsConfig = ModelConverterUtil.toVo(request, GoodsConfig.class);
        invoiceConfig.setGoodsConfig(goodsConfig);
        defaultVal(invoiceConfig);
        invoiceConfigRepository.updateOne(invoiceConfig.getId(), invoiceConfig.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult<GoodsConfigDto> getGoodsConfig(BaseIdRequest<Long> request) {
        InvoiceConfig invoiceConfig = invoiceConfigRepository.getEntityByMallIdAndId(request.getMallId(), request.getId());
        if (invoiceConfig == null)
            return BizResultUtil.fail("发票配置信息有误");
        if(invoiceConfig.getGoodsConfig() == null)
        {
            invoiceConfig.setGoodsConfig(new GoodsConfig());
        }
        GoodsConfigDto goodsConfig = ModelConverterUtil.toVo(invoiceConfig.getGoodsConfig(), GoodsConfigDto.class);
        goodsConfig.setMallId(invoiceConfig.getMallID());
        goodsConfig.setConfigId(invoiceConfig.getId());
        return BizResultUtil.success(goodsConfig);
    }
}
