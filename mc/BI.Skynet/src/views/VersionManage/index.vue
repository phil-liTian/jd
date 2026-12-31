<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>版本管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex just_content">
          <div>
            <el-popover placement="left-start" title="" :width="source == 'ob' ? 450 : 700" trigger="hover">
              <template #reference>
                <el-button type="text">查看版本</el-button>
              </template>
              <template #default>
                <el-table :data="versionData" border style="width: 100%">
                  <el-table-column prop="version" label="版本号" width="210"> </el-table-column>
                  <el-table-column prop="environment" label="适用环境" width="140"> </el-table-column>
                  <el-table-column prop="projects" v-if="source != 'ob'" label="适用项目">
                    <template #default="scope">
                      <span v-if="scope.row.tag != 'skynet'">
                        {{ scope.row.projects.length == 0 ? '全部项目' : '指定项目（' + scope.row.projects.join(',') + ')' }}
                      </span>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" align="center" width="70">
                    <template #default="scope">
                      <el-icon style="color: #5f99ff" v-if="scope.row.tag != 'skynet'">
                        <Refresh @click="onRefreshCache(scope.row.tag)" />
                      </el-icon>
                    </template>
                  </el-table-column>
                </el-table>
              </template>
            </el-popover>
            <el-button type="text" @click="openLogDialog">版本日志</el-button>
          </div>
          <div class="btns">
            <el-button type="primary" round size="large" v-if="canCreateVersion && $commJS._point('version_manage')" @click="createVersion">发布</el-button>
            <el-button type="primary" round size="large" v-if="$commJS._point('version_manage')" @click="onResetData">操作重置</el-button>
          </div>
        </div>
        <div class="page-content">
          <el-table :data="tableData" :max-height="maxHeight" border style="width: 100%">
            <el-table-column prop="version" align="left" label="版本号" width="155">
              <template #default="scope">
                <span v-if="$commJS._point('version_manage')" @click="edit(scope.row)" style="color: #5f99ff !important; cursor: pointer">{{
                  scope.row.version
                }}</span>
                <span v-else>{{ scope.row.version }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="description" align="left" min-width="300" show-overflow-tooltip label="版本描述">
              <template #default="scope">
                <div style="word-wrap: break-word">{{ scope.row.description }}</div>
              </template>
            </el-table-column>
            <el-table-column prop="projects" label="适用项目" width="100">
              <template #default="scope">
                <span v-if="scope.row.projects.length == 0">全部项目</span>
                <span v-else>
                  指定项目
                  <el-popover ref="popoverRef" popper-class="partprojectpopper" trigger="click" :width="350">
                    <ul>
                      <li v-for="(item, index) in curpartproject" :key="index">{{ projectJson[item] || item }}</li>
                    </ul>
                    <template #reference>
                      <el-icon class="color_hign cursor_pointer">
                        <i class="iconfont icon-chakan" @click="configEnum(scope.row)"></i>
                      </el-icon>
                    </template>
                  </el-popover>
                </span>
              </template>
            </el-table-column>
            <el-table-column prop="state" align="left" label="发布状态" width="130">
              <template #default="scope">
                <span :style="{ color: stateColor(scope.row) }">{{ stateDesc(scope.row) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="createrName" align="left" label="创建人" width="140"> </el-table-column>
            <el-table-column prop="updaterName" align="left" label="更新人" width="140"> </el-table-column>
            <el-table-column prop="publishTime" align="left" label="创建时间" width="160"> </el-table-column>
            <el-table-column fixed="right" align="left" label="操作" :width="270">
              <template #default="scope">
                <el-button type="text" v-if="scope.row.canOnline" @click="openOnlineDialog(scope.row.version)"> 上线</el-button>
                <el-button type="text" v-if="scope.row.canOnline" @click="onInvalidate(scope.row.version)"> 作废</el-button>
                <el-button
                  type="text"
                  :class="scope.row.version == preVersion ? 'disabledBtn ' : ''"
                  v-if="scope.row.canRollbackPre"
                  @click="onRollback(scope.row.version, 'pre')"
                  >预发回滚</el-button
                >
                <el-button
                  type="text"
                  :class="scope.row.version == prodVersion ? 'disabledBtn ' : ''"
                  v-if="scope.row.canRollbackProd"
                  @click="onRollback(scope.row.version, 'prod')"
                  >正式回滚</el-button
                >
                <el-button type="text" v-if="scope.row.canSwithData && scope.row.version != dataVersion" @click="onSwitchData(scope.row.version)"
                  >数据切换</el-button
                >
                <el-button type="text" v-if="scope.row.canDelete && !scope.row.isDelete" @click="deleteV(scope.row.version)"> 删除</el-button>
                <el-button type="text" @click="openDialog(scope.row)"> 详情</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, "
            :total="page.total">
          </el-pagination>
        </div>
      </div>
      <el-drawer v-model="drawer" direction="rtl" @close="cancel" :destroy-on-close="true">
        <template #header>
          <el-text class="drawer-title">{{ frommodel.version == 0 ? '新建版本' : '编辑版本' }}</el-text>
        </template>
        <div class="drawer-main">
          <span class="desc_label">版本描述 </span>
          <el-input
            v-model="frommodel.description"
            maxlength="300"
            type="textarea"
            :autosize="{ minRows: 4 }"
            placeholder="300字以内"
            autocomplete="off"
            @blur="inputBlur" />
          <div class="desc_error" :style="{ display: descIsEmpty ? 'block' : 'none' }">请输入版本描述</div>
        </div>
        <div class="footbtns">
          <el-button class="cancel" round @click="cancel">取消</el-button>
          <el-button type="primary" round @click="submit()">保存</el-button>
        </div>
      </el-drawer>
      <el-dialog class="detail" :destroy-on-close="true" :before-close="closeOnlineDialog" v-model="onlineDialogVisible" size="tiny" width="50%">
        <template #header>
          <el-text class="drawer-title">请选择上线项目</el-text>
        </template>
        <div class="versionbox">
          <el-radio-group v-model="versionScope" @change="changeVersionScope">
            <el-radio label="all">所有项目</el-radio>
            <div v-if="source == 'bi'" class="partradio">
              <el-radio label="part">指定项目</el-radio>
              <div v-if="versionScope === 'part'" class="partProject">
                <ul v-if="customizedProjects && customizedProjects.length > 0">
                  <li v-for="(item, index) in customizedProjects" :key="index">
                    {{ projectJson[item] }}
                    <span><b @click="delproject(index)">删除</b></span>
                  </li>
                </ul>
                <div class="addproject" v-if="customizedProjects.length < 5">
                  <el-autocomplete
                    v-model="projectValue"
                    :key="projectkey"
                    :fetch-suggestions="inputProject"
                    class="inline-input w-50"
                    placeholder="请输入项目名称或ID"
                    @select="projectSelect" />
                </div>
              </div>
            </div>
            <div v-else class="partradio">
              <el-radio label="part">指定项目</el-radio>
              <div v-if="versionScope === 'part'" class="partProject">
                <ul v-if="customizedProjects && customizedProjects.length > 0">
                  <li v-for="(item, index) in customizedProjects" :key="index">
                    {{ item }}
                    <span><b @click="delproject(index)">删除</b></span>
                  </li>
                </ul>
                <div class="addproject" v-if="customizedProjects.length < 5">
                  <el-input
                    v-model="projectValue"
                    maxlength="50"
                    clearable
                    @input="correctProjectID(idx)"
                    @keyup.enter="projectSelect"
                    placeholder="请输入项目ID"
                    autocomplete="off" />
                </div>
              </div>
            </div>
          </el-radio-group>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button class="cancel" round @click="closeOnlineDialog">取消</el-button>
            <el-button type="primary" round @click="online()">保存</el-button>
          </span>
        </template>
      </el-dialog>
      <DetailDialog v-if="dialogVisible" :version="showVersion" @close="closeDialog" @reload="reload"></DetailDialog>
      <VersionLog :key="logDialogKey" v-if="logDialogVisible"></VersionLog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { defineComponent, reactive, unref, ref, computed, onMounted } from 'vue'
import DetailDialog from './updateDetail.vue'
import VersionLog from './logs.vue'
import { fa } from 'node_modules/element-plus/es/locale'
import { getProjects } from '@/api/eventfield'
import { getList, update, getLastVersion, rollback, switchData, publish, invalidate, deleteVersion, refreshCache, getBadges } from '@/api/version'
import commJS from '@/scripts/common'

let versionData = ref([] as any)
let loading = ref(false)
let loadingText = ref('')
let preVersion = ref('')
let prodVersion = ref('')
let dataVersion = ref('')
let canCreateVersion = ref(false)
let descIsEmpty = ref(false)
let drawer = ref(false)
let maxHeight = ref(0)
let totalData = reactive([{}])
let tableData = reactive([{}])
let dialogVisible = ref(false)
let logDialogVisible = ref(false)
let logDialogKey = ref(0)
let showVersion = ref('')
let page = reactive({
  sizes: [10, 20, 30, 50, 100],
  size: 0,
  index: 1,
  total: 0,
})
const route = useRoute()
let source = route.params.source || 'bi'
let showProjectList = ref([])
let projectJson: any = ref({})
const getProjectsList = async () => {
  if (source != 'bi') return
  const vprojectres: any = await getProjects()
  showProjectList.value = vprojectres.map((x: any) => {
    return {
      value: `${x.name}(${x.projectID})`,
      link: x.projectID,
    }
  })
  vprojectres.forEach((x: any) => {
    projectJson.value[x.projectID] = `${x.name}(${x.projectID})`
  })
}

const popoverRef = ref()
let curpartproject = ref()
const configEnum = (row: any) => {
  unref(popoverRef).popperRef?.delayHide?.()
  curpartproject.value = row.projects
}
const defaultModel = { version: '', description: '' }
const frommodel = reactive(Object.assign({}, defaultModel))

const versionScope = ref('all')
const onlineDialogVisible = ref(false)
const selectVersion = ref('')
const customizedProjects = ref([] as any)
const projectValue = ref('')
const projectkey = ref(1)
const openOnlineDialog = (version: string) => {
  selectVersion.value = version
  if (source != 'ob') {
    let matched: any = totalData.find((x: any) => x.version == version)
    if (matched.projects && matched.projects.length > 0) {
      customizedProjects.value = matched.projects.map((x: any) => Number(x))
      versionScope.value = 'part'
    }
    onlineDialogVisible.value = true
  } else {
    online()
  }
}
const closeOnlineDialog = () => {
  selectVersion.value = ''
  onlineDialogVisible.value = false
  versionScope.value = 'all'
  customizedProjects.value = []
}
interface RestaurantItem {
  value: string
  link: number
}
const delproject = (idx: any) => {
  customizedProjects.value.splice(idx, 1)
}
const inputProject = (queryString: string, cb: any) => {
  const results = showProjectList.value.filter(createFilter(queryString))
  cb(results)
}
const createFilter = (queryString: string) => {
  return (restaurant: RestaurantItem) => {
    return restaurant.value.includes(queryString) && !customizedProjects.value.includes(restaurant.link)
  }
}
const changeVersionScope = () => {
  if (versionScope.value == 'all') {
    customizedProjects.value = []
  }
}
let correctProjectID = (idx: any) => {
  if (projectValue.value) {
    projectValue.value = projectValue.value.toString().replace(/[^\d]/g, '')
  }
}
const projectSelect = (item: RestaurantItem) => {
  if (source == 'bi') {
    customizedProjects.value.push(item.link)
  } else {
    if (projectValue.value) {
      let projectID = Number(projectValue.value)
      if (!customizedProjects.value.includes(projectID)) {
        customizedProjects.value.push(projectID)
      }
    }
  }
  projectValue.value = ''
  projectkey.value++
}
const openLogDialog = () => {
  logDialogVisible.value = true
  logDialogKey.value += 1
}
const online = async () => {
  if (versionScope.value === 'part' && (!customizedProjects.value || customizedProjects.value.length == 0)) {
    ElMessage.info('请选择指定项目')
    return
  }
  try {
    loading.value = true
    loadingText.value = '版本正在发布中，请稍后~'
    await publish({ version: selectVersion.value, versionMode: 'PROD', projects: customizedProjects.value || [] })
    loading.value = false
    loadingText.value = ''
    await getVersion()
    closeOnlineDialog()
    getdata()
    ElMessage.success('上线成功')
  } catch (error) {
    loading.value = false
    loadingText.value = ''
  }
}
const stateDesc = (row: any) => {
  let state = row.state
  if (state == 0) {
    return '待发布'
  }
  if (state == 1) {
    return '待上线'
  }
  if (state == 2) {
    if (row.projects && row.projects.length > 0) return '已上线部分项目'
    return '已上线'
  }
  if (state == 3) {
    return '已作废'
  }
}

const stateColor = (row: any) => {
  let state = row.state
  if (state == 1) {
    return '#DD4A3A'
  }
  if (state == 2) {
    if (row.projects && row.projects.length > 0) return '#5F99FF'
    return '#00BC8F'
  }
}

const createVersion = async () => {
  let res = (await getBadges()) as any
  if (res.every((x: any) => x.count == 0)) {
    ElMessage.info('暂无更新')
    return
  }
  dialogVisible.value = true
  showVersion.value = ''
}

const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = commJS._point('version_manage') ? height - 270 : height - 240
}

const handlePaging = () => {
  let data = totalData.slice((page.index - 1) * page.size, page.index * page.size)
  tableData.splice(0)
  tableData.push(...data)
}

const handleSizeChange = (size: number) => {
  page.size = size
  page.index = 1
  handlePaging()
}

const handleCurrentChange = (index: number) => {
  page.index = index
  handlePaging()
}

const getdata = async () => {
  let res = (await getList()) as any
  canCreateVersion.value = res.every((x: any) => x.state != 0)
  let i = 0
  res.forEach((element: any) => {
    if ((!element.isDelete && element.state == 1) || (!element.isDelete && element.state == 2 && element.projects && element.projects.length > 0)) {
      i -= 1
    }

    element.canRollbackPre = false
    element.canRollbackProd = false
    element.canOnline = false
    element.projects = element.projects && element.projects.length > 0 ? element.projects.split(',') : []
    if (commJS._point('version_manage')) {
      element.canDelete = i >= 5 && !element.isDelete
      element.canSwithData = false
      if (!element.isDelete && element.state != 3) {
        element.canSwithData = (element.state == 1 || element.state == 2) && !element.version.includes(dataVersion.value)
        element.canOnline = element.state == 1 || (element.state == 2 && element.projects.length > 0)
        element.canRollbackPre = (element.state == 1 || element.state == 2) && !preVersion.value.includes(element.version)
        element.canRollbackProd = element.state == 2 && element.projects.length == 0 && !prodVersion.value.includes(element.version) && !customizedVersion.value
        i++
      }
    }
  })
  totalData.splice(0)
  totalData.push(...res)
  page.total = totalData.length
  page.index = 1
  handlePaging()
}

const cancel = () => {
  Object.assign(frommodel, defaultModel)
  drawer.value = false
  descIsEmpty.value = false
}

const submit = async () => {
  inputBlur()
  if (descIsEmpty.value) {
    return
  }
  if (frommodel.version) {
    await update(frommodel)
  }
  drawer.value = false
  ElMessage.success('保存成功')
  getdata()
}

const edit = (model: any) => {
  drawer.value = true
  Object.assign(frommodel, model)
}

const inputBlur = () => {
  if (!frommodel.description || frommodel.description.trim().length == 0) {
    descIsEmpty.value = true
  } else {
    descIsEmpty.value = false
  }
}

const openDialog = (item: any) => {
  showVersion.value = item.version as any
  dialogVisible.value = true
}

const closeDialog = () => {
  dialogVisible.value = false
  showVersion.value = ''
}

const customizedVersion = ref('')
const getVersion = async () => {
  let res = (await getLastVersion()) as any

  customizedVersion.value = ''
  prodVersion.value = res.productVersion?.commonVersion
  preVersion.value = res.preVersion?.commonVersion
  dataVersion.value = res.skynetVersion
  versionData.value = []
  if (res.productVersion) {
    versionData.value.push({
      tag: 'metacat_prod_common',
      environment: 'metacat正式环境',
      projects: [],
      versionMode: 'Prod',
      version: res.productVersion.commonVersion,
    })
    if (res.productVersion.customizedVersion) {
      customizedVersion.value = res.productVersion.customizedVersion
      versionData.value.push({
        tag: 'metacat_prod_custom',
        environment: 'metacat正式环境',
        projects: res.productVersion.customizedProjects,
        versionMode: 'Prod',
        version: res.productVersion.customizedVersion,
      })
    }
  }
  if (res.preVersion) {
    versionData.value.push({
      tag: 'metacat_pre_custom',
      environment: 'metacat预发环境',
      projects: [],
      versionMode: 'Pre',
      version: res.preVersion.commonVersion,
    })
  }
  versionData.value.push({
    tag: 'skynet',
    environment: 'skynet元数据管理',
    projects: [],
    version: res.skynetVersion,
  })
}

const onInvalidate = async (version: string, versionMode: string) => {
  ElMessageBox.confirm('确认作废该版本？', { roundButton: true })
    .then(async () => {
      ElMessageBox.prompt('作废原因', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputType: 'textarea',
        customClass: 'custom_box',
        inputPlaceholder: '200字以内，必填',
        roundButton: true,
        inputValidator: (value: any) => inputValidator(value, '请输入作废原因'),
      })
        .then(async ({ value }) => {
          loading.value = true
          await invalidate({ version: version, description: value, remark: value })
          loading.value = false
          loadingText.value = ''
          await getVersion()
          getdata()
          ElMessage.success('版本已作废')
        })
        .catch(() => {
          loading.value = false
          loadingText.value = ''
        })
    })
    .catch(() => {
      loading.value = false
      loadingText.value = ''
    })
}

const deleteV = async (version: string) => {
  loading.value = true
  await deleteVersion({ version })
  loading.value = false
  ElMessage.success('删除成功')
  getdata()
}

const onRefreshCache = async (tag: string) => {
  if (tag == 'metacat_prod_common') {
    await refreshCache('prod', true)
  } else if (tag == 'metacat_prod_custom') {
    await refreshCache('prod', false)
  } else if (tag == 'metacat_pre_custom') {
    await refreshCache('pre', true)
  }
  await getVersion()
  ElMessage.success('元数据缓存已刷新')
}

function inputValidator(value: string, errormsg: string): string | boolean {
  if (!value || value.trim().length == 0 || value.length > 200) return errormsg || '200字以内，必填'
  return true
}
const onRollback = async (version: string, versionMode: string) => {
  ElMessageBox.confirm('确认回滚至当前版本？', { roundButton: true })
    .then(async () => {
      ElMessageBox.prompt('回滚原因', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputType: 'textarea',
        customClass: 'custom_box',
        inputPlaceholder: '200字以内，必填',
        roundButton: true,
        inputValidator: (value: any) => inputValidator(value, '请输入回滚原因'),
      })
        .then(async ({ value }) => {
          loading.value = true
          await rollback({ version, versionMode, description: value, remark: value })
          ElMessage.success('版本回滚成功')
          loading.value = false
          await getVersion()
          getdata()
        })
        .catch(() => {
          loading.value = false
          loadingText.value = ''
        })
    })
    .catch(() => {
      loading.value = false
      loadingText.value = ''
    })
}

const onSwitchData = async (version: string, env: string) => {
  ElMessageBox.confirm('确认切换至版本数据？', { roundButton: true })
    .then(async () => {
      ElMessageBox.prompt('切换原因', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputType: 'textarea',
        customClass: 'custom_box',
        inputPlaceholder: '200字以内，必填',
        roundButton: true,
        inputValidator: (value: any) => inputValidator(value, '请输入切换原因'),
      })
        .then(async ({ value }) => {
          loading.value = true
          loadingText.value = '数据正在切换中，请稍后~'
          await switchData({ version, env, description: value, remark: value })
          ElMessage.success('数据切换成功')
          loadingText.value = ''
          loading.value = false
          await getVersion()
          getdata()
        })
        .catch(() => {
          loading.value = false
          loadingText.value = ''
        })
    })
    .catch(() => {})
}

const onResetData = async () => {
  ElMessageBox.confirm('确认要重置操作吗？', { roundButton: true })
    .then(async () => {
      ElMessageBox.prompt('重置原因', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputType: 'textarea',
        customClass: 'custom_box',
        inputPlaceholder: '200字以内，必填',
        roundButton: true,
        inputValidator: (value: any) => inputValidator(value, '请输入重置原因'),
        roundButton: true,
      })
        .then(async ({ value }) => {
          loading.value = true
          loadingText.value = '操作正在重置中，请稍后~'
          await switchData({ version: dataVersion.value, description: value, remark: value })
          ElMessage.success('操作重置成功')
          loading.value = false
          await getVersion()
          getdata()
        })
        .catch(() => {
          loading.value = false
          loadingText.value = ''
        })
    })
    .catch(() => {
      loading.value = false
      loadingText.value = ''
    })
}

const reload = () => {
  getVersion()
  getdata()
}

onMounted(async () => {
  totalData.splice(0)
  tableData.splice(0)
  page.size = page.sizes[0]
  await getVersion()
  await getdata()
  getProjectsList()
  setTimeout(() => {
    getMaxHeight()
  }, 100)
  window.onresize = () => {
    getMaxHeight()
  }
})
</script>
<style scoped lang="scss">
.btn_foot {
  margin-top: 20px;
}
.el-radios {
  display: inline-block;
}
.page-main .page-content {
  height: calc(100% - 138px);
}
.pageitem {
  .page-main {
    height: 100%;
    padding: 15px;
    .just_content {
      justify-content: space-between;
    }
    .disabledBtn {
      color: #beb8b0 !important;
    }
  }
  .page-top {
    .refresh-icon {
      display: inline-block;
      position: absolute;
      top: 19px;
      font-size: 16px;
    }
  }
  .icon {
    margin-left: 6px;
    cursor: pointer;
    color: #5f99ff;
  }
  .desc_label {
    display: inline-block;
    margin-bottom: 5px;
  }
  .desc_error {
    color: #f56c6c;
    font-size: 12px;
    line-height: 1;
    padding-top: 5px;
    display: none;
  }
}
</style>
<style lang="scss" scoped>
.versionbox {
  .el-radio-group {
    display: block;
    .el-radio {
      display: block;
      line-height: 32px;
    }
    .partradio {
      display: flex;
    }
  }
}
.addproject {
  display: flex;
  width: 199px;
  .el-button {
    margin-left: 8px;
  }
}
.partProject {
  width: calc(100% - 120px);
  ul {
    margin-top: 5px;
    margin-bottom: 10px;
    display: flex;
    flex-wrap: wrap;
    li {
      min-width: 40px;
      text-align: center;
      border-radius: 20px;
      padding: 0 8px;
      background: #ededed;
      border: 1px solid #e8ecf6;
      margin-right: 5px;
      margin-bottom: 5px;
      position: relative;
      height: 32px;
      line-height: 32px;
      span {
        display: none;
        width: 100%;
        height: 100%;
        border-radius: 20px;
        background: #ccc;
        position: absolute;
        left: 0;
        top: 0;
        text-align: center;
        b {
          font-weight: normal;
          color: #fff;
          cursor: pointer;
          &:hover {
            color: #5f99ff;
          }
        }
      }
      &:hover {
        span {
          display: block;
        }
      }
    }
  }
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
<style lang="scss">
.custom_box {
  .el-message-box__input {
    .el-textarea {
      .el-textarea__inner {
        padding-bottom: 100px !important;
        height: 100px !important;
      }
    }
  }
}
.version-text {
  margin-right: 25px;
  line-height: 32px;
  display: flex;
  align-items: center;
  span {
    font-size: 14px;
    margin-left: 5px;
    text-align: right;
  }
}
</style>
