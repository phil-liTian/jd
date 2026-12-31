package com.jd.paas.custom.mp.core.service;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 13:50
 * @desc : 文件描述
 */
public class ServiceUtil {
    public static  <T extends BaseEntity> void defaultVal(T entity) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(currentUser.getName());
            entity.setCreatorId(currentUser.getId());
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdator(currentUser.getName());
        entity.setUpdatorId(currentUser.getId());
    }

    protected static String currentUserId() {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return currentUser.getId()+"";
    }

    protected static CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }
}
