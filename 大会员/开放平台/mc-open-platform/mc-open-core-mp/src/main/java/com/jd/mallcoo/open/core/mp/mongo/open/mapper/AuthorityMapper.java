package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.AddAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityClassifyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityDTO;
import com.jd.mallcoo.open.model.mongo.open.entity.Authority;
import com.jd.mallcoo.open.model.mongo.open.entity.AuthorityClassify;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface AuthorityMapper {

    AuthorityMapper INSTANCE = getMapper(AuthorityMapper.class);

    AuthorityClassifyDTO toAuthorityClassifyDTO(AuthorityClassify authorityClassify);

    List<AuthorityDTO> toAuthorityDTOList(List<Authority> authorityList);

    Authority toAuthority(AddAuthorityRequest request);

    Authority toAuthority(UpdateAuthorityRequest request);

    AuthorityClassify toAuthorityClassify(AddAuthorityClassifyRequest request);

    AuthorityClassify toAuthorityClassify(UpdateAuthorityClassifyRequest request);

    List<AuthorityClassifyDTO> toAuthorityClassifyDTOList(List<AuthorityClassify> authorityClassifyList);
}
