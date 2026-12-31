const parkRoute = [
  {
    //首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*\\/hotel$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\/hotel\\?))',
    path: '/HotelIndex_c/index',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //支付订单详情
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/HotelParkFee\\/FeeDetails',
    path: '/ParkFee/HotelFeeDetails_c/FeeDetails',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //缴费记录
    rule: 'mallcoo.cn\\/a\\/park(ing)?\\/\\d*\\/HotelOrder\\/List',
    path: '/HotelOrder_c/List',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //订单详情
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/HotelOrder\\/Details',
    path: '/HotelOrder_c/Details',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //支付结果
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Order\\/PayResult\\?parkType=1',
    path: '/HotelOrder_c/PayResult',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //申请开票
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/HotelInvoice\\/ApplyInvoice',
    path: '/HotelInvoice_c/ApplyInvoice',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    //发票中心 申请发票
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hotel-invoice\\/apply\\?',
    path: '/apply/index',
    auth: true,
    isNew: true,
    subpackage: 'views/hotelInvoicecenter',
  },

  {
    //申请发票成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hotel-invoice\\/applysuccess\\?',
    path: '/applysuccess/index',
    subpackage: 'views/hotelInvoicecenter',
    auth: true,
    isNew: true,
  },
  {
    //申请发票失败
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hotel-invoice\\/applyerror\\?',
    path: '/applyerror/index',
    subpackage: 'views/hotelInvoicecenter',
    auth: true,
    isNew: true,
  },
  {
    //发票列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hotel-invoice\\/list',
    path: '/list/index',
    subpackage: 'views/hotelInvoicecenter',
    auth: true,
    isNew: true,
  },
  {
    //申请发票详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hotel-invoice\\/detail',
    path: '/detail/index',
    subpackage: 'views/hotelInvoicecenter',
    auth: true,
    isNew: true,
  },
].map(n => ({
  ...n,
  meta: {
    businessSrc: 20012,
  },
}))

module.exports = parkRoute
