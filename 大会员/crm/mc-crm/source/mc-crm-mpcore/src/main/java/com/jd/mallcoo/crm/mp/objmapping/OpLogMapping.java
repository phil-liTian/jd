package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.OpLogPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpLogDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpLogPageParam;
import com.jd.mallcoo.crm.pojo.OpLog;
import org.bson.types.ObjectId;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-04-08
 */
@Mapper
public interface OpLogMapping {
    OpLogMapping INSTANCE = Mappers.getMapper(OpLogMapping.class);

    default String toString(ObjectId objectId){
        return objectId.toString();
    }

    OpLogDTO toDTO(OpLog opLog);

    Page<OpLogDTO> toPageDTO(Page<OpLog> pageData);

    OpLogPageParam toPageParam(OpLogPageRequest request);

    List<OpLogDTO> toListDTO(List<OpLog> list);
}
