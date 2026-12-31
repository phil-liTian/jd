"use strict";
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        height: {
            type: Number,
            value: 16,
        },
        pBgColro: {
            type: String,
            value: '#B2B5B7',
        },
        pColro: {
            type: String,
            value: '#C6AE86',
        },
        processCount: {
            type: Number,
            value: 0,
            observer: function () {
                this.setPercentage();
            }
        },
        process: {
            type: Number,
            value: 0,
            observer: function () {
                this.setPercentage();
            }
        },
    },
    lifetimes: {
        detached() {
        }
    },
    /**
     * 组件的初始数据
     */
    data: {
        percentage: "0%"
    },
    /**
     * 组件的方法列表
     */
    methods: {
        setPercentage() {
            let percentage;
            percentage = (this.properties.processCount && this.properties.process) ? `${(this.properties.process / this.properties.processCount * 100).toFixed(2)}%` : '0%';
            this.setData({
                percentage
            });
        }
    },
});
