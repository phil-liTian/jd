<template>
  <div class="bg"></div>
  <div class="pg">
    <Search pliaceholder="请输入订单编号、手机号" @makesure="handleSearch"></Search>
    <nut-row type="flex" align="center" justify="space-between">
      <mc-tabs class="tabs" :tabsarr="tabsarr" :curtab="curtab" @changetabs="changetabs"></mc-tabs>
      <div class="filter" @click="showFilter = true"><nut-image class="ft-img" src="https://i1.mallcoo.cn/sp_mall/71j2of6a-19d7-4383-b686-23bb61b5d692.png" width="14" height="14" />筛选</div>
    </nut-row>
    <div class="list">
      <nut-infinite-loading v-model="table.listLoading" :has-more="!table.isOver" @load-more="loadMore" load-more-txt="已加载全部" v-if="!table.emptyShow">
        <nut-pull-refresh v-model="refresh" @refresh="refreshFun">
          <div class="list-item" v-for="(item, index) in table.pageData" :key="index">
            <div class="item-tp">
              <span class="item-tp-tit"
                >{{ item.OrderNo }}<span class="state-txt" :class="item.stateStyle">{{ item.stateStr }}</span></span
              >
              <div class="item-tp-time">{{ item.OrderTime }}</div>
            </div>
            <div class="item-name">{{ item.Name }}</div>
            <div class="item-order">下单人昵称：{{ item.NickName }}</div>
            <div class="item-order">
              下单手机号：{{ item.MobileStr }}<span class="item-order-pay">{{ item.payStr }}</span>
            </div>
            <div class="item-btm" v-if="showApprove">
              <div class="btn">审核驳回</div>
              <div class="btn btn-theme">审核通过</div>
            </div>
          </div>
        </nut-pull-refresh>
      </nut-infinite-loading>
      <nut-empty v-if="table.emptyShow" description="暂无数据"></nut-empty>
    </div>
    <nut-popup position="bottom" round :style="{ height: '30%' }" @click-overlay="filterDataCancel" v-model:visible="showFilter">
      <div class="filter-pop-tit">时间段筛选</div>
      <nut-form class="popup-lay" :model-value="filterData" ref="filterDataForm">
        <nut-row type="flex" align="center" justify="space-between">
          <div>
            <nut-form-item label-width="0" label=" " prop="StartTime" required :rules="[{ required: true, message: '请选择开始日期' }]">
              <div class="time-bg" :class="filterData.StartTime ? 'cur' : ''" @click="handleShowDatePicker('StartTime', filterData.StartTime)">
                {{ filterData.StartTime ? filterData.StartTime : '选择开始时间' }}
              </div>
            </nut-form-item>
          </div>
          <div class="label-tit">-</div>
          <div>
            <nut-form-item label-width="0" label=" " prop="EndTime" required :rules="[{ required: true, message: '请选择结束日期' }]">
              <div class="time-bg" :class="filterData.EndTime ? 'cur' : ''" @click="handleShowDatePicker('EndTime', filterData.EndTime)">
                {{ filterData.EndTime ? filterData.EndTime : '选择结束日期' }}
              </div>
            </nut-form-item>
          </div>
        </nut-row>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="filter-bt" @click="filterDataCancel">取消</div>
          <div class="filter-bt blue" @click="filterDataSubmit">保存</div>
        </nut-row>
      </nut-form>
    </nut-popup>
    <nut-popup position="bottom" v-model:visible="showDatePicker">
      <nut-date-picker title="请选择" v-model="currentDate" is-show-chinese @confirm="popupDateConfirm" @cancel="showDatePicker = false"> </nut-date-picker>
    </nut-popup>
  </div>
</template>
<script lang="ts" setup>
import { TriangleDown } from '@nutui/icons-vue'
import { onMounted, ref, reactive } from 'vue'
import { showToast, showDialog } from '@nutui/nutui'
import { getOrderList } from '@/api/activity'
import { hideMobile } from '@/utils/common'
import { useRouter, useRoute } from 'vue-router'
import { useUserStore } from '@/store/user'
const use_Router = useRouter()
const router = useRoute()
const { proxy } = getCurrentInstance() as any
const refresh = ref(false)
const showFilter = ref(false)
const showApprove = ref(false)
const showDatePicker = ref(false)
const currentDate = ref(new Date())
const dateType = ref('')
const searchData = reactive({
  MallID: useUserStore().mid,
  ShopID: useUserStore().sid,
  Keyword: '',
  SearchType: 0,
  StartTime: '',
  EndTime: '',
})
let table = reactive({
  PageIndex: 1,
  PageSize: 10,
  total: 0,
  pageData: [],
  isOver: false,
  listLoading: false,
  emptyShow: false,
})
const filterDataForm = ref()
const filterData = reactive({
  StartTime: '',
  EndTime: '',
})
const tabsarr = ref([
  { name: '全部', realValue: 0, type: 'paneTabs' },
  { name: '待支付', realValue: 1, type: 'paneTabs' },
  { name: '报名成功', realValue: 2, type: 'paneTabs' },
  { name: '退款', realValue: 3, type: 'paneTabs' },
])

const refreshFun = () => {
  table.PageIndex = 1
  table.total = 0
  table.pageData = []
  getList()
}
const handleSearch = (e: any) => {
  searchData.Keyword = e
  refreshFun()
}

const filterDataReset = () => {
  showFilter.value = false
}
const handleShowDatePicker = (type: string, date: string) => {
  showDatePicker.value = true
  dateType.value = type
  currentDate.value = date ? new Date(date) : new Date()
}
const popupDateConfirm = ({ selectedValue, selectedOptions }) => {
  const date = selectedOptions
    .slice(0)
    .map((op: any) => op.value)
    .join('-')
  switch (dateType.value) {
    case 'StartTime':
      filterData.StartTime = date
      break
    case 'EndTime':
      filterData.EndTime = date
      break
  }
  showDatePicker.value = false
}
const filterDataCancel = () => {
  filterData.StartTime = searchData.StartTime
  filterData.EndTime = searchData.EndTime
  showFilter.value = false
}
const filterDataSubmit = () => {
  filterDataForm.value.validate().then(({ valid, errors }: any) => {
    if (valid) {
      searchData.StartTime = filterData.StartTime
      searchData.EndTime = filterData.EndTime
      showFilter.value = false
      refreshFun()
    } else {
      console.log('error submit!!', errors)
    }
  })
}
//获取报名记录列表
const getList = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.PageSize, pageIndex: table.PageIndex },
  }
  const res: any = await getOrderList(req)
  refresh.value = false
  if (res.m === 1) {
    if (res.d) {
      const result = res.d.DataList
      table.total = res.d.TotalCount
      if (result && result.length > 0) {
        result.forEach((element: any) => {
          element.MobileStr = hideMobile(element.Mobile)

          switch (element.PayType) {
            case 0:
              element.payStr = '免费'
              break
            case 1:
              element.payStr = element.Bonus + '积分'
              break
            case 2:
              element.payStr = element.ActualPayAmount + '元'
              break
            case 3:
              element.payStr = element.ActualPayAmount + '元' + '+' + element.Bonus + '积分'
              break
          }
          switch (element.OrderStatus) {
            case 1:
              element.stateStr = '待支付'
              element.stateStyle = ''
              break
            case 2:
              element.stateStr = '已支付'
              element.stateStyle = 'green'
              break
            case 3:
              element.stateStr = '退款待审核'
              element.stateStyle = 'yellow'
              break
            case 4:
              element.stateStr = '已退款'
              element.stateStyle = 'red'
              break
            case 5:
              element.stateStr = '报名成功'
              element.stateStyle = 'green'
              break
            case 6:
              element.stateStr = '已取消'
              element.stateStyle = 'grey'
              break
          }
        })
        table.pageData = table.pageData.concat(result)
        table.PageIndex += 1
      }
      table.emptyShow = table.total === 0
      table.isOver = table.pageData.length === table.total
    } else {
      table.emptyShow = table.PageIndex == 1
    }
  } else {
    showToast.text(res.e)
  }
  table.listLoading = false
}
const changetabs = (e: any) => {
  searchData.SearchType = e.curIndex
  refreshFun()
}
const loadMore = () => {
  if (table.isOver || table.emptyShow) return
  getList()
}
onMounted(() => {
  let date = new Date()
  let year = date.getFullYear()
  let month = date.getMonth() + 1 < 10 ? '0' + (date.getMonth() + 1) : date.getMonth() + 1
  let day = date.getDate() < 10 ? '0' + date.getDate() : date.getDate()
  let lastDate = date.setMonth(date.getMonth() - 1)
  let lastMonth = new Date(lastDate).getMonth() + 1 < 10 ? '0' + (new Date(lastDate).getMonth() + 1) : new Date(lastDate).getMonth() + 1
  searchData.StartTime = `${new Date(lastDate).getFullYear()}-${lastMonth}-${day}`
  searchData.EndTime = year + '-' + month + '-' + day
  filterData.StartTime = searchData.StartTime
  filterData.EndTime = searchData.EndTime
  // 初始进入后加载数据
  getList()
})
</script>
<style lang="scss" scoped>
.bg {
  height: 16vh;
}

.pg {
  margin: 12px;

  .tabs {
    margin: 12px 0 24px;
    display: flex;
    justify-content: space-between;
    width: 80%;
    .tab-item {
      font-size: 14px;
      color: #fff;
      font-weight: 400;
      .tab-icon {
        margin-left: 3px;
        width: 10px;
        height: 10px;
      }
    }
  }
  .filter {
    display: flex;
    font-size: 16px;
    color: #ffffff;
    font-weight: 400;
    align-items: center;
    .ft-img {
      margin: 3px 2px 0 0;
    }
  }

  .list-item {
    background: #fff;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    border-radius: 12px;
    margin-bottom: 12px;
    padding: 16px 12px;
    position: relative;

    .item-del {
      border-radius: 0px 12px 0px 50px;
      background: #e5e5e5;
      position: absolute;
      padding: 2px;
      .icon-trash {
        background: #303133;
        font-size: 15px;
      }
    }

    .item-tp {
      padding-bottom: 13px;
      border-bottom: 2px solid rgba(244, 244, 244, 1);
      margin-bottom: 12px;

      .item-tp-tit {
        font-size: 14px;
        color: #333;
        letter-spacing: 0;
        font-weight: 500;
        margin-bottom: 4px;
        align-items: center;
        display: flex;
        justify-content: space-between;
        .state-txt {
          font-size: 12px;
          color: #38adff;
          font-weight: 500;
          text-align: end;
          &.green {
            color: #67c23a;
          }
          &.yellow {
            color: #e6a23c;
          }
          &.red {
            color: #f56c6c;
          }
          &.grey {
            color: #666666;
          }
        }
      }
      .item-tp-time {
        font-size: 12px;
        color: #666666;
        font-weight: 400;
      }
    }
    .item-name {
      font-size: 16px;
      color: #333333;
      font-weight: 500;
      margin-bottom: 10px;
    }
    .item-order {
      font-size: 12px;
      color: #666666;
      margin-bottom: 5px;
      display: flex;
      justify-content: space-between;
      .item-order-pay {
        color: #000000;
        font-weight: 500;
      }
    }

    .item-btm {
      display: flex;
      align-items: center;
      justify-content: center;
      margin-top: 15px;
      .btn {
        width: 125px;
        height: 40px;
        border-radius: 40px;
        line-height: 40px;
        font-size: 16px;
        color: #303133;
        text-align: center;
        margin-right: 8px;
        background: #e5e5e5;
        &.btn-theme {
          background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
          color: #fff;
          font-weight: 400;
          border: 0;
        }
      }
    }
  }
}
.list {
  overflow-y: scroll;
  height: 85vh;
}
.filter-pop-tit {
  font-size: 16px;
  color: #444444;
  text-align: center;
  line-height: 32px;
  font-weight: 500;
  margin-top: 20px;
}
.popup-lay {
  padding: 0 10px 30px;
  ::v-deep .nut-cell-group__wrap {
    box-shadow: none;
  }
  .time-bg {
    width: 120px;
    background: #efefef;
    border-radius: 8px;
    text-align: center;
    padding: 10px 5px;
    &.cur {
      color: #606266;
    }
  }
  .label-tit {
    font-size: 14px;
    color: #333;
    font-weight: 500;
  }
  .filter-bt {
    background: #e5e5e5;
    border-radius: 20px;
    width: 100%;
    padding: 10px 0;
    font-size: 14px;
    color: #444;
    text-align: center;
    margin: 20px 20px 0 0;
    &.blue {
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      color: #fff;
      margin-right: 0px;
    }
  }
}
</style>
