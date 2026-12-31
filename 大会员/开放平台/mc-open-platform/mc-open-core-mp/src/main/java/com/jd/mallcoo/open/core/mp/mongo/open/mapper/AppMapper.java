package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppKeyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppNotifyDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.model.mongo.open.entity.AppKey;
import com.jd.mallcoo.open.model.mongo.open.entity.AppNotify;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface AppMapper {

    AppMapper INSTANCE = getMapper(AppMapper.class);

    Pager<AppListDTO> toAppListDTO(Pager<App> appPager);

    AppListDTO toAppListDTO(App app);

    AppDTO toAppDTO(App app);

    App toApp(AddAppRequest request);

    App toApp(UpdateAppRequest request);

    App toApp(UpdateAppStateRequest request);

    List<AppKeyDTO> toAppKeyDTO(List<AppKey> list);

    AppKey toAppKey(UpdateAppKeyRequest request);

    List<AppNotifyDTO> toAppNotifyDTO(List<AppNotify> list);

    AppNotifyDTO toAppNotifyDTO(AppNotify appNotify);

    AppNotify toAppNotify(AddAppNotifyRequest request);

    AppNotify toAppNotify(UpdateAppNotifyRequest request);

    AppNotify toAppNotify(UpdateStatusRequest request);

}
