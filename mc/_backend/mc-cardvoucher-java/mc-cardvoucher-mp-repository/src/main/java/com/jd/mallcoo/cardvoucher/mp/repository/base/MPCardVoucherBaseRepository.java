package com.jd.mallcoo.cardvoucher.mp.repository.base;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

/**
 * 卡券基础仓储基类 - 专为 MP 模块设计
 * 避免依赖 mc-cardvoucher-repository 模块中的配置
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON)
public class MPCardVoucherBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "Coupon";
}
