<template>
  <div class="wrap" :style="btmbtnsObj.show ? 'padding-bottom:50px' : ''">
    <van-tabs v-model:active="tabs.first">
      <van-tab v-for="item in tabsArr.first" :key="item.name" :title="item.titleShowTitle" :name="item.name"></van-tab>
    </van-tabs>
    <div class="thirdtabs" v-if="tabs.first === '97'">
      <span v-for="item in tabsArr.second" :key="item.name" :class="{ cur: item.name === tabs.second }" @click="handleTabs(item.name)">{{ item.title }}</span>
    </div>
    <van-search v-model="keyword" show-action left-icon="" placeholder="请输入商品编码,商品名称">
      <template #action>
        <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
      </template>
    </van-search>
    <McPullrefresh :showFinishText="list?.length > 0 && pages.showPage" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group inset v-for="(item, index) in list" :key="index" class="martp12">
        <van-checkbox-group v-model="item.checked">
          <div style="position: relative">
            <div class="list-tit" v-if="item.showTitle" @click="toggle(index)">
              <div class="list-tit_l">
                <div class="">商品编码：{{ item.Code }}</div>
                <div class="martp12">{{ item.showTime }}</div>
              </div>
              <div :class="'list-tit_r ' + item.saleSatusClass">{{ item.saleStatusTxt }}</div>
            </div>
            <van-card :title="item.Name" :thumb="item.imgUrl">
              <template #price>
                <div class="sale-price">¥{{ item.Price }}</div>
              </template>
              <template #desc>
                <div class="martp12">{{ item.desc }}</div>
              </template>
              <template #num v-if="btmbtnsObj.type === 'cancel'">
                <van-checkbox style="z-index: 4; position: relative" :name="item.checked" :ref="el => (checkboxRefs[index] = el)" @click.stop />
              </template>
            </van-card>
            <van-grid :column-num="item.btnArr.length" direction="horizontal">
              <van-grid-item v-for="(items, indexs) in item.btnArr" :key="indexs" @click="handleInfoBtn(items.text, item)">
                <template #icon>
                  <van-icon class="gridstyle" style="margin-right: 4px" class-prefix="icon" :name="items.icon"></van-icon>
                </template>
                <template #text>
                  <div class="gridstyle">{{ items.text }}</div>
                </template>
              </van-grid-item>
            </van-grid>
            <!-- <div class="handle-mask" v-if="btmbtnsObj.type === 'cancel'"></div> -->
          </div>
        </van-checkbox-group>
      </van-cell-group>
    </McPullrefresh>
    <van-cell-group inset v-if="pages.showPage && list.length < 1" class="martp12">
      <div class="no-data-con">
        <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
        <span class="no-data-text">哎呀，空空如也！</span>
      </div>
    </van-cell-group>
  </div>
  <van-action-bar v-if="btmbtnsObj.show" style="z-index: 5">
    <template v-if="btmbtnsObj.type === 'off'">
      <van-action-bar-button @click="handleInfoBtn('offstatus', null)" color="#5aace2" type="default" text="批量下架" />
      <van-action-bar-button @click="handleInfoBtn('on', null)" color="#1989fa" type="primary" text="商品上新" />
    </template>
    <template v-else-if="btmbtnsObj.type === 'cancel'">
      <van-action-bar-button @click="handleInfoBtn('cancel', null)" color="#5aace2" type="default" text="取消" />
      <van-action-bar-button @click="handleInfoBtn('off', null)" color="#ee0a24" type="danger" text="批量下架" />
    </template>
    <van-action-bar-button v-else @click="handleInfoBtn('on', null)" color="#1989fa" type="primary" text="商品上新" />
  </van-action-bar>
  <van-dialog v-model:show="popConfig.show" title="查看库存" show-cancel-button confirm-button-text="调整库存" @confirm="handlerStoreConfirm">
    <div class="type-table-outer">
      <table class="type-table">
        <thead>
          <tr>
            <th>{{ popConfig.headerOne }}</th>
            <th v-if="popConfig.headerTwo != ''">{{ popConfig.headerTwo }}</th>
            <th>库存(件)</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(item, index) in popConfig.list" :key="index">
            <td :rowspan="item.rowspan" :style="item.propertyValueNamesOneStyle">{{ item.propertyValueNamesOne }}</td>
            <td v-if="item.propertyValueNamesTwoStyle === 'display'">{{ item.propertyValueNamesTwo }}</td>
            <td>{{ item.StoreCount }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </van-dialog>
</template>
<script lang="ts" setup>
import checkPermission from '@/utils/permission'
import dayjs from 'dayjs'
import { showLoadingToast, showDialog, showToast } from 'vant'
const route = useRoute()
const use_Router = useRouter()
const checkboxRefs = ref<any>([])
const list = ref<any>([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false, showNoData: false })
const keyword = ref('')
const tabs = ref<any>({
  OnSaleStatus: 1,
  first: '1' || '4', //已上架1/待上架4
  second: '97' || '5' || '98' || '3', //全部,未通过审核,新建商品，已下架商品
})
const unSaleGoodsID = ref<any>([])
const popConfig = ref({ show: false, headerOne: '', headerTwo: '', list: [] as any, id: '' })
const configObj = ref<any>({ hasPermision: checkPermission('Shop_Product_Manage', 14), IsProductChangeOnSale: false })
const tabsArr = ref<any>({
  first: [
    { title: '已上架', name: '1', titleShowTitle: '已上架' },
    { title: '待审核', name: '4', titleShowTitle: '待审核' },
    { title: '待上架', name: '97', titleShowTitle: '待上架' },
  ],
  second: [
    { title: '全部', name: '97' },
    { title: '未通过审核', name: '5' },
    { title: '新建商品', name: '98' },
    { title: '已下架商品', name: '3' },
  ],
})
const btmbtnsObj = ref({ show: false, type: '' }) //
onMounted(() => {
  getMallConfig()
  getCount('1')
  getCount('4')
})
const handleInfoBtn = async (type: string, item: any) => {
  if (type === 'offstatus') {
    btmbtnsObj.value.type = 'cancel'
  } else if (type === 'off') {
    //批量下架
    showDialog({
      title: '确认上架',
      message: '请确认是否下架选择商品',
      showCancelButton: true,
      confirmButtonColor: '#4b9cff',
    }).then(() => {
      goodsUnsale('off')
    })
  } else if (type === 'on') {
    openNewPage(`${config.local}/m/butler/shopping/product/addEdit`)
  } else if (type === 'cancel') {
    btmbtnsObj.value.type = 'off'
  } else if (type === '查看库存') {
    const productSaleDescs = list.value.find((items: any) => items.ID === item.ID)?.productSaleDescs
    if (productSaleDescs?.length) {
      let propertyNames = productSaleDescs[0].PropertyNames
      let propertyNamesArray = propertyNames.split(',')
      if (propertyNamesArray.length > 1) {
        popConfig.value.headerOne = propertyNamesArray[0]
        popConfig.value.headerTwo = propertyNamesArray[1]
      } else {
        popConfig.value.headerOne = propertyNamesArray[0]
        popConfig.value.headerTwo = ''
      }
      for (var i in productSaleDescs) {
        var propertyValueNames = productSaleDescs[i].PropertyValueNames
        var propertyValueNamesArray = propertyValueNames.split(',')
        if (propertyNamesArray.length > 1) {
          productSaleDescs[i].propertyValueNamesOne = propertyValueNamesArray[0]
          productSaleDescs[i].propertyValueNamesTwo = propertyValueNamesArray[1]
          productSaleDescs[i].propertyValueNamesTwoStyle = 'display'
        } else {
          productSaleDescs[i].propertyValueNamesOne = propertyValueNamesArray[0]
          productSaleDescs[i].propertyValueNamesTwo = ''
          productSaleDescs[i].propertyValueNamesTwoStyle = 'none'
        }
      }
      if (propertyNamesArray.length > 1) {
        restructureStore(productSaleDescs)
      } else {
        popConfig.value.list = productSaleDescs
      }
      popConfig.value.show = true
      popConfig.value.id = item.ID
    }
  } else if (type === '分享商品') {
    const res: any = await shoppingUserManagerGetMiniAppAPI({})
    if (res?.m === 1) {
      const miniappId = res.d.AppID
      const currentProductUrl = `${config.local}/a/shopping/${useUserStore().mid}/detail?id=${item.ID}&fx=${useUserStore().uid}`
      const codeImg = `${config.local}/a/liteapp/api/WxMiniAppCode/GetWxaCode?appid=${miniappId}&path=${encodeURIComponent(currentProductUrl)}`
    } else if (res?.m === 6) {
      showToast('当前商场还上线小程序！')
    }
  } else if (type === '复制商品') {
    openNewPage(`${config.local}/m/butler/shopping/product/addEdit?id=${item.ID}&isCopy=true`)
  } else if (type === '撤回上架申请') {
    unSaleGoodsID.value = [item.ID]
    showDialog({
      title: '撤回上架申请',
      message: '请确认是否撤回上架申请',
      showCancelButton: true,
      confirmButtonColor: '#4b9cff',
    }).then(() => {
      goodsUnsale('on')
    })
  } else if (type === '上架') {
    showDialog({
      title: '商品上架申请',
      message: configObj.value.IsProductChangeOnSale ? '是否确认上架，商场审核通过后将自动上架？' : '是否确认上架？',
      showCancelButton: true,
      confirmButtonColor: '#4b9cff',
    }).then(() => {
      if (configObj.value.IsProductChangeOnSale) {
        applyOnSale(item.ID)
      } else {
        getEntityAndUpdateOnSaleStatus(1, item.ID, null)
      }
      // goodsUnsale()
    })
  } else if (type === '编辑商品') {
    openNewPage(`${config.local}/m/butler/shopping/product/addEdit?id=${item.ID}`)
  }
}
//获取数量
const getCount = async (status: any) => {
  const res: any = await shoppingMallProductSearchCountAPI({ mallId: useUserStore().mid, shopID: useUserStore().sid || 0, OnSaleStatus: status })
  if (res?.Code == 1) {
    tabsArr.value.first.forEach((item: any) => {
      if (item.name === status) {
        item.titleShowTitle = `${item.title}(${res?.Data})`
      }
    })
  }
}
//调整库存
const handlerStoreConfirm = () => {
  openNewPage(`${config.local}/m/butler/shopping/product/storeEdit?id=${popConfig.value.id}`)
}
//获取商场配置，判断商品上架是否需要审核
const getMallConfig = async () => {
  const res: any = await shoppingMallConfigGetAPI({ mallID: useUserStore().mid })
  if (res?.Data) {
    configObj.value.IsProductChangeOnSale = res.Data
    if (!res.Data?.IsProductChangeOnSale) {
      tabsArr.value.first.splice(1, 1)
      tabsArr.value.second.splice(1, 1)
    }
  }
}
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
  pages.value.showPage = false
  pages.value.num = 1
  // 假设这里是异步获取数据
  await getlist()
}
async function loadMoreData() {
  // 实现加载更多数据的逻辑
  if (pages.value.isLoading) {
    return
  }
  await getlist()
  // 如果数据已全部加载完毕，返回true
  return pages.value.isOver
}
const getlist = async () => {
  showLoadingToast({
    message: '加载中...',
    forbidClick: true,
    duration: 1000,
  })
  pages.value.isLoading = true
  const postData: any = {
    mallId: useUserStore().mid,
    shopID: useUserStore().sid || 0,
    Keyword: keyword.value, //商品名称
    OnSaleStatus: tabs.value.OnSaleStatus, //商品状态
    PageIndex: pages.value.num,
    PageSize: pages.value.size,
  }
  const res: any = await shoppingMallProductSearchAPI(postData)
  if (res?.Code == 1 && res?.Data?.Products?.length) {
    const result = res.Data
    const photoUrls = result.PhotoUrls
    const products = result.Products
    const productSaleDescs = result.ProductSaleDescs
    const resultArr: any = []
    products.forEach((item: any) => {
      let phobj = photoUrls.find((phoItme: any) => item.ID === phoItme.RID)
      item.imgUrl = formatImgUrl(phobj.Url, 160, 160, 0, 100)
      item.imgUrlOrg = phobj.Url
      item.allSaleCount = 0
      item.allStoreCount = 0
      item.productSaleDescs = []
      productSaleDescs.forEach((saItem: any) => {
        if (item.ID === saItem.ProductID) {
          item.allSaleCount += saItem.SaleCount
          item.allStoreCount += saItem.StoreCount
          item.productSaleDescs.push(saItem)
        }
      })
      if (item.OnSaleStatus == 5) {
        item.saleStatusTxt = '未通过审核'
        item.saleSatusClass = 'p-stu p-stu-0'
        item.showTime = item?.RejctOnSaleTime ? `驳回时间：${dayjs(item.RejctOnSaleTime).format('YYYY年MM月DD日 HH:mm:ss')}` : ''
      } else if (item.OnSaleStatus == 3) {
        if (isNullOrEmpty(item.OnSaleTime)) {
          item.saleStatusTxt = '新建商品'
          item.saleSatusClass = 'p-stu p-stu-1'
          item.showTime = `新建时间：${dayjs(item.CreateTime).format('YYYY年MM月DD日 HH:mm:ss')}`
        } else {
          item.saleStatusTxt = '已下架商品'
          item.saleSatusClass = 'p-stu p-stu-2'
          item.showTime = `下架时间：${dayjs(item.OnSaleTime).format('YYYY年MM月DD日 HH:mm:ss')}`
        }
      }
      item.desc = `总销量${item.allSaleCount} 库存${item.allStoreCount}`
      item.showTitle = [5, 3, 97, 98].includes(item.OnSaleStatus)
      item.isHavePermission = configObj.value.hasPermision && !isNullOrEmpty(useUserStore().sid)
      let btnArr = []
      if (item.OnSaleStatus == 1) {
        if (item.isHavePermission) {
          btnArr.push({ icon: 'stock', text: '查看库存' })
        }
        btnArr.push({ icon: 'share', text: '分享商品' })
      } else if (item.OnSaleStatus == 4) {
        if (item.isHavePermission) {
          btnArr.push({ icon: 'recall', text: '撤回上架申请' })
        }
      } else {
        if (item.isHavePermission) {
          btnArr.push({ icon: 'added', text: '上架' })
          btnArr.push({ icon: 'edit', text: '编辑商品' })
        }
      }
      if (item.ProductSource3TP != 10) {
        btnArr.push({ icon: 'copy', text: '复制商品' })
      }
      item.btnArr = btnArr
      if (tabs.value.OnSaleStatus == 3) {
        if (!isNullOrEmpty(item.OnSaleTime)) {
          resultArr.push(item)
        }
      } else {
        resultArr.push(item)
      }
    })

    list.value = list.value?.concat(resultArr)
    pages.value.num += 1
    if (result.Products.length < pages.value.size) {
      pages.value.isOver = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    // pages.value.showNoData = false
  } else {
    // pages.value.showNoData = true
  }
  pages.value.showPage = true
}
function handleTabs(type: any) {
  tabs.value.second = type
  tabs.value.OnSaleStatus = type
  refreshData()
}
const searchHandler = () => {
  refreshData()
}
const toggle = (index: number) => {
  checkboxRefs.value[index].toggle()
}
const btmbtnHandler = () => {
  if (configObj.value.hasPermision && !isNullOrEmpty(useUserStore().sid)) {
    btmbtnsObj.value.show = true
    if (tabs.value.first === '1') {
      btmbtnsObj.value.type = btmbtnsObj.value.type || 'off'
    } else {
      btmbtnsObj.value.type = 'on'
    }
  }
}
watch(
  () => tabs.value.first,
  newvalue => {
    tabs.value.OnSaleStatus = newvalue
    btmbtnHandler() //处理底部按钮展示
    refreshData()
  },
  {
    immediate: true,
    deep: true,
  }
)
const goodsUnsale = async (btntype: string) => {
  // const goodsId = list.value.filter((item: any) => item.checked).map((item: any) => item.ID)
  if (unSaleGoodsID.value?.length) {
    var promiseArray = []
    for (var i in unSaleGoodsID.value) {
      var getEntity = new Promise((resolve, reject) => {
        getEntityAndUpdateOnSaleStatus(3, unSaleGoodsID.value[i], resolve)
      })
      promiseArray.push(getEntity)
    }
    Promise.all(promiseArray).then(function (res) {
      unSaleGoodsID.value = []
      btmbtnsObj.value.type = btntype
      refreshData()
      getCount('1')
      getCount('4')
    })
  } else {
    showToast('请选择商品')
  }
}
const getEntityAndUpdateOnSaleStatus = async (onSaleStatus: any, id: any, resolve: any) => {
  const res: any = await shoppingproductGetEntityAPI({ mallId: useUserStore().mid, id })
  if (res?.Code == 1) {
    const result = res?.Data
    updateOnsaleStauts(onSaleStatus, result, {
      successCallback: function (res: any) {
        if (resolve) {
          resolve()
        } else {
          refreshData()
          getCount('1')
          getCount('4')
        }
      },
      errorCallback: function (res: any) {
        if (resolve) {
          showToast('某个商品上下架失败')
          resolve()
        } else {
          showToast('商品上下架失败')
        }
      },
    })
  }
}
const updateOnsaleStauts = async (onSaleStatus: any, data: any, callback: any) => {
  //onSaleStatus：1上架，3下架
  const res: any = await shoppingproductUpdateOnSaleStatusAPI({ mallId: useUserStore().mid, ...data, OnSaleStatus: onSaleStatus })
  if (res?.Code == 1) {
    callback.successCallback(res)
  } else {
    callback.errorCallback(res)
  }
}
const applyOnSale = async (id: any) => {
  const res: any = await shoppingproductApplyOnSaleAPI({ id, mallId: useUserStore().mid })
  if (res?.Code == 1) {
    getCount('4')
    refreshData()
  } else {
    showToast('申请失败')
  }
}
//库存重组
function restructureStore(arr: any) {
  var array = []
  var newArr = []
  if (arr.length > 0) {
    var value = arr[0].propertyValueNamesOne
    for (var i = 0; i < arr.length; i++) {
      if (arr[i].propertyValueNamesOne == value) {
        array.push(arr[i])
      } else {
        newArr.push(arr[i])
      }
    }

    array[0].rowspan = array.length
    array[0].propertyValueNamesOneStyle = 'display'
    for (const i in array) {
      if (i != 0) {
        array[i].propertyValueNamesOneStyle = 'none'
      }
      popConfig.value.list.push(array[i])
    }
    restructureStore(newArr)
  }
}
</script>
<style lang="scss" scoped>
.wrap {
  .searchbtn {
    background: #4b9cff;
    color: #fff;
    size: 24px;
    padding: 0 12px;
  }

  .thirdtabs {
    margin: 16px 0;
    padding: 0 10px;

    span {
      background: #eee;
      border: 1px #ddd solid;
      border-radius: 20px;
      text-align: center;
      font-size: 12px;
      padding: 2px 10px 3px;
      margin-right: 10px;
      min-width: 38px;
      display: inline-block;

      &.cur {
        background: #5aace2;
        color: #fff;
        border-color: #5aace2;
      }
    }
  }

  .list-tit {
    padding: 12px 12px 0;
    background: #fff;
    @include flexform(2, 'row');
    font-size: 12px;
    color: #999;
  }

  .sale-price {
    color: #ff8500;
    font-size: 16px;
  }

  .gridstyle {
    color: #5aace2;
    font-size: 13px;
  }

  .p-stu {
    &.p-stu-0 {
      color: #e6a23b;
    }

    &.p-stu-1 {
      color: #67c239;
    }

    &.p-stu-2 {
      color: #999999;
    }
  }
}

.van-card {
  background: #fff;
  // padding: 12px 0;
  border-top: 1px solid #f4f4f4;
}

.handle-mask {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 2;
  background: rgba(255, 255, 255, 0.6);
}

.type-table-outer {
  padding: 12px;
  max-height: 300px;
  min-width: 300px;
  overflow-y: auto;
  -webkit-overflow-scrolling: touch;

  &::-webkit-scrollbar {
    display: none;
  }

  .type-table {
    width: 100%;
    border-collapse: collapse;
    border-spacing: 0;

    thead {
      background: #f2f2f2;
    }

    th,
    td {
      border: 1px solid #eaeaea;
      width: 33.333%;
      text-align: center;
      padding: 7px 0;
      font-size: 12px;
      color: #999;
      font-weight: normal;
    }
  }
}

//截图框内容
.screenshot-con {
  border-radius: 12px;
  background: linear-gradient(to right, #fecd56, #ff9f5a);

  .screenshot-main {
    background: #fff;
    border-radius: 12px;
  }

  .screenshot-title {
    display: flex;
    align-items: center;
    padding: 9px 12px;

    .ss-ulog {
      width: 28px;
      height: 28px;
      margin-right: 6px;
      border-radius: 50%;
    }

    .ss-uname {
      font-size: 12px;
      color: #444;
      font-weight: bold;
      text-overflow: ellipsis;
      overflow: hidden;
      white-space: nowrap;
      max-width: 50%;
    }

    .ss-utext {
      font-size: 12px;
      transform: scale(0.8333);
      color: #666;
    }
  }

  .screenshot-img {
    position: relative;

    .ss-gimg {
      width: 100%;
    }

    .ss-ginfo {
      position: absolute;
      bottom: 0;
      right: 0;
      width: 78%;
      background-color: #ffdc8c;
      border-radius: 40px 16px 0 0;
      padding-left: 8px;

      .ss-ginfo-inner {
        position: relative;
        display: flex;
        align-items: center;
        height: 46px;
        background: linear-gradient(to right, #fecd56, #ff9f5a);
        border-radius: 70px 16px 0 0;
        padding: 0 10px 0 23px;
      }

      .ss-gamout {
        flex: 1;
        margin-right: 10px;
        min-width: 0;

        .ss-newgamout {
          font-size: 12px;
          font-weight: bold;
          color: #fff;
          transform: scale(0.9);

          span {
            font-size: 21px;
          }

          text-overflow: ellipsis;
          white-space: nowrap;
          overflow: hidden;
        }

        .ss-oldgamout {
          font-size: 12px;
          color: rgba(#fff, 0.6);
          transform: scale(0.8333);
        }
      }

      .ss-ghuo {
        width: 36px;
      }
    }
  }

  .screenshot-detail {
    display: flex;
    align-items: center;
    padding: 12px 15px;

    .screenshot-info {
      flex: 1;
      min-width: 0;

      .ss-gname {
        font-size: 13px;
        line-height: 16px;
        max-height: 32px;
        padding-right: 33px;
        overflow: hidden;
        color: #444;
        word-break: break-all;
      }

      .ss-gdesc {
        margin-top: 12px;
        font-size: 11px;
        color: rgba(#444, 0.6);
      }
    }

    .ss-gewn {
      width: 55px;
      height: 55px;
    }
  }

  .screenshot-footer {
    text-align: center;
    padding: 6px;
    color: rgba(#fff, 0.9);
  }
}
</style>
