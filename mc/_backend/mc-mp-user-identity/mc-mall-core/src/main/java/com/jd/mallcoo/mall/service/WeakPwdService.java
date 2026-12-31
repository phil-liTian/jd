package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.WeakPwdDao;
import com.jd.mallcoo.mall.pojo.WeakPwd;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class WeakPwdService {

    @Autowired
    private WeakPwdDao weakPwdDao;

    public boolean exists(String password) {
        return weakPwdDao.exists(password);
    }

    public void importWeakPwd(List<String> wekPwdList) {
        List<WeakPwd> entityList = new ArrayList<>();
        for (var s : wekPwdList) {
            WeakPwd entity = new WeakPwd();
            entity.setPassword(s);
            entity.setStatus(1);
            entityList.add(entity);
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator("import");
            entity.setCreatorId(0);
            entity.setUpdateTime(LocalDateTime.now());
            entity.setUpdator("import");
            entity.setUpdatorId(0);
        }
        weakPwdDao.batchInsert(entityList);
    }
}
