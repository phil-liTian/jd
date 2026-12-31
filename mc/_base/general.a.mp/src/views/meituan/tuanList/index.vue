<template>
  <div style="padding: 10px">
    <el-container style="background: #fff; padding-top: 12px">
      <el-main>
        <el-form label-width="120" ref="formHeadersRef" :model="formHeaders">
          <el-row>
            <el-col :span="6">
              <el-form-item label="美团点评团单ID:" prop="mtId">
                <el-input v-model="formHeaders.mtId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="团单类型:" prop="productType">
                <el-select v-model="formHeaders.productType" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="代金券" :value="2"></el-option>
                  <el-option label="团购券" :value="1"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="库存类型:" prop="stockType">
                <el-select v-model="formHeaders.stockType" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="限制库存" :value="2"></el-option>
                  <el-option label="不限制库存" :value="1"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="平台审核状态:" prop="approvalStatus">
                <el-select v-model="formHeaders.approvalStatus" placeholder="请选择">
                  <el-option v-for="(item, index) in ApprovalStatusObj" :key="index" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="上架状态:" prop="displayStatus">
                <el-select v-model="formHeaders.displayStatus" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="上架" :value="2"></el-option>
                  <el-option label="下架" :value="1"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="团单名称:" prop="productName">
                <el-input v-model="formHeaders.productName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHanlder('search')" :icon="Search" type="primary">搜索</el-button>
              <el-button plain round @click="formBtnHanlder('reset')" :icon="RefreshLeft">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">团单列表</h1>
            <el-button v-if="checkPermission('mtshop_deal_group_edit')" @click="headerBtnHandler('add')" type="primary">新增</el-button>
            <el-button @click="headerBtnHandler('refresh')" type="primary">更新团单信息</el-button>
            <el-button v-if="checkPermission('mtshop_config_mall_update')" :loading="advancedConfigDialog.buttonLoading" @click="headerBtnHandler('adconfig')" type="primary">高级配置</el-button>

          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column width="130" label="美团点评团单ID" property="mtId" />
              <el-table-column width="130" label="MP三方团单ID" property="id" />
              <el-table-column width="170" label="团单名称" property="productName" />
              <el-table-column label="团单类型" property="productType">
                <template v-slot="scope">
                  {{ scope.row.productType == 2 ? '代金券' : '团购' }}
                </template>
              </el-table-column>
              <el-table-column label="团单售价" property="salePrice" />
              <el-table-column label="团单原价" property="originalPrice" />
              <el-table-column width="100" label="库存类型" property="stockType">
                <template v-slot="scope">
                  {{ scope.row.stockType === 1 ? '不限制库存' : '限制库存' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="销量" property="soldStockAmount" />
              <!-- <el-table-column width="130" label="剩余库存数" property="overStockAmount" /> -->
              <el-table-column width="170" label="售卖开始时间" property="saleDateType"
                ><template v-slot="scope">
                  {{ scope.row.saleDateType == 1 ? '审核通过立即售卖' : scope.row.saleBeginDate }}
                </template>
              </el-table-column>
              <!-- <el-table-column width="130" label="售卖开始时间" property="saleBeginDate" /> -->
              <el-table-column width="130" label="售卖结束时间" property="saleEndDate">
                <template v-slot="scope">
                  {{ scope.row.saleEndDateType == 1 ? '自动延期保持售卖' : scope.row.saleEndDate }}
                </template>
              </el-table-column>
              <el-table-column width="180" label="团单券使用有效期" property="effectiveDate">
                <template v-slot="scope"> {{ scope.row.effectiveDate.type === 1 ? `${scope.row.effectiveDate?.beginDate}-${scope.row.effectiveDate?.endDate}` : `购买后${scope.row.effectiveDate.number}天有效` }} </template>
              </el-table-column>
              <el-table-column width="130" label="平台审核状态" property="ApprovalStatus">
                <template v-slot="scope">
                  {{ ApprovalStatusObj?.find((item: any) => item.value === scope.row.approvalStatus)?.label || '/' }}
                </template>
              </el-table-column>
              <el-table-column label="上架状态" property="displayStatus">
                <template v-slot="scope">
                  {{ scope.row.displayStatus == 1 ? '下架' : '上架' }}
                </template>
              </el-table-column>
              <el-table-column width="100" label="可核销方" property="verification">
                <template v-slot="scope">
                  <el-button link @click="tableBtnsHanlder(scope.row)" :type="scope.row.verification == 3 ? 'primary' : 'info'">{{ scope.row.verification == 2 ? '项目' : `${scope.row.joinShops?.length}个商户` }}</el-button>
                </template>
              </el-table-column>
              <el-table-column width="170" label="创建时间" property="createTime" />
              <el-table-column width="170" label="最新操作时间" property="updateTime" />
              <el-table-column width="130" label="操作人" property="updator" />
              <el-table-column label="操作" width="300" fixed="right">
                <template v-slot="scope">
                  <el-space wrap :size="8">
                    <el-button @click="operationBtnsHandler(item.type, scope.row)" size="small" link type="primary" v-for="(item, index) in scope.row?.showBtns" :key="index">{{ item?.name }}</el-button>
                  </el-space>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
    <el-dialog center title="调整库存" v-model="dialogObj.stockObj.show">
      <el-form>
        <el-form-item label="总投放库存：">{{ dialogObj.stockObj.totalStock }} </el-form-item>
        <el-form-item label="剩余库存数量：">{{ dialogObj.stockObj.remainStock }} </el-form-item>
        <el-form-item label="">
          <el-radio-group v-model="dialogObj.stockObj.stockType" @change="fixStoreDiaHanler">
            <el-radio :value="1">增加</el-radio>
            <!-- <el-radio :value="2">减少</el-radio> -->
          </el-radio-group>
        </el-form-item>
        <el-form-item label="总投放库存：">
          <el-input-number :precision="0" :min="0" :max="dialogObj.stockObj.stockType === 2 ? dialogObj.stockObj.totalStock : 1000000" v-model="dialogObj.stockObj.stock" placeholder="请输入大于0的整数"></el-input-number>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogObj.stockObj.show = false">取消</el-button>
        <el-button type="primary" @click="dialogBtnHanderl('stock')">保存</el-button>
      </template>
    </el-dialog>
    <el-dialog center title="下架原因" v-model="dialogObj.offlineObj.show">
      <el-form>
        <el-form-item label="下架原因：" required>
          <el-select style="width: 80%" v-model="dialogObj.offlineObj.type">
            <el-option v-for="item in offArr" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="原因说明：" required>
          <el-input style="width: 80%" type="textarea" :maxlength="150" rows="5" v-model="dialogObj.offlineObj.text" placeholder="请输入其他原因"></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogObj.offlineObj.show = false">取消</el-button>
        <el-button type="primary" @click="dialogBtnHanderl('offline')">确认下架</el-button>
      </template>
    </el-dialog>
    <el-dialog center title="可核销商户" v-model="dialogObj.shopObj.show">
      <el-space wrap>
        <el-button v-for="(item, index) in dialogObj.shopObj.data" :key="index" type="primary">{{ `${item.shopName}[${item.shopId}]` }}</el-button>
      </el-space>
      <template #footer>
        <el-button @click="dialogObj.shopObj.show = false">关闭</el-button>
      </template>
    </el-dialog>
    <!-- 高级配置弹框 -->
    <el-dialog center title="高级配置" v-model="advancedConfigDialog.show" width="500px">
      <el-form label-width="140px">
        <el-form-item label="团单消费积分:">
          <el-switch 
            v-model="advancedConfigDialog.consumePoint" 
            active-text="开启" 
            inactive-text="关闭"
          />
        </el-form-item>
        <el-form-item>
          <el-alert 
            title="仅针对mp后台创建团单消费积分，不涉及美团点评开店宝团单消费积分。" 
            type="info" 
            :closable="false"
            show-icon
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="advancedConfigDialog.show = false">取消</el-button>
        <el-button type="primary" :loading="advancedConfigDialog.loading" @click="saveAdvancedConfig">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import checkPermission from '@/utils/permission'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { mtconfigGetConfigByMallAPI, mtconfigMallConfigUpdateAPI } from '@/api/meituan'
const route = useRoute()
const pgtype = ref<any>(route.query.pgtype || '') //see copy edit
const router = useRouter()
const formHeadersRef = ref<FormInstance>()
const dialogObj = ref<any>({
  stockObj: {
    show: false,
    totalStock: 1,
    remainStock: 1,
    stockType: 1,
    stock: 1,
  },
  id: '',
  offlineObj: {
    show: false,
    text: '',
    type: '',
    id: '',
  },
  shopObj: {
    show: false,
    data: [],
  },
})
// 高级配置弹框数据
const advancedConfigDialog = ref<any>({
  show: false,
  consumePoint: false,
  loading: false,
  buttonLoading: false
})
const offArr = ref([
  { label: '特定时间范围内不接待团购用户（如春节、店庆）', value: 90133 },
  { label: '店内不再经营该项目', value: 90134 },
  { label: '转让/装修/停业/转行', value: 90135 },
  { label: '与其他团单重复', value: 90136 },
  { label: '被销售私自上线', value: 90137 },
  { label: '销量不好', value: 90138 },
  { label: '其他', value: 90104 },
])
const ApprovalStatusObj = ref<any>([
  { value: 0, label: '全部' },
  { value: 1, label: '未提交' },
  { value: 2, label: '审批中' },
  { value: 3, label: '审核通过' },
  { value: 4, label: '变更未提交' },
  { value: 5, label: '变更审批中' },
  { value: 6, label: '待商户确认' },
  { value: 8, label: '审核不通过' },
])
const operationbtnsObj = ref<any>([
  { name: '查看', show: 'showLook', type: 'look', permission: 'mtshop_deal_group_edit' },
  { name: '编辑', show: 'showEdit', type: 'edit', permission: 'mtshop_deal_group_edit' },
  // { name: '提交团单', show: 'showSubmit', type: 'submit' },
  { name: '撤回审核', show: 'showCancelAudit', type: 'revoke', permission: 'mtshop_deal_group_edit' },
  { name: '下架', show: 'showOffline', type: 'offline', permission: 'mtshop_deal_group_on_off_line' },
  { name: '调整库存', show: 'showUpdateStock', type: 'fixstock', permission: 'mtshop_deal_group_edit' },
  { name: '上架', show: 'showOnline', type: 'online', permission: 'mtshop_deal_group_on_off_line' },
  { name: '复制创建', show: 'showCopy', type: 'copy', permission: 'mtshop_deal_group_edit' },
])
//订单列表
let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const formHeaders = ref({
  productType: '',
  mallId: route.query.mallID,
  stockType: '',
  displayStatus: '',
  approvalStatus: '',
  productName: '',
  mtId: '',
  pageIndex: 1,
  pageSize: 10,
})

const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {
  const res: any = await mtGetListPageAPI(formHeaders.value)
  if (res?.bizCode === 1 && res?.data?.data?.length) {
    const result = res.data?.data
    result.forEach((item: any) => {
      item.showBtns = operationbtnsObj.value.filter((items: any) => {
        item.dgButtonInfo.showLook = true
        item.dgButtonInfo.showCopy = true
        return item.dgButtonInfo[items.show] || checkPermission(item.permission)
      })
    })
    tableData.value = res.data
  }
}

onMounted(() => {
  // getMallList()
  getList()
  if (['edit', 'add'].includes(pgtype.value)) {
    ElMessageBox({
      title: '提示',
      message: '已提交，状态更新存在延迟，请稍后刷新页面',
      type: 'warning',
      showCancelButton: false,
      center: true,
      confirmButtonText: '知道了',
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        getList()
        router.replace({
          name: 'meituan-tuanList',
          query: { mallID: route.query.mallID },
        })
      }
    })
  }
})
const fixStoreDiaHanler = (e: any) => {
  console.log(e, 'change')
  const { stockObj } = dialogObj.value
  if (e === 2 && stockObj.stock > stockObj.totalStock) {
    stockObj.stock = stockObj.totalStock
  }
}
const operationBtnsHandler = useDebounce(async (type: any, data: any) => {
  if (type === 'look') {
    //查看
    router.push({
      name: 'meituan-baseConfig',
      query: { pgtype: 'see', id: data.id, mallID: route.query.mallID },
    })
  } else if (type === 'edit') {
    //编辑
    router.push({
      name: 'meituan-baseConfig',
      query: { pgtype: 'edit', id: data.id, mallID: route.query.mallID },
    })
  } else if (type === 'copy') {
    //复制
    router.push({
      name: 'meituan-baseConfig',
      query: { pgtype: 'copy', id: data.id, mallID: route.query.mallID },
    })
  } else if (type === 'submit') {
    //提交审核
    ElMessageBox({
      title: '提示',
      message: '确定提交审核？',
      type: 'warning',
      showCancelButton: true,
      center: true,
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        const res: any = await mtDealgroupsubmitAPI({ id: data.id, mallId: route.query.mallID })
        if (res?.bizCode === 1) {
          ElMessage.success('操作成功')
          getList()
        }
      }
    })
  } else if (type === 'fixstock') {
    //调整库存
    dialogObj.value.stockObj = {
      show: true,
      totalStock: data.stockAmount,
      remainStock: data.overStockAmount,
      stockType: 1,
      stock: 1,
    }
    dialogObj.value.id = data.id
  } else if (type === 'offline') {
    //下架
    dialogObj.value.offlineObj.show = true
    dialogObj.value.offlineObj.id = data.id
    // ElMessageBox({
    //   title: '提示',
    //   message: '已上架的团单，下架未生效前，团单将继续售卖',
    //   type: 'warning',
    //   showCancelButton: true,
    //   center: true,
    // }).then(async (Action: any) => {
    //   if (Action === 'confirm') {
    //     const res: any = await mtDealgroupOfflineAPI({ id: data.id, mallId: route.query.mallID })
    //     if (res?.bizCode === 1) {
    //       ElMessage.success('操作成功')
    //       getList()
    //     }
    //   }
    // })
  } else if (type === 'online') {
    //上架
    ElMessageBox({
      title: '提示',
      message: '确定上架？',
      type: 'warning',
      showCancelButton: true,
      center: true,
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        const res: any = await mtDealgroupOnlineAPI({ id: data.id, mallId: route.query.mallID })
        if (res?.bizCode === 1) {
          ElMessage.success('操作成功')
          getList()
        }
      }
    })
  } else if (type === 'revoke') {
    //撤回审核
    ElMessageBox({
      title: '提示',
      message: '确定撤回审核？',
      type: 'warning',
      showCancelButton: true,
      center: true,
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        const res: any = await mtDealgroupCancelAuditAPI({ id: data.id, mallId: route.query.mallID })
        if (res?.bizCode === 1) {
          ElMessage.success('操作成功')
          getList()
        }
      }
    })
  }
})
//重置，查询按钮
const formBtnHanlder = (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    if (!formHeadersRef.value) return
    formHeadersRef.value.resetFields()
    handleSearch()
  }
}
const handleSearch = () => {
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  formHeaders.value.pageIndex = 1
  getList()
}
//处理导出新增，刷新等功能
const headerBtnHandler = async (type: string) => {
  if (type === 'add') {
    router.push({
      name: 'meituan-baseConfig',
      query: { pgtype: 'add', mallID: route.query.mallID },
    })
  } else if (type === 'adconfig') {
    // 显示高级配置弹框
    showAdvancedConfig()
  } else if (type === 'refresh') {
    const res: any = await mtDetalGroupSyncMall({ mallId: route.query.mallID })
    if (res?.bizCode === 1) {
      ElMessage.success(res?.msg || '等待几分钟后刷新')
    }
  }
}
//弹框按钮确认操作
const dialogBtnHanderl = async (type: string) => {
  const { id, stockObj, offlineObj } = dialogObj.value
  if (type === 'stock') {
    const res: any = await mtDealgroupUpdateStockAPI({
      mallId: route.query.mallID,
      id,
      stock: `${stockObj.stockType === 2 ? '-' : ''}${stockObj.stock}`,
    })
    if (res.bizCode === 1) {
      dialogObj.value.stockObj.show = false
      ElMessage.success('操作成功')
      getList()
    }
  } else if (type === 'offline') {
    if (offlineObj.type === '') {
      ElMessage.error('请选择下架原因')
      return
    }
    if (isNullOrEmpty(offlineObj.text)) {
      ElMessage.error('请填写下架原因')
      return
    }
    const res: any = await mtDealgroupOfflineAPI({
      mallId: route.query.mallID,
      id: offlineObj.id,
      reasonType: offlineObj.type,
      remark: offlineObj.text,
    })
    if (res.bizCode === 1) {
      dialogObj.value.offlineObj.show = false
      ElMessage.success('操作成功')
      getList()
    }
  }
}
//可核销商户
const tableBtnsHanlder = (data: any) => {
  if (data.verification === 3) {
    dialogObj.value.shopObj = {
      show: true,
      data: data.joinShops,
    }
  }
}
// 显示高级配置弹框
const showAdvancedConfig = useDebounce(async () => {
  try {
    advancedConfigDialog.value.buttonLoading = true
    // 调用接口获取当前配置
    const res: any = await mtconfigGetConfigByMallAPI({ mallId: route.query.mallID })
    if (res?.bizCode === 1 && res?.data) {
      // 根据 consumePoint 字段设置开关状态
      advancedConfigDialog.value.consumePoint = res.data.consumePoint || false
    }
    advancedConfigDialog.value.show = true
  } catch (error) {
    console.error('获取配置失败:', error)
    ElMessage.error('获取配置失败')
  } finally {
    advancedConfigDialog.value.buttonLoading = false
  }
})

// 保存高级配置
const saveAdvancedConfig = async () => {
  try {
    advancedConfigDialog.value.loading = true
    const res: any = await mtconfigMallConfigUpdateAPI({
      mallId: route.query.mallID,
      consumePoint: advancedConfigDialog.value.consumePoint
    })
    
    if (res?.bizCode === 1) {
      ElMessage.success('保存成功')
      advancedConfigDialog.value.show = false
    } else {
      ElMessage.error(res?.msg || '保存失败')
    }
  } catch (error) {
    console.error('保存配置失败:', error)
    // ElMessage.error('保存失败')
  } finally {
    advancedConfigDialog.value.loading = false
  }
}


</script>
<style lang="scss"></style>


