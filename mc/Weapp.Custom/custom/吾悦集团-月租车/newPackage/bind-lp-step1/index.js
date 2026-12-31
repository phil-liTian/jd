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
 * @Date: 2022-01-26 15:04:43
 * @LastEditors: Please set LastEditors
 * @LastEditTime: 2022-03-23 17:27:46
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\bind-lp-step1\index.ts
 * @Description:
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getValidateBindData, cardDetail } from '../../extra/apis/card/index';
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
        finishPlate: false,
        checkPlate: false,
        checkBindInfo: {
            bindUserName: '',
            begin: '',
            end: '',
        },
        showBindTip: false,
        uploadList: [
            {
                name: '行驶证复印件',
                key: 'drivingLicenseList',
                count: 5,
                require: true,
                errMsg: '请上传完整的行驶证复印件',
            },
            {
                name: '车辆保险复印件',
                key: 'vehicleInsuranceList',
                count: 5,
                require: true,
                errMsg: '请上传完整的车辆保险复印件',
            },
        ],
        cardInfo: {
            carOwnerName: '',
            carOwnerPhone: '',
            carOwnerType: null,
            carNum: '',
            drivingLicenseList: [],
            vehicleInsuranceList: [],
            chargingStandardList: [],
            identityCardList: [],
            employeeCardList: [],
            shopEmployeeCardList: [],
            marriageCertificateList: [],
            houseLicenseList: [],
            leaseContractList: [],
            businessLicenseList: [], // 营业执照
        },
        nextBtnStatus: false,
        parkConfig: null,
        editCardNum: '',
        editCardId: '',
        showPlate: false,
        isIphoneX: getApp().globalData.isIphoneX,
        plateColorList: [
            {
                colorValue: '#1890FF',
                colorText: '蓝牌',
                value: 1,
            },
            {
                colorValue: '#FAC914',
                colorText: '黄牌',
                value: 2,
            },
            {
                colorValue: '#52C41A',
                colorText: '绿牌',
                value: 3,
            },
        ],
    },
    onLoad: function (option) {
        return __awaiter(this, void 0, void 0, function* () {
            this.initBind(option);
            const parkConfig = yield getParkConfig();
            this.setData({
                parkConfig,
            });
        });
    },
    onReady: function () { },
    initBind(option) {
        return __awaiter(this, void 0, void 0, function* () {
            wx.removeStorageSync('_bindCardInfo');
            if (option.editCardId) {
                const res = yield cardDetail({ id: option.editCardId });
                this.setData({
                    editCardId: option.editCardId,
                    '_st_data._tit': option.editCardId ? '编辑' : '绑定车牌',
                    cardInfo: res,
                    editCardNum: res.carNum,
                    finishPlate: true,
                    // @ts-ignore
                    selectedPlateColorIndex: res.plateColor - 1 || 0,
                });
                this.verifyStep1();
            }
        });
    },
    _tapEvent(e) {
        let plateNo = e.detail.plateNo, isDisabled = e.detail.isDisabled;
        this.setData({
            'cardInfo.carNum': plateNo,
            finishPlate: !isDisabled,
            checkPlate: false,
        });
        this.verifyStep1();
    },
    showPlateKB() {
        this.setData({
            showPlate: true,
        });
    },
    hidePlateKB() {
        this.setData({
            showPlate: false,
        });
    },
    /**
     * @description 验证车牌是否绑定
     * @returns
     */
    getValidateBindData() {
        return new Promise((reslove, reject) => __awaiter(this, void 0, void 0, function* () {
            if (!this.data.finishPlate) {
                reject();
                return;
            }
            if (this.data.cardInfo.carNum === this.data.editCardNum) {
                this.setData({
                    checkPlate: true,
                });
                reslove();
                return;
            }
            const data = {
                userId: common.getCookie('_uid') || '',
                carNum: this.data.cardInfo.carNum,
            };
            const res = yield getValidateBindData(data).catch(() => {
                reject();
                return;
            });
            if (res === null || res === void 0 ? void 0 : res.bind) {
                // 已绑定
                this.setData({
                    showBindTip: true,
                    checkBindInfo: res,
                });
                reject();
            }
            else {
                this.setData({
                    checkPlate: true,
                });
                reslove();
            }
        }));
    },
    //上传图片和删除图片时判断提交按钮状态，以及留言状态
    uploadStatus: function (e) {
        let tarName = e.currentTarget.dataset.key;
        if (e.detail.hasOwnProperty('folderFilePaths')) {
            this.setData({
                ['cardInfo.' + tarName]: e.detail.folderFilePaths,
            });
        }
        this.verifyStep1();
    },
    verify(showMsg = true) {
        if (!this.data.finishPlate) {
            if (showMsg)
                common.showToast('请输入正确的车牌号');
            return false;
        }
        const { selectedPlateColorIndex } = this.data;
        if (!selectedPlateColorIndex && selectedPlateColorIndex !== 0) {
            if (showMsg)
                common.showToast('请选择车牌颜色');
            return false;
        }
        for (let i = 0; i < this.data.uploadList.length; i++) {
            if (this.data.uploadList[i].require && !this.data.cardInfo[this.data.uploadList[i].key].length) {
                if (showMsg)
                    common.showToast(this.data.uploadList[i].errMsg);
                return false;
            }
        }
        return true;
    },
    verifyStep1: function () {
        this.setData({
            nextBtnStatus: this.verify(false),
        });
    },
    nextStep() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            if (!this.verify())
                return;
            yield this.getValidateBindData();
            if (this.data.checkPlate) {
                wx.setStorageSync('_bindCardInfo', this.data.cardInfo);
                const { selectedPlateColorIndex, plateColorList } = this.data;
                const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wyyzc/bindLPStep2?editCardId=${this.data.editCardId}&plateColor=${(_a = plateColorList[selectedPlateColorIndex]) === null || _a === void 0 ? void 0 : _a.value}`;
                common.goRoutePage(url);
            }
        });
    },
    selectPlateColor(e) {
        const { index } = e.currentTarget.dataset;
        this.setData({
            selectedPlateColorIndex: index,
        });
        this.verifyStep1();
    },
}));
