package com.jd.mallcoo.crm.business;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import com.google.common.primitives.Ints;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.common.core.userinfochangehistory.UserInfoChangeBiz;
import com.jd.mallcoo.crm.business.consts.UserInfoConst;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.DateUtil;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.CredentialTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.FileCopyUtils;

import java.io.IOException;
import java.lang.reflect.Field;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;

@Service
public class UserBiz {

    @Autowired
    private UserInfoRepository userInfoRepository;

    @Autowired
    private UserTagRepository userTagRepository;

    @Autowired
    private UserSnsInfoRepository userSnsInfoRepository;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    @Autowired
    private UserInfoChangeBiz userInfoChangeBiz;

    private static final Logger logger = LoggerFactory.getLogger(UserBiz.class);

    public boolean saveUserTags(Project project, Long userId, List<Long> tagIds) {
        if (CollectionUtils.isEmpty(tagIds)) {
            tagIds = new ArrayList<>();
        }
        int rows = 0;
        UserTag userTag = userTagRepository.getProjectIdAndUserId(project.getId(), userId);
        if (userTag == null) {
            userTag = new UserTag();
            userTag.setGroupId(project.getGroupId());
            userTag.setProjectId(project.getId());
            userTag.setTags(tagIds);
            userTag.setUserId(userId);
            rows = userTagRepository.insert(userTag);
        } else {
            userTag.setTags(tagIds);
            rows = userTagRepository.update(userTag);
        }
        return rows > 0;
    }

    public boolean updateUserSNSInfo(Long groupId, Long projectId, Long userId, String openId, int snsType) {
        UserSnsInfo originalUserSnsInfo = userSnsInfoRepository.getUserSnsInfo(projectId, userId, openId, snsType);
        if (originalUserSnsInfo == null) {
            UserSnsInfo userSnsInfo = new UserSnsInfo();
            userSnsInfo.setProjectId(projectId);
            userSnsInfo.setOpenId(openId);
            userSnsInfo.setGroupId(groupId);
            userSnsInfo.setSnsEnum(snsType);
            userSnsInfo.setUserId(userId);
            userSnsInfoRepository.updateStatus(projectId, userId, BizStatusEnum.DELETED.getCode());
            userSnsInfoRepository.insert(userSnsInfo);
        }
        return true;
    }

    private static Set<String> listTypeFields = Set.of(UserInfoConst.HOBBY_LIST, UserInfoConst.FOCUS_INFO_LIST, UserInfoConst.ACCEPT_INFO_TYPE_LIST, UserInfoConst.SHOPPING_INTEREST_LIST, UserInfoConst.ACTIVE_INTEREST_LIST);

    private static Set<String> intTypeFields = Set.of(UserInfoConst.GENDER, UserInfoConst.AGE, UserInfoConst.EDUCATION, UserInfoConst.MARITAL, UserInfoConst.HAS_CHILDREN, UserInfoConst.CHILDREN_COUNT, UserInfoConst.INCOME, UserInfoConst.CONVEYANCE, UserInfoConst.IS_POSTAL, UserInfoConst.CREDENTIALS_TYPE);

    public UserInfo updateUserInfo(Long groupId, Long userId, String userInfoStr, Long operateId, String operator,Integer modifySource) {
        try {
            Map<String, Object> map = mergeUserInfo(userInfoStr);
            //// 未填写用户资料时
            //if (CollectionUtils.isEmpty(map)) {
            //    // 生成一条默认数据
            //    UserInfo defaultUserInfo = new UserInfo();
            //    defaultUserInfo.setGroupId(groupId);
            //    defaultUserInfo.setUserId(userId);
            //    defaultUserInfo.setCreaterId(operateId);
            //    defaultUserInfo.setCreater(operator);
            //    defaultUserInfo.setUpdaterId(operateId);
            //    defaultUserInfo.setUpdater(operator);
            //    userInfoRepository.insert(defaultUserInfo);
            //    return defaultUserInfo;
            //}

            String userInfoJsonStr = JsonUtil.serialize(map);
            UserInfoDTO dto = JsonUtil.parseObject(userInfoJsonStr, UserInfoDTO.class);
            UserInfo userInfo = UserInfoMapping.INSTANCE.toEntity(dto);
           /* fix20250806: idnum和credentials独立开，不要使用同一个字段
            if (StringUtils.isNotBlank(dto.idNum) && StringUtils.isBlank(dto.credentials)) {
                userInfo.setCredentials(dto.idNum);
                userInfo.setCredentialsType(CredentialTypeEnum.ID_CARD.getCode());

                map.put(UserInfoConst.CREDENTIALS, dto.idNum);
                map.put(UserInfoConst.CREDENTIALS_TYPE, CredentialTypeEnum.ID_CARD.getCode());
            }*/
            UserInfo entity = userInfoRepository.getByUserId(userId);
            if (entity == null) {
                userInfo.setUserId(userId);
                userInfo.setGroupId(groupId);
                userInfo.setCreaterId(operateId);
                userInfo.setCreater(operator);
                userInfo.setUpdaterId(operateId);
                userInfo.setUpdater(operator);
                userInfoRepository.insert(userInfo);
            } else {
                if (!map.containsKey(UserInfoConst.BIRTHDAY)) {
                    map.put(UserInfoConst.BIRTHDAY, entity.getBirthday());
                }
                if (!map.containsKey(UserInfoConst.CHILD_BIRTHDAY_1)) {
                    map.put(UserInfoConst.CHILD_BIRTHDAY_1, entity.getChildBirthday1());
                }
                if (!map.containsKey(UserInfoConst.CHILD_BIRTHDAY_2)) {
                    map.put(UserInfoConst.CHILD_BIRTHDAY_2, entity.getChildBirthday2());
                }
                if (!map.containsKey(UserInfoConst.CHILD_BIRTHDAY_3)) {
                    map.put(UserInfoConst.CHILD_BIRTHDAY_3, entity.getChildBirthday3());
                }
                if (!map.containsKey(UserInfoConst.BIRTH_YEAR)) {
                    map.put(UserInfoConst.BIRTH_YEAR, entity.getBirthYear());
                }
                map.put("update_id", operateId);
                map.put("updater", operator);

                userInfoRepository.updateByUserId(userId, map);

                userInfo = userInfoRepository.getByUserId(userId);

                //记录用户资料变更记录
                userInfoChangeBiz.userInfoChangeHistory(userInfo,entity,modifySource,operateId,operator);
            }


            return userInfo;
        } catch (Exception e) {
            throw new BizException(MpBizCodeEnum.USER_INFO_NOT_VALID);
        }
    }

    private void handleIntField(Map<String, Object> map) {
        for (String filed : intTypeFields) {
            Object filedValue = map.get(filed);
            if (filedValue != null) {
                Integer intValue = Ints.tryParse(filedValue.toString());
                if (intValue == null) {
                    //map.remove(filed);
                    // 为null时赋值默认值
                    map.put(filed, 0);
                } else {
                    map.put(filed, intValue);
                }
            }
        }
    }

    public static String readUserInfoJson() throws IOException {
        ClassPathResource resource = new ClassPathResource("user-info.json");
        byte[] bytes = FileCopyUtils.copyToByteArray(resource.getInputStream());
        return new String(bytes);
    }

    public Map<String, Object> mergeUserInfo(String userInfoJson) {
        Map<String, Object> map = new HashMap<>();
        if (StringUtils.isBlank(userInfoJson)) {
            return map;
        }
        //验证json
        JSON.parseObject(userInfoJson, UserInfoDTO.class);

        LinkedHashMap<String, Object> requestMap = JSON.parseObject(userInfoJson, new TypeReference<>() {
        });
        try {
            LinkedHashMap<String, Object> configMap = JSON.parseObject(readUserInfoJson(), new TypeReference<>() {
            });
            for (Map.Entry<String, Object> entry : requestMap.entrySet()) {
                if (configMap.containsKey(entry.getKey())) {
                    if (entry.getValue() == null) {
                        if (listTypeFields.contains(entry.getKey())) {
                            map.put(entry.getKey(), new ArrayList<>());
                        } else {
                            map.put(entry.getKey(), configMap.get(entry.getKey()));
                        }
                    } else {
                        map.put(entry.getKey(), entry.getValue());
                    }
                }
            }

            handleIntField(map);

            Object birthdayValue = map.get(UserInfoConst.BIRTHDAY);
            if (birthdayValue != null) {
                String birthdayStr = birthdayValue.toString();
                LocalDate birthday = DateUtil.str2LocalDate(birthdayStr);
                if (birthday != null) {
                    int age = LocalDate.now().getYear() - birthday.getYear();
                    // 通过生日计算出生年
                    map.put(UserInfoConst.BIRTH_YEAR, birthday.getYear());
                    map.put(UserInfoConst.AGE, age);
                } else {
                    map.put(UserInfoConst.BIRTHDAY, null);
                }
            }

            if (!map.containsKey(UserInfoConst.BIRTH_YEAR)) {
                // 通过年龄计算出生年
                Object ageValue = map.get(UserInfoConst.AGE);
                if (ageValue != null) {
                    Long age = null;
                    try {
                        age = Long.valueOf(ageValue.toString());
                        int birthYear = LocalDate.now().minusYears(age).getYear();
                        map.put(UserInfoConst.BIRTH_YEAR, birthYear > 0 ? birthYear : null);
                    } catch (Exception ignored) {
                    }

                    if (age == null) {
                        map.remove(UserInfoConst.AGE);
                    }
                }
            }

            validateChildBirthday(map, UserInfoConst.CHILD_BIRTHDAY_1);
            validateChildBirthday(map, UserInfoConst.CHILD_BIRTHDAY_2);
            validateChildBirthday(map, UserInfoConst.CHILD_BIRTHDAY_3);

        } catch (Exception e) {
            logger.error("mergeUserInfoErr", e);
        }
        return map;
    }

    private void validateChildBirthday(Map<String, Object> map, String key) {
        Object childBirthday = map.get(key);
        if (childBirthday != null) {
            LocalDate date = DateUtil.str2LocalDate(childBirthday.toString());
            if (date == null) {
                map.put(key, null);
            }
        }
    }

}
