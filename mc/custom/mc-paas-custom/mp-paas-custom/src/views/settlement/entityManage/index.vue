<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">结算主体管理</div>
      
      <!-- 搜索栏 -->
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="结算主体：" prop="unitName">
                <el-input v-model="searchForm.unitName" clearable placeholder="请输入结算主体" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="关联组织/项目：" prop="orgName">
                <el-input v-model="searchForm.orgName" clearable placeholder="请输入关联组织/项目" />
              </el-form-item>
            </el-col> -->
            <!-- <el-col :span="8">
              <el-form-item label="创建时间：" prop="createTime">
                <el-date-picker
                  v-model="searchForm.createTime"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                />
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询
            </el-button>
            <el-button size="default" plain @click="resetSearch">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <!-- 操作按钮 -->
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="handleAdd">
          新增结算主体
        </el-button>
        <el-button plain type="primary" @click="goToChangeRecord">
          结算主体变更记录
        </el-button>
      </div>

      <!-- 表格 -->
      <div class="mg-result-box">
        <el-table :data="tableData" stripe style="width: 100%">
          <el-table-column prop="id" label="ID" width="80" />
          <el-table-column prop="unitName" label="结算主体" min-width="150" />
          <el-table-column prop="orgNodes.name" label="关联组织/项目" min-width="150" />
          <el-table-column prop="createTime" label="创建时间" width="180" />
          <el-table-column prop="updater" label="最后更新人" width="120" />
          <el-table-column prop="updateTime" label="最后更新时间" width="180" />
          <el-table-column label="操作" width="150" fixed="right">
            <template #default="scope">
              <el-button link type="primary" size="small" @click="handleEdit(scope.row)">编辑</el-button>
              <el-button link type="danger" size="small" @click="handleDelete(scope.row)">删除</el-button>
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

    <!-- 新增/编辑结算主体弹窗 -->
    <el-dialog
      v-model="showAddDialog"
      :title="dialogTitle"
      width="700px"
      :close-on-click-modal="false"
    >
      <el-form ref="addFormRef" :model="addForm" :rules="addRules" label-width="140px">
        <el-divider>基本信息</el-divider>
        <el-form-item label="关联组织/项目" prop="organization" class="wd-400">
          <el-input
            v-model="addForm.organization"
            placeholder="请选择关联组织/项目"
            @click="openProjectSetting"
            readonly
          />
        </el-form-item>
        <el-form-item label="结算主体名称" prop="entityName" class="wd-400">
          <el-input
            v-model="addForm.entityName"
            placeholder="请输入结算主体名称"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
  
        <el-divider>公司信息</el-divider>
        <el-form-item label="公司名称" prop="companyName" class="wd-400">
          <el-input
            v-model="addForm.companyName"
            placeholder="请输入公司名称"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="taxNumber" class="wd-400">
          <el-input
            v-model="addForm.taxNumber"
            placeholder="请输入纳税人识别号"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="税务登记地址" prop="taxAddress" class="wd-400">
          <el-input
            v-model="addForm.taxAddress"
            placeholder="请输入税务登记地址"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="电话号码" prop="phone" class="wd-400">
          <el-input
            v-model="addForm.phone"
            placeholder="请输入电话号码"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="开户银行" prop="bank" class="wd-400">
          <el-input
            v-model="addForm.bank"
            placeholder="请输入开户银行"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="银行账号" prop="bankAccount" class="wd-400">
          <el-input
            v-model="addForm.bankAccount"
            placeholder="请输入银行账号"
            maxlength="30"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="业务对接人维护" prop="contactPerson" style="width: 100%;">
          <div class="person-selector">
            <el-button type="primary" @click="showPersonDialog = true">选择人员</el-button>
            <span v-if="selectedPersonNames" class="selected-persons">{{ selectedPersonNames }}</span>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showAddDialog = false">取消</el-button>
          <el-button type="primary" @click="submitAddForm">保存</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 人员选择弹窗 -->
    <el-dialog
      v-model="showPersonDialog"
      title="选择人员"
      width="700px"
      :close-on-click-modal="false"
    >
      <el-transfer
        v-model="selectedPersonIds"
        :props="transferProps"
        :data="transferData"
        :titles="['人员列表', '已选人员']"
        :button-texts="['', '']"
        filterable
        :filter-method="filterMethod"
        filter-placeholder="请输入账户名或手机号"
        :disabled="selectedPersonIds.length >= 5"
      />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showPersonDialog = false">取消</el-button>
          <el-button type="primary" @click="confirmPersonSelection">确定</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 组织架构弹窗 -->
    <el-dialog
      v-model="showProjectDialog"
      title="选择组织架构"
      width="1000px"
      top="50px"
      :close-on-click-modal="false"
      @open="onProjectDialogOpen"
    >
      <ProjectSetting
        :org-id-list="[]"
        :mall-id-list="[]"
        :user-type="8"
        @saveOrgSelect="saveOrgSelect"
        ref="projectSettingRef"
      />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click.stop="closeProjectDialog">取消</el-button>
          <el-button type="primary" @click.stop="confirmProjectDialog">确定</el-button>
        </span>
      </template>
    </el-dialog>
    
</div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch, nextTick } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getSettlementUnitList, deleteSettlementUnit, addSettlementUnit, updateSettlementUnit, getBusinessContacts } from '@/api/settlement'
import { useRouter } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import ProjectSetting from './projectSetting.vue'

const router = useRouter()

// 搜索表单
const searchFormRef = ref()
const searchForm = reactive({
  unitName: '',
  // orgName: '',
  // createTime: []
})

// 弹窗状态
const showAddDialog = ref(false)
const addFormRef = ref<FormInstance>()
const isEditMode = ref(false)
const currentEditId = ref<number | null>(null)
const projectSettingRef = ref<any>()
const showProjectDialog = ref(false)

// 人员选择相关
const showPersonDialog = ref(false)
const selectedPersonIds = ref<number[]>([])

// Transfer组件配置
const transferProps = {
  key: 'id',
  label: 'name'
}

// Transfer组件数据 - 从接口获取
const transferData = ref<{id: number, name: string, phone?: string}[]>([])

// Transfer筛选方法
const filterMethod = (query: string, item: any) => {
  return item.name.toLowerCase().includes(query.toLowerCase()) ||
         item.phone.includes(query)
}

// 计算属性 - 根据选中的ID获取人员名称
const selectedPersonNames = computed(() => {
  const names = selectedPersonIds.value.map(id => {
    const person = transferData.value.find(item => item.id === id)
    return person ? person.name : ''
  })
  return names.join('、')
})

// 新增表单
const addForm = reactive({
  organization: '',
  entityName: '',
  companyName: '',
  taxNumber: '',
  taxAddress: '',
  phone: '',
  bank: '',
  bankAccount: '',
  contactPerson: '',
  orgIds: [] as number[],
  mallIds: [] as number[],
  orgNodes: {} as any
})

// 表单验证规则
const addRules = reactive<FormRules>({
  organization: [{ required: true, message: '请输入关联组织/项目', trigger: 'blur' }],
  entityName: [
    { required: true, message: '请输入结算主体名称', trigger: 'blur' },
    { max: 30, message: '结算主体名称不能超过30个字', trigger: 'blur' }
  ],
  companyName: [
    { required: true, message: '请输入公司名称', trigger: 'blur' },
    { max: 30, message: '公司名称不能超过30个字', trigger: 'blur' }
  ],
  taxNumber: [
    { required: true, message: '请输入纳税人识别号', trigger: 'blur' },
    { max: 30, message: '纳税人识别号不能超过30个字', trigger: 'blur' }
  ],
  taxAddress: [
    { required: true, message: '请输入税务登记地址', trigger: 'blur' },
    { max: 30, message: '税务登记地址不能超过30个字', trigger: 'blur' }
  ],
  phone: [
    { required: true, message: '请输入电话号码', trigger: 'blur' },
    { max: 30, message: '电话号码不能超过30个字', trigger: 'blur' }
  ],
  bank: [
    { required: true, message: '请输入开户银行', trigger: 'blur' },
    { max: 30, message: '开户银行不能超过30个字', trigger: 'blur' }
  ],
  bankAccount: [
    { required: true, message: '请输入银行账号', trigger: 'blur' },
    { max: 30, message: '银行账号不能超过30个字', trigger: 'blur' }
  ],
  contactPerson: [{ required: true, message: '请选择业务对接人', trigger: 'change' }]
})

// 计算属性 - 弹窗标题
const dialogTitle = computed(() => {
  return isEditMode.value ? '编辑结算主体' : '新增结算主体'
})

// 表格数据
const tableData = ref<any[]>([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 获取列表数据
const getList = async () => {
  try {
    const params = {
      groupId: 0,
      unitName: searchForm.unitName,
      pageIndex: currentPage.value,
      pageSize: pageSize.value,
    }
    const res = await getSettlementUnitList(params)
    if (res.m === 1 && res.d.bizCode == 1) {
      tableData.value = res.d.data?.data || []
      total.value = res.d.data?.totalCount || 0
    } else {
      ElMessage.error(res.d.msg || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  }
}

// 查询
const handleSearch = () => {
  currentPage.value = 1
  getList()
}

// 重置搜索
const resetSearch = () => {
  searchFormRef.value?.resetFields()
  currentPage.value = 1
  getList()
}

// 分页
const handleSizeChange = (val: number) => {
  pageSize.value = val
  getList()
}

const handleCurrentChange = (val: number) => {
  currentPage.value = val
  getList()
}

// 新增
const handleAdd = () => {
  resetAddForm()
  showAddDialog.value = true;
  loadBusinessContacts()
}

// 编辑
const handleEdit = (row: any) => {
  isEditMode.value = true
  currentEditId.value = row.id;
  loadBusinessContacts()
  
  // 填充表单数据
  addForm.entityName = row.unitName
  addForm.organization = row.orgNodes?.name || ''
  addForm.companyName = row.companyName || ''
  addForm.taxNumber = row.taxpayerId || ''
  addForm.taxAddress = row.taxAddress || ''
  addForm.phone = row.phoneNumber || ''
  addForm.bank = row.bankName || ''
  addForm.bankAccount = row.bankAccount || ''
  
  // 业务对接人
  if (row.businessContacts && row.businessContacts.length > 0) {
    selectedPersonIds.value = row.businessContacts.map((contact: any) => contact.id)
    addForm.contactPerson = row.businessContacts.map((contact: any) => contact.name).join('、')
  } else {
    selectedPersonIds.value = []
    addForm.contactPerson = ''
  }
  
  showAddDialog.value = true
}

// 删除
const handleDelete = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要删除该结算主体吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res = await deleteSettlementUnit({ id: row.id })
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res.d.msg || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  }
}

// 跳转到变更记录
const goToChangeRecord = () => {
    router.push({
    path: "/a/paas-custom/settlement/entityChangeRecord",
    query: {
      // unitId
    }
  })
}

// 提交表单
const submitAddForm = async () => {
  if (!addFormRef.value) return
  await addFormRef.value.validate(async (valid, fields) => {
    if (valid) {
      try {
        // 构建请求数据
        const requestData = {
          groupId: 0, // 固定写死0
          projectId: 0,
          unitType: 2, // 清算主体类型1，项目默认2，结算单位 3
          unitName: addForm.entityName,
          companyName: addForm.companyName,
          taxpayerId: addForm.taxNumber,
          taxAddress: addForm.taxAddress,
          phoneNumber: addForm.phone,
          bankName: addForm.bank,
          bankAccount: addForm.bankAccount,
          businessContacts: selectedPersonIds.value.length > 0
            ? selectedPersonIds.value.map(id => {
                const person = transferData.value.find(item => item.id === id)
                return {
                  id: person ? person.id : id,
                  name: person ? person.name : ''
                }
              })
            : [],
          orgNodes: addForm.orgNodes || {
            id: 0,
            code: 0,
            parentId: 0,
            name: addForm.organization || '',
            leaf: true,
            orgType: 0,
            children: []
          },
          shopIds: [],
          zipPwd: '',
          settlementDay: 0,
          bonusCommission: 0,
        }

        let res: any
        if (isEditMode.value) {
          // 编辑模式
          const editData = {
            ...requestData,
            id: currentEditId.value
          }
          res = await updateSettlementUnit(editData)
        } else {
          // 新增模式
          res = await addSettlementUnit(requestData)
        }

        if (res.m === 1 && res.d.bizCode == 1) {
          ElMessage.success(isEditMode.value ? '编辑成功' : '新增成功')
          showAddDialog.value = false
          resetAddForm()
          getList()
        } else {
          ElMessage.error(res.d.msg || (isEditMode.value ? '编辑失败' : '新增失败'))
        }
      } catch (error) {
        ElMessage.error(isEditMode.value ? '编辑失败，请重试' : '新增失败，请重试')
      }
    } else {
      console.log('表单验证失败:', fields)
    }
  })
}



// 人员选择相关函数
const loadBusinessContacts = async () => {
  try {
    const params = {
        groupId: 0
    }
    const res = await getBusinessContacts(params)
    if (res.d.bizCode === 1) {
      // 接口返回的数据格式应该为 {id, name} 数组
      // 确保数据格式正确，只包含id和name字段
      const contacts = res.d.data || []
      transferData.value = contacts.map((contact: any) => ({
        id: contact.id || 0,
        name: contact.name || ''
      }))
    } else {
      ElMessage.error(res.e || '获取业务对接人列表失败')
      transferData.value = []
    }
  } catch (error) {
    ElMessage.error('获取业务对接人列表失败')
    transferData.value = []
  }
}

// 组织架构相关代码-start
// 防止重复处理的标志
let isProcessingOrgSelect = false
const saveOrgSelect = (result: any) => {
  // 防止重复处理
  if (isProcessingOrgSelect) {
    return
  }
  isProcessingOrgSelect = true
  console.log('拿到组织架构弹窗数据', result)
  // 更新关联组织/项目显示名称
  addForm.organization = result.orgName || ''
  // 保存选择的组织ID和项目ID，后续提交表单时使用
  addForm.orgIds = result.orgIds || []
  addForm.mallIds = result.mallIds || []
  // 保存组织节点层级结构
  addForm.orgNodes = result.orgNodes || {}
  // 重置标志
  setTimeout(() => {
    isProcessingOrgSelect = false
  }, 100)
}
const openProjectSetting = () => {
  // 打开projectSetting弹窗
  showProjectDialog.value = true
}
const onProjectDialogOpen = () => {
  // 弹窗打开时的回调
}

// 关闭组织架构弹窗
const closeProjectDialog = () => {
  showProjectDialog.value = false
}
// 确定组织架构弹窗
const confirmProjectDialog = () => {
  // 先关闭弹窗
  showProjectDialog.value = false
  // 延迟调用ProjectSetting组件的确认方法
  setTimeout(() => {
    projectSettingRef.value?.submitHandle()
  }, 50)
}
// 组织架构相关代码-end

const confirmPersonSelection = () => {
  if (selectedPersonIds.value.length > 5) {
    ElMessage.warning('最多只能选择5人')
    return
  }
  addForm.contactPerson = selectedPersonNames.value
  showPersonDialog.value = false
}


// 重置新增表单
const resetAddForm = () => {
  isEditMode.value = false
  currentEditId.value = null
  addForm.organization = ''
  addForm.entityName = ''
  addForm.companyName = ''
  addForm.taxNumber = ''
  addForm.taxAddress = ''
  addForm.phone = ''
  addForm.bank = ''
  addForm.bankAccount = ''
  addForm.contactPerson = ''
  addForm.orgIds = []
  addForm.mallIds = []
  addForm.orgNodes = {}
  selectedPersonIds.value = []
}

// 初始化
onMounted(() => {
  getList()
})
</script>

<style>
body{
    margin: 0;
}
</style>
<style scoped>
.wd-400 {
  width: 400px;
}

.contact-tips {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
}

.person-selector {
  display: flex;
  align-items: center;
  gap: 10px;
}

.selected-persons {
  color: #409eff;
  font-size: 14px;
}
</style>