package com.jd.mallcoo.invoicecenter.mp.core.service;

import com.google.common.collect.Lists;

import java.io.File;
import java.time.LocalDateTime;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.enums.FieldTypeEnum;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.BizResultUtil;
import com.jd.mallcoo.invoicecenter.common.utils.EnumUtil;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdPageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.ChangeStatusRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SaveBasicFieldConfigRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SaveMallInvoiceFieldSetRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.SyncProductFieldSetRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.BasicFieldConfigDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.KeyItemModel;
import com.jd.mallcoo.invoicecenter.mp.contract.response.MallInvoiceFieldSetDto;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.BasicFieldConfigRepository;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.MallInvoiceFieldSetRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.MallInvoiceFieldSet;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.KeyItem;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicFieldConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Service;
import org.springframework.web.client.RestClientException;
import org.springframework.web.client.RestTemplate;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 16:02
 * @desc : 文件描述
 */
@Service
public class MallInvoiceFieldSetService extends BaseService {
    @Autowired
    private BasicFieldConfigRepository basicFieldConfigRepository;
    @Autowired
    private MallInvoiceFieldSetRepository mallInvoiceFieldSetRepository;
    @Autowired
    private MallInvoiceFieldSetService mallInvoiceFieldSetService;


    public BizResult<Pager<MallInvoiceFieldSetDto>> getMallInvoiceFieldSetList(BaseMallIdPageRequest request) {
        var query = new Query(Criteria.where(DBConst.IS_DEL).ne(true)
                .and(DBConst.MAll_ID).is(request.getMallId()));
        query.with(Sort.by(Sort.Direction.ASC, "sort"));
        var result = mallInvoiceFieldSetRepository.getPageData(query, request.getPageIndex(),
                request.getPageSize());
        var fieldDtoList = new ArrayList<MallInvoiceFieldSetDto>();
        for (var field : result.getT2()) {
            MallInvoiceFieldSetDto fieldDto = new MallInvoiceFieldSetDto();
            fieldDto.setId(field.getId());
            fieldDto.setFieldType(field.getFieldType().getCode());
            fieldDto.setFieldTypeName(field.getFieldType().getDesc());
            fieldDto.setFieldName(field.getFieldName());
            fieldDto.setFieldCode(field.getFieldCode());
            fieldDto.setPlaceHolder(field.getPlaceHolder());
            fieldDto.setSort(field.getSort());
            fieldDto.setDefVal(field.getDefVal());
            if (field.getFieldType() == FieldTypeEnum.Select && field.getDefOpts() != null) {
                var defOpts = field.getDefOpts().stream().map(e -> new KeyItemModel().init(e.getName(), e.getValue()))
                        .collect(Collectors.toList());
                fieldDto.setDefOpts(defOpts);
            }
            fieldDto.setHasRelatedField(field.isHasRelatedField());
            if (field.getRelatedField() != null) {
                fieldDto.setRelatedField(new KeyItemModel().init(field.getRelatedField().getName(), field.getRelatedField().getValue()));
            }
            fieldDto.setUpdator(field.getUpdator());
            fieldDto.setUpdateTime(field.getUpdateTime());
            fieldDto.setCreateTime(field.getCreateTime());
            fieldDto.setMust(field.isMust());
            fieldDto.setHasNote(field.isHasNote());
            fieldDto.setNote(field.getNote());
            fieldDto.setSupportMutiSelect(Optional.ofNullable(field.getSupportMutiSelect()).orElse(false));
            fieldDtoList.add(fieldDto);
        }
        return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), result.getT1(),
                fieldDtoList));
    }

    public BizResult delMallInvoiceFieldSet(ChangeStatusRequest<Long> request) {
        var config = mallInvoiceFieldSetRepository.
                get(request.getId());
        if (config == null)
            return BizResultUtil.fail(0, "修改的信息已不存在");
        // 已使用的数据不能删除
        var cri = Criteria.where(DBConst.IS_DEL).ne(true);
        // 生成代理对象
        config = config.ProxyClass();
        defaultVal(config);
        config.setDel(true);
        mallInvoiceFieldSetRepository.updateOne(config.getId(), config.getChangeMap());
        return BizResultUtil.success();
    }

    public BizResult<MallInvoiceFieldSetDto> getMallInvoiceFieldSet(BaseIdRequest<Long> request) {
        var criteria = Criteria.where(DBConst.ID).is(request.getId())
                .and(DBConst.IS_DEL).ne(true);
        var field = mallInvoiceFieldSetRepository.get(new Query(criteria));
        if (field != null) {
            // 转换对象
            var fieldDto = new MallInvoiceFieldSetDto();
            fieldDto.setId(field.getId());
            fieldDto.setFieldType(field.getFieldType().getCode());
            fieldDto.setFieldName(field.getFieldName());
            fieldDto.setFieldCode(field.getFieldCode());
            fieldDto.setPlaceHolder(field.getPlaceHolder());
            fieldDto.setDefVal(field.getDefVal());
            fieldDto.setDefOpts(new ArrayList<>());
            fieldDto.setHasRelatedField(field.isHasRelatedField());
            if (field.getFieldType() == FieldTypeEnum.Select && field.getDefOpts() != null) {
                var defOpts = field.getDefOpts().stream().map(e -> new KeyItemModel().init(e.getName(), e.getValue()))
                        .collect(Collectors.toList());
                fieldDto.setDefOpts(defOpts);
            }
            fieldDto.setRelatedField(new KeyItemModel());
            if (field.getRelatedField() != null) {
                fieldDto.setRelatedField(new KeyItemModel().init(field.getRelatedField().getName(), field.getRelatedField().getValue()));
            }
            fieldDto.setSupportMutiSelect(field.getSupportMutiSelect());
            fieldDto.setSort(field.getSort());
            fieldDto.setMust(field.isMust());
            fieldDto.setHasNote(field.isHasNote());
            fieldDto.setNote(field.getNote());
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
    public BizResult saveMallInvoiceFieldSet(SaveMallInvoiceFieldSetRequest request) {
        // 1.判断该业务是否已存在
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true)
                .and("fieldCode").is(request.getFieldCode())
                .and("MallID").is(request.getMallId());
        if (request.getId() != null && request.getId() > 0)
            criteria = criteria.and(DBConst.ID).ne(request.getId());

        var exist = mallInvoiceFieldSetRepository.exist(new Query(criteria));
        if (exist) {
            return BizResultUtil.fail("该配置'" + request.getFieldCode() + "'已存在,请检查");
        }
        //
        MallInvoiceFieldSet fieldConfig = new MallInvoiceFieldSet();

        if (request.getId() != null && request.getId() > 0) {
            fieldConfig = mallInvoiceFieldSetRepository.get(request.getId());
            fieldConfig = fieldConfig.ProxyClass();
        }

        var fieldType = EnumUtil.getEnum(request.getFieldType(), FieldTypeEnum.class);
        fieldConfig.setMallId(request.getMallId());
        fieldConfig.setFieldType(fieldType);
        fieldConfig.setFieldName(request.getFieldName());
        fieldConfig.setFieldCode(request.getFieldCode());
        fieldConfig.setPlaceHolder(request.getPlaceHolder());
        fieldConfig.setDefVal(request.getDefVal());
        fieldConfig.setSort(request.getSort());
        fieldConfig.setDefOpts(new ArrayList<>());
        if (request.getFieldType() == FieldTypeEnum.Select.getCode() && request.getDefOpts() != null) {
            var defOpts = request.getDefOpts().stream().map(e -> new KeyItem().init(e.getName(), e.getValue()))
                    .collect(Collectors.toList());
            fieldConfig.setDefOpts(defOpts);
        }
        fieldConfig.setHasRelatedField(request.isHasRelatedField());
        fieldConfig.setRelatedField(new KeyItem());
        if (request.getRelatedField() != null) {
            fieldConfig.setRelatedField(new KeyItem().init(request.getRelatedField().getName(), request.getRelatedField().getValue()));
        }
        fieldConfig.setMust(request.isMust());
        fieldConfig.setDel(false);
        fieldConfig.setStatus(1);
        fieldConfig.setHasNote(request.isHasNote());
        fieldConfig.setNote(request.getNote());
        fieldConfig.setSupportMutiSelect(request.getSupportMutiSelect());
        defaultVal(fieldConfig);
        if (request.getId() != null && request.getId() > 0) {
            mallInvoiceFieldSetRepository.updateOne(request.getId(), fieldConfig.getChangeMap());
        } else {
            mallInvoiceFieldSetRepository.save(fieldConfig);
        }
        return BizResultUtil.success();
    }

    /**
     * 同步至生产环境该项目配置
     *
     * @param request
     * @return
     */
    public BizResult syncProductFieldSet(SyncProductFieldSetRequest request) {
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true)
                .and("MallID").is(request.getMallId());

        var fields = mallInvoiceFieldSetRepository.getList(criteria);
        for (var field : fields) {
            SaveMallInvoiceFieldSetRequest prdField = new SaveMallInvoiceFieldSetRequest();
            prdField.setRelatedField(new KeyItemModel());
            if (field.getRelatedField() != null) {
                prdField.setRelatedField(new KeyItemModel().init(field.getRelatedField().getName(), field.getRelatedField().getValue()));
            }
            prdField.setMallId(request.getToMallID());
            prdField.setSort(field.getSort());
            prdField.setMust(field.isMust());
            prdField.setHasRelatedField(field.isHasRelatedField());
            prdField.setFieldType(field.getFieldType().getCode());
            prdField.setFieldName(field.getFieldName());
            prdField.setFieldCode(field.getFieldCode());
            prdField.setPlaceHolder(field.getPlaceHolder());
            prdField.setDefVal(field.getDefVal());
            prdField.setDefOpts(Lists.newArrayList());
            if (prdField.getFieldType() == FieldTypeEnum.Select.getCode() && field.getDefOpts() != null) {
                var defOpts = field.getDefOpts().stream().map(e -> new KeyItemModel().init(e.getName(), e.getValue()))
                        .collect(Collectors.toList());
                prdField.setDefOpts(defOpts);
            }
            prdField.setFieldTypeName(field.getFieldType().getDesc());
            prdField.setSort(field.getSort());
            prdField.setSupportMutiSelect(field.getSupportMutiSelect());
            // 发起post请求
            SyncToProdMp(JsonUtil.obj2String(prdField), request.getToSession(), "saveMallInvoiceFieldSet");
        }
        return BizResultUtil.success();
    }

    private void SyncToProdMp(String requestBody, String session, String method) {
        try {
            // 创建RestTemplate实例
            RestTemplate restTemplate = new RestTemplate();

            // 构建请求头部信息
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_JSON); // 设置请求内容类型为JSON
            headers.set("Cookie", "mp_session=" + session); // 设置Cookie头部

            // 创建HttpEntity对象
            HttpEntity<String> entity = new HttpEntity<>(requestBody, headers);

            // 发起POST请求
            String url = "https://mp.mallcoo.cn/api/invoicecenter/BasicFieldConfig/" + method; // 目标URL
            restTemplate.postForObject(url, entity, String.class);
        } catch (RestClientException e) {

        }
    }

    public BizResult syncAllFieldSet(SyncProductFieldSetRequest request) {
        List<BasicFieldConfig> fields = basicFieldConfigRepository.getList(Criteria.where(DBConst.IS_DEL).ne(true));
        for (var field : fields) {
            SaveBasicFieldConfigRequest prdField = new SaveBasicFieldConfigRequest();
            prdField.setFieldType(field.getFieldType().getCode());
            prdField.setFieldName(field.getFieldName());
            prdField.setFieldCode(field.getFieldCode());
            prdField.setPlaceHolder(field.getPlaceHolder());
            prdField.setDefVal(field.getDefVal());

            prdField.setFieldTypeName(field.getFieldType().getDesc());

            prdField.setDefOpts(new ArrayList<>());
            if (prdField.getFieldType() == FieldTypeEnum.Select.getCode() && field.getDefOpts() != null) {
                var defOpts = field.getDefOpts().stream().map(e -> new KeyItemModel().init(e.getName(), e.getValue()))
                        .collect(Collectors.toList());
                prdField.setDefOpts(defOpts);
            }

            SyncToProdMp(JsonUtil.obj2String(prdField), request.getToSession(), "saveBasicFieldConfig");
        }
        return BizResultUtil.success();
    }

    /**
     * 生产环境数据克隆
     * @param request
     * @return
     */
    public BizResult syncProductMallFieldSet(SyncProductFieldSetRequest request) {
        var criteria = Criteria.where(DBConst.IS_DEL).ne(true)
                .and("MallID").is(request.getMallId());

        var fields = mallInvoiceFieldSetRepository.getList(criteria);
        for (var field : fields) {
            SaveMallInvoiceFieldSetRequest prdField = new SaveMallInvoiceFieldSetRequest();
            prdField.setRelatedField(new KeyItemModel());
            if (field.getRelatedField() != null) {
                prdField.setRelatedField(new KeyItemModel().init(field.getRelatedField().getName(), field.getRelatedField().getValue()));
            }
            prdField.setMallId(request.getToMallID());
            prdField.setSort(field.getSort());
            prdField.setMust(field.isMust());
            prdField.setHasRelatedField(field.isHasRelatedField());
            prdField.setFieldType(field.getFieldType().getCode());
            prdField.setFieldName(field.getFieldName());
            prdField.setFieldCode(field.getFieldCode());
            prdField.setPlaceHolder(field.getPlaceHolder());
            prdField.setDefVal(field.getDefVal());
            prdField.setDefOpts(Lists.newArrayList());
            if (prdField.getFieldType() == FieldTypeEnum.Select.getCode() && field.getDefOpts() != null) {
                var defOpts = field.getDefOpts().stream().map(e -> new KeyItemModel().init(e.getName(), e.getValue()))
                        .collect(Collectors.toList());
                prdField.setDefOpts(defOpts);
            }
            prdField.setFieldTypeName(field.getFieldType().getDesc());
            prdField.setSort(field.getSort());
            // 发起post请求
            mallInvoiceFieldSetService.saveMallInvoiceFieldSet(prdField);
        }
        return BizResultUtil.success();
    }
}
