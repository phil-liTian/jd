const vRouterData = [
  {
    "path": "/v/index/identity",
    "rule": [
      "/a/user/\\d*/login",
      "/a/passport/\\d*/login"
    ]
  },
  {
    "path": "/v/capital/withdraw/index",
    "rule": [
      "/a/withdraw/\\d*/withdraw/index"
    ]
  },
  {
    "path": "/v/capital/withdraw/list",
    "rule": [
      "/a/withdraw/\\d*/withdraw/list"
    ]
  },
  {
    "path": "/v/capital/withdraw/detail",
    "rule": [
      "/a/withdraw/\\d*/withdraw/detail"
    ]
  },
  {
    "path": "/v/capital/withdraw/confirm",
    "rule": [
      "/a/withdraw/\\d*/withdraw/confirm"
    ]
  },
  {
    "path": "/v/capital/withdraw/result",
    "rule": [
      "/a/withdraw/\\d*/withdraw/result"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/index",
    "rule": [
      "/a/mallcoopay/\\d*/check/index"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/orderDetail",
    "rule": [
      "/a/mallcoopay/\\d*/check/orderDetail"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/orderList",
    "rule": [
      "/a/mallcoopay/\\d*/check/orderList"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/orderSnapshot",
    "rule": [
      "/a/mallcoopay/\\d*/check/orderSnapshot"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/paymentResult",
    "rule": [
      "/a/mallcoopay/\\d*/check/paymentResult"
    ]
  },
  {
    "path": "/v/capital/mallcoopay/error",
    "rule": [
      "/a/mallcoopay/\\d*/check/error"
    ]
  },
  {
    "path": "/v/cinema/home/selectMovie",
    "rule": [
      "/a/cinema/\\d*/home/selectMovie"
    ]
  },
  {
    "path": "/v/cinema/home/detail",
    "rule": [
      "/a/cinema/\\d*/home/detail"
    ]
  },
  {
    "path": "/v/cinema/home/seat",
    "rule": [
      "/a/cinema/\\d*/home/seat"
    ]
  },
  {
    "path": "/v/cinema/home/orderpay",
    "rule": [
      "/a/cinema/\\d*/home/orderpay"
    ]
  },
  {
    "path": "/v/cinema/home/payresult",
    "rule": [
      "/a/cinema/\\d*/home/payresult"
    ]
  },
  {
    "path": "/v/cinema/order/list",
    "rule": [
      "/a/cinema/\\d*/order/list"
    ]
  },
  {
    "path": "/v/cinema/order/detail",
    "rule": [
      "/a/cinema/\\d*/order/detail"
    ]
  },
  {
    "path": "/v/coupon/mycoupon/index",
    "rule": [
      "/a/coupon/\\d*",
      "/a/coupon/\\d*/mycoupon/index"
    ]
  },
  {
    "path": "/v/coupon/mycoupon/details",
    "rule": [
      "/a/coupon/\\d*/mycoupon/details"
    ]
  },
  {
    "path": "/v/coupon/mycoupon/couponReceive",
    "rule": [
      "/a/coupon/\\d*/donation/receive"
    ]
  },
  {
    "path": "/v/coupon/couponCenter/home",
    "rule": [
      "/a/cougethub/\\d*/home"
    ]
  },
  {
    "path": "/v/coupon/mycoupon/getCouponListResult",
    "rule": [
      "/a/coupon/\\d*/mycoupon/getCouponListResult",
      "/a/catcoupon/\\d*/mycoupon/getCouponListResult"
    ]
  },
  {
    "path": "/v/coupon/mycoupon/getCouponList",
    "rule": [
      "/a/coupon/\\d*/mycoupon/getCouponList",
      "/a/catcoupon/\\d*/mycoupon/getCouponList"
    ]
  },
  {
    "path": "/v/general/comingsoon/comingsoon",
    "rule": [
      "/a/home/\\d*/other/Comingsoon"
    ]
  },
  {
    "path": "/v/general/businesscircle/index",
    "rule": [
      "/a/home/\\d*/general/wxBusinessCircle",
      "/a/home/\\d*/general/businessCircle"
    ]
  },
  {
    "path": "/v/general/mallplugin/index",
    "rule": [
      "/a/home/\\d*/general/mallPlugin"
    ]
  },
  {
    "path": "/v/general/wecom/code",
    "rule": [
      "/a/general/\\d*/wecom/code"
    ]
  },
  {
    "path": "/v/general/wecom/oauth",
    "rule": [
      "/a/general/\\d*/wecom/oauth"
    ]
  },
  {
    "path": "/v/home/index/index",
    "rule": [
      "/a/home/\\d*"
    ]
  },
  {
    "path": "/v/home/custom/index",
    "rule": [
      "/a/custom/\\d*/index",
      "/a/view/\\d*/page/index"
    ]
  },
  {
    "path": "/v/home/user/index",
    "rule": [
      "/a/user/\\d*/center"
    ]
  },
  {
    "path": "/v/home/shopping/index",
    "rule": [
      "/a/shopping/\\d*",
      "/a/shopping/\\d*/home"
    ]
  },
  {
    "path": "/v/home/chooseMall/index",
    "rule": [
      "/a/home/\\d*\\/chooseMall/index"
    ]
  },
  {
    "path": "/v/home/Feedback/List",
    "rule": [
      "/a/home/\\d*/Feedback/List"
    ]
  },
  {
    "path": "/v/home/mall/introduction/index",
    "rule": [
      "/a/home/\\d*/mall/introduction"
    ]
  },
  {
    "path": "/v/home/mall/about/index",
    "rule": [
      "/a/home/\\d*/mall/about"
    ]
  },
  {
    "path": "/v/invoicecenter/list",
    "rule": [
      "/a/invoicecenter/\\d*/invoice/list"
    ]
  },
  {
    "path": "/v/invoicecenter/applysuccess",
    "rule": [
      "/a/invoicecenter/\\d*/invoice/applysuccess"
    ]
  },
  {
    "path": "/v/invoicecenter/applyerror",
    "rule": [
      "/a/invoicecenter/\\d*/invoice/applyerror"
    ]
  },
  {
    "path": "/v/invoicecenter/detail",
    "rule": [
      "/a/invoicecenter/\\d*/invoice/detail"
    ]
  },
  {
    "path": "/v/invoicecenter/apply",
    "rule": [
      "/a/invoicecenter/\\d*/invoice/apply"
    ]
  },
  {
    "path": "/v/lipstickmachine/index/index",
    "rule": [
      "/a/lipstickmachine/\\d*/index/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/winninglist/index",
    "rule": [
      "/a/lipstickmachine/\\d*/winninglist/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/winningrecord/index",
    "rule": [
      "/a/lipstickmachine/\\d*/winningrecord/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/webview/index",
    "rule": [
      "/a/lipstickmachine/\\d*/webview/index",
      "/a/game"
    ]
  },
  {
    "path": "/v/lipstickmachine/logistics/index",
    "rule": [
      "/a/lipstickmachine/\\d*/logistics/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/pyj/index/index",
    "rule": [
      "/a/sample/\\d*/index/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/pyj/detail/index",
    "rule": [
      "/a/sample/\\d*/detail/index"
    ]
  },
  {
    "path": "/v/lipstickmachine/pyj/record/index",
    "rule": [
      "/a/sample/\\d*/record/index"
    ]
  },
  {
    "path": "/v/lottery/list/index",
    "rule": [
      "/a/fun/\\d*/lottery/List"
    ]
  },
  {
    "path": "/v/lottery/detail/index",
    "rule": [
      "/a/fun/\\d*/lottery/detail"
    ]
  },
  {
    "path": "/v/lottery/mylottery/index",
    "rule": [
      "/a/fun/\\d*/lottery/mylottery"
    ]
  },
  {
    "path": "/v/lottery/prize/index",
    "rule": [
      "/a/fun/\\d*/lottery/prize"
    ]
  },
  {
    "path": "/v/lottery/rechargeInfo/index",
    "rule": [
      "/a/fun/\\d*/lottery/rechargeInfo"
    ]
  },
  {
    "path": "/v/marketing/activity/list",
    "rule": [
      "/a/hui/\\d*/promotion/list.*(\\?|&)t=1"
    ]
  },
  {
    "path": "/v/marketing/activity/detail",
    "rule": [
      "/a/hui/\\d*/activity/detailV2"
    ]
  },
  {
    "path": "/v/marketing/activity/join",
    "rule": [
      "/a/hui/\\d*/activity/DateChoice"
    ]
  },
  {
    "path": "/v/marketing/activity/signup",
    "rule": [
      "/a/hui/\\d*/activity/signupV2"
    ]
  },
  {
    "path": "/v/marketing/activity/record/index",
    "rule": [
      "/a/hui/\\d*/activity/SignUpRecord"
    ]
  },
  {
    "path": "/v/marketing/activity/record/invoice",
    "rule": [
      "/a/hui/\\d*/activity/invoice"
    ]
  },
  {
    "path": "/v/marketing/activity/record/detail",
    "rule": [
      "/a/hui/\\d*/activity/SignUpDetail"
    ]
  },
  {
    "path": "/v/marketing/activity/record/result",
    "rule": [
      "/a/hui/\\d*/activity/payresult"
    ]
  },
  {
    "path": "/v/marketing/tuan/index",
    "rule": [
      "/a/tuan/\\d*/tuan/index"
    ]
  },
  {
    "path": "/v/marketing/tuan/detail",
    "rule": [
      "/a/tuan/\\d*/tuan/detail"
    ]
  },
  {
    "path": "/v/marketing/tuan/order/create",
    "rule": [
      "/a/tuan/\\d*/order/create"
    ]
  },
  {
    "path": "/v/marketing/tuan/order/index",
    "rule": [
      "/a/tuan/\\d*/order/index"
    ]
  },
  {
    "path": "/v/marketing/tuan/order/detail",
    "rule": [
      "/a/tuan/\\d*/order/detail"
    ]
  },
  {
    "path": "/v/marketing/tuan/order/tuandetail",
    "rule": [
      "/a/tuan/\\d*/order/TuanDetail"
    ]
  },
  {
    "path": "/v/marketing/tuan/order/payresult",
    "rule": [
      "/a/tuan/\\d*/order/payresult"
    ]
  },
  {
    "path": "/v/marketing/tuan/refund/apply",
    "rule": [
      "/a/tuan/\\d*/Refund/Apply"
    ]
  },
  {
    "path": "/v/marketing/tuan/refund/detail",
    "rule": [
      "/a/tuan/\\d*/Refund/ApplyDetail"
    ]
  },
  {
    "path": "/v/marketing/promotion/index",
    "rule": [
      "/a/hui/\\d*/promotion/index"
    ]
  },
  {
    "path": "/v/marketing/promotion/list",
    "rule": [
      "/a/hui/\\d*/promotion/list.*(\\?|&)t=2"
    ]
  },
  {
    "path": "/v/marketing/promotion/detail",
    "rule": [
      "/a/hui/\\d*/promotion/detail"
    ]
  },
  {
    "path": "/v/marketing/promotion/couponRecords",
    "rule": [
      "/a/hui/\\d*/promotion/prizelist"
    ]
  },
  {
    "path": "/v/marketing/gift/index",
    "rule": [
      "/a/gift/\\d*",
      "/a/gift/\\d*/list"
    ]
  },
  {
    "path": "/v/marketing/gift/detail",
    "rule": [
      "/a/gift/\\d*/detail"
    ]
  },
  {
    "path": "/v/marketing/gift/confirm",
    "rule": [
      "/a/gift/\\d*/Exchange"
    ]
  },
  {
    "path": "/v/marketing/gift/order/detail",
    "rule": [
      "/a/gift/\\d*/recorddetail"
    ]
  },
  {
    "path": "/v/marketing/gift/order/list",
    "rule": [
      "/a/gift/\\d*/record"
    ]
  },
  {
    "path": "/v/marketing/gift/address/addindex",
    "rule": [
      "/a/user/\\d*/ShippingAddressSelect"
    ]
  },
  {
    "path": "/v/marketing/gift/address/manageindex",
    "rule": [
      "/a/user/\\d*/ShippingAddressList"
    ]
  },
  {
    "path": "/v/marketing/gift/address/fillindex",
    "rule": [
      "/a/user/\\d*/ShippingAddressSubmit"
    ]
  },
  {
    "path": "/v/marketing/gift/result",
    "rule": [
      "/a/gift/\\d*/result"
    ]
  },
  {
    "path": "/v/marketing/gift/redeemcode/index",
    "rule": [
      "/a/gift/\\d*/RedeemCode/index"
    ]
  },
  {
    "path": "/v/marketing/gift/redeemcode/list",
    "rule": [
      "/a/gift/\\d*/RedeemCode/list"
    ]
  },
  {
    "path": "/v/marketing/article/index",
    "rule": [
      "/a/content/\\d*/category/List"
    ]
  },
  {
    "path": "/v/marketing/article/classify_index",
    "rule": [
      "/a/content/\\d*/article/List"
    ]
  },
  {
    "path": "/v/marketing/article/classify_detail",
    "rule": [
      "/a/content/\\d*/article/detail"
    ]
  },
  {
    "path": "/v/marketing/article/commentlist",
    "rule": [
      "/a/content/\\d*/comment/detail"
    ]
  },
  {
    "path": "/v/marketing/article/comment",
    "rule": [
      "/a/content/\\d*/comment/publish"
    ]
  },
  {
    "path": "/v/marketing/invitereward/index",
    "rule": [
      "/a/custom/\\d*/invite/index"
    ]
  },
  {
    "path": "/v/marketing/invitereward/inviterecord",
    "rule": [
      "/a/custom/\\d*/invite/record"
    ]
  },
  {
    "path": "/v/marketing/invitereward/rewardlist",
    "rule": [
      "/a/custom/\\d*/invite/reward"
    ]
  },
  {
    "path": "/v/marketing/invitereward/poster",
    "rule": [
      "/a/custom/\\d*/invite/poster"
    ]
  },
  {
    "path": "/v/marketing/giftbag/index",
    "rule": [
      "/a/giftbag/\\d*/giftbag/index"
    ]
  },
  {
    "path": "/v/marketing/giftbag/order",
    "rule": [
      "/a/giftbag/\\d*/giftbag/order"
    ]
  },
  {
    "path": "/v/marketing/giftbag/detail",
    "rule": [
      "/a/giftbag/\\d*/giftbag/detail"
    ]
  },
  {
    "path": "/v/marketing/giftbag/payresult",
    "rule": [
      "/a/giftbag/\\d*/giftbag/payresult"
    ]
  },
  {
    "path": "/v/park/index/index",
    "rule": [
      "/a/parking/\\d*",
      "/a/parking/\\d*/home/index",
      "/a/parking/\\d*/Home_Index",
      "/a/parking/\\d*/home",
      "/a/parking/\\d*/ParkFee/PayByPlate",
      "/a/park/\\d*/park/list",
      "/a/park/\\d*/Park/Details"
    ]
  },
  {
    "path": "/v/park/parkFee/payByBarcode",
    "rule": [
      "/a/parking/\\d*/ParkFee/PayByBarcode"
    ]
  },
  {
    "path": "/v/park/parkFee/feeDetails",
    "rule": [
      "/a/parking/\\d*/ParkFee/FeeDetails"
    ]
  },
  {
    "path": "/v/park/parkFee/feeSnapShot",
    "rule": [
      "/a/parking/\\d*/ParkFee/FeeSnapShot"
    ]
  },
  {
    "path": "/v/park/home/feeDetails",
    "rule": [
      "/a/parking/\\d*/Home/FeeDetails"
    ]
  },
  {
    "path": "/v/park/error/error",
    "rule": [
      "/a/parking/\\d*/Error/Error"
    ]
  },
  {
    "path": "/v/park/bindCar/bindCarManage",
    "rule": [
      "/a/parking/\\d*/BindCar/BindCarManage"
    ]
  },
  {
    "path": "/v/park/bindCar/addBindCar",
    "rule": [
      "/a/parking/\\d*/BindCar/AddBindCar"
    ]
  },
  {
    "path": "/v/park/bindCar/bindPayer",
    "rule": [
      "/a/parking/\\d*/BindCar/bindPayer"
    ]
  },
  {
    "path": "/v/park/order/list",
    "rule": [
      "/a/parking/\\d*/Order/List",
      "/a/park/\\d*/Order/List"
    ]
  },
  {
    "path": "/v/park/order/payResult",
    "rule": [
      "/a/parking/\\d*/Order/PayResult"
    ]
  },
  {
    "path": "/v/park/order/details",
    "rule": [
      "/a/parking/\\d*/Order/Details"
    ]
  },
  {
    "path": "/v/park/invoice/applyInvoice",
    "rule": [
      "/a/parking/\\d*/Invoice/ApplyInvoice"
    ]
  },
  {
    "path": "/v/park/park/findCar",
    "rule": [
      "/a/parking/\\d*/Park/FindCar"
    ]
  },
  {
    "path": "/v/park/peaceCode/index",
    "rule": [
      "/a/parking/\\d*/peaceCode/index",
      "/a/park/\\d*/peaceCode/index"
    ]
  },
  {
    "path": "/v/park/peaceCode/applyInvoice",
    "rule": [
      "/a/parking/\\d*/peaceCode/applyInvoice",
      "/a/park/\\d*/peaceCode/applyInvoice"
    ]
  },
  {
    "path": "/v/park/aibee/findCar",
    "rule": [
      "/a/parking/\\d*/aibee/findCar"
    ]
  },
  {
    "path": "/v/payment/detail",
    "rule": [
      "/a/pay/\\d*/Pay/PayOrder"
    ]
  },
  {
    "path": "/v/payment/refund",
    "rule": [
      "/a/pay/\\d*/pay/refunddetail"
    ]
  },
  {
    "path": "/v/sample/index/H5",
    "rule": [
      "/a/sample/\\d*/index/H5"
    ]
  },
  {
    "path": "/v/shop/index/index",
    "rule": [
      "/a/home/\\d*/shop/list"
    ]
  },
  {
    "path": "/v/shop/detail/detail",
    "rule": [
      "/a/home/\\d*/shop/detail"
    ]
  },
  {
    "path": "/v/shop/commentlist/list",
    "rule": [
      "/a/home/\\d*/Comment/List"
    ]
  },
  {
    "path": "/v/shop/addcomment/add",
    "rule": [
      "/a/home/\\d*/Comment/Add"
    ]
  },
  {
    "path": "/v/shop/FavouriteList/FavouriteList",
    "rule": [
      "/a/home/\\d*/Shop/FavouriteList"
    ]
  },
  {
    "path": "/v/shopping/detail/detail",
    "rule": [
      "/a/shopping/\\d*/product/detail"
    ]
  },
  {
    "path": "/v/shopping/order/confirm",
    "rule": [
      "/a/shopping/\\d*/order/confirm"
    ]
  },
  {
    "path": "/v/shopping/order/list",
    "rule": [
      "/a/shopping/\\d*/order/list"
    ]
  },
  {
    "path": "/v/shopping/order/detail",
    "rule": [
      "/a/shopping/\\d*/order/detail"
    ]
  },
  {
    "path": "/v/shopping/order/payresult",
    "rule": [
      "/a/shopping/\\d*/order/payresult"
    ]
  },
  {
    "path": "/v/shopping/order/applyrefunddetail",
    "rule": [
      "/a/shopping/\\d*/order/applyrefunddetail"
    ]
  },
  {
    "path": "/v/shopping/order/applyrefund",
    "rule": [
      "/a/shopping/\\d*/order/applyrefund"
    ]
  },
  {
    "path": "/v/shopping/address/manage",
    "rule": [
      "/a/shopping/\\d*/user/useraddresslist"
    ]
  },
  {
    "path": "/v/shopping/address/add",
    "rule": [
      "/a/shopping/\\d*/user/useraddress"
    ]
  },
  {
    "path": "/v/shopping/order/logistics",
    "rule": [
      "/a/shopping/\\d*/Express/ExpressList"
    ]
  },
  {
    "path": "/v/shopping/shoplist",
    "rule": [
      "/a/shopping/\\d*/product/shoplist"
    ]
  },
  {
    "path": "/v/shopping/chosenlist",
    "rule": [
      "/a/shopping/\\d*/chosen/list"
    ]
  },
  {
    "path": "/v/shopping/shoppingcart",
    "rule": [
      "/a/shopping/\\d*/user/shoppingcart"
    ]
  },
  {
    "path": "/v/shopping/commentlist",
    "rule": [
      "/a/shopping/\\d*/product/commentlist"
    ]
  },
  {
    "path": "/v/shopping/commentadd",
    "rule": [
      "/a/shopping/\\d*/product/commentadd"
    ]
  },
  {
    "path": "/v/shopping/searchresult",
    "rule": [
      "/a/shopping/\\d*/searchresult/list"
    ]
  },
  {
    "path": "/v/shopping/search",
    "rule": [
      "/a/shopping/\\d*/product/search"
    ]
  },
  {
    "path": "/v/shopping/strike/grouplist",
    "rule": [
      "/a/shopping/\\d*/seckill/aggregation"
    ]
  },
  {
    "path": "/v/shopping/strike/shoplist",
    "rule": [
      "/a/shopping/\\d*/seckill/activity"
    ]
  },
  {
    "path": "/v/shopping/pintuan/productlist",
    "rule": [
      "/a/shopping/\\d*/pintuan/activity",
      "/a/shopping/\\d*/userDistribution/activity"
    ]
  },
  {
    "path": "/v/shopping/pintuan/activelist",
    "rule": [
      "/a/shopping/\\d*/pintuan/aggregation",
      "/a/shopping/\\d*/userDistribution/list"
    ]
  },
  {
    "path": "/v/shopping/disIncome",
    "rule": [
      "/a/shopping/\\d*/user/disIncome"
    ]
  },
  {
    "path": "/v/shopping/categorylist",
    "rule": [
      "/a/shopping/\\d*/product/categorylist"
    ]
  },
  {
    "path": "/v/shopping/productlist",
    "rule": [
      "/a/shopping/\\d*/product/list"
    ]
  },
  {
    "path": "/v/shopping/shopqulification",
    "rule": [
      "/a/shopping/\\d*/shopqulification/index"
    ]
  },
  {
    "path": "/v/shopping/shareproductlist",
    "rule": [
      "/a/shopping/\\d*/shareproductlist"
    ]
  },
  {
    "path": "/v/storedCard/index/index",
    "rule": [
      "/a/storedCard/\\d*/index"
    ]
  },
  {
    "path": "/v/storedCard/buy/index",
    "rule": [
      "/a/storedCard/\\d*/buy"
    ]
  },
  {
    "path": "/v/storedCard/storedlist/index",
    "rule": [
      "/a/storedCard/\\d*/storedlist"
    ]
  },
  {
    "path": "/v/storedCard/mywallet/index",
    "rule": [
      "/a/storedCard/\\d*/mywallet"
    ]
  },
  {
    "path": "/v/storedCard/order/index",
    "rule": [
      "/a/storedCard/\\d*/order"
    ]
  },
  {
    "path": "/v/storedCard/consumeRecord/index",
    "rule": [
      "/a/storedCard/\\d*/consumerecord"
    ]
  },
  {
    "path": "/v/storedCard/transferRecord/index",
    "rule": [
      "/a/storedCard/\\d*/transferrecord"
    ]
  },
  {
    "path": "/v/storedCard/cardTransfer/index",
    "rule": [
      "/a/storedCard/\\d*/cardTransfer"
    ]
  },
  {
    "path": "/v/storedCard/payresult/result",
    "rule": [
      "/a/prevaluecard/\\d*/order/payresult"
    ]
  },
  {
    "path": "/v/user/point/index/index",
    "rule": [
      "/a/custom/\\d*/point/index"
    ]
  },
  {
    "path": "/v/user/point/list/index",
    "rule": [
      "/a/user/\\d*/point/list"
    ]
  },
  {
    "path": "/v/user/point/detail/index",
    "rule": [
      "/a/user/\\d*/point/listDetails"
    ]
  },
  {
    "path": "/v/user/point/pointobtain/index",
    "rule": [
      "/a/p/\\d*/"
    ]
  },
  {
    "path": "/v/user/right/privilege/index",
    "rule": [
      "/a/user/\\d*/Right/Privilege"
    ]
  },
  {
    "path": "/v/user/right/privilege/detail",
    "rule": [
      "/a/user/\\d*/Rightdetail/PrivilegeDetail"
    ]
  },
  {
    "path": "/v/user/right/privilege/raiders",
    "rule": [
      "/a/user/\\d*/Right/Raiders"
    ]
  },
  {
    "path": "/v/user/info/index",
    "rule": [
      "/a/user/\\d*/info"
    ]
  },
  {
    "path": "/v/user/nickname/index",
    "rule": [
      "/a/user/\\d*/nickname"
    ]
  },
  {
    "path": "/v/user/password/index",
    "rule": [
      "/a/user/\\d*/password"
    ]
  },
  {
    "path": "/v/user/passwordrest/index",
    "rule": [
      "/a/user/\\d*/passwordForget",
      "/a/user/\\d*/passwordrest"
    ]
  },
  {
    "path": "/v/user/cardinfo/index",
    "rule": [
      "/a/user/\\d*/cardinfo"
    ]
  },
  {
    "path": "/v/user/checkin/list/index",
    "rule": [
      "/a/user/\\d*/checkin/List"
    ]
  },
  {
    "path": "/v/user/checkin/rule/index",
    "rule": [
      "/a/user/\\d*/checkin/rule"
    ]
  },
  {
    "path": "/v/user/checkin/index/index",
    "rule": [
      "/a/user/\\d*/checkin/detail"
    ]
  },
  {
    "path": "/v/user/message/index/index",
    "rule": [
      "/a/user/\\d*/Notice/List"
    ]
  },
  {
    "path": "/v/user/selfintegralguide/index",
    "rule": [
      "/a/user/\\d*/selfintegralguide"
    ]
  },
  {
    "path": "/v/user/selfintegralok/index",
    "rule": [
      "/a/user/\\d*/selfintegralok"
    ]
  },
  {
    "path": "/v/user/selfintegral/index",
    "rule": [
      "/a/user/\\d*/selfintegral"
    ]
  },
  {
    "path": "/v/user/applyrecord/index",
    "rule": [
      "/a/user/\\d*/applyrecords"
    ]
  },
  {
    "path": "/v/user/applyrecorddetals/index",
    "rule": [
      "/a/user/\\d*/applyrecorddetals"
    ]
  },
  {
    "path": "/v/user/userinfosubmit/index",
    "rule": [
      "/a/user/\\d*/userinfosubmit"
    ]
  },
  {
    "path": "/v/user/useragreement/index",
    "rule": [
      "/a/user/\\d*/Register\\?#p=agreement"
    ]
  },
  {
    "path": "/v/user/obc/index",
    "rule": [
      "/a/user/\\d*/obc"
    ]
  },
  {
    "path": "/v/user/obc/changecard",
    "rule": [
      "/a/user/\\d*/changecard"
    ]
  },
  {
    "path": "/v/user/obc/success",
    "rule": [
      "/a/user/\\d*/success"
    ]
  },
  {
    "path": "/v/user/obc/password",
    "rule": [
      "/a/user/\\d*/password"
    ]
  },
  {
    "path": "/v/user/payvip/index",
    "rule": [
      "/a/vip/\\d*"
    ]
  },
  {
    "path": "/v/user/payvip/order",
    "rule": [
      "/a/vip/\\d*/order/confirm"
    ]
  },
  {
    "path": "/v/user/payvip/payresult",
    "rule": [
      "/a/vip/\\d*/order/payresult"
    ]
  },
  {
    "path": "/v/user/payvip/privilegerecordlist",
    "rule": [
      "/a/vip/\\d*/privilege/recordlist"
    ]
  },
  {
    "path": "/v/user/payvip/privilegedetail",
    "rule": [
      "/a/vip/\\d*/privilege/detail"
    ]
  },
  {
    "path": "/v/user/payvip/redeemcode",
    "rule": [
      "/a/vip/\\d*/redeemcode"
    ]
  },
  {
    "path": "/v/user/service/list/index",
    "rule": [
      "/a/content/\\d*/service/list"
    ]
  },
  {
    "path": "/v/user/service/detail/index",
    "rule": [
      "/a/content/\\d*/service/detail"
    ]
  },
  {
    "path": "/v/user/changemobile",
    "rule": [
      "/a/user/\\d*/changemobile"
    ]
  },
  {
    "path": "/v/user/bindmobile",
    "rule": [
      "/a/user/\\d*/bindmobile"
    ]
  },
  {
    "path": "/v/user/medal/blacklist/index",
    "rule": [
      "/a/medal/\\d*/IsBlack"
    ]
  },
  {
    "path": "/v/user/medal/center/index",
    "rule": [
      "/a/medal/\\d*/MissionList"
    ]
  },
  {
    "path": "/v/user/medal/detail/index",
    "rule": [
      "/a/medal/\\d*/MedalDetail"
    ]
  },
  {
    "path": "/v/user/medal/wall/index",
    "rule": [
      "/a/medal/\\d*/MedalList"
    ]
  }
]

// 转化 v => a
const conversionVToAUrl = (url) => {
  const { domain, mallId } = getApp().globalData
  let vUrl = url
  if (vUrl.startsWith('//')) {
    vUrl = `https:${url}`
  }
  if (vUrl.startsWith(`${domain}v`)) {
    const item = vRouterData.find(item => new RegExp(item.path, 'ig').test(url))
    if (item) {
      let params = ''
      if (url.indexOf('?') > -1) {
        params = `${url.slice(url.indexOf('?'))}`
      }
      return domain + item.rule[0].replace(/^\//, '').replace('\\d*', mallId).replace(/\..*/g, '') + params
    }
  }
  return url
}

module.exports = {
  conversionVToAUrl,
}