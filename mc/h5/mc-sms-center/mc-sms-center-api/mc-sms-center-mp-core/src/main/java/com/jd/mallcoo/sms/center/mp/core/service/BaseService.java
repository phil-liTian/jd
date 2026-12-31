package com.jd.mallcoo.sms.center.mp.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseStringEntity;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;

/**
 * @author lxq
 * @date 2023-05-19
 */
public class BaseService {
    /**
     * 初始化Entity
     * @param entity
     * @param <T>
     */
    protected <T extends BaseEntity> void defaultVal(T entity) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdater(getCurrUser().getName());
        entity.setUpdaterId(getCurrUser().getId());
    }

    /**
     * 初始化Entity
     * @param entity
     * @param <T>
     */
    protected <T extends BaseStringEntity> void defaultVal(T entity) {
        if (StringUtils.isEmpty(entity.getId())) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdater(getCurrUser().getName());
        entity.setUpdaterId(getCurrUser().getId());
    }
    /**
     * 获取当前账号信息
     * @return
     */
    protected CMSUserDTO getCurrUser(){
        return AuthContextUtil.getCurrentUser();
    }

    /**
     * 创建返回值
     * @param t
     * @return
     * @param <T>
     */
    protected <T> BizResult<T> CreateBizResult(T t) {
        return new BizResult<>(t);
    }
}
