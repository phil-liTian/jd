package com.jd.mallcoo.mp.mp.contract.request.user;

import com.jd.mallcoo.mp.mp.contract.request.user.GiftPackageRequest;
import com.jd.mallcoo.mp.pojo.entity.GiftPackage;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * GiftPackage Request DTO 转 Entity Mapper
 */
@Mapper
public interface GiftPackageRequestMapper {

    GiftPackageRequestMapper INSTANCE = Mappers.getMapper(GiftPackageRequestMapper.class);

    GiftPackage toEntity(GiftPackageRequest request);
}
