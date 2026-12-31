<template>
  <el-card>
    <h3>商户列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商户名称：">
            <el-input v-model="formData.ShopName" placeholder="请输入商户名称" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态：">
            <el-select v-model="formData.Status" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="启用" :value="1" />
              <el-option label="禁用" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户消费积分：">
            <el-select v-model="formData.IsConsume" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="是" :value="1" />
              <el-option label="否" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商场审核退款：">
            <el-select v-model="formData.CanApproveReturn" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="是" :value="1" />
              <el-option label="否" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户楼层：">
            <el-select v-model="formData.Floor" placeholder="请选择" clearable filterable style="width: 100%">
              <el-option v-for="floor in floorOptions" :key="floor" :label="floor" :value="floor" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="handleAddShop" v-if="hasShopSettleInPermission">商户入驻</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出商户列表</el-button>
        <el-button v-if="hasShopSettleInPermission" type="primary" icon="Setting"
          @click="handleOpenConfig">配置</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-divider></el-divider>
    </el-form>
    <el-form-item>
      <!-- 数据表格 -->
      <el-table :data="tableData.data" border stripe v-loading="loading" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" align="center" :selectable="isRowSelectable" />
        <el-table-column label="商户名称" min-width="150" align="center" show-overflow-tooltip>
          <template #default="{ row }">
            <span v-if="isVirtualShop(row.ShopID)">{{ row.ShopName }}</span>
            <el-button type="primary" link v-else @click="handleGoToOrder(row.ShopID)" style="cursor: pointer">{{
              row.ShopName }}</el-button>
          </template>
        </el-table-column>
        <el-table-column label="商户合同编号" min-width="150" align="center">
          <template #default="{ row }">
            <el-input v-if="!isVirtualShop(row.ShopID)" v-model="row.ContractNo" placeholder="商户合同编号"
              :disabled="isVirtualShop(row.ShopID)" @blur="handleContractNoChange(row)" />
          </template>
        </el-table-column>
        <el-table-column label="小程序跳转链接地址" min-width="200" align="center">
          <template #default="{ row }">
            <el-button link v-if="!isVirtualShop(row.ShopID)" type="primary" @click="copyLink(row)">
              复制链接
            </el-button>
          </template>
        </el-table-column>
        <el-table-column label="排序" width="200" align="center">
          <template #default="{ row }">
            <el-input-number v-if="!isVirtualShop(row.ShopID)" v-model="row.ShowOnShopListSortNum" :min="0"
              :disabled="isVirtualShop(row.ShopID)" @change="handleSortNumChange(row)" />
          </template>
        </el-table-column>
        <el-table-column label="状态" width="100" align="center">
          <template #default="{ row }">
            <el-dropdown v-if="!isVirtualShop(row.ShopID)" @command="(cmd) => handleStatusChange(row, cmd)">
              <el-button :type="row.IsShowOnShopList ? 'success' : 'danger'" size="small">
                {{ row.IsShowOnShopList ? '启用' : '禁用' }}
                <el-icon class="el-icon--right">
                  <ArrowDown />
                </el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="'true'">启用</el-dropdown-item>
                  <el-dropdown-item :command="'false'">禁用</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
        </el-table-column>
        <el-table-column label="用户消费积分" width="120" align="center">
          <template #default="{ row }">
            <el-dropdown v-if="!isVirtualShop(row.ShopID)" @command="(cmd) => handleIsConsumeChange(row, cmd)">
              <el-button :type="row.IsConsume ? 'success' : 'danger'" size="small">
                {{ row.IsConsume ? '启用' : '禁用' }}
                <el-icon class="el-icon--right">
                  <ArrowDown />
                </el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="'true'">启用</el-dropdown-item>
                  <el-dropdown-item :command="'false'">禁用</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
        </el-table-column>
        <el-table-column label="商场审核退款" width="150" align="center">
          <template #header>
            <el-tooltip content="开启后该商户商品退单支持商场层参与审核">
              <el-col>商场审核退款<el-icon>
                  <QuestionFilled />
                </el-icon></el-col>
            </el-tooltip>
          </template>
          <template #default="{ row }">
            <el-dropdown v-if="!isVirtualShop(row.ShopID)" @command="(cmd) => handleCanApproveReturnChange(row, cmd)">
              <el-button :type="row.CanApproveReturn ? 'success' : 'danger'" size="small">
                {{ row.CanApproveReturn ? '是' : '否' }}
                <el-icon class="el-icon--right">
                  <ArrowDown />
                </el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="'true'">是</el-dropdown-item>
                  <el-dropdown-item :command="'false'">否</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
        </el-table-column>
        <el-table-column label="商场自营商户" width="150" align="center">
          <template #header>
            <el-tooltip content="商场自营商户可售卖猫酷券，请谨慎开启">
              <el-col>商场自营商户<el-icon>
                  <QuestionFilled />
                </el-icon></el-col>
            </el-tooltip>
          </template>
          <template #default="{ row }">
            <template v-if="!isVirtualShop(row.ShopID) && checkPermission('MallShopConfig')">
              <el-dropdown @command="(cmd) => handleIsMallShopChange(row, cmd)">
                <el-button :type="row.IsMallShop ? 'success' : 'danger'" size="small">
                  {{ row.IsMallShop ? '是' : '否' }}
                  <el-icon class="el-icon--right">
                    <ArrowDown />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item :command="'true'">是</el-dropdown-item>
                    <el-dropdown-item :command="'false'">否</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </template>
            <template v-else>
              <el-tag :type="row.IsMallShop ? 'success' : 'danger'">
                {{ row.IsMallShop ? '是' : '否' }}
              </el-tag>
            </template>
          </template>
        </el-table-column>
        <el-table-column v-if="mallConfig.IsProductChangeOnSale" label="商品上架审核" width="150" align="center">
          <template #header>
            <el-tooltip content="开启后支持单店铺商品提交审核">
              <el-col>商品上架审核<el-icon>
                  <QuestionFilled />
                </el-icon></el-col>
            </el-tooltip>
          </template>
          <template #default="{ row }">
            <el-dropdown v-if="!isVirtualShop(row.ShopID)"
              @command="(cmd) => handleProductChangeOnSaleChange(row, cmd)">
              <el-button :type="row.IsProductChangeOnSale ? 'success' : 'danger'" size="small">
                {{ row.IsProductChangeOnSale ? '是' : '否' }}
                <el-icon class="el-icon--right">
                  <ArrowDown />
                </el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="'true'">是</el-dropdown-item>
                  <el-dropdown-item :command="'false'">否</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
        </el-table-column>
        <el-table-column v-if="mallConfig.SupportMallBrokerage" label="商场抽佣比例" width="120" align="center">
          <template #default="{ row }">
            <el-button v-if="!isVirtualShop(row.ShopID)" type="primary" plain size="small"
              @click="handleUpdateMallBrokerageScale(row)">
              {{ row.MallBrokerageScale }}%
            </el-button>
          </template>
        </el-table-column>
        <el-table-column v-if="mallConfig.CustServiceStatus === 3" label="商户企微客服" width="150" align="center">
          <template #default="{ row }">
            <el-col v-if="!isVirtualShop(row.ShopID) || row.ShopID >= 7777777" style="margin: 5px">
              <el-dropdown @command="(cmd) => handleKfStatusChange(row, cmd)">
                <el-button :type="row.OpenQwKf ? 'success' : 'danger'" size="small">
                  {{ row.OpenQwKf ? '启用' : '禁用' }}
                  <el-icon class="el-icon--right">
                    <ArrowDown />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item :command="'true'">启用</el-dropdown-item>
                    <el-dropdown-item :command="'false'">禁用</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
              <div style="margin: 5px">
                <el-button type="primary" link size="small" @click="handleSelectQwKf(row)">
                  {{ row.QwKfID ? '已配置坐席' : '配置客服坐席' }}
                </el-button>
              </div>
            </el-col>
          </template>
        </el-table-column>
        <el-table-column v-if="mallConfig.OpenWxMiniExpress && checkPermission('WxMiniExpress')" label="商户微信物流助手"
          width="150" align="center">
          <template #default="{ row }">
            <div style="margin: 8px 0;" v-if="!isVirtualShop(row.ShopID)">
              <el-dropdown @command="(cmd) => handleExpressStatusChange(row, cmd)">
                <el-button :type="row.OpenWxExpress ? 'success' : 'danger'" size="small">
                  {{ row.OpenWxExpress ? '启用' : '禁用' }}
                  <el-icon class="el-icon--right">
                    <ArrowDown />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item :command="'true'">启用</el-dropdown-item>
                    <el-dropdown-item :command="'false'">禁用</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
              <div style="margin-top: 5px">
                <el-button type="primary" plain size="small" @click="handleConfigExpress(row)"> 配置物流渠道 </el-button>
              </div>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </el-form-item>
    <el-form-item>
      <!-- 批量设置 -->
      <el-button type="primary" plain @click="handleBatchSettings">批量设置</el-button>
    </el-form-item>
    <el-form-item>
      <!-- 分页 -->
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
        @pagination="doPagination" />
    </el-form-item>
  </el-card>

  <!-- 商户板块配置弹窗 -->
  <ShopPlateConfig v-model:visible="shopPlateConfigVisible" :mall-id="mallId" :mall-config="mallConfig"
    @refresh="handleShopPlateConfigSaved" />

  <!-- 批量设置弹窗 -->
  <BatchSettingsDialog v-model:visible="batchSettingsVisible" :selected-ids="selectedShopIds"
    @refresh="handleRefresh" />

  <!-- 选择商户弹窗 -->
  <ShopSelect ref="shopSelectRef" @confirm="handleShopSettleIn" />

  <!-- 配置物流渠道弹窗 -->
  <ExpressConfigDialog v-model:visible="expressConfigVisible" :mall-id="mallId" :shop-id="currentShopId"
    :wx-express-type="currentWxExpressType" :delivery-id-list="currentDeliveryIdList" @refresh="handleRefresh" />

  <!-- 配置企微客服坐席弹窗 -->
  <QwKfIframe ref="qwKfIframeRef" :mall-id="mallId" @confirm="handleQwKfConfirm" />
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import * as API from '../api'
import type { ShopListSearchExtend, ShopListItem } from '../etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import ShopPlateConfig from './components/ShopPlateConfig.vue'
import BatchSettingsDialog from './components/BatchSettingsDialog.vue'
import ShopSelect from '@/components/SelBusinessShopSelect/index.vue'
import ExpressConfigDialog from './components/ExpressConfigDialog.vue'
import QwKfIframe from '@/components/qwkfiframe/index.vue'
import clipboard3 from 'vue-clipboard3'

defineOptions({
  name: 'ShopConfigShopList',
})

const mallId = computed(() => store.getters.mallId)
const mallConfig = computed(() => store.getters.mallConfig)
const floorOptions = ref<string[]>([])
const loading = ref(false)
const selectedShopIds = ref<number[]>([])

const shopPlateConfigVisible = ref(false)
const batchSettingsVisible = ref(false)
const expressConfigVisible = ref(false)
const shopSelectRef = ref()
const VIRTUAL_SHOP_ID = 7777777
const currentShopId = ref(0)
const currentWxExpressType = ref(1)
const currentDeliveryIdList = ref<string[]>([])
const hasShopSettleInPermission = ref(false)

const router = useRouter()
const { toClipboard } = clipboard3()
const formRef = ref()
const qwKfIframeRef = ref<InstanceType<typeof QwKfIframe> | null>(null)

const formData = reactive<ShopListSearchExtend>({
  ShopName: '',
  Status: 0,
  IsConsume: 0,
  CanApproveReturn: 0,
  Floor: '',
  MallID: mallId.value,
  PageIndex: 1,
  PageSize: 20,
})

const tableData = reactive<any>({
  data: [] as ShopListItem[],
  pageIndex: 1,
  pageSize: 20,
  totalCount: 0,
})

const getFloors = async () => {
  try {
    const res: any = await API.GetMallFloorsAPI(mallId.value)
    if (res.Code === 1) {
      floorOptions.value = res.Data || []
    }
  } catch (error) {
    console.error('获取楼层失败:', error)
  }
}

const isVirtualShop = (shopId?: number) => {
  return shopId ? shopId >= VIRTUAL_SHOP_ID : false
}

const getShopList = async () => {
  loading.value = true
  try {
    const res: any = await API.ShopConfigGetShopListPageAPI(formData)
    if (res.Code === 1) {
      tableData.data = res.Data?.ShopShowListModelList || []
      tableData.totalCount = res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取商户列表失败')
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取商户列表失败')
    tableData.data = []
    tableData.totalCount = 0
  } finally {
    loading.value = false
  }
}

const handleGoToOrder = (shopID: number) => {
  window.open(`${config.local}/a/shopping/Order/Index?shopID=${shopID}&mallID=${mallId.value}`, '_blank')
}

const handleSearch = () => {
  formData.PageIndex = 1
  tableData.pageIndex = 1
  getShopList()
}

const handleReset = () => {
  formData.ShopName = ''
  formData.Status = 0
  formData.IsConsume = 0
  formData.CanApproveReturn = 0
  formData.Floor = ''
  tableData.pageIndex = 1
  getShopList()
}

const handleRefresh = () => {
  getShopList()
}

const handleShopPlateConfigSaved = () => {
  window.location.reload()
}

const handleAddShop = async () => {
  if (shopSelectRef.value) {
    // 获取所有已入驻商户的 ShopID，在选择弹窗中排除已入驻商户
    let settledShopIds: number[] = []
    try {
      const res: any = await API.MallShopGetECShopsAPI(mallId.value)
      if (res.Code === 1 && Array.isArray(res.Data)) {
        settledShopIds = res.Data.map((item: any) => item.ShopID || item.ID).filter(Boolean)
      }
    } catch {
      // 获取失败时不阻断流程，仅用当前页数据兜底
      settledShopIds = (tableData.data as ShopListItem[]).map((item) => item.ShopID)
    }
    shopSelectRef.value.open(mallId.value, [], settledShopIds)
  }
}

const handleExport = async () => {
  const res: any = await API.ShopConfigExportShopListAPI(formData)
  handlerExportCommon(res)

}

const handleOpenConfig = () => {
  shopPlateConfigVisible.value = true
}

const handleEdit = (row: ShopListItem) => {
  ElMessage.info('编辑商户功能')
}

const handleShopConfig = (row: ShopListItem) => {
  ElMessage.info('配置商户功能')
}

const handleStatusChange = async (row: ShopListItem, status: string) => {
  const newStatus = status === 'true'
  if (row.IsShowOnShopList === newStatus) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdateShopShowAPI({
      SSLID: row.SSLID,
      MallID: mallId.value,
      ShopID: row.ShopID,
      Status: newStatus ? 1 : 0,
      IsConsume: row.IsConsume ,
      CanApproveReturn: row.CanApproveReturn,
      ContractNo: row.ContractNo,
      ShowOnShopListSortNum: row.ShowOnShopListSortNum,
      IsMallShop: row.IsMallShop === true,
    })
    if (res.Code === 1) {
      ElMessage.success('更新成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

const handleSelectionChange = (selection: ShopListItem[]) => {
  selectedShopIds.value = selection.map((item) => item.ShopID)
}

const isRowSelectable = (row: ShopListItem) => {
  return !isVirtualShop(row.ShopID)
}

const handleContractNoChange = async (row: ShopListItem) => {
  try {
    const res: any = await API.ShopConfigUpdateShopShowAPI({
      SSLID: row.SSLID,
      MallID: mallId.value,
      ShopID: row.ShopID,
      ContractNo: row.ContractNo,
      CanApproveReturn: row.CanApproveReturn ,
      IsConsume: row.IsConsume ,
      Status: row.IsShowOnShopList ? 1 : 0,
      ShowOnShopListSortNum: row.ShowOnShopListSortNum,
      IsMallShop: row.IsMallShop === true,
    })
    if (res.Code === 1) {
      ElMessage.success('更新成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

const handleSortNumChange = async (row: ShopListItem) => {
  try {
    const res: any = await API.ShopConfigUpdateShopShowAPI({
      SSLID: row.SSLID,
      MallID: mallId.value,
      ShopID: row.ShopID,
      ContractNo: row.ContractNo,
      CanApproveReturn: row.CanApproveReturn === 1 ? true : false,
      IsConsume: row.IsConsume === 1 ? true : false,
      Status: row.IsShowOnShopList ? 1 : 0,
      ShowOnShopListSortNum: row.ShowOnShopListSortNum,
      IsMallShop: row.IsMallShop === true,
    })
    if (res.Code === 1) {
      ElMessage.success('更新成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

const handleIsConsumeChange = async (row: ShopListItem, status: string) => {
  const newIsConsume = status === 'true'
  const currentIsConsume = row.IsConsume
  if (currentIsConsume === newIsConsume) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdateShopShowAPI({
      SSLID: row.SSLID,
      MallID: mallId.value,
      ShopID: row.ShopID,
      IsConsume: newIsConsume,
      ContractNo: row.ContractNo,
      CanApproveReturn: row.CanApproveReturn ,
      Status: row.IsShowOnShopList ? 1:0 ,
      ShowOnShopListSortNum: row.ShowOnShopListSortNum,
      IsMallShop: row.IsMallShop === true,
    })

    if (res.Code === 1) {
      ElMessage.success('更新成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

const handleCanApproveReturnChange = async (row: ShopListItem, status: string) => {
  const newCanApproveReturn = status === 'true'
  const currentCanApproveReturn = row.CanApproveReturn 
  if (currentCanApproveReturn === newCanApproveReturn) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdateShopShowAPI({
      SSLID: row.SSLID,
      MallID: mallId.value,
      ShopID: row.ShopID,
      CanApproveReturn: newCanApproveReturn,
      ContractNo: row.ContractNo,
      IsConsume: row.IsConsume ,
      Status: row.IsShowOnShopList ? 1: 0 ,
      ShowOnShopListSortNum: row.ShowOnShopListSortNum,
      IsMallShop: row.IsMallShop === true,
    })

    if (res.Code === 1) {
      ElMessage.success('更新成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

const handleIsMallShopChange = async (row: ShopListItem, isMallShop: string) => {
  const newIsMallShop = isMallShop === 'true'
  if (row.IsMallShop === newIsMallShop) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  if (!newIsMallShop) {
    try {
      const res: any = await API.ShopConfigUpdateShopShowAPI({
        SSLID: row.SSLID,
        MallID: mallId.value,
        ShopID: row.ShopID,
        IsConsume: row.IsConsume ,
        ContractNo: row.ContractNo,
        CanApproveReturn: row.CanApproveReturn ,
        Status: row.IsShowOnShopList ? 1: 0,
        ShowOnShopListSortNum: row.ShowOnShopListSortNum,
        IsMallShop: false,
      })
      if (res.Code === 1) {
        ElMessage.success('更新成功')
        getShopList()
      } else {
        ElMessage.error(res.Message || '更新失败')
      }
    } catch (error: any) {
      ElMessage.error(error.message || '更新失败')
    }
  } else {
    try {
      await ElMessageBox.confirm('确定设置该商户为商场自营商户？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })

      const res: any = await API.ShopConfigUpdateShopShowAPI({
        SSLID: row.SSLID,
        MallID: mallId.value,
        ShopID: row.ShopID,
        IsConsume: row.IsConsume,
        ContractNo: row.ContractNo,
        CanApproveReturn: row.CanApproveReturn ,
        Status: row.IsShowOnShopList? 1:0 ,
        ShowOnShopListSortNum: row.ShowOnShopListSortNum,
        IsMallShop: true,
      })

      if (res.Code === 1) {
        ElMessage.success('更新成功')
        getShopList()
      } else {
        ElMessage.error(res.Message || '更新失败')
      }
    } catch (error: any) {
      if (error !== 'cancel') {
        ElMessage.error(error.message || '更新失败')
      }
    }
  }
}

const handleProductChangeOnSaleChange = async (row: ShopListItem, isProductChangeOnSale: string) => {
  const newStatus = isProductChangeOnSale === 'true'
  if (row.IsProductChangeOnSale === newStatus) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdProductChangeOnSaleAPI({
      MallID: mallId.value,
      ShopID: row.ShopID,
      IsProductChangeOnSale: newStatus,
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '操作失败')
  }
}

const handleKfStatusChange = async (row: ShopListItem, isOpen: string) => {
  const newOpenQwKf = isOpen === 'true' ? true : false
  if (row.OpenQwKf === newOpenQwKf) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdQwKfStatusAPI({
      MallId: mallId.value,
      ShopId: row.ShopID,
      IsOpen: newOpenQwKf,
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '操作失败')
  }
}

const handleSelectQwKf = (row: ShopListItem) => {
  currentShopId.value = row.ShopID
  if (qwKfIframeRef.value) {
    qwKfIframeRef.value.showData({
      mallId: mallId.value,
      shopId: row.ShopID,
      qwkfId: row.QwKfID
    })
  }
}

const handleQwKfConfirm = async (data: any) => {
  // try {
  const { id } = data
  const res: any = await API.ShopConfigUpdQwKfIDAPI({
    MallId: mallId.value,
    ShopId: currentShopId.value,
    QwKfID: id,
  })

  if (res.Code === 1) {
    ElMessage.success('配置成功')
    handleRefresh()
  } else {
    ElMessage.error(res.Message || '配置失败')
  }

}

const handleExpressStatusChange = async (row: ShopListItem, isOpen: string) => {
  if (row.OpenWxExpress + '' === isOpen) {
    ElMessage.warning('与当前状态一致，无需更改')
    return
  }
  try {
    const res: any = await API.ShopConfigUpdWxExpressStatusAPI({
      MallId: mallId.value,
      ShopId: row.ShopID,
      IsOpen: isOpen,
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getShopList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '操作失败')
  }
}

const handleConfigExpress = (row: ShopListItem) => {
  currentShopId.value = row.ShopID
  currentWxExpressType.value = row.WxExpressType || 1
  currentDeliveryIdList.value = row.DeliveryIdList || []
  expressConfigVisible.value = true
}

const handleUpdateMallBrokerageScale = (row: ShopListItem) => {
  ElMessageBox.prompt('请输入抽佣比例', '修改商场抽佣比例', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    inputPattern: /^(30(\.0{1,2})?|([0-2]?\d)(\.\d{1,2})?)$/,
    inputErrorMessage: '请输入0-30之间的数字，最多保留两位小数',
    inputValue: String(row.MallBrokerageScale || 0),
  })
    .then(({ value }) => {
      const scale = parseFloat(value)
      if (scale < 0 || scale > 30) {
        ElMessage.error('抽佣比例必须是0到30的数')
        return
      }
      API.ShopConfigUpdateMallBrokerageScaleAPI({
        MallId: mallId.value,
        ShopId: row.ShopID,
        MallBrokerageScale: scale,
      })
        .then((res: any) => {
          if (res.Code === 1) {
            ElMessage.success('修改成功')
            handleRefresh()
          } else {
            ElMessage.error(res.Message || '修改失败')
          }
        })
        .catch((error: any) => {
          ElMessage.error(error.message || '修改失败')
        })
    })
    .catch(() => { })
}

const handleBatchSettings = () => {
  if (selectedShopIds.value.length === 0) {
    ElMessage.warning('请先选择商户')
    return
  }
  batchSettingsVisible.value = true
}

const handleShopSettleIn = async (selectedShops: any[]) => {
  try {
    const shopIds = selectedShops.map((shop) => shop.ID)

    if (shopIds.length === 0) {
      ElMessage.warning('请选择商户')
      return
    }

    await ElMessageBox.confirm('确定为选中的商家开通电商功能？开通前请确保相关协议和进件流程已完成；', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res: any = await API.MallShopShopSettleInAPI({
      MallId: mallId.value,
      ShopIds: shopIds,
    })

    if (res.Code === 1) {
      ElMessage.success('入驻成功')
      handleRefresh()
    } else {
      ElMessage.error(res.Message || '入驻失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '入驻失败')
    }
  }
}

const doPagination = (e: any) => {
  formData.PageIndex = e.page
  formData.PageSize = e.limit
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getShopList()
}

const copyLink = async (row: any) => {
  try {
    await toClipboard(`${config.mdomain}/v/shopping/productlist?shopID=${row.ShopID}&mid=${store.getters.mallId}`)
    ElMessage.success('链接已复制')
  } catch {
    ElMessage.error('复制失败')
  }
}

const checkShopSettleInPermission = async () => {
  try {
    const res: any = await API.MallConfigCheckInAccountAuthAPI(mallId.value)
    if (res.Code === 1) {
      hasShopSettleInPermission.value = !res.Data || false
    }
  } catch (error) {
    // console.error('检查商户入驻权限失败:', error)
  }
}

onMounted(() => {
  getFloors()
  getShopList()
  checkShopSettleInPermission()
})
</script>

<style scoped lang="scss">
:deep(.el-pagination) {
  margin-top: 20px;
  justify-content: center;
}
</style>
