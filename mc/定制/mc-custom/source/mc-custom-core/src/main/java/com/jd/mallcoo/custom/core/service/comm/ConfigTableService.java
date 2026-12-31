package com.jd.mallcoo.custom.core.service.comm;


import com.jd.mallcoo.custom.contract.dto.comm.ConfigResponse;
import com.jd.mallcoo.custom.contract.dto.comm.GetConfigRequest;
import com.jd.mallcoo.custom.core.repository.mongo.comm.ConfigTableRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


@Service
public class ConfigTableService extends ServiceBase {
    @Autowired
    private ConfigTableRepository configTableRepository;

    //region 配置管理相关方法

    /**
     * 根据MallID和Key获取配置信息
     * @param request 获取配置请求
     * @return 配置信息响应
     */
    public ConfigResponse getConfig(GetConfigRequest request) {
        var config = configTableRepository.queryByMallIdAndKey(request.getMallID(), request.getKey());
        if (config == null) {
            return null;
        }

        ConfigResponse response = new ConfigResponse();
        response.setId(config.getId());
        response.setMallId(config.getMallid());
        response.setKey(config.getKey());
        response.setKeyName(config.getKeyName());
        response.setKeyDescription(config.getKeyDescription());
        response.setConfigItemsJson(config.getConfigItemsJson());
        response.setConfigValuesJson(config.getConfigValuesJson());
        response.setPermissionPoint(config.getPermissionPoint());

        return response;
    }

    //endregion
}