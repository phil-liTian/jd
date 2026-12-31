//package com.jd.mallcoo.data.exportservice.repository;
//
//import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
//import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
//import com.jd.mallcoo.crm.enums.BizStatusEnum;
//import com.jd.mallcoo.crm.mp.repository.dao.UserInfoFieldSettingMapper;
//import com.jd.mallcoo.crm.pojo.UserInfoFieldSetting;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Repository;
//
//import java.util.List;
//
///**
// * @author yuanchengman
// * @date 2021-04-19
// */
//@Repository
//public class UserInfoFieldSettingRepository extends ServiceImpl<UserInfoFieldSettingMapper, UserInfoFieldSetting> {
//    @Autowired
//    private UserInfoFieldSettingMapper mapper;
//
//    public List<UserInfoFieldSetting> getListByGroupId(Long groupId) {
//        QueryWrapper<UserInfoFieldSetting> query = new QueryWrapper<>();
//        query.lambda()
//                .eq(UserInfoFieldSetting::getGroupId, groupId)
//                .eq(UserInfoFieldSetting::getBizStatus, BizStatusEnum.NORMAL.getCode())
//                .orderByAsc(UserInfoFieldSetting::getCreateTime);
//
//        return mapper.selectList(query);
//    }
//}
