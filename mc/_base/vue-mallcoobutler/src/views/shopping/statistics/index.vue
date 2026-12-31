<template>
  <div class="pview">
    <div class="pg">
      <div class="selectdiv">
        <div class="btnontit">下单时间</div>
        <div class="selectdiv_scroll">
          <div :class="['btnsone', 'nolimitwidth', { btnscur: popcurbtns === '1' }]" @click="handleBtns('1')">近7天</div>
          <div :class="['btnsone', 'nolimitwidth', { btnscur: popcurbtns === '2' }]" @click="handleBtns('2')">近30天</div>
          <div :class="['btnsone', 'nolimitwidth', { btnscur: ['3', '4', '5'].includes(popcurbtns) }]" @click="handleBtns('3')">
            {{ ['3', '4', '5'].includes(popcurbtns) && !!orderdayShow[0] ? `${orderdayShow[0]}至${orderdayShow[1]}` : '筛选' }}
            <RectDown class="icond" />
          </div>
        </div>
      </div>
      <div class="pgtime">{{ orderdayShow[0] }} 至 {{ orderdayShow[1] }}</div>
      <div class="selectdiv">
        <div class="btnontit">订单状态</div>
        <div class="selectdiv_scroll">
          <div v-for="(item, index) in orderStatusArr" :key="`${item.value}orderstatus`" :class="['btnsone', 'nolimitwidth', { btnscur: item.cur }]" @click="handleOrderBtns(index)">{{ item.name }}</div>
        </div>
      </div>
      <div class="datadiv">
        <div class="datadiv_tp dis_flex">
          <div class="tp_lf dis_flex">
            <div class="info_view">
              <div class="info_tit">当前交易金额</div>
              <div class="info_sub">
                <div class="info_sub_mark">¥</div>
                <nut-price size="large" class="info_sub_white" :price="responsdata.TotalPrice" thousands :need-symbol="false" />
              </div>
            </div>
          </div>
          <van-image class="tp_ri" radius="8" width="44" height="44" v-if="shopDetail?.Logo != ''" :src="shopDetail.Logo"> </van-image>
        </div>
        <div class="datadiv_bt dis_flex">
          <div class="info_view">
            <div class="info_tit">当前实收金额</div>
            <div class="info_sub flexend">
              <div class="info_sub_mark">¥</div>
              <nut-price class="info_sub_white" :price="responsdata.realIncome" thousands :need-symbol="false" />
            </div>
          </div>
          <div class="info_sepreate"></div>
          <div class="info_view">
            <div class="info_tit">当前退款总额</div>
            <div class="info_sub flexend">
              <div class="info_sub_mark">¥</div>
              <nut-price class="info_sub_white" :price="responsdata.ReturnTotalPrice" thousands :need-symbol="false" />
            </div>
          </div>
          <div class="info_view">
            <div class="info_tit">当前优惠金额</div>
            <div class="info_sub flexend">
              <div class="info_sub_mark">¥</div>
              <nut-price class="info_sub_white" :price="responsdata.TotalPrmotionPrice" thousands :need-symbol="false" />
            </div>
          </div>
        </div>
      </div>
      <div class="menudiv" v-for="(item, index) in list" :key="`${index}list`">
        <div class="menudiv_tit">{{ item.tit }}</div>
        <div class="menudiv_sub">
          <div class="info_view subwidht" v-for="items in item.btmlist" :key="`${items.tit}item`">
            <div class="info_tit info_view_gray">
              {{ items.tit }}
              <van-popover v-model:show="items.showPopover" placement="right-end">
                <div class="popinfo">支付成功的订单笔数，不包含取消的订单和订单自动关闭的订单</div>
                <template #reference>
                  <div v-if="items.showinfo" style="margin-left: 2px" @click="handlePopview(item)">
                    <van-icon name="info-o"></van-icon>
                  </div>
                </template>
              </van-popover>
            </div>
            <div class="info_sub info_sub_gray flexend">
              <div v-if="items.ismomey" class="info_sub_mark">¥ <nut-price class="info_sub_gray" :price="items.value" thousands :need-symbol="false" /></div>
              <div v-else>{{ items.value }}</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
  <nut-popup position="bottom" :safe-area-inset-bottom="true" round :style="{ height: popcurbtns === '5' ? '700px' : '470px' }" v-model:visible="showdia">
    <div class="popdiv">
      <div class="popdiv_tit">选择时间</div>
      <div class="popdiv_btns">
        <div :class="['btnsone', 'onewidth', { btnscur: popcurbtns === '3' }]" @click="handlepopbtns('3')">自然月</div>
        <div :class="['btnsone', 'onewidth', { btnscur: popcurbtns === '4' }]" @click="handlepopbtns('4')">自然日</div>
        <div :class="['btnsone', 'onewidth', { btnscur: popcurbtns === '5' }]" @click="handlepopbtns('5')">自定义</div>
      </div>
      <div class="popdiv_selfmake" v-if="popcurbtns === '5'">
        <div :class="['self_line', { self_line_cur: orderdayShow[0] != '' }]">
          {{ orderdayShow[0] != '' ? orderdayShow[0] : '开始时间' }}
        </div>
        <div class="self_to">至</div>
        <div :class="['self_line', { self_line_cur: orderdayShow[1] != '' }]">
          {{ orderdayShow[1] != '' ? orderdayShow[1] : '开始时间' }}
        </div>
      </div>
      <div class="popdiv_selfmake margint" v-if="popcurbtns === '5'">
        <div class="self_tit">最长可统计时间跨度90天以内的交易</div>
        <div class="self_sub"><van-icon name="delete-o" @click="handleResetDate" /> 重置</div>
      </div>
      <div class="popdiv_picker" v-if="['3', '4'].includes(popcurbtns)">
        <!-- year-month -->
        <nut-date-picker :formatter="formatter" v-model="val" :max-date="max" :three-dimensional="false" :show-toolbar="false" :type="popcurbtns === '3' ? 'year-month' : 'date'" @change="change"></nut-date-picker>
      </div>
      <div class="popdiv_picker" v-if="popcurbtns === '5'">
        <nut-calendar-card v-model="orderdays" type="range" @change="calendarConfirm" :endDate="new Date()"></nut-calendar-card>
      </div>
      <div class="popdiv_selfmake margint">
        <nut-button class="vanbtn" type="default" @click="showdia = false">取消</nut-button>
        <nut-button class="vanbtn" type="info" @click="handleSure">确定</nut-button>
      </div>
    </div>
  </nut-popup>
</template>
<script lang="ts" setup>
import { formatImgUrl } from '@/utils/img'
import { dateFormat, isNullOrEmpty } from '@/utils/common'
import { RectDown, Tips } from '@nutui/icons-vue'
import { showDialog, showToast, CalendarCard, CalendarCardDay } from '@nutui/nutui'
import dayjs from 'dayjs'
const use_Router = useRouter()
const showdia = ref(false)
const max = new Date(dayjs().toDate())
const min = new Date(dayjs().subtract(30, 'day').toDate())
const val = ref(new Date(dayjs().toDate()))
const popcurbtns = ref('1')
const responsdata = ref<any>({})
const shopDetail = ref<any>({ Logo: '' })
const orderStatusArr = ref([
  { name: '全部', value: '0', cur: true },
  { name: '已支付', value: '2', cur: false },
  { name: '已受理', value: '3', cur: false },
  { name: '已发货', value: '4', cur: false },
  { name: '成功交易订单', value: '8', cur: false },
])
const orderStatus = ref('0')
const orderdayShow = ref<any>([dayjs().subtract(7, 'day').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])
const orderdays = ref<any>([dayjs().subtract(7, 'day').toDate(), dayjs().toDate()])
const list = ref<any>()
onMounted(() => {
  getdata()
  getshop()
})
const getshop = async () => {
  const res: any = await getshopInforApi({
    ID: useUserStore().sid,
    MallID: useUserStore().mid,
    Source: 0,
  })
  if (res?.m === 1 && res?.d) {
    const result = res.d
    result.Logo = isNullOrEmpty(result.Logo) ? '' : formatImgUrl(result.Logo, 88, 88)
    shopDetail.value = result
  }
}
const getdata = async () => {
  const res: any = await getShoppingStatisticsListApi({
    mallId: useUserStore().mid,
    TimeType: popcurbtns.value,
    orderDate: dayjs(orderdays.value[0]).format('YYYY-MM-DD'),
    completeDate: dayjs(orderdays.value[1]).format('YYYY-MM-DD'),
    orderStatus: orderStatus.value,
    shopId: useUserStore().sid || 0,
    pageIndex: 1,
    pageSize: 10,
  })
  if (res.Code === 1 && res?.Data) {
    let result = res?.Data?.TotalData
    result.realIncome = result.TotalPrice - result.ReturnTotalPrice
    responsdata.value = result
    list.value = [
      {
        tit: '订单概况',
        btmlist: [
          { tit: '订单笔数', showinfo: true, value: result.OrderCount, ismomey: false },
          { tit: '订单人数', showinfo: false, value: result.OrderPerson, ismomey: false },
          { tit: '成本总价', showinfo: false, value: result.CostPrice, ismomey: true },
        ],
      },

      {
        tit: '退款信息',
        btmlist: [
          { tit: '成功退款金额', showinfo: false, value: result.ReturnTotalPrice, ismomey: false },
          { tit: '成功退款笔数', showinfo: false, value: result.ReturnOrderCount, ismomey: false },
          { tit: '成功退款人数', showinfo: false, value: result.ReturnOrderPerson, ismomey: false },
        ],
      },
      {
        tit: '优惠信息',
        btmlist: [
          { tit: '优惠券优惠金额', showinfo: false, value: result.CouponPromotion_Price, ismomey: true },
          { tit: '秒杀优惠金额', showinfo: false, value: result.SeckillPromotion_Price, ismomey: true },
          { tit: '满减优惠金额', showinfo: false, value: result.MoneyOffPromotion_Price, ismomey: true },
          { tit: '拼团优惠金额', showinfo: false, value: result.GroupPromotion_Price, ismomey: true },
          { tit: '会员权益优惠金额', showinfo: false, value: result.MemberPromotion_Price, ismomey: true },
          { tit: '积分抵现优惠金额', showinfo: false, value: result.PointsCashPromotion_Price, ismomey: true },
          { tit: '勋章优惠金额', showinfo: false, value: result.MedalPromotion_Price, ismomey: true },
          { tit: '优惠补差金额', showinfo: false, value: result.SC_Price, ismomey: true },
        ],
      },
    ]
  }
}
const handleOrderBtns = (indexs: number) => {
  orderStatusArr.value.forEach((item: any, index: number) => {
    item.cur = index === indexs
    if (indexs === index) {
      orderStatus.value = item.value
    }
  })
  getdata()
}
const handleResetDate = () => {
  orderdayShow.value = []
  orderdays.value = []
}
const handleBtns = (type: any) => {
  const curday = dayjs()
  if (type === '1') {
    //近7天
    orderdays.value = [dayjs().subtract(7, 'day').toDate(), curday.toDate()]
    orderdayShow.value = [dayjs().subtract(7, 'day').format('YYYY-MM-DD'), curday.format('YYYY-MM-DD')]
  } else if (type === '2') {
    //近30天
    orderdays.value = [dayjs().subtract(30, 'day').toDate(), curday.toDate()]
    orderdayShow.value = [dayjs().subtract(30, 'day').format('YYYY-MM-DD'), curday.format('YYYY-MM-DD')]
  }
  if (type === '3') {
    showdia.value = true
  }
  popcurbtns.value = type
  if (['1', '2'].includes(type)) {
    getdata()
  }
}
const handlepopbtns = (type: any) => {
  popcurbtns.value = type
  if (type === '5') {
    handleResetDate()
  }
}
const calendarConfirm = (values: any) => {
  const start = dateFormat(values[0], 'yyyy-MM-dd')
  let end = isNullOrEmpty(values[1]) ? '' : values[1]
  if (!isNullOrEmpty(values[1])) {
    orderdays.value = [values[0], end]
    end = dateFormat(end, 'yyyy-MM-dd')
  }
  orderdayShow.value = [start, end]
}

const change = ({ selectedValue, selectedOptions }) => {
  console.log(selectedValue, selectedOptions)
  const choosedate = selectedValue.join('-')
  if (popcurbtns.value == '3') {
    const month = [dayjs(choosedate).startOf('month').format('YYYY-MM-DD'), dayjs(choosedate).endOf('month').format('YYYY-MM-DD')]
    orderdays.value = [dayjs(choosedate).startOf('month').toDate(), dayjs(choosedate).endOf('month').toDate()]
    orderdayShow.value = month
  } else if (popcurbtns.value == '4') {
    orderdays.value = [dayjs(choosedate).toDate(), dayjs(choosedate).toDate()]
    orderdayShow.value = [choosedate, choosedate]
  }
}
const handleSure = () => {
  if (popcurbtns.value === '5') {
    //自定义
    const start = orderdayShow.value[0]
    let end = orderdayShow.value[1]

    if (!isNullOrEmpty(end)) {
      const cha = dayjs(end).diff(dayjs(start), 'day')
      if (cha > 90) {
        showToast.fail('最多可查询90天内的交易')
        return
      }
    } else {
      showToast.fail('请选择时间段')
      return
    }
  }
  showdia.value = false
  getdata()
}
const handlePopview = (item: any) => {
  item.showPopover = true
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
.pview {
  background: rgba(240, 240, 240);
  width: 100%;
  height: 100vh;
}

.pg {
  margin: 12px;

  .selectdiv {
    display: flex;
    align-items: center;
    margin-bottom: 12px;

    .btnontit {
      font-size: 11px;
      color: #444;
      margin-right: 12px;
      white-space: nowrap;
    }

    .selectdiv_scroll {
      width: 330px;
      display: flex;
      align-items: center;
      overflow-x: scroll;
    }
  }

  .pgtime {
    font-size: 10px;
    color: #999;
    margin: 12px 0 12px 60px;
  }

  .dis_flex {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .info_sepreate {
    width: 1px;
    height: 32px;
    background: rgba(255, 255, 255, 0.2);
  }

  .info_view {
    font-size: 11px;
    display: flex;
    flex-direction: column;
    color: rgba(255, 255, 255, 0.8);

    &_gray {
      color: #909399;
    }

    .info_tit {
      margin-bottom: 8px;
      display: flex;
      align-items: center;
    }

    .info_sub {
      font-size: 17px;
      font-weight: 700;
      color: #fff;
      display: flex;

      &_gray {
        color: #333;
      }

      &_white {
        color: #fff;
      }

      &.flexend {
        align-items: center;
      }

      &_mark {
        font-size: 12px;
        font-weight: 600;
        margin: 2px 2px 0 0;
      }
    }
  }

  .datadiv {
    margin: 12px 0 8px 0;

    &_tp {
      padding: 28px 20px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 8px 8px 0 0;

      .tp_ri {
        width: 46px;
        height: 46px;
        padding: 4px;
        // border:1px solid #2681ee;
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        border-radius: 8px;
      }
    }

    .datadiv_bt {
      background-image: linear-gradient(90deg, #2681ee 0%, #0b52d8 100%);
      border-radius: 0 0 8px 8px;
      padding: 12px 20px;
    }
  }

  .menudiv {
    padding: 20px 12px;
    background: #fff;
    border-radius: 8px;
    margin-bottom: 8px;

    &_tit {
      font-size: 14px;
      color: #333;
      font-size: 500;
      margin-bottom: 16px;
    }

    &_sub {
      display: flex;
      align-items: center;
      flex-wrap: wrap;
      .subwidht {
        width: calc(100% / 3);
        margin-bottom: 16px;
      }
    }
  }
}

.popdiv {
  padding: 0 20px;

  &_tit {
    font-size: 16px;
    font-weight: 500;
    color: #444;
    margin: 16px 20px;
    text-align: center;
  }

  &_btns {
    width: 100%;
    display: flex;
    align-items: center;
    justify-content: space-evenly;
    margin-bottom: 40px;
  }

  &_selfmake {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 12px;

    .self_line {
      color: #ccc;
      font-size: 18px;
      position: relative;
      width: 140px;
      text-align: center;

      &::after {
        content: '';
        position: absolute;
        left: 0;
        right: 0;
        bottom: -12px;
        /* 调整这个值来设置距离 */
        height: 1px;
        background: #909399;
      }

      &_cur {
        font-size: 18px;
        color: #4b9cff;
        font-weight: 600;

        &::after {
          content: '';
          background: #4b9cff;
        }
      }
    }

    .self_tit {
      font-size: 12px;
      color: #e6a23c;
    }

    .self_sub {
      font-size: 12px;
      color: #2b2f32;
    }
  }
}

.btnsone {
  background: #fff;
  color: #333;
  font-size: 13px;
  border: 1px solid rgba(151, 151, 151, 0.08);
  border-radius: 14px;
  height: 28px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-right: 6px;

  &.btnscur {
    background: #e2f1ff;
    color: #4b9cff;
    font-weight: 600;
    border: 1px solid rgba(75, 156, 255, 0.2);
  }

  &.onewidth {
    width: 104px;
    border: 1px solid rgba(151, 151, 151, 0.21);
  }

  &.nolimitwidth {
    padding: 0 10px;
    white-space: nowrap;
  }

  .icond {
    width: 12px;
    height: 12px;
    margin-left: 4px;
  }
}

.margint {
  margin-top: 24px;
}

.vanbtn {
  width: 150px;
}

.popinfo {
  background: #000;
  color: #fff;
  padding: 8px;
  font-size: 14px;
  width: 240px;
}
</style>
