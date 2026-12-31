package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectConfigRepo;
import com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 项目配置业务服务
 * 对应C#: Mc.Mall.MP.Business.ProjectConfigBusiness
 */
@Service
public class ProjectConfigBusiness {

    @Autowired
    private ProjectConfigRepo projectConfigRepository;

    /**
     * 保存配置数据
     * @param appSettingObj 配置对象
     * @param isAdd 是否新增
     * @param appId 应用ID
     * @return 消息
     */
    public String save(com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig appSettingObj, boolean isAdd, Long appId) {
        String msg = "";
        
        // 必须项验证
        if (isAdd && projectConfigRepository.existsById(appSettingObj.getId())) {
            msg = "参数错误,该标识Id已存在";
            return msg;
        }
        
        if (isAdd) {
            projectConfigRepository.save(appSettingObj);
        } else {
            var cfg = projectConfigRepository.findById(appId);
            if (cfg == null) {
                msg = "状态修改失败，数据不存在";
                return msg;
            }
            cfg.setIdList(appSettingObj.getIdList());
            cfg.setName(appSettingObj.getName());
            projectConfigRepository.save(cfg);
        }

        return msg;
    }
}
