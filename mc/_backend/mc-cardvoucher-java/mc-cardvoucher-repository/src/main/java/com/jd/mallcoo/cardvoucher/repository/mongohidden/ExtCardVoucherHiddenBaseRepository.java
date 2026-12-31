package com.jd.mallcoo.cardvoucher.repository.mongohidden;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

/**
 * 卡券扩展只读副本仓储基类（暂时指向主库）
 * 对应 C#: Ext_CardVoucherHiddenRepositoryAsync
 * 数据库: Coupon_Ext 读副本 (MySQL: coupon_ext，暂时主库)
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON_EXT)
public class ExtCardVoucherHiddenBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "Coupon_Ext";
}