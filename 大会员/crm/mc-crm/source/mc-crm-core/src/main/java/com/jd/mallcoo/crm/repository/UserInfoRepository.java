package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.common.utils.FastJsonUtil;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.crm.repository.dao.UserInfoMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;
import java.util.Map;

/**
 * @author zzc
 * UserInfoRepository
 */
@Repository
public class UserInfoRepository extends ServiceImpl<UserInfoMapper, UserInfo> {
    @Resource
    private UserInfoMapper userInfoMapper;

    public UserInfo getByUserIdAndGroupId(Long userId, Long groupId) {
        LambdaQueryWrapper<UserInfo> queryWrapper = new QueryWrapper<UserInfo>().lambda();
        queryWrapper.eq(UserInfo::getUserId, userId).eq(UserInfo::getGroupId, groupId);
        List<UserInfo> list = userInfoMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }

    public UserInfo getByUserId(long userId) {
        QueryWrapper<UserInfo> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(UserInfo::getUserId, userId)
                .last("limit 1");
        UserInfo userInfo = userInfoMapper.selectOne(queryWrapper);
        return userInfo;
    }

    private static final String HOBBY_LIST = "hobbyList";
    private static final String FOCUS_INFO_LIST = "focusInfoList";
    private static final String ACCEPT_INFO_TYPE_LIST = "acceptInfoTypeList";
    private static final String SHOPPING_INTEREST_LIST = "shoppingInterestList";
    private static final String ACTIVE_INTEREST_LIST = "activeInterestList";

    public int updateByUserId(Long userId, Map<String, Object> map) {
        map.put("userId", userId);
        map.put(HOBBY_LIST, FastJsonUtil.toJsonString(map.get(HOBBY_LIST)));
        map.put(FOCUS_INFO_LIST, FastJsonUtil.toJsonString(map.get(FOCUS_INFO_LIST)));
        map.put(ACCEPT_INFO_TYPE_LIST, FastJsonUtil.toJsonString(map.get(ACCEPT_INFO_TYPE_LIST)));
        map.put(SHOPPING_INTEREST_LIST, FastJsonUtil.toJsonString(map.get(SHOPPING_INTEREST_LIST)));
        map.put(ACTIVE_INTEREST_LIST, FastJsonUtil.toJsonString(map.get(ACTIVE_INTEREST_LIST)));
        int rows = userInfoMapper.updateByPrimaryKeySelective(map);
        return rows;
    }

    public int insert(UserInfo entity) {
        return userInfoMapper.insert(entity);
    }
}
