//基础
var base = {
    //模块
    modules: [
        /*
        一级模块ID，
        一级模块名称，
        二级模块ID，
        二级模块名称，
        是否有单独推荐位，
        图片宽度，
        图片高度，
        标题placeholder,
        描述1 placeholder，
        描述2 placeholder，
        描述3 placeholder，
        模块ID字段说明
        */
        //商户1
        {
            moduleID: 1,
            moduleName: "商户",
            subModuleID: 11,
            subModuleName: "商户详情",
            hasPrivateModule: true,
            photoWidth: 710,
            photoHeight: 360,
            title: "建议不超过15字",
            desc1: "建议不超过40字",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID:"Shop.ID",
        },
        //商户
        {
            moduleID: 1,
            moduleName: "商户",
            subModuleID: 12,
            subModuleName: "商户列表",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 200,
            title: "建议不超过15字",
            desc1: "建议不超过40字",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "Shop.ID",
        },
        //停车场2
        {
            moduleID: 2,
            moduleName: "停车场",
            subModuleID: 21,
            subModuleName: "缴费结果",
            hasPrivateModule: false,
            photoWidth: 750,
            photoHeight: 240,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID:"",
        },
        {
            moduleID: 2,
            moduleName: "停车场",
            subModuleID: 22,
            subModuleName: "停车场首页",
            hasPrivateModule: false,
            photoWidth: 750,
            photoHeight: 240,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "",
        },
        //{
        //    moduleID: 2,
        //    moduleName: "停车场",
        //    subModuleID: 23,
        //    subModuleName: "订单结果页",
        //    hasPrivateModule: false,
        //    photoWidth: 750,
        //    photoHeight: 240,
        //    title: "此项不用填，请忽略",
        //    desc1: "此项不用填，请忽略",
        //    desc2: "此项不用填，请忽略",
        //    desc3: "此项不用填，请忽略",
        //    refID: "",
        //},
        //{
        //    moduleID: 2,
        //    moduleName: "停车场",
        //    subModuleID: 24,
        //    subModuleName: "停车场首页V3",
        //    hasPrivateModule: false,
        //    photoWidth: 750,
        //    photoHeight: 240,
        //    title: "此项不用填，请忽略",
        //    desc1: "此项不用填，请忽略",
        //    desc2: "此项不用填，请忽略",
        //    desc3: "此项不用填，请忽略",
        //    refID: "",
        //},
        //团购3
        {
            moduleID: 3,
            moduleName: "团购",
            subModuleID: 31,
            subModuleName: "团购分类",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 160,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "Category.ID",
        },
        //猫管家
        {
            moduleID: 4,
            moduleName: "猫管家",
            subModuleID: 41,
            subModuleName: "扫码领券结果",
            hasPrivateModule: false,
            photoWidth: 750,
            photoHeight: 240,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "",
        },
        //餐饮
        //{
        //    moduleID: 5,
        //    moduleName: "餐饮",
        //    subModuleID: 51,
        //    subModuleName: "排号查询结果",
        //    hasPrivateModule: false,
        //    photoWidth: 750,
        //    photoHeight: 240,
        //    title: "此项不用填，请忽略",
        //    desc1: "此项不用填，请忽略",
        //    desc2: "此项不用填，请忽略",
        //    desc3: "此项不用填，请忽略",
        //    refID: "",
        //},
        //积分
        {
            moduleID: 6,
            moduleName: "积分",
            subModuleID: 61,
            subModuleName: "扫码积分成功页",
            hasPrivateModule: false,
            photoWidth: 750,
            photoHeight: 240,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "",
        },
        //积分
        {
            moduleID: 6,
            moduleName: "积分",
            subModuleID: 62,
            subModuleName: "拍照积分成功页",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 240,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "",
        },
        //优惠
        {
            moduleID: 7,
            moduleName: "优惠",
            subModuleID: 71,
            subModuleName: "优惠列表",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 200,
            title: "此项不用填，请忽略",
            desc1: "此项不用填，请忽略",
            desc2: "此项不用填，请忽略",
            desc3: "此项不用填，请忽略",
            refID: "",
        },
        //积分换礼
        {
            moduleID: 8,
            moduleName: "积分换礼",
            subModuleID: 81,
            subModuleName: "积分换礼列表",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 200,
            title: "建议不超过50个字",
            desc1: "建议不超过20个字",
            desc2: "建议不超过20个字",
            desc3: "建议不超过20个字",
            refID: "",
        },
        //直播间
     /*   {
            moduleID: 9,
            moduleName: "直播间",
            subModuleID: 91,
            subModuleName: "直播间列表",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 460,
            title: "建议不超过15个字",
            desc1: "建议不超过40个字",
            desc2: "建议不超过40个字",
            desc3: "建议不超过40个字",
            refID: "",
        },*/
        //物品租借
        {
            moduleID: 10,
            moduleName: "物品租借",
            subModuleID: 101,
            subModuleName: "租借支付结果",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 240,
            title: "建议不超过15个字",
            desc1: "建议不超过40个字",
            desc2: "建议不超过40个字",
            desc3: "建议不超过40个字",
            refID: "",
        },
        //签到首页
        {
            moduleID: 110,
            moduleName: "签到",
            subModuleID: 1101,
            subModuleName: "签到首页",
            hasPrivateModule: true,
            photoWidth: 750,
            photoHeight: 240,
            title: "建议不超过15个字",
            desc1: "建议不超过40个字",
            desc2: "建议不超过40个字",
            desc3: "建议不超过40个字",
            refID: "",
        },
    ],
    //当前模块
    cur_module: null,
    //设置当前模块
    setCurModule: function (_subModuleID) {
        base.cur_module = null;
        base.modules.forEach(function (o) {
            if (o.subModuleID == _subModuleID) {
                base.cur_module = o;
                return;
            }
        });
    },
    //获取一级模块
    getModules: function () {
        var moduleArray = [];
        base.modules.forEach(function (o) {
            if (base.checked(moduleArray, o) && o.hasPrivateModule) {
                moduleArray.push({ ID: o.moduleID, Name: o.moduleName });
            }
        });
        return moduleArray;
    },
    //获取二级模块
    getSubModules: function (moduleID) {
        var subModuleArray = [];
        base.modules.forEach(function (o) {
            if (o.moduleID == moduleID) {
                subModuleArray.push({ ID: o.subModuleID, Name: o.subModuleName });
            }
        });
        return subModuleArray;
    },
    //验证存在
    checked: function (arr, obj) {
        if (arr.length > 0){
            for (var i = 0; i < arr.length; i++) {
                if (arr[i].ID == obj.moduleID) {
                    return false;
                }
            }
        }
        return true;
    }
}