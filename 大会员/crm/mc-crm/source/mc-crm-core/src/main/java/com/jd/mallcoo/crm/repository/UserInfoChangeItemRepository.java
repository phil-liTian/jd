package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.UserInfoChangeHistory;
import com.jd.mallcoo.crm.pojo.UserInfoChangeItem;
import com.jd.mallcoo.crm.repository.dao.UserInfoChangeItemMapper;
import org.springframework.stereotype.Repository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员积分变更历史
 */
@Repository
public class UserInfoChangeItemRepository extends ServiceImpl<UserInfoChangeItemMapper, UserInfoChangeItem> {

    @Resource
    private UserInfoChangeItemMapper mapper;

    public boolean insert(UserInfoChangeItem model) {
        return mapper.insert(model) == 1;
    }

    /**
     * 批量下入
     * @param userInfoChangeItemList
     * @return
     */
    public boolean insertBatch(List<UserInfoChangeItem> userInfoChangeItemList) {
        if(!userInfoChangeItemList.isEmpty()){
            for (var item :userInfoChangeItemList){
                mapper.insert(item);
            }
        }
        return true;
    }

    public IPage<UserInfoChangeItem> selectItemList(Long userId,Long historyId, Integer pageIndex, Integer pageSize) {
        Page<UserInfoChangeItem> page = new Page<>(pageIndex, pageSize);
        LambdaQueryWrapper<UserInfoChangeItem> lambdaQueryWrapper = new QueryWrapper<UserInfoChangeItem>().lambda()
                .eq(UserInfoChangeItem::getUserId, userId)
                .eq(UserInfoChangeItem::getHistoryId, historyId)
                .eq(UserInfoChangeItem::getBizStatus, BizStatusEnum.NORMAL.getCode());

        lambdaQueryWrapper.orderByAsc(UserInfoChangeItem::getId);

        return mapper.selectPage(page, lambdaQueryWrapper);
    }

    /**
     * 获取总数量
     * @param userId
     * @param historyId
     * @return
     */
    public Integer getItemCount(Long userId, Long historyId) {
        LambdaQueryWrapper<UserInfoChangeItem> lambdaQueryWrapper = new QueryWrapper<UserInfoChangeItem>().lambda()
                .eq(UserInfoChangeItem::getUserId, userId)
                .eq(UserInfoChangeItem::getHistoryId, historyId)
                .eq(UserInfoChangeItem::getBizStatus, BizStatusEnum.NORMAL.getCode());

        lambdaQueryWrapper.orderByAsc(UserInfoChangeItem::getId);

        return mapper.selectCount(lambdaQueryWrapper);
    }


}
