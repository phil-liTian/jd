<template>
  <div class="bg"></div>
  <div class="pg">
    <Search pliaceholder="请输入活动名称" @makesure="handleSearch"></Search>
    <mc-tabs class="tabs" :tabsarr="tabsarr" :curtab="curtab" @changetabs="changetabs"></mc-tabs>
    <div class="mlist" v-if="list.length">
      <van-list v-model="pullLoadData.loading" :finished="pullLoadData.finished" finished-text="以上为全部" @load="loadMore">
        <div class="list-item" v-for="(item, index) in list" :key="item.ProductID">
          <div class="item-tp">
            <div class="item-tp-tit">{{ item.Name }}</div>
            <div class="item-tp-sub">{{ item.time }}</div>
            <div class="item-tp-mark" v-if="!item.IsOnline" @click="handleOnlineStatus('delete', item.ID)">
              <div class="icon icon-trash"></div>
            </div>
          </div>
          <div class="item-btm">
            <template v-if="item.btmObj.btntype == 1">
              <div class="btn btn-fail" @click="handleOnlineStatus('off', item.ID)">下线</div>
              <div class="btn" @click="handlegoPage('look', item.ID)">查看</div>
            </template>
            <template v-if="item.btmObj.btntype == 2">
              <div class="btn btn-theme" @click="handleOnlineStatus('on', item.ID)">上线</div>
              <div class="btn" @click="handlegoPage('editor', item.ID)">编辑</div>
            </template>
            <div :class="['item-btm-rig', item.btmObj.txtClass]">
              {{ item.btmObj.text }}
              <div v-if="item.AuditStatus == 99" @click="showToast.text(item.RejectReason)" class="icon icon-warning"></div>
            </div>
          </div>
        </div>
      </van-list>
    </div>
    <div class="no-data-con" v-else>
      <img class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6ao53eff-4122-4ef7-8c85-f4285fd1febb.png" alt="" />
      <p class="no-data-text">暂无数据</p>
    </div>
    <div class="fixb_btn">
      <div class="button btn2" @click="handlegoPage('creat', '')">+创建秒杀活动</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { showDialog, showToast } from '@nutui/nutui'
const use_Router = useRouter()
const curtab = ref(0)
const list = ref<any>([])
const tabsarr = ref([
  { name: '全部', realValue: 0, type: 'paneTabs' },
  { name: '已上线', realValue: 1, type: 'paneTabs' },
  { name: '待审核', realValue: 2, type: 'paneTabs' },
  { name: '已下线', realValue: 3, type: 'paneTabs' },
])
const SearchName = ref('')
const pullLoadData = ref({
  finished: false,
  hasMore: false,
  loading: false,
  pageIndex: 1,
  pageSize: 10,
})
function changetabs(e) {
  curtab.value = e.curIndex
  reloadList()
}
function reloadList() {
  pullLoadData.value = {
    finished: false,
    hasMore: false,
    loading: false,
    pageIndex: 1,
    pageSize: 10,
  }
  list.value = []
  getList()
}
function loadMore() {
  getList()
}
onMounted(() => {
  getList()
})
const btnClass = ref<any>({
  0: {
    text: '已下线',
    txtClass: '',
    btntype: 2,
  },
  1: {
    text: '待上线审核',
    txtClass: 'rig-warning',
    btntype: 1,
  },
  2: {
    text: '已上线',
    txtClass: 'rig-online',
    btntype: 1,
  },
  99: {
    text: '审核驳回',
    txtClass: 'rig-fail',
    btntype: 2,
  },
})
async function getList() {
  showToast.loading('加载中')
  if (pullLoadData.value.finished || pullLoadData.value.loading) return
  pullLoadData.value.loading = true
  const res: any = await getSeckillActiveListApi({
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    Name: SearchName.value,
    Classify: 2,
    ActivityType: 2,
    ActStatus: tabsarr.value[curtab.value].realValue,
    PageIndex: pullLoadData.value.pageIndex,
    PageSize: pullLoadData.value.pageSize,
  })
  pullLoadData.value.loading = false
  if (res.Code === 1) {
    showToast.hide()
    if (res.Data.length < pullLoadData.value.pageSize) {
      pullLoadData.value.finished = true
      pullLoadData.value.loading = false
    }
    if (res.Data?.length == 0 && pullLoadData.value.pageIndex == 1) {
      pullLoadData.value.loading = false
      return
    }
    if (res?.Data.length > 0) {
      res.Data.forEach((item: any) => {
        item.time = `${item.BeginTime} - ${item.EndTime}`
        item.btmObj = item.IsOnline
          ? {
              text: '已上线',
              txtClass: 'rig-online',
              btntype: 1,
            }
          : btnClass.value[item.AuditStatus]
      })
      list.value = list.value.concat(res.Data)
    }
    pullLoadData.value.pageIndex += 1
    pullLoadData.value.loading = false
  } else {
    showToast.hide()
    showToast.fail(res.Message ?? '请求失败，请重试！')
    pullLoadData.value.loading = false
  }
}
function handleSearch(e) {
  SearchName.value = e
  reloadList()
}
//处理上下线状态
function handleOnlineStatus(type: string, id: string) {
  if (type === 'on') {
    showDialog({
      title: '',
      content: "<p style='color:#333;font-size=18px;font-weight:500'>确定要上线活动吗？</p>",
      cancelText: '再想想',
      okText: '确定',
      onCancel: () => {},
      onOk: async () => {
        const res1: any = await onlineSeckillActiveApi({
          MallID: useUserStore().mid,
          ShopID: useUserStore().sid,
          ID: id,
        })
        if (res1.Code === 1) {
          showToast.text('上线成功')
          reloadList()
        } else {
          showToast.text(res1.Message || '上线失败，请重试！')
        }
      },
    })
  } else if (type === 'off') {
    showDialog({
      title: '',
      content: "<p style='color:#333;font-size=18px;font-weight:500'>确定要下线活动吗？</p>",
      cancelText: '再想想',
      okText: '确定',
      onCancel: () => {},
      onOk: async () => {
        const res1: any = await offlineSeckillActiveApi({
          MallID: useUserStore().mid,
          ShopID: useUserStore().sid,
          ID: id,
        })
        if (res1.Code === 1) {
          showToast.text('下线成功')
          reloadList()
        } else {
          showToast.text(res1.Message || '下线失败，请重试！')
        }
      },
    })
  } else {
    showDialog({
      title: '',
      content: "<p style='color:#333;font-size=18px;font-weight:500'>确定要删除活动吗？</p>",
      cancelText: '再想想',
      okText: '确定',
      onCancel: () => {},
      onOk: async () => {
        const res1: any = await deleteSeckillActiveApi({
          MallID: useUserStore().mid,
          ShopID: useUserStore().sid,
          ID: id,
        })
        if (res1.Code === 1) {
          showToast.text('删除成功')
          reloadList()
        } else {
          showToast.text(res1.Message || '删除失败，请重试！')
        }
      },
    })
  }
}
//编辑或者查看
function handlegoPage(type: string, id: string) {
  use_Router.push({
    name: 'seckill-creat',
    query: {
      type,
      id,
    },
  })
}
</script>

<style lang="scss" scoped>
page{
background: #e6a23c;}
.bg {
  height: 22vh;
}

.pg {
  margin: 12px;

  .tabs {
    margin: 12px 0 24px;
  }

  .mlist {
    height: calc(100vh - 64px - 64px - 64px);
    overflow-y: scroll;
    position: fixed;
    left: 12px;
    width: calc(100% - 24px);
    .list-item {
      background: #fff;
      box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
      border-radius: 12px;
      margin-bottom: 12px;
      padding: 16px 12px;
      position: relative;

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

        .item-tp-sub {
          font-size: 12px;
          color: #666666;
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
            margin: -2px 0 0 4px;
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
            color: $theme-color;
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
}
</style>
