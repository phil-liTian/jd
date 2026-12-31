package com.jd.mallcoo.tuan.service.core.repository.mysql.mapper;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.tuan.service.contract.dto.MallOrderListViewModel;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

public interface OrderMapper extends BaseMapper<Order> {

    List<MallOrderListViewModel> getMallOrderList(
            @Param("mallIdList") List<Long> mallIdList,
            @Param("startTime") LocalDateTime startTime,
            @Param("endTime") LocalDateTime endTime,
            @Param("pageingID") String pageingID,
            @Param("tuanID") Long tuanID,
            @Param("orderId") String orderId,
            @Param("orderItemId") String orderItemId,
            @Param("pageSize") Integer pageSize
    );
}
