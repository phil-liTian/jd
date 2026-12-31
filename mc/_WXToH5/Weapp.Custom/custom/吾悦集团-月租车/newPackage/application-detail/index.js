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
 * @Date: 2022-02-08 15:02:41
 * @LastEditTime: 2022-03-10 10:30:22
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\application-detail\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getApplyById, cancelApply } from '../../extra/apis/apply/index';
import { getParkConfig, getArrayItem } from '../../extra/extraUtils/extraUtils';
import { effectiveModeEnum, wyFormStatusEnum } from '../../extra/extraUtils/config';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/applicationDetail',
            _signid: 0,
            _tit: '申请单详情',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        applyInfo: null,
        parkList: [],
        monthlyList: [],
        parkInfos: [],
        cardInfo: null,
        uploadList: [
            {
                name: '行驶证复印件',
                key: 'drivingLicenseList',
                count: 5,
                require: true,
            },
            {
                name: '车辆保险复印件',
                key: 'vehicleInsuranceList',
                count: 5,
                require: false,
            },
            {
                name: '经过审批停车场收费标准',
                key: 'chargingStandardList',
                count: 5,
                require: false,
            },
            {
                name: '身份证复印件',
                key: 'identityCardList',
                count: 2,
                require: true,
            },
            {
                name: '员工证',
                key: 'employeeCardList',
                count: 5,
                require: true,
            },
            {
                name: '店员员工证',
                key: 'shopEmployeeCardList',
                count: 5,
                require: true,
            },
            {
                name: '房产证复印件',
                key: 'houseLicenseList',
                count: 5,
                require: false,
            },
            {
                name: '营业执照复印件',
                key: 'businessLicenseList',
                count: 5,
                require: false,
            },
            {
                name: '租赁合同复印件',
                key: 'leaseContractList',
                count: 5,
                require: false,
            },
            {
                name: '结婚证复印件',
                key: 'marriageCertificateList',
                count: 5,
                require: false,
            },
        ],
        effectiveModeEnum: effectiveModeEnum,
        submitBtnStatus: false,
        showApplyTip: false,
        type: '',
        parkName: '',
        showConfirm: false,
    },
    onLoad: function (option) {
        this.setParkList(option);
    },
    onReady: function () { },
    gotoRoute() {
        var url = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/wyyzc/monthlyRule";
        common.goRoutePage(url);
    },
    initApply(option) {
        return __awaiter(this, void 0, void 0, function* () {
            this.getApplyById(option.applyId);
        });
    },
    getApplyById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getApplyById({ id: id });
            wyFormStatusEnum.forEach(status => {
                if (status.value === res.examineStatus) {
                    res.examineStatusName = status.label;
                }
            });
            res.effectiveDate = res.effectiveDate ? res.effectiveDate.split('T')[0].split(' ')[0] : '';
            res.invalidDate = res.invalidDate ? res.invalidDate.split('T')[0].split(' ')[0] : '';
            if ((res.examineStatus === 2 || res.examineStatus === 3) && res.examineTime) {
                const time = 86400000 - (+new Date() - +new Date(res.examineTime));
                res.remaining = time > 0 ? time : null;
            }
            this.setData({
                type: res.formType ? '新包月' : '续租',
                applyInfo: res,
                cardInfo: res.carOwnerInfo,
                parkName: getArrayItem(this.data.parkInfos, 'parkId', res.parkId, 'parkName')
            });
        });
    },
    setParkList(option) {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            this.setData({
                parkList: parkConfig.parkInfos || [],
                monthlyList: parkConfig.monthlyList || [],
                parkInfos: parkConfig.parkInfos || [],
            });
            this.initApply(option);
        });
    },
    /**
     * @description 倒计时结束重置状态
     */
    countDownStart() {
        this.setData({
            'applyInfo.remaining': null,
        });
    },
    reshApply(e) {
        const applyId = e.currentTarget.dataset.id;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationMonthly?applyId=${applyId}&type=reshapply`;
        common.goRoutePage(url);
    },
    showCancelConfirm(e) {
        this.setData({
            showConfirm: true,
        });
    },
    cancelApply() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                id: this.data.applyInfo.id,
            };
            this.closeCancelfirm();
            yield cancelApply(data);
            wx.showToast({
                title: '取消成功',
                icon: 'success',
                duration: 1500,
            });
            setTimeout(() => {
                this.goHome();
            }, 1500);
        });
    },
    goHome() {
        var url = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId;
        common.goRoutePage(url, 'reLaunch');
    },
    closeCancelfirm() {
        this.setData({
            showConfirm: false,
        });
    },
    goToPay(e) {
        const applyId = e.currentTarget.dataset.id;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/orderDetail?applyId=${applyId}`;
        common.goRoutePage(url);
    },
}));
