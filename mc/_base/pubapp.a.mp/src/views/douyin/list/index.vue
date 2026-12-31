<template>
  <el-container style="background: #fff">
    <el-main>
      <el-form label-width="100">
        <el-row>
          <!-- <el-col :span="6">
              <el-form-item label="小程序昵称:" prop="name">
                <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.name" placeholder="请输入小程序昵称"></el-input>
              </el-form-item>
            </el-col> -->
          <el-col :span="6">
            <el-form-item label="所属项目:" prop="mallID">
              <el-select filterable :style="`width:${headerWidth}px`" v-model="formHeaders.mallID" placeholder="请选择">
                <el-option v-for="(item, index) in mallList" :value="item.id" :label="item.nameN"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="AppId:" prop="AppId">
              <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.AppId" placeholder="请输入AppId"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="线上版本:" prop="onineVersion">
              <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.onineVersion" placeholder="请输入线上版本"></el-input>
            </el-form-item>
          </el-col>
          <!-- <el-col :span="6">
            <el-form-item label="提交版本:" prop="subVersion">
              <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.subVersion" placeholder="请输入提交版本"></el-input>
            </el-form-item>
          </el-col> -->
          <!-- <el-col :span="6">
            <el-form-item label="当前状态:" prop="status">
              <el-select :style="`width:${headerWidth}px`" v-model="formHeaders.status" placeholder="请选择">
                <el-option v-for="(item, index) in statusArr" :value="item.value" :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="是否标准:" prop="isCustome">
              <el-select :style="`width:${headerWidth}px`" v-model="formHeaders.isCustome" placeholder="请选择">
                <el-option label="全部" :value="-1"></el-option>
                <el-option label="是" :value="1"></el-option>
                <el-option label="否" :value="0"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="是否正式版本:" prop="isProduction">
              <el-select :style="`width:${headerWidth}px`" v-model="formHeaders.isProduction" placeholder="请选择">
                <el-option label="全部" :value="-1"></el-option>
                <el-option label="是" :value="1"></el-option>
                <el-option label="否" :value="0"></el-option>
              </el-select>
            </el-form-item>
          </el-col> -->
        </el-row>
        <el-form-item>
          <el-space :size="24">
            <el-button round plain @click="searchHander" :icon="Search" type="primary">搜索</el-button>
            <!-- <el-button :icon="Download" type="primary">导出</el-button> -->
          </el-space>
        </el-form-item>
        <el-form-item>
          <!-- <el-button type="danger" link>发布后退回需要重新点击</el-button> -->
        </el-form-item>
        <el-form-item label-width="0">
          <el-space :size="16" wrap>
            <h1>发布小程序</h1>
            <el-button @click="pubBtnsHandler(item)" plain type="primary" :icon="item.icon" v-for="(item, index) in btnArr" :key="index">{{
              item.Name
            }}</el-button>
          </el-space>
        </el-form-item>
        <el-form-item label-width="0">
          <el-radio-group v-model="selectedId" style="width: 100%">
            <el-table ref="multipleTableRef" center :data="tableData.data" stripe highlight-current-row>
              <!-- <el-table-column type="selection" width="55" /> -->
              <el-table-column label="选择" property="">
                <template v-slot="scope">
                  <el-radio :value="scope.row._id"></el-radio>
                </template>
              </el-table-column>
              <el-table-column label="ID" property="_id" />
              <el-table-column label="小程序昵称" width="200" property="AppName" />
              <el-table-column label="所属项目" width="150" property="">
                <template v-slot="scope">
                  {{ scope.row.MallIds?.length ? scope.row.MallIds.join(',') : '' }}
                </template>
              </el-table-column>
              <el-table-column label="线上版本" property="" width="200">
                <template v-slot="scope">
                  {{ scope.row.current?.version || '未上线' }}
                </template>
              </el-table-column>
              <el-table-column label="提交版本" width="200" property="SubmitVersion">
                <template v-slot="scope">
                  {{ scope.row.latest?.summary || '无' }}
                </template>
              </el-table-column>
              <el-table-column label="当前状态" width="200" property="">
                <template v-slot="scope">
                  {{ scope.row.statusDesc }}
                  <el-tooltip placement="top">
                    <template #content>
                      <el-scrollbar height="200px">
                        <el-text type="danger" class="tooltip-target">
                          {{ scope.row.refundDes }}
                        </el-text>
                      </el-scrollbar>
                    </template>
                    <el-text type="danger" v-show="scope.row.showRefundDes">失败原因</el-text>
                  </el-tooltip>
                </template>
              </el-table-column>
              <el-table-column label="是否标准" property="VersionType">
                <template v-slot="scope">
                  {{ scope.row.VersionType == 1 ? '是' : '否' }}
                </template>
              </el-table-column>
              <!-- <el-table-column label="是否正式" property="Id">
                <template v-slot="scope">
                  {{ scope.row.VersionType === 1 ? '是' : '否' }}
                </template>
              </el-table-column> -->
              <el-table-column width="130" label="是否可回退" property="can_rollback">
                <template v-slot="scope">
                  {{ scope.row?.current?.rollback?.can_rollback ? `是,可回退版本${scope.row?.current?.rollback?.last_version}` : '否' }}
                </template>
              </el-table-column>
              <el-table-column label="操作" property="Id" width="300" fixed="right">
                <template v-slot="scope">
                  <el-space wrap :size="16">
                    <el-button
                      @click="operationBtnsHandler(item.type, scope.row)"
                      size="small"
                      link
                      type="primary"
                      :icon="item.icon"
                      v-for="(item, index) in operationArr"
                      :key="index"
                      >{{ item.name }}</el-button
                    >
                  </el-space>
                </template>
              </el-table-column>
            </el-table>
          </el-radio-group>
        </el-form-item>
        <el-form-item label-width="0">
          <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
  <el-dialog title="小程序体验码" v-model="qrcodedialogObj.show" center style="width: 320px">
    <div class="diaimg">
      <el-image :src="qrcodedialogObj.image" class="codeimg"></el-image>
    </div>
  </el-dialog>
  <el-dialog title="操作历史" v-model="operationDiaObj.show" center>
    <el-scrollbar height="600px">
      <el-table :data="operationDiaObj.data" style="width: 100%">
        <el-table-column label="操作时间" property="operationTime" />
        <el-table-column label="操作内容" property="operationDesc" />
        <el-table-column label="操作人" property="operator" />
      </el-table>
    </el-scrollbar>
  </el-dialog>
</template>
<script lang="ts" setup>
import store from '@/store'
import dayjs from 'dayjs'
import { Search, Download } from '@element-plus/icons-vue'
const route = useRoute()
const router = useRouter()
const multipleTableRef = ref<TableInstance>()
const multipleSelection = ref<any>([])
const headerWidth = ref(240)
const selectedId = ref(0)
const qrcodedialogObj = ref({
  show: false,
  image: '',
})
const operationDiaObj = ref({
  show: false,
  data: [],
})
const formHeaders = ref({
  name: '',
  mallID: '',
  AppId: '',
  onineVersion: '',
  subVersion: '',
  status: '',
  isCustome: -1,
  isProduction: -1,
  pageIndex: 1,
  pageSize: 10,
})
const operationArr = ref([
  { name: '体验码', icon: 'Menu', type: 'code' },
  { name: '编辑', icon: 'Edit', type: 'edit' },
  { name: '删除', icon: 'CloseBold', type: 'delete' },
  { name: '操作历史', icon: 'Clock', type: 'history' },
])
const mallList = ref<any>([])
const btnArr = ref([
  { icon: 'Plus', Name: '新增', type: 'add' },
  { icon: 'UploadFilled', Name: '提交体验版', type: 'uploadCode' },
  { icon: 'UploadFilled', Name: '提交审核', type: 'submitAudit' },
  { icon: 'RefreshLeft', Name: '撤回审核', type: 'revokeAudit' },
  { icon: 'UploadFilled', Name: '提交发布', type: 'releasePackage' },
  { icon: 'RefreshLeft', Name: '发布回滚', type: 'revokePackage' },
])
const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
const opStatus = ref<any>({
  0: '审核中',
  1: '审核通过',
  2: '审核不通过',
  3: '撤回审核',
})
//获取列表数据
const getList = async () => {
  const res: any = await dygetLiteAppListAPI({ ...formHeaders.value })
  if (res?.m === 1 && res?.d) {
    res.d.data.forEach((item: any) => {
      //处理当前状态
      let statusDesc = '未提交审核'
      let refundDes = {}
      let showRefundDes = false
      //是否已经提审核
      if (item?.latest?.has_audit) {
        statusDesc = '已提交审核'
        // 当前审核状态，0:审核中，1:通过，2:不通过，3：撤回审核
        if (item?.audit?.status === 1) {
          statusDesc = '审核通过'
          if (item?.audit?.has_publish) {
            statusDesc = '已发布'
          } else {
            statusDesc = '审核通过未发布'
          }
        } else {
          statusDesc = opStatus.value[item?.audit?.status]
        }
        if (item?.audit?.status == 2) {
          showRefundDes = true
          refundDes = replaceAmpInRefundeddd(item.audit.reasonDetail)
        }
      }
      item.statusDesc = statusDesc
      item.showRefundDes = showRefundDes
      item.refundDes = refundDes
    })
    tableData.value = res.d
  }
}
watch(
  () => selectedId.value,
  (newValue) => {
    multipleSelection.value = tableData.value?.data.filter((item: any) => item._id === newValue)
    console.log(multipleSelection.value, 'dddddd')
  }
)
//选中table
const handleSelectionChange = (val: any) => {
  multipleSelection.value = val
  // tableData.value.data.forEach((item: any) => {
  //   item.choose = item.id && val
  // })
}
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.d?.bizCode === 1 && res?.d?.data) {
    mallList.value = res.d.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
      id: item.id + '',
    }))
    // mallList.value.unshift({ nameN: '全部', id: '0' })
  }
}
onMounted(() => {
  getMallList()
  getList()
})
const pubBtnsHandler = async (item: any) => {
  if (item.type === 'add') {
    router.push({
      name: 'douyin-add',
      query: {},
    })
  } else if (item.type === 'uploadCode') {
    //提交代码
    if (multipleSelection.value?.length < 1) {
      ElMessage.error('请选择需要操作的数据')
      return
    }
    const res: any = await dyUploadCodeAPI({
      appId: multipleSelection.value[0].AppId,
      template_id: multipleSelection.value[0].OP_TemplateId,
      user_desc: multipleSelection.value[0].Desc,
      user_version: multipleSelection.value[0].SubmitVersion,
      ext_json: multipleSelection.value[0].ExtJSON,
      operator: store.getters.name || '',
      liteAPPId: multipleSelection.value[0]._id,
      operationDesc: `提交代码${multipleSelection.value[0].Desc}`,
    })
    if (res?.m === 1 && res?.d?.errno === 0) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.d?.message || '操作失败，请重试！')
    }
  } else if (item.type === 'submitAudit') {
    //提交审核
    if (multipleSelection.value?.length < 1) {
      ElMessage.error('请选择需要操作的数据')
      return
    }
    const res: any = await dySubmitAuditAPI({
      operator: store.getters.name || '',
      liteAPPId: multipleSelection.value[0]._id,
      operationDesc: `提交审核${multipleSelection.value[0].SubmitVersion}`,
      appId: multipleSelection.value[0].AppId,
      hostNames: ['toutiao', 'douyin'],
      auditNote: multipleSelection.value[0].Desc,
      auditWay: 0, //是否用上次失败的版本重新提审，不传或传0表示正常提审，传1表示用上次审核失败的版本重新提审​
    })
    if (res?.m === 1 && res?.d?.errno === 0) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.d?.message || '操作失败，请重试！')
    }
  } else if (item.type === 'revokeAudit') {
    //撤销审核
    if (multipleSelection.value?.length < 1) {
      ElMessage.error('请选择需要操作的数据')
      return
    }
    const res: any = await dyRevokeAuditAPI({
      appId: multipleSelection.value[0].AppId,
      operator: store.getters.name || '',
      liteAPPId: multipleSelection.value[0]._id,
      operationDesc: `撤销审核${multipleSelection.value[0].SubmitVersion}`,
    })
    if (res?.m === 1 && res?.d?.errno === 0) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.d?.message || '操作失败，请重试！')
    }
  } else if (item.type === 'releasePackage') {
    //提交发布
    if (multipleSelection.value?.length < 1) {
      ElMessage.error('请选择需要操作的数据')
      return
    }
    const res: any = await dyReleasePackageAPI({
      appId: multipleSelection.value[0].AppId,
      operator: store.getters.name || '',
      liteAPPId: multipleSelection.value[0]._id,
      operationDesc: `提交发布${multipleSelection.value[0].SubmitVersion}`,
    })
    if (res?.m === 1 && res?.d?.errno === 0) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.d?.message || '操作失败，请重试！')
    }
  } else if (item.type === 'revokePackage') {
    //版本回滚
    if (multipleSelection.value?.length < 1) {
      ElMessage.error('请选择需要操作的数据')
      return
    }
    const res: any = await dyrevokePackageAPI({
      appId: multipleSelection.value[0].AppId,
      operator: store.getters.name || '',
      liteAPPId: multipleSelection.value[0]._id,
      operationDesc: `版本回滚${multipleSelection.value[0].SubmitVersion}`,
    })
    if (res?.m === 1 && res?.d?.errno === 0) {
      ElMessage.success('操作成功,大概经过 3-5 分钟的时间，才会生效')
      getList()
    } else {
      ElMessage.error(res.d?.message || '操作失败，请重试！')
    }
  }
}
const operationBtnsHandler = async (type: any, data: any) => {
  if (type === 'code') {
    //体验码
    const res: any = await dyGetExperienceQRCodeAPI({ appId: data.AppId, version: 'latest', path: 'v/index/index' })
    if (res?.d?.errno) {
      //生成体验码
      ElMessage.error(res?.message || '体验码生成失败，请重试！')
    } else {
      qrcodedialogObj.value = {
        show: true,
        image: res,
      }
    }
  } else if (type === 'edit') {
    //编辑
    router.push({
      name: 'douyin-add',
      query: { pgtype: 'edit', id: data._id },
    })
  } else if (type === 'delete') {
    //删除
    ElMessageBox({
      title: '确定删除小程序',
      message: '删除后将无法恢复，是否继续？',
      type: 'warning',
      showCancelButton: true,
      center: true,
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        const res: any = await dyDeleteLiteAppAPI({ id: data._id })
        if (res?.m === 1 && res?.d) {
          ElMessage.success('删除成功')
          getList()
        } else {
          ElMessage.error(res?.d?.message || '删除失败，请重试')
        }
      }
    })
  } else if (type === 'history') {
    //操作历史
    const res: any = await dyGetOperationLogsAPI({ liteAPPId: data._id })
    if (res?.m === 1 && res?.d?.length) {
      res.d?.forEach((item: any) => {
        item.operationTime = dayjs(item.operationTime).format('YYYY-MM-DD HH:mm:ss')
      })
      operationDiaObj.value.data = res.d
      operationDiaObj.value.show = true
    } else {
      ElMessage.error(res?.d?.message || '获取失败，请重试')
    }
  }
}
const searchHander = () => {
  getList()
}
function replaceAmpInRefundeddd(data: any) {
  const result = {}
  for (const key in data) {
    result[key] = data[key].replace(/\\u0026/g, '&')
  }
  return result
}
</script>
<style lang="scss" scoped>
.tooltip-target {
  display: inline-block;
  max-width: 500px; /* 设置最大宽度 */
}
.diaimg {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}
</style>
