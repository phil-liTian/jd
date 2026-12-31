package com.example.demo.mapper;

import com.example.demo.entity.Order;
import org.apache.ibatis.annotations.*;

import java.util.List;

@Mapper
public interface OrderMapper {

    @Insert("INSERT INTO `order` (order_id, amount, status, source) VALUES (#{orderId}, #{amount}, #{status}, #{source})")
    @Options(useGeneratedKeys = true, keyProperty = "id")
    int insert(Order order);

    @Select("SELECT * FROM `order` ORDER BY created_at DESC LIMIT #{limit}")
    List<Order> findRecent(@Param("limit") int limit);
}
