package com.jd.mallcoo.invoicecenter.mp.core.service;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.enums.FieldTypeEnum;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.BizResultUtil;
import com.jd.mallcoo.invoicecenter.common.utils.EnumUtil;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.ChangeStatusRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SaveBasicFieldConfigRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.BasicFieldConfigDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.KeyItemModel;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.BasicFieldConfigRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.KeyItem;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicFieldConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 11:08
 * @desc : 发票基础字段配置
 */
@Service
public class BasicFieldConfigService extends BaseService {
    @Autowired
    private BasicFieldConfigRepository basicFieldConfigRepository;

    public BizResult<Pager<BasicFieldConfigDto>> getBasicFieldConfigPage(BasePageRequest request) {
        var query = new Query(Criteria.where(DBConst.IS_DEL).ne(true));
        query.with(Sort.by(Sort.Direction.ASC,DBConst.ID));
        var result = basicFieldConfigRepository.getPageData(query, request.getPageIndex(),
                request.getPageSize());
        var fieldDtoList = new ArrayList<BasicFieldConfigDto>();
        for (var field : result.getT2()) {
            BasicFieldConfigDto fieldDto = new BasicFieldConfigDto();
            fieldDto.setId(field.getId());
            fieldDto.setFieldType(field.getFieldType().getCode());
            fieldDto.setFieldTypeName(field.getFieldType().getDesc());
            fieldDto.setFieldName(field.getFieldName());
            fieldDto.setFieldCode(field.getFieldCode());
            fieldDto.setPlaceHolder(field.getPlaceHolder());
            fieldDto.setDefVal(field.getDefVal());
            if(field.getFieldType() == FieldTypeEnum.Select &&  field.getDefOpts()!=null)
            {
                var defOpts = field.getDefOpts().stream().map(e->new KeyItemModel().init(e.getName(),e.getValue()))
                        .collect(Collectors.toList());
                fieldDto.setDefOpts(defOpts);
            }
            fieldDto.setSupportMutiSelect(field.getSupportMutiSelect());
            fieldDto.setUpdator(field.getUpdator());
            fieldDto.setUpdateTime(field.getUpdateTime());
            fieldDto.setCreateTime(field.getCreateTime());
            fieldDtoList.add(fieldDto);
        }
        return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), result.getT1(),
                fieldDtoList));
    }

    public BizResult delBasicConfig(ChangeStatusRequest<Long> request) {
        var config = basicFieldConfigRepository.
                get(request.getId());
        if (config == null)
            return BizResultUtil.fail(0, "修改的信息已不存在");
        // 已使用的数据不能删除
        var cri = Criteria.where(DBConst.IS_DEL).ne(true);
        // 生成代理对象
        config = config.ProxyClass();
        defaultVal(config);
        config.setDel(true);
        basicFieldConfigRepository.updateOne(config.getId(), config.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult<BasicFieldConfigDto> getBasicFieldConfig(BaseIdRequest<Long> request) {
        var criteria = Criteria.where(DBConst.ID).is(request.getId())
                .and(DBConst.IS_DEL).ne(true);
        var field = basicFieldConfigRepository.get(new Query(criteria));
        if (field != null) {
            // 转换对象
            var fieldDto = new BasicFieldConfigDto();
            fieldDto.setId(field.getId());
            fieldDto.setFieldType(field.getFieldType().getCode());
            fieldDto.setFieldName(field.getFieldName());
            fieldDto.setFieldCode(field.getFieldCode());
            fieldDto.setPlaceHolder(field.getPlaceHolder());
            fieldDto.setDefVal(field.getDefVal());
            fieldDto.setDefOpts(new ArrayList<>());
            if(field.getFieldType() == FieldTypeEnum.Select && field.getDefOpts()!=null)
            {
                var defOpts = field.getDefOpts().stream().map(e->new KeyItemModel().init(e.getName(),e.getValue()))
                        .collect(Collectors.toList());
                fieldDto.setDefOpts(defOpts);
            }
            fieldDto.setSupportMutiSelect(Optional.ofNullable(field.getSupportMutiSelect()).orElse(false));
            return BizResultUtil.success(fieldDto);
        }
        throw new BizException("配置不存在");
    }

    /**
     * 保存配置信息
     *
     * @param request
     * @return
     */
    public BizResult saveBasicFieldConfig(SaveBasicFieldConfigRequest request) {
        // 1.判断该业务是否已存在
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true)
                .and("fieldCode").is(request.getFieldCode());
        if (request.getId() != null && request.getId() > 0)
            criteria = criteria.and(DBConst.ID).ne(request.getId());

        var exist = basicFieldConfigRepository.exist(new Query(criteria));
        if(exist)
        {
            return BizResultUtil.fail("该配置'"+request.getFieldCode()+"'已存在,请检查");
        }
        //
        BasicFieldConfig fieldConfig = new BasicFieldConfig();

        if (request.getId()!=null && request.getId() > 0) {
            fieldConfig = basicFieldConfigRepository.get(request.getId());
            fieldConfig = fieldConfig.ProxyClass();
        }

        var fieldType= EnumUtil.getEnum(request.getFieldType(), FieldTypeEnum.class);
        fieldConfig.setFieldType(fieldType);
        fieldConfig.setFieldName(request.getFieldName());
        fieldConfig.setFieldCode(request.getFieldCode());
        fieldConfig.setPlaceHolder(request.getPlaceHolder());
        fieldConfig.setDefVal(request.getDefVal());
        fieldConfig.setDefOpts(new ArrayList<>());
        if(request.getFieldType() == FieldTypeEnum.Select.getCode() &&  request.getDefOpts()!=null)
        {
            var defOpts = request.getDefOpts().stream().map(e->new KeyItem().init(e.getName(),e.getValue()))
                    .collect(Collectors.toList());
            fieldConfig.setDefOpts(defOpts);
        }
        fieldConfig.setSupportMutiSelect(false);
        if(request.getFieldType() == FieldTypeEnum.Select.getCode() ){
            fieldConfig.setSupportMutiSelect(request.getSupportMutiSelect());
        }
        fieldConfig.setDel(false);
        fieldConfig.setStatus(1);
        defaultVal(fieldConfig);
        if (request.getId() != null && request.getId() > 0) {
            basicFieldConfigRepository.updateOne(request.getId(), fieldConfig.getChangeMap());
        } else {
            basicFieldConfigRepository.save(fieldConfig);
        }
        return BizResultUtil.success();
    }
}
