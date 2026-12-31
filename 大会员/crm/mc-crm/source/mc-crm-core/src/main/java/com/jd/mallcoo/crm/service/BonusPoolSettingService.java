package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.pojo.BonusOrderUserBackroll;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class BonusPoolSettingService {

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private UserRepository userRepository;

    @Resource
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;

    @Resource
    private BonusOrderUserBackrollRepository bonusOrderUserBackrollRepository;

    public BizResult InsertBonusOrderInspect(long bonusPoolId) {
        BizResult res = new BizResult();
        try {
            long myGroupId = 0;
            if (bonusPoolId > 0) {

                BusinessPool businessPool = businessPoolRepository.SelectOne(bonusPoolId);
                if (businessPool == null) {
                    return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "业务池ID不存在");
                }
                myGroupId = businessPool.getGroupId();
            }
            var myID = "BonusInspect_" + bonusPoolId;


            bonusOrderLockTaskRepository.insertUpdate(myGroupId, myID, 1L, "");
            return res;
        } catch (Exception ex) {
            res.bizCode = BizCodeEnum.FAIL.getCode();
            res.msg = ex.getMessage();
            return res;
        }
    }

    public BizResult InsertBonusOrderUserBackroll(long projectId, List<String> mobiles) {
        BizResult res = new BizResult();
        try {
            if (mobiles == null || mobiles.size() == 0) {
                res.bizCode = BizCodeEnum.PARAMS_ERROR.getCode();
                res.msg = "UserID错误";
                return res;
            }

            var mall = projectRepository.getMallById(projectId);
            if (mall == null) {
                res.bizCode = BizCodeEnum.PARAMS_ERROR.getCode();
                res.msg = "projectId错误";
                return res;
            }
            List<User> userList = userRepository.getByMobileList(mall.getGroupId(), mobiles);

            List<BonusOrderUserBackroll> insertList = new ArrayList<>();
            for (var item : userList) {
                BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
                //bonusOrderUserBackroll.setId(0L);
                bonusOrderUserBackroll.setGroupId(mall.getGroupId());
                bonusOrderUserBackroll.setMemberPoolId(0L);
                bonusOrderUserBackroll.setBonusPoolId(mall.getBonusPoolId());
                bonusOrderUserBackroll.setProjectId(0L);
                bonusOrderUserBackroll.setPjName("");
                bonusOrderUserBackroll.setUserId(item.getId());
                bonusOrderUserBackroll.setMemberId(0L);
                bonusOrderUserBackroll.setCreaterId(0L);
                bonusOrderUserBackroll.setCreater("");
                bonusOrderUserBackroll.setCreateTime(LocalDateTime.now());
                bonusOrderUserBackroll.setUpdaterId(0L);
                bonusOrderUserBackroll.setUpdater("");
                bonusOrderUserBackroll.setUpdateTime(LocalDateTime.now());
                bonusOrderUserBackroll.setBizStatus(1);
                bonusOrderUserBackroll.setIsDelete(0);

                insertList.add(bonusOrderUserBackroll);

            }
            if (insertList.size() > 0) {
                bonusOrderUserBackrollRepository.saveBatch(insertList);
                insertList.clear();
            }
            return res;

        } catch (Exception ex) {
            res.bizCode = BizCodeEnum.FAIL.getCode();
            res.msg = ex.getMessage();
            return res;
        }
    }
}
