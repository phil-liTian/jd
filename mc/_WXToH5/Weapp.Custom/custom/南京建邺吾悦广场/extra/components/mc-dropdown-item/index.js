// views/12/index.js
import { useParent } from '../behaviors';
const relation = useParent('mc-dropdown', function () {
    this.updateDataFromParent();
});
Component({
    behaviors: [relation.behavior],
    relations: relation.relations,
    /**
     * 组件的属性列表
     */
    properties: {
        label: {
            type: String,
        },
        active: {
            type: Boolean,
            value: false,
            observer(value) {
                this.setData({
                    localActive: value,
                });
            },
        },
        activeTitle: {
            type: String,
            observer(value) {
                this.setData({
                    localActiveTitle: value,
                });
            },
        },
        notShowPopup: {
            type: Boolean,
            value: false,
            observer(value) {
                this.setData({
                    localNotShowPopup: value,
                });
            },
        },
        value: {
            type: null,
            observer: 'rerender',
        },
        options: {
            type: Array,
            value: [],
            observer: 'rerender',
        },
        sort: {
            type: Boolean,
            observer(value) {
                this.setData({
                    localSort: value,
                });
            },
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        localSort: false,
        showWrapper: false,
        showPopup: false,
        transition: true,
    },
    /**
     * 组件的方法列表
     */
    methods: {
        onOpen() {
            this.triggerEvent('open');
        },
        onOpened() {
            this.triggerEvent('opened');
        },
        onClose() {
            this.triggerEvent('close');
        },
        onClosed() {
            this.triggerEvent('closed');
            this.setData({ showWrapper: false });
        },
        rerender() {
            wx.nextTick(() => {
                var _a;
                // @ts-ignore
                (_a = this.parent) === null || _a === void 0 ? void 0 : _a.updateItemListData();
            });
        },
        updateDataFromParent() {
            // @ts-ignore
            if (this.parent) {
                // @ts-ignore
                const { overlay, duration, direction } = this.parent.properties;
                this.setData({
                    overlay,
                    duration,
                    direction,
                });
            }
        },
        toggle(index, show, options = {}) {
            var _a;
            const { showPopup } = this.data;
            if (typeof show !== 'boolean') {
                show = !showPopup;
            }
            if (show === showPopup) {
                return;
            }
            this.setData({
                transition: !options.immediate,
                showPopup: show,
            });
            this.triggerEvent('show', {
                show,
                index,
            });
            if (show) {
                // @ts-ignore
                (_a = this.parent) === null || _a === void 0 ? void 0 : _a.getChildWrapperStyle().then((wrapperStyle) => {
                    this.setData({ wrapperStyle, showWrapper: true });
                    this.rerender();
                });
            }
            else {
                this.rerender();
            }
        },
    },
});
