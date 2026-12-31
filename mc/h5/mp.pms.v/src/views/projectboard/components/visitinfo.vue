<template>
  <div>
    <div class="tit-bar">
      <span class="txt">客户拜访信息</span>
    </div>
    <el-container class="tab-bar">
      <div class="tbox" @click="gotoRecordList">
        <span>历史拜访次数</span>
        <span class="blue-l">{{ table.total }}<span class="blue-s">个</span></span>
      </div>
    </el-container>
    <el-timeline class="timeline-lay">
      <el-timeline-item v-for="(item, index) in table.pageData" type="primary" hollow>
        <el-text class="time-txt">{{ item.visitTime }}</el-text>
        <div class="tl-top">
          <el-tooltip :content="item.visitTitle" placement="top-start">
            <div class="tl-tit elli" @click="gotoRecord(item.id)">{{ item.visitTitle }}</div>
          </el-tooltip>
          <el-text class="tl-tit" @click="gotoRecord(item.id)">></el-text>
          <el-text class="tl-txt"
            >拜访人：<el-text class="tl-txt grey">{{ item.cmsUserName }}</el-text></el-text
          >
          <el-text class="tl-txt"
            >拜访对象：<el-text class="tl-txt grey">{{ item.customerStr }}</el-text></el-text
          >
        </div>
        <div class="tl-content" :ref="item.ref">
          <el-text class="fw" :class="item.ellipsis ? 'ellipsis' : ''"><el-text class="grey">访谈内容：</el-text>{{ item.noteContent }}</el-text>
          <el-text class="tl-expand" v-if="item.ellipsis" @click="item.ellipsis = false"
            >展开全文<el-icon class="arrow-d"><ArrowDown /></el-icon
          ></el-text>
        </div>
      </el-timeline-item>
    </el-timeline>
    <div class="btm-txt" v-if="!table.emptyShow">{{ table.bottomStr }}</div>
    <EmptyArea v-if="table.emptyShow" />
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getCurrentInstance } from '@vue/runtime-core'
import { noteGetMallVisitList } from '@/api/visit'
import { useRoute, useRouter } from 'vue-router'
const { proxy } = getCurrentInstance()
const router = useRoute()
const use_Router = useRouter()
let table = reactive({
  pageIndex: 1,
  pageSize: 5,
  total: 0,
  pageData: [],
  listLoading: false,
  bottomStr: '滚动查看更多',
  emptyShow: false,
})

const sorlly = () => {
  let scrollTop = document.documentElement.scrollTop || document.body.scrollTop
  //  可视区域
  let clientHeight = document.documentElement.clientHeight
  // 页面的高度
  let scrollHeight = document.documentElement.scrollHeight
  //如果触底就让index++
  if (scrollTop + clientHeight >= scrollHeight) {
    getList()
  }
}

const getList = async () => {
  if (table.emptyShow || table.bottomStr == '已加载全部' || table.listLoading) return
  table.bottomStr = '加载中'
  table.listLoading = true
  var req = { pageSize: table.pageSize, pageIndex: table.pageIndex, mallId: router.query.mallId }
  var res: any = await noteGetMallVisitList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var list = res.d.data.data
    list.forEach((ele, index) => {
      ele.ref = `fw${index}`
      ele.ellipsis = false
      ele.customerStr = ''
      if (ele.customerList && ele.customerList.length > 0) {
        ele.customerList.forEach((element) => {
          ele.customerStr += `${element.customerName}（${element.customerPosition}） `
        })
      }
      table.pageData.push(ele)
    })
    setTimeout(() => {
      table.pageData.forEach((ele) => {
        ele.ellipsis = proxy.$refs[ele.ref][0].clientHeight > 115
        console.log(proxy.$refs[ele.ref][0].clientHeight)
      })
    }, 200)

    table.total = res.d.data.totalCount
  }
  table.pageIndex++
  table.emptyShow = !table.pageData.length
  table.bottomStr = table.pageData.length >= table.total ? '已加载全部' : '滚动查看更多'
}
const gotoRecordList = () => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/recordManage?mallId=${router.query.mallId}`)
}
const gotoRecord = (id) => {
  use_Router.push({
    path: '/a/pms2/visit/recordInfo',
    query: {
      id: id,
    },
  })
}
onMounted(() => {
  // 初始进入后加载数据
  table.pageData = []
  table.pageIndex = 1
  table.total = 0
  table.listLoading = false
  getList()
  window.addEventListener('scroll', sorlly)
})
</script>
<style scoped lang="scss">
.tit-bar {
  display: flex;
  padding: 47px 20px 0 20px;
  background-color: #fff;
  align-items: center;
  .txt {
    margin: 0px;
    font-size: 18px;
    color: #303133;
    font-weight: 500;
  }
}
.tab-bar {
  padding: 20px;
  .tbox {
    background-image: linear-gradient(180deg, #eef4fd, #ffffff);
    border-radius: 4px;
    padding: 10px 20px;
    margin-right: 10px;
    min-width: 160px;
    display: flex;
    flex-direction: column;
    span {
      font-size: 14px;
      color: #444444;
      font-weight: 400;
      &.blue-l {
        font-size: 24px;
        color: #409eff;
        font-weight: 500;
        margin-top: 1px;
      }
      .blue-s {
        font-size: 12px;
        color: #409eff;
        font-weight: 500;
      }
    }
  }
}
.timeline-lay {
  position: relative;
  margin-left: 140px;
  .time-txt {
    margin-right: 10px;
    position: absolute;
    left: -140px;
  }
  .tl-top {
    display: flex;
    align-items: center;
  }
  .tl-tit {
    font-size: 14px;
    color: #444444;
    font-weight: 600;
    margin-right: 70px;
    &.elli {
      white-space: nowrap;
      text-overflow: ellipsis;
      overflow: hidden;
      word-break: break-all;
      max-width: 150px;
      margin-right: 5px;
    }
  }
  .tl-txt {
    font-size: 12px;
    color: #444444;
    font-weight: 400;
    &.grey {
      color: #909399;
      margin-right: 40px;
    }
  }
  .tl-content {
    background: #f7f7f7;
    border-radius: 4px;
    padding: 10px;
    font-size: 14px;
    color: #444444;
    margin-top: 20px;
    width: fit-content;
    .tl-expand {
      color: #409eff;
      font-weight: 500;
      display: flex;
      align-items: center;
      .arrow-d {
        margin-left: 2px;
      }
    }
    .fw {
      font-weight: 600;
      white-space: pre-wrap;
      .grey {
        font-weight: 400;
      }
    }
    .ellipsis {
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-line-clamp: 5;
      -webkit-box-orient: vertical;
    }
  }
}
.btm-txt {
  font-size: 14px;
  color: #909399;
  text-align: center;
}
</style>
