package com.jdd.mallcoo.crm.risk.control.service.common;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
public interface UserDataService {
    /**
     * 标记用户为黑白名单
     *
     * @param userId     用户id
     * @param projectId  项目id
     * @param blackWhite 名单类型，0：正常用户，1：黑名单，2：白名单
     * @return
     */
    boolean updateUserBlackWhite(Long userId, Long projectId, Integer blackWhite);
}
