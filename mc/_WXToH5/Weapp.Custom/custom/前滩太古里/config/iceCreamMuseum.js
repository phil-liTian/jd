"use strict";
module.exports = [
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/index',
        // path: '/index/index',
        path: '/ticketPurchase/index',
        subpackage: 'views/iceCreamMuseum',
        isNew: true,
        meta: {
            businessSrc: 20014,
        },
    },
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/ticket-purchase',
        path: '/ticketPurchase/index',
        subpackage: 'views/iceCreamMuseum',
        isNew: true,
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制活动详情页
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/detail',
        path: '/detail/detail',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制信息确认页
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/joininfor',
        path: '/joininfor/index',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制报名记录页
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/sign-up-record',
        path: '/record/index',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制报名详情
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/sign-up-detail',
        path: '/record/detail/detail',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制支付结果
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/payresult',
        path: '/record/result/result',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
    // 定制支付结果
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/ice-cream-museum\\/changeTime',
        path: '/record/changeTime/index',
        isNew: true,
        subpackage: 'views/iceCreamMuseum',
        meta: {
            businessSrc: 20014,
        },
    },
];
