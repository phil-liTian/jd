package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Select;
import org.apache.ibatis.annotations.Update;

/**
 * Sequence 表自定义 Mapper
 * <p>
 * 利用 MySQL LAST_INSERT_ID 在同一连接内返回原子自增后的新值，
 * 保证并发安全；调用方需在同一事务内调用 {@link #upsertIncrement} 与 {@link #selectLastInsertId}。
 */
public interface SequenceMapper {

    /**
     * 原子自增：行不存在则插入（Value=1），行存在则 Value=Value+1 并通过 LAST_INSERT_ID 暴露新值
     *
     * @param name 序列名
     * @return 影响行数
     */
    @Update("INSERT INTO Sequence (Id, Value) VALUES (#{name}, 1) " +
            "ON DUPLICATE KEY UPDATE Value = LAST_INSERT_ID(Value + 1)")
    int upsertIncrement(@Param("name") String name);

    /**
     * 原子自增指定步长：行不存在则插入（Value=count），行存在则 Value=Value+count 并通过 LAST_INSERT_ID 暴露新值
     *
     * @param name  序列名
     * @param count 步长（一次获取的ID数量）
     * @return 影响行数
     */
    @Update("INSERT INTO Sequence (Id, Value) VALUES (#{name}, #{count}) " +
            "ON DUPLICATE KEY UPDATE Value = LAST_INSERT_ID(Value + #{count})")
    int upsertIncrementBy(@Param("name") String name, @Param("count") int count);

    /**
     * 取同一连接内最近一次 LAST_INSERT_ID 的值
     *
     * @return 新值
     */
    @Select("SELECT LAST_INSERT_ID()")
    long selectLastInsertId();
}
