package com.jd.mallcoo.mp.common.cache;

import org.springframework.data.redis.core.HashOperations;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Component;

import jakarta.annotation.Resource;
import java.util.HashMap;
import java.util.Map;

/**
 * 用户中心配置缓存
 * 对应 .NET: Mc.ClientUser.Cache.UserCenterConfigCache
 * 
 * 注意: 本类依赖 UserCenterConfig_CE 缓存实体类，该实体应在 mc-common-entity 模块中定义
 * 当前使用 Map<String, Object> 作为占位符类型，后续需要替换为实际的 UserCenterConfig_CE 类型
 */
@Component
public class UserCenterConfigCache {

    @Resource
    private CacheUserCenterBase cacheUserCenterBase;
    
    /**
     * 构建缓存Key
     * 对应 .NET: UserCenterConfig_CE.GetKey(mallId)
     */
    public static String getKey(Long mallId) {
        return "UserCenterConfig_" + mallId;
    }
    
    /**
     * 根据mallId获取商场用户中心相关配置
     * 对应 .NET: GetUserCenterConfigCacheByMallID
     * 
     * 注意: 返回类型应为 UserCenterConfig_CE，当前使用 Map 占位
     */
    public Map<String, Object> getUserCenterConfigCacheByMallID(Long mallId) {
        Map<String, Object> model = new HashMap<>();
        String key = getKey(mallId);
        
        RedisTemplate<String, Object> redisTemplate = cacheUserCenterBase.getRedisTemplate();
        HashOperations<String, String, Object> hashOps = redisTemplate.opsForHash();
        
        Map<String, Object> entries = hashOps.entries(key);
        
        if (entries != null && !entries.isEmpty()) {
            for (Map.Entry<String, Object> entry : entries.entrySet()) {
                String name = entry.getKey();
                Object value = entry.getValue();
                
                switch (name) {
                    case "MallID":
                        long mallid = 0L;
                        try {
                            mallid = Long.parseLong(value.toString());
                        } catch (NumberFormatException ignored) {}
                        model.put("MallID", mallid);
                        break;
                    case "IsWXOpenCard":
                        model.put("IsWXOpenCard", "1".equals(value.toString()));
                        break;
                    case "IsWXCreatUser":
                        model.put("IsWXCreatUser", "1".equals(value.toString()));
                        break;
                    case "IsThirdCRM":
                        model.put("IsThirdCRM", "1".equals(value.toString()));
                        break;
                    case "IsRegisterOpenCard":
                        model.put("IsRegisterOpenCard", "1".equals(value.toString()));
                        break;
                    case "IsOpenCard":
                        model.put("IsOpenCard", "1".equals(value.toString()));
                        break;
                    case "IsChangeMallCard":
                        model.put("IsChangeMallCard", "1".equals(value.toString()));
                        break;
                    case "IsBingMallCard":
                        model.put("IsBingMallCard", "1".equals(value.toString()));
                        break;
                    case "BindSearchType":
                        int bindSearchType = 0;
                        try {
                            bindSearchType = Integer.parseInt(value.toString());
                        } catch (NumberFormatException ignored) {}
                        model.put("BindSearchType", bindSearchType);
                        break;
                }
            }
        }
        
        return model;
    }
    
    /**
     * Set整个hash
     * 对应 .NET: SetUserCenterConfig(UserCenterConfig_CE model)
     * 
     * 注意: 参数类型应为 UserCenterConfig_CE，当前使用 Map 占位
     */
    public Boolean setUserCenterConfig(Map<String, Object> model) {
        if (model != null && model.get("MallID") != null && !Long.valueOf(0).equals(model.get("MallID"))) {
            Long mallId = (Long) model.get("MallID");
            String key = getKey(mallId);
            
            Map<String, Object> hashFields = new HashMap<>();
            hashFields.put("MallID", model.getOrDefault("MallID", 0L));
            hashFields.put("IsWXOpenCard", Boolean.TRUE.equals(model.get("IsWXOpenCard")) ? 1 : 0);
            hashFields.put("IsWXCreatUser", Boolean.TRUE.equals(model.get("IsWXCreatUser")) ? 1 : 0);
            hashFields.put("IsThirdCRM", Boolean.TRUE.equals(model.get("IsThirdCRM")) ? 1 : 0);
            hashFields.put("IsRegisterOpenCard", Boolean.TRUE.equals(model.get("IsRegisterOpenCard")) ? 1 : 0);
            hashFields.put("IsOpenCard", Boolean.TRUE.equals(model.get("IsOpenCard")) ? 1 : 0);
            hashFields.put("IsChangeMallCard", Boolean.TRUE.equals(model.get("IsChangeMallCard")) ? 1 : 0);
            hashFields.put("IsBingMallCard", Boolean.TRUE.equals(model.get("IsBingMallCard")) ? 1 : 0);
            hashFields.put("BindSearchType", model.getOrDefault("BindSearchType", 0));
            
            if (!hashFields.isEmpty()) {
                RedisTemplate<String, Object> redisTemplate = cacheUserCenterBase.getRedisTemplate();
                HashOperations<String, String, Object> hashOps = redisTemplate.opsForHash();
                hashOps.putAll(key, hashFields);
            }
            
            return true;
        }
        
        return false;
    }
    
    /**
     * Set指定字段
     * 对应 .NET: SetUserCenterConfig(long mallID, List<HashEntry> hashFields)
     * 
     * 注意: 参数类型应适配 UserCenterConfig_CE 的字段，当前使用 Map 占位
     */
    public Boolean setUserCenterConfig(Long mallId, Map<String, Object> hashFields) {
        if (hashFields != null && !hashFields.isEmpty()) {
            Map<String, Object> hashList = new HashMap<>();
            
            for (Map.Entry<String, Object> entry : hashFields.entrySet()) {
                String name = entry.getKey();
                Object value = entry.getValue();
                
                if ("MallID".equals(name) ||
                    "IsWXOpenCard".equals(name) ||
                    "IsWXCreatUser".equals(name) ||
                    "IsThirdCRM".equals(name) ||
                    "IsRegisterOpenCard".equals(name) ||
                    "IsOpenCard".equals(name) ||
                    "IsChangeMallCard".equals(name) ||
                    "IsBingMallCard".equals(name) ||
                    "BindSearchType".equals(name)) {
                    hashList.put(name, value);
                }
            }
            
            String key = getKey(mallId);
            if (!hashList.isEmpty()) {
                RedisTemplate<String, Object> redisTemplate = cacheUserCenterBase.getRedisTemplate();
                HashOperations<String, String, Object> hashOps = redisTemplate.opsForHash();
                hashOps.putAll(key, hashList);
            }
            
            return true;
        }
        
        return false;
    }
    
    /**
     * 按照字段查找
     * 对应 .NET: GetUserCenterConfigByField
     */
    public Object getUserCenterConfigByField(Long mallId, String field) {
        String key = getKey(mallId);
        
        RedisTemplate<String, Object> redisTemplate = cacheUserCenterBase.getRedisTemplate();
        HashOperations<String, String, Object> hashOps = redisTemplate.opsForHash();
        
        Object value = hashOps.get(key, field);
        if (value != null) {
            return value;
        }
        
        return null;
    }
    
    /**
     * 设置用户中心配置
     * 对应 .NET: SetUserCenterConfig(UserCenterConfig_CE model)
     */
    public void setUserCenterConfigV2(UserCenterConfig model) {
        if (model != null && model.getMallId() != null && model.getMallId() != 0L) {
            String key = UserCenterConfig.getKey(model.getMallId());
            
            Map<String, Object> hashFields = new HashMap<>();
            hashFields.put("MallID", model.getMallId());
            hashFields.put("IsWXOpenCard", Boolean.TRUE.equals(model.getIsWXOpenCard()) ? 1 : 0);
            hashFields.put("IsWXCreatUser", Boolean.TRUE.equals(model.getIsWXCreatUser()) ? 1 : 0);
            hashFields.put("IsThirdCRM", Boolean.TRUE.equals(model.getIsThirdCRM()) ? 1 : 0);
            hashFields.put("IsRegisterOpenCard", Boolean.TRUE.equals(model.getIsRegisterOpenCard()) ? 1 : 0);
            hashFields.put("IsOpenCard", Boolean.TRUE.equals(model.getIsOpenCard()) ? 1 : 0);
            hashFields.put("IsChangeMallCard", Boolean.TRUE.equals(model.getIsChangeMallCard()) ? 1 : 0);
            hashFields.put("IsBingMallCard", Boolean.TRUE.equals(model.getIsBingMallCard()) ? 1 : 0);
            hashFields.put("BindSearchType", Boolean.TRUE.equals(model.getIsBingMallCard()) ? 1 : 0);

            RedisTemplate<String, Object> redisTemplate = cacheUserCenterBase.getRedisTemplate();
            HashOperations<String, String, Object> hashOps = redisTemplate.opsForHash();
            hashOps.putAll(key, hashFields);
        }
    }
}
