package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.mp.objmapping.MetadataMapping;
import com.jd.mallcoo.mp.repository.MetadataFieldRepository;
import com.jd.mallcoo.mp.repository.MetadataRepository;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Comparator;
import java.util.List;

/**
 * 识别元数据查询服务
 *
 * @author mallcoo
 */
@Service
public class MetadataService {

    private static final Logger logger = LoggerFactory.getLogger(MetadataService.class);

    @Autowired
    private MetadataRepository metadataRepository;
    @Autowired
    private MetadataFieldRepository metadataFieldRepository;

    /**
     * 分页查询识别元数据列表
     */
    public Pager<MetadataVo> getPageList(MetadataPageListRequest request) {
        // 1. routeId 两步查询：先从字段表反查 metadataId 集合
        List<Long> metadataIdSet = null;
        if (request.getRouteId() != null) {
            metadataIdSet = metadataFieldRepository.getMetadataIdsByRouteId(request.getRouteId());
            if (metadataIdSet.isEmpty()) {
                Pager<MetadataVo> emptyPager = new Pager<>(request.getPageIndex(), request.getPageSize());
                return emptyPager;
            }
        }
        // 2. 主表分页查询
        Pager<MRecognitionMetadata> entityPager = metadataRepository.getPageList(request, metadataIdSet);
        Pager<MetadataVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (entityPager.getTotalCount() > 0) {
            List<MetadataVo> voList = MetadataMapping.INSTANCE.toVoList(entityPager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(entityPager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 查询字段明细列表
     */
    public List<MetadataFieldVo> getFieldDetail(Long metadataId) {
        if (metadataId == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST.getCode(), "metadataId 不能为空");
        }
        List<MRecognitionMetadataField> fields = metadataFieldRepository.getByMetadataId(metadataId);
        return MetadataMapping.INSTANCE.toFieldVoList(fields).stream().sorted(Comparator.comparing(MetadataFieldVo::getFieldCode)).toList();
    }
}