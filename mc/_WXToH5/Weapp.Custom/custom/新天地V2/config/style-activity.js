
const routes = [
    {
        /*活动 首页 */
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/style-activity\\/index',
        path: '/styleTwo/index/index',
        isNew: true,
        subpackage: 'newPackage',
        "meta": {
            "businessSrc": 20000
          }
    },
    {
        /*活动 商户列表 */
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/style-activity\\/brandlist',
        path: '/styleTwo/brandlist/index',
        isNew: true,
        subpackage: 'newPackage',
        "meta": {
            "businessSrc": 20000
          }
    },
    {
        /*活动 活动列表 */
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/style-activity\\/activitys',
        path: '/styleTwo/activitys/index',
        isNew: true,
        subpackage: 'newPackage',
        "meta": {
            "businessSrc": 20000
          }
    },
    {
        /*活动 活动详情 */
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/style-activity\\/activity-detail',
        path: '/styleTwo/activity-detail/index',
        isNew: true,
        subpackage: 'newPackage',
        "meta": {
            "businessSrc": 20000
          }
    },
]

module.exports = routes