package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.UserProjectEntity;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.repository.dao.UserMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.util.ArrayList;
import java.util.List;

@Repository
public class UserRepository extends ServiceImpl<UserMapper, User> {
    @Resource
    private UserMapper mapper;

    public List<User> selectUserByGroupIdAndMobile(Long groupId, String mobile) {
        QueryWrapper<User> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(User::getGroupId, groupId)
                .eq(User::getMobile, mobile);
        List<User> users = mapper.selectList(queryWrapper);
        return users;
    }

    public User selectNormalUserByGroupIdAndMobile(long groupId, String mobile) {
        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
        queryWrapper.eq(User::getGroupId, groupId)
                .eq(User::getMobile, mobile)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        User user = mapper.selectOne(queryWrapper);
        return user;
    }

    public User selectNormalUserByGroupIdAndUserID(long groupId, long userID) {
        QueryWrapper<User> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(User::getGroupId, groupId)
                .eq(User::getId, userID)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        User user = mapper.selectOne(queryWrapper);
        return user;
    }

    public int insert(User user) {
        return mapper.insert(user);
    }

    public User getUserById(long userId) {
        return mapper.selectById(userId);
    }

    public List<User> getUserByIds(List<Long> userIds, List<String> mobiles, Long groupId) {
        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
        queryWrapper.eq(User::getGroupId, groupId)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (!CollectionUtils.isEmpty(userIds) && !CollectionUtils.isEmpty(mobiles)) {
            queryWrapper.and(t -> t.in(User::getId, userIds).or().in(User::getMobile, mobiles));
        } else if (!CollectionUtils.isEmpty(userIds)) {
            queryWrapper.in(User::getId, userIds);
        } else if (!CollectionUtils.isEmpty(mobiles)) {
            queryWrapper.in(User::getMobile, mobiles);
        } else {
            return new ArrayList<>();
        }

        List<User> users = mapper.selectList(queryWrapper);
        return users;
    }


    public User selectByIdAndGroupId(Long id, Long groupId) {
        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
        queryWrapper.eq(User::getId, id)
                .last("limit 1");
        User user = mapper.selectOne(queryWrapper);
        return user;
    }

    public boolean deleteUser(long userId) {
        int rows = mapper.deleteUser(userId);
        return rows > 0;
    }

    public boolean updateMobile(long userId, String mobile, Long modifyUserId, String modifyUserName) {
        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
        queryWrapper.eq(User::getId, userId);
        User user = new User();
        user.setMobile(mobile);
        if (modifyUserId != null) {
            user.setUpdaterId(modifyUserId);
        }
        if (StringUtils.isNotEmpty(modifyUserName)) {
            user.setUpdater(modifyUserName);
        }
        int rows = mapper.update(user, queryWrapper);
        return rows > 0;
    }

    public boolean deleteUserAndClearMobile(long userId) {
        int rows = mapper.deleteUserAndClearMobile(userId);
        return rows > 0;
    }

    public boolean deleteUserAndMd5Mobile(long userId, String md5Mobile) {
        int rows = mapper.deleteUserAndMd5Mobile(userId, md5Mobile);
        return rows > 0;
    }

    public Long minId(Long groupId) {
//        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
//        //queryWrapper.gt(User::getId, 0);
//        if (groupId != null) {
//            queryWrapper.eq(User::getGroupId, groupId);
//        }
//        queryWrapper.orderByAsc(User::getId);
////        Page<User> page = new Page<>(1, 1);
////        Page<User> memberPreDePage = mapper.selectPage(page, queryWrapper);
////        List<User> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<User> records = mapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();
        if (groupId != null) {
            return mapper.selectGroupIdMinId(groupId);
        } else {
            return mapper.selectMinId();
        }
    }

    public Long maxId(Long groupId) {
//        LambdaQueryWrapper<User> queryWrapper = new QueryWrapper<User>().lambda();
//        //queryWrapper.gt(User::getId, 0);
//        if (groupId != null) {
//            queryWrapper.eq(User::getGroupId, groupId);
//        }
//        queryWrapper.orderByDesc(User::getId);
////        Page<User> page = new Page<>(1, 1);
////        Page<User> memberPreDePage = mapper.selectPage(page, queryWrapper);
////        List<User> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<User> records = mapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();

        if (groupId != null) {
            return mapper.selectGroupIdMaxId(groupId);
        } else {
            return mapper.selectMaxId();
        }
    }

    /**
     * 用户表和项目表联查，查出会员对应的会员池ID和积分池ID
     *
     * @param lastExecId
     * @param bonusPoolId
     * @return
     */
    public List<UserProjectEntity> getUserProjectJoin(long lastExecId, long maxId, long bonusPoolId) {
        List<UserProjectEntity> listUser = mapper.getUserProjectJoin(lastExecId, maxId, bonusPoolId);
        return listUser;
    }

    /**
     * 用户表和项目表联查，查出会员对应的会员池ID和积分池ID(积分值大于0)
     *
     * @param lastExecId
     * @param bonusPoolId
     * @return
     */
    public List<UserProjectEntity> getUserProjectJoinBonusgt0(long lastExecId, long maxId, long bonusPoolId) {
        List<UserProjectEntity> listUser = mapper.getUserProjectJoinBonusgt0(lastExecId, maxId, bonusPoolId);
        return listUser;
    }

    public User getByMobile(long groupId, String mobile) {
        LambdaQueryWrapper<User> query = new LambdaQueryWrapper<User>()
                .eq(User::getGroupId, groupId)
                .eq(User::getMobile, mobile)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }

    public List<User> getByMobileList(long groupId, List<String> mobiles) {
        LambdaQueryWrapper<User> query = new LambdaQueryWrapper<User>()
                .eq(User::getGroupId, groupId)
                .in(User::getMobile, mobiles)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode());

        return mapper.selectList(query);
    }

    public String updateRefId(Long id) {
        String refId = MessageFormat.format("CRM{0}", String.valueOf(id));
        LambdaUpdateWrapper<User> updateWrapper = new LambdaUpdateWrapper<User>()
                .eq(User::getId, id)
                .set(User::getRefId, refId);
        super.update(updateWrapper);
        return refId;
    }

    public User getUserByRefId(Long groupId, String refId) {
        LambdaQueryWrapper<User> query = new LambdaQueryWrapper<User>()
                .eq(User::getGroupId, groupId)
                .eq(User::getRefId, refId)
                .ne(User::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }
}
