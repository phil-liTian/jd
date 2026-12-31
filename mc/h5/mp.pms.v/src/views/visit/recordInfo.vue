<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="title-record">任务信息</div>
        <el-form :model="noteData" label-width="130px" size="large">
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="拜访类型" size="small">
                <el-text class="txt-note" v-if="noteData.data.visitType == 1">任务派发</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitType == 2">自主访问</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitType == 3">系统派发</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="拜访对象" size="small">
                <el-text class="txt-note" v-if="noteData.data.visitObj == 1">项目拜访</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitObj == 2">集团拜访</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="拜访要求" size="small">
                <el-scrollbar class="job-con-bg" v-if="noteData.data.visitType != 3">
                  <el-text>{{ noteData.data.jobContent }}</el-text>
                </el-scrollbar>
                <el-carousel indicator-position="outside" v-if="noteData.data.visitType == 3" :autoplay="false" style="width: 100%" height="200px">
                  <el-carousel-item v-for="item in noteData.data.visitNodeList" :key="item">
                    <el-scrollbar class="job-con-bg">
                      <div v-if="item.nodeName">派发节点：{{ item.nodeName }}</div>
                      <div v-if="item.prodNamesStr">关联产品：{{ item.prodNamesStr }}</div>
                      <div v-if="item.visitContent">回访内容：{{ item.visitContent }}</div>
                      <div v-if="item.visitType">回访形式：{{ item.visitType }}</div>
                      <div v-if="item.reBack">反馈内容：{{ item.reBack }}</div>
                    </el-scrollbar>
                  </el-carousel-item>
                </el-carousel>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <div class="title-record">记录信息</div>
        <el-form ref="searchDataRef" :model="noteData" label-width="130px" size="large">
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="项目名称" size="small" v-if="noteData.data.visitObj == 1">
                <el-text class="txt-note">[{{ noteData.data.mallId }}]{{ noteData.data.mallName }}</el-text>
              </el-form-item>
              <el-form-item label="集团名称" size="small" v-else-if="noteData.data.visitObj == 2">
                <el-text class="txt-note">[{{ noteData.data.groupId }}]{{ noteData.data.groupName }}</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="拜访客户联系人" size="small">
                <el-text class="txt-note">{{ noteData.data.customerStr }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="拜访时间" size="small">
                <el-text class="txt-note">{{ noteData.data.visitTime }}</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="拜访议题" size="small">
                <el-text class="txt-note">{{ noteData.data.visitTitle }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="洽谈事宜及结果" size="small">
                <el-text class="txt-note">{{ noteData.data.noteContent }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="附件下载" size="small">
                <el-button type="text" :icon="Link" link v-if="noteData.data.fileList.length" @click="downloadFiles(noteData.data.fileList)">下载{{ noteData.data.fileList.length }}份附件</el-button>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <div class="title-record">本次挖掘问题清单</div>
        <div class="mg-result-box">
          <el-table v-if="!noteData.emptyShow" v-loading="noteData.listLoading" :data="noteData.data.questionList">
            <el-table-column prop="seniorNum" width="100" label="序号" />
            <el-table-column prop="questionType" width="110" label="问题类型" />
            <el-table-column prop="prodName" width="120" label="关联产品线" />
            <el-table-column width="330" label="问题描述">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.questionDesc }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.questionDesc }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column width="110" label="问题状态">
              <template v-slot="scope">
                <span v-if="scope.row.doStatus == 1">待处理</span>
                <span v-else-if="scope.row.doStatus == 2">已处理</span>
              </template>
            </el-table-column>
            <el-table-column prop="doUserName" width="200" label="处理人" />
            <el-table-column prop="doTime" width="200" label="处理时间" />
            <el-table-column width="500" label="问题内容">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.reply }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.reply }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="xingyunCode" width="150" label="行云单号" />
            <el-table-column width="110" label="处理类型">
              <template v-slot="scope">
                <span v-if="scope.row.doType == 1">转需</span>
                <span v-else-if="scope.row.doType == 2">重复</span>
                <span v-else-if="scope.row.doType == 3">无效</span>
              </template>
            </el-table-column>
            <el-table-column width="100" prop="operation" label="操作" fixed="right">
              <template v-slot="scope">
                <el-button type="text" size="small" v-if="scope.row.fileList&&scope.row.fileList.length" @click="downloadFiles(scope.row.fileList)">下载附件</el-button>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="noteData.emptyShow" />
        </div>
        <!-- <div class="mg-pagination-box">
          <Pagination
            v-if="noteData.total > 0"
            :total="noteData.total"
            :autoScroll="false"
            :page.sync="noteData.pageIndex"
            :limit.sync="noteData.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div> -->
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
// import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { Link } from '@element-plus/icons-vue'
import { noteGet } from '@/api/visit'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { downloadFile } from '@/utils/download'
const router = useRouter()
const route = useRoute()

const noteData = reactive({
  listLoading: false,
  emptyShow: false,
  data: {
    mallId: '',
    mallName: '',
    groupId: '',
    groupName: '',
    jobContent: '',
    visitTime: '',
    visitObj: '',
    visitTitle: '',
    jobName: '',
    visitType: '',
    noteContent: '',
    visitNodeList: [],
    customerList: [],
    customerStr: '',
    questionList: [],
    fileList: [],
  },
})
const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}

const getNote = async () => {
  noteData.emptyShow = false
  noteData.listLoading = true
  const res: any = await noteGet({ id: route.query.id })
  noteData.listLoading = false
  if (res.d.bizCode === 1) {
    let visitNodeList = res.d.data.visitNodeList
    let customerList = res.d.data.customerList
    let questionList = res.d.data.questionList
    if (visitNodeList && visitNodeList.length > 0) {
      visitNodeList.forEach((ele) => {
        if (ele.prodNames && ele.prodNames.length > 0) {
          ele.prodNamesStr = ''
          ele.prodNames.forEach((v, index) => {
            ele.prodNamesStr += ele.prodNames.length === index + 1 ? v : v + ','
          })
        }
      })
    }
    if (customerList && customerList.length > 0) {
      res.d.data.customerStr = ''
      customerList.forEach((ele, index) => {
        res.d.data.customerStr +=
          customerList.length === index + 1 ? `${ele.customerName}(${ele.customerPosition})` : `${ele.customerName}(${ele.customerPosition})` + ';'
      })
    }
    if (questionList && questionList.length > 0) {
      questionList.forEach((ele, index) => {
        ele.seniorNum = index + 1
      })
    }
    noteData.data = res.d.data
  }

  noteData.emptyShow = !noteData.data.questionList.length
}

onMounted(() => {
  // 初始进入后加载数据
  getNote()
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.title-record {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  font-weight: 600;
  margin: 0 0 20px 10px;
}
.txt-obj {
  color: #606266;
  margin-right: 20px;
}

.qus-lay {
  width: 100%;
  display: flex;
  align-items: start;
}
.txt-note {
  font-size: 12px;
  color: #606266;
  white-space: pre-wrap;
}

.job-con-bg {
  width: 400px;
  height: 200px;
  background: #f4f4f4;
  border-radius: 4px;
  padding: 10px;
}
.time-lay {
  width: 100%;
  display: flex;
  flex-direction: column;
}

.order-form {
  .el-form-item {
    width: 1000px;
    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }
  }
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}
</style>
