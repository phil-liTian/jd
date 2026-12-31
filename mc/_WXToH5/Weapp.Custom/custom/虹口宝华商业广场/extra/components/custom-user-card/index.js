var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
/*
 * @Author: Do not edit
 * @Date: 2022-01-19 14:55:28
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-18 10:58:13
 * @FilePath: \Weapp.Custom\custom\锦沧文华广场\extra\components\custom-user-card\index.ts
 * @Description:
 */
import { getUserAndMallCard } from '../../apis/common.js';
import { getMallCardUpCondition } from '../../apis/user/index';
import { getFocusPhotos } from '../../apis/config/index';
const common = require('../../../utils/common');
var commonBehavior = require('../commonBehavior');
Component({
    /**
     * 组件的属性列表
     */
    properties: {},
    behaviors: [commonBehavior],
    lifetimes: {
        created() {
            this.initData();
        },
        attached() {
            const globalData = getApp().globalData;
            const couponUrl = `${globalData.domain}a/coupon/${globalData.mallId}`;
            this.setData({
                isLogin: common.isLogin(),
                couponUrl
            });
        }
    },
    pageLifetimes: {
        show: function () {
            this.initData();
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        userInfo: null,
        upCondition: null,
        isLogin: true,
        posters: null,
        couponUrl: null,
    },
    /**
     * 组件的方法列表
     */
    methods: {
        getUserAndMallCard() {
            return __awaiter(this, void 0, void 0, function* () {
                const res = yield getUserAndMallCard();
                if (res === null || res === void 0 ? void 0 : res.d) {
                    res.d.Avatar = common.formatImgUrl(res.d.Avatar, 130, 130, 1, 100, '_raw');
                }
                this.setData({
                    userInfo: res.d
                });
            });
        },
        getMallCardUpCondition() {
            return __awaiter(this, void 0, void 0, function* () {
                const res = yield getMallCardUpCondition();
                if (res === null || res === void 0 ? void 0 : res.d) {
                    this.setData({
                        upCondition: res.d
                    });
                }
            });
        },
        getFocusPhotos() {
            return __awaiter(this, void 0, void 0, function* () {
                const data = {
                    Code: 'JCWH_NSIn_Posters'
                };
                const res = yield getFocusPhotos(data);
                let posters;
                if ((res === null || res === void 0 ? void 0 : res.d) && Array.isArray(res.d) && res.d.length) {
                    posters = res.d[0].Photo;
                }
                posters = common.formatImgUrl(posters);
                this.setData({
                    posters
                });
            });
        },
        dispatchEvent(e) {
            const eventname = e.currentTarget.dataset.eventname;
            this.triggerEvent(eventname);
        },
        gotoUserInfo: function () {
            const userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Info';
            if (common.isLogin()) {
                common.goRoutePage(userinfoUrl);
            }
            else {
                common.goAuthPage(userinfoUrl);
            }
        },
        initData() {
            if (common.isLogin()) {
                this.getUserAndMallCard()
                this.getMallCardUpCondition()
            }
            this.getFocusPhotos()
        },
    },
});
