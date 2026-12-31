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
 * @LastEditTime: 2022-03-11 20:04:35
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\order-manage\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getApplyRecord, cancelApply } from '../../extra/apis/apply/index';
import { payOrderList, cancelPay } from '../../extra/apis/pay/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/orderManage',
            _signid: 0,
            _tit: '订单管理',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        showConfirm: false,
        triggered: false,
        pageModel: {
            pageIndex: 1,
            pageSize: 8,
        },
        totalCount: 0,
        list: [],
        cancelId: null,
        tabs: [
            {
                label: '申请单',
                id: 0,
            },
            {
                label: '支付订单',
                id: 1,
            },
        ],
        applyStatus: [
            {
                label: '全部',
                id: -2,
            },
            {
                label: '审核中',
                id: 0,
            },
            {
                label: '已完成',
                id: -3,
            },
        ],
        orderStatus: [
            {
                label: '全部',
                id: -2,
            },
            {
                label: '待支付',
                id: 0,
            },
            {
                label: '已完成',
                id: -1,
            },
        ],
        activeApplyStatus: -2,
        activeOrderStatus: -2,
        activeId: 0,
    },
    onLoad: function (option) {
    },
    onShow: function () {
        this.getList();
    },
    changeTab(e) {
        const { id, changetype } = e.currentTarget.dataset;
        this.setData({
            [changetype]: id,
        });
        this.initData();
        this.getList();
    },
    initData() {
        this.setData({
            pageModel: {
                pageIndex: 1,
                pageSize: 8,
            },
            totalCount: 0,
            list: [],
        });
    },
    // 触底加载
    loadMore() {
        if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
            this.getList(false);
        }
    },
    // 下拉刷新
    onRefresh() {
        if (this.data.triggered)
            return;
        this.getList();
    },
    getList(refresh = true) {
        this.setData({
            triggered: true,
        });
        if (this.data.activeId) {
            this.payOrderList(refresh);
        }
        else {
            this.getApplyRecord(refresh);
        }
    },
    getApplyRecord(refresh) {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                pageModel: {
                    pageIndex: refresh ? 1 : this.data.pageModel.pageIndex + 1,
                    pageSize: this.data.pageModel.pageSize,
                },
                status: this.data.activeApplyStatus,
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
    payOrderList(refresh) {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                pageModel: {
                    pageIndex: refresh ? 1 : this.data.pageModel.pageIndex + 1,
                    pageSize: this.data.pageModel.pageSize,
                },
                status: this.data.activeOrderStatus,
            };
            const res = yield payOrderList(data).finally(() => {
                this.setData({
                    triggered: false,
                });
            });
            if (Array.isArray(res.data)) {
                res.data.forEach(d => {
                    if ((d.payStatus === 0) && d.createTime) {
                        const time = 900000 - (+new Date() - +new Date(d.createTime.replace(/-/g, '/').replace(/T/g, ' ')));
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
        this.getList();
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
            cancelId: id,
        });
    },
    cancelApply() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                id: this.data.cancelId,
            };
            this.closeCancelfirm();
            if (this.data.activeId) {
                yield cancelPay(data).finally(() => {
                    this.setData({
                        cancelId: null,
                    });
                });
            }
            else {
                yield cancelApply(data).finally(() => {
                    this.setData({
                        cancelId: null,
                    });
                });
            }
            wx.showToast({
                title: '取消成功',
                icon: 'success',
                duration: 1500,
            });
            this.getList();
        });
    },
    closeCancelfirm() {
        this.setData({
            showConfirm: false,
            cancelId: null,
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
