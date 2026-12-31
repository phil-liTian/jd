package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;

import java.time.LocalDateTime;

/**
 * 基础实体仓库接口
 * 对应 .NET: IBaseETRepo
 */
public interface IBaseETRepo {

    /**
     * 插入实体
     * @param entity 实体
     * @param userID 用户ID
     * @param userName 用户名
     * @param createTime 创建时间
     * @param acknowledged 是否确认
     */
    void insert(BaseCommonEntity entity, Long userID, String userName, LocalDateTime createTime, boolean acknowledged);

    /**
     * 插入实体（默认参数）
     * @param entity 实体
     * @param userID 用户ID
     * @param userName 用户名
     */
    void insert(BaseCommonEntity entity, Long userID, String userName);

    /**
     * 更新实体
     * @param entity 实体
     * @param entityOld 原实体（用于日志）
     * @param userID 用户ID
     * @param userName 用户名
     * @param updateTime 更新时间
     * @param acknowledged 是否确认
     */
    void update(BaseCommonEntity entity, Object entityOld, Long userID, String userName, LocalDateTime updateTime, boolean acknowledged);

    /**
     * 更新实体（默认参数）
     * @param entity 实体
     * @param entityOld 原实体（用于日志）
     * @param userID 用户ID
     * @param userName 用户名
     */
    void update(BaseCommonEntity entity, Object entityOld, Long userID, String userName);

    /**
     * 更新或插入（如果ID>0更新，否则插入）
     * @param entity 实体
     * @param entityOld 原实体（用于日志）
     * @param userID 用户ID
     * @param userName 用户名
     */
    void updateOne(BaseCommonEntity entity, Object entityOld, Long userID, String userName);

    /**
     * 根据ID获取实体
     * @param ID 实体ID
     * @return 实体
     */
    BaseCommonEntity getOne(Long ID);
}
