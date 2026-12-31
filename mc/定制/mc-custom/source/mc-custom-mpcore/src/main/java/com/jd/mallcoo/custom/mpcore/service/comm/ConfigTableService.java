package com.jd.mallcoo.custom.mpcore.service.comm;


import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.comm.ConfigResponse;
import com.jd.mallcoo.custom.mp.contract.dto.comm.GetConfigRequest;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SaveConfigRequest;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SaveValueRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.ConfigTableRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.common.ConfigTable;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


@Service
public class ConfigTableService extends ServiceBase {
    @Autowired
    private ConfigTableRepository configTableRepository;
    @Autowired
    private AuthApiClientProxy clientProxy;

    //region 配置管理相关方法
    public Pager<ConfigResponse> getConfigList(BasePageRequest request) {
        var response = configTableRepository.qryListPage(request);
        if (response == null) {
            return null;
        }
        return response;
    }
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

    /**
     * 保存配置信息
     * @param request 保存配置请求
     * @return 保存结果
     */
    public Boolean saveConfig(SaveConfigRequest request) {
        try {
            // 查询是否已存在相同的配置
            var existingConfig = configTableRepository.queryByMallIdAndKey(request.getMallID(), request.getKey());

            ConfigTable config;
            if (existingConfig != null) {
                // 更新现有配置
                config = existingConfig.CreateEntity();
            } else {
                // 创建新配置
                config = ConfigTable.CreateEntity(ConfigTable.class);
                config.setMallid(request.getMallID());
                config.setKey(request.getKey());
            }

            // 设置配置信息
            config.setKeyName(request.getKeyName());
            config.setKeyDescription(request.getKeyDescription());
            config.setConfigItemsJson(request.getConfigItemsJson());
            config.setPermissionPoint(request.getPermissionPoint());

            // 保存配置
            configTableRepository.saveEntity(config);

            return true;
        } catch (Exception e) {
            throw new BizException("保存配置失败: " + e.getMessage());
        }
    }



    public BizResult<ConfigResponse> getValue(GetConfigRequest request) {
        var config = configTableRepository.queryByMallIdAndKey(request.getMallID(), request.getKey());
        if (config == null) {
            return BizResultUtil.fail(0, "未查询到相关配置");
        }
        if(StringUtils.isNotEmpty(config.getPermissionPoint())){
            boolean isHasPermission = clientProxy.appointHasPermission(String.valueOf(getCurrUser().getId()), config.getPermissionPoint(), "");
            if(!isHasPermission){
                return BizResultUtil.fail(1009, "没有权限");
            }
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

        return BizResultUtil.success(response);
    }

    public BizResult<Boolean> saveValue(SaveValueRequest request) {
        try {
            // 查询是否已存在相同的配置
            ConfigTable existingConfig = configTableRepository.queryByMallIdAndKey(request.getMallID(), request.getKey());
            if (existingConfig == null) {
                return BizResultUtil.fail(0, "未查询到相关配置");
            }
            if(StringUtils.isNotEmpty(existingConfig.getPermissionPoint())){
               boolean isHasPermission = clientProxy.appointHasPermission(String.valueOf(getCurrUser().getId()), existingConfig.getPermissionPoint(), "");
               if(!isHasPermission){
                   return BizResultUtil.fail(1009, "没有权限");
               }
            }

            ConfigTable dbConfig = existingConfig.CreateEntity();
            dbConfig.setConfigValuesJson(request.getConfigValuesJson());

            // 保存配置
            configTableRepository.saveEntity(dbConfig);

            return BizResultUtil.success(Boolean.TRUE);
        } catch (Exception e) {
            throw new BizException("保存配置失败: " + e.getMessage());
        }
    }

    //endregion
}