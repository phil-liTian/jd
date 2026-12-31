var pyfl = require("./common/pyfl").default;
Component({
    behaviors: [],
    properties: {
        // 传入indexbar数据列表
        barList: {
            type: Array,
            value: []
        }
    },
    data: {
        indexBarList: [],
        toView: null,
        sctop: 0
    },
    lifetimes: {
        created() {

        },
        attached() {

        },
        moved() {

        },
        detached() {

        },
    },
    methods: {
        getBrands() {
            let sortMap = {};
            this.data.barList.forEach(p => {
                let k = pyfl(p.value.slice(0, 1));
                if (p.value.slice(0, 1) === "藏") k = "Z";
                var sASC = k.charCodeAt();
                if (sASC && (sASC >= 65 && sASC <= 90) || (sASC >= 97 && sASC <= 122)) {
                    k = k.toUpperCase();
                } else {
                    k = "#"
                }
                if (!sortMap[k]) {
                    sortMap[k] = [];
                }
                sortMap[k].push(p)
            })
            this.data.indexBarList = [];
            Object.keys(sortMap).sort().forEach((key, index) => {
                this.data.indexBarList.push({ id: index, sign: key, value: sortMap[key] })
            })
            this.setData({
                indexBarList: this.data.indexBarList
            })
        },
        // 点击列表中的人员
        choose(e) {
            let value = e.currentTarget.dataset.item;
            this.triggerEvent("chooseItem", value)
        },
        /**
         * 点击右侧字母
         * 这里使用的是scroll-view中的自身方法,在scroll-view中添加以下属性
         * 1、enable-back-to-top,点击标题回弹
         * 2、scroll-into-view="{{toView}}",滚动到id为toView的位置,动态设置该id即起到切换的左右
         * 3、scroll-y="true",y轴方向滚动
         * 4、scroll-with-animation="true",滚动动画
         * 注:在使用scroll-view时:必须给当前盒子设置固定的高度,否则无法生效
         */
        chooseLetter(e) {
            let currentItem = e.currentTarget.dataset.item;
            console.log(currentItem);
            this.data.barList.forEach(item => {
                if (item.sign !== currentItem.sign) {
                    this.setData({
                        toView: 'inToView' + currentItem.id //滚动条to指定view
                    })
                }
            })
        },
        // 点击回到顶部
        clickHot: function(e) {
            this.setData({
                sctop: 0
            })
        }
    },
    observers: {
        "barList": function() {
            this.getBrands();
        }
    }
});