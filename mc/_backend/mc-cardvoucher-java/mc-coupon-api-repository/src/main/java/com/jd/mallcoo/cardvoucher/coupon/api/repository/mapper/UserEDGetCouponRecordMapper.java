package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserEDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface UserEDGetCouponRecordMapper extends BaseMapper<UserEDGetCouponRecord> {
    @Insert("INSERT IGNORE INTO UserEDGetCouponRecord (id, MallID, UID, PICMID, Count, GetTimeCount) "
            + "VALUES (REPLACE(UUID(), '-', ''), 0, #{uid}, #{picmid}, 0, #{day})")
    int insertIgnore(@Param("picmid") long picmid, @Param("uid") long uid, @Param("day") long day);

    @Update("<script>UPDATE UserEDGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND GetTimeCount=#{day} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("uid") long uid, @Param("day") long day,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE UserEDGetCouponRecord SET Count=Count-#{count} "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND GetTimeCount=#{day} AND Count>=#{count}")
    int decrement(@Param("picmid") long picmid, @Param("uid") long uid,
                  @Param("day") long day, @Param("count") int count);
}
