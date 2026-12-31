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
              <el-form-item label="发放类型">
                <el-select v-model="form.scheduleType" style="width: 100%" clearable placeholder="请选择发放类型">
                  <el-option v-for="item in scheduleTypeOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="状态">
                <el-select v-model="form.taskStatus" style="width: 100%" clearable placeholder="请选择状态">
                  <el-option v-for="item in statusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-show="searchExpanded">
            <el-col :span="6">
              <el-form-item label="计划ID">
                <el-input v-model="form.id" placeholder="请输入计划ID" clearable maxlength="20"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="发放周期">
                <el-select v-model="form.scheduleCycle" style="width: 100%" clearable placeholder="请选择发放周期">
                  <el-option :value="1" label="每月1号"></el-option>
                  <el-option :value="2" label="每季度第1个月1号"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="执行时间">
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


      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" v-loading="table.listLoading">
          <el-table-column prop="id" label="计划ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeV2PlusID" label="权益ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeName" label="权益名称" min-width="150"></el-table-column>
          <el-table-column prop="scheduleType" label="发放类型" width="100">
            <template v-slot="{ row }">
              <span v-if="row.scheduleType == 1">单次发放</span>
              <span v-else-if="row.scheduleType == 2">循环发放</span>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="scheduleCycle" label="发放周期" width="120">
            <template v-slot="{ row }">
              {{ getScheduleCycleName(row.scheduleCycle) }}
            </template>
          </el-table-column>
          <el-table-column prop="excuteTime" label="执行时间" width="180"></el-table-column>
          <el-table-column prop="taskStatus" label="状态" width="100">
            <template v-slot="{ row }">
              <el-tag :type="getStatusType(row.taskStatus)">
                {{ getStatusName(row.taskStatus) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
          <el-table-column label="操作" width="100" fixed="right">
            <template v-slot="{ row }">
              <el-button
                type="text"
                size="small"
                @click="handleDetail(row)"
                >详情</el-button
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
    <el-dialog v-model="dialogVisible" title="计划详情" width="600px">
      <div v-if="scheduleDetail" class="schedule-detail">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="计划ID">{{ scheduleDetail.id }}</el-descriptions-item>
          <el-descriptions-item label="商场ID">{{ scheduleDetail.mallId }}</el-descriptions-item>
          <el-descriptions-item label="权益ID">{{ scheduleDetail.memberPrivilegeV2PlusID }}</el-descriptions-item>
          <el-descriptions-item label="权益名称">{{ scheduleDetail.memberPrivilegeName }}</el-descriptions-item>
          <el-descriptions-item label="发放类型">{{ scheduleDetail.scheduleTypeName }}</el-descriptions-item>
          <el-descriptions-item label="发放周期">{{ getScheduleCycleName(scheduleDetail.scheduleCycle) }}</el-descriptions-item>
          <el-descriptions-item label="任务状态">{{ scheduleDetail.taskStatusName }}</el-descriptions-item>
          <el-descriptions-item label="计划批次号">{{ scheduleDetail.batchNo }}</el-descriptions-item>
          <el-descriptions-item label="执行时间">{{ scheduleDetail.excuteTime }}</el-descriptions-item>
          <el-descriptions-item label="上一次执行的会员卡ID">{{ scheduleDetail.lastMallCardID || '-' }}</el-descriptions-item>
          <el-descriptions-item label="描述" :span="2">{{ scheduleDetail.desc || '-' }}</el-descriptions-item>
          <el-descriptions-item label="创建时间" :span="2">{{ scheduleDetail.createTime }}</el-descriptions-item>
          <el-descriptions-item label="更新时间" :span="2">{{ scheduleDetail.updateTime || '-' }}</el-descriptions-item>
        </el-descriptions>
      </div>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { getRewardSendScheduleList, getRewardSendScheduleDetail } from '@/api/member'

export default {
  name: 'rewardSendSchedule',
  data(): any {
    return {
      scheduleTypeOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '单次发放' },
        { value: 2, name: '循环发放' },
      ],
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '待执行' },
        { value: 2, name: '执行中' },
        { value: 3, name: '成功' },
        { value: 4, name: '失败' },
      ],
    }
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)
    const dialogVisible = ref(false)
    const scheduleDetail = ref({})

    const searchExpanded = ref(false)

    const state = reactive({
      form: {
        memberPrivilegeName: '',
        memberPrivilegeV2PlusID: '',
        id: '',
        scheduleCycle: null,
        scheduleType: 0,
        taskStatus: 0,
        timeRange: [],
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        prePageIndex: 1,
        listLoading: false,
        pageData: [],
        total: 0,
      },
    })

    const getList = async () => {
      state.table.listLoading = true
      const data = {
        mallId: mallId,
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
        prePageIndex: state.table.prePageIndex,
        memberPrivilegeName: state.form.memberPrivilegeName,
        memberPrivilegeV2PlusID: state.form.memberPrivilegeV2PlusID ? Number(state.form.memberPrivilegeV2PlusID) : null,
        id: state.form.id ? Number(state.form.id) : null,
        scheduleCycle: state.form.scheduleCycle || null,
        scheduleType: state.form.scheduleType === 0 ? null : state.form.scheduleType,
        taskStatus: state.form.taskStatus === 0 ? null : state.form.taskStatus,
        startTime: state.form.timeRange[0] || null,
        endTime: state.form.timeRange[1] || null,
      }
      
      const res: any = await getRewardSendScheduleList(data)
      state.table.listLoading = false
      
      if (res.m === 1) {
        state.table.pageData = res?.d?.data?.data
        state.table.total = res.d.data.totalCount
      } else {
        ElMessage.error(res.e || '查询失败')
      }
    }

    const handleReset = () => {
      state.form.memberPrivilegeName = ''
      state.form.memberPrivilegeV2PlusID = ''
      state.form.id = ''
      state.form.scheduleCycle = null
      state.form.scheduleType = 0
      state.form.taskStatus = 0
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
      const res: any = await getRewardSendScheduleDetail({ id: row.id })
      if (res.m === 1) {
        scheduleDetail.value = res.d.data
        dialogVisible.value = true
      } else {
        ElMessage.error(res.e || '查询详情失败')
      }
    }


    const getStatusType = (status: number) => {
      const map: any = {
        1: 'info',      // 待执行
        2: 'warning',   // 执行中
        3: 'success',   // 成功
        4: 'danger'     // 失败
      }
      return map[status] || 'info'
    }

    const getStatusName = (status: number) => {
      const map: any = {
        1: '待执行',
        2: '执行中',
        3: '成功',
        4: '失败'
      }
      return map[status] || '-'
    }

    const getScheduleCycleName = (cycle: number) => {
      const map: any = {
        1: '每月1号',
        2: '每季度第1个月1号'
      }
      return map[cycle] || '-'
    }

    onMounted(() => {
      getList()
    })

    return {
      search,
      searchExpanded,
      ...toRefs(state),
      dialogVisible,
      scheduleDetail,
      getList,
      handleReset,
      changePage,
      handleDetail,
      getStatusType,
      getStatusName,
      getScheduleCycleName
    }
  },
}
</script>

<style lang="scss" scoped>
.schedule-detail {
  padding: 10px;
}
</style>