<template>
  <div>
    <van-search v-model="keyword" :clearable="showfilter" show-action :placeholder="placeholder" @search="handleInput('blur')" @clear="handleInput('cancel')">
      <template #action>
        <div class="searchdiv">
          <div class="searchbtn icon icon-search" @click="handleInput('sure')"></div>
          <van-button color="#5aace2" v-if="showfilter" type="primary" size="small" @click="showdia = true">筛选</van-button>
        </div>
      </template>
    </van-search>
    <nut-popup position="right" :safe-area-inset-bottom="true" round style="top: 100px; width: 380px; height: 680px" v-model:visible="showdia">
      <div class="popdiv">
        <div class="popdiv_tit">按下单时间</div>
        <div class="popdiv_btns">
          <div v-for="(item, index) in btnsarr" :class="['btnsone nolimitwidth', { btnscur: popbutnCurIndex === index }]" @click="handlebtns(index)">
            {{ item.name }}
          </div>
        </div>
        <template v-if="popbutnCurIndex === 2">
          <div class="popdiv_selfmake">
            <div :class="['self_line', { self_line_cur: orderdayShow[0] != '' }]">
              {{ orderdayShow[0] != '' ? orderdayShow[0] : '开始时间' }}
            </div>
            <div class="self_to">至</div>
            <div :class="['self_line', { self_line_cur: orderdayShow[1] != '' }]">
              {{ orderdayShow[1] != '' ? orderdayShow[1] : '结束时间' }}
            </div>
          </div>
          <div class="popdiv_picker">
            <nut-calendar-card v-model="orderdays" type="range" @change="calendarConfirm" :endDate="new Date()"></nut-calendar-card>
          </div>
        </template>
        <div class="popdiv_btms">
          <nut-button class="vanbtn" type="default" style="margin-right: 12px" @click="handleRestbtns">{{ popbutnCurIndex < 2 ? '取消' : '重置' }}</nut-button>
          <nut-button class="vanbtn" type="info" :disabled="popbutnCurIndex === 2 && isNullOrEmpty(orderdayShow[0] || isNullOrEmpty(orderdayShow[1]))" @click="handleSure">确定</nut-button>
        </div>
      </div>
    </nut-popup>
  </div>
</template>
<script lang="ts" setup>
import { dateFormat, isNullOrEmpty } from '@/utils/common'
import { showToast } from '@nutui/nutui'
import dayjs from 'dayjs'
const emit = defineEmits(['inputCallback', 'timeCallback'])
const showdia = ref(false)
const orderdayShow = ref<any>([dayjs().subtract(6, 'month').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])
const orderdays = ref<any>([dayjs().subtract(6, 'month').toDate(), dayjs().toDate()])
const popbutnCurIndex = ref(1)
const btnsarr = ref([
  { name: '3个月内', value: 'three', cur: false },
  { name: '6个月内', value: 'six', cur: true },
  { name: '自定义时段', value: 'all', cur: false },
])
const props = defineProps({
  inputtxt: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: '请输入',
  },
  showfilter: {
    type: Boolean,
    default: true,
  },
})
const keyword = ref(props.inputtxt)
const handleInput = (type: string) => {
  emit('inputCallback', { keyword: keyword.value, timesArr: orderdayShow.value })
}
const calendarConfirm = (values: any) => {
  const start = dayjs(values[0]).format('YYYY-MM-DD HH:mm:ss')
  let end = isNullOrEmpty(values[1]) ? '' : values[1]
  if (!isNullOrEmpty(values[1])) {
    orderdays.value = [values[0], end]
    end = dateFormat(end, 'yyyy-MM-dd HH:mm:ss')
  }
  orderdayShow.value = [start, end]
}
const handleSure = () => {
  if (isNullOrEmpty(orderdayShow.value[0]) || isNullOrEmpty(orderdayShow.value[1])) {
    showToast.fail('请选择时间段')
    return
  } else {
    const start = orderdayShow.value[0]
    let end = orderdayShow.value[1]
    const cha = dayjs(end).diff(dayjs(start), 'year')
    if (cha > 2) {
      showToast.fail('最多可查询2年内的交易')
      return
    }
  }
  emit('inputCallback', { keyword: keyword.value, timesArr: orderdayShow.value })
  showdia.value = false
}
const handleRestbtns = () => {
  if (popbutnCurIndex.value < 2) {
    //取消
    showdia.value = false
  } else {
    // 重置
    orderdayShow.value = ['', '']
    orderdays.value = []
    popbutnCurIndex.value = 1
  }
}
const handlebtns = (indexs: number) => {
  popbutnCurIndex.value = indexs
  if (indexs === 0) {
    const timestart = dayjs().subtract(3, 'month')
    orderdayShow.value = [timestart.format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
    orderdays.value = [timestart.toDate(), dayjs().toDate()]
  } else if (indexs === 1) {
    const timestart = dayjs().subtract(6, 'month')
    orderdayShow.value = [timestart.format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
    orderdays.value = [timestart.toDate(), dayjs().toDate()]
  } else {
    orderdayShow.value = ['', '']
    orderdays.value = []
  }
}
</script>
<style lang="scss">
.searchdiv {
  display: flex;
  align-items: center;

  .searchbtn {
    background: #5aace2;
    color: #fff;
    width: 34px;
    height: 34px;
    line-height: 34px;
    text-align: center;
    border-radius: 3px;
    margin-right: 10px;

    &.icon {
      font-size: 22px;
      color: #fff;
    }
  }
}

.btnsone {
  background: #f4f4f4;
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

.popdiv {
  padding: 0 20px;
  position: relative;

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
    justify-content: center;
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
  }

  &_btms {
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 18px 0;
  }
}
</style>
