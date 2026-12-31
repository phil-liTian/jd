import checkPermission from '@/utils/permission'
import dayjs from 'dayjs'
const waitHandleList = ref<any>([
  { key: 'OrderWaitAccept', value: [], count: 0 },
  { key: 'OrderWaitDelivery', value: [], count: 0 },
  { key: 'CustomerServiceOrder', value: [], count: 0 },
  { key: 'GoodsAbandon', value: [], count: 0 },
  { key: 'GoodsWaitAdult', value: [], count: 0 },
  { key: 'OAMNoticeList', value: [], count: 0 },
])
export const waitListGet = async () => {
  for (var listIndex in waitHandleList.value) {
    waitHandleList.value[listIndex].value = []
  }
  //包含电商订单/商品管理 以及OA里面的消息 设计权限调用
  try {
    // const result = Promise.all([getOrderWaitAccept(), getOrderWaitDelivery(), getCustomerServiceOrder(), getGoodsAbandon(), getGoodsWaitAdult(), GetNoticeList()])
    await getOrderWaitAccept()
    await getOrderWaitDelivery()
    await getCustomerServiceOrder()
    await getGoodsAbandon()
    await getGoodsWaitAdult()
    await GetNoticeList()
    let totalCount = 0
    let totalData: any = []
    for (var listIndex in waitHandleList.value) {
      totalData = totalData.concat(waitHandleList.value[listIndex].value)
      totalCount += waitHandleList.value[listIndex].count
    }
    return { totalCount, totalData }
  } catch (error) {
    throw error
  }
}
//订单待受理
const getOrderWaitAccept = async () => {
  if (useUserStore().sid === '0' || !checkPermission('Shop_Order_Manage')) return
  const res: any = await getShoppingOrderListApi({ ShopID: useUserStore().sid, MallID: useUserStore().mid, Status: 2, ReturnStatus: 4, PageIndex: 1, PageSize: 1000, Platform: 2 })
  if (res?.Code == 1) {
    const orders = res.Data.OrderRoots
    orders?.forEach((order: any) => {
      let orderObj = order.OrderDetails.reduce(
        (acc: any, obj: any) => {
          return {
            orderCount: acc.orderCount + (obj.Quantity || 0),
            oderPropertys: acc.oderPropertys + obj.PropertyValueNames + ';',
          }
        },
        { orderCount: 0, oderPropertys: '' }
      )
      let deliverStr = order.Order.DeliverType == 2 ? '待受理' : order.Order.DeliverType == 1 ? (order.IsShowStockup ? '待备货' : '确认提货') : ''
      waitHandleList.value[0].value.push({
        LinkUrl: `${config.local}/m/butler/shopping/order/detail?orderid=${order.Order.ID}`,
        HeaderList: [
          {
            KeyStyle: 'background-color:#577CCF',
            Key: '电商-待受理订单',
            Value: dayjs(order.Order.PayTime).format('YYYY-MM-DD HH:mm'),
          },
        ],
        ContentList: [
          {
            Key: order.OrderDetails[0].ProductName,
            KeyStyle: 'font-size:30px;color:#333;flex:1;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;',
            MessageType: 0,
            Value_Style: 'color:#ff8500',
            Value: deliverStr,
          },
          {
            Key: '规格：' + orderObj?.oderPropertys,
            KeyStyle: '',
            MessageType: 0,
            Value_Style: null,
            Value: '合计销量：' + orderObj?.orderCount + '件',
          },
        ],
        FooterList: [
          {
            Key: deliverStr,
            MessageType: 99,
            Value: `${config.local}/m/butler/shopping/order/detail?orderid=${order.Order.ID}`,
          },
        ],
      })
    })
    waitHandleList.value[0].count = res.Data.OrderCount
  }
}
//订单待发货-商家
const getOrderWaitDelivery = async () => {
  if (useUserStore().sid === '0' || !checkPermission('Shop_Order_Manage')) return
  const res: any = await getShoppingOrderListApi({ ShopID: useUserStore().sid, MallID: useUserStore().mid, Status: 3, ReturnStatus: 4, PageIndex: 1, PageSize: 1000, Platform: 2 })
  if (res?.Code === 1) {
    const orders = res.Data.OrderRoots
    orders?.forEach((order: any) => {
      let orderObj = order.OrderDetails.reduce(
        (acc: any, obj: any) => {
          return {
            orderCount: acc.orderCount + (obj.Quantity || 0),
            oderPropertys: acc.oderPropertys + obj.PropertyValueNames + ';',
          }
        },
        { orderCount: 0, oderPropertys: '' }
      )
      let deliverStr = order.Order.DeliverType == 2 ? (order.OrderOnlineDelivery.CanCancel ? !!order.OrderOnlineDelivery && order.OrderOnlineDelivery.DeliveryStatusDesc : '待发货') : order.Order.DeliverType == 1 ? '待提货' : ''
      waitHandleList.value[1].value.push({
        LinkUrl: `${config.local}m/butler/shopping/order/detail?orderid=${order.Order.ID}`,
        HeaderList: [
          {
            KeyStyle: 'background-color:#577CCF',
            Key: '电商-待发货订单',
            Value: dayjs(order.Order.PayTime).format('YYYY-MM-DD HH:mm'),
          },
        ],
        ContentList: [
          {
            Key: order.OrderDetails[0].ProductName,
            KeyStyle: 'font-size:30px;color:#333;flex:1;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;',
            MessageType: 0,
            Value_Style: 'color:#ff8500',
            Value: deliverStr,
          },
          {
            Key: '规格：' + orderObj?.oderPropertys,
            KeyStyle: '',
            MessageType: 0,
            Value_Style: null,
            Value: '合计销量：' + orderObj?.orderCount + '件',
          },
        ],
        FooterList: [
          {
            Key: order.Order.DeliverType == 2 ? (!!order.OrderOnlineDelivery && order.OrderOnlineDelivery.CanCancel ? '取消发货' : '去发货') : order.Order.DeliverType == 1 ? '确认提货' : '',
            MessageType: 99,
            Value: `${config.local}/m/butler/shopping/order/detail?orderid=${order.Order.ID}`,
          },
        ],
      })
    })
    waitHandleList.value[1].count = res.Data.OrderCount
  }
}
//售后订单-商家
const getCustomerServiceOrder = async () => {
  if (useUserStore().sid === '0' || !checkPermission('Shop_Order_Manage')) return
  const res: any = await getShoppingRefundOrderListApi({ ShopID: useUserStore().sid, MallID: useUserStore().mid, ReturnOrderStatus: 1, PageIndex: 1, PageSize: 1000, Platform: 2 })
  if (res?.Code == 1) {
    const orders = res.Data.ReturnOrderRoot
    for (var item in orders) {
      var refundOrder = orders[item]
      waitHandleList.value[2].value.push({
        LinkUrl: `${config.local}/m/butler/shopping/order/aftersale/service?returnOrderId=${refundOrder.ReturnOrder.ID}&orderId=${refundOrder.Order.ID}`,
        HeaderList: [
          {
            KeyStyle: 'background-color:#577CCF',
            Key: '电商-售后处理',
            Value: dayjs(refundOrder.ReturnOrder.ApplyReturnTime).format('YYYY-MM-DD HH:mm'),
          },
        ],
        ContentList: [
          {
            Key: refundOrder.OrderDetails[0].ProductName,
            KeyStyle: 'font-size:30px;color:#333;flex:1;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;',
            MessageType: 0,
            Value_Style: 'color:#ff8500',
            Value: '待审核',
          },
          {
            Key: '规格：' + refundOrder.OrderDetails[0].PropertyValueNames,
            KeyStyle: '',
            MessageType: 0,
            Value_Style: null,
            Value: '合计销量：' + refundOrder.OrderDetails[0].Quantity,
          },
        ],
        FooterList: [
          {
            Key: '去审核',
            MessageType: 99,
            Value: `${config.local}/m/butler/shopping/order/aftersale/service?returnOrderId=${refundOrder.ReturnOrder.ID}&orderId=${refundOrder.Order.ID}`,
          },
        ],
      })
    }
    waitHandleList.value[2].count = res.Data.ReturnOrderCount
  }
}
//商品上架被驳回-商家
const getGoodsAbandon = async () => {
  if (useUserStore().sid === '0' || !checkPermission('Shop_Product_Manage')) return
  const res: any = await shoppingMallProductSearchAPI({ ShopID: useUserStore().sid, MallID: useUserStore().mid, OnSaleStatus: 5, PageIndex: 1, PageSize: 1000 })
  if (res?.Code === 1) {
    const products = res.Data.Products
    products?.forEach((product: any) => {
      waitHandleList.value[3].value.push({
        LinkUrl: `${config.local}}/m/butler/shopping/goodsDetail?id=${product.ID}`,
        HeaderList: [
          {
            KeyStyle: 'background-color:#577CCF',
            Key: '电商-商品上架申请',
            Value: product.OnSaleTime ? dayjs(product.OnSaleTime).format('YYYY-MM-DD HH:mm') : product.CreateTime ? dayjs(product.CreateTime).format('YYYY-MM-DD HH:mm') : '',
          },
        ],
        ContentList: [
          {
            Key: product.Name,
            KeyStyle: 'font-size:30px;color:#333;flex:1;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;',
            MessageType: 0,
            Value_Style: 'color:#ff8500',
            Value: '驳回申请',
          },
          {
            Key: '审核时间',
            KeyStyle: '',
            MessageType: 0,
            Value_Style: null,
            Value: product.RejctOnSaleTime ? dayjs(product.RejctOnSaleTime).format('YYYY-MM-DD HH:mm') : '',
          },
        ],
        FooterList: [
          {
            Key: '编辑商品',
            MessageType: 99,
            Value: `${config.local}}/m/butler/shopping/goodsDetail?id=${product.ID}`,
          },
        ],
      })
    })
    waitHandleList.value[3].count = res.Data.ProductCount
  }
}
//商品申请
const getGoodsWaitAdult = async () => {
  if (!checkPermission('Shop_Product_Manage')) return
  if (useUserStore().sid !== '0') return
  const ress: any = await shoppingUserManagerGetShopsAPI({})
  if (ress?.m == 1) {
    const shops = ress.d
    const res: any = await shoppingMallProductSearchAPI({ MallID: useUserStore().mid, OnSaleStatus: 5, PageIndex: 1, PageSize: 1000 })
    if (res?.Code === 1) {
      const products = res.Data.Products
      products?.forEach((product: any) => {
        const shopMsg = shops.find((shopItem: any) => shopItem.ShopID == product.ShopID)
        waitHandleList.value[4].value.push({
          LinkUrl: `${config.local}}/m/butler/shopping/goodsDetail?id=${product.ID}`,
          HeaderList: [
            {
              KeyStyle: 'background-color:#577CCF',
              Key: '电商-商品上架审核',
              Value: dayjs(product.CreateTime).format('YYYY-MM-DD HH:mm'),
            },
          ],
          ContentList: [
            {
              Key: shopMsg.ShopName,
              KeyStyle: 'font-size:30px;color:#333;flex:1;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;',
              MessageType: 0,
              Value_Style: 'color:#ff8500',
              Value: '待审核',
            },
            {
              Key: '商品名称',
              KeyStyle: '',
              MessageType: 0,
              Value_Style: null,
              Value: product.Name,
            },
            {
              Key: '上架时间',
              KeyStyle: '',
              MessageType: 0,
              Value_Style: null,
              Value: product.OnSaleTime ? dayjs(product.OnSaleTime).format('YYYY-MM-DD HH:mm') : product.PutawayStartTime ? dayjs(product.PutawayStartTime).format('YYYY-MM-DD HH:mm') : '',
            },
          ],
          FooterList: [
            {
              Key: '去审核',
              MessageType: 99,
              Value: '/Shopping/goodsDetail?id=' + product.ID,
            },
          ],
        })
      })
      waitHandleList.value[4].count = res.Data.ProductCount
    }
  }
}
//获取oam待处理事项
const GetNoticeList = async () => {
  if (!checkPermission('YYSCmallmanagement')) return
  const res: any = await shoppingOAMGetNoticeListAPI({
    MallID: useUserStore().mid,
    pageIndex: 1,
    pageSize: 1000,
  })
  if (res?.d) {
    for (var item in res.d) {
      waitHandleList.value[5].push(res.d[item])
    }
    waitHandleList.value[5].count = res.c
  }
}
