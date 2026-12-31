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
 * @LastEditTime: 2022-03-11 19:55:17
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\application-records\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getApplyRecord, cancelApply } from '../../extra/apis/apply/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/applicationRecords',
            _signid: 0,
            _tit: '申请记录',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        showConfirm: false,
        triggered: false,
        cardNo: '',
        pageModel: {
            pageIndex: 1,
            pageSize: 8,
        },
        totalCount: 0,
        list: [],
        cancelApplyId: null,
    },
    onLoad: function (option) {
        this.setData({
            cardNo: option.cardNo,
        });
        this.getApplyRecord();
    },
    onShow: function () {
        this.getApplyRecord();
    },
    // 触底加载
    loadMore() {
        if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
            this.getApplyRecord(false);
        }
    },
    // 下拉刷新
    onRefresh() {
        if (this.data.triggered)
            return;
        this.getApplyRecord();
    },
    getApplyRecord(refresh = true) {
        return __awaiter(this, void 0, void 0, function* () {
            this.setData({
                triggered: true,
            });
            const data = {
                cardNo: this.data.cardNo,
                pageModel: {
                    pageIndex: refresh ? 1 : this.data.pageModel.pageIndex + 1,
                    pageSize: this.data.pageModel.pageSize,
                },
                status: -2,
            };
            const res = yield getApplyRecord(data).finally(() => {
                this.setData({
                    triggered: false,
                });
            });
            if (Array.isArray(res.data)) {
                res.data.forEach(d => {
                    d.effectiveDate = d.effectiveDate ? d.effectiveDate.split('T')[0].split(' ')[0] : '';
                    d.invalidDate = d.invalidDate ? d.invalidDate.split('T')[0].split(' ')[0] : '';
                    if ((d.examineStatus === 2 || d.examineStatus === 3) && d.examineTime) {
                        const time = 86400000 - (+new Date() - +new Date(d.examineTime.replace(/-/g, '/').replace(/T/g, ' ')));
                        d.remaining = time > 0 ? time : null;
                    }
                });
            }
            this.setData({
                totalCount: res.totalCount,
                list: refresh ? res.data : this.data.list.concat(res.data),
                'pageModel.pageIndex': data.pageModel.pageIndex,
            });
        });
    },
    /**
     * @description 倒计时结束重置状态
     * @param {*} e
     */
    countDownStart(e) {
        const { index } = e.currentTarget.dataset;
        this.setData({
            [`list[${index}].remaining`]: null,
        });
    },
    reshApply(e) {
        const applyId = e.currentTarget.dataset.id;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationMonthly?applyId=${applyId}&type=reshapply`;
        common.goRoutePage(url);
    },
    showCancelConfirm(e) {
        const { id } = e.currentTarget.dataset;
        this.setData({
            showConfirm: true,
            cancelApplyId: id,
        });
    },
    cancelApply() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                id: this.data.cancelApplyId,
            };
            this.closeCancelfirm();
            yield cancelApply(data).finally(() => {
                this.setData({
                    cancelApplyId: null,
                });
            });
            wx.showToast({
                title: '取消成功',
                icon: 'success',
                duration: 1500,
            });
            this.getApplyRecord();
        });
    },
    closeCancelfirm() {
        this.setData({
            showConfirm: false,
            cancelApplyId: null,
        });
    },
    goToDetail(e) {
        const applyId = e.currentTarget.dataset.id;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationDetail?applyId=${applyId}`;
        common.goRoutePage(url);
    },
    goToPay(e) {
        const applyId = e.currentTarget.dataset.id;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/orderDetail?applyId=${applyId}`;
        common.goRoutePage(url);
    },
}));
