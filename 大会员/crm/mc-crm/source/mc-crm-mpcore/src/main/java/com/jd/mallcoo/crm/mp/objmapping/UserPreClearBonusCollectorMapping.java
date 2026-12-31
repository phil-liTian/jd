package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.export.UserPreClearBonusCollectExport;
import com.jd.mallcoo.crm.pojo.UserPreClearBonusCollect;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author 张政平
 * @date 2021年6月1日21:11:07
 */
@Mapper
public interface UserPreClearBonusCollectorMapping {
    UserPreClearBonusCollectorMapping INSTANCE = Mappers.getMapper(UserPreClearBonusCollectorMapping.class);

    List<UserPreClearBonusCollectExport> toExport(List<UserPreClearBonusCollect> data);
}
