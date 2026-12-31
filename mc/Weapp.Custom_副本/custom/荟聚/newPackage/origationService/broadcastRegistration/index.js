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
import { getServiceRegisterConfig } from '../../../extra/apis/lost/index';
import { broadcastRegistration } from '../../../extra/apis/broadcast/index';
import { getUserAndMallCard } from '../../../extra/apis/common';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/hj/broadcastregistration',
            _signid: 0,
            _tit: '广播',
        },
        scrollHeight: getApp().globalData.windowHeight,
        headBarHeight: getApp().globalData.statusBarHeight + 44,
        broadcastList: [
            {
                title: '广播类型',
                placeholder: '请输入',
                type: 'select',
                range: [],
                gridColumn: 2,
                value: '',
                key: 'CategoryId',
                require: true,
                errTip: '请选择广播类型',
                broadCategoryId: '',
            },
        ],
        formList: [
            {
                title: '备注',
                placeholder: '请输入',
                type: 'input',
                gridColumn: 2,
                value: '',
                key: 'Desc',
            },
            // {
            //   title: '广播次数',
            //   placeholder: '请输入',
            //   type: 'inputNumber',
            //   gridColumn: 2,
            //   value: '',
            //   key: 'BroadcastsNumber',
            // },
        ],
        templateList: [],
        templateInfo: {},
        broadcastTemplate: [],
        broadcastInfo: {
            CategoryId: '',
            BroadcastContent: '',
            BroadcastsNumber: null,
            Desc: '',
        },
        serviceInfo: {},
        showPopup: false,
        submitStatus: false,
        broadCategoryId: '',
        broadName: '',
        subscribeMessageConfig: [
            {
                msgkey: 10003,
                template: null,
            },
        ],
        modalTitle: '成为荟聚会员即可提交，是否立即注册会员？'
    },
    onLoad: function (option) {
        const mallId = getApp().globalData.mallId;
        if (mallId == 12170 || mallId == 12068 || mallId == 12036) {
            this.setData({
                modalTitle: '成为荟聚线上用户即可提交，是否立刻开通？'
            });
        }
        const data = wx.getStorageSync('broadcastPageData');
        if (option.cache && data) {
            this.getPageStore(data);
            return;
        }
        this.getServiceRegisterConfig();
    },
    onReady: function () { },
    gotoRoute() {
    },
    callbackA(e) {
        const count = e.detail.count;
        this.setData({
            [`broadcastInfo.BroadcastsNumber`]: count,
        });
    },
    setTemplateList(range, ID) {
        let templateList = [], templateInfo = {}, broadcastTemplate = [];
        range.forEach(categorie => {
            if (categorie.ID === ID && Array.isArray(categorie.Parameters)) {
                categorie.Parameters.forEach((parameter, index) => {
                    if (parameter.FieldType === 2) {
                        parameter.value = '';
                        const data = {
                            title: parameter.FieldDesc || '-',
                            placeholder: parameter.PlaceHolder || '-',
                            type: 'input',
                            gridColumn: 1,
                            value: '',
                            key: `parameter-${index}`,
                            require: true,
                            errTip: '请输入完整的广播信息！'
                        };
                        templateInfo[data.key] = '';
                        templateList.push(data);
                    }
                    else {
                        parameter.value = parameter.PlaceHolder;
                    }
                });
                broadcastTemplate = categorie.Parameters || [];
                if (templateList.length > 0 && templateList.length % 2 === 1)
                    templateList[templateList.length - 1].gridColumn = 2;
            }
        });
        this.setData({
            templateList,
            templateInfo,
            broadcastTemplate,
        });
    },
    setTemplateValue(e) {
        const { key } = e.currentTarget.dataset, value = e.detail;
        const index = key.split('-')[1];
        this.setData({
            [`templateInfo.${key}`]: value,
            [`broadcastTemplate[${index}].value`]: value,
        });
        this.setData({
            submitStatus: this.checkSubmit(false),
        });
    },
    setItemValue(e) {
        console.log('e1', e);
        const { broadcastList } = this.data;
        const range = broadcastList[0].range;
        console.log('range', range);
        const { key, item } = e.currentTarget.dataset, value = e.detail;
        const selValue = range.filter(ele => ele.value === value);
        console.log('selValue', selValue);
        if (selValue.length > 0) {
            this.setData({
                broadName: selValue[0].Name
            });
        }
        if (key === 'CategoryId') {
            this.setTemplateList(item === null || item === void 0 ? void 0 : item.range, value);
        }
        this.setData({
            [`broadcastInfo.${key}`]: value,
        });
        this.setData({
            submitStatus: this.checkSubmit(false),
        });
    },
    getServiceRegisterConfig() {
        var _a, _b;
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getServiceRegisterConfig({ Type: 3 });
            if (Array.isArray((_a = res === null || res === void 0 ? void 0 : res.data) === null || _a === void 0 ? void 0 : _a.Categories)) {
                res.data.Categories.forEach(categorie => {
                    categorie.label = categorie.Name;
                    categorie.value = categorie.ID;
                });
            }
            // if(res?.data?.WarmPrompt) res.data.WarmPrompt = res.data.WarmPrompt.replace(/\<p/g, '\<div')
            this.setData({
                serviceInfo: (res === null || res === void 0 ? void 0 : res.data) || {},
                'broadcastList[0].range': ((_b = res === null || res === void 0 ? void 0 : res.data) === null || _b === void 0 ? void 0 : _b.Categories) || [],
                [`broadcastInfo.CategoryId`]: this.options.broadCategoryId,
            });
        });
    },
    /**
     * @description 校验输入字段
     * @returns
     */
    checkSubmit(showTip = true) {
        let status = true, broadcastList = this.data.broadcastList, templateList = this.data.templateList;
        for (let i = 0; i < broadcastList.length; i++) {
            const item = broadcastList[i];
            if (item.require && !this.data.broadcastInfo[item.key]) {
                if (showTip)
                    common.showToast(item.errTip || '请填写完整');
                status = false;
                break;
            }
        }
        if (!status)
            return status;
        for (let i = 0; i < templateList.length; i++) {
            const item = templateList[i];
            if (item.require && !this.data.templateInfo[item.key]) {
                if (showTip)
                    common.showToast(item.errTip || '请填写完整');
                status = false;
                break;
            }
        }
        return status;
    },
    /**
     * 获取广播内容
     * @returns
     */
    getBroadcastContent() {
        let rv = '';
        this.data.broadcastTemplate.forEach(broadcast => {
            rv += broadcast.value;
        });
        return rv;
    },
    setPageStore() {
        const data = {
            broadcastList: this.data.broadcastList,
            formList: this.data.formList,
            templateList: this.data.templateList,
            templateInfo: this.data.templateInfo,
            broadcastTemplate: this.data.broadcastTemplate,
            broadcastInfo: this.data.broadcastInfo,
            serviceInfo: this.data.serviceInfo,
            showPopup: this.data.showPopup,
            submitStatus: this.data.submitStatus,
        };
        wx.setStorageSync('broadcastPageData', data);
    },
    getPageStore(data) {
        this.setData({
            broadcastList: data.broadcastList,
            formList: data.formList,
            templateList: data.templateList,
            templateInfo: data.templateInfo,
            broadcastTemplate: data.broadcastTemplate,
            broadcastInfo: data.broadcastInfo,
            serviceInfo: data.serviceInfo,
            showPopup: data.showPopup,
            submitStatus: data.submitStatus,
        });
    },
    submit() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            // 验证输入完整性
            if (!this.checkSubmit())
                return;
            // 验证登录
            if (!common.isLogin()) {
                this.setPageStore();
                let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/broadcast-registration?cache=true`;
                common.goAuthPageParamter("_ops_id=20009", url);
                return;
            }
            // 验证是否绑卡
            const user = yield getUserAndMallCard();
            if (!((_a = user === null || user === void 0 ? void 0 : user.d) === null || _a === void 0 ? void 0 : _a.CardNo)) {
                this.setData({
                    showPopup: true,
                });
                return;
            }
            // 提交
            const broadName = this.data.broadName;
            let show = 0;
            if (broadName.indexOf("寻物启事") > -1) {
                show = 1;
            }
            let data = this.data.broadcastInfo;
            data.BroadcastContent = this.getBroadcastContent();
            const authApplyId = yield this.requestSubscribeMessageByMsgkey(10003);
            const res = yield broadcastRegistration(data);
            wx.showToast({
                title: '提交成功',
                icon: 'success',
                duration: 1500,
                success: () => {
                    setTimeout(() => {
                        var _a, _b, _c;
                        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/payResult?id=${(_a = res === null || res === void 0 ? void 0 : res.data) === null || _a === void 0 ? void 0 : _a.ID}&type=3&orderNo=${(_b = res === null || res === void 0 ? void 0 : res.data) === null || _b === void 0 ? void 0 : _b.OrderNo}&from=${(_c = this.options) === null || _c === void 0 ? void 0 : _c.from}_broad&show=${show}`;
                        common.goRoutePage(url);
                    }, 1500);
                }
            });
            wx.setStorageSync('broadcastPageData', '');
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
        let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/broadcast-registration?cache=true`;
        url = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(url);
        common.goRoutePage(url, "redirectTo");
    },
    gotoRouteAgreement() {
        var _a;
        wx.setStorageSync('_agreementInfo', ((_a = this.data.serviceInfo) === null || _a === void 0 ? void 0 : _a.Agreement) || '');
        const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/agreement`;
        common.goRoutePage(url);
    },
}));
