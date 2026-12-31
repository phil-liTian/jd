<!--会话记录-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <!--搜索条-->
      <div class="mg-search-box">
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
              <el-form-item label="坐席：" prop="kfId">
                <el-select class="wd-320" v-model="sessionForm.kfId" clearable filterable placeholder="请选择坐席">
                  <el-option v-for="item in optionsReception" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="用户ID：" prop="userId">
                <el-input class="wd-320" v-model="sessionForm.userId" clearable placeholder="请输入用户ID" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="游客ID：" prop="uuid">
                <el-input class="wd-320" v-model="sessionForm.uuid" clearable placeholder="请输入游客ID" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="会员卡号：" prop="memberCardNo">
                <el-input class="wd-320" v-model="sessionForm.memberCardNo" clearable placeholder="请输入会员ID" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="用户手机号：" prop="mobile">
                <el-input class="wd-320" v-model="sessionForm.mobile" clearable placeholder="请输入用户手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户名称：" prop="userName">
                <el-input class="wd-320" v-model="sessionForm.userName" clearable placeholder="请输入用户名称" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="后台账号：" prop="mpUserName">
                <el-input class="wd-320" v-model="sessionForm.mpUserName" clearable placeholder="请输入后台账号" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="消息关键词：" prop="keywords">
                <el-input class="wd-320" v-model="sessionForm.keywords" clearable placeholder="会话关键字" />
              </el-form-item>
            </el-col>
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
          </el-row>
          <div v-if="show">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="消息类型：" prop="contentType">
                  <el-select class="wd-320" v-model="sessionForm.contentType" clearable filterable placeholder="请选择">
                    <el-option v-for="item in contentTypeArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户提问来源：" prop="origin">
                  <el-select class="wd-320" v-model="sessionForm.origin" clearable filterable placeholder="请选择">
                    <el-option v-for="item in originArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
                  </el-select>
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
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="点踩问题标签：" prop="actionTags">
                  <el-select class="wd-320" v-model="sessionForm.actionTags" clearable filterable placeholder="请选择">
                    <el-option v-for="item in actionTagsArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="点踩问题描述：" prop="actionDesc">
                  <el-input v-model="sessionForm.actionDesc" class="wd-320"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="消息标签：" prop="contentCategory">
                  <el-select class="wd-320" v-model="sessionForm.contentCategory" clearable filterable placeholder="请选择">
                    <el-option v-for="item in contentCategoryArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="会话组ID：" prop="sessionGroupId">
                  <el-input class="wd-320" v-model="sessionForm.sessionGroupId" clearable filterable placeholder="请选择"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="应用场景：" prop="kfId">
                  <el-select class="wd-320" v-model="sessionForm.scene" clearable filterable placeholder="请选择">
                    <el-option v-for="item in sceneArr" :key="item.id" :value="item.id" :label="item.label"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <el-row :gutter="24">
            <el-col :span="24" style="text-align: center"
              ><el-button size="default" @click="show = !show" type="primary" plain>
                <el-icon v-if="!show"><ArrowDown /></el-icon>
                <el-icon v-if="show"><ArrowUp /></el-icon>
                {{ show ? '收起' : '更多高级查询条件' }}
              </el-button></el-col
            >
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
            <el-button size="default" plain type="default" @click="exportData">导出记录</el-button>
          </el-form-item>
        </el-form>
      </div>
      <el-table ref="table" :data="tableData" style="width: 100%">
        <el-table-column property="messageId" label="消息ID" width="200">
          <template #default="scope">
            <div @dblclick="showLink(scope.$index)">{{ scope.row.messageId }}</div>
            <div v-if="scope.row.showLink" class="show-link">
              <el-link type="primary" @click="linkurl(scope.row.url1)">链路跟踪</el-link>
              <el-link type="primary" @click="linkurl(scope.row.url2)">会话记录</el-link>
            </div>
          </template>
        </el-table-column>
        <el-table-column property="sessionId" label="会话ID" width="150">
          <template #default="scope"
            ><el-button type="text" @click="linkurlDetail(scope.row.sessionId)">{{ scope.row.sessionId }}</el-button></template
          >
        </el-table-column>
        <el-table-column property="sendTime" label="消息发送时间" width="200" />
        <el-table-column property="contentTypeStr" label="消息类型" width="200"> </el-table-column>
        <el-table-column property="fromType" label="消息发送对象" width="200"
          ><template #default="scope">{{ enumType.fromType[scope.row.fromType] }}</template>
        </el-table-column>
        <el-table-column property="content" label="消息内容描述" width="200">
          <template #default="scope">
            <el-tooltip effect="dark" v-if="scope.row.content.length > 35" :content="scope.row.content" placement="top-start">
              <template #content>
                <div class="tooltip-content">{{ scope.row.content }}</div>
              </template>
              <div class="cell-content">{{ scope.row.content }}</div>
            </el-tooltip>
            <div class="cell-content" v-else>{{ scope.row.content }}</div>
          </template>
        </el-table-column>
        <el-table-column property="contentCategoryStr" label="消息标签" width="150"> </el-table-column>
        <el-table-column property="uuid" label="游客ID" width="200" />
        <el-table-column property="userId" label="用户ID" width="200" />
        <el-table-column property="memberCardNo" label="会员卡号" width="200" />
        <el-table-column property="userName" label="用户名称" width="200" />
        <!-- 客服助理 -->
        <el-table-column property="mpUserName" label="后台账号" width="200" />
        <el-table-column property="customerType" label="会话用户类型" width="150"
          ><template #default="scope">{{ enumType.customerType[scope.row.customerType] }}</template>
        </el-table-column>
        <el-table-column property="kfName" label="客服坐席" width="200" />
        <el-table-column property="originStr" label="用户提问来源" width="200"> </el-table-column>
        <el-table-column property="customerAction" label="用户赞踩情况" width="200">
          <template #default="scope">{{ enumType.customerAction[scope.row.customerAction] }}</template>
        </el-table-column>
        <el-table-column property="actionTags" label="点踩问题标签" width="200" />
        <el-table-column property="actionDesc" label="点踩问题描述" width="200" />
        <el-table-column property="gid" label="所属会话组ID" width="150" />
        <el-table-column property="scene" label="应用场景" width="150">
          <template #default="scope">{{ enumType.scene[scope.row.scene] }}</template>
        </el-table-column>
      </el-table>
      <div class="pagination-box">
        <pagination v-model:page="pageIndex" v-model:limit="pageSize" :total="totalCount" @pagination="tablePageChange" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { onMounted, ref, reactive } from 'vue'
import { Message, Search } from '@element-plus/icons-vue'
import enumType from './enum'
// import cardlist from './components/cardlist.vue'
import { dayjs } from 'element-plus'
import configs from '@/utils/config'
import { getMessageRecord } from '@/api/assist'
import config from '@/utils/config'
const route = useRoute()
const mallID = ref(route.query.mallID || '0')
let sessionId = ref(route.query.sessionId || '')
let startTime = ref(route.query.startTime)
let endTime = ref(route.query.endTime)
const searchFormRef = ref<FormInstance>()
// 渲染的动态组件
// const renderDynamicComponent = shallowRef(cardlist) as Ref<any>
const childRef = ref<any>()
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
  mpUserName: '',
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
])
// 消息详细类型
const contentTypeArr = reactive([
  { label: '文本', id: 1 },
  { label: '服务异常卡片', id: 1000 },
  { label: '人工客服接入中卡片', id: 1001 },
  { label: '人工客服卡片', id: 1002 },
  { label: '消费积分卡片', id: 1003 },
  { label: '停车缴费卡片', id: 1004 },
  { label: '商场内导航卡片', id: 1005 },
  { label: '商户详情卡片', id: 1006 },
  { label: '活动优惠卡片', id: 1007 },
  { label: '公共设施卡片', id: 1008 },
  { label: '智能欢迎语卡片', id: 1010 },
  { label: '图片', id: 1300 },
  { label: '视频', id: 1302 },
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
  { label: '留言', id: 1 },
  { label: '智能欢迎语', id: 2 },
  { label: '客服欢迎语', id: 3 },
  { label: '客服结束语', id: 4 },
  { label: 'AI答复', id: 100 },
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
  sessionForm.value.beginTime = startTime.value ? startTime.value : oneMonthAgoDate
  sessionForm.value.endTime = endTime.value ? endTime.value : currentDate
}

//获取关联账号/接待员
const getUserListByMid = async () => {
  const res: any = await getSeatListApi({
    mallId: mallID.value,
    scene: sessionForm.value.scene,
    pageIndex: 1,
    pageSize: 5000,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data.data : []
    optionsReception.value = result
  }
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
  const res: any = await exportMessageRecord(postData)
  if (res) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'success',
    }).then(
      () => {
        let url = `${configs.baseUrl}/a/home/export/list`
        if (mallID.value) {
          url = `${configs.baseUrl}/a/home/export/mlist?mallID=${mallID.value}&groupID=6`
        }
        window.open(url)
      },
      () => {}
    )
  }
}
// 查询列表
let tableData = ref<any>([])
let pageSize = ref(10)
let pageIndex = ref(1)
let totalCount = ref(0)
let getMessageRecordList = async () => {
  let data = {
    ...sessionForm.value,
    pageIndex: pageIndex.value,
    pageSize: pageSize.value,
  }
  console.log(data)
  try {
    let res = await getMessageRecord<{ data: any[]; totalCount: number }>(data)
    console.log(res)
    if (res.bizCode == 1) {
      tableData.value = res?.data?.data
      totalCount.value = res?.data?.totalCount
    } else {
      ElMessage.error(res?.msg)
    }
  } catch (error) {}
}
let handleSelectionChange = (row: any) => {
  console.log(row)
}
// 查看会话详情
let handleClick = () => {}
// 修改分页
let tablePageChange = (row: { limit: number; page: number }) => {
  pageSize.value = row.limit
  pageIndex.value = row.page
  getMessageRecordList()
}
// 展示链路
const showLink = async (row: any) => {
  const res: any = await getMessageTracingApi({ messageId: tableData.value[row].messageId })
  if (res.bizCode === 1) {
    let result = res.data
    tableData.value[row].url1 = `https://tracing.mallcoo.cn/?traceId=${result.tracingId}`
    tableData.value[row].url2 = `${config.baseUrl}/a/pms2/aigc/textHistory?sessionID=${result.sessionId}&startTime=${sessionForm.value.beginTime}&endTime=${sessionForm.value.endTime}`
    tableData.value[row].showLink = true
  }
}
// 链路跟踪跳转
const linkurl = (url: string) => {
  window.open(url)
}
const linkurlDetail = (id: string) => {
  window.open(`/a/console/assistant/sessionrecordingdetail?mallID=${mallID.value}&sessionId=${id}&startTime=${sessionForm.value.beginTime}&endTime=${sessionForm.value.endTime}`, '_blank')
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
    mpUserName: '',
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
<style lang="scss" scoped>
.pagination-box {
  display: flex;
  justify-content: flex-end;
}
.cell-content {
  // max-height: 3em; /* 约为3行文字的高度 */
  overflow: hidden;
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
}
.el-date-editor .el-range-input {
  width: 300px !important;
}
</style>
