package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.cache.GuavaCacheHelper;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.core.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.*;

import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;
import java.util.function.Function;


/**
 * @author yeshuaihui
 * @date 2021-12-02
 */
@Service
public class ServiceBase {
    public ServiceBase() {
        logger = LoggerFactory.getLogger(this.getClass());
    }

    @Autowired
    protected CustomExtConfigClient customExtConfigClient;
    protected final Logger logger;
    @Autowired
    protected ClientUser clientuser;
    @Autowired
    protected RedisUtils redisUtils;
    @Autowired
    protected AsyncService asyncService;
    @Resource
    protected ThirdApi thirdApi;

    protected <T extends BaseEntity>  Boolean del(IRepository<T> baseRepository, T t) {
        T dbt = t.CreateEntity();
        dbt.setIsDel(true);
        baseRepository.saveEntity(dbt);
        return true;
    }
    protected <T extends BaseEntity>  Boolean del(IRepository<T> baseRepository, Class<? extends  BaseEntity> classz, IdRequest request) {
        var t=T.CreateEntity(classz);
        t.setId(request.getId());
        t.setIsDel(true);
        baseRepository.saveEntity((T) t);
        return true;
    }

    protected <T extends BaseIDEntity> void defaultVal(T entity) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setIsDel(false);
        }
        entity.setUpdateTime(LocalDateTime.now());
    }


    protected String convertUtcDateTime(String dateTimeString) {
        //切换时间格式
        SimpleDateFormat sdf1 = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ssXXX");
        SimpleDateFormat sdf2 = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        try {
            return sdf2.format(sdf1.parse(dateTimeString));
        } catch (ParseException e) {
            return dateTimeString;
        }
    }

    protected <T1 extends BaseMallIDRequest, T2 extends BaseMallIdEntity> void copyProperties(T1 t1, T2 t2) {
        BeanUtils.copyProperties(t1, t2);
        t2.setMallid(t1.getMallID());
    }

    protected <T1 extends BaseMallIDRequest, T2 extends BaseIDEntity> void copyProperties(T1 t1, T2 t2) {
        BeanUtils.copyProperties(t1, t2);
        t2.setMallid(t1.getMallID());
    }

    protected UserCModel getCurrUser(BaseUserIdRequest request, boolean... throwErr) {
        var userData = clientuser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(userData.getCode(), userData.getMessage());
            }
            return null;
        }
        return userData.getData();
    }

    protected UserSNSInfoModel getUserSNSInfo(BaseUserIdRequest request, int snsType, boolean... throwErr) {
        var userData = clientuser.getUserSNSInfo(new GetUserSNSInfoRequest(request.getMallID(), request.getUserId(),snsType));
        if (userData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(userData.getCode(), userData.getMessage());
            }
            return null;
        }
        return userData.getData();
    }

    protected GetMallCardResponse getMallcard(BaseUserIdRequest request, boolean... throwErr) {

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), null, null));
        if (mallCardData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
            }
            return null;
        }
        return mallCardData.getData();
    }

    protected GetMallCardResponse getMallcardByCardNo(long mid,String cardNo, boolean... throwErr) {

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(mid, 0, cardNo, null));
        if (mallCardData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
            }
            return null;
        }
        return mallCardData.getData();
    }


    protected GetMallCardResponse getMallCardByMobile(long mid,String mobile, boolean... throwErr) {

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(mid, 0, null, mobile));
        if (mallCardData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
            }
            return null;
        }
        return mallCardData.getData();
    }

    protected GetMallCardResponse getCurrUserCard(BaseUserIdRequest request, boolean... throwErr) {
        var mallCard = clientuser.getMallCard(new GetMallCardRequest() {{
            setMallID(request.getMallID());
            setUserID(request.getUserId());
        }});
        if (mallCard.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCard.getCode(), mallCard.getMessage());
            }
            return null;
        }
        return mallCard.getData();
    }

    protected boolean updateUserCardLevel(long mid, long uid, CardTypeEntity cardType, boolean... throwErr) {
        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
        updateMallCardRequest.setMallId(mid);
        updateMallCardRequest.setuId(uid);
        updateMallCardRequest.setDesc("slc会员升级");
        Map<String, String> map = new HashMap<>();
        map.put("MemberCardConfigID", String.valueOf(cardType.getCardTypeID()));
        map.put("GraderecordRemark", "定制功能：slc 会员升级");
        updateMallCardRequest.setUpdateDic(map);
        var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
        if (updateCardRes.getCode() != 1) {
            throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
        }
        if (updateCardRes.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
            }
            return false;
        }
        return true;
    }

    protected Criteria contain(Criteria criteria, String key, String val) {
        return criteria.and(key).regex(String.format(".*%s.*", val));
    }

    protected Criteria contain(Criteria criteria,  String val) {
        return criteria.regex(String.format(".*%s.*", val));
    }

    protected Criteria createMallIdCriteria(BaseMallIDRequest request) {
        return Criteria.where("MallID").is(request.getMallID());

    }
    /**
     * 扩展配置本地缓存命名空间。
     * 仅缓存远程返回的原始 configValue 字符串，不缓存 fun 解析后的对象，
     * 避免不同调用方使用不同 fun 时产生的类型不一致问题。
     */
    private static final String EXT_CONFIG_CACHE_NS = "ServiceBase.extConfig";
    private static final java.time.Duration EXT_CONFIG_CACHE_TTL = java.time.Duration.ofMinutes(5);
    private static final long EXT_CONFIG_CACHE_MAX_SIZE = 2000L;

    protected <T> T getExtConfig(Long MallID, String ConfigKey, Function<String, T> fun) {
        String configValue = GuavaCacheHelper.computeIfAbsent(
                EXT_CONFIG_CACHE_NS,
                EXT_CONFIG_CACHE_TTL,
                EXT_CONFIG_CACHE_MAX_SIZE,
                MallID + ":" + ConfigKey,
                k -> loadExtConfigValueRemote(MallID, ConfigKey));
        try {
            return fun.apply(configValue);
        } catch (Exception ex) {
            logger.warn("getExtConfig fun.apply error, MallID={}, ConfigKey={}", MallID, ConfigKey, ex);
            return fun.apply(null);
        }
    }

    /**
     * 远程加载扩展配置原始值。
     * 当前实现选择"远程异常即视为 null 并被缓存"，以避免对故障接口形成调用风暴；
     * 如希望异常时不写缓存，可改为在此抛出 RuntimeException（GuavaCacheHelper 不会为异常写入缓存）。
     */
    private String loadExtConfigValueRemote(Long MallID, String ConfigKey) {
        try {
            var configData = customExtConfigClient.GetMallExtentionConfig(
                    new GetMallExtentionConfigRequest(MallID, ConfigKey));
            if (configData != null && configData.getCode() == 1 && configData.getData() != null) {
                return configData.getData().getConfigValue();
            }
            return null;
        } catch (Exception ex) {
            logger.warn("getExtConfig remote call error, MallID={}, ConfigKey={}", MallID, ConfigKey, ex);
            return null;
        }
    }

    protected String getExtConfig(Long MallID, String ConfigKey) {
        // 与泛型版共用同一缓存命名空间和 loader，避免重复 RPC
        return GuavaCacheHelper.computeIfAbsent(
                EXT_CONFIG_CACHE_NS,
                EXT_CONFIG_CACHE_TTL,
                EXT_CONFIG_CACHE_MAX_SIZE,
                MallID + ":" + ConfigKey,
                k -> loadExtConfigValueRemote(MallID, ConfigKey));
    }


    //region
    private String dynamicImagePath;

    public String getDynamicImagePath() {
        return this.dynamicImagePath;
    }

    @Value("${dynamicImagePath:}")
    public void setDynamicImagePath(String dynamicImagePath) {
        this.dynamicImagePath = dynamicImagePath;
    }

    /**
     * 格式化图片Url
     * @param value 图片地址
     */
    public String formatImgUrl(String value) {
        if(StringUtils.isEmpty(value)){
            return value;
        }
        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
            return value;
        }
        var $DynamicImagePath = getDynamicImagePath();
        var _imgUrl = "";
        var arr = (value+"").toString().split("/");
        var folders = StringUtils.split(arr[arr.length - 1],'.');
        var _folder = folders[folders.length - 1];
        folders= Arrays.copyOf(folders, folders.length - 1);
        arr[arr.length - 1] = StringUtils.join(folders,"");

        for (var i = arr.length - 1; i >= 0; i--) {
            if (i >= arr.length - 4) {
                _imgUrl = arr[i] + _imgUrl;
            } else {
                _imgUrl = arr[i] + "/" + _imgUrl;
            }
        }
        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
        return _imgUrl;
    }
    //endregion
}
