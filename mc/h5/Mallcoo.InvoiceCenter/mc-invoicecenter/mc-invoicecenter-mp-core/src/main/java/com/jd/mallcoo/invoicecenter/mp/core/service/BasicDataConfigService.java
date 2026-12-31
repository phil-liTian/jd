package com.jd.mallcoo.invoicecenter.mp.core.service;
import com.google.common.collect.Lists;
import com.jd.mallcoo.invoicecenter.mp.contract.response.BasicDataConfigSimpleDto;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.MallClient;
import com.jd.mallcoo.invoicecenter.mp.core.client.mall.dto.GetMallListRequest;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.MallItem;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.enums.DataTypeEnum;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.*;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.*;
import com.jd.mallcoo.invoicecenter.mp.contract.response.BasicDataConfigDto;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.BasicDataConfigRepository;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:07
 * @desc : 基础数据配置service
 */
@Service
public class BasicDataConfigService extends BaseService {

    @Autowired
    private BasicDataConfigRepository basicDataConfigRepository;
    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;
    @Autowired
    private MallClient mallClient;

    public BizResult<Pager<BasicDataConfigDto>> getBasicDataConfigPage(BasicDataConfigPageRequest request) {
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true);
        if (request.getDataType() != null) {
            criteria.and("DataType").is(request.getDataType());
        }
        var query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "DataValue"));
        var result = basicDataConfigRepository.getPageData(query, request.getPageIndex(),
                request.getPageSize());
        var configDtoList = new ArrayList<BasicDataConfigDto>();
        for (var config : result.getT2()) {
            BasicDataConfigDto invoiceConfigDto = new BasicDataConfigDto();
            invoiceConfigDto.setId(config.getId());
            invoiceConfigDto.setDataType(config.getDataType().getCode());
            invoiceConfigDto.setDataTypeName(config.getDataTypeName());
            invoiceConfigDto.setDataValue(config.getDataValue());
            invoiceConfigDto.setDataName(config.getDataName());
            invoiceConfigDto.setSupportAllMall(config.isSupportAllMall());
            if(!config.isSupportAllMall() && config.getSupportMalls()!=null){
                var mallNames = config.getSupportMalls().stream().map(e->"["+e.getMallID()+"]"+e.getMallName())
                        .collect(Collectors.joining(","));
                invoiceConfigDto.setSupportMalls(mallNames);
            }
            invoiceConfigDto.setCreateTime(config.getCreateTime());
            invoiceConfigDto.setUpdator(config.getUpdator());
            invoiceConfigDto.setUpdateTime(config.getUpdateTime());
            invoiceConfigDto.setTrdMallID(config.getTrdMallID());
            configDtoList.add(invoiceConfigDto);
        }
        return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), result.getT1(),
                configDtoList));
    }

    public BizResult delBasicConfig(ChangeStatusRequest<Long> request) {
        var config = basicDataConfigRepository.
                get(request.getId());
        if (config == null)
            return BizResultUtil.fail(0, "修改的信息已不存在");
        // 已使用的数据不能删除
        var cri = Criteria.where(DBConst.IS_DEL).ne(true);
        if(config.getDataType() == DataTypeEnum.InvoiceBusiness){
            cri = cri.and("BusinessType").is(config.getDataValue());
        }
        else if(config.getDataType() == DataTypeEnum.PlateForm)
        {
            cri = cri.and("Platform").is(config.getDataValue());
        }
        if(invoiceConfigRepository.exist(new Query(cri))){
            return BizResultUtil.fail(0, "数据已被使用,不能删除");
        }

        // 生成代理对象
        config = config.ProxyClass();
        defaultVal(config);
        config.setDel(true);
            basicDataConfigRepository.updateOne(config.getId(), config.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult<BasicDataConfigDto> getBasicDataConfig(BaseIdRequest<Long> request) {
        var criteria = Criteria.where(DBConst.ID).is(request.getId())
                .and(DBConst.IS_DEL).ne(true);
        var config = basicDataConfigRepository.get(new Query(criteria));
        if (config != null) {
            // 转换对象
           var retDto = new BasicDataConfigDto();
           retDto.setId(config.getId());
           retDto.setDataTypeName(config.getDataTypeName());
           retDto.setDataValue(config.getDataValue());
           retDto.setDataName(config.getDataName());
           retDto.setSupportAllMall(config.isSupportAllMall());
           retDto.setSupportMalls("");
            retDto.setTrdMallID(config.getTrdMallID());
            if(!config.isSupportAllMall() && config.getSupportMalls()!=null){
                var mallIds = config.getSupportMalls().stream().map(e->e.getMallID())
                        .collect(Collectors.toList());
                retDto.setMallIds(mallIds);
            }
           retDto.setDataType(config.getDataType().getCode());

            return BizResultUtil.success(retDto);
        }
        throw new BizException("基础数据配置不存在");
    }

    /**
     * 保存开票配置信息
     *
     * @param request
     * @return
     */
    public BizResult saveBasicDataConfig(SaveBasicDataConfigRequest request) {
        // 1.判断该业务是否已存在
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true)
                .and("dataType").is(request.getDataType())
                .and("dataValue").is(request.getDataValue());
        if (request.getId() != null && request.getId() > 0)
            criteria = criteria.and(DBConst.ID).ne(request.getId());

        var exist = basicDataConfigRepository.exist(new Query(criteria));
        if(exist)
        {
            return BizResultUtil.fail("该配置已存在,请检查配置类型、配置值");
        }
        //
        BasicDataConfig dataConfig = new BasicDataConfig();

        if (request.getId()!=null && request.getId() > 0) {
            dataConfig = basicDataConfigRepository.get(request.getId());
            dataConfig = dataConfig.ProxyClass();
        }

        var dateType= EnumUtil.getEnum(request.getDataType(), DataTypeEnum.class);
        dataConfig.setDataType(dateType);
        dataConfig.setDataTypeName(dateType.getDesc());
        dataConfig.setDataValue(request.getDataValue());
        dataConfig.setDataName(request.getDataName());
        dataConfig.setSupportAllMall(request.isSupportAllMall());
        dataConfig.setSupportMalls(Lists.newArrayList());
        if(!request.isSupportAllMall()){
            var malls = mallClient.GetMallList(new GetMallListRequest(request.getMallIds(),1,request.getMallIds().size()));
            if(malls.getCode() == 1){
                var mallItems =malls.getData().stream().map(e->new MallItem(e.MallID,e.MallName)).collect(Collectors.toList());
                dataConfig.setSupportMalls(mallItems);
            }
        }

        dataConfig.setDel(false);
        dataConfig.setStatus(1);
        dataConfig.setTrdMallID(request.getTrdMallID());
        defaultVal(dataConfig);
        if (request.getId() != null && request.getId() > 0) {
            basicDataConfigRepository.updateOne(request.getId(), dataConfig.getChangeMap());
        } else {
            basicDataConfigRepository.save(dataConfig);
        }
        return BizResultUtil.success();
    }

    public BizResult<List<BasicDataConfigSimpleDto>> getBasicDataConfigList(BasicDataConfigListRequest request) {
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true);
        if (request.getDataType() != null) {
            criteria.and("DataType").is(request.getDataType());
        }
        if(request.getMallId()!=null){
            criteria.orOperator(Criteria.where("supportAllMall").is(true),
                    Criteria.where("supportAllMall").is(false)
                            .and("supportMalls").elemMatch(Criteria.where("mallID").is(request.getMallId())));
        }
        var query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "DataValue"));
        List<BasicDataConfig> list = basicDataConfigRepository.getList(query);
        List<BasicDataConfigSimpleDto> rels = list.stream().map(e -> new BasicDataConfigSimpleDto() {
            {
                setDataName(e.getDataName());
                setDataType(e.getDataType().getCode());
                setDataValue(e.getDataValue());
                setTrdMallID(e.getTrdMallID());
                setDataTypeName(e.getDataTypeName());
            }
        }).collect(Collectors.toList());
        return BizResultUtil.success(rels);
    }
}
