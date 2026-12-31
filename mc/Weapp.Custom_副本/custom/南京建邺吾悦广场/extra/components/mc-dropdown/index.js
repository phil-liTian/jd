import { useChildren } from '../behaviors';
import { getRect, addUnit } from '../common/utils';
const relation = useChildren('mc-dropdown-item', function () {
    this.updateItemListData();
});
let ARRAY = [];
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
        /* 多种激活态 */
        multiple: {
            type: Boolean,
        },
        active: {
            /* @ts-ignore */
            type: [Number, null],
            value: null,
        },
        zIndex: {
            type: Number,
            value: 100,
        },
        overlay: {
            type: Boolean,
            value: true,
        },
        duration: {
            type: Number,
            value: 200,
            observer: 'updateChildrenData',
        },
        /* 方向 */
        direction: {
            type: String,
            value: 'down',
            observer: 'updateChildrenData',
        },
        closeOnClickOutside: {
            type: Boolean,
            value: true,
        },
        activeColor: {
            type: String,
            value: '#D4AD71',
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        showWrapper: false,
        showPopup: false,
        itemListData: [],
        windowHeight: 0,
        transition: true,
    },
    created() {
        const { windowHeight } = wx.getSystemInfoSync();
        this.data.windowHeight = windowHeight;
        ARRAY.push(this);
    },
    detached() {
        /* 删除 */
        ARRAY = ARRAY.filter(item => item !== this);
    },
    /**
     * 组件的方法列表
     */
    methods: {
        close() {
            // @ts-ignore
            this.children.forEach((child, index) => {
                child.toggle(index, false, { immediate: true });
            });
        },
        updateItemListData() {
            this.setData({
                // @ts-ignore
                itemListData: this.children.map(child => child.data),
            });
        },
        toggleItem(active) {
            // @ts-ignore
            this.children.forEach((item, index) => {
                const { showPopup } = item.data;
                if (index === active) {
                    item.toggle(active);
                }
                else if (showPopup) {
                    if (!item.properties.notShowPopup) {
                        item.toggle(active, false, { immediate: true });
                    }
                }
            });
        },
        getChildWrapperStyle() {
            const { zIndex, direction } = this.properties;
            return getRect(this, '.mc-dropdown-menu').then(rect => {
                const { top = 0, bottom = 0 } = rect;
                const offset = direction === 'down' ? bottom : this.data.windowHeight - top;
                let wrapperStyle = `z-index: ${zIndex};`;
                if (direction === 'down') {
                    wrapperStyle += `top: ${addUnit(offset)};`;
                }
                else {
                    wrapperStyle += `bottom: ${addUnit(offset)};`;
                }
                return wrapperStyle;
            });
        },
        onLabelTap(event) {
            const { index } = event.currentTarget.dataset;
            // @ts-ignore
            const child = this.children[index];
            /* 是排序 */
            if (child.properties.sort) {
                this.sortHandler(event);
                return;
            }
            // 关闭其他dropdown组件弹窗
            if (!child.data.disabled) {
                ARRAY.forEach(menuItem => {
                    if (menuItem && menuItem.data.closeOnClickOutside && menuItem !== this) {
                        menuItem.close();
                    }
                });
                this.toggleItem(index);
            }
        },
        sortHandler(e) {
            const { index } = e.currentTarget.dataset;
            // @ts-ignore
            const item = this.data.itemListData[index];
            const sortType = item.sortType === 'bottom' ? '' : item.sortType === 'top' ? 'bottom' : 'top';
            this.setData({
                // @ts-ignore
                [`itemListData[${index}].sortType`]: item.sortType === 'bottom' ? '' : item.sortType === 'top' ? 'bottom' : 'top',
                // @ts-ignore
                [`itemListData[${index}].sortActive`]: item.sortType !== 'bottom',
            });
            this.triggerEvent('change', {
                sortType,
                index,
            });
        },
    },
});
