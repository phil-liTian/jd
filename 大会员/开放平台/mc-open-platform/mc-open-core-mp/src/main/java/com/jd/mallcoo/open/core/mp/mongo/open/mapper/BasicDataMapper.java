package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataListDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.BasicDataNode;
import com.jd.mallcoo.open.model.mongo.open.entity.BasicData;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface BasicDataMapper {

    BasicDataMapper INSTANCE = getMapper(BasicDataMapper.class);

    BasicDataNode toBasicDataNode(BasicData basicData);

    List<BasicDataNode> toBasicDataNodeList(List<BasicData> basicData);

    BasicData toBasicData(AddBasicDataRequest request);

    BasicData toBasicData(UpdateBasicDataRequest request);

    BasicDataDTO toBasicDataDTO(BasicData basicData);

    List<BasicDataListDTO> toBasicDataListDTO(List<BasicData> basicData);

}
