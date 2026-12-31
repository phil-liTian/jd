package com.jd.mallcoo.cardvoucher.repository.mongo;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

/**
 * 券中心基础仓储基类
 * 对应 C#: CouponCenterRepository_Mongo / CouponCenterRepositoryAsync_Mongo
 * 数据库: CouponCenter (MySQL: coupon_center)
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON_CENTER)
public class CouponCenterBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "CouponCenter";
}