import common from '../common';
Component({
    /**
     * 组件的属性列表
     */
    externalClasses: ['my-class'],
    options: {
        multipleSlots: true,
    },
    properties: {
        title: {
            type: String,
            value: '',
        },
        url: {
            type: String,
            value: '',
        },
        gridGap: {
            type: String,
            value: '16rpx',
        },
        backgroundValue: {
            type: String,
            value: '#fff',
        },
        list: {
            type: Array,
            value: [],
        }
    },
    lifetimes: {
        detached() { },
    },
    /**
     * 组件的初始数据
     */
    data: {},
    /**
     * 组件的方法列表
     */
    methods: Object.assign(Object.assign({}, common.methods), { cardClick(e) {
            this.triggerEvent('cardClick');
            this.tapProxy(e);
        } }),
});
