package com.jd.mallcoo.cardvoucher.mp.repository.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.basic.SwitchConfig;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 开关配置表仓储
 * 对应 C#: SwitchConfigRepository
 */
@Repository
public class SwitchConfigRepository extends CardVoucherBaseRepository<SwitchConfig, Long> {

    /**
     * 添加一条数据
     *
     * @param entity 实体
     */
    public void add(SwitchConfig entity) {
        insert(entity);
    }

    /**
     * 修改一条指定的开关数据
     *
     * @param typeName    开关名
     * @param switchState 开关状态
     * @param desc        描述
     */
    public void updateByName(String typeName, String switchState, String desc) {
        UpdateWrapper<SwitchConfig> uw = new UpdateWrapper<>();
        uw.eq("TypeName", typeName)
                .set("SwitchState", switchState)
                .set("UpdateTime", LocalDateTime.now());
        if (desc != null && !desc.trim().isEmpty()) {
            uw.set("Desc", desc);
        }
        updateOne(uw);
    }

    /**
     * 获取一条指定的开关配置
     *
     * @param typeName 开关名
     * @return 开关配置
     */
    public SwitchConfig getByName(String typeName) {
        QueryWrapper<SwitchConfig> qw = new QueryWrapper<>();
        qw.eq("TypeName", typeName);
        return get(qw);
    }
}
