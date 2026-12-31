package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.EDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface EDGetCouponRecordMapper extends BaseMapper<EDGetCouponRecord> {
    @Insert("INSERT IGNORE INTO EDGetCouponRecord (id, MallID, PICMID, Count, GetTimeCount) "
            + "VALUES (REPLACE(UUID(), '-', ''), 0, #{picmid}, 0, #{day})")
    int insertIgnore(@Param("picmid") long picmid, @Param("day") long day);

    @Update("<script>UPDATE EDGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND GetTimeCount=#{day} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("day") long day,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE EDGetCouponRecord SET Count=Count-1 "
            + "WHERE PICMID=#{picmid} AND GetTimeCount=#{day} AND Count>0")
    int decrement(@Param("picmid") long picmid, @Param("day") long day);
}
