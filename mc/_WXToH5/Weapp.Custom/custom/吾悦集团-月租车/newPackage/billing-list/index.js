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
 * @LastEditTime: 2022-02-25 14:56:12
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\billing-list\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { payOrderList } from '../../extra/apis/pay/index';
import { invoicing } from '../../extra/apis/invoicing/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/billingList',
            _signid: 0,
            _tit: '申请开票',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        triggered: false,
        pageModel: {
            pageIndex: 1,
            pageSize: 8,
        },
        totalCount: 0,
        list: [],
        selOrder: null,
    },
    onLoad: function (option) {
        this.payOrderList();
    },
    onReady: function () { },
    radioChange(e) {
        const index = e.currentTarget.dataset.index;
        const list = this.data.list;
        this.setData({
            selOrder: list[index],
        });
    },
    // 触底加载
    loadMore() {
        if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
            this.payOrderList(false);
        }
    },
    // 下拉刷新
    onRefresh() {
        if (this.data.triggered)
            return;
        this.payOrderList();
    },
    payOrderList(refresh = true) {
        return __awaiter(this, void 0, void 0, function* () {
            if (refresh) {
                this.setData({
                    selOrder: null,
                });
            }
            const data = {
                pageModel: {
                    pageIndex: refresh ? 1 : this.data.pageModel.pageIndex + 1,
                    pageSize: this.data.pageModel.pageSize,
                },
                status: 1,
            };
            const res = yield payOrderList(data).finally(() => {
                this.setData({
                    triggered: false,
                });
            });
            this.setData({
                totalCount: res.totalCount,
                list: refresh ? res.data : this.data.list.concat(res.data),
                'pageModel.pageIndex': data.pageModel.pageIndex,
            });
        });
    },
    invoicing() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            if (!((_a = this.data.selOrder) === null || _a === void 0 ? void 0 : _a.id))
                return;
            const data = {
                MallID: getApp().globalData.mallId,
                orderIds: [this.data.selOrder.id],
                returnUrl: ``,
            };
            const res = yield invoicing(data);
            const url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/apply?orderno=${res.invoiceOrderNo}`;
            common.goRoutePage(url);
        });
    }
}));
