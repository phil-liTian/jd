<template>
  <div class="wrap">
    <!-- 地址信息 -->
    <div class="deliver_hd">
      <div class="item">
        <div class="dsicon1">寄</div>
        <div class="addrboxes">
          <div class="name">
            <strong>{{ addressObj.send.name }}</strong>
            <span class="tel">{{ addressObj.send.phone }}</span>
          </div>
          <div class="addr">{{ addressObj.send.address }}</div>
        </div>
        <span class="ract" @click="handleFixAddress">修改</span>
      </div>
      <div class="item">
        <div class="dsicon2">收</div>
        <div class="addrboxes">
          <div class="name">
            <strong>{{ addressObj.gets.receiver }}</strong>
            <span class="tel">{{ addressObj.gets.receiverPhone }}</span>
          </div>
          <div class="addr">{{ addressObj.gets.address }}</div>
        </div>
        <span class="ract" @click="capyData(addressObj.gets.copydata)">复制</span>
      </div>
    </div>
    <!--包裹信息-->
    <div class="delibtns">
      <span :class="{ cur: tabs === 'online' }" @click="handletabs('online', 'click')">线上发货</span>
      <span :class="{ cur: tabs === 'offline' }" @click="handletabs('offline', 'click')">自行发货<em>填写快递单号</em> </span>
    </div>
    <div class="formlist">
      <van-form v-if="tabs === 'offline'">
        <van-cell-group inset v-for="(item, index) in deliveryList" :key="item.compnayId">
          <van-field input-align="right" v-model="item.compnayName" is-link readonly name="picker" label="物流公司" placeholder="点击选择快递公司" @click="handleOffline(index, 'company')" />
          <van-field input-align="right" center v-model="item.expressNo" @blur="handleOffline(index, 'input')" label="快递单号" placeholder="请输入或扫描快递单号"
            ><template #button>
              <van-button size="normal" icon="scan" @click="handleOffline(index, 'qrscan')"></van-button>
            </template>
          </van-field>
        </van-cell-group>
      </van-form>
      <van-form v-if="tabs === 'online'">
        <van-cell-group inset>
          <van-field input-align="right" required v-model="onlineObj.DeliveryCompany" is-link readonly name="picker" label="快递公司" placeholder="请选择快递公司" @click="handleOnline('onlinecompany')" />
          <van-field input-align="right" required v-model="onlineObj.ServiceName" is-link readonly name="picker" label="服务类型" placeholder="请选择服务类型" @click="handleOnline('servertype')" />
          <van-field input-align="right" required v-model="onlineObj.FromUser" label="发件人姓名" placeholder="发件人姓名" />
          <van-field input-align="right" required v-model="onlineObj.FromMobile" type="tel" label="发件人手机号" placeholder="请输入发件人手机号" label-width="120" />
          <van-field input-align="right" required v-model="onlineObj.Pakages" type="digit" label="包裹数" placeholder="请输入包裹数" />
          <van-field input-align="right" required v-model="onlineObj.Weight" type="number" :format="floatFormatter(onlineObj.Weight, 'Weight')" label="货物总重量(kg)" label-width="120" placeholder="请输入货物总重量" />
          <van-field input-align="right" required v-model="onlineObj.Length" type="number" :format="floatFormatter(onlineObj.Length, 'Length')" label="货物长度(cm)" label-width="120" placeholder="请输入货物长度" />
          <van-field input-align="right" required v-model="onlineObj.Width" type="number" :format="floatFormatter(onlineObj.Width, 'Width')" label="货物宽度(cm)" label-width="120" placeholder="请输入货物宽度" />
          <van-field input-align="right" required v-model="onlineObj.Height" type="number" :format="floatFormatter(onlineObj.Height, 'Height')" label="货物高度(cm)" label-width="120" placeholder="请输入货物高度" />
          <van-field input-align="right" required v-model="onlineObj.PreTime" is-link readonly name="picker" label="预约上门时间" label-width="120" placeholder="请选择预约上门时间" @click="handleOnline('time')" />
          <van-field input-align="right" name="switch" label="是否保价">
            <template #input>
              <van-switch v-model="onlineObj.Insured" />
            </template>
          </van-field>
          <van-field input-align="right" v-if="onlineObj.Insured" v-model="onlineObj.InsuredPrice" type="digit" label="保价金额(元)" placeholder="请输入保价金额" />
        </van-cell-group>
      </van-form>
    </div>
    <div class="fixb_btn">
      <div class="button btn1" v-if="tabs === 'offline'" @click="handlebtmBtns('add')">新增物流</div>
      <div class="button btn2" @click="handlebtmBtns('submit')">立即发货</div>
    </div>
  </div>

  <!-- 选择公司 -->
  <van-popup v-model:show="showcompanyPicker" position="bottom">
    <template v-if="tabs === 'offline'">
      <van-search @blur="handleCompanySearch" @clear="handleCompanySearch" v-model="keyWord" input-align="center" placeholder="请输入搜索关键词" />
      <van-picker :columns-field-names="{ text: 'CompanyName', value: 'ID' }" :columns="companyList" @confirm="pickerConfirm('company', $event)" @cancel="showcompanyPicker = false" />
    </template>
    <template v-else>
      <van-picker v-if="pickerType === 'onlinecompany'" :columns-field-names="{ text: 'DeliveryName', value: 'DeliveryId' }" :columns="onlineCompanys" @confirm="pickerConfirm('onlinecompany', $event)" @cancel="showcompanyPicker = false" />
      <van-picker v-if="pickerType === 'servertype'" :columns-field-names="{ text: 'Name', value: 'Type' }" :columns="onlineObj.serverList" @confirm="pickerConfirm('onlineserver', $event)" @cancel="showcompanyPicker = false" />
      <nut-date-picker v-if="pickerType === 'time'" title="预约上门时间" :formatter="formatter" type="datetime" :min-date="min" :max-date="max" @cancel="showcompanyPicker = false" @confirm="timePickerConfirm"></nut-date-picker>
    </template>
  </van-popup>
  <!-- 修改寄件人信息 -->
  <van-dialog v-model:show="showDialog" title="更改寄件信息" show-cancel-button @confirm="handleFixSendinfor">
    <van-form>
      <van-cell-group inset>
        <van-field v-model="sendInfo.name" label="寄件人：" input-align="right" placeholder="请输入寄件人" />
        <van-field v-model="sendInfo.phone" label="联系方式：" input-align="right" placeholder="请输入联系方式" />
        <van-field input-align="right" v-model="sendInfo.address" is-link readonly name="picker" label="选择区域:" placeholder="点击选择区域" @click="sendInfo.showDiaPicker = true" />
        <van-field v-model="sendInfo.infoAddress" rows="2" autosize label="详细地址：" input-align="right" type="textarea" placeholder="请输入详细地址" />
      </van-cell-group>
    </van-form>
  </van-dialog>
  <!-- 选择寄件人地址 -->
  <van-popup v-model:show="sendInfo.showDiaPicker" position="bottom">
    <van-area title="区域选择" @confirm="pickerConfirm('region', $event)" @cancel="sendInfo.showDiaPicker = false" :area-list="areaList" />
  </van-popup>
  <!-- 线上发货选择寄件人地址 -->
  <van-popup v-model:show="onlineObj.showfixAddressPop" position="bottom" :round="true" :closeable="true">
    <div class="pop_tit">修改地址</div>
    <div class="pop_content">
      <van-radio-group v-model="onlineObj.shopAddressIndex">
        <van-cell-group style="margin-bottom: 10px" inset v-for="(item, index) in onlineConfigAddress" :key="index" @click="handleShoppAddressChange(index, '')">
          <van-cell>
            <template #title>
              <div class="pop_items">
                <div class="items_tp">
                  <div class="items_tp_name">{{ item.firstName }}</div>
                  <div class="items_tp_tit">{{ item.tptit }}</div>
                </div>
                <div class="items_bt">
                  {{ item.addressInfo }}
                </div>
              </div>
            </template>
            <template #right-icon>
              <van-radio :name="index" checked-color="#45BB44" />
            </template>
          </van-cell>
        </van-cell-group>
      </van-radio-group>
    </div>
  </van-popup>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import { scanQRCode, isNullOrEmpty } from '@/utils/common'
import { areaList } from '@vant/area-data'
import { showToast } from '@nutui/nutui'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
const use_Router = useRouter()
const route = useRoute()
const tabs = ref('online')
const showcompanyPicker = ref(false)
const companyList = ref<any>([])
const keyWord = ref('')
const addressObj = ref<any>({ send: {}, gets: { receiver: '', receiverPhone: '', address: '', copydata: '' } })
const deliveryList = ref<any>([{ compnayName: '', compnayId: '', expressNo: '' }])
const selectPickerIndex = ref<any>(0)
const deliveryType = ref(route.query.deliveryType) //1 线上发货 2.自有发货
const showDialog = ref(false)
const regionList = ref<any>([])
const sendInfo = ref<any>({ name: '', phone: '', address: '', infoAddress: '', showDiaPicker: false })
const onlineObj = ref({
  DeliveryCompany: '',
  DeliveryID: '',
  serverList: [],
  ServiceType: '',
  ServiceName: '',
  FromUser: '',
  FromMobile: '',
  PreTime: '',
  Pakages: '',
  Weight: '',
  Length: '',
  Width: '',
  Height: '',
  Insured: '',
  InsuredPrice: '',
  showfixAddressPop: false,
  shopAddressIndex: 0,
  CanOnlineDelivery: false, //能否线上发货
})
const onlineCompanys = ref<any>([])
const deliveryDetails = ref<any>()
const onlineConfigAddress = ref<any>([])
const pickerType = ref<any>('')
//预约时间只能30分钟以后到7天内的时间
const min = dayjs().add(30, 'minute').toDate()
const max = dayjs().add(7, 'day').toDate()
onMounted(() => {
  getCompanyList()
  getOrderDetail()
  //自行发货时候
  // getRegionList() //获取发货地址
  //线上发货时候
  getDeliveryDetails()
})
//修改选中地址
const handleShoppAddressChange = (index: number, type: string) => {
  onlineObj.value.shopAddressIndex == index
  const items = onlineConfigAddress.value[index]
  addressObj.value.send = { address: items.addressInfo, name: items.Contact, phone: items.Mobile }
  onlineObj.value.showfixAddressPop = false
  onlineObj.value.FromUser = items.Contact
  onlineObj.value.FromMobile = items.Mobile
  //保存更新商户地址
  // if(type === 'nofix')return
  // saveShoppingOnlineSendAddress()
}
//更新商户地址
const saveShoppingOnlineSendAddress = async () => {
  const res: any = await saveShoppingOnlineSendAddressApi(onlineConfigAddress.value[onlineObj.value.shopAddressIndex])
  if (res.Code === 1) {
    showToast.success('更新成功')
    onlineObj.value.showfixAddressPop = false
  } else {
    showToast.fail(res?.Message || '更新失败')
  }
}
const handleFixAddress = () => {
  if (tabs.value === 'offline') {
    showDialog.value = true
    sendInfo.value = {
      name: addressObj.value.send.name,
      phone: addressObj.value.send.phone,
      address: '浙江省杭州市拱墅区',
      showDiaPicker: false,
      infoAddress: addressObj.value.send.address,
    }
  } else {
    //线上发货
    if (onlineConfigAddress.value?.length) {
      onlineObj.value.showfixAddressPop = true
    } else {
      showToast.fail('暂无配置地址无法修改')
    }
  }
}
const timePickerConfirm = ({ selectedValue }) => {
  const dateString = `${selectedValue[0]}-${selectedValue[1]}-${selectedValue[2]} ${selectedValue[3]}:${selectedValue[4]}`
  onlineObj.value.PreTime = dateString
  showcompanyPicker.value = false
}
const handleOnline = (type: string) => {
  pickerType.value = type
  if (type === 'servertype' && isNullOrEmpty(onlineObj.value.DeliveryCompany)) {
    showToast.fail('请先选择快递公司')
    return
  }
  showcompanyPicker.value = true
}
const getConfigAddress = async () => {
  const res: any = await getShoppingOnlineSendAddressApi({
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    PageIndex: 0,
    PageSize: 100,
  })
  if (res.Code === 1 && res?.Data?.ShopAddressList?.length) {
    const result = res.Data.ShopAddressList
    result.forEach((item: any, index: number) => {
      const name = item.Contact.match(/[^\s]/)
      item.firstName = name ? name[0] : ''
      item.tptit = `${item.Contact}  ${item.Mobile}`
      item.addressInfo = `${item.City}${item.Province}${item.District}${item.Town}${item.Address}`
      item.checked = index === 0
    })
    onlineConfigAddress.value = result
    handleShoppAddressChange(onlineObj.value.shopAddressIndex, 'nofix')
  }
}
const getDeliveryDetails = async () => {
  const res: any = await getShoppingOnlineDeliveryApi({ mallId: useUserStore().mid, shopId: useUserStore().sid, OrderID: route.query.orderid })
  if (res.Code === 1 && res?.Data) {
    const result = res.Data
    deliveryDetails.value = result
    deliveryType.value = result.CanOnlineDelivery ? '1' : '2'
    onlineObj.value.CanOnlineDelivery = result.CanOnlineDelivery
    if (result.CanOnlineDelivery) {
      onlineObj.value = { ...onlineObj.value, ...result.OrderOnlieDelivery }
      onlineObj.value.PreTime = ''
      tabs.value = 'online'
    } else {
      tabs.value = 'offline'
    }
    onlineObj.value.serverList = result.WxDeliveryCompanyList.find((items: any) => items.DeliveryId === result.OrderOnlieDelivery?.DeliveryID)?.ServiceTypeList
    if (onlineObj.value.serverList?.length) {
      onlineObj.value.ServiceName = onlineObj.value.serverList[0]?.Name
      onlineObj.value.ServiceType = onlineObj.value.serverList[0]?.Type
    }
    onlineCompanys.value = result.WxDeliveryCompanyList
  } else {
    tabs.value = 'offline'
  }
  handletabs(tabs.value, 'noclick')
}
function floatFormatter(value: any, type: string) {
  // 允许输入正整数或者一位小数的正小数
  if (value === '') {
    return value
  }
  // 正则表达式匹配正整数或者一位小数的正小数
  const regex = /^(\d+)(\.\d{0,1})?$/
  // 如果当前输入内容符合要求，直接返回
  if (regex.test(value)) {
    return value
  }
  onlineObj.value[type] = value.slice(0, -1)
  // 如果不符合要求，则去除最后一个输入的字符
  return value.slice(0, -1)
}
//修改寄件人信息
const handleFixSendinfor = async () => {
  const { name: ContactName, phone: ContactPhone, address, infoAddress } = sendInfo.value
  const ShopAddress = `${address}${infoAddress}`
  const res: any = await changeSendInfoApi({ mallID: useUserStore().mid, shopID: useUserStore().sid, ContactName, ContactPhone, ShopAddress })
  if (res.Code == 1) {
    showToast.success('更新成功')
    getOfflineSendAddress()
  } else {
    showToast.fail(res.Message + '' || '更新失败')
  }
}
//获取地址列表
const getRegionList = async () => {
  const res: any = await getRegionListApi({})
  if (res.m === 1) {
    regionList.value = res.d
  }
}
const handletabs = (type: string, clicktap: string) => {
  if (tabs.value === type && clicktap === 'click') return
  if (type === 'online') {
    if (!onlineObj.value.CanOnlineDelivery) {
      showToast.fail('暂不支持线上发货')
      return
    }
    tabs.value = type
    getConfigAddress() //获取已经配置的发货地址
  } else {
    tabs.value = type
    getOfflineSendAddress()
  }
}
//获取寄件人信息
const getOfflineSendAddress = async () => {
  const res: any = await getsendAddressApi({ mallID: useUserStore().mid, shopID: useUserStore().sid })
  if (res?.Code === 1 && res?.Data) {
    const data = res.Data
    addressObj.value.send = { address: data.ShopAddress, name: data.ContactName, phone: data.ContactPhone }
  } else {
    getShopLocation()
  }
}
//获取收件人信息
const getOrderDetail = async () => {
  const res: any = await getShoppingOrderDetailApi({ mallID: useUserStore().mid, shopID: useUserStore().sid, orderID: route.query.orderid })
  if (res?.Code === 1 && res?.Data) {
    const orders = res.Data.Order
    const address = `${orders.Province}${orders.City}${orders.District}${orders.ReceiveAddress}`
    addressObj.value.gets = {
      receiver: orders.Receiver,
      receiverPhone: orders.ReceiverPhone,
      address,
      copydata: `${orders.Receiver}${orders.ReceiverPhone}${address}`,
    }
  }
}
const getCompanyList = async () => {
  const res: any = await getCompanyListBaseSelfApi({ keyword: keyWord.value })
  if (res.Code === 1 && res?.Data) {
    companyList.value = res.Data
  }
}
const getShopLocation = async () => {
  const res: any = await getsendShopLoacationApi({})
  if (res.m === 1 && res?.d) {
    addressObj.value.send = { address: res.d.Address, name: res.d.Contacts, phone: res.d.Phone }
  }
}
async function handlebtmBtns(type: string) {
  if (type === 'add') {
    deliveryList.value.push({ compnayName: '', compnayId: '', expressNo: '' })
  } else if (tabs.value === 'online') {
    //线上发货
    if (onlineObj.value.Insured && (isNullOrEmpty(onlineObj.value.InsuredPrice) || Number(onlineObj.value.InsuredPrice) < 1)) {
      showToast.fail('请填写保价金额为大于0的正整数')
      return
    }
    const res: any = await shoppingOnlineSendOrderApi({
      mallID: useUserStore().mid,
      OrderID: route.query.orderid || '',
      ShopID: useUserStore().sid,
      ShopAddressID: onlineConfigAddress.value[onlineObj.value.shopAddressIndex].ID,
      ...onlineObj.value,
    })
    if (res.Code === 1) {
      showToast.success('发货成功')
      use_Router.back()
    } else {
      showToast.fail(res?.Message || '发货失败，请重试')
    }
  } else if (type === 'submit') {
    //线下发货
    const findempty = deliveryList.value.some((item: any) => isNullOrEmpty(item.expressNo))
    if (findempty) {
      showToast.fail('请填写快递单号')
      return
    }
    const OrderSend = deliveryList.value.map((item: any) => {
      return {
        ExpressCompanyID: item.compnayId,
        ExpressNo: item.expressNo,
      }
    })
    const res: any = await shoppingOrderSendOfflineApi({
      mallID: useUserStore().mid,
      OrderID: route.query.orderid || '',
      OrderSend,
    })
    if (res.Code === 1) {
      showToast.success('发货成功')
      use_Router.back()
    } else {
      showToast.fail(res?.Message || '发货失败，请重试')
    }
  }
}
const handleOffline = (index: number, type: string) => {
  if (type === 'company') {
    selectPickerIndex.value = index
    showcompanyPicker.value = true
  } else if (type === 'qrscan') {
    scanQRCode(1, 1, '', function (result: any) {
      deliveryList.value[selectPickerIndex.value].expressNo = result
      getExpressComPanyByNO(result, index)
    })
  } else if (type === 'input') {
    const inputtext = deliveryList.value[selectPickerIndex.value].expressNo
    if (!isNullOrEmpty(inputtext)) {
      getExpressComPanyByNO(inputtext, index)
    }
  }
}
//搜索修改
const handleCompanySearch = () => {
  getCompanyList()
}
const pickerConfirm = (type: string, { selectedOptions }) => {
  if (type === 'company') {
    deliveryList.value[selectPickerIndex.value].compnayName = selectedOptions[0]?.CompanyName
    deliveryList.value[selectPickerIndex.value].compnayId = selectedOptions[0]?.ID
    showcompanyPicker.value = false
  } else if (type === 'region') {
    sendInfo.value.address = selectedOptions.map((item: any) => item.text).join('-')
    sendInfo.value.showDiaPicker = false
  } else if (type === 'onlinecompany') {
    onlineObj.value.DeliveryCompany = selectedOptions[0].DeliveryName
    onlineObj.value.DeliveryID = selectedOptions[0].DeliveryId
    onlineObj.value.serverList = selectedOptions[0].ServiceTypeList
    onlineObj.value.ServiceName = onlineObj.value.serverList[0]?.Name
    onlineObj.value.ServiceType = onlineObj.value.serverList[0]?.Type
    showcompanyPicker.value = false
  } else if (type === 'onlineserver') {
    onlineObj.value.ServiceName = selectedOptions[0].Name
    onlineObj.value.ServiceType = selectedOptions[0].Type
    showcompanyPicker.value = false
  }
}
const getExpressComPanyByNO = async (num: string, index: any) => {
  const res: any = await getcompanyByNoApi({ num })
  if (res.Code === 1) {
    deliveryList.value[index].compnayId = companyList.value.find((items: any) => {
      return res.Data.ComCode === items.CompanyCode
    })?.ID
    deliveryList.value[index].compnayName = res.Data.Name
  }
}
async function capyData(copytext: any) {
  try {
    await toClipboard(copytext + '')
    showToast.success('复制成功')
  } catch {
    showToast.fail('复制失败')
  }
}
const formatter = (type: any, option: any) => {
  switch (type) {
    case 'year':
      option.text += '年'
      break
    case 'month':
      option.text += '月'
      break
    case 'day':
      option.text += '日'
      break
    case 'hour':
      option.text += '时'
      break
    case 'minute':
      option.text += '分'
      break
    default:
      option.text += ''
  }
  return option
}
</script>

<style lang="scss" scoped>
.wrap {
  background: #f4f4f4;
  height: 100%;
  padding-bottom: 64px;
}

.deliver_hd {
  background: #fff;
  margin: 12px 16px;
  border-radius: 8px;

  .item {
    padding: 16px 16px 16px 46px;
    position: relative;
    color: #999;
    display: flex;
    align-items: center;

    &:first-child::after {
      content: '';
      height: 1px;
      background: #f4f4f4;
      display: block;
      position: absolute;
      left: 40px;
      right: 12px;
      bottom: 0;
    }

    [class^='dsicon'] {
      width: 23px;
      line-height: 23px;
      border-radius: 100%;
      color: #fff;
      font-size: 13px;
      text-align: center;
      position: absolute;
      top: 50%;
      left: 12px;
      transform: translateY(-50%);
    }

    .dsicon1 {
      background: #5aace2;
    }

    .dsicon2 {
      background: #67c239;
    }

    .addrboxes {
      width: 86%;

      strong {
        font-weight: bold;
        font-size: 16px;
        color: #333;
      }

      .tel {
        font-size: 12px;
        margin-left: 6px;
      }

      .addr {
        margin-top: 8px;
        line-height: 18px;
        font-size: 14px;
        color: #999;
      }
    }

    .ract {
      color: #5aace2;
      font-size: 12px;
      position: absolute;
      right: 12px;
      top: 50%;
      transform: translateY(-50%);
    }
  }
}

.delibtns {
  display: flex;
  margin: 12px 16px;
  border-radius: 8px;

  span {
    flex: 1;
    padding: 12px 0;
    text-align: center;
    color: #333;
    font-size: 14px;
    background: #fff;
    display: block;
    height: 26px;
    border-radius: 0 8px 8px 0;

    &:first-child {
      border-radius: 8px 0 0 8px;
    }

    em {
      font-size: 10px;
      color: #999;
      display: block;
    }

    &.cur {
      color: #fff;
      background: #5aace2;

      em {
        color: #fff;
      }
    }
  }
}

.formlist {
  margin: 12px 0;
}

.pop_tit {
  font-size: 16px;
  color: #444;
  text-align: center;
  padding: 12px 0;
}

.pop_content {
  background: #f4f4f4;
  padding: 10px 0;
  height: 500px;

  .pop_items {
    background: #fff;
    border-radius: 8px;
    margin-bottom: 10px;

    &:last-child {
      margin-bottom: 0;
    }

    .items_tp {
      display: flex;
      align-items: center;

      .items_tp_name {
        background: #5aace2;
        border-radius: 6px;
        margin-right: 10px;
        color: #fff;
        width: 21px;
        height: 21px;
        line-height: 21px;
        text-align: center;
        font-size: 14px;
      }

      .items_tp_tit {
        font-size: 16px;
        color: #333;
        line-height: 22px;
        font-weight: 500;
      }
    }

    .items_bt {
      font-size: 14px;
      color: #999;
      margin-left: 30px;
    }
  }
}
</style>
