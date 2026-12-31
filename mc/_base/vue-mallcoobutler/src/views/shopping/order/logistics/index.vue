<template>
  <div class="wrap">
    <van-tabs v-model:active="active">
      <van-tab v-for="(item, index) in list" :name="index" :title="item.Express.CompanyName"></van-tab>
    </van-tabs>
    <div v-if="showPage && list.length">
      <van-cell-group inset title="物流信息">
        <van-cell :title="`物流公司：${list[active].Express.CompanyName}`" center :label="`运单号码：${list[active].Express.ExpressNumber}`">
          <template #right-icon v-if="list[active]?.Express.ishowExchangeExpress">
            <van-button type="primary" size="small" plain @click="handleChange">变更物流信息</van-button>
          </template>
        </van-cell>
        <van-steps direction="vertical" :active="0">
          <van-step v-for="items in list[active].ExpressFollows">
            <h3>{{ items.ExpressContext }}</h3>
            <p>{{ items.FollowTime }}</p>
          </van-step>
        </van-steps>
      </van-cell-group>
    </div>
    <div v-if="showPage && list.length < 1" class="no-data-con">
      <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
      <span class="no-data-text">暂无数据</span>
    </div>
    <div class="fixb_btn" v-if="list[0]?.Express.ishowExchangeExpress">
      <div class="button btn2" @click="handlebtmBtns">新增物流信息</div>
    </div>
  </div>
  <van-popup v-model:show="popObj.show" :round="true">
    <div class="popaccept">
      <div class="tit">变更物流信息</div>
      <van-field input-align="right" readonly center v-model="popObj.companyName" label-width="60" name="picker" is-link label="物流公司:" placeholder="请选择物流公司" @click="handleOffline('company')"> </van-field>
      <van-field input-align="right" center v-model="popObj.expressNo" label-width="60" label="物流单号:" placeholder="请输入或扫描物流单号"
        ><template #button>
          <van-icon name="scan" size="20px" color="#1989fa" @click="handleOffline('qrscan')"></van-icon>
        </template>
      </van-field>
      <div class="btn_fix">
        <nut-button class="btns" type="default" size="small" @click="popObj.show = false">取消</nut-button>
        <nut-button class="btns" type="primary" size="small" @click="handleConfirmDialog">确定</nut-button>
      </div>
    </div>
  </van-popup>
  <!-- 选择公司 -->
  <van-popup v-model:show="showcompanyPicker" position="bottom">
    <van-search @blur="handleCompanySearch" @clear="handleCompanySearch" v-model="keyWord" input-align="center" placeholder="请输入搜索关键词" />
    <van-picker :columns-field-names="{ text: 'CompanyName', value: 'ID' }" :columns="companyList" @confirm="pickerConfirm('company', $event)" @cancel="showcompanyPicker = false" />
  </van-popup>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
const use_Router = useRouter()
const route = useRoute()
const active = ref(0)
const orderId = ref(route.query.orderid)
const returnId = ref(Number(route.query.retrurnid || 0))
const showPage = ref(false)
const list = ref<any>([])
const popObj = ref<any>({ show: false, companyName: '', companyCode: '', expressNo: '' })
const showcompanyPicker = ref(false)
const companyList = ref<any>([])
const keyWord = ref('')
onMounted(() => {
  getData()
  getCompanyList()
})
const getData = async () => {
  const res: any = await shoppingGetLogisticDataApi({
    orderID: orderId.value,
    returnOrderID: returnId.value,
    mallId: useUserStore().mid,
  })
  if (res?.Data?.OrderExpressModelList?.length) {
    const result = res.Data.OrderExpressModelList
    result.forEach((item: any) => {
      const itemdata = item.ExpressFollows
      const itemexpress = item.Express
      itemexpress.ishowExchangeExpress = itemexpress.CompanyCode == 'jd' || returnId.value > 0 ? false : true
      itemdata.forEach((items: any) => {
        items.FollowTime = dateFormat(items.FollowTime, 'yyyy-MM-dd HH:mm:ss')
      })
    })
    list.value = result
    showPage.value = true
  } else {
  }
}
const handlebtmBtns = () => {
  const url = `${config.local}/m/butler/shopping/order/delivery?orderid=${orderId.value}&deliveryType=2`
  openNewPage(url)
}
const handleChange = item => {
  popObj.value.show = true
  // popObj.value.oldExpressNo =
}
const handleOffline = (type: string) => {
  if (type === 'qrscan') {
    scanQRCode(1, 1, '', function (result: any) {
      popObj.value.expressNo = result
    })
  } else if (type === 'company') {
    showcompanyPicker.value = true
  }
}
const handleConfirmDialog = async (type: string) => {
  if (isNullOrEmpty(popObj.value.companyCode)) {
    showToast.fail('请选择物流公司')
    return
  }
  if (isNullOrEmpty(popObj.value.expressNo)) {
    showToast.fail('请填写物流单号')
    return
  }
  const res: any = await shoppingOrderUpdateExpressApi({
    OrderID: orderId.value,
    OldExpressID: list.value[active.value].Express.ID,
    NewOrderSend: {
      ExpressCompanyID: popObj.value.companyCode,
      ExpressNo: popObj.value.expressNo,
    },
    mallID: useUserStore().mid,
    shopId: useUserStore().sid,
  })
  if (res.Code === 1) {
    getData()
    popObj.value.show = false
    active.value = 0
  } else {
    showToast.fail(res?.Message || '操作失败')
  }
}
//搜索修改
const handleCompanySearch = () => {
  getCompanyList()
}
const getCompanyList = async () => {
  const res: any = await getCompanyListBaseSelfApi({ keyword: keyWord.value })
  if (res.Code === 1 && res?.Data) {
    companyList.value = res.Data
  }
}
const pickerConfirm = (type: string, { selectedOptions }) => {
  if (type === 'company') {
    popObj.value.companyName = selectedOptions[0]?.CompanyName
    popObj.value.companyCode = selectedOptions[0]?.ID
    showcompanyPicker.value = false
  }
}
</script>
<style lang="scss" scoped>
.wrap {
  width: 100%;
  min-width: 320px;
  margin: 0 auto;
  position: relative;
  height: 100vh;
}

.van-step--vertical {
  padding: 0 10px 10px 0;
}

.popaccept {
  padding: 20px 10px 14px;
  width: 300px;

  .tit {
    color: #000;
    font-size: 18px;
    text-align: center;
  }

  .btn_fix {
    display: flex;
    align-items: center;
    justify-content: center;
    margin-bottom: 12px;

    .btns {
      width: 120px;

      &_long {
        width: 320px;
        margin-top: 12px;
      }

      &:first-child {
        margin-right: 10px;
      }
    }
  }
}
</style>
