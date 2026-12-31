var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { loop } from '../../util.js';
import drawBehavior from './drawHandler';
const bgColor = 'rgba(0, 0, 0, 0.4)';
const translate = 200;
import common from '../../../extra/common.js';
Component({
    behaviors: [drawBehavior],
    /**
     * 组件的属性列表
     */
    properties: {
        getElement: {
            /* @ts-ignore */
            type: Function,
            value: () => { },
        },
        pageLoadedFinish: {
            type: Boolean,
            observer: 'init',
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        show: false,
        step: 1,
        canvas: null,
        buttonPosition: {
            x1: 0,
            y1: 0,
            x2: 0,
            y2: 0,
        },
    },
    ready() { },
    /**
     * 组件的方法列表
     */
    methods: {
        loop,
        canvasHandler(e) {
            const { x1, y1, x2, y2 } = this.data.buttonPosition;
            const { x, y } = e.detail;
            const { step } = this.data;
            const yComplete = y - (step === 1 ? 0 : translate);
            const { domain, mallId } = getApp().globalData;
            if (x >= x1 && x <= x2 && yComplete >= y1 && yComplete <= y2) {
                this.data.step += 1;
                this.render(this.data.canvas);
                if (this.data.step > 4) {
                    /* 最后一步 */
                    wx.setStorageSync('customerGuideStatus', true);
                    this.setData({
                        show: false,
                    });
                    common.goRoutePage(`https://${domain}a/custom/${mallId}/searchResult`);
                }
            }
        },
        init() {
            if (!wx.getStorageSync('customerGuideStatus')) {
                this.setData({
                    show: true,
                }, () => {
                    this.initCanvas();
                });
                return;
            }
        },
        initCanvas() {
            this.createSelectorQuery()
                .select('#guideCanvas')
                .fields({
                node: true,
                size: true,
            })
                .exec(this.setCanvas.bind(this));
        },
        setCanvas(info) {
            const { width, height, node: canvas } = info[0];
            this.data.canvas = canvas;
            const ctx = canvas.getContext('2d');
            const dpr = wx.getSystemInfoSync().pixelRatio;
            canvas.width = width * dpr;
            canvas.height = height * dpr;
            ctx.scale(dpr, dpr);
            this.data.dpr = dpr;
            this.data.canvas = canvas;
            this.render(canvas);
        },
        render(canvas) {
            setTimeout(() => {
                const { step } = this.data;
                const ctx = canvas.getContext('2d');
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                if (step === 1) {
                    this.showStep1(canvas, ctx);
                }
                else if (step === 2) {
                    wx.pageScrollTo({
                        scrollTop: translate,
                        duration: 0,
                        complete: () => {
                            this.showStep2(canvas, ctx);
                        },
                    });
                }
                else if (step === 3) {
                    wx.pageScrollTo({
                        scrollTop: translate,
                        duration: 0,
                        complete: () => {
                            this.showStep3(canvas, ctx);
                        },
                    });
                }
                else if (step === 4) {
                    this.showStep4(canvas, ctx);
                }
            }, 200);
        },
        showStep1(canvas, ctx) {
            const { width, height } = canvas;
            const { dpr } = this.data;
            ctx.fillStyle = bgColor;
            ctx.fillRect(0, 0, width, height);
            const w = width / dpr;
            Promise.all([this.searchBar({ width }, ctx), this.superSearch(ctx)]).then((res) => __awaiter(this, void 0, void 0, function* () {
                let [res1, res2] = res;
                const bottom1 = res1 === null || res1 === void 0 ? void 0 : res1.bottom;
                const top2 = res2 === null || res2 === void 0 ? void 0 : res2.top;
                const halfL = (top2 - bottom1 - 40) / 1.64;
                ctx.save();
                this.drawPoint(ctx, w / 2, bottom1 + 25, 10);
                this.drawLine(ctx, w / 2, bottom1 + 25, w / 2, bottom1 + halfL);
                ctx.textAlign = 'center';
                this.drawText(ctx, '搜索界的天花板', w / 2, bottom1 + halfL, { fontSize: 15 });
                this.drawText(ctx, '搜活动、搜礼品、搜优惠，搜你想搜...', w / 2, bottom1 + halfL + 29, { fontSize: 15 });
                this.drawGradient(ctx, w / 2, bottom1 + halfL + 40, w / 2, bottom1 + halfL + 40 + 43, ['rgba(255,255,255, 0.2)', 'rgba(255,255,255, 0.5)'], 3);
                this.drawGradient(ctx, w / 2 + 1, bottom1 + halfL + 40 + 43, 69, bottom1 + halfL + 40 + 43, ['rgba(255,255,255, 0.5)', 'rgba(255,255,255, 0.7)'], 3);
                this.drawGradient(ctx, 70, bottom1 + halfL + 40 + 43, 70, top2 - 30, ['rgba(255,255,255, 0.9)', 'rgba(255,255,255, 1)'], 3);
                this.drawPoint(ctx, 70, top2 - 25, 10);
                this.drawButton(ctx, w / 2 - 50, bottom1 + halfL + 60 + 43, 100, 40, '我知道了', 20);
                ctx.restore();
            }));
        },
        showStep2(canvas, ctx) {
            const translate = 0;
            const { width, height } = canvas;
            const { dpr } = this.data;
            const w = width / dpr;
            ctx.fillStyle = bgColor;
            ctx.fillRect(0, 0, width, height);
            this.otherSearch(ctx).then(res => {
                var _a;
                ctx.save();
                const res1 = res[1] || {};
                const res2 = res[2] || {};
                const res5 = res[5] || {};
                const { left: l1, top: t1, height: h1 } = res1;
                const { left: l2, top: t2, width: w2 } = res2;
                const { left: l5, bottom: b5, width: w5 } = res5;
                this.drawPoint(ctx, l1 - 25, t1 - translate + h1 / 2, 10);
                this.drawPoint(ctx, l2 + w2 / 2, t2 - translate - 25, 10);
                this.drawPoint(ctx, l5 + w5 / 2, b5 - translate + 25, 10);
                this.drawGradient(ctx, l1 - 25, t1 - translate + h1 / 2, l1 - 25 - 60, t1 - translate + h1 / 2, ['rgba(255,255,255, 1)', 'rgba(255,255,255, 0.7)'], 3);
                this.drawGradient(ctx, l1 - 25 - 60, t1 - translate + h1 / 2, l1 - 25 - 60, t1 - translate + h1 / 2 - 60, ['rgba(255,255,255, 0.7)', 'rgba(255,255,255, 0.1)'], 3);
                this.drawGradient(ctx, l2 + w2 / 2, t2 - translate - 25, l2 + w2 / 2, t2 - translate - 25 - 60, ['rgba(255,255,255, 1)', 'rgba(255,255,255, 0.1)'], 3);
                this.drawGradient(ctx, l5 + w5 / 2, b5 - translate + 25, l5 + w5 / 2, b5 - translate + 25 + 60, ['rgba(255,255,255, 1)', 'rgba(255,255,255, 0.1)'], 3);
                ctx.textAlign = 'center';
                this.drawText(ctx, 'Get最全服务宝典', l2 + w2 / 2, t2 - translate - 25 - 60 - 18, { fontSize: 15 });
                this.drawText(ctx, '免费遛娃攻略', l5 + w5 / 2, b5 - translate + 25 + 60 + 20, { fontSize: 15 });
                ctx.textAlign = 'left';
                this.drawText(ctx, '实景导航黑科技', l1 - 25 - 60 - 30, t1 - translate + h1 / 2 - 60 - 18, { fontSize: 15 });
                this.drawButton(ctx, w / 2 - 50, ((_a = res[5]) === null || _a === void 0 ? void 0 : _a.bottom) - translate + 30, 100, 40, '我知道了', 20);
                ctx.restore();
            });
        },
        showStep3(canvas, ctx) {
            const translate = 0;
            const { width, height } = canvas;
            const { dpr } = this.data;
            ctx.fillStyle = bgColor;
            ctx.fillRect(0, 0, width, height);
            ctx.save();
            this.viewMore(ctx).then(res => {
                const { top, width, left } = res;
                const [l, t] = [left + width / 2, top - translate - 35];
                this.drawPoint(ctx, l, t, 10);
                this.drawGradient(ctx, l, t, l, t - 60, ['rgba(255,255,255, 1)', 'rgba(255,255,255, 0.1)'], 3);
                ctx.textAlign = 'center';
                this.drawText(ctx, '解锁更多可能', l - 15, t - 70 - 5, { fontSize: 15 });
                this.drawButton(ctx, canvas.width / dpr / 2 - 50, t + 250, 100, 40, '我知道了', 20);
                ctx.restore();
            });
        },
        showStep4(canvas, ctx) {
            const { width, height } = canvas;
            const { dpr } = this.data;
            const wid = width / dpr;
            const hei = height / dpr;
            ctx.fillStyle = bgColor;
            ctx.fillRect(0, 0, width, height);
            const image = canvas.createImage();
            image.src = 'https://i1.mallcoo.cn/sp_mall/7b31b76d-acf2-4810-b3bd-d3cf0db80a61.png';
            image.onload = () => {
                ctx.save();
                const [x, y, w, h] = [(wid - 285) / 2, (hei - 300) / 2, 285, 300];
                ctx.drawImage(image, x, y, w, h);
                this.data.buttonPosition = {
                    x1: x,
                    y1: y,
                    x2: x + w,
                    y2: y + h,
                };
            };
        },
    },
});
