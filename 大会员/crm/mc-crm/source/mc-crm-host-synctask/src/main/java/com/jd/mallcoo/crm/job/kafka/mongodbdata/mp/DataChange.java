package com.jd.mallcoo.crm.job.kafka.mongodbdata.mp;


import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.mp.spmall.*;
import com.jd.mallcoo.synccore.model.mp.usercenter.UserBusinessPoolRequest;
import com.jd.mallcoo.synccore.service.kafka.mp.spmall.*;
import com.jd.mallcoo.synccore.service.kafka.mp.usercenter.MP_UserBusinessPoolService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

/**
 * 商户表数据变更处理
 *
 * @author wangchongfei
 * @date 2021/7/20 16:25
 */
@Component
public class DataChange implements MongodbDataChangeBase {

    @Autowired
    private MP_ShopService mp_shopService;

    @Autowired
    private MP_MallGroupService mp_mallGroupService;

    @Autowired
    private MP_MallCategoryService mp_mallCategoryService;

    @Autowired
    private MP_MallService mp_mallService;

    @Autowired
    private MP_MallConfigService mp_mallConfigService;

    @Autowired
    private MP_UserBusinessPoolService mp_userBusinessPoolService;

    private List<String> NAMES =new ArrayList<>();

    public DataChange()
    {
        //db_collection
        NAMES.add("SP_Mall_Shop");
        NAMES.add("SP_Mall_Mall");
        NAMES.add("SP_Mall_MallGroup");
        NAMES.add("SP_Mall_MallCategory");
        NAMES.add("SP_UserCenter_UserBusinessPool");
        NAMES.add("SP_Mall_MallConfig");
    }

    @Override
    public boolean identity(BaseMongoDataNoticeRequest baseRequest) {
        return NAMES.contains(baseRequest.get__db()+"_"+ baseRequest.get__collection());
    }

    @Override
    public boolean notice(String message) {
        BaseMongoDataNoticeRequest baseRequest= JsonUtil.parseObject(message, BaseMongoDataNoticeRequest.class);
        if (baseRequest == null) {
            return false;
        }

        String collectionName=baseRequest.get__db()+"_"+ baseRequest.get__collection();
        switch (collectionName)
        {
            case "SP_Mall_Shop":
                ShopRequest request = JsonUtil.parseObject(message, ShopRequest.class);
                if (request == null) {
                    return false;
                }
                return mp_shopService.syncUpdate(request);
            case "SP_Mall_Mall":
                MallRequest mallRequest = JsonUtil.parseObject(message, MallRequest.class);
                if (mallRequest == null) {
                    return false;
                }
                mp_mallService.syncUpdate(mallRequest);
                break;
            case "SP_Mall_MallGroup":
                MallGroupRequest mallGroupRequest = JsonUtil.parseObject(message, MallGroupRequest.class);
                if (mallGroupRequest == null) {
                    return false;
                }
                mp_mallGroupService.syncUpdate(mallGroupRequest);
                break;
            case "SP_Mall_MallCategory":
                MallCategoryRequest mallCategoryRequest = JsonUtil.parseObject(message, MallCategoryRequest.class);
                if (mallCategoryRequest == null) {
                    return false;
                }
                mp_mallCategoryService.syncUpdate(mallCategoryRequest);
                break;
            case "SP_UserCenter_UserBusinessPool":
                UserBusinessPoolRequest userBusinessPoolRequest = JsonUtil.parseObject(message, UserBusinessPoolRequest.class);
                if (userBusinessPoolRequest == null) {
                    return false;
                }
                mp_userBusinessPoolService.syncUpdate(userBusinessPoolRequest);
                break;
            case "SP_Mall_MallConfig":
                MallConfigRequest mallConfigRequest = JsonUtil.parseObject(message, MallConfigRequest.class);
                if (mallConfigRequest == null) {
                    return false;
                }
                mp_mallConfigService.syncUpdate(mallConfigRequest);
                break;
            default:
                return false;
        }

        return true;
    }
}
