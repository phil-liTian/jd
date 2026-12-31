<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <div>积分结算单</div>
        <div class="back-btn" @click="goBack">返回积分结算单列表</div>
      </div>

      <!-- Tab 切换 -->
      <el-tabs v-model="activeTab" type="border-card" @tab-change="handleTabChange">
        <el-tab-pane label="结算单" name="statement">
          <div class="download-btn-wrapper">
            <el-button type="primary" @click="downloadStatement">
              <el-icon>
                <Download />
              </el-icon>下载结算单
            </el-button>
          </div>

          <!-- 结算单内容 -->
          <div>
            <!-- 公司信息 -->
            <div class="company-info">
              <div class="company-name">{{ companyInfo.companyName || '--' }}</div>
              <div>公司结算信息</div>
              <div class="company-details">
                <div>
                  <span>公司名称：</span>
                  <span>{{ companyInfo.companyName || '-' }}</span>
                </div>
                <div>
                  <span>纳税人识别号：</span>
                  <span>{{ companyInfo.taxpayerId || '-' }}</span>
                </div>
                <div>
                  <span>税务登记地址：</span>
                  <span>{{ companyInfo.taxAddress || '-' }}</span>
                </div>
                <div>
                  <span>电话号码：</span>
                  <span>{{ companyInfo.phoneNumber || '-' }}</span>
                </div>
                <div>
                  <span>开户银行：</span>
                  <span>{{ companyInfo.bankName || '-' }}</span>
                </div>
                <div>
                  <span>银行账号：</span>
                  <span>{{ companyInfo.bankAccount || '-' }}</span>
                </div>
              </div>
            </div>

            <!-- 表格 -->
            <div class="mg-result-box">
              <el-table :border="true" :data="statementTableData" stripe style="width: 100%">
                <el-table-column prop="settlementPeriod" label="对账月份" min-width="120" />
                <el-table-column prop="settlementUnitCode" label="结算主体编码" min-width="150" />
                <el-table-column prop="settlementUnitName" label="结算主体名称" min-width="150" />
                <el-table-column prop="projectName" label="主体关联项目" min-width="150" />
                <el-table-column prop="initialBonus" label="期初积分" min-width="120" />
                <el-table-column prop="newIssueBonus" label="本期新增发放" min-width="120" />
                <el-table-column prop="newUseBonus" label="本期新增兑分" min-width="120" />
                <el-table-column prop="clearBonus" label="本期积分清零" min-width="120" />
                <el-table-column prop="finalBonus" label="期末清零" min-width="120" />
                <el-table-column prop="curIssueCurUse" label="本场积本次兑" min-width="120" />
                <el-table-column prop="curIssueOtherUse" label="本场积他场兑" min-width="120" />
                <el-table-column prop="otherIssueCurUse" label="他场积本场兑" min-width="120" />
                <el-table-column prop="fairValue" label="积分价值（1积分为0.06元）" min-width="150" />
                <el-table-column prop="payableAmount" label="应付账款（元）" min-width="120" />
                <el-table-column prop="receivableAmount" label="应收账款（元）" min-width="120" />
              </el-table>
            </div>

            <!-- 分页 -->
            <div class="mg-pagination-box">
              <el-pagination :current-page="statementCurrentPage" :page-size="statementPageSize"
                :page-sizes="[10, 20, 50, 100]" :total="statementTotal"
                layout="total, sizes, prev, pager, next, jumper" @size-change="handleStatementSizeChange"
                @current-change="handleStatementCurrentChange" />
            </div>
          </div>
          <div class="filed-desc">
            <div>结算数据字段说明（积分结算按照“先到期先消耗”原则）</div>
            <div>1.对账月份：已月度为积分结算频率，生成积分结算单</div>
            <div>2.结算主体编码：结算主体编码</div>
            <div>3.结算主体名称：结算主体名称</div>
            <div>4.期初积分：周期初本结算单位未被兑换但应承担的积分债务总和</div>
            <div>5.本期新增发放：周期内本结算单位发放给会员的积分总和</div>
            <div>6.本期新增兑分：周期内会员通过兑换等行为实际消耗的积分（包含本场兑换、他场兑换），6=9+10</div>
            <div>7.本期积分清零：周期内过期清零的积分</div>
            <div>8.期末积分：根据“期初积分+本期新增发放-本期新增兑分-本期积分清零”，8=4+5-6-7</div>
            <div>9.本场积本场兑：当前结算主体发放的积分，并在当前结算主体兑换</div>
            <div>10.本场积他场兑：当前结算主体发放的积分，由其他结算主体兑换</div>
            <div>11.他场积本场兑：其他结算主体发放的积分，在本结算主体兑换</div>
            <div>12.积分价值：集团制定的积分公允值，1：0.006 元</div>
            <div>13.应付账款（元）：（本场积本场兑+本场积他场兑）*积分价值；即，13=（9+10）*11</div>
            <div>14.应收账款（元）：（本场积本场兑+他场积本场兑）*积分价值；即，14=（10+11）*11</div>
          </div>
        </el-tab-pane>

        <!-- 结算明细 Tab -->
        <el-tab-pane label="结算明细" name="detail">
          <!-- 搜索栏 -->
          <div class="mg-search-box">
            <el-form ref="detailSearchFormRef" :model="detailSearchForm" label-width="150px" size="large">
              <el-row>
                <el-col :span="8">
                  <el-form-item label="积分订单：" prop="useOrderId">
                    <el-input v-model="detailSearchForm.useOrderId" clearable placeholder="请输入积分订单" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="积分项目名称：" prop="useProjectName">
                    <el-input v-model="detailSearchForm.useProjectName" clearable placeholder="请输入积分项目名称" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="积分消耗类型一级：" prop="useTypeLevel1">
                    <el-input v-model="detailSearchForm.useTypeLevel1" clearable placeholder="请输入积分消耗类型一级" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item label="积分消耗类型二级：" prop="useTypeLevel2">
                    <el-input v-model="detailSearchForm.useTypeLevel2" clearable placeholder="请输入积分消耗类型二级" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="积分生产时间：" prop="produceTimeRange">
                    <el-date-picker v-model="detailSearchForm.produceTimeRange" type="daterange" range-separator="至"
                      start-placeholder="开始日期" end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="积分消耗时间：" prop="useTimeRange">
                    <el-date-picker v-model="detailSearchForm.useTimeRange" type="daterange" range-separator="至"
                      start-placeholder="开始日期" end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item label="积分生产类型一级：" prop="produceTypeLevel1">
                    <el-input v-model="detailSearchForm.produceTypeLevel1" clearable placeholder="请输入积分生产类型一级" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="积分生产类型二级：" prop="produceTypeLevel2">
                    <el-input v-model="detailSearchForm.produceTypeLevel2" clearable placeholder="请输入积分生产类型二级" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item>
                    <el-button size="default" plain type="primary" @click="handleDetailSearch">
                      <el-icon>
                        <Search />
                      </el-icon>查询
                    </el-button>
                    <el-button size="default" plain @click="resetDetailSearch">重置</el-button>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </div>

          <!-- 下载按钮 -->
          <div class="download-btn-wrapper">
            <el-button type="primary" @click="downloadDetail">
              <el-icon>
                <Download />
              </el-icon>下载结算明细
            </el-button>
          </div>

          <!-- 公司名称提示 -->
          <div class="company-name-tip">
            积分结算对账明细：{{ companyInfo.companyName || '--' }}
          </div>

          <!-- 表格 -->
          <div class="mg-result-box">
            <el-table :border="true" :data="detailTableData" stripe style="width: 100%">
              <el-table-column prop="useOrderId" label="积分消耗订单ID" min-width="150" />
              <el-table-column prop="useTime" label="积分消耗时间" min-width="180" />
              <el-table-column prop="useUnitCode" label="积分消耗主体编码" min-width="150" />
              <el-table-column prop="useUnitName" label="积分消耗主体名称" min-width="150" />
              <el-table-column prop="useProjectCode" label="积分消耗项目编码" min-width="150" />
              <el-table-column prop="useProjectName" label="积分消耗项目名称" min-width="150" />
              <el-table-column prop="useBonusAction" label="使用积分动作" min-width="150" />
              <el-table-column prop="useBonusScene" label="使用积分场景" min-width="150" />
              <el-table-column prop="useBonus" label="积分消耗分摊值" min-width="120" />
              <el-table-column prop="produceOrderId" label="积分生产订单ID" min-width="150" />
              <el-table-column prop="produceTime" label="积分生产时间" min-width="180" />
              <el-table-column prop="produceUnitCode" label="积分生产主体编码" min-width="150" />
              <el-table-column prop="produceProjectCode" label="积分生产项目编码" min-width="150" />
              <el-table-column prop="produceProjectName" label="积分生产项目名称" min-width="150" />
              <el-table-column prop="productBonusAction" label="生产积分动作" min-width="150" />
              <el-table-column prop="productBonusScene" label="生成积分场景" min-width="150" />
            </el-table>
          </div>

          <!-- 分页 -->
          <div class="mg-pagination-box">
            <el-pagination :current-page="detailCurrentPage" :page-size="detailPageSize"
              :page-sizes="[10, 20, 50, 100]" :total="detailTotal" layout="total, sizes, prev, pager, next, jumper"
              @size-change="handleDetailSizeChange" @current-change="handleDetailCurrentChange" />
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, Download } from '@element-plus/icons-vue'
import { getSettlementReconciliationList, getSettlementReconciliationDetailList, getSettlementUnitDetail, exportSettlement } from '@/api/settlement'
import type { FormInstance } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

// 当前激活的标签
const activeTab = ref('statement')

// 公司信息
const companyInfo = reactive({
  companyName: '',
  taxpayerId: '',
  taxAddress: '',
  phoneNumber: '',
  bankName: '',
  bankAccount: ''
})

// 结算单相关数据
const statementTableData = ref<any[]>([])
const statementCurrentPage = ref(1)
const statementPageSize = ref(10)
const statementTotal = ref(0)

// 结算明细相关数据
const detailSearchFormRef = ref<FormInstance>()
const detailSearchForm = reactive({
  useOrderId: '',
  useProjectName: '',
  useTypeLevel1: '',
  useTypeLevel2: '',
  produceTimeRange: [],
  useTimeRange: [],
  produceTypeLevel1: '',
  produceTypeLevel2: ''
})
const detailTableData = ref<any[]>([])
const detailCurrentPage = ref(1)
const detailPageSize = ref(10)
const detailTotal = ref(0)

// 获取公司信息
const getCompanyInfo = async () => {
  const psuId = route.query.psuId;
  try {
    const params = {
      id: psuId
    }
    const res = await getSettlementUnitDetail(params)
    if (res.m === 1 && res.d.bizCode == 1) {
      companyInfo.companyName = res.d.data.companyName || ''
      companyInfo.taxpayerId = res.d.data.taxpayerId || ''
      companyInfo.taxAddress = res.d.data.taxAddress || ''
      companyInfo.phoneNumber = res.d.data.phoneNumber || ''
      companyInfo.bankName = res.d.data.bankName || ''
      companyInfo.bankAccount = res.d.data.bankAccount || ''
    } else {
      ElMessage.error(res.d.msg || '获取公司信息失败')
    }
  } catch (error) {
    ElMessage.error('获取公司信息失败')
  }
}

// 获取结算单列表
const getStatementList = async () => {
  try {
    const psuId = route.query.psuId;
    const unitName = route.query.unitName || '';
    const settlementPeriod = route.query.settlementPeriod || '';
    const params = {
      pageIndex: statementCurrentPage.value,
      pageSize: statementPageSize.value,
      unitId: psuId, // 结算主体ID 
      status: 0, // 对账状态：1-待确认，2-已确认，3-已撤回，4-审批中，5-未通过
      unitName, // 结算主体名称 
      settlementPeriod, // 对账月份，格式：yyyyMM   
    }

    const res = await getSettlementReconciliationList(params)
    // const res = {
    //   "bizCode": 0,
    //   "msg": "",
    //   "data": {
    //     "pageIndex": 0,
    //     "pageSize": 0,
    //     "totalCount": 0,
    //     "data": [
    //       {
    //         "id": 0,
    //         "settlementId": 0,
    //         "reconciliationNo": "",
    //         "reconciliationTime": "",
    //         "status": 0,
    //         "settlementCenterName": "测试公司名称1",
    //         "settlementUnitName": "测试公司名称1",
    //         "settlementUnitCode": "",
    //         "settlementPeriod": "",
    //         "projectId": 0,
    //         "projectName": "",
    //         "initialBonus": 0,
    //         "newIssueBonus": 0,
    //         "newUseBonus": 0,
    //         "clearBonus": 0,
    //         "finalBonus": 0,
    //         "curIssueCurUse": 0,
    //         "curIssueOtherUse": 0,
    //         "otherIssueCurUse": 0,
    //         "fairValue": 0,
    //         "payableAmount": 0,
    //         "receivableAmount": 0,
    //         "remark": "",
    //         "operator": "",
    //         "createTime": "",
    //         "updateTime": ""
    //       }
    //     ]
    //   }
    // }
    if (res.m === 1 && res.d.bizCode == 1) {
      statementTableData.value = res.d.data?.data || []
      statementTotal.value = res.d.data?.totalCount || 0
    }

    // 根据主体id查公司详情
    await getCompanyInfo()
  } catch (error) {
    ElMessage.error('获取数据失败')
  }
}

// 获取结算明细列表
const getDetailList = async () => {
  try {
    const id = route.query.id;
    const params = {
      id, // 对账单ID 
      pageIndex: detailCurrentPage.value,
      pageSize: detailPageSize.value
    }

    const res = await getSettlementReconciliationDetailList(params)
    // const res = {
    //   "bizCode": 0,
    //   "msg": "",
    //   "data": {
    //     "pageIndex": 0,
    //     "pageSize": 0,
    //     "totalCount": 0,
    //     "data": [
    //       {
    //         "id": 0,
    //         "reconciliationId": 0,
    //         "useOrderId": 0,
    //         "useTime": "",
    //         "useUnitCode": "",
    //         "useUnitName": "测试",
    //         "useProjectId": 0,
    //         "useProjectCode": "",
    //         "useProjectName": "测试",
    //         "useTypeLevel1": "",
    //         "useTypeLevel2": "",
    //         "useBonus": 0,
    //         "produceOrderId": 0,
    //         "produceTime": "",
    //         "produceUnitCode": "",
    //         "produceUnitName": "测试",
    //         "produceProjectCode": "",
    //         "produceProjectName": "测试",
    //         "produceProjectId": 0,
    //         "produceTypeLevel1": "",
    //         "produceTypeLevel2": "",
    //         "createTime": "",
    //         "updateTime": ""
    //       }
    //     ]
    //   }
    // }
    if (res.m === 1 && res.d.bizCode == 1) {
      detailTableData.value = res.d.data?.data || []
      detailTotal.value = res.d.data?.totalCount || 0
    } else {
      ElMessage.error(res.d.msg || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  }
}

// 结算单分页
const handleStatementSizeChange = (val: number) => {
  statementPageSize.value = val
  getStatementList()
}

const handleStatementCurrentChange = (val: number) => {
  statementCurrentPage.value = val
  getStatementList()
}

// 结算明细搜索
const handleDetailSearch = () => {
  detailCurrentPage.value = 1
  getDetailList()
}

const resetDetailSearch = () => {
  detailSearchFormRef.value?.resetFields()
  detailCurrentPage.value = 1
  getDetailList()
}

// 结算明细分页
const handleDetailSizeChange = (val: number) => {
  detailPageSize.value = val
  getDetailList()
}

const handleDetailCurrentChange = (val: number) => {
  detailCurrentPage.value = val
  getDetailList()
}

// 下载结算单
const downloadStatement = async () => {
  // 检查是否有选中的结算单
  if (statementTableData.value.length === 0) {
    ElMessage.warning('暂无结算单数据')
    return
  }
  await handleExport(1)
}

// 下载结算明细
const downloadDetail = async () => {
  // 检查是否有选中的结算单
  if (statementTableData.value.length === 0) {
    ElMessage.warning('暂无结算单数据')
    return
  }
  await handleExport(2)
}

// 导出结算单或明细
const handleExport = async (exportType: number) => {
  try {
    // exportType	导出类型，1 为结算单，2 为结算明细
     const id = route.query.id;
    const params = {
      id,
      exportType: exportType
    }
    const response = await exportSettlement(params)
    if (response && response.data) {
      // 处理文件下载
      const blob = new Blob([response.data], { type: 'application/octet-stream' })
      const url = window.URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = exportType === 1 ? `结算单_${id}.xlsx` : `结算明细_${id}.xlsx`
      link.style.display = 'none'
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      window.URL.revokeObjectURL(url)
      ElMessage.success('导出成功')
    }
  } catch (error) {
    ElMessage.error('导出失败')
  }
}

const goBack = () => {
  router.back()
}

// 监听标签切换
const handleTabChange = (tabName: string) => {
  if (tabName === 'statement') {
    getStatementList()
  } else {
    getDetailList()
  }
}

// 初始化
onMounted(() => {
  getStatementList()
})
</script>


<style>
body {
  margin: 0;
}
</style>

<style scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
}
.back-btn {
  color: #409eff;
  font-size: 14px;
  cursor: pointer;
}
.download-btn-wrapper {
  margin: 15px;
  text-align: right;
}

.company-info {
  margin-bottom: 5px;
  padding: 0 20px 0;
  border-radius: 4px;
  font-size: 12px;
  color: #666;
}

.company-name {
  font-size: 14px;
  font-weight: bold;
  text-align: center;
}

.company-details {
  display: flex;
}
.company-details>div {
  padding-right: 10px;
}

.company-name-tip {
  padding: 5px 20px;
  font-size: 14px;
}

.filed-desc {
  color: #666;
  font-size: 12px;
  padding: 10px 20px;
  border-top: 1px solid #eee;
}
.filed-title {
  color: #333;
  font-size: 14px;
}

:deep(.el-tabs__content) {
      padding: 0!important;

  }

</style>