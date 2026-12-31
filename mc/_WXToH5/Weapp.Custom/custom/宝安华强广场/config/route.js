const customRoute=[
  {
    /* 业主认证 */
    rule: '/a\\/custom\\/\\d*\\/ownerAuth/index',
    path: '/ownerAuth/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'f6149e',
    },
  },
]
module.exports=customRoute
