const customRoute = [
    // 上港邮轮订单查询页
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sgylc\\/ylOrderSearch',
        path: '/orderSearch/index',
        subpackage: 'views/yl',
        isNew: true,
        auth: false,
        meta: {
          businessSrc: 20000,
          mrk: '1a4041',
        },
    },
    // 上港邮轮登船凭证
    {
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sgylc\\/ylOrderDetail',
        path: '/orderDetail/index',
        subpackage: 'views/yl',
        isNew: true,
        auth: false,
        meta: {
          businessSrc: 20000,
          mrk: '0d93c8',
        },
    },
]
module.exports = customRoute
