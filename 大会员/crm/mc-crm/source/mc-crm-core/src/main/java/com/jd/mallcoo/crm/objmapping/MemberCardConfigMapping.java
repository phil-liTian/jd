package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.contract.response.dto.MemberCardConfigDTO;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author zzc
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface MemberCardConfigMapping {
    MemberCardConfigMapping INSTANCE = Mappers.getMapper(MemberCardConfigMapping.class);

    /**
     * convert to DTOList
     *
     * @param sourceList
     * @return
     */
    List<MemberCardConfigDTO> toDTO(List<MemberCardConfig> sourceList);
}
