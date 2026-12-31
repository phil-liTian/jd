package com.jdd.mallcoo.risk.control.common.autofill;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.stereotype.Service;

import javax.validation.constraints.NotNull;
import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;

/**
 * 操作人信息自动填充
 *
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
@Service
public class AutofillBizService {

    private static final String CREATER_ID = "createrId";
    private static final String CREATER = "creater";
    private static final String CREATE_TIME = "createTime";
    private static final String UPDATER_ID = "updaterId";
    private static final String UPDATER = "updater";
    private static final String UPDATE_TIME = "updateTime";

    public <T extends Object> boolean insertFill(@NotNull T entity) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            return true;
        }

        autoFillByUser(user, entity);

        return true;
    }

    public <T extends Object> boolean batchInsertFill(@NotNull List<T> entities) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            return true;
        }

        for (T entity : entities) {
            autoFillByUser(user, entity);
        }

        return true;
    }

    public <T extends Object> boolean updateFill(@NotNull T entity) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        user = Optional.ofNullable(user).orElse(new CMSUserDTO());

        Class<?> clazz = entity.getClass();
        LocalDateTime now = LocalDateTime.now();

        autoFillField(entity, clazz, UPDATE_TIME, now);
        autoFillField(entity, clazz, UPDATER_ID, user.getId());
        autoFillField(entity, clazz, UPDATER, user.getName());

        return true;
    }

    public <T extends Object> boolean batchUpdateFill(@NotNull List<T> entities) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        user = Optional.ofNullable(user).orElse(new CMSUserDTO());

        for (T entity : entities) {
            autoFillByUser(user, entity);
        }

        return true;
    }

    private <T extends Object> void autoFillByUser(CMSUserDTO user, T entity) {
        Class<?> clazz = entity.getClass();
        LocalDateTime now = LocalDateTime.now();

        autoFillField(entity, clazz, CREATE_TIME, now);
        autoFillField(entity, clazz, CREATER_ID, user.getId());
        autoFillField(entity, clazz, CREATER, user.getName());
        autoFillField(entity, clazz, UPDATE_TIME, now);
        autoFillField(entity, clazz, UPDATER_ID, user.getId());
        autoFillField(entity, clazz, UPDATER, user.getName());
    }

    private <T> void autoFillField(@NotNull T entity, Class<?> clazz, String fieldName, Object fieldValue) {
        try {
            if (fieldValue != null) {
                Field createTimeField = clazz.getDeclaredField(fieldName);
                createTimeField.setAccessible(true);
                createTimeField.set(entity, fieldValue);
            }
        } catch (NoSuchFieldException | IllegalAccessException e) {
            // do nothing
        }
    }
}
