package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface UserGetCouponRecordMapper extends BaseMapper<UserGetCouponRecord> {
    @Insert("INSERT IGNORE INTO UserGetCouponRecord (MallID, UID, PICMID, Count) "
            + "VALUES (0, #{uid}, #{picmid}, 0)")
    int insertIgnore(@Param("picmid") long picmid, @Param("uid") long uid);

    @Update("<script>UPDATE UserGetCouponRecord SET Count=Count+1 "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} "
            + "<if test='!infinite'>AND Count &lt; #{maxCount}</if></script>")
    int increment(@Param("picmid") long picmid, @Param("uid") long uid,
                  @Param("maxCount") int maxCount, @Param("infinite") boolean infinite);

    @Update("UPDATE UserGetCouponRecord SET Count=Count-#{count} "
            + "WHERE PICMID=#{picmid} AND UID=#{uid} AND Count>=#{count}")
    int decrement(@Param("picmid") long picmid, @Param("uid") long uid, @Param("count") int count);
}
