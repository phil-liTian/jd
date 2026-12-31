package com.jd.mallcoo.invoicecenter.mp.core.service;

import com.jd.mallcoo.invoicecenter.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 11:18
 * @desc : 文件描述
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
        entity.setUpdator(getCurrUser().getName());
        entity.setUpdatorId(getCurrUser().getId());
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