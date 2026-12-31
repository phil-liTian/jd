// @ts-ignore
import common from '../../../utils/common.js';
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        componentData: {
            type: Object,
            observer: 'dataChange',
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        list: [],
    },
    /**
     * 组件的方法列表
     */
    methods: {
        //跳转页面
        gotoPage(e) {
            const { url, name } = e.currentTarget.dataset;
            if (name === '邀请好友') {
                this.triggerEvent('inviteHandler');
                return;
            }
            common.goRoutePage(url);
        },
        dataChange(val) {
            var _a;
            const list = (_a = val.MenuItemList) === null || _a === void 0 ? void 0 : _a.map(n => {
                if (n.Name === '我的券包') {
                    n.icon = 'ywj-quan';
                }
                if (n.Name === '我的会员') {
                    n.icon = 'ywj-vip';
                }
                if (n.Name === '邀请记录') {
                    n.icon = 'ywj-invite';
                }
                if (n.Name === '我的酒窖') {
                    n.icon = 'ywj-jiaoc';
                }
                if (n.Name === '地址管理') {
                    n.icon = 'ywj-dizhi';
                }
                if (n.Name === '一键客服') {
                    n.icon = 'ywj-kefu';
                }
                return n;
            });
            this.setData({
                list,
            });
        },
    },
});
