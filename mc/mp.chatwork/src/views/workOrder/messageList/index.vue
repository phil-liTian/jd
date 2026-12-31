<!--会话记录-->
<template>
  <el-card style="margin: 12px">
    <h3>消息记录</h3>
    <el-divider />
    <!--搜索条-->
    <el-form ref="searchFormRef" :model="sessionForm" label-width="170px" size="large">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="消息ID: " prop="messageId">
            <el-input class="wd-320" v-model="sessionForm.messageId" clearable placeholder="请输入消息ID" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="会话ID：" prop="sessionId">
            <el-input class="wd-320" v-model="sessionForm.sessionId" clearable placeholder="请输入会话ID" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户赞踩情况：" prop="customerAction">
            <el-select class="wd-320" v-model="sessionForm.customerAction" clearable filterable placeholder="请选择">
              <el-option v-for="item in customerActionArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <!-- <el-row :gutter="24"> -->
      <!-- <el-col :span="8">
          <el-form-item label="用户ID：" prop="userId">
            <el-input class="wd-320" v-model="sessionForm.userId" clearable placeholder="请输入用户ID" />
          </el-form-item>
        </el-col> -->
      <!-- <el-col :span="8">
          <el-form-item label="游客ID：" prop="uuid">
            <el-input class="wd-320" v-model="sessionForm.uuid" clearable placeholder="请输入游客ID" />
          </el-form-item>
        </el-col> -->
      <!-- <el-col :span="8">
          <el-form-item label="会员卡号：" prop="cardNo">
            <el-input class="wd-320" v-model="sessionForm.cardNo" clearable placeholder="请输入会员ID" />
          </el-form-item>
        </el-col> -->
      <!-- </el-row> -->
      <el-row :gutter="24">
        <!-- <el-col :span="8">
          <el-form-item label="用户手机号：" prop="mobile">
            <el-input class="wd-320" v-model="sessionForm.mobile" clearable placeholder="请输入用户手机号" />
          </el-form-item>
        </el-col> -->
        <el-col :span="8">
          <el-form-item label="用户ID：" prop="userId">
            <el-input class="wd-320" v-model="sessionForm.userId" clearable placeholder="请输入用户ID" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户名称：" prop="nickName">
            <el-input class="wd-320" v-model="sessionForm.nickName" clearable placeholder="请输入用户名称" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="消息关键词：" prop="keywords">
            <el-input class="wd-320" v-model="sessionForm.keywords" clearable placeholder="消息关键词" />
          </el-form-item>
        </el-col>
        <!-- <el-col :span="8">
          <el-form-item label="后台账号：" prop="mpUserName">
            <el-input class="wd-320" v-model="sessionForm.mpUserName" clearable placeholder="请输入后台账号" />
          </el-form-item>
        </el-col> -->
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="消息发送时间：" prop="addTimeValue">
            <el-date-picker class="wd-100" v-model="addTimeValue" type="daterange" range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="消息发送对象：" prop="fromType">
            <el-select class="wd-320" v-model="sessionForm.fromType" clearable filterable placeholder="请选择">
              <el-option v-for="item in formTypeArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="项目ID：" prop="originMallId">
            <el-input class="wd-320" v-model="sessionForm.originMallId" clearable placeholder="请输入项目ID" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="消息标签：" prop="contentCategory">
            <el-select class="wd-320" v-model="sessionForm.contentCategory" clearable filterable placeholder="请选择消息标签">
              <el-option v-for="item in contentCategoryArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="消息类型：" prop="contentType">
            <el-select class="wd-320" v-model="sessionForm.contentType" clearable filterable placeholder="请选择消息类型">
              <el-option v-for="item in contentTypeArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
        <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
        <el-button size="default" plain type="default" @click="exportData" v-if="checkPermission(qyPermisstion.DifyMessageExport)">导出记录</el-button>
      </el-form-item>
    </el-form>

    <el-divider />
    <el-table ref="table" :data="tableData" stripe border style="width: 100%">
      <el-table-column property="sendTime" label="消息发送时间" width="200" />
      <el-table-column property="sessionId" label="会话ID" width="300">
        <template #default="scope"
          ><el-text type="default">{{ scope.row.sessionId }}</el-text></template
        >
      </el-table-column>
      <el-table-column property="messageId" label="消息ID" width="100">
        <template #default="scope">
          <div @dblclick="showLink(scope.$index)">{{ scope.row.id }}</div>
          <div v-if="scope.row.showLink" class="show-link">
            <el-link type="primary" @click="linkurl(scope.row.url1)">链路跟踪</el-link>
            <el-link type="primary" @click="linkurl(scope.row.url2)">会话记录</el-link>
          </div>
        </template>
      </el-table-column>
      <el-table-column property="mallId" label="项目ID" width="200" />
      <el-table-column property="userId" label="用户ID" width="200" />
      <el-table-column property="nickName" label="用户名称" width="200" />
      <el-table-column property="mallInfoName" label="坐席名称" width="200" />
      <el-table-column property="fromType" label="消息发送对象" width="200"
        ><template #default="scope">{{ enumType.fromType[scope.row.fromType] }}</template>
      </el-table-column>
      <el-table-column property="contentCategoryDesc" label="消息标签" width="200"></el-table-column>
      <el-table-column property="contentTypeDesc" label="消息类型" width="200"></el-table-column>
      <el-table-column property="content" label="消息内容描述" width="320">
        <template #default="scope">
          <el-tooltip effect="dark" v-if="scope.row.content && scope.row.content.length > 35" :content="scope.row.content" placement="top-start">
            <template #content>
              <div class="tooltip-content">{{ scope.row.content }}</div>
            </template>
            <div class="cell-content" @click="handlePreview(scope.row, $event)" v-html="scope.row.content"></div>
          </el-tooltip>
          <div class="cell-content" @click="handlePreview(scope.row, $event)" v-html="scope.row.content" v-else></div>
        </template>
      </el-table-column>
      <!-- <el-table-column property="appCode" label="应用类型" width="200">
        <template #default="scope">{{ enumType.appCodeType[scope.row.appCode] }}</template>
      </el-table-column> -->
      <el-table-column property="customerAction" label="用户点赞踩情况" width="200"
        ><template #default="scope">{{ customerActionArr.find((item: any) => item.id === scope.row.customerAction)?.label }}</template>
      </el-table-column>
      <el-table-column property="customServiceTime" label="客服响应时间" width="300">
        <template #default="scope">{{ calculateTimeDifferenceDetailed(scope.row.sendTime, scope.row.customServiceTime) }}</template>
      </el-table-column>
    </el-table>
    <div class="page-box">
      <el-pagination
        v-model:current-page="tablePage.pageIndex"
        v-model:page-size="tablePage.pageSize"
        :page-sizes="[10, 20, 50, 100]"
        :total="tablePage.total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        layout="total, sizes, prev, pager, next, jumper"
        background
      />
    </div>
  </el-card>

  <!-- 图片预览器 -->
  <el-image-viewer v-if="previewState.visible" :url-list="previewState.urlList" :initial-index="0" @close="previewState.visible = false" teleported />
</template>
<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { onMounted, ref, reactive } from 'vue'
import { Message, Search } from '@element-plus/icons-vue'
import enumType from './enum'
import { calculateTimeDifferenceDetailed } from '@/utils/common'
// import cardlist from './components/cardlist.vue'
import { dayjs, ElMessageBox } from 'element-plus'
import configs from '@/utils/config'
import { difyMessageListApi, difyMessageExportApi } from '../../../api/assistant'
import config from '@/utils/config'
const route = useRoute()
// const mallID = ref(route.query.mallID || '0')
const mallID = ref(0)
let sessionId = ref(route.query.sessionId || '')
const searchFormRef = ref<FormInstance>()

const handlePreview = async (row, event) => {
  if (!row.contentMulti) return

  // 如果是图片类型 (1300)，使用图片预览器
  if (row.contentType === 1300) {
    previewState.value = {
      visible: true,
      urlList: [row.contentMulti],
    }
    return
  }

  // 如果不是文件类型 (1302)，直接返回
  if (row.contentType !== 1301) return

  event.preventDefault()

  // 从 row.content 中提取 a 链接的 innerText 作为文件名
  let fileName = '附件' // 默认名称
  if (row.content) {
    try {
      // 创建一个临时 DOM 元素来解析 HTML
      const tempDiv = document.createElement('div')
      tempDiv.innerHTML = row.content
      const linkElement = tempDiv.querySelector('a')
      if (linkElement && linkElement.innerText.trim()) {
        fileName = linkElement.innerText.trim()
      }
    } catch (error) {
      console.warn('解析文件名失败，使用默认名称:', error)
    }
  }

  let res: any = await commonDownLoadAttachmentApi({ downloadUrl: row.contentMulti })
  const fileExtension = row.contentMulti.split('.').pop()?.toLowerCase()
  downloadExcel(res, fileName, fileExtension)
  ElMessage.success(`${fileName}下载成功`)
}
// 渲染的动态组件
// const renderDynamicComponent = shallowRef(cardlist) as Ref<any>
const childRef = ref<any>()

// 图片预览状态
const previewState = ref({
  visible: false,
  urlList: [] as string[],
})
const sessionForm = ref({
  messageId: '',
  sessionId: sessionId,
  kfId: '',
  userId: '',
  mallId: mallID.value,
  beginTime: '',
  endTime: '',
  uuid: '',
  memberCardNo: '',
  keywords: '',
  mobile: '',
  fromType: '',
  messageType: '',
  userName: '',
  contentType: null,
  origin: null,
  customerAction: null,
  actionTags: null,
  actionDesc: null,
  contentCategory: null,
  sessionGroupId: null,
  scene: 1,
  cardNo: '',
  nickName: '',
  originMallId: '',
})
const show = ref(false)
const optionsReception = ref([])
const formTypeArr = reactive([
  {
    label: '客户',
    id: 1,
  },
  {
    label: 'AI',
    id: 2,
  },
  {
    label: '客服',
    id: 3,
  },
  {
    label: '系统',
    id: 4,
  },
  // {
  //   label: '固定回复',
  //   id: 5,
  // },
  {
    label: '内部人员',
    id: 6,
  },
])
// 消息详细类型
const contentTypeArr = reactive([
  { label: '文本', id: 1 },
  // { label: '智能欢迎语', id: 2 },
  // { label: '客服欢迎语', id: 3 },
  { label: '客服结束提示', id: 4 },
  { label: '人工客服卡片', id: 5 },
  // { label: '人工客服接入中卡片', id: 6 },
  // { label: '人工服务评价卡片', id: 7 },
  { label: '工单卡片', id: 8 },
  { label: '图片', id: 1300 },
  { label: '文件', id: 1301 },
  { label: '视频', id: 1302 },
  { label: '客服转接卡片', id: 6 },
])

// 用户提问来源
const originArr = reactive([
  { label: '键盘输入', id: 1 },
  { label: '语音转文字输入', id: 2 },
  { label: '常用功能输入', id: 3 },
  { label: '大家都在问输入', id: 4 },
  { label: '车牌组件输入', id: 5 },
  { label: '停车卡片按钮去积分', id: 6 },
])

// 用户消息行为
const customerActionArr = reactive([
  { label: '点赞', id: 1 },
  { label: '踩', id: 2 },
])

// 点踩问题标签
const actionTagsArr = reactive([
  { label: '虚假信息/不正确', id: '虚假信息/不正确' },
  { label: '没有帮助', id: '没有帮助' },
  { label: '回答不清晰', id: '回答不清晰' },
  { label: '内容重复', id: '内容重复' },
  { label: '其他', id: '其他' },
])

// 消息类别
const contentCategoryArr = reactive([
  { label: '正常问答', id: 0 },
  { label: '卡片', id: 5 },
  { label: '固定回复', id: 99 },
  { label: 'AI回复', id: 100 },
  { label: '客服迎接语', id: 3 },
])

// 会话场景
const sceneArr = reactive([
  { label: '消费助手', id: 1 },
  { label: '客服助理', id: 2 },
])
const addTimeValue: any = computed({
  get() {
    if (sessionForm.value.beginTime && sessionForm.value.endTime) {
      return [sessionForm.value.beginTime, sessionForm.value.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      sessionForm.value.beginTime = dayjs(value[0]).format('YYYY-MM-DD 00:00:00')
      sessionForm.value.endTime = dayjs(value[1]).format('YYYY-MM-DD 23:59:59')
    } else {
      sessionForm.value.beginTime = ''
      sessionForm.value.endTime = ''
    }
  },
})

// 获取时间范围
const getPreMonthDay = () => {
  const currentDate = dayjs().format('YYYY-MM-DD 23:59:59')
  const oneMonthAgoDate = dayjs().subtract(1, 'month').add(1, 'day').format('YYYY-MM-DD 00:00:00')
  sessionForm.value.beginTime = oneMonthAgoDate
  sessionForm.value.endTime = currentDate
}

//获取关联账号/接待员
const getUserListByMid = async () => {
  // const res: any = await getSeatListApi({
  //   mallId: mallID.value,
  //   scene: sessionForm.value.scene,
  //   pageIndex: 1,
  //   pageSize: 5000,
  // })
  // if (res.bizCode === 1) {
  //   const result = res?.data ? res.data.data : []
  //   optionsReception.value = result
  // }
}

//查询
const submitForm = () => {
  // childRef.value.getCustomerList(true)
  pageIndex.value = 1
  getMessageRecordList()
}

const exportData = async () => {
  const postData = {
    ...sessionForm.value,
  }
  const res: any = await difyMessageExportApi(postData)
  if (res) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'success',
    }).then(
      () => {
        window.open(`${config.local}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`)
      },
      () => {}
    )
  }
}
// 查询列表
let tableData = ref<any>([])
let tablePage = ref({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})
let pageSize = ref(10)
let pageIndex = ref(1)
let totalCount = ref(0)
let getMessageRecordList = async () => {
  let data = {
    ...sessionForm.value,
    pageIndex: pageIndex.value,
    pageSize: pageSize.value,
  }
  try {
    let res = await difyMessageListApi<{ data: any[]; totalCount: number }>(data)
    console.log(res)
    if (res) {
      tableData.value = res?.data
      tablePage.value = { total: res?.totalCount, pageIndex: res?.pageIndex, pageSize: res?.pageSize }
    } else {
      ElMessageBox.error(res?.data.msg)
    }
  } catch (error) {}
}
// 展示链路
const showLink = async (row: any) => {
  // const res: any = await getMessageTracingApi({ messageId: tableData.value[row].messageId })
  // if (res.bizCode === 1) {
  //   let result = res.data
  //   tableData.value[row].url1 = `https://tracing.mallcoo.cn/?traceId=${result.tracingId}`
  //   tableData.value[row].url2 = `${config.baseUrl}/a/pms2/aigc/textHistory?sessionID=${result.sessionId}&startTime=${sessionForm.value.beginTime}&endTime=${sessionForm.value.endTime}`
  //   tableData.value[row].showLink = true
  // }
}
// 链路跟踪跳转
const linkurl = (url: string) => {
  window.open(url)
}
const linkurlDetail = (id: string) => {
  window.open(`/a/console/assistant/sessionrecordingdetail?mallID=${mallID.value}&sessionId=${id}`, '_blank')
}

let handleSizeChange = (size: number) => {
  tablePage.value.pageSize = size
  pageSize.value = size
  getMessageRecordList()
}
let handleCurrentChange = (page: number) => {
  tablePage.value.pageIndex = page
  pageIndex.value = page // 同步更新 pageIndex
  getMessageRecordList()
}
// 重置
const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
  sessionForm.value = {
    messageId: '',
    sessionId: sessionId,
    kfId: '',
    userId: '',
    mallId: mallID.value,
    beginTime: '',
    endTime: '',
    uuid: '',
    memberCardNo: '',
    keywords: '',
    mobile: '',
    fromType: '',
    userName: '',
    contentType: null,
    origin: null,
    customerAction: null,
    actionTags: null,
    actionDesc: null,
    contentCategory: null,
    sessionGroupId: null,
    scene: 1,
    originMallId: '',
  }
  getPreMonthDay()
  getMessageRecordList()
}

onMounted(() => {
  getUserListByMid()
  getPreMonthDay()
  getMessageRecordList()
})
</script>
<style>
img {
  max-width: 300px;
  max-height: 100px;
}
video {
  max-width: 300px;
  max-height: 300px;
}
.cell-content {
  div:first-child {
    overflow: auto;
  }
}
</style>
<style lang="scss" scoped>
.cell-content {
  // max-height: 3em; /* 约为3行文字的高度 */
  // overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 3; /* 显示3行 */
  -webkit-box-orient: vertical;
}
.el-input,
.el-select,
.el-date-editor.el-input,
.el-date-editor.el-input__inner {
  width: 100% !important;
}

.tooltip-content {
  max-width: 300px; /* 设置最大宽度 */
  white-space: normal; /* 允许换行 */
  word-break: break-word; /* 在单词内换行 */
  line-height: 1.5; /* 设置行高 */
  padding: 10px; /* 添加内边距 */
  max-height: 300px;
  overflow-y: auto;
}
.el-date-editor .el-range-input {
  width: 300px !important;
}

.page-box {
  margin-top: 20px;
}
</style>
