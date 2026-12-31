package com.jd.mallcoo.common.component.channel;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.modul.ModulEntity;
import com.jd.mallcoo.common.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.HashMap;
import java.util.Map;

/**
 * 渠道配置
 *
 * @author gelian
 * @date 2022/5/25
 */
@Component
public class ChannelConfig {

    @Value("${channelconfig.channelJson:}")
    private String channelJson;

    /**
     * 渠道对应站点配置
     * key：渠道枚举值（CouponChangeChannelV2枚举）
     * value：域名配置实体
     */
    private Map<Integer, ModulEntity> channelEntityDic;

    public Map<Integer, ModulEntity> getChannelEntityDic() {
        if (channelEntityDic != null) {
            return channelEntityDic;
        }

        channelEntityDic = JsonUtil.string2Obj(channelJson, new TypeReference<Map<Integer, ModulEntity>>() {
        });

        if (channelEntityDic == null) {
            channelEntityDic = new HashMap<>();
        }
        return channelEntityDic;
    }
}
