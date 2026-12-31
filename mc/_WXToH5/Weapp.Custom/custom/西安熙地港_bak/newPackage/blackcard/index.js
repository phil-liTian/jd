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
 * @Author: your name
 * @Date: 2022-01-27 15:05:57
 * @LastEditTime: 2022-02-16 20:51:27
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\car-manage\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
import { getBlackCardInfo } from '../../extra/apis/card/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/xtd/blackcard',
            _signid: 0,
            _tit: '黑金卡',
        },
        scrollHeight: getApp().globalData.windowHeight,
        headBarHeight: getApp().globalData.statusBarHeight + 44,
        blackCardInfo: {},
    },
    onLoad: function (option) {
        this.getBlackCardInfo();
    },
    getBlackCardInfo() {
        var _a, _b;
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getBlackCardInfo();
            if (Array.isArray((_a = res === null || res === void 0 ? void 0 : res.d) === null || _a === void 0 ? void 0 : _a.BannerList)) {
                res.d.BannerList.forEach(banner => {
                    banner.photo = common.formatImgUrl(banner.Picture);
                });
            }
            if (Array.isArray((_b = res === null || res === void 0 ? void 0 : res.d) === null || _b === void 0 ? void 0 : _b.IconList)) {
                res.d.IconList.forEach(icon => {
                    icon.photo = common.formatImgUrl(icon.Picture, 80, 80, 3, 100, '_raw');
                });
            }
            this.setData({
                blackCardInfo: (res === null || res === void 0 ? void 0 : res.d) || {}
            });
        });
    },
    gotoPage(e) {
        if (e.currentTarget.dataset.url) {
            common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo');
        }
    },
    //打电话
    freeTell: function () {
        var _a, _b;
        if (!((_a = this.data.blackCardInfo) === null || _a === void 0 ? void 0 : _a.IsBlackCard) || !((_b = this.data.blackCardInfo) === null || _b === void 0 ? void 0 : _b.ServicePhone)) {
            common.showToast('仅限黑金卡用户使用');
            return;
        }
        wx.makePhoneCall({
            phoneNumber: this.data.blackCardInfo.ServicePhone + ''
        });
    },
    gotoUserInfo: function () {
        let userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'; //跳转链接
        common.goRoutePage(userinfoUrl);
    },
    onShow: function () {
        return __awaiter(this, void 0, void 0, function* () {
        });
    },
    onReady: function () { },
}));
