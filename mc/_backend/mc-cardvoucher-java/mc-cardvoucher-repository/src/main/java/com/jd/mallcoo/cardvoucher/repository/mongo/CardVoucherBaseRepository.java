package com.jd.mallcoo.cardvoucher.repository.mongo;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

/**
 * 卡券基础仓储基类
 * 对应 C#: CardVoucherBaseRepository_Mongo / CardVoucherBaseRepositoryAsync_Mongo
 * 数据库: Coupon (MySQL: coupon)
 *
 * @param <TEntity> 实体类型
 * @param <TKey>    主键类型
 */
@DS(DynamicDsConst.COUPON)
public class CardVoucherBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "Coupon";
    public static final String CONNECTION_NAME = "MongoDB_MP_Coupon";
}