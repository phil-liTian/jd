package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusPageQueryParam;
import com.jd.mallcoo.crm.pojo.CsTicketBonus;

import java.util.List;

/**
 * <p>
 * 客服台积分  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-21
 */
public interface CsTicketBonusMapper extends BaseMapper<CsTicketBonus> {

    /**
     * 查询客服台积分列表
     *
     * @param param 查询参数
     * @return
     */
    List<CsTicketBonus> selectListByCondition(CsTicketBonusPageQueryParam param);

    /**
     * 统计客服台积分数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountByCondition(CsTicketBonusPageQueryParam param);
}
