<template>
  <el-dialog v-model="showProxy" title="导入渠道商品" width="80%">
    <el-form :model="importForm" label-width="100px">
      <el-form-item label="选择渠道：">
        <el-select
          v-model="importForm.ChannelID"
          placeholder="请选择渠道"
          @change="handleChannelChange"
          style="width: 400px"
        >
          <el-option
            v-for="channel in jdChannelList"
            :key="channel.ID"
            :label="channel.Name"
            :value="channel.ID"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="商品组：">
        <el-select
          v-model="importForm.GroupID"
          placeholder="请选择商品组"
          @change="handleGroupChange"
          style="width: 400px"
        >
          <el-option
            v-for="group in groupList"
            :key="group.skuGroupCode"
            :label="group.name"
            :value="group.skuGroupCode"
            :disabled="group.ImportJDProductStatus === 1 || group.ImportJDProductStatus === 2"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="商品名称：">
        <el-input v-model="importForm.Name" placeholder="请输入商品名称" style="width: 400px" />
      </el-form-item>
      <el-form-item label="规格编码：">
        <el-input v-model="importForm.SkuCode" placeholder="请输入规格编码" style="width: 400px" />
      </el-form-item>
    </el-form>
    <el-form-item>
      <el-button type="primary" @click="handleGoRecord">查看导入记录</el-button>
    </el-form-item>
    <div class="import-list">
      <el-table
        :data="importProductList"
        border
        style="width: 100%"
        @selection-change="handleImportSelectionChange"
      >
        <el-table-column type="selection" width="55" />
        <el-table-column prop="name" label="商品名称" />
        <el-table-column prop="skuId" label="商品编码" />
        <el-table-column prop="price" label="价格" />
        <el-table-column prop="stock" label="库存" />
      </el-table>
    </div>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" @click="handleImportConfirm">导入</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import {
  getJDFindWareGroupsAPI,
  getJDSkuListAPI,
  importChannelProductAPI
} from '../api'
import type { ProductChannel } from '../etypes'

const props = defineProps<{
  show: boolean
  jdChannelList: ProductChannel[]
}>()

const emit = defineEmits<{
  (e: 'update:show', val: boolean): void
  (e: 'success'): void
}>()

const router = useRouter()

const showProxy = useVModel(props, 'show', emit)
watch(showProxy, (val) => {
  if (val) {
    resetForm()
    initChannel()
  }
})

const importForm = reactive({
  ChannelID: 0,
  GroupID: 0,
  Name: '',
  SkuCode: ''
})
const groupList = ref<any[]>([])
const importProductList = ref<any[]>([])
const selectedImportProducts = ref<any[]>([])

const resetForm = () => {
  importForm.ChannelID = 0
  importForm.GroupID = 0
  importForm.Name = ''
  importForm.SkuCode = ''
  importProductList.value = []
  groupList.value = []
  selectedImportProducts.value = []
}

// sourceType 枚举（参考旧 pclProduct.js selectedChannelChange 逻辑）
// 2: 京东江湖  3: 京东开普勒  5: 享库存  6: JDVOP  8: 京东国际
const FIXED_GROUP_MAP: Record<number, { code: number | string; name: string }> = {
  3: { code: 185989344, name: '开普勒商品' },
  5: { code: 88888,     name: '享库存商品' },
  6: { code: 234433,    name: 'JDVOP商品' },
  8: { code: 999999,    name: '京东国际商品' },
}

const initChannel = () => {
  if (props.jdChannelList.length > 0) {
    importForm.ChannelID = props.jdChannelList[0].ID
  }
  applyChannelChange()
}

/**
 * 根据当前选中渠道的 sourceType 决定商品组列表逻辑：
 * - sourceType==2（京东江湖）：调接口动态获取商品组列表
 * - 其他固定 sourceType：直接设置硬编码 groupCode，不调接口
 */
const applyChannelChange = () => {
  importForm.GroupID = 0
  importProductList.value = []
  groupList.value = []

  const channel = props.jdChannelList.find(c => c.ID === importForm.ChannelID)
  const sourceType = channel?.SourceType ?? 0

  const fixed = FIXED_GROUP_MAP[sourceType]
  if (fixed) {
    // 固定商品组，不需要调接口
    groupList.value = [{ skuGroupCode: fixed.code, name: fixed.name, ImportJDProductStatus: 0 }]
    importForm.GroupID = fixed.code as number
    getImportProductList()
  } else if ([2,5].includes(sourceType)) {
    // 京东江湖：动态获取商品组列表
    getJDGroups()
  }
  // 其他 sourceType 不做任何处理（清空即可）
}

const getJDGroups = async () => {
  try {
    const result = await getJDFindWareGroupsAPI({ pageNo: 1, pageSize: 20 }) as any
    // 旧接口返回 { model: [...] }，不带 Code 字段
    const list = result?.model || result?.Data || []
    groupList.value = list
    if (importForm.GroupID === 0 && groupList.value.length > 0) {
      const firstAvailable = groupList.value.find(
        (g: any) => g.ImportJDProductStatus !== 1 && g.ImportJDProductStatus !== 2
      )
      if (firstAvailable) {
        importForm.GroupID = firstAvailable.skuGroupCode
        getImportProductList()
      }
    }
  } catch (error) {
    console.error('获取JD商品组失败:', error)
  }
}

const getImportProductList = async () => {
  if (!importForm.GroupID) return
  try {
    const channel = props.jdChannelList.find(c => c.ID === importForm.ChannelID)
    const result = await getJDSkuListAPI({
      groupCode: importForm.GroupID,
      pageNo: 1,
      pageSize: 10,
      sourceType: channel?.SourceType || 0,
      name: importForm.Name,
      sku: importForm.SkuCode
    }) as any
    // 旧接口返回 { Data: { skuList } } 或 { skuList }
    importProductList.value = result?.Data?.skuList || result?.skuList || []
  } catch (error) {
    console.error('获取导入商品列表失败:', error)
  }
}

const handleChannelChange = () => {
  applyChannelChange()
}

const handleGroupChange = () => {
  getImportProductList()
}

const handleImportSelectionChange = (selection: any[]) => {
  selectedImportProducts.value = selection
}

const handleImportConfirm = async () => {
  if (selectedImportProducts.value.length === 0) {
    ElMessage.warning('请选择要导入的商品')
    return
  }
  try {
    const channel = props.jdChannelList.find(c => c.ID === importForm.ChannelID)
    const result = await importChannelProductAPI({
      ProductCategoryMapList: [],
      SkuGroupCode: importForm.GroupID,
      SkuGroupName: '',
      ChannelID: importForm.ChannelID,
      importSkuCount: selectedImportProducts.value.length,
      ProductSource3TP: channel?.SourceType || 0,
      skuIDList: selectedImportProducts.value.map((item: any) => item.skuId)
    }) as any
    if (result?.Code === 1) {
      ElMessage.success(`成功导入 ${selectedImportProducts.value.length} 个商品`)
      showProxy.value = false
      emit('success')
    } else {
      ElMessage.error(result?.Message || '导入失败')
    }
  } catch (error) {
    console.error('导入商品失败:', error)
    ElMessage.error('导入商品失败')
  }
}

const handleGoRecord = () => {
  router.push({ name: 'PCL-JDImportProductTask', query: { ispcl: 1 } })
}
</script>

<style scoped>
.import-list {
  margin-top: 20px;
  max-height: 400px;
  overflow-y: auto;
}
</style>