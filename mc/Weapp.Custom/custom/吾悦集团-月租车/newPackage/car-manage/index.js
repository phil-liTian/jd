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
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getUserBindCards, unbindCard } from '../../extra/apis/card/index';
import { getParkConfig } from '../../extra/extraUtils/extraUtils';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/carManage',
            _signid: 0,
            _tit: '车主车辆管理',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        showConfirm: false,
        bindCards: [],
        parkConfig: null,
        editCardId: null,
        editCardNum: null,
    },
    onLoad: function (option) {
    },
    onShow: function () {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            this.setData({
                parkConfig: parkConfig,
            });
            this.getUserBindCards();
        });
    },
    onReady: function () { },
    getUserBindCards() {
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getUserBindCards();
            this.setData({
                bindCards: res,
            });
        });
    },
    gotoBindRoute(e) {
        const id = e.currentTarget.dataset.id;
        if (!id && this.data.bindCards.length === this.data.parkConfig.maxBindCarOwner)
            return;
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/bindLPStep1` + (id ? `?editCardId=${id}` : '');
        common.goRoutePage(url);
    },
    unBindConfirm(e) {
        const { id, cardnum } = e.currentTarget.dataset;
        this.setData({
            showConfirm: true,
            editCardId: id,
            editCardNum: cardnum,
        });
    },
    unbindCard() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                userId: common.getCookie("_uid") || "",
                id: this.data.editCardId,
            };
            this.closeConfirm();
            yield unbindCard(data).finally(() => {
                this.setData({
                    editCardId: null,
                });
            });
            this.getUserBindCards();
        });
    },
    closeConfirm() {
        this.setData({
            showConfirm: false,
            editCardId: null,
        });
    },
}));
