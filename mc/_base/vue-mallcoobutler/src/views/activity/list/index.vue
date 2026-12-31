<template>
  <div class="bg"></div>
  <div class="pg">
    <Search pliaceholder="请输入活动名称" @makesure="handleSearch"></Search>
    <div class="tabs">
      <div class="tab-item" v-for="(item, index) in tabsarr" @click="handleTab(index)" :key="index">
        {{ item.name }}
        <TriangleDown class="tab-icon" color="white" size="10" />
      </div>
    </div>
    <div class="cate-lay" v-if="showActiType">
      <div class="left">
        <div class="l-item" :class="item.Seleced ? 'select' : ''" v-for="(item, index) in cateInfo.leftCate" :key="index" @click="handleLeft(index)">
          {{ item.Name }}
          <div class="line" v-if="item.Seleced"></div>
        </div>
      </div>
      <div class="right">
        <div class="r-item" v-for="(item, index) in cateInfo.leftCate[leftCateIdx].rightCate" :class="item.Seleced ? 'select' : ''" :key="index" @click="handleRight(index)">{{ item.Name }}</div>
      </div>
    </div>
    <nut-overlay v-model:visible="showActiType" class="overlay" :lock-scroll="true" duration="0" @click="actiTypeCancel"></nut-overlay>
    <div class="list">
      <nut-infinite-loading v-model="table.listLoading" :has-more="!table.isOver" @load-more="loadMore" load-more-txt="已加载全部" v-if="!table.emptyShow">
        <nut-pull-refresh v-model="refresh" @refresh="refreshFun">
          <div class="list-item" v-for="(item, index) in table.pageData" :key="index">
            <div class="item-tp">
              <div class="item-tp-tit text-ellipsis">{{ item.Name }}</div>
              <div class="item-tp-time">
                <span class="item-tp-ses" :class="item.sessionStyle" v-if="item.sessionStr">{{ item.sessionStr }}</span
                >{{ item.StartTime }} - {{ item.EndTime }}
              </div>
              <div class="item-tp-mark" v-if="item.MerchantReviewStatus === 1" @click="(showDelActivity = true), (delActivityID = item.ActivityID)">
                <div class="icon icon-trash"></div>
              </div>
            </div>
            <div class="item-btm">
              <div class="btn btn-theme" v-if="item.MerchantReviewStatus === 5 || item.MerchantReviewStatus === 15" @click="(showOnOffActivity = true), (onOffActivityID = item.ActivityID), (onOffActivityType = 1)">上线</div>
              <div class="btn btn-fail" v-if="item.MerchantReviewStatus === 2 || item.MerchantReviewStatus === 10" @click="(showOnOffActivity = true), (onOffActivityID = item.ActivityID), (onOffActivityType = 2)">下线</div>
              <div class="btn" @click="edit(item.ActivityID, item.statusStr)" v-if="item.showEdit">编辑</div>
              <div class="btn" @click="check(item.ActivityID)" v-if="item.showCheck">查看</div>
              <div class="btn" @click="gotoRecord(item.ActivityID)" v-if="item.showRecord && item.IsNeedSign">报名记录</div>
              <div class="item-btm-rig" :class="item.statusStyle" @click="showRejectPop(item.RejectRemark, item.MerchantReviewStatus)">
                {{ item.statusStr }}
                <div v-if="item.MerchantReviewStatus === 5" class="icon icon-warning"></div>
              </div>
            </div>
          </div>
        </nut-pull-refresh>
      </nut-infinite-loading>
      <nut-empty v-if="table.emptyShow" description="暂无数据"></nut-empty>
    </div>
    <div class="fixb_btn">
      <div class="button btn2" @click="handleCreate">+创建活动</div>
    </div>

    <nut-popup position="bottom" :style="{ height: '35%' }" round v-model:visible="showActiSess" @click-overlay="sessCancel">
      <div class="pop-lay">
        <div class="pop-tit">场次筛选</div>
        <div class="item-lay">
          <div class="pop-item" :class="item.seleced ? 'select' : ''" v-for="(item, index) in sessions" @click="handleSess(index)" :key="index">{{ item.name }}</div>
        </div>
        <div class="pop-bt" @click="sessConfirm">确定</div>
      </div>
    </nut-popup>
    <nut-popup position="bottom" :style="{ height: '35%' }" round v-model:visible="showActiState" @click-overlay="stateCancel">
      <div class="pop-lay">
        <div class="pop-tit">状态筛选</div>
        <div class="item-lay">
          <div class="pop-item" :class="item.seleced ? 'select' : ''" v-for="(item, index) in states" @click="handleStates(index)" :key="index">{{ item.name }}</div>
        </div>
        <div class="pop-bt" @click="stateConfirm">确定</div>
      </div>
    </nut-popup>
    <nut-popup position="center" round :style="{ width: '70%', padding: '0 10px 10px 10px' }" v-model:visible="showOnOffActivity">
      <div class="popup-lay">
        <div class="pop-tit">确定{{ onOffActivityType == 1 ? '上线' : '下线' }}活动？</div>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="popup-bt" @click="showOnOffActivity = false">再想想</div>
          <div class="popup-bt blue" @click="onOffActivity">确定</div>
        </nut-row>
      </div>
    </nut-popup>
    <nut-popup position="center" round :style="{ width: '70%', padding: '0 10px 10px 10px' }" v-model:visible="showDelActivity">
      <div class="popup-lay">
        <div class="pop-tit">确定删除活动？</div>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="popup-bt" @click="showDelActivity = false">再想想</div>
          <div class="popup-bt blue" @click="deleteActivity">确定</div>
        </nut-row>
      </div>
    </nut-popup>
    <nut-popup position="center" round :style="{ width: '70%', padding: '0 10px 10px 10px' }" v-model:visible="showReject">
      <div class="popup-lay">
        <div class="pop-tit">驳回原因</div>
        <div class="pop-con">{{ rejectRemark }}</div>
        <nut-row type="flex" align="center" justify="space-between">
          <div class="popup-bt blue" @click="showReject = false">确定</div>
        </nut-row>
      </div>
    </nut-popup>
  </div>
</template>
<script lang="ts" setup>
import { TriangleDown } from '@nutui/icons-vue'
import { onMounted, ref, reactive } from 'vue'
import { getCategoryList, getActivityList, onLineActivity, offLineActivity, delActivity } from '@/api/activity'
import { showToast, showDialog } from '@nutui/nutui'
import { useRouter, useRoute } from 'vue-router'
const use_Router = useRouter()
const router = useRoute()
const { proxy } = getCurrentInstance() as any
const refresh = ref(false)
const showActiType = ref(false)
const showActiSess = ref(false)
const showActiState = ref(false)
const showOnOffActivity = ref(false)
const showDelActivity = ref(false)
const showReject = ref(false)
const onOffActivityID = ref('')
const onOffActivityType = ref(0)
const delActivityID = ref(0)
const rejectRemark = ref('')
const searchData = reactive({
  MallID: useUserStore().mid,
  ShopID: useUserStore().sid,
  Keyword: '',
  CategoryID: '',
  SubCategoryID: '',
  PromotionSessionType: '',
  MerchantReviewStatus: '',
})
let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  isOver: false,
  listLoading: false,
  emptyShow: false,
})
const leftCateIdx = ref(0)
const cateInfo = reactive({
  leftCate: [{ CateID: 0, ParentID: 0, Name: '全部', Seleced: true }],
})
const categoryListModels = ref([])
const sessions = reactive([
  { name: '全部场次', seleced: true, type: '' },
  { name: '单场次', seleced: false, type: '1' },
  { name: '多场次', seleced: false, type: '2' },
  { name: '周期性', seleced: false, type: '3' },
])
const sessionIdx = ref(0)
const states = reactive([
  { name: '全部状态', seleced: true, type: '' },
  { name: '已上线', seleced: false, type: '10' },
  { name: '待审核', seleced: false, type: '2' },
  { name: '已下线', seleced: false, type: '15' },
])
const stateIdx = ref(0)

const tabsarr = ref([
  { name: '全部活动', type: 0 },
  { name: '全部场次', type: 1 },
  { name: '全部状态', type: 2 },
])

const handleTab = (index: number) => {
  switch (index) {
    case 0:
      showActiType.value = true
      break
    case 1:
      showActiType.value = false
      showActiSess.value = true
      break
    case 2:
      showActiType.value = false
      showActiState.value = true
      break
  }
}
const handleLeft = (index: number) => {
  cateInfo.leftCate.forEach((ele, idx) => {
    ele.Seleced = index === idx
  })
  leftCateIdx.value = index
  if (index === 0) {
    tabsarr.value[0].name = '全部活动'
    searchData.CategoryID = ''
    searchData.SubCategoryID = ''
    showActiType.value = false
    refreshFun()
  }
}
const handleRight = (index: number) => {
  cateInfo.leftCate.forEach((ele, leftIndex) => {
    if (ele.rightCate) {
      ele.rightCate.forEach((element: any, rightIndex: number) => {
        element.Seleced = leftCateIdx.value == leftIndex && index === rightIndex
        tabsarr.value[0].name = element.Seleced ? (index === 0 ? cateInfo.leftCate[leftCateIdx.value].Name : element.Name) : tabsarr.value[0].name
        if (element.Seleced) {
          searchData.CategoryID = element.ParentID
          searchData.SubCategoryID = element.CateID
        }
      })
    }
  })
  showActiType.value = false
  refreshFun()
}
const handleSess = (index: number) => {
  sessions.forEach((ele, idx) => {
    ele.seleced = index === idx
  })
}
const handleStates = (index: number) => {
  states.forEach((ele, idx) => {
    ele.seleced = index === idx
  })
}
const actiTypeCancel = () => {}
const sessCancel = () => {
  sessions.forEach((ele, idx) => {
    ele.seleced = sessionIdx.value === idx
  })
}
const stateCancel = () => {
  states.forEach((ele, idx) => {
    ele.seleced = stateIdx.value === idx
  })
}
const sessConfirm = () => {
  sessions.forEach((ele, idx) => {
    sessionIdx.value = ele.seleced ? idx : sessionIdx.value
    tabsarr.value[1].name = ele.seleced ? ele.name : tabsarr.value[1].name
    searchData.PromotionSessionType = ele.seleced ? ele.type : searchData.PromotionSessionType
  })
  showActiSess.value = false
  refreshFun()
}
const stateConfirm = () => {
  states.forEach((ele, idx) => {
    stateIdx.value = ele.seleced ? idx : sessionIdx.value
    tabsarr.value[2].name = ele.seleced ? ele.name : tabsarr.value[2].name
    searchData.MerchantReviewStatus = ele.seleced ? ele.type : searchData.MerchantReviewStatus
  })
  showActiState.value = false
  refreshFun()
}
const loadMore = () => {
  if (table.isOver || table.emptyShow) return
  getList()
}
const refreshFun = () => {
  table.pageData = []
  table.pageIndex = 1
  table.isOver = false
  table.emptyShow = false
  table.listLoading = false
  table.total = 0
  getList()
}
const edit = (id: number, status: string) => {
  use_Router.push({
    path: '/m/butler/activity/creat',
    query: {
      id: id,
      d: status == '待完善' ? 'perfect' : 'edit',
    },
  })
}
const check = (id: number) => {
  use_Router.push({
    path: '/m/butler/activity/creat',
    query: {
      id: id,
      d: 'check',
    },
  })
}
const gotoRecord = (id: number) => {
  use_Router.push({
    path: '/m/butler/activity/record',
    query: {
      id: id,
    },
  })
}
//获取活动分类
const getCategory = async () => {
  const res: any = await getCategoryList({
    MallID: useUserStore().mid,
  })
  if (res.m === 1) {
    categoryListModels.value = res.d.CategoryListModels
    categoryListModels.value.forEach((ele: any) => {
      if (ele.Level === 1) {
        ele.rightCate = [{ CateID: 0, ParentID: ele.CateID, Name: '全部', Seleced: false }]
        cateInfo.leftCate.push(ele)
      }
    })
    cateInfo.leftCate.forEach((element: any) => {
      categoryListModels.value.forEach((ele: any) => {
        if (element.CateID === ele.ParentID) {
          element.rightCate.push(ele)
        }
      })
    })
  }
}
//获取活动列表
const getList = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  const res: any = await getActivityList(req)
  refresh.value = false
  if (res.m === 1) {
    if (res.d) {
      const result = res.d.DataList
      table.total = res.d.TotalCount
      if (result && result.length > 0) {
        result.forEach((element: any) => {
          switch (element.PromotionSessionType) {
            case 1:
              element.sessionStr = '单场次'
              element.sessionStyle = 'blue'
              break
            case 2:
              element.sessionStr = '多场次'
              element.sessionStyle = ''
              break
            case 3:
              element.sessionStr = '周期场次'
              element.sessionStyle = 'green'
              break
          }
          switch (element.MerchantReviewStatus) {
            case 1:
              element.statusStr = '待完善'
              element.statusStyle = 'rig-fail'
              element.showEdit = true
              break
            case 2:
              element.statusStr = '上线待审核'
              element.statusStyle = 'rig-warning'
              element.showCheck = true
              element.showRecord = true
              break
            case 5:
              element.statusStr = '审核驳回'
              element.statusStyle = 'rig-fail'
              element.showEdit = true
              element.showRecord = true
              break
            case 10:
              element.statusStr = '已上线'
              element.statusStyle = 'rig-online'
              element.showCheck = true
              element.showRecord = true
              break
            case 15:
              element.statusStr = '已下线'
              element.statusStyle = ''
              element.showEdit = true
              element.showRecord = true
              break
          }
        })
        table.pageData = table.pageData.concat(result)
        table.pageIndex += 1
      }
      table.emptyShow = table.total === 0
      table.isOver = table.pageData.length === table.total
      console.log(table)
    } else {
      table.emptyShow = table.pageIndex == 1
    }
  } else {
    showToast.text(res.e)
  }
  table.listLoading = false
}
//上下线活动
const onOffActivity = async () => {
  var req = {
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    ActID: onOffActivityID.value,
  }
  const res: any = onOffActivityType.value === 1 ? await onLineActivity(req) : await offLineActivity(req)
  if (res.m === 1) {
    refreshFun()
  } else {
    showToast.text(res.e)
  }
  showOnOffActivity.value = false
}
//删除活动
const deleteActivity = async () => {
  var req = {
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    ActID: delActivityID.value,
  }
  const res: any = await delActivity(req)
  if (res.m === 1) {
    refreshFun()
  } else {
    showToast.text(res.e)
  }
  showDelActivity.value = false
}
//显示驳回信息
const showRejectPop = (v: string, merchantReviewStatus: number) => {
  if (v && merchantReviewStatus === 5) {
    rejectRemark.value = v
    showReject.value = true
  }
}

onMounted(() => {
  // 初始进入后加载数据
  getCategory()
  getList()
})
const handleSearch = (e: any) => {
  searchData.Keyword = e
  refreshFun()
}
const handleCreate = () => {
  use_Router.push({
    path: '/m/butler/activity/creat',
  })
}
</script>
<style lang="scss" scoped>
.bg {
  height: 16vh;
}

.pg {
  padding: 12px;
  position: relative;
  .tabs {
    margin: 12px 0 24px;
    display: flex;
    justify-content: space-between;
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
  .list {
    overflow-y: scroll;
    height: 78vh;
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
        font-size: 16px;
        color: #333;
        letter-spacing: 0;
        font-weight: 500;
        margin-bottom: 4px;
      }

      .item-tp-time {
        font-size: 12px;
        color: #666666;
      }
      .item-tp-ses {
        border: 1px solid rgba(250, 100, 0, 1);
        border-radius: 4px;
        padding: 1px 3px;
        color: #fa6400;
        font-size: 10px;
        font-weight: 500;
        margin-right: 5px;
        &.blue {
          color: #38adff;
          border: 1px solid rgba(56, 173, 255, 1);
        }
        &.green {
          color: #67c23a;
          border: 1px solid rgba(103, 194, 58, 1);
        }
      }

      .item-tp-mark {
        position: absolute;
        top: 0;
        right: 0;
        width: 28px;
        height: 28px;
        border-radius: 0 12px 0 42px;
        background: #e5e5e5;
        display: flex;
        align-items: center;
        justify-content: center;

        .icon {
          font-size: 10px;
          margin: 0 0 5px 5px;
        }
      }
    }

    .item-btm {
      display: flex;
      align-items: center;

      .btn {
        width: 64px;
        height: 28px;
        border-radius: 6px;
        line-height: 28px;
        border: 1px solid rgba(192, 196, 204, 1);
        font-size: 12px;
        color: #303133;
        text-align: center;
        margin-right: 12px;

        &.btn-theme {
          background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
          color: #fff;
          font-weight: 500;
          border: 0;
        }

        &.btn-fail {
          background-image: linear-gradient(139deg, #ff9b9e 0%, #ff6c6c 100%);
          color: #fff;
          font-weight: 500;
          border: 0;
        }
      }

      .item-btm-rig {
        font-size: 14px;
        font-weight: 500;
        color: #303133;
        margin-left: auto;
        display: flex;
        align-items: center;
        justify-content: center;

        &.rig-online {
          color: #38adff;
        }

        &.rig-fail {
          color: #f56c6c;
        }

        &.rig-warning {
          color: #e6a23c;
        }

        .icon {
          font-size: 16px;
          margin-left: 4px;
        }
      }
    }
  }
}

.fixb_btn {
  padding: 12px 12px 30px;
  width: calc(100% - 24px);
}
.cate-lay {
  height: 300px;
  width: 100vw;
  display: flex;
  background: white;
  //margin-left: -20px;
  position: absolute;
  left: -8px;
  z-index: 3000;
  .left {
    background: #fafafa;
    overflow: scroll;
    width: 32%;
    .l-item {
      position: relative;
      width: 100%;
      height: 84px;
      font-size: 14px;
      color: #999;
      font-weight: 400;
      text-align: center;
      line-height: 84px;
      .line {
        width: 6px;
        height: 14px;
        position: absolute;
        right: 0;
        top: 50%;
        transform: translateY(-50%);
        background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        border-radius: 7px;
      }
      &.select {
        color: #000;
        background: white;
      }
    }
  }
  .right {
    overflow: scroll;
    width: 68%;
    .r-item {
      width: 100%;
      height: 84px;
      font-size: 14px;
      color: #444;
      font-weight: 400;
      line-height: 84px;
      padding-left: 60px;
      &.select {
        color: #38adff;
      }
    }
  }
}
.pop-lay {
  padding: 20px 15px;
  .pop-tit {
    font-size: 16px;
    width: 100%;
    color: #444;
    text-align: center;
    font-weight: 500;
    margin-bottom: 35rpx;
  }
  .item-lay {
    display: flex;
    justify-content: space-between;
    margin: 35px 0;
    flex-wrap: wrap;
  }
  .pop-item {
    background: #efefef;
    border-radius: 8px;
    width: 109px;
    height: 38px;
    font-size: 14px;
    line-height: 38px;
    color: #606266;
    text-align: center;
    margin-bottom: 12px;
    font-weight: 400;
    &.select {
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      color: #ffffff;
    }
  }
  .pop-bt {
    background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    border-radius: 40px;
    width: 100%;
    height: 40px;
    font-size: 14px;
    color: #fff;
    text-align: center;
    line-height: 40px;
    font-weight: 500;
    margin-bottom: 20px;
  }
}
.overlay {
  top: 20%;
}
.popup-lay {
  padding: 20px 10px;
  .pop-tit {
    color: #333;
    text-align: center;
    font-weight: 500;
    margin-bottom: 25px;
    padding: 0 20px;
  }
  .pop-con {
    font-size: 14px;
    width: 100%;
    color: #444;
    text-align: center;
    margin: 35rpx 0;
  }

  .popup-bt {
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
