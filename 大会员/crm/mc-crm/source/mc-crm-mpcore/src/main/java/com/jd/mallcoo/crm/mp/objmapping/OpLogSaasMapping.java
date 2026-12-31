package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.OpLogPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpLogDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpLogPageParam;
import com.jd.mallcoo.crm.pojo.OpLogSaas;
import org.bson.types.ObjectId;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-04-08
 */
@Mapper
public interface OpLogSaasMapping {
    OpLogSaasMapping INSTANCE = Mappers.getMapper(OpLogSaasMapping.class);

    default String toString(ObjectId objectId){
        return objectId.toString();
    }

    OpLogDTO toDTO(OpLogSaas opLog);

    Page<OpLogDTO> toPageDTO(Page<OpLogSaas> pageData);

    OpLogPageParam toPageParam(OpLogPageRequest request);

    List<OpLogDTO> toListDTO(List<OpLogSaas> list);
}