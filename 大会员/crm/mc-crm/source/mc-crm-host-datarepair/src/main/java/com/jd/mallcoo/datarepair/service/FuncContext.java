package com.jd.mallcoo.datarepair.service;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author yuanchengman
 * @date 2022-12-15
 */
@Service
public class FuncContext {
    @Autowired
    private UserService userService;
    @Autowired
    private UserInfoService userInfoService;
    @Autowired
    private MemberService memberService;
    @Autowired
    private BonusService bonusService;
    @Autowired
    private UserActiveService userActiveService;

    public void execute(int type) {
        switch (type) {
            case 1:
                userService.updateLogicId();
                break;
            case 2:
                userInfoService.updateLogicId();
                break;
            case 3:
                memberService.updateLogicId();
                break;
            case 10:
                bonusService.removeDuplicateData();
                break;
            case 11:
                userActiveService.removeDuplicateData();
                break;
            default:
                break;
        }
    }
}
