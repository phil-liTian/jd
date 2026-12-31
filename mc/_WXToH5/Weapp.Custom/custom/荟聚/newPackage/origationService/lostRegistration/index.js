var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const common = require('../../../utils/common.js');
const master = require('../../../utils/app/master.js');
import { getServiceRegisterConfig, lostArticleRegistration } from '../../../extra/apis/lost/index';
import { getUserAndMallCard } from '../../../extra/apis/common';
const siteCommon = require('../../../utils/config/site');
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        // 埋点信息
        _st_data: {
            _cp: 'wsk_custom/hj/lostregistration',
            _signid: 0,
            _tit: '失物登记',
        },
        scrollHeight: getApp().globalData.windowHeight,
        headBarHeight: getApp().globalData.statusBarHeight + 44,
        list: [
            {
                key: '项目类型',
                value: '失物登记',
                labelClass: '',
                valueClass: '',
            },
        ],
        formList: [
            {
                title: '物品名称',
                placeholder: '请选择',
                type: 'select',
                range: [],
                gridColumn: 2,
                key: 'CategoryId',
                require: true,
                errTip: '请选择物品名称',
            },
            {
                title: '遗失地点',
                placeholder: '请输入',
                type: 'input',
                gridColumn: 2,
                key: 'Address',
                // require: true,
                // errTip: '请输入遗失地点'
            },
            {
                title: '遗失日期',
                placeholder: '仅可选择近3个月内的日期',
                type: 'date',
                gridColumn: 2,
                key: 'Time',
                // require: true,
                // errTip: '请选择遗失日期'
            },
            {
                title: '物品描述',
                placeholder: '请输入',
                type: 'input',
                gridColumn: 2,
                key: 'Desc',
                require: true,
                errTip: '请输入物品描述',
            },
            // {
            //   title: '联系人姓名',
            //   placeholder: '请输入',
            //   type: 'input',
            //   gridColumn: 2,
            //   key: 'UserName',
            // },
            // {
            //   title: '联系人电话',
            //   placeholder: '请输入',
            //   type: 'input',
            //   gridColumn: 2,
            //   key: 'Mobile',
            // },
        ],
        lostInfo: {
            CategoryId: '',
            Address: '',
            Time: '',
            Desc: '',
            Photos: [],
            Parameters: null,
            // UserName: '',
            // Mobile: '',
        },
        configInfo: {},
        showPopup: false,
        submitStatus: false,
        startDate: '',
        initImgs: [],
        subscribeMessageConfig: [
            {
                msgkey: 10002,
                template: null,
            },
        ],
        modalTitle: '成为荟聚会员即可提交，是否立即注册会员？',
    },
    onLoad: function (option) {
        const mallId = getApp().globalData.mallId;
        if (mallId == 12170 || mallId == 12068 || mallId == 12036) {
            this.setData({
                modalTitle: '成为荟聚线上用户即可提交，是否立刻开通？',
            });
        }
        const data = wx.getStorageSync('lostPageData');
        if (option.cache && data) {
            this.getPageStore(data);
            return;
        }
        this.getServiceRegisterConfig();
    },
    getServiceRegisterConfig() {
        var _a, _b;
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getServiceRegisterConfig({ Type: 4 });
            if (Array.isArray((_a = res === null || res === void 0 ? void 0 : res.data) === null || _a === void 0 ? void 0 : _a.Categories)) {
                res.data.Categories.forEach(categorie => {
                    categorie.label = categorie.Name;
                    categorie.value = categorie.ID;
                });
            }
            // if(res?.data?.WarmPrompt) res.data.WarmPrompt = res.data.WarmPrompt.replace(/\<p/g, '\<div')
            this.setData({
                configInfo: res.data,
                'formList[0].range': ((_b = res === null || res === void 0 ? void 0 : res.data) === null || _b === void 0 ? void 0 : _b.Categories) || [],
            });
        });
    },
    setItemValue(e) {
        const { key } = e.currentTarget.dataset;
        const value = e.detail;
        this.setData({
            [`lostInfo.${key}`]: value,
        });
        if (key === 'Mobile' && !common.isMobile(this.data.lostInfo.Mobile)) {
            common.showToast('请输入正确的手机号');
        }
        this.setData({
            submitStatus: this.checkSubmit(false),
        });
    },
    setItemSubValue(e) {
        const value = e.detail;
        this.data.lostInfo.Parameters = value;
        this.setData({
            submitStatus: this.checkSubmit(false),
        });
    },
    uploadStatus(e) {
        const detail = e.detail.folderFilePaths;
        this.setData({
            ['lostInfo.Photos']: detail,
        });
    },
    lostArticleRegistration() {
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield lostArticleRegistration(this.data.lostInfo);
            wx.showToast({
                title: '提交成功',
                icon: 'success',
                duration: 1500,
                success: () => {
                    setTimeout(() => {
                        var _a, _b, _c, _d;
                        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/payResult?id=${(_a = res === null || res === void 0 ? void 0 : res.data) === null || _a === void 0 ? void 0 : _a.ID}&type=4&orderNo=${(_b = res === null || res === void 0 ? void 0 : res.data) === null || _b === void 0 ? void 0 : _b.OrderNo}&broadCategoryId=${(_c = res === null || res === void 0 ? void 0 : res.data) === null || _c === void 0 ? void 0 : _c.BroadcastCategoryId}&from=lost_${(_d = this.options) === null || _d === void 0 ? void 0 : _d.from}`;
                        common.goRoutePage(url);
                    }, 1500);
                },
            });
            wx.setStorageSync('lostPageData', '');
        });
    },
    onReady: function () { },
    gotoRoute() {
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/lost-registration-list`;
        common.goRoutePage(url);
    },
    gotoRouteAgreement() {
        var _a;
        wx.setStorageSync('_agreementInfo', ((_a = this.data.configInfo) === null || _a === void 0 ? void 0 : _a.Agreement) || '');
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/agreement`;
        common.goRoutePage(url);
    },
    /**
     * @description 校验输入字段
     * @returns
     */
    checkSubmit(showTip = true) {
        let status = true;
        const formList = this.data.formList;
        for (let i = 0; i < formList.length; i++) {
            const item = formList[i];
            if (item.require && !this.data.lostInfo[item.key]) {
                if (showTip)
                    common.showToast(item.errTip || '请填写完整');
                status = false;
                break;
            }
        }
        const { Parameters } = this.data.lostInfo;
        const errorItem = Parameters === null || Parameters === void 0 ? void 0 : Parameters.find(n => !n.FieldValue);
        if (errorItem && showTip) {
            common.showToast(errorItem.PlaceHolder || `请填写${errorItem.FieldDesc}`);
        }
        return status && !errorItem;
    },
    setPageStore() {
        const { list, formList, lostInfo, configInfo, showPopup, submitStatus, Parameters } = this.data;
        const data = {
            list,
            formList,
            lostInfo,
            configInfo,
            showPopup,
            submitStatus,
            Parameters,
        };
        wx.setStorageSync('lostPageData', data);
    },
    getPageStore(data) {
        const lostInfo = data.lostInfo;
        const photos = lostInfo.Photos;
        const initImgs = [];
        for (const item of photos) {
            initImgs.push({
                path: common.formatImgUrl(item, 128, 128, 1, 100, '_raw'),
            });
        }
        this.setData({
            initImgs,
            list: data.list,
            formList: data.formList,
            lostInfo: data.lostInfo,
            configInfo: data.configInfo,
            showPopup: data.showPopup,
            submitStatus: data.submitStatus,
        });
    },
    submit() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.checkSubmit());
            if (!this.checkSubmit())
                return;
            // 验证登录
            if (!common.isLogin()) {
                this.setPageStore();
                const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/lost-registration?cache=true`;
                common.goAuthPageParamter('_ops_id=20010', url);
                return;
            }
            // 验证开卡
            const user = yield getUserAndMallCard();
            if (!((_a = user === null || user === void 0 ? void 0 : user.d) === null || _a === void 0 ? void 0 : _a.CardNo)) {
                this.setData({
                    showPopup: true,
                });
                return;
            }
            const authApplyId = yield this.requestSubscribeMessageByMsgkey(10002);
            const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName);
            const wxOpenID = common.getWxOpenId();
            this.lostArticleRegistration();
        });
    },
    closePopup() {
        this.setData({
            showPopup: false,
        });
    },
    gotoLogin: function () {
        this.closePopup();
        this.setPageStore();
        let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/lost-registration?cache=true`;
        url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(url)}`;
        common.goRoutePage(url, 'redirectTo');
    },
}));
