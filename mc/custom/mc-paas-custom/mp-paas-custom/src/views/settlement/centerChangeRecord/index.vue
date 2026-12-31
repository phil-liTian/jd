<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      
      <!-- 搜索栏 -->
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="最后更新人：" prop="lastUpdater">
                <el-input
                  v-model="searchForm.lastUpdater"
                  clearable
                  placeholder="请输入最后更新人"
                  maxlength="30"
                />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="变更字段：" prop="changeField">
                <el-select v-model="searchForm.changeField" clearable placeholder="请选择变更字段">
                  <el-option label="结算周期" value="settlementCycle" />
                  <el-option label="公允值" value="fairValue" />
                  <el-option label="积分结算中心名称" value="centerName" />
                  <el-option label="公司名称" value="companyName" />
                  <el-option label="纳税人识别号" value="taxpayerId" />
                  <el-option label="税务登记地址" value="taxAddress" />
                  <el-option label="电话号码" value="phoneNumber" />
                  <el-option label="开户银行" value="bankName" />
                  <el-option label="银行账号" value="bankAccount" />
                </el-select>
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查找
            </el-button>
            <el-button size="default" plain @click="resetSearch">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <!-- 表格 -->
      <div class="mg-result-box">
        <el-table :data="tableData" stripe style="width: 100%">
          <el-table-column prop="id" label="ID" width="80" />
          <el-table-column prop="lastUpdater" label="最后更新人" width="150" />
          <el-table-column prop="lastUpdateTime" label="最后修改时间" width="180" />
          <!-- <el-table-column prop="changeField" label="变更字段" width="150">
            <template #default="scope">
              {{ getChangeFieldName(scope.row.changeField) }}
            </template>
          </el-table-column> -->
          <el-table-column prop="beforeChange" label="变更前" min-width="200">
            <template #default="scope">
              <el-button type="primary" size="small" @click="showDetail(scope.row, 'oldValue')">查看</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="afterChange" label="变更后" min-width="200">
            <template #default="scope">
              <el-button type="primary" size="small" @click="showDetail(scope.row, 'newValue')">查看</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <!-- 分页 -->
      <div class="mg-pagination-box">
        <el-pagination
          :current-page="currentPage"
          :page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>
    
    <!-- 详情弹窗 -->
    <el-dialog
      v-model="detailDialogVisible"
      :title="detailTitle"
      width="600px"
      destroy-on-close
    >
      <div class="detail-content">
        <el-form label-width="120px">
          <el-form-item label="组织节点：">
            <div class="org-nodes">
              {{ formatOrgNodes(currentDetail.orgNodes) }}
            </div>
          </el-form-item>
          <el-form-item label="结算主体：">
            <span>{{ currentDetail.unitName || '-' }}</span>
          </el-form-item>
          <el-form-item label="公司名称：">
            <span>{{ currentDetail.companyName || '-' }}</span>
          </el-form-item>
          <el-form-item label="纳税人识别号：">
            <span>{{ currentDetail.taxpayerId || '-' }}</span>
          </el-form-item>
          <el-form-item label="税务登记地址：">
            <span>{{ currentDetail.taxAddress || '-' }}</span>
          </el-form-item>
          <el-form-item label="电话号码：">
            <span>{{ currentDetail.phoneNumber || '-' }}</span>
          </el-form-item>
          <el-form-item label="开户银行：">
            <span>{{ currentDetail.bankName || '-' }}</span>
          </el-form-item>
          <el-form-item label="银行账号：">
            <span>{{ currentDetail.bankAccount || '-' }}</span>
          </el-form-item>
          <el-form-item label="业务联系人：">
            <div class="business-contacts">
              {{ formatBusinessContacts(currentDetail.businessContacts) }}
            </div>
          </el-form-item>
        </el-form>
      </div>
      <template #footer>
        <el-button @click="detailDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getSettlementCenterChangeLogList } from '@/api/settlement'

const route = useRoute()
const title = ref(route.meta.title)

// 搜索表单
const searchForm = reactive({
  lastUpdater: '',
})

// 表格数据
const tableData = ref<any[]>([])

// 分页
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 详情弹窗
const detailDialogVisible = ref(false)
const detailTitle = ref('')
const currentDetail = ref<any>({})

// 格式化组织节点
const formatOrgNodes = (orgNodes: any): string => {
  if (!orgNodes) return '-'
  
  const getNodeNames = (node: any): string[] => {
    const names: string[] = []
    if (node.name) names.push(node.name)
    if (node.children && node.children.length > 0) {
      node.children.forEach((child: any) => {
        names.push(...getNodeNames(child))
      })
    }
    return names
  }
  
  return getNodeNames(orgNodes).join(' > ')
}

// 格式化业务联系人
const formatBusinessContacts = (contacts: any[]): string => {
  if (!contacts || contacts.length === 0) return '-'
  return contacts.map(contact => contact.name || '-').join(', ')
}

// 显示详情
const showDetail = (row: any, type: 'oldValue' | 'newValue') => {
  try {
    const value = type === 'oldValue' ? row.oldValue : row.newValue
    if (typeof value === 'string') {
      currentDetail.value = JSON.parse(value)
    } else {
      currentDetail.value = value
    }
    detailTitle.value = type === 'oldValue' ? '变更前详情' : '变更后详情'
    detailDialogVisible.value = true
  } catch (error) {
    console.error('解析详情数据失败:', error)
    ElMessage.error('数据格式错误')
  }
}

// 变更字段映射
// const changeFieldMap: Record<string, string> = {
//   settlementCycle: '结算周期',
//   fairValue: '公允值',
//   centerName: '积分结算中心名称',
//   companyName: '公司名称',
//   taxpayerId: '纳税人识别号',
//   taxAddress: '税务登记地址',
//   phoneNumber: '电话号码',
//   bankName: '开户银行',
//   bankAccount: '银行账号'
// }

// // 获取变更字段中文名
// const getChangeFieldName = (field: string): string => {
//   return changeFieldMap[field] || field
// }

// 搜索方法
const handleSearch = async () => {
  try {
    const params = {
      operator: searchForm.lastUpdater, // 最后更新人
      operatorId: '', // 操作人ID 
      pageIndex: currentPage.value,
      pageSize: pageSize.value
    }
    
    const res = await getSettlementCenterChangeLogList(params)

    if (res.m === 1 && res.d.bizCode == 1) {
      tableData.value = res.d.data?.data?.map((item: any) => ({
        id: item.id,
        centerId: item.centerId,
        lastUpdater: item.operator,
        lastUpdateTime: item.newValue.updateTime,
        oldValue: item.oldValue,
        newValue: item.newValue
      })) || []
      
      total.value = res.d?.data?.totalCount || 0
    } else {
      ElMessage.error(res.d.msg || '获取数据失败')
    }
  } catch (error) {
    console.error('获取结算中心变更记录失败:', error)
    ElMessage.error('获取数据失败')
  }
}

// 重置搜索
const resetSearch = () => {
  searchForm.lastUpdater = ''
}

// 分页方法
const handleSizeChange = (val: number) => {
  pageSize.value = val
  currentPage.value = 1
  handleSearch()
}

const handleCurrentChange = (val: number) => {
  currentPage.value = val
  handleSearch()
}


// 页面初始化
onMounted(async () => {
  await handleSearch()
})
</script>

<style>
body {
  margin: 0;
}
</style>
<style scoped>
/* 使用项目全局样式，无需额外样式 */
</style>