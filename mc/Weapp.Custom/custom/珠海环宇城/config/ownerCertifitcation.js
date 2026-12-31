const businessSrc = 20050
module.exports = [{
  /* 获得大礼包 */
  rule: '/a\\/custom\\/\\d*\\/ownerCertification/giftResult',
  path: '/ownerCertification/giftResult/index',
  auth: true,
  subpackage: 'views/user',
  isNew: true,
  meta: {
    mrk: '9ebde6',
    businessSrc: businessSrc,
  },
},
{
  /* 联系物业 */
  rule: '/a\\/custom\\/\\d*\\/ownerCertification/giftReceived',
  path: '/ownerCertification/giftReceived/index',
  auth: true,
  subpackage: 'views/user',
  isNew: true,
  meta: {
    mrk: '577b59',
  },
},
{
  /* 领大礼包 */
  rule: '/a\\/custom\\/\\d*\\/ownerCertification/toGetGift',
  path: '/ownerCertification/toGetGift/index',
  auth: true,
  subpackage: 'views/user',
  isNew: true,
  meta: {
    mrk: 'cdd982',
    businessSrc: businessSrc,
  },
},
{
  /* 选择商场 */
  rule: '/a\\/custom\\/\\d*\\/ownerCertification/selectMall',
  path: '/ownerCertification/selectMall/index',
  subpackage: 'views/user',
  isNew: true,
  meta: {
    mrk: '317d82',
    businessSrc: businessSrc,
  },
},

{
  /* 业主认证 */
  rule: '/a\\/custom\\/\\d*\\/ownerCertification/index',
  path: '/ownerCertification/index/index',
  auth: true,
  subpackage: 'views/user',
  isNew: true,
  meta: {
    mrk: '09f8df',
    businessSrc: businessSrc,
  },
}]