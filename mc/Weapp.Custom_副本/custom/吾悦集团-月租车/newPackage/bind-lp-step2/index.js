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
 * @Date: 2022-01-26 15:04:43
 * @LastEditTime: 2022-03-11 17:52:50
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\bind-lp-step2\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const siteCommon = require('../../utils/config/site.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { bindCardNo, editCard } from '../../extra/apis/card/index';
import { getParkConfig } from '../../extra/extraUtils/extraUtils';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/bindLPStep',
            _signid: 0,
            _tit: '绑定车牌',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        carTypes: [],
        uploadList: [
            {
                name: '员工证',
                key: 'employeeCardList',
                count: 5,
                require: false,
                errMsg: '请上传员工证',
                requireTypes: [1],
                show: false,
                showTypes: [1],
            },
            {
                name: '店员员工证',
                key: 'shopEmployeeCardList',
                count: 5,
                require: false,
                errMsg: '请上传店员员工证',
                requireTypes: [8],
                show: false,
                showTypes: [8],
            },
            {
                name: '经过审批停车场收费标准',
                key: 'chargingStandardList',
                count: 5,
                require: false,
                errMsg: '请上传经过审批停车场收费标准',
                requireTypes: [9],
                show: false,
                showTypes: [9],
            },
            {
                name: '房产证复印件',
                key: 'houseLicenseList',
                count: 5,
                require: false,
                errMsg: '请上传房产证复印件',
                requireTypes: [3, 4, 5, 7],
                show: false,
                showTypes: [3, 4, 5, 7],
            },
            {
                name: '租赁合同复印件',
                key: 'leaseContractList',
                count: 5,
                require: false,
                errMsg: '请上传租赁合同复印件',
                requireTypes: [5, 6, 7],
                show: false,
                showTypes: [5, 6, 7],
            },
            {
                name: '身份证复印件',
                key: 'identityCardList',
                count: 2,
                require: false,
                errMsg: '请上传完整的身份证复印件',
                requireTypes: [1, 8, 7],
                show: false,
                showTypes: [1, 2, 3, 4, 5, 6, 7, 8, 9],
            },
            {
                name: '营业执照复印件',
                key: 'businessLicenseList',
                count: 5,
                require: false,
                errMsg: '请上传营业执照复印件',
                requireTypes: [],
                show: false,
                showTypes: [2, 3, 4, 5, 6, 7, 9],
            },
            {
                name: '结婚证复印件',
                key: 'marriageCertificateList',
                count: 5,
                require: false,
                errMsg: '请上传结婚证复印件',
                requireTypes: [],
                show: false,
                showTypes: [1],
            },
        ],
        cardInfo: null,
        cardTypeIndex: 0,
        carOwnerTypeName: '',
        consentRules: false,
        submitBtnStatus: false,
        showBindTip: false,
        editCardId: '',
        bindCardId: '',
    },
    onLoad: function (option) {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            const carOwnerTypes = parkConfig.carOwnerTypes;
            if (Array.isArray(carOwnerTypes)) {
                this.setData({
                    carTypes: carOwnerTypes,
                });
            }
            this.initBind2(option);
        });
    },
    initBind2(option) {
        var _a;
        const cardInfo = wx.getStorageSync('_bindCardInfo');
        const cardTypeIndex = this.data.carTypes.findIndex(c => {
            return c.value === cardInfo.carOwnerType;
        });
        this.setData({
            editCardId: option.editCardId,
            '_st_data._tit': option.editCardId ? '编辑' : '绑定车牌',
            cardInfo: cardInfo,
            cardTypeIndex,
            carOwnerTypeName: (_a = this.data.carTypes[cardTypeIndex]) === null || _a === void 0 ? void 0 : _a.label,
        });
        // 新增带入默认手机号
        if (!option.editCardId) {
            const mobile = common.getCookie(siteCommon.Cookie_Mobile);
            if (mobile) {
                this.setData({
                    'cardInfo.carOwnerPhone': mobile,
                });
            }
        }
        if (option.editCardId) {
            this.resetUpload(cardInfo.carOwnerType);
        }
        this.verifyStep2();
    },
    onReady: function () { },
    gotoRoute() {
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/wyyzc/monthlyRule';
        common.goRoutePage(url);
    },
    bindPickerChange: function (e) {
        console.log(this.data.carTypes[e.detail.value].value);
        this.setData({
            cardTypeIndex: e.detail.value,
            'cardInfo.carOwnerType': this.data.carTypes[e.detail.value].value,
            carOwnerTypeName: this.data.carTypes[e.detail.value].label,
        });
        this.resetUpload(this.data.carTypes[e.detail.value].value);
        this.verifyStep2();
    },
    resetUpload(v) {
        this.data.uploadList.forEach(upload => {
            if (upload.requireTypes.includes(v))
                upload.require = true;
            else
                upload.require = false;
            if (upload.showTypes.includes(v)) {
                upload.show = true;
            }
            else {
                upload.show = false;
                this.data.cardInfo[upload.key] = [];
            }
        });
        this.setData({
            uploadList: this.data.uploadList,
            cardInfo: this.data.cardInfo,
        });
    },
    //上传图片和删除图片时判断提交按钮状态，以及留言状态
    uploadStatus: function (e) {
        let tarName = e.currentTarget.dataset.key;
        if (e.detail.hasOwnProperty('folderFilePaths')) {
            this.setData({
                ['cardInfo.' + tarName]: e.detail.folderFilePaths,
            });
            this.verifyStep2();
        }
    },
    ruleRadioChange() {
        this.setData({
            consentRules: !this.data.consentRules,
        });
        this.verifyStep2();
    },
    setInputValue(e) {
        const { key } = e.currentTarget.dataset, { value } = e.detail;
        this.setData({
            [key]: value,
        });
        if (key === 'cardInfo.carOwnerPhone' && !common.isMobile(this.data.cardInfo.carOwnerPhone)) {
            common.showToast('请输入正确的手机号');
        }
        this.verifyStep2();
    },
    verify(showMsg = true) {
        if (!this.data.cardInfo.carOwnerName) {
            if (showMsg)
                common.showToast('请输入车主姓名');
            return false;
        }
        if (typeof this.data.cardInfo.carOwnerType !== 'number') {
            if (showMsg)
                common.showToast('请选择车主类型');
            return false;
        }
        if (!common.isMobile(this.data.cardInfo.carOwnerPhone)) {
            if (showMsg)
                common.showToast('请输入正确的手机号');
            return false;
        }
        for (let i = 0; i < this.data.uploadList.length; i++) {
            const upload = this.data.uploadList[i];
            // 上传身份证或者营业执照用户特殊处理
            if (upload.key === 'identityCardList' &&
                !upload.require &&
                this.data.cardInfo.identityCardList.length !== 2 &&
                this.data.cardInfo.businessLicenseList.length !== 1) {
                if (showMsg)
                    common.showToast('请上传身份证复印件或营业执照复印件');
                return false;
            }
            if (upload.key === 'identityCardList' && upload.require && this.data.cardInfo.identityCardList.length !== upload.count) {
                if (showMsg)
                    common.showToast(upload.errMsg);
                return false;
            }
            if (upload.require && !this.data.cardInfo[upload.key].length) {
                if (showMsg)
                    common.showToast(upload.errMsg);
                return false;
            }
        }
        if (!this.data.consentRules && !this.data.editCardId) {
            if (showMsg)
                common.showToast('未同意申请规则');
            return false;
        }
        return true;
    },
    verifyStep2: function () {
        this.setData({
            submitBtnStatus: this.verify(false),
        });
    },
    bindCardNo() {
        return __awaiter(this, void 0, void 0, function* () {
            if (!this.verify())
                return;
            const data = Object.assign({ userId: common.getUid() }, this.data.cardInfo, { plateColor: +this.options.plateColor });
            if (this.data.editCardId) {
                data.id = this.data.editCardId;
                yield editCard(data);
                wx.showToast({
                    title: '修改成功',
                    icon: 'success',
                    duration: 1500,
                });
                setTimeout(() => {
                    this.goHome();
                }, 1500);
                return;
            }
            const res = yield bindCardNo(data);
            wx.removeStorageSync('_bindCardInfo');
            this.setData({
                showBindTip: true,
                bindCardId: res.id,
            });
        });
    },
    previous() {
        // wx.setStorageSync('_bindCardInfo', this.data.cardInfo)
        wx.navigateBack();
    },
    goHome() {
        var url = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId;
        common.goRoutePage(url, 'reLaunch');
    },
    applicationMonthly() {
        var url = getApp().globalData.domain +
            'a/custom/' +
            getApp().globalData.mallId +
            `/wyyzc/applicationMonthly?bindCardId=${this.data.bindCardId}&type=created&applyType=1`;
        common.goRoutePage(url, 'reLaunch');
    },
}));
