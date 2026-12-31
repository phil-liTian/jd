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
 * @LastEditTime: 2022-03-10 10:32:04
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\application-monthly\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { createApply, getApplyById, submitApply, reshApply } from '../../extra/apis/apply/index';
import { getParkConfig, getArrayItem } from '../../extra/extraUtils/extraUtils';
import { effectiveModeEnum, wyFormStatusEnum } from '../../extra/extraUtils/config';
import { getMouthDate } from '../../extra/extraUtils/extraDate';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/applicationMonthly',
            _signid: 0,
            _tit: '申请包月',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        applyInfo: null,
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
        hidePicker: false,
        preInvalidDate: '',
    },
    onLoad: function (option) {
        this.setParkList(option);
    },
    onReady: function () { },
    gotoRoute() {
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/wyyzc/monthlyRule';
        common.goRoutePage(url);
    },
    setParkList(option) {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            this.setData({
                monthlyList: parkConfig.monthlyList || [],
                parkInfos: parkConfig.parkInfos || [],
            });
            this.initApply(option);
        });
    },
    initApply(option) {
        return __awaiter(this, void 0, void 0, function* () {
            // 创建申请单
            if (option.type === 'created') {
                // applyType 1创建 0续费
                let data = {
                    bindCardId: parseInt(option.bindCardId),
                    applyType: option.applyType,
                    hasParkInfo: option.hasParkInfo === 'true' ? true : false,
                };
                if (parseInt(option.applyType) === 0) {
                    // 车场存在数据情况
                    if (!option.applyId) {
                        data.force = true;
                    }
                    else {
                        data.applyId = parseInt(option.applyId);
                    }
                    // 设置续费的开始日期
                    if (option.invalidDate) {
                        this.setData({
                            preInvalidDate: option.invalidDate,
                        });
                    }
                }
                const applyID = yield createApply(data);
                this.getApplyById(applyID);
            }
            else if (option.type === 'reshapply') {
                const data = { id: parseInt(option.applyId) };
                const applyID = yield reshApply(data);
                this.getApplyById(applyID);
            }
        });
    },
    getApplyById(id) {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getApplyById({ id: id });
            wyFormStatusEnum.forEach(status => {
                if (status.value === res.examineStatus) {
                    res.examineStatusName = status.label;
                }
            });
            res.effectiveDate = res.effectiveDate ? res.effectiveDate.split('T')[0].split(' ')[0] : '';
            res.invalidDate = res.invalidDate ? res.invalidDate.split('T')[0].split(' ')[0] : '';
            if (!res.formType) {
                res.effectiveMode = 2;
            }
            const { isRenewalAfterExpiration } = this.options;
            if (isRenewalAfterExpiration === '1') {
                res.effectiveMode = 3;
            }
            this.setData({
                isRenewalAfterExpiration,
                type: res.formType ? '新包月' : '续租',
                applyInfo: res,
                cardInfo: res.carOwnerInfo,
                parkName: getArrayItem(this.data.parkInfos, 'parkId', res.parkId, 'parkName'),
            });
            // 当车场数量为1时，默认带入车场信息
            if (((_a = this.data.parkInfos) === null || _a === void 0 ? void 0 : _a.length) === 1) {
                this.setData({
                    'applyInfo.parkId': this.data.parkInfos[0].parkId,
                    parkName: getArrayItem(this.data.parkInfos, 'parkId', this.data.parkInfos[0].parkId, 'parkName'),
                    hidePicker: true,
                });
            }
            this.verifySubmit();
        });
    },
    setPickerValue(e) {
        const key = e.currentTarget.dataset.key, value = e.detail;
        this.setData({
            [key]: value,
        });
        this.verifySubmit();
        if ((key === 'applyInfo.effectiveMode' || key === 'applyInfo.monthlyTime') &&
            typeof this.data.applyInfo.effectiveMode === 'number' &&
            typeof this.data.applyInfo.monthlyTime === 'number') {
            const date = getMouthDate(this.data.applyInfo.effectiveMode, this.data.applyInfo.monthlyTime, this.data.preInvalidDate);
            this.setData({
                'applyInfo.effectiveDate': date.startDate,
                'applyInfo.invalidDate': date.endDate,
            });
        }
        else if (key === 'applyInfo.parkId') {
            this.setData({
                parkName: getArrayItem(this.data.parkInfos, 'parkId', value, 'parkName'),
            });
        }
    },
    verifySubmit: function () {
        this.setData({
            submitBtnStatus: this.data.applyInfo.parkId && typeof this.data.applyInfo.effectiveMode === 'number' && typeof this.data.applyInfo.monthlyTime === 'number',
        });
    },
    verify() {
        if (typeof this.data.applyInfo.effectiveMode !== 'number') {
            common.showToast('请选择生效方式');
            return false;
        }
        if (typeof this.data.applyInfo.monthlyTime !== 'number') {
            common.showToast('请选择包月时长');
            return false;
        }
        if (!this.data.applyInfo.parkId) {
            common.showToast('请选择车场');
            return false;
        }
        return true;
    },
    cancelConfirm() {
        this.setData({
            showApplyTip: false,
        });
    },
    showApplyTipModal() {
        if (!this.verify())
            return;
        this.setData({
            showApplyTip: true,
        });
    },
    submitApply() {
        return __awaiter(this, void 0, void 0, function* () {
            const { remark } = this.data;
            const data = {
                effectiveDate: this.data.applyInfo.effectiveDate,
                effectiveMode: this.data.applyInfo.effectiveMode,
                id: this.data.applyInfo.id,
                invalidDate: this.data.applyInfo.invalidDate,
                monthlyTime: this.data.applyInfo.monthlyTime,
                parkId: this.data.applyInfo.parkId,
                remark,
            };
            yield submitApply(data);
            wx.showToast({
                title: '提交成功',
                icon: 'success',
                duration: 1500,
            });
            setTimeout(() => {
                var _a;
                var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationRecords?cardNo=${(_a = this.data.cardInfo) === null || _a === void 0 ? void 0 : _a.carNum}`;
                common.goRoutePage(url, 'reLaunch');
            }, 1500);
        });
    },
    remarkChange(e) {
        this.setData({
            remark: e.detail.value,
        });
    },
}));
