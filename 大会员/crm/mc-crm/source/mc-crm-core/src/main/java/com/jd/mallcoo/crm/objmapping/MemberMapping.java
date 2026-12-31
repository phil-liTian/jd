package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.MemberDTO;
import com.jd.mallcoo.crm.contract.response.dto.MemberWithUserInfoDTO;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.pojo.Member;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Mappings;
import org.mapstruct.factory.Mappers;

/**
 * @author zzc
 */
@Mapper
public interface MemberMapping {

    MemberMapping INSTANCE = Mappers.getMapper(MemberMapping.class);

    /**
     *
     * @param source
     * @return
     */
    @Mappings({
            @Mapping(source = "id", target = "memberId")
    })
    MemberDTO toDTO(MemberEntity source);

    MemberWithUserInfoDTO toMemberWithUserInfoDTO(MemberEntity source);

    MemberEntity toMemberEntity(Member mallcard);
}
