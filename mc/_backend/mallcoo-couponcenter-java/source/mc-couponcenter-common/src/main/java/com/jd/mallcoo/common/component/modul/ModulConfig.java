package com.jd.mallcoo.common.component.modul;

import com.fasterxml.jackson.core.type.TypeReference;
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
public class ModulConfig {
    /**
     * 渠道对应站点配置
     * key：渠道枚举值（PlatformType枚举）
     * value：域名配置实体
     */
    @Value("${couponmodul.modulJson:}")
    private String modulJson;

    private Map<Integer, ModulEntity> modulEntityDic;

    public Map<Integer, ModulEntity> getModulEntityDic() {
        if (modulEntityDic != null) {
            return modulEntityDic;
        }

        modulEntityDic = JsonUtil.string2Obj(modulJson, new TypeReference<Map<Integer, ModulEntity>>() {
        });

        if (modulEntityDic == null) {
            modulEntityDic = new HashMap<>();
        }
        return this.modulEntityDic;
    }
}
