package com.jd.mallcoo.common.core.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.UserInfoChangeItemMapper;
import com.jd.mallcoo.crm.pojo.UserInfoChangeItem;
import org.springframework.stereotype.Repository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

/**
 * 会员积分变更历史
 */
@Repository("userInfoChangeItemRepositorySecond")
public class UserInfoChangeItemRepository extends ServiceImpl<UserInfoChangeItemMapper, UserInfoChangeItem> {

    @Resource(name = "userInfoChangeItemMapperSecond")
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


}
