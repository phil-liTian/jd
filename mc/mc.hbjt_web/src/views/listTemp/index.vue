<template>
  <el-card style="margin: 0 12px">
    <h3>列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="券渠道" prop="PlatformType">
            <el-select v-model="formData.PlatformType" placeholder="请选择券渠道">
              <el-option v-for="item in platformTypes" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券属性" prop="BlevelType">
            <el-select v-model="formData.BlevelType" placeholder="请选择券属性">
              <el-option label="全部" value="0" />
              <el-option label="商场券" value="2" />
              <el-option label="集团券" value="3" />
              <el-option label="商户券" value="8" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="投放渠道" prop="PutInChannel">
            <el-select v-model="formData.PutInChannel" placeholder="请选择投放渠道">
              <el-option v-for="item in putInChannels" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button plain type="primary" icon="Download" @click="handleExport">导出</el-button>
        <el-button plain type="primary" icon="Refresh" @click="handleExport">刷新</el-button>
      </el-form-item>
    </el-form>
    <el-table :data="tableData.data" stripe style="width: 100%">
      <el-table-column prop="id" label="编号" width="100" />
      <el-table-column prop="platformType" label="券渠道" width="120" />
      <el-table-column prop="levelType" label="券属性" width="120" />
      <el-table-column prop="groupRuleNo" label="集团券模板编号" width="180" />
      <el-table-column prop="ruleNo" label="商场券模板编号" width="180" />
      <el-table-column prop="shopRuleNo" label="商户券模板编号" width="180" />
      <el-table-column prop="type" label="券类型" width="120" />
      <el-table-column prop="name" label="券名称" width="120" />
      <el-table-column prop="validity" label="有效期" width="120" />
      <el-table-column prop="putInChannel" label="投放渠道" width="120" />
      <el-table-column prop="thirdPartyId" label="一级渠道ID" width="120" />
      <el-table-column prop="thirdPartyName" label="一级渠道名称" width="180" />
      <el-table-column prop="totalStock" label="总库存" width="120" />
      <el-table-column prop="availableStock" label="可用库存" width="120" />
      <el-table-column prop="channelStock" label="渠道库存" width="120" />
      <el-table-column prop="channelAvailableStock" label="渠道可用库存" width="180" />
      <el-table-column prop="lastModified" label="最后修改" width="120" />
    </el-table>
    <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
  </el-card>
</template>

<script lang="ts" setup>
const route = useRoute()
const formRef = ref()
const formData = ref({
  PlatformType: '',
  BlevelType: '0',
  GroupRuleNo: '',
  RuleNo: '',
  Type: '0',
  Name: '',
  PutInChannel: '',
  ThirdPartyName: '',
  pageIndex: 1,
  pageSize: 10,
})

const platformTypes = ref([
  { value: '1', label: '平台1' },
  { value: '2', label: '平台2' },
])

const putInChannels = ref([
  { value: '1', label: '渠道1' },
  { value: '2', label: '渠道2' },
])

const cardVoucherTypeDict = ref([
  { key: 1, value: '代金券' },
  { key: 2, value: '折扣券' },
  { key: 3, value: '兑换券' },
  { key: 4, value: '优惠券' },
  { key: 5, value: '停车券' },
  { key: 7, value: '入场券' },
])

let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const handleSearch = () => {
  // 处理查询逻辑\ listHeaders.value.pageIndex = 1
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}

const handleReset = () => {
  formRef.value.resetFields()
  handleSearch()
}
//导出
async function handleExport() {
  const res: any = null
  //   await downloadOrderList({
  //   pageIndex: formData.value.pageIndex,
  //   pageSize: formData.value.pageSize,
  //   ...formData.value,
  // })
  let tipsObj = { type: 'success', text: '' }
  if (res?.bizCode === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?'
  } else if (res?.bizCode === 2000) {
    tipsObj = { type: 'error', text: res?.msg || '任务生成成功, 是否前往下载中心?' }
  } else {
    ElMessage.error(res?.msg || '导出失败，请重试！')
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
    var url = `${config.local}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`
    window.open(url)
    console.log('跳转到下载中心')
  })
}
const doPagination = (e: any) => {
  formData.value.pageIndex = e.paget
  formData.value.pageSize = e.limit
  getList()
}
const getList = () => {}
</script>

<style scoped lang="scss"></style>
