package com.jd.mallcoo.tuan.task.core.repository.mysql.mapper;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.service.contract.dto.OrderQueryModel;
import com.jd.mallcoo.tuan.service.contract.dto.OrderViewModel;
import org.apache.ibatis.annotations.Param;

import java.util.List;

public interface OrderMapper extends BaseMapper<Order> {

    List<OrderViewModel> getOrdersByQueryExportModel(@Param("model") OrderQueryModel model, @Param("pageIndex") int pageIndex, @Param("limit") int limit);
}
