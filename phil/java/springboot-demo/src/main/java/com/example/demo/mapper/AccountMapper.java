package com.example.demo.mapper;

import com.example.demo.entity.Account;
import org.apache.ibatis.annotations.*;

import java.math.BigDecimal;
import java.util.Optional;

@Mapper
public interface AccountMapper {

    @Select("SELECT * FROM account WHERE id = #{id}")
    Optional<Account> findById(Long id);

    // FOR UPDATE：行级悲观锁，事务提交前其他事务无法修改该行
    @Select("SELECT * FROM account WHERE id = #{id} FOR UPDATE")
    Optional<Account> findByIdForUpdate(Long id);

    @Update("UPDATE account SET balance = #{balance} WHERE id = #{id}")
    int updateBalance(@Param("id") Long id, @Param("balance") BigDecimal balance);
}
