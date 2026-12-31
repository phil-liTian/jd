package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryWrapper;
import com.jd.mallcoo.crm.pojo.ReturnBonusHistory;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 退货退积分记录单 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-18
 */
public interface ReturnBonusHistoryMapper extends BaseMapper<ReturnBonusHistory> {

    /**
     * 统计数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountByGroupIdProjectId(ReturnBonusHistoryPageQueryParam param);

    /**
     * 分页查询
     *
     * @param param 查询参数
     * @return
     */
    List<ReturnBonusHistoryWrapper> selectPageByGroupIdProjectId(ReturnBonusHistoryPageQueryParam param);

    /**
     * 查询消费积分记录下的退货退积分列表
     *
     * @param consBonusHistoryId 消费积分记录id
     * @return
     */
    List<ReturnBonusHistory> selectListByConsBonusHistoryId(@NotNull @Param("groupId") Long groupId, @NotNull @Param("consBonusHistoryId") Long consBonusHistoryId);

    ReturnBonusHistory selectByCurrentReturnId(@Param("groupId") Long groupId, @Param("currentReturnId") Long currentReturnId);
}
