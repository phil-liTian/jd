package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mall.dao.DingTodoTaskDao;
import com.jd.mallcoo.mall.service.SenghuoDingTalkService;
import com.jd.mallcoo.mall.service.TodoService;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallTodoDTO;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 *
 */
@Service
public class SenghuoService {

    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Value("${senghuo.mallId:}")
    private String senghuoMallId;
    @Autowired
    private TodoService todoService;
    @Autowired
    private UserService userService;

    @Autowired
    private SenghuoDingTalkService senghuoDingTalkService;
    @Autowired
    private DingTodoTaskDao dingTodoTaskDao;


    /**
     * 发送代办
     */
    public void sendTodo() {
        Long mallId = Long.valueOf(senghuoMallId);

        // 先读取历史代办任务,更新代办状态
        //1、查询未完成的历史待办任务
        var unfinishedDingTodoTasks = senghuoDingTalkService.getUnfinishedDingTodoTasks();
        if (!CollectionUtils.isEmpty(unfinishedDingTodoTasks)) {
            //获取access token

            String accessToken = senghuoDingTalkService.getAccessToken();
            if (accessToken == null || accessToken.isEmpty()) {
                logger.info("获取accessToken 失败");
                return;
            }

            //2、调用钉钉接口完成待办
            for (var dingTodoTask : unfinishedDingTodoTasks) {
                boolean success = senghuoDingTalkService.finishDingTalkTodo(dingTodoTask.getUnionId(),dingTodoTask.getDingTodoId(), accessToken);
                if (success) {
                    //3、更新待办置为已完成 并且删除状态数据
                    dingTodoTaskDao.finishDone(dingTodoTask.getId());
                }
            }
        }

        List<MallTodoDTO> todoDTOList = todoService.getTodoItemByMallId(mallId);
        if (CollectionUtils.isEmpty(todoDTOList))
            return;

        //查询用户信息
        List<CMSUser> cmsUserList = userService.getByMallId(mallId);
        if (CollectionUtils.isEmpty(cmsUserList)) {
            return;
        }

        //第一步：获取access token
        String accessToken = senghuoDingTalkService.getAccessToken();
        if (accessToken == null || accessToken.isEmpty()) {
            logger.info("获取accessToken 失败");
            return;
        }

        //第二步：查询unionid并发送待办
        // 按部门分组用户
        Map<String, List<String>> deptUnionIdMap = cmsUserList.stream()
                .filter(cmsUser -> StringUtils.hasText(cmsUser.getName()) && cmsUser.getName().contains("@"))
                .filter(cmsUser -> StringUtils.hasText(cmsUser.getCompany()))
                .collect(Collectors.groupingBy(
                        CMSUser::getCompany,
                        Collectors.mapping(cmsUser -> {
                            String result = cmsUser.getName().substring(0, cmsUser.getName().indexOf("@"));
                            String unionId = senghuoDingTalkService.getUnionId(result, accessToken);
                            if (StringUtils.hasText(unionId)) {
                                return unionId;
                            }
                            return null;
                        }, Collectors.filtering(Objects::nonNull, Collectors.toList()))
                ));

        //发送待办 READ类型需要循环推送(执行者数量限制为1)
        // 根据部门匹配待办类型进行推送
        for (MallTodoDTO mallTodoDTO : todoDTOList) {
            List<String> deptCodes = mallTodoDTO.getDeptCodes();
            if (CollectionUtils.isEmpty(deptCodes)) {
                continue;
            }
            // 遍历所有部门，每个部门都发送一次待办
            for (String deptCode : deptCodes) {
                // 查找匹配的用户unionId列表
                List<String> targetUnionIds = deptUnionIdMap.get(deptCode);
                if (CollectionUtils.isEmpty(targetUnionIds)) {
                    continue;
                }
                for (String unionId : targetUnionIds) {
                    senghuoDingTalkService.sendDingTalkTodo(mallTodoDTO, unionId, accessToken, mallId);
                }
            }
        }
    }
}
