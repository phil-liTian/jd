package com.jd.mallcoo.cardvoucher.repository.mongohidden;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

/**
 * 券中心只读副本仓储基类（暂时指向主库）
 * 对应 C#: CouponCenterHiddenRepositoryAsync
 * 数据库: CouponCenter 读副本 (MySQL: coupon_center，暂时主库)
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON_CENTER)
public class CouponCenterHiddenBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "CouponCenter";
}