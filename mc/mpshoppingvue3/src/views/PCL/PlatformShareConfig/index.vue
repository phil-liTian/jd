<template>
  <el-card >
    <el-header style="border-bottom:1px solid #ddd;margin-bottom:20px;">
      <strong style="font-size:20px;">平台分账商场配置</strong>
    </el-header>

    <!-- 查询表单 -->
    <el-form :model="searchForm" label-width="100px">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="商场名称：">
            <el-input v-model="searchForm.MallName" placeholder="请输入商场名称" clearable @keyup.enter="handleSearch" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商场ID：">
            <el-input v-model="searchForm.MallID" placeholder="请输入商场ID" clearable @keyup.enter="handleSearch" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户名称：">
            <el-input v-model="searchForm.ShopName" placeholder="请输入商户名称" clearable @keyup.enter="handleSearch" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品渠道：">
            <el-select v-model="searchForm.ProductChannelID" placeholder="请选择" clearable>
              <el-option label="全部" value="" />
              <el-option v-for="channel in channelList" :key="channel.ID" :label="channel.Name" :value="channel.ID" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-row>
          <el-col>
            <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
            <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
            <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
          </el-col>
        </el-row>
      </el-form-item>


      <!-- 商场列表表格 -->
      <el-form-item label-width="0">
        <el-table :data="tableData.data" border v-loading="tableData.isLoad"
          :header-cell-style="{ 'background-color': '#f5f7fa' }" style="width: 100%">
          <el-table-column prop="MallID" label="商场ID" width="100" align="center" />
          <el-table-column prop="MallName" label="商场名称" width="200" show-overflow-tooltip />
          <el-table-column prop="ShopNameList" label="分账商名称" width="520" align="center">
            <template #default="{ row }">
              {{ row.ShopNameList && row.ShopNameList.length > 0 ? row.ShopNameList.join(', ') : '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="ProductChannelName" label="商品渠道" width="150" align="center" />
          <el-table-column prop="BrokerageScale" label="平台分账比例" width="150" align="center">
            <template #default="{ row }">
              {{ row.BrokerageScale }}%
            </template>
          </el-table-column>

          <el-table-column label="操作" width="200" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button icon="Edit" type="primary" plain size="small" @click="handleEdit(row)">编辑</el-button>
                <!-- <el-button icon="Delete" type="danger" plain size="small" @click="handleDelete(row)">删除</el-button> -->
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>

      <!-- 分页 -->
      <el-row style="text-align:right;margin-top:20px;margin-bottom:50px;">
        <el-pagination background layout="total,prev, pager, next" :page-size="searchForm.PageSize"
          :current-page="searchForm.PageIndex" :total="tableData.total" @current-change="handlePageChange" />
      </el-row>
    </el-form>
  </el-card>

  <!-- 新增/编辑弹窗 -->
  <el-dialog v-model="configDialogVisible" :title="isEdit ? '编辑配置' : '新增配置'" width="500px">
    <el-form :model="configForm" label-width="120px">
      <el-form-item label="选择商品渠道：">
        <el-select v-model="configForm.ChannelID" placeholder="请选择渠道">
          <el-option label="请选择" :value="0" />
          <el-option v-for="channel in channelList" :key="channel.ID" :label="channel.Name" :value="channel.ID" />
        </el-select>
      </el-form-item>
      <el-form-item label="选择商场：">
        <el-select v-model="configForm.MallID" placeholder="请选择商场" filterable clearable @change="handleMallChange">
          <el-option label="请选择" :value="0" />
          <el-option v-for="mall in mallList" :key="mall.MallID" :label="`[${mall.MallID}]${mall.MallName}`"
            :value="mall.MallID" />
        </el-select>
      </el-form-item>
      <!-- 选择收款方 + 收款商户：当渠道 sourceType == 6 (JDVOP) 时隐藏，对应原JS的 displayShopInfo() -->
      <template v-if="showShopInfo">
        <el-form-item label="选择收款方：">
          <el-radio-group v-model="configForm.AccountType">
            <el-radio :value="2">单商户收款</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="收款商户：">
          <div v-if="configForm.MallID > 0">
            <a href="javascript:void(0);" style="color: #409EFF; text-decoration: underline; cursor: pointer;"
              @click="openShopSelect">
              已选择{{ selectedShopCount }}家商户，点击修改
            </a>
          </div>
          <div v-else style="color: #999;">
            请先选择商场
          </div>
        </el-form-item>
      </template>
      <!-- 分账比例标签：sourceType==6(VOP)时显示"商场"，否则显示"平台"，对应原JS的 mainNameUpdate() -->
      <el-form-item :label="brokerageScaleLabel + '分账比例：'">
        <el-input-number v-model="configForm.BrokerageScale" :min="0" :max="30" :precision="0"
          controls-position="right" />
        <span style="margin-left: 10px;">%</span>
      </el-form-item>
      <!-- 预算控制：原始JS逻辑 budgetControlDiv() 中 || $("#fuluChannel").val() 永远为true，导致永远显示 -->
      <el-form-item label="预算控制：">
        <el-switch v-model="configForm.OpenBudgetControl" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="configDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSave">确定</el-button>
    </template>
  </el-dialog>

  <!-- 商户选择组件 -->
  <ShopSelect ref="shopSelectRef" @selectShop="handleShopSelect" :mallId="configForm.MallID" :mallName="currentMallName"
    :selectedShops="selectedShopListData" :multiple="false" />
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Refresh, Plus } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { getConfigList, saveConfig, getMallList, getChannelList, getShopList } from './api'
import type { PlatformShareConfig, PlatformShareConfigSearch } from './etypes'

// 权限
const permission = ['PCL_OperateTool']

// 导入ShopSelect组件
import ShopSelect from '@/components/ShopSelect/index.vue'

// 搜索表单
const searchForm = reactive<PlatformShareConfigSearch>({
  PageIndex: 1,
  PageSize: 10,
  MallName: '',
  MallID: '',
  ShopName: '',
  ProductChannelID: ''
})

// 渠道列表
const channelList = ref<any[]>([])
// 商场列表
const mallList = ref<any[]>([])

// 表格数据
const tableData = ref({
  total: 0,
  data: [] as PlatformShareConfig[],
  isLoad: false
})

// 配置弹窗
const configDialogVisible = ref(false)
const isEdit = ref(false)
const configForm = reactive({
  ID: 0,           // 对应 .cshtml 中的 ConfigID
  ChannelID: 0,    // 对应 .cshtml 中的 ChannelID
  MallID: 0,       // 对应 .cshtml 中的 MallID
  AccountType: 2,  // 对应 .cshtml 中的 accountType
  MchId: [] as number[], // 对应 .cshtml 中的 mchId（数组形式）
  BrokerageScale: 0, // 对应 .cshtml 中的 BrokerageScale
  OpenBudgetControl: false // 对应 .cshtml 中的 OpenBudgetControl
})

// JDVOP sourceType 值（对应 ProductSource3TP.JDVOP = 6）
const SOURCE_TYPE_VOP = 6

// 获取当前弹框中选中渠道的 SourceType
const currentChannelSourceType = computed(() => {
  const channel = channelList.value.find(c => c.ID === configForm.ChannelID)
  return channel ? channel.SourceType : 0
})

/**
 * 是否显示"选择收款方"和"收款商户"
 * 对应原JS: displayShopInfo()
 * sourceType == 6 (JDVOP) 时隐藏，其他渠道显示
 */
const showShopInfo = computed(() => {
  return currentChannelSourceType.value !== SOURCE_TYPE_VOP
})

/**
 * 分账比例标签主体名称
 * 对应原JS: mainNameUpdate()
 * sourceType == 6 (VOP) 时显示"商场"，否则显示"平台"
 */
const brokerageScaleLabel = computed(() => {
  return currentChannelSourceType.value === SOURCE_TYPE_VOP ? '商场' : '平台'
})

// 监听渠道变更：对应原JS中 #ChannelID change 事件触发 displayShopInfo()
// 当切换到 JDVOP 渠道（不支持选商户）时，重置已选商户和预算控制
watch(() => configForm.ChannelID, () => {
  if (!showShopInfo.value) {
    // 切换到不支持选择商户的渠道时，清空商户相关数据
    configForm.MchId = []
    selectedShopCount.value = 0
    selectedShopListData.value = []
    // 对应原JS budgetControlDiv() 中 hide 分支会 doChecked("OpenBudgetControl", false)
    // 但原JS实际上 fuluChannel 值永远为true，budgetControlDiv 永远 show，所以此处不重置
    // 如按正确意图：JDVOP 不在条件中也会重置，但原代码 bug 导致永远不重置
    // 严格遵循原始代码行为：永远不重置 OpenBudgetControl
  }
})

// 商户选择组件
const shopSelectRef = ref()
const selectedShopCount = ref(0) // 已选择的商户数量
// 当前选择的商场名称
const currentMallName = ref('')
// 传递给 ShopSelect 组件的已选中商户数据
const selectedShopListData = ref<any[]>([])

// 格式化时间
const formatTime = (time: string, format: string = 'YYYY-MM-DD HH:mm:ss') => {
  if (!time) return ''
  return dayjs(time).format(format)
}

// 获取配置列表
const getConfigListData = async () => {
  tableData.value.isLoad = true
  try {
    const res: any = await getConfigList(searchForm)
    if (res.Code === 1 && res.Data?.ConfigList?.length) {
      tableData.value.data = res.Data.ConfigList || []
      tableData.value.total = res.Data.Count || 0
    }
  } catch (error) {
    console.error('获取配置列表失败:', error)
    ElMessage.error('获取配置列表失败')
  } finally {
    tableData.value.isLoad = false
  }
}

// 查询
const handleSearch = () => {
  searchForm.PageIndex = 1
  tableData.value = {
    total: 0,
    data: [] as PlatformShareConfig[],
    isLoad: false
  }
  getConfigListData()
}

// 刷新
const handleRefresh = () => {
  getConfigListData()
}

// 新增
const handleAdd = () => {
  isEdit.value = false
  configForm.ID = 0
  configForm.ChannelID = 0
  configForm.MallID = 0
  configForm.AccountType = 2
  configForm.MchId = []
  configForm.BrokerageScale = 0
  configForm.OpenBudgetControl = false
  selectedShopCount.value = 0
  currentMallName.value = ''
  selectedShopListData.value = []
  configDialogVisible.value = true
}

// 编辑
const handleEdit = (row: PlatformShareConfig) => {
  isEdit.value = true
  configForm.ID = row.ID
  configForm.ChannelID = row.ProductChannelID
  configForm.MallID = row.MallID
  configForm.AccountType = row.AccountType || 2
  configForm.MchId = row.ShopIDList || []
  configForm.BrokerageScale = row.BrokerageScale
  configForm.OpenBudgetControl = row.OpenBudgetControl || false
  selectedShopCount.value = configForm.MchId.length
  currentMallName.value = row.MallName

  // 设置已选中的商户数据，供 ShopSelect 组件使用
  selectedShopListData.value = [{
    mallId: row.MallID,
    shopId: row.ShopIDList || []
  }]

  configDialogVisible.value = true
}

// 商场变化
const handleMallChange = (mallId: number) => {
  if (mallId) {
    // 保存当前选择的商场名称
    const selectedMall = mallList.value.find(mall => mall.MallID === mallId)
    currentMallName.value = selectedMall ? selectedMall.MallName : ''

    // 重置已选择的商户
    configForm.MchId = []
    selectedShopCount.value = 0
    selectedShopListData.value = [] // 清空已选中的商户数据
  } else {
    currentMallName.value = ''
    configForm.MchId = []
    selectedShopCount.value = 0
    selectedShopListData.value = [] // 清空已选中的商户数据
  }
}

// 打开商户选择组件
const openShopSelect = () => {
  if (!configForm.MallID) {
    ElMessage.warning('请先选择商场')
    return
  }

  if (shopSelectRef.value) {
    // ShopSelect组件会优先使用传入的商场信息（通过props的mallId和mallName）
    shopSelectRef.value.handleOpen(false)
  }
}

// 处理商户选择结果
const handleShopSelect = (selectedShops: any[]) => {
  // ShopSelect组件返回的是完整的商户对象数组
  // 我们需要提取商户ID列表
  configForm.MchId = selectedShops.map(shop => shop.id)
  selectedShopCount.value = configForm.MchId.length
}

// 保存
const handleSave = async () => {
  if (!configForm.ChannelID) {
    ElMessage.warning('请选择商品渠道')
    return
  }
  if (!configForm.MallID) {
    ElMessage.warning('请选择商场')
    return
  }
  if (configForm.MchId.length === 0 && showShopInfo.value) {
    ElMessage.warning('请选择收款商户')
    return
  }
  if (configForm.BrokerageScale < 0 || configForm.BrokerageScale > 30) {
    ElMessage.warning('平台分账比例请输入0到30的整数')
    return
  }
  const saveData = {
    ID: configForm.ID,             // 对应 .cshtml 中的 ConfigID
    ProductChannelID: configForm.ChannelID,     // 对应 .cshtml 中的 ChannelID
    MallID: configForm.MallID,
    MallName: currentMallName.value,
    ShopIDList: configForm.MchId,       // 对应 .cshtml 中的 MallID
    AccountType: configForm.AccountType, // 对应 .cshtml 中的 accountType (小写)
    MchID: configForm.MchId.join(','),   // 对应 .cshtml 中的 mchId (小写，逗号分隔)
    BrokerageScale: configForm.BrokerageScale, // 对应 .cshtml 中的 BrokerageScale
    OpenBudgetControl: configForm.OpenBudgetControl // 对应 .cshtml 中的 OpenBudgetControl
  }
  try {
    const res: any = await saveConfig(saveData)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      configDialogVisible.value = false
      getConfigListData()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    console.error('保存失败:', error)
    ElMessage.error('保存失败')
  }
}

// 删除
const handleDelete = (row: PlatformShareConfig) => {
  ElMessageBox.confirm('确定要删除此配置吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      try {
        const res = await deleteConfig({ ConfigID: row.ConfigID })
        if (res.Code === 1) {
          ElMessage.success('删除成功')
          getConfigListData()
        } else {
          ElMessage.error(res.Message || '删除失败')
        }
      } catch (error) {
        console.error('删除失败:', error)
        ElMessage.error('删除失败')
      }
    })
    .catch(() => { })
}

// 翻页
const handlePageChange = (index: number) => {
  searchForm.PageIndex = index
  getConfigListData()
}
// 加载初始化数据
const loadInitialData = async () => {
  try {
    // 1. 加载商场列表
    const mallRes: any = await getMallList()
    if (mallRes.Code === 1 && mallRes.Data) {
      mallList.value = mallRes.Data.map((mall: any) => ({
        MallID: mall.MallID,
        MallName: mall.MallName
      }))
    }

    // 2. 加载渠道列表 - 根据 .cshtml 文件中的逻辑，传递特定的来源类型
    const channelRes: any = await getChannelList({
      SourceTypes: [6, 7, 8, 10] // JDVOP=1, 京东国际=2, 京东全球=3, 福禄=4
    })

    if (channelRes.Code === 1 && channelRes.Data && channelRes.Data.ProductChannels) {
      channelList.value = channelRes.Data.ProductChannels.map((channel: any) => ({
        ID: channel.ID,
        Name: channel.Name,
        SourceType: channel.SourceType
      }))
    }
  } catch (error) {
    console.error('加载初始化数据失败:', error)
    ElMessage.error('加载数据失败')
  }
}
// 初始化
onMounted(() => {

  loadInitialData()
  getConfigListData()
})
</script>

<style scoped lang="scss"></style>