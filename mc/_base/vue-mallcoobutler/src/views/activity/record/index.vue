<template>
  <div class="bg"></div>
  <div class="pg">
    <Search pliaceholder="请输入手机号" @makesure="handleSearch"></Search>
    <mc-tabs class="tabs" :tabsarr="tabsarr" :curtab="curtab" @changetabs="changetabs"></mc-tabs>
    <div class="list">
      <nut-infinite-loading v-model="table.listLoading" :has-more="!table.isOver" @load-more="loadMore" load-more-txt="已加载全部" v-if="!table.emptyShow">
        <nut-pull-refresh v-model="refresh" @refresh="refreshFun">
          <div class="list-item" v-for="(item, index) in table.pageData" :key="index">
            <div class="item-tp">
              <span class="item-tp-tit"
                ><nut-checkbox v-model="checkbox" label="" v-if="showApprove"></nut-checkbox>{{ item.UserName }}<span class="phone-txt">{{ item.UserMobileStr }}</span></span
              >
              <div class="item-tp-state" :class="item.stateStyle">{{ item.stateStr }}</div>
            </div>
            <div class="item-time">报名时间：{{ item.SignTime }}</div>
            <div class="item-time">场次时间：{{ item.SessionStartTime }} - {{ item.SessionEndTime }}</div>
            <div class="item-btm" v-if="showApprove">
              <div class="btn">审核驳回</div>
              <div class="btn btn-theme">审核通过</div>
            </div>
          </div>
        </nut-pull-refresh>
      </nut-infinite-loading>
      <nut-empty v-if="table.emptyShow" description="暂无数据"></nut-empty>
    </div>
    <div class="fixb_btn" v-if="showApprove">
      <button class="button red">全部审核驳回</button>
      <button class="button blue">全部审核通过</button>
      <div class="cancel">取消</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { showToast, showDialog } from '@nutui/nutui'
import { TriangleDown } from '@nutui/icons-vue'
import { getSignList } from '@/api/activity'
import { hideMobile } from '@/utils/common'
import { useRouter, useRoute } from 'vue-router'
import { useUserStore } from '@/store/user'
const use_Router = useRouter()
const router = useRoute()
const { proxy } = getCurrentInstance() as any
const refresh = ref(false)
const checkbox = ref(false)
const showApprove = ref(false)
const searchData = reactive({
  MallID: useUserStore().mid,
  ShopID: useUserStore().sid,
  Keyword: '',
  ActID: '',
  SearchType: 0,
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

const tabsarr = ref([
  { name: '全部', realValue: 0, type: 'paneTabs' },
  { name: '待审核', realValue: 1, type: 'paneTabs' },
  { name: '未签到', realValue: 2, type: 'paneTabs' },
  { name: '已签到', realValue: 3, type: 'paneTabs' },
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

//获取报名记录列表
const getList = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.PageSize, pageIndex: table.PageIndex },
  }
  const res: any = await getSignList(req)
  refresh.value = false
  if (res.m === 1) {
    if (res.d) {
      const result = res.d.DataList
      table.total = res.d.TotalCount
      if (result && result.length > 0) {
        result.forEach((element: any) => {
          element.UserMobileStr = hideMobile(element.UserMobile)
          switch (element.ShowStatus) {
            case 1:
              element.stateStr = '待审核'
              element.stateStyle = ''
              break
            case 2:
              element.stateStr = '未签到'
              element.stateStyle = 'blk'
              break
            case 3:
              element.stateStr = '已签到'
              element.stateStyle = 'yellow'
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
  // 初始进入后加载数据
  searchData.ActID = router.query.id ? router.query.id : ''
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
      display: flex;
      justify-content: space-between;
      align-items: center;

      .item-tp-tit {
        font-size: 16px;
        color: #333;
        letter-spacing: 0;
        font-weight: 500;
        margin-bottom: 4px;
        align-items: center;
        display: flex;
        .phone-txt {
          font-size: 12px;
          color: #666666;
          font-weight: 400;
          margin-left: 10px;
        }
      }
      .item-tp-state {
        font-size: 14px;
        color: #38adff;
        text-align: right;
        font-weight: 500;
        &.green {
          color: #67c23a;
        }
        &.blk {
          color: #000000;
        }
        &.yellow {
          color: #e6a23c;
        }
      }
    }
    .item-time {
      font-size: 12px;
      color: #666666;
      margin-bottom: 12px;
    }

    .item-btm {
      display: flex;
      align-items: center;
      justify-content: center;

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

.fixb_btn {
  margin-bottom: 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  .button {
    width: 144px;
    height: 40px;
    border-radius: 40px;
    line-height: 40px;
    font-size: 16px;
    color: #303133;
    text-align: center;
    background: #e5e5e5;
    &.red {
      color: #fff;
      background-image: linear-gradient(139deg, #ff9b9e 0%, #ff6c6c 100%);
    }
    &.blue {
      color: #fff;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    }
  }
  .cancel {
    font-size: 12px;
    color: #303133;
    text-align: center;
    font-weight: 400;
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
  top: 50%;
}
.list {
  overflow-y: scroll;
  height: 85vh;
}
</style>
