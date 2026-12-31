package com.phil.learning.day09;

import org.apache.ibatis.annotations.*;
import java.util.List;
import java.util.Map;

@Mapper
public interface AccountMapper {
    @Update("UPDATE account SET balance = balance - #{amount} WHERE id = #{id} AND balance >= #{amount}")
    int debit(@Param("id") long id, @Param("amount") long amount);
    @Update("UPDATE account SET balance = balance + #{amount} WHERE id = #{id}")
    int credit(@Param("id") long id, @Param("amount") long amount);
    @Select("SELECT id, balance FROM account ORDER BY id")
    List<Map<String, Object>> balances();
    @Update("UPDATE account SET balance = 10000") int reset();
}
