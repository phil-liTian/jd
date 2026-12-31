"use strict";
// views/12/index.js
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        placeholder: {
            type: String,
            value: '请输入',
        },
        type: {
            type: String,
        },
        value: {
            type: String,
            observer(value) {
                this.setData({
                    localValue: value,
                });
            },
        },
        confirmType: {
            type: String,
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        localValue: '',
    },
    /**
     * 组件的方法列表
     */
    methods: {
        inputHandler(e) {
            const { value } = e.detail;
            this.setData({
                localValue: value,
            });
            this.triggerEvent('input', value);
        },
        confirmHandler(e) {
            const { value } = e.detail;
            this.triggerEvent('confirm', value);
        },
        blurHandler(e) {
            const { value } = e.detail;
            this.triggerEvent('blur', value);
        },
    },
});
