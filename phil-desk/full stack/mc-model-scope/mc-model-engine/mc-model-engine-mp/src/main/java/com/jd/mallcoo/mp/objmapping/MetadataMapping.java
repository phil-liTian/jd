package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 识别元数据 MapStruct 映射
 *
 * @author mallcoo
 */
@Mapper
public interface MetadataMapping {

    MetadataMapping INSTANCE = Mappers.getMapper(MetadataMapping.class);

    MetadataVo toVo(MRecognitionMetadata entity);

    List<MetadataVo> toVoList(List<MRecognitionMetadata> entities);

    MetadataFieldVo toFieldVo(MRecognitionMetadataField entity);

    List<MetadataFieldVo> toFieldVoList(List<MRecognitionMetadataField> entities);
}