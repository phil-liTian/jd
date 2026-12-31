<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="sform" label-width="120px" size="large" :model="form">
          <el-row :gutter="24">
            <el-col :span="6">
              <el-form-item label="权益名称">
                <el-input v-model="form.memberPrivilegeName" placeholder="请输入权益名称" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="权益ID">
                <el-input v-model="form.memberPrivilegeV2PlusID" placeholder="请输入权益ID" clearable maxlength="20"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="券模板编号">
                <el-input v-model="form.ruleNo" placeholder="请输入券模板编号" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户ID">
                <el-input v-model="form.userId" placeholder="请输入用户ID" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-show="searchExpanded">
            <el-col :span="6">
              <el-form-item label="会员卡号">
                <el-input v-model="form.cardNo" placeholder="请输入会员卡号" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="会员手机">
                <el-input v-model="form.mobile" placeholder="请输入会员手机" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="卡级">
                <el-select v-model="form.cardTitle" style="width: 100%" clearable filterable placeholder="请选择卡级">
                  <el-option v-for="item in memberCardConfigList" :value="item.label" :label="item.label" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="状态">
                <el-select v-model="form.sendTaskStatus" style="width: 100%" clearable placeholder="请选择状态">
                  <el-option v-for="item in statusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-show="searchExpanded">
            <el-col :span="6">
              <el-form-item label="发放时间">
                <el-date-picker
                  v-model="form.timeRange"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY/MM/DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  style="width: 100%"
                />
              </el-form-item>
            </el-col>
          </el-row>
          
          <el-form-item>
            <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
            <el-button size="default" @click="handleReset" round class="search-btn wd-80">重置</el-button>
            <el-button type="text" @click="searchExpanded = !searchExpanded">
              {{ searchExpanded ? '收起' : '展开' }}
              <el-icon style="margin-left:2px"><component :is="searchExpanded ? 'ArrowUp' : 'ArrowDown'" /></el-icon>
            </el-button>
          </el-form-item>
        </el-form>
      </div>

       <div class="mg-operation-box">
          <el-button icon="Download"  type="primary" @click="handleExport">导出</el-button>
        </div>

      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" v-loading="table.listLoading">
          <el-table-column prop="id" label="任务ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeV2PlusID" label="权益ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeName" label="权益名称" min-width="180"></el-table-column>
          <el-table-column prop="ruleNo" label="券模板编号" width="200"></el-table-column>
          <el-table-column prop="userId" label="用户ID" width="120"></el-table-column>
          <el-table-column prop="cardNo" label="会员卡号" width="150"></el-table-column>
          <el-table-column prop="mobile" label="会员手机" width="150"></el-table-column>
          <el-table-column prop="cardTitle" label="卡级" width="120"></el-table-column>
          <el-table-column prop="planCount" label="应发总量" width="100"></el-table-column>
          <el-table-column prop="actualCount" label="实发总量" width="100"></el-table-column>
          <el-table-column prop="sendTaskStatus" label="状态" width="180">
            <template v-slot="{ row }">
              <el-tag :type="getStatusType(row.sendTaskStatus)">
                {{ getStatusName(row.sendTaskStatus) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="failReason" label="原因" min-width="120"></el-table-column>
          <el-table-column prop="createTime" label="发放时间" width="180"></el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template v-slot="{ row }">
              <el-button
                type="text"
                size="small"
                @click="handleDetail(row)"
                >详情</el-button
              >
              <el-button
                v-if="showRetryButton(row.sendTaskStatus)"
                type="primary"
                size="small"
                @click="handleRetry(row.id)"
                >重试</el-button
              >
              <el-button
                v-if="showManualSendButton(row.sendTaskStatus)"
                type="success"
                size="small"
                @click="handleManualSend(row.id)"
                >发放</el-button
              >
              <el-button
                v-if="showManualCancelButton(row.sendTaskStatus)"
                type="danger"
                size="small"
                @click="handleManualCancel(row.id)"
                >作废</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="changePage"
        />
      </div>
    </div>
    
    <!-- 详情对话框 -->
    <el-dialog v-model="dialogVisible" title="任务详情" width="800px">
      <div v-if="taskDetail" class="task-detail">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="任务ID">{{ taskDetail.id }}</el-descriptions-item>
          <el-descriptions-item label="权益名称">{{ taskDetail.memberPrivilegeName }}</el-descriptions-item>
          <el-descriptions-item label="权益分类">{{ taskDetail.privilegeCategoryName }}</el-descriptions-item>
          <el-descriptions-item label="来源">{{ taskDetail.sourceTypeName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="类型">{{ taskDetail.typeName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="状态">{{ taskDetail.sendTaskStatusName }}</el-descriptions-item>
          <el-descriptions-item label="执行次数">{{ taskDetail.count || 0 }}</el-descriptions-item>
          <el-descriptions-item label="创建时间">{{ taskDetail.createTime }}</el-descriptions-item>
          <el-descriptions-item label="描述" :span="2">{{ taskDetail.desc || '-' }}</el-descriptions-item>
        </el-descriptions>

        <h4 style="margin-top: 20px">会员信息</h4>
        <el-descriptions :column="2" border>
          <el-descriptions-item label="用户ID">{{ taskDetail.userId }}</el-descriptions-item>
          <el-descriptions-item label="会员卡号">{{ taskDetail.cardNo || '-' }}</el-descriptions-item>
          <el-descriptions-item label="会员手机">{{ taskDetail.mobile || '-' }}</el-descriptions-item>
          <el-descriptions-item label="卡级">{{ taskDetail.cardTitle || '-' }}</el-descriptions-item>
        </el-descriptions>

        <h4 style="margin-top: 20px">券发放详情</h4>
        <el-table :data="taskDetail.sendCoupons || []" style="width: 100%">
            <el-table-column prop="name" label="券名称" />
            <el-table-column prop="ruleNo" label="券模板编号" />
            <el-table-column prop="picmId" label="投放ID" />
            <el-table-column label="发放状态">
              <template v-slot="{ row }">
                {{ getSendStateName(row.sendState) }}
              </template>
            </el-table-column>
            <el-table-column prop="sendTime" label="发放时间" />
            <el-table-column prop="couponId" label="券ID" />
            <el-table-column prop="vCode" label="券码" />
          </el-table>
      </div>
    </el-dialog>

    <!-- 操作对话框 -->
    <el-dialog v-model="operationDialogVisible" :title="dialogTitle" width="500px">
      <el-form :model="operationForm">
        <el-form-item label="操作备注">
          <el-input type="textarea" v-model="operationForm.remark" placeholder="请输入操作备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="operationDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleOperationConfirm">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { 
  getRewardSendTaskList, 
  getRewardSendTaskDetail, 
  retryRewardSendTask, 
  manualSendRewardSendTask, 
  manualCancelRewardSendTask,
  exportRewardSendTasks,
  getMemberCards
} from '@/api/member'

export default {
  name: 'rewardSendTask',
  data(): any {
    return {
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '待执行' },
        { value: 2, name: '执行中' },
        { value: 3, name: '全部发放成功' },
        { value: 4, name: '全部发放失败' },
        { value: 5, name: '部分发放成功' },
        { value: 6, name: '全部作废成功' },
        { value: 7, name: '部分作废成功' },
        { value: 8, name: '人工确认-发放成功' },
        { value: 9, name: '人工确认-作废成功' },
      ],
    }
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)
    const dialogVisible = ref(false)
    const operationDialogVisible = ref(false)
    const dialogTitle = ref('')
    const taskDetail = ref({})
    const currentTaskId = ref(0)
    const currentOperationType = ref('')

    const searchExpanded = ref(false)

    const operationForm = reactive({
      remark: ''
    })

    const state = reactive({
      form: {
        memberPrivilegeName: '',
        memberPrivilegeV2PlusID: '',
        ruleNo: '',
        userId: '',
        cardNo: '',
        mobile: '',
        cardTitle: '',
        sendTaskStatus: 0,
        timeRange: [] as string[],
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        prePageIndex: 1,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      memberCardConfigList: [] as any[],
    })

    // 判断是否指定了会员
    const hasMemberSpecified = () => {
      return (state.form.userId && state.form.userId.trim() !== '') ||
             (state.form.cardNo && state.form.cardNo.trim() !== '') ||
             (state.form.mobile && state.form.mobile.trim() !== '')
    }

    // 校验时间范围
    const validateTimeRange = () => {
      // 如果指定了会员，不限制时间
      if (hasMemberSpecified()) {
        return { valid: true, message: '' }
      }

      // 未指定会员时，必须选择时间范围
      if (!state.form.timeRange || state.form.timeRange.length !== 2) {
        return { valid: false, message: '未指定会员时，时间范围不能为空' }
      }

      const startTime = new Date(state.form.timeRange[0])
      const endTime = new Date(state.form.timeRange[1])

      // 校验时间顺序
      if (startTime > endTime) {
        return { valid: false, message: '开始时间不能晚于结束时间' }
      }

      // 校验时间范围不超过31天
      const diffTime = endTime.getTime() - startTime.getTime()
      const diffDays = diffTime / (1000 * 60 * 60 * 24)

      if (diffDays > 31) {
        return { valid: false, message: '未指定会员时，时间范围不能超过31天' }
      }

      return { valid: true, message: '' }
    }

    const getList = async () => {
      // 先进行时间校验
      const validation = validateTimeRange()
      if (!validation.valid) {
        ElMessage.error(validation.message)
        return
      }

      state.table.listLoading = true
      const data = {
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex,
        memberPrivilegeName: state.form.memberPrivilegeName,
        memberPrivilegeV2PlusID: state.form.memberPrivilegeV2PlusID ? Number(state.form.memberPrivilegeV2PlusID) : null,
        ruleNo: state.form.ruleNo,
        userId: state.form.userId,
        cardNo: state.form.cardNo,
        mobile: state.form.mobile,
        cardTitle: state.form.cardTitle,
        sendTaskStatus: state.form.sendTaskStatus === 0 ? null : state.form.sendTaskStatus,
        startTime: state.form.timeRange && state.form.timeRange[0] ? state.form.timeRange[0] : null,
        endTime: state.form.timeRange && state.form.timeRange[1] ? state.form.timeRange[1] : null,
      }

      const res: any = await getRewardSendTaskList(data)
      state.table.listLoading = false

      if (res.m === 1) {
        state.table.pageData = res?.d?.data?.data
        state.table.total = res.d.data.totalCount
      } else {
        ElMessage.error(res.e || '查询失败')
      }
    }

    const handleExport= async () => {
      // 先进行时间校验
      const validation = validateTimeRange()
      if (!validation.valid) {
        ElMessage.error(validation.message)
        return
      }

      const data = {
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex,
        memberPrivilegeName: state.form.memberPrivilegeName,
        memberPrivilegeV2PlusID: state.form.memberPrivilegeV2PlusID ? Number(state.form.memberPrivilegeV2PlusID) : null,
        ruleNo: state.form.ruleNo,
        userId: state.form.userId,
        cardNo: state.form.cardNo,
        mobile: state.form.mobile,
        cardTitle: state.form.cardTitle,
        sendTaskStatus: state.form.sendTaskStatus === 0 ? null : state.form.sendTaskStatus,
        startTime: state.form.timeRange && state.form.timeRange[0] ? state.form.timeRange[0] : null,
        endTime: state.form.timeRange && state.form.timeRange[1] ? state.form.timeRange[1] : null,
      }
      const res: any = await exportRewardSendTasks(data);
      
      let tipsObj = { type: 'success', text: '' }
      if (res?.d?.bizCode === 1) {
        tipsObj.text = '任务生成成功, 是否前往下载中心?'
      } else if (res?.d?.bizCode === 2000) {
        tipsObj = { type: 'error', text: res?.d?.msg || '任务生成成功, 是否前往下载中心?' }
      } else {
        ElMessage.error(res?.d?.msg || '导出失败，请重试！')
        return
      }
      ElMessageBox({
        title: '提示',
        message: tipsObj.text,
        type: tipsObj.type === 'error' ? 'error' : 'success',
        showCancelButton: true,
        center: true,
      }).then(() => {
        // 跳转到下载中心
        var url = `${process.env.VUE_APP_LOCAL}/Export/ExportExcelList?mallID=${mallId}&groupID=6`
        window.open(url)
        console.log('跳转到下载中心')
      })
    }

    const handleReset = () => {
      state.form.memberPrivilegeName = ''
      state.form.memberPrivilegeV2PlusID = ''
      state.form.ruleNo = ''
      state.form.userId = ''
      state.form.cardNo = ''
      state.form.mobile = ''
      state.form.cardTitle = ''
      state.form.sendTaskStatus = 0
      state.form.timeRange = []
      state.table.pageIndex = 1
      getList()
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      state.table.prePageIndex = val
      getList()
    }

    const handleDetail = async (row: any) => {
      const res: any = await getRewardSendTaskDetail({ id: row.id })
      if (res.m === 1) {
        taskDetail.value = res.d.data || res.d
        dialogVisible.value = true
      } else {
        ElMessage.error(res.e || '查询详情失败')
      }
    }

    const handleRetry = (id: number) => {
      ElMessageBox.confirm('确定要重试该任务吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        const res: any = await retryRewardSendTask({ id })
        if (res.m === 1) {
          ElMessage.success('重试成功')
          getList()
        } else {
          ElMessage.error(res.e || '重试失败')
        }
      })
    }

    const handleManualSend = (id: number) => {
      currentTaskId.value = id
      currentOperationType.value = 'send'
      dialogTitle.value = '人工确认-发放'
      operationForm.remark = ''
      operationDialogVisible.value = true
    }

    const handleManualCancel = (id: number) => {
      currentTaskId.value = id
      currentOperationType.value = 'cancel'
      dialogTitle.value = '人工确认-作废'
      operationForm.remark = ''
      operationDialogVisible.value = true
    }

    const handleOperationConfirm = async () => {
      let res: any
      if (currentOperationType.value === 'send') {
        res = await manualSendRewardSendTask({
          id: currentTaskId.value,
          remark: operationForm.remark
        })
      } else {
        res = await manualCancelRewardSendTask({
          id: currentTaskId.value,
          remark: operationForm.remark
        })
      }
      
      if (res.m === 1) {
        ElMessage.success('操作成功')
        operationDialogVisible.value = false
        getList()
      } else {
        ElMessage.error(res.e || '操作失败')
      }
    }

    const showRetryButton = (status: number) => {
      return [4, 5].includes(status) // 全部发放失败、部分发放成功
    }

    const showManualSendButton = (status: number) => {
      return [4, 5].includes(status) // 全部发放失败、部分发放成功
    }

    const showManualCancelButton = (status: number) => {
      return [4].includes(status) // 仅全部发放失败
    }

    const getStatusType = (status: number) => {
      const map: any = {
        1: 'info',      // 待执行
        2: 'warning',   // 执行中
        3: 'success',   // 全部发放成功
        4: 'danger',    // 全部发放失败
        5: 'warning',   // 部分发放成功
        6: 'success',   // 全部作废成功
        7: 'warning',   // 部分作废成功
        8: 'success',   // 人工确认-发放成功
        9: 'info'       // 人工确认-作废成功
      }
      return map[status] || 'info'
    }

    const getStatusName = (status: number) => {
      const map: any = {
        1: '待执行',
        2: '执行中',
        3: '全部发放成功',
        4: '全部发放失败',
        5: '部分发放成功',
        6: '全部作废成功',
        7: '部分作废成功',
        8: '人工确认-发放成功',
        9: '人工确认-作废成功'
      }
      return map[status] || '-'
    }

    const getSendStateName = (sendState: number) => {
      const map: any = {
        0: '无意义',
        1: '等待发放',
        2: '发放成功',
        3: '发放失败'
      }
      return map[sendState] || '-'
    }

    // 获取默认时间范围（最近31天）
    const getDefaultTimeRange = () => {
      const end = new Date()
      const start = new Date()
      start.setDate(start.getDate() - 31)

      const formatDate = (date: Date) => {
        const year = date.getFullYear()
        const month = String(date.getMonth() + 1).padStart(2, '0')
        const day = String(date.getDate()).padStart(2, '0')
        const hours = String(date.getHours()).padStart(2, '0')
        const minutes = String(date.getMinutes()).padStart(2, '0')
        const seconds = String(date.getSeconds()).padStart(2, '0')
        return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`
      }

      return [formatDate(start), formatDate(end)]
    }

    const initMemberCardConfigList = async () => {
      const res: any = await getMemberCards({ mallId: mallId })
      if (res.m === 1) {
        const data = res.d?.data || []
        state.memberCardConfigList = data.map((m: any) => {
          return {
            value: m.cardConfigId,
            label: m.title,
          }
        })
      }
    }

    onMounted(() => {
      // 页面加载时设置默认时间范围（最近31天），然后自动查询
      state.form.timeRange = getDefaultTimeRange()
      initMemberCardConfigList()
      getList()
    })

    return {
      search,
      searchExpanded,
      ...toRefs(state),
      dialogVisible,
      operationDialogVisible,
      dialogTitle,
      taskDetail,
      operationForm,
      getList,
      handleReset,
      changePage,
      handleDetail,
      handleRetry,
      handleManualSend,
      handleManualCancel,
      handleOperationConfirm,
      showRetryButton,
      showManualSendButton,
      showManualCancelButton,
      getStatusType,
      getStatusName,
      getSendStateName,
      handleExport,
      hasMemberSpecified,
      validateTimeRange
    }
  },
}
</script>

<style lang="scss" scoped>
.task-detail {
  padding: 10px;
}
</style>