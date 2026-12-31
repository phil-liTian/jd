package com.jd.mallcoo.sms.center.mp.core.config;

import com.baomidou.mybatisplus.core.handlers.MetaObjectHandler;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.apache.ibatis.reflection.MetaObject;

import java.util.Objects;
import java.util.Optional;
import java.util.function.Supplier;

/**
 * 字段自动填充
 *
 * @author mallcoo
 */
public class MyMetaObjectHandler implements MetaObjectHandler {

    public static final String CREATOR_ID = "creatorId";
    public static final String CREATOR = "creator";
    public static final String UPDATER_ID = "updaterId";
    public static final String UPDATER = "updater";

    @Override
    public void insertFill(MetaObject metaObject) {
        //只有在MP站点才能获取到当前登录的用户信息
        Optional.ofNullable(AuthContextUtil.getCurrentUser()).ifPresent(p -> {
            if (metaObject.hasSetter(CREATOR_ID)) {
                strictInsertFill(metaObject, CREATOR_ID, Long.class, p.getId());
            }
            if (metaObject.hasSetter(CREATOR)) {
                strictInsertFill(metaObject, CREATOR, String.class, p.getName());
            }
            if (metaObject.hasSetter(UPDATER_ID)) {
                strictInsertFill(metaObject, UPDATER_ID, Long.class, p.getId());
            }
            if (metaObject.hasSetter(UPDATER)) {
                strictInsertFill(metaObject, UPDATER, String.class, p.getName());
            }
        });
    }

    @Override
    public void updateFill(MetaObject metaObject) {
        Optional.ofNullable(AuthContextUtil.getCurrentUser()).ifPresent(p -> {
            if (metaObject.hasSetter(UPDATER_ID)) {
                strictUpdateFill(metaObject, UPDATER_ID, Long.class, p.getId());
            }
            if (metaObject.hasSetter(UPDATER)) {
                strictUpdateFill(metaObject, UPDATER, String.class, p.getName());
            }
        });
    }

    @Override
    public MetaObjectHandler strictFillStrategy(MetaObject metaObject, String fieldName, Supplier<?> fieldVal) {
        //重写strictFillStrategy，默认实现只有字段为null时才会自动填充
        Object obj = fieldVal.get();
        if (Objects.nonNull(obj)) {
            metaObject.setValue(fieldName, obj);
        }
        return this;
    }
}
