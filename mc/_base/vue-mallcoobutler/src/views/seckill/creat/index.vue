<template>
  <div class="bg"></div>
  <div class="pg">
    <div class="list-item">
      <div class="item-cell">
        <div class="item-tit">有效期设置</div>
      </div>
      <div class="item-cell marbtm12">
        <div>活动开始时间</div>
        <div class="item-cell-rig" @click="handleShowTimePicker('BeginTime', 0)">
          {{ formData.BeginTime == '' ? '请选择活动开始时间' : formData.BeginTime }}
          <div class="icon icon-jiantou"></div>
        </div>
      </div>
      <div class="item-cell cell-border marbtm12">
        <div>活动结束时间</div>
        <div class="item-cell-rig" @click="handleShowTimePicker('EndTime', 0)">
          {{ formData.EndTime != '' ? formData.EndTime : '请选择活动结束时间' }}
          <div class="icon icon-jiantou"></div>
        </div>
      </div>
      <div class="item-cell cell-border marbtm12">
        <div class="item-tit">活动名称</div>
        <div class="item-cell-rig">
          <input placeholder="请输入活动名称,限20个字" maxlength="20" :disabled="route.query.type === 'look'" v-model="formData.Name" class="cell-rig-input" />
        </div>
      </div>
      <div class="item-cell cell-border marbtm12">
        <div class="item-tit">权重</div>
        <div class="item-cell-rig"><input type="number" :disabled="route.query.type === 'look'" v-model="formData.Rank" placeholder="请输入权重" class="cell-rig-input" /></div>
      </div>
      <div class="item-cell-two marbtm12">
        <div class="item-cell">
          <div class="item-tit">按时段配置</div>
          <nut-switch :disable="route.query.type === 'look'" v-model="formData.OpenedPT" />
        </div>
        <template v-if="formData.OpenedPT">
          <div class="item-cell">活动有效期内按以下配置时段循环开启秒杀活动</div>
          <div class="btns-wrap">
            <button :class="['btn-normal', { cur: formData.PartTimeList.includes(item.id) }]" v-for="(item, index) in btnList" :key="index" @click="handleBtns(item.id)">{{ item.name }}</button>
          </div>
        </template>
        <div class="item-cell" v-if="formData.OpenedPT">
          <div class="item-tit">配置单日时段</div>
          <nut-switch :disable="route.query.type === 'look'" v-model="formData.openedDPT" />
        </div>
        <template v-if="formData.openedDPT && formData.OpenedPT">
          <div class="item-cell" v-for="(item, index) in formData.DPTList" :key="index">
            <div class="item-cell-peridBtns" @click="handleShowTimePicker('TimeBegin', index)">{{ item.TimeBegin != '' ? item.TimeBegin : '请选择时间段' }}</div>
            -
            <div class="item-cell-peridBtns" @click="handleShowTimePicker('TimeEnd', index)">{{ item.TimeEnd != '' ? item.TimeEnd : '请选择时间段' }}</div>
            <div class="icon iconmar icon-trash" @click="handleDeletDptList(index)">删除</div>
          </div>
          <div class="cell-btns" @click="handleAddPeridTime">+添加时间段</div>
        </template>
      </div>
      <div class="item-cell-two">
        <div class="item-cell">
          <div class="item-tit">选择商品</div>
        </div>
        <template v-if="formData.Items.length > 0">
          <div class="item-cell">
            <div class="item-tit">已添加商品</div>
            <div class="item-cell-rig themecolor">{{ chooseProductList.length }}款商品</div>
          </div>
          <div class="cell-btns" @click="handleAddProduct('set')">配置秒杀商品</div>
        </template>
        <div v-if="formData.Items.length < 1" class="cell-btns" @click="handleAddProduct('add')">+添加商品</div>
      </div>
    </div>
    <div class="fixb_btn">
      <div :class="['button btn2', { disabled: !btmbtnCanuse || route.query.type === 'look' }]" @click="handleSubmitFix">提交</div>
    </div>
  </div>
  <nut-popup position="bottom" v-model:visible="showDatepicker">
    <nut-date-picker
      title="请选择"
      v-model="currentDate"
      :min-date="timeType === 'TimeBegin' || timeType === 'TimeEnd' ? minTime : minDate"
      :is-show-chinese="true"
      :type="timeType === 'TimeBegin' || timeType === 'TimeEnd' ? 'hour-minute' : 'datetime'"
      :threeDimensional="false"
      :formatter="formatter"
      @cancel="showDatepicker = false"
      @confirm="popupConfirm"
    >
    </nut-date-picker>
  </nut-popup>
  <nut-action-sheet v-model:visible="showProductDialog" title="选择商品">
    <Search style="margin: 16px 12px" v-madol="searchText" pliaceholder="按商品编码，商品名称检索" @makesure="handleSearch"> </Search>
    <div class="pdialog">
      <template v-if="(setStep == 1 && productList.length) || (setStep == 2 && chooseProductList.length)">
        <van-list sytle="width:100%;height:100%" v-model="pullLoadData.Loading" :finished="pullLoadData.finished" finished-text="以上为全部" @load="onLoadMore">
          <template v-if="setStep == 1">
            <div :class="['p-item', { disitem: item.IsJoin }]" v-for="(item, index) in productList" :key="item.ProductID">
              <div class="p-item-tp">
                <nut-checkbox v-model="item.checked" :disabled="item.IsJoin"></nut-checkbox>
                <img class="p-item-img" :src="item.PhotoFullUrl" />
                <div class="p-item-rig">
                  <div class="p-item-tit">{{ item.ProductName }}</div>
                  <div class="p-item-sub">{{ item.PropertyValueNames }}</div>
                  <div class="rig-btm">
                    <div class="p-item-price">售价：{{ item.SumPrice }}</div>
                  </div>
                </div>
              </div>
            </div>
          </template>
          <template v-else>
            <div :class="['p-item', { disitem: item.IsJoin }]" v-for="(item, index) in chooseProductList" :key="item.ProductID">
              <div class="p-item-tp">
                <img class="p-item-img" :src="item.PhotoFullUrl" />
                <div class="p-item-rig">
                  <div class="p-item-tit">{{ item.ProductName }}</div>
                  <div class="p-item-sub">{{ item.PropertyValueNames }}</div>
                  <div class="rig-btm">
                    <div class="p-item-price">售价：{{ item.SumPrice }}</div>
                    <div>库存{{ item.StoreCount }}</div>
                  </div>
                </div>
                <div class="item-tp-mark" @click="handleDeleteChoose(index, item.SpecID)">
                  <div class="icon icon-trash"></div>
                </div>
              </div>
              <div class="p-item-btm" v-if="item.checked">
                <div class="btm-cell marbtm12">
                  <div class="btm-cell-tit">秒杀价格：</div>
                  <nut-input input-align="center" v-model="item.SeckillPrice" class="cell-input" placeholder="请输入秒杀价格" type="number" />
                  <div class="btm-cell-unit">元</div>
                </div>
                <div class="btm-cell marbtm12">
                  <div class="btm-cell-tit">秒杀库存：</div>
                  <nut-input input-align="center" v-model="item.SeckillStock" class="cell-input" placeholder="请输入秒杀库存" type="digit" />
                  <div class="btm-cell-unit">件</div>
                </div>
                <div class="btm-cell">
                  <div class="btm-cell-tit">权重：</div>
                  <nut-input input-align="center" v-model="item.Rank" class="cell-input" placeholder="请输入权重" type="digit" />
                  <div class="btm-cell-unit"></div>
                </div>
              </div></div
          ></template>
        </van-list>
      </template>
      <template v-else>
        <div class="no-data-con">
          <img class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6ao53eff-4122-4ef7-8c85-f4285fd1febb.png" alt="" />
          <p class="no-data-text">暂无数据</p>
        </div>
      </template>
    </div>
    <div class="fixb_btn">
      <template v-if="setStep == 1">
        <div :class="['button btn2', { disabled: chooseProductList.length < 1 && copychooseProductList.length < 1 }]" @click="handleSubmit('next')">下一步</div>
      </template>
      <template v-else>
        <div class="button btn1" @click="handleSubmit('forward')">{{ addType === 'set' ? '添加商品' : '上一步' }}</div>
        <div :class="['button btn2', { disabled: chooseProductList.length < 1 }]" @click="handleSubmit('submit')">保存</div>
      </template>
    </div>
  </nut-action-sheet>
</template>
<script lang="ts" setup>
import { showDialog, showToast } from '@nutui/nutui'
import { useDebounce } from '@/utils/common'
const { proxy } = getCurrentInstance() as any
const route = useRoute()
const router = useRouter()
const activeId = ref(route.query.id || '') //编辑 时候有id，新增无
const setStep = ref(1)
const productList = ref<any>([])
const chooseProductList = ref<any>([])
const detailProductList = ref([])
//处理商品选择以及秒杀配置
const pullLoadData = ref({
  Loading: false,
  finished: false,
  pageIndex: 1,
  pageSize: 10,
})
const formData = ref({
  MallID: useUserStore().mid,
  ShopID: useUserStore().sid,
  ActivityType: 2,
  Name: '',
  ActivityDate: '',
  Period: '',
  BeginTime: '',
  EndTime: '',
  IsOnline: false,
  Items: [],
  Status: 0,
  Rank: 0,
  OpenedPT: false,
  PartTimeList: [] as any,
  openedDPT: false,
  DPTList: [] as any,
  CreateTime: '',
  CreatorID: 0,
  Creator: '',
  UpdateTime: '',
  UpdatorID: 0,
  Updator: '',
})
const searchText = ref('')
const btmbtnCanuse = computed(() => {
  return formData.value.BeginTime != '' && formData.value.EndTime != '' && formData.value.Items?.length > 0 && formData.value.Name != ''
})
const copychooseProductList = computed(() => {
  return productList.value.filter((item: any) => item.checked)
})
onMounted(() => {
  if (activeId.value !== '') {
    getData()
  }
})

async function getData() {
  const res: any = await getSeckillActiveDetailApi({
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    ID: activeId.value,
  })

  if (res.Code === 1) {
    formData.value = { ...formData.value, ...res.Data.seckill }
    res.Data.seckillItems.forEach((item: any) => {
      item.checked = true
    })
    formData.value.OpenedPT = formData.value.PartTimeList.length > 0
    formData.value.openedDPT = formData.value.OpenedPT && formData.value.DPTList.length > 0
    formData.value.Items = res.Data.seckillItems
    chooseProductList.value = res.Data.seckillItems
    detailProductList.value = res.Data.seckillItems
  } else {
    showToast.text(res.Message || '获取详情失败')
  }
}
async function getSeckillProductList() {
  showToast.loading('加载中')
  if (pullLoadData.value.finished || pullLoadData.value.Loading) return
  pullLoadData.value.Loading = true
  const res: any = await getSeckillProductListApi({
    STime: formData.value.BeginTime,
    ETime: formData.value.EndTime,
    Keyword: searchText.value,
    PageIndex: pullLoadData.value.pageIndex,
    PageSize: 10,
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    ProductIDs: [],
    jsFunc: '',
    IsInit: false,
    IsFilterBannedShop: true,
  })
  pullLoadData.value.Loading = false
  if (res.Code === 1) {
    showProductDialog.value = true
    //详情会返回需要处理选中
    if (res.Data?.Products.length < pullLoadData.value.pageSize) {
      pullLoadData.value.finished = true
      pullLoadData.value.Loading = false
    }
    if (res.Data?.Products.length == 0 && pullLoadData.value.pageIndex == 1) {
      pullLoadData.value.Loading = false
      return
    }
    if (res?.Data?.Products.length > 0) {
      res.Data.Products.forEach((item: any) => (item.Rank = 0))
      productList.value = productList.value?.concat(res.Data.Products)
      pullLoadData.value.Loading = false
    }
    pullLoadData.value.pageIndex += 1
    pullLoadData.value.Loading = false
    showToast.hide()
  } else {
    showToast.hide()
    pullLoadData.value.Loading = false
    showToast.text(res.Message || '获取失败')
  }
}
function handleSubmit(type: string) {
  if (type === 'next') {
    setStep.value = 2
    chooseProductList.value = detailProductList.value.concat(productList.value.filter((item: any) => item.checked))
    chooseProductList.value.forEach((item: any) => {
      item.Rank = item.Rank || 0
      item.SeckillPrice = item.SeckillPrice || 0
      item.SeckillStock = item.SeckillStock || 0
    })
  } else if (type === 'forward') {
    setStep.value = 1
  } else {
    //submit
    if (chooseProductList.value?.length < 1) return
    formData.value.Items = chooseProductList.value
    showProductDialog.value = false
  }
}
const handleSubmitFix = useDebounce(async () => {
  if (route.query.type === 'look') return
  //时段配置校验
  if (formData.value.OpenedPT) {
    if (formData.value.PartTimeList.length < 1) {
      showToast.warn('请选择时段配置')
      return
    }
  } else {
    formData.value.PartTimeList = []
  }
  //单日时段校验
  if (formData.value.openedDPT) {
    const isemp = formData.value.DPTList.some((item: any) => item.TimeBegin === '' || item.TimeEnd === '')
    if (formData.value.DPTList.length < 1 || isemp) {
      showToast.warn('请填写每日时段')
      return
    }
  } else {
    formData.value.DPTList = []
  }
  formData.value.Items.forEach((item: any) => (item.Price = item.SeckillPrice))
  const res: any = await saveSeckillActiveApi({
    ...formData.value,
  })
  if (res?.Code === 1) {
    showToast.text('提交成功')
    router.back()
  } else {
    showDialog({
      title: '',
      content: res?.Message,
      okText: '确定',
      noCancelBtn: true,
      onCancel: () => {},
      onOk: async () => {},
    })
  }
})
//删除选中的商品
function handleDeleteChoose(index: number, id: string) {
  chooseProductList.value.splice(index, 1)
  chooseProductList.value = chooseProductList.value
  productList.value.forEach((item: any) => {
    if (item.SpecID === id && item.checked) {
      item.checked = false
    }
  })
}
const showProductDialog = ref(false)
const addType = ref('')

function handleAddProduct(type: string) {
  if (route.query.type === 'look') return
  if (type === 'add' && (formData.value.BeginTime === '' || formData.value.EndTime === '')) {
    //新增配置商品
    showToast.text('清先选择活动开始时间以及结束时间')
    return
  }
  addType.value = type
  setStep.value = type === 'add' ? 1 : 2
  reloadList()
}
function reloadList() {
  pullLoadData.value.Loading = false
  pullLoadData.value.finished = false
  pullLoadData.value.pageIndex = 1
  productList.value = []
  getSeckillProductList()
}
function onLoadMore() {
  if (setStep.value == 2) {
    return
  }
  getSeckillProductList()
}
//搜索商品
function handleSearch(e) {
  searchText.value = e
  reloadList()
}
//处理日期以及时间段的时间选择
const btnList = ref([
  { name: '周一', id: 1, cur: false },
  { name: '周二', id: 2, cur: false },
  { name: '周三', id: 3, cur: false },
  { name: '周四', id: 4, cur: false },
  { name: '周五', id: 5, cur: false },
  { name: '周六', id: 6, cur: false },
  { name: '周日', id: 7, cur: false },
])
function handleBtns(index: number) {
  if (route.query.type === 'look') return
  formData.value.PartTimeList.includes(index) ? formData.value.PartTimeList.splice(formData.value.PartTimeList.indexOf(index), 1) : formData.value.PartTimeList.push(index)
}
function handleAddPeridTime() {
  if (formData.value.DPTList.length >= 5) {
    showToast.text('最多支持配置五个时段')
    return
  }
  formData.value.DPTList.push({ TimeBegin: '', TimeEnd: '' })
}
const minDate = new Date()
const minTime = new Date(new Date().getFullYear(), 0, 1)
const currentDate = ref(new Date(2022, 4, 10, 10, 10))
const currentTime = ref(new Date(2022, 4, 10, 10, 10))
const timeType = ref('BeginTime')
const showDatepicker = ref(false)
const DpttimeIndex = ref(0)
const formatter = (type: string, option) => {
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

function handleShowTimePicker(type: string, index: number) {
  if (route.query.type === 'look') return
  showDatepicker.value = true
  timeType.value = type
  if (timeType.value === 'TimeBegin' || timeType.value === 'TimeEnd') {
    DpttimeIndex.value = index
    currentTime.value = new Date(formData.value.DPTList[index][type])
  } else {
    currentDate.value = new Date(formData.value[timeType.value])
  }
}
function handleDeletDptList(index: number) {
  formData.value.DPTList?.splice(index, 1)
}
const popupConfirm = ({ selectedValue, selectedOptions }) => {
  if (timeType.value === 'BeginTime' || timeType.value === 'EndTime') {
    let date = selectedValue.slice(0, 3).join('-')
    let time = selectedValue.slice(3).join(':')
    formData.value[timeType.value] = `${date}  ${time}:${timeType.value === 'BeginTime' ? '00' : '59'}`
  } else {
    selectedValue = selectedValue.splice(0, 2)
    formData.value.DPTList[DpttimeIndex.value][timeType.value] = selectedValue.join(':')
  }
  showDatepicker.value = false
}
</script>
<style lang="scss" scoped>
.bg {
  height: 6vh;
}

.pg {
  margin: 12px;

  .list-item {
    background: #fff;
    box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px 8px 0 0;
    padding: 16px 12px;
    padding-bottom: 64px;

    .item-cell {
      @include flexform(2);
      font-size: 14px;
      color: #606267;
      padding-bottom: 12px;

      .icon {
        font-size: 12px;

        &.iconmar {
          margin-left: 12px;
          margin-right: 5px;
        }
      }

      .item-tit {
        font-size: 14px;
        color: #333;
        font-weight: 500;
      }

      .item-cell-rig {
        color: #616268;
        display: flex;
        align-items: center;

        &.themecolor {
          color: $theme-color;
          font-size: 14px;
        }

        .cell-rig-input {
          text-align: right;
          width: 280px;
        }

        .icon {
          font-size: 12px;
          font-weight: 500;
        }
      }

      .item-cell-peridBtns {
        width: 125px;
        height: 30px;
        line-height: 30px;
        text-align: center;
        background: #efefef;
        border-radius: 8px;
        font-size: 12px;
        color: #606266;
      }
    }

    .item-cell-two {
      .btns-wrap {
        display: grid;
        grid-template-columns: auto auto auto auto;
        grid-template-rows: repeat(2, 40px);
        margin: 12px 0;

        .btn-normal {
          border: 1px solid rgba(227, 227, 227, 1);
          border-radius: 4px;
          width: 70px;
          height: 30px;
          line-height: 30px;
          font-size: 12px;
          color: #606266;

          &.cur {
            border: 0;
            background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
            color: #fff;
          }
        }
      }
    }

    .cell-border {
      border-bottom: 2px solid rgba(244, 244, 244, 1);
    }
  }

  .cell-btns {
    width: 100%;
    height: 36px;
    line-height: 36px;
    border-radius: 18px;
    background: rgba(55, 170, 252, 0.15);
    font-size: 14px;
    color: #37acfe;
    font-weight: 500;
    text-align: center;
  }
}

.pdialog {
  height: 400px;
  padding: 16px 12px 64px;
  overflow-y: scroll;

  .p-item {
    margin-bottom: 12px;
    background: #fff;
    box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px;
    position: relative;
    padding: 16px 12px 12px;

    &.disitem {
      background: #eee;
      opacity: 0.3;
    }

    &.cur {
      background: #eee;
    }

    .p-item-tp {
      display: flex;
      margin-bottom: 12px;

      .p-item-img {
        width: 70px;
        height: 70px;
        border-radius: 8px;
        margin-right: 6px;
      }

      .p-item-rig {
        width: 240px;

        .p-item-tit {
          font-size: 16px;
          color: #333;
          font-weight: 500;
          @include ellipsis(2);
        }

        .p-item-sub {
          font-size: 12px;
          color: #666;
          margin-top: 4px;
        }

        .rig-btm {
          display: flex;
          color: #666;
          font-size: 12px;
          margin-top: 8px;

          .p-item-price {
            color: $theme-color;
            font-size: 12px;
            font-weight: 500;
            margin-right: 36px;
          }
        }
      }

      .item-tp-mark {
        position: absolute;
        top: 0;
        right: 0;
        width: 28px;
        height: 28px;
        border-radius: 0 12px 0 32px;
        background: #e5e5e5;
        display: flex;
        align-items: center;
        justify-content: center;

        .icon {
          font-size: 10px;
        }
      }
    }

    .p-item-btm {
      display: flex;
      align-items: center;
      margin-bottom: 12px;
      @include flexform(1, 'column');

      .btm-cell {
        font-size: 14px;
        color: #333;
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100%;

        .btm-cell-tit {
          width: 80px;
          text-align: right;
        }

        .btm-cell-unit {
          width: 20px;
        }

        .cell-input {
          width: 180px;
          background: #eee;
          border-radius: 8px;
          color: #000;
          margin: 0 12px;
        }
      }
    }
  }
}

.marbtm12 {
  margin-bottom: 12px;
}

.fixb_btn {
}
</style>
