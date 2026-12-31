package com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon;

import com.jd.mallcoo.cardvoucher.entity.sendcoupon.ScanCode;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 扫码信息表-仓储
 * 对应 C#: ScanCodeRepositoryAsync
 */
@Repository
public class ScanCodeRepository extends ExtCardVoucherBaseRepository<ScanCode, String> {

    /**
     * 新增扫码信息
     *
     * @param sc 扫码信息
     * @return 扫码信息
     */
    public ScanCode add(ScanCode sc) {
        insert(sc);
        return sc;
    }
}
