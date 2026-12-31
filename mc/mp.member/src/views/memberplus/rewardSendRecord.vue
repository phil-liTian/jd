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
                <el-input v-model="form.cardTitle" placeholder="请输入卡级" clearable maxlength="50"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="奖励类型">
                <el-select v-model="form.rewardType" style="width: 100%" clearable placeholder="请选择奖励类型">
                  <el-option v-for="item in rewardTypeOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-show="searchExpanded">
            <el-col :span="6">
              <el-form-item label="状态">
                <el-select v-model="form.rewardStatus" style="width: 100%" clearable placeholder="请选择状态">
                  <el-option v-for="item in statusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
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
          <el-table-column prop="id" label="发放ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeV2PlusID" label="权益ID" width="120"></el-table-column>
          <el-table-column prop="memberPrivilegeName" label="权益名称" min-width="180"></el-table-column>
          <el-table-column prop="rewardType" label="奖励类型" width="120">
            <template v-slot="{ row }">
              {{ getRewardTypeName(row.rewardType) }}
            </template>
          </el-table-column>
          <el-table-column prop="ruleNo" label="券模板编号" width="200"></el-table-column>
          <el-table-column prop="planCount" label="应发数量" width="100"></el-table-column>
          <el-table-column prop="actualCount" label="实发数量" width="100"></el-table-column>
          <el-table-column prop="userId" label="用户ID" width="120"></el-table-column>
          <el-table-column prop="cardNo" label="会员卡号" width="150"></el-table-column>
          <el-table-column prop="mobile" label="会员手机" width="150"></el-table-column>
          <el-table-column prop="cardTitle" label="卡级" width="150"></el-table-column>
          <el-table-column prop="rewardStatus" label="奖励状态" width="120">
            <template v-slot="{ row }">
              <el-tag :type="getStatusType(row.rewardStatus)">
                {{ getStatusName(row.rewardStatus) }}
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
    <el-dialog v-model="dialogVisible" title="记录详情" width="800px">
      <div v-if="recordDetail" class="record-detail">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="发放ID">{{ recordDetail.id }}</el-descriptions-item>
          <el-descriptions-item label="商场ID">{{ recordDetail.mallId }}</el-descriptions-item>
          <el-descriptions-item label="权益ID">{{ recordDetail.memberPrivilegeV2PlusID }}</el-descriptions-item>
          <el-descriptions-item label="权益名称">{{ recordDetail.memberPrivilegeName }}</el-descriptions-item>
          <el-descriptions-item label="权益分类">{{ recordDetail.privilegeCategoryName }}</el-descriptions-item>
          <el-descriptions-item label="奖励类型">{{ getRewardTypeName(recordDetail.rewardType) }}</el-descriptions-item>
          <el-descriptions-item label="奖励状态">{{ getStatusName(recordDetail.rewardStatus) }}</el-descriptions-item>
          <el-descriptions-item label="应发数量">{{ recordDetail.planCount || 1 }}</el-descriptions-item>
          <el-descriptions-item label="实发数量">{{ recordDetail.actualCount || 0 }}</el-descriptions-item>
          <el-descriptions-item label="作废数量">{{ recordDetail.invalidCount || 0 }}</el-descriptions-item>
          <el-descriptions-item label="失败原因">{{ recordDetail.failReason || '-' }}</el-descriptions-item>
          <el-descriptions-item label="创建时间">{{ recordDetail.createTime }}</el-descriptions-item>
          <el-descriptions-item label="最后更新人">{{ recordDetail.updateUser || '-' }}</el-descriptions-item>
          <el-descriptions-item label="最后修改时间">{{ recordDetail.updateTime || '-' }}</el-descriptions-item>
        </el-descriptions>

        <h4 style="margin-top: 20px">会员信息</h4>
        <el-descriptions :column="2" border>
          <el-descriptions-item label="用户ID">{{ recordDetail.userId }}</el-descriptions-item>
          <el-descriptions-item label="会员卡号">{{ recordDetail.cardNo || '-' }}</el-descriptions-item>
          <el-descriptions-item label="会员手机">{{ recordDetail.mobile || '-' }}</el-descriptions-item>
          <el-descriptions-item label="卡级">{{ recordDetail.cardTitle || '-' }}</el-descriptions-item>
        </el-descriptions>

        <h4 style="margin-top: 20px">奖励信息</h4>
        <el-descriptions :column="2" border>
          <el-descriptions-item label="奖励ID">{{ recordDetail.rewardId }}</el-descriptions-item>
          <el-descriptions-item label="券ID">{{ recordDetail.couponId }}</el-descriptions-item>
          <el-descriptions-item label="券名称">{{ recordDetail.name }}</el-descriptions-item>
          <el-descriptions-item label="券模板编号">{{ recordDetail.ruleNo }}</el-descriptions-item>
          <el-descriptions-item label="有效期">{{ recordDetail.yxq }}</el-descriptions-item>
          <el-descriptions-item label="券码">{{ recordDetail.vCode }}</el-descriptions-item>
        </el-descriptions>

        <h4 style="margin-top: 20px">结算信息</h4>
        <el-descriptions :column="2" border>
          <el-descriptions-item label="参与分摊结算">{{ recordDetail.joinPartInSettlement ? '是' : '否' }}</el-descriptions-item>
          <el-descriptions-item label="结算版本">{{ recordDetail.settlementVersion || '-' }}</el-descriptions-item>
        </el-descriptions>
      </div>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import { onMounted, reactive, toRefs, markRaw, ref } from 'vue'
import { ElMessage, ElMessageBox  } from 'element-plus'
import { useStore } from 'vuex'
import { Search } from '@element-plus/icons-vue'
import { getRewardRecordList, getRewardRecordDetail, exportRewardRecords } from '@/api/member'

export default {
  name: 'rewardSendRecord',
  data(): any {
    return {
      rewardTypeOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '积分' },
        { value: 2, name: '券' },
        { value: 3, name: '抽奖机会' },
      ],
      statusOptions: [
        { value: 0, name: '全部' },
        { value: 1, name: '等待发放' },
        { value: 2, name: '发放成功' },
        { value: 3, name: '发放失败' },
        { value: 4, name: '作废成功' },
        { value: 5, name: '作废失败' },
        { value: 6, name: '部分成功' },
        { value: 7, name: '部分作废' },
        { value: 8, name: '已使用' },
        { value: 9, name: '已过期' },
        { value: 10, name: '已退还' },
      ],
    }
  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)
    const dialogVisible = ref(false)
    const searchExpanded = ref(false)
    const recordDetail = ref({})

    const state = reactive({
      form: {
        memberPrivilegeName: '',
        memberPrivilegeV2PlusID: '',
        ruleNo: '',
        userId: '',
        cardNo: '',
        mobile: '',
        cardTitle: '',
        rewardType: 0,
        rewardStatus: 0,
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
        rewardType: state.form.rewardType === 0 ? null : state.form.rewardType,
        rewardStatus: state.form.rewardStatus === 0 ? null : state.form.rewardStatus,
        startTime: state.form.timeRange && state.form.timeRange[0] ? state.form.timeRange[0] : null,
        endTime: state.form.timeRange && state.form.timeRange[1] ? state.form.timeRange[1] : null,
      }

      const res: any = await getRewardRecordList(data)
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
        rewardType: state.form.rewardType === 0 ? null : state.form.rewardType,
        rewardStatus: state.form.rewardStatus === 0 ? null : state.form.rewardStatus,
        startTime: state.form.timeRange && state.form.timeRange[0] ? state.form.timeRange[0] : null,
        endTime: state.form.timeRange && state.form.timeRange[1] ? state.form.timeRange[1] : null,
      }
      const res: any = await exportRewardRecords(data);
      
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
      state.form.rewardType = 0
      state.form.rewardStatus = 0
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
      const res: any = await getRewardRecordDetail({ id: row.id })
      if (res.m === 1) {
        recordDetail.value = res.d.data
        dialogVisible.value = true
      } else {
        ElMessage.error(res.e || '查询详情失败')
      }
    }

    const getStatusType = (status: number) => {
      const map: any = {
        1: 'info',     // 等待发放
        2: 'success',  // 发放成功
        3: 'danger',   // 发放失败
        4: 'success',  // 作废成功
        5: 'danger',   // 作废失败
        6: 'warning',  // 部分成功
        7: 'warning',  // 部分作废
        8: 'success',  // 已使用
        9: 'info',     // 已过期
        10: 'info'     // 已退还
      }
      return map[status] || 'info'
    }

    const getStatusName = (status: number) => {
      const map: any = {
        1: '等待发放',
        2: '发放成功',
        3: '发放失败',
        4: '作废成功',
        5: '作废失败',
        6: '部分成功',
        7: '部分作废',
        8: '已使用',
        9: '已过期',
        10: '已退还'
      }
      return map[status] || '-'
    }

    const getRewardTypeName = (type: number) => {
      const map: any = {
        1: '积分',
        2: '券',
        3: '抽奖机会'
      }
      return map[type] || '-'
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

    onMounted(() => {
      // 页面加载时设置默认时间范围（最近31天），然后自动查询
      state.form.timeRange = getDefaultTimeRange()
      getList()
    })

    return {
      search,
      searchExpanded,
      ...toRefs(state),
      dialogVisible,
      recordDetail,
      getList,
      handleReset,
      changePage,
      handleDetail,
      handleExport,
      getStatusType,
      getStatusName,
      getRewardTypeName,
      hasMemberSpecified,
      validateTimeRange
    }
  },
}
</script>

<style lang="scss" scoped>
.record-detail {
  padding: 10px;
}
</style>