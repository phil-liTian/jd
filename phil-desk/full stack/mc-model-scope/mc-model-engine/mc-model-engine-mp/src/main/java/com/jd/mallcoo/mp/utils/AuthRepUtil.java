package com.jd.mallcoo.mp.utils;

import com.jd.mallcoo.common.utils.Opt;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.query.Update;

import java.time.LocalDateTime;
import java.util.function.Supplier;

/**
 * 权限工具
 *
 * @author zhangzhiyang
 * @date 2025/4/1
 */
public class AuthRepUtil {

    public static <T extends BaseEntity> T buildCreate(T t) {
        Opt.ofNullable(AuthContextUtil.getCurrentUser()).ifPresent(user -> {
            long id = user.getId();
            String name = user.getName();
            t.setCreatorId(id);
            t.setCreator(name);
            t.setUpdatorId(id);
            t.setUpdator(name);
            t.setCreateTime(LocalDateTime.now());
        });
        return t;
    }

    public static Update buildUpdate() {
        return Opt.ofNullable(AuthContextUtil.getCurrentUser()).map(user -> {
            Update update = new Update();
            update.set("updator_id", user.getId());
            update.set("updator", user.getName());
            update.set("update_time", LocalDateTime.now());
            return update;
        }).orElseThrow("用户token错误或已过期");
    }

    public static <T extends BaseEntity> T initializeCreate(Supplier<T> supplier) {
        return Opt.ofNullable(AuthContextUtil.getCurrentUser())
                .map(user -> {
                    T t = supplier.get();

                    long id = user.getId();
                    String name = user.getName();

                    t.setCreatorId(id);
                    t.setCreator(name);
                    t.setUpdatorId(id);
                    t.setUpdator(name);
                    t.setCreateTime(LocalDateTime.now());
                    t.setUpdateTime(LocalDateTime.now());

                    return t;
                })
                .orElseGet(() -> {
                    T t = supplier.get();
                    // 设置默认值
                    t.setCreatorId(-1L);
                    t.setCreator("system");
                    t.setUpdatorId(-1L);
                    t.setUpdator("system");
                    t.setCreateTime(LocalDateTime.now());
                    t.setUpdateTime(LocalDateTime.now());
                    return t;
                });
    }
}
