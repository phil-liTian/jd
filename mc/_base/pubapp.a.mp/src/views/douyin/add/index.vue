<template>
  <el-container style="background: #fff">
    <el-main>
      <h1>{{ pgtype === 'add' ? '新增' : '编辑' }}小程序</h1>
      <el-form label-width="150">
        <el-form-item label-width="0">
          <h3>基础信息</h3>
          <el-divider style="margin: 0" />
        </el-form-item>
        <el-form-item label="选择小程序:" prop="choose">
          <el-button type="primary" @click="btnshandler('appChoose')">选择</el-button>
        </el-form-item>
        <el-form-item>
          <el-table style="width: 1000px" center :data="formHeaders.appData" stripe>
            <el-table-column width="80" label="ID" property="id" />
            <el-table-column width="180" label="小程序ID" property="appId" />
            <el-table-column width="180" label="小程序名称" property="appId" />
            <el-table-column label="小程序授权项目" property="mallIds">
              <template v-slot="scope">
                <el-text type="primary"> {{ scope.row.mallIds?.length ? scope.row.mallIds.join(',') : '' }}</el-text>
              </template>
            </el-table-column>
            <el-table-column width="180" label="更新时间" property="updateTime" />
            <el-table-column label="提交人" property="updator" />
            <!-- <el-table-column label="是否标准" property="Id" /> -->
          </el-table>
        </el-form-item>
        <el-form-item label="小程序名称:" prop="liteName">
          <el-input style="width: 800px" :disabled="true" v-model="formHeaders.appName">
            <template #append><el-button type="primary" :icon="Refresh" @click="hanlderAPPNamerefresh">获取最新名称</el-button></template>
          </el-input>
        </el-form-item>
        <el-form-item label="绑定项目:">
          <el-select filterable style="width: 800px" collapse-tags-tooltip multiple v-model="formHeaders.appData[0].MallIds" placeholder="请选择绑定项目">
            <el-option v-for="(item, index) in mallList" :key="index" :value="item.id" :label="item.nameN"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-text type="danger" link>绑定项目影响对应项目是否能查询出来当前小程序,只修改绑定项目并不会影响小程序的状态 </el-text>
        </el-form-item>
        <el-form-item label-width="0">
          <h3>配置文件信息</h3>
          <el-divider style="margin: 0" />
        </el-form-item>
        <el-form-item label="选择模板:" prop="choose">
          <el-button type="primary" @click="btnshandler('templateChoose')">选择</el-button>
        </el-form-item>
        <el-form-item>
          <el-table center :data="formHeaders.templateData" stripe>
            <el-table-column label="模板ID" property="id" />
            <el-table-column label="版本号" property="SubmitVersion" />
            <el-table-column label="描述" property="Desc" />
            <el-table-column label="配置ID" property="ConfigID" />
            <el-table-column label="开放平台模板ID" property="OP_TemplateID" />
          </el-table>
        </el-form-item>
        <el-form-item label="文件ID:" prop="choose">
          <el-button link></el-button>
        </el-form-item>
        <el-form-item label="描述:" prop="choose">
          <el-text link>包含小程序基本配置项</el-text>
        </el-form-item>
        <el-form-item label="配置:" prop="choose">
          <el-text type="danger" link>（一旦设置就固定，除非小程序重新发布！除非明确需要修改，否则下列配置项不用填写！） </el-text>
        </el-form-item>
        <el-form-item label="项目ID:" prop="MallId">
          <el-input style="width: 800px" v-model="formHeaders.MallId" placeholder="请输入项目ID"> </el-input>
        </el-form-item>
        <el-form-item label="是否集团:" prop="isGroup">
          <el-checkbox v-model="formHeaders.isGroup"></el-checkbox>
        </el-form-item>
        <el-form-item label="积分显示文本:" prop="jifen">
          <el-input style="width: 800px" v-model="formHeaders.jifen" placeholder="请输入"> </el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="btnshandler('add')">{{ pgtype === 'add' ? '新增' : '保存修改' }}</el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
  <el-dialog title="开放平台小程序列表" v-model="dialogObj.showApp" center style="width: 80%">
    <el-form>
      <el-form-item label="MallId:">
        <el-input style="width: 400px" v-model="dialogObj.mallId" type="number" placeholder="请输入项目ID"></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="btnshandler('search')" :icon="Search">查询</el-button>
      </el-form-item>
      <el-form-item>
        <el-radio-group v-model="selectedId" style="width: 100%">
          <el-table center :data="tableData.data" stripe>
            <el-table-column width="80" label="选择">
              <template v-slot="scope">
                <el-radio :value="scope.row.id"></el-radio>
              </template>
            </el-table-column>
            <el-table-column width="80" label="ID" property="id" />
            <el-table-column label="小程序ID" property="appId" />
            <!-- <el-table-column label="小程序名称" property="appId" /> -->
            <el-table-column label="小程序授权项目" property="mallIds">
              <template v-slot="scope">
                <el-text type="primary"> {{ scope.row.mallIds?.length ? scope.row.mallIds.join(',') : '' }}</el-text>
              </template>
            </el-table-column>
            <el-table-column label="更新时间" property="updateTime" />
            <el-table-column label="提交人" property="updator" />
          </el-table>
        </el-radio-group>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.showApp = false">关闭</el-button>
      <el-button type="primary" @click="btnshandler('save')">保存</el-button>
    </template>
  </el-dialog>
  <el-dialog title="模板列表" v-model="dialogObj.showTemplate" center style="width: 80%">
    <el-form>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="版本号:">
            <el-input style="width: 400px" v-model="dialogObj.configForm.version" type="number" placeholder="请输入版本号"></el-input>
          </el-form-item>
        </el-col>
        <!-- <el-col :span="8">
            <el-form-item>
              <el-checkbox v-model="dialogObj.configForm.isNormal"></el-checkbox>
            </el-form-item>
          </el-col> -->
      </el-row>
      <el-form-item>
        <el-button type="primary" :icon="Search">查询</el-button>
      </el-form-item>
      <el-form-item>
        <el-radio-group v-model="selectedId" style="width: 100%">
          <el-table center :data="tableData.data" stripe>
            <el-table-column label="选择">
              <template v-slot="scope">
                <el-radio :value="scope.row.id"></el-radio>
              </template>
            </el-table-column>
            <el-table-column label="模板ID" property="id" />
            <el-table-column label="版本号" property="Version" />
            <el-table-column label="是否标准" property="VersionType">
              <template v-slot="scope">
                {{ versionTypeObj[scope.row.VersionType] }}
              </template>
            </el-table-column>
            <el-table-column label="描述" property="Desc" show-overflow-tooltip>
              <template v-slot="scope">
                <el-button type="primary" link>{{ scope.row.Desc }}</el-button>
              </template>
            </el-table-column>
            <el-table-column label="配置ID" property="ConfigID" />
            <el-table-column label="开放平台模板ID" property="OP_TemplateID" />
          </el-table>
        </el-radio-group>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.showTemplate = false">关闭</el-button>
      <el-button type="primary" @click="btnshandler('save')">保存</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import store from '@/store'
import { Search, Download, Refresh } from '@element-plus/icons-vue'
const route = useRoute()
const router = useRouter()
const selectedId = ref(0)
const pgtype = ref(route.query.pgtype || 'add') //edit add
const versionTypeObj = ref<any>({
  1: '标准版',
  2: '定制版',
})
const dialogObj = ref<any>({
  showApp: false,
  showTemplate: false,
  mallId: '',
  configForm: {
    version: '',
    isNormal: true,
  },
  type: 'app', //app  config
})
const formHeaders = ref<any>({
  appName: '',
  MallId: '',
  jifen: '积分',
  appData: [{ MallIds: [] }],
  templateData: [],
  isGroup: false,
  pageIndex: 1,
  pageSize: 10,
})
const mallList = ref<any>()
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
})
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {}

async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.d?.bizCode === 1 && res?.d?.data) {
    mallList.value = res.d.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
    }))
    // mallList.value.unshift({ nameN: '全部', id: '0' })
  }
}
onMounted(() => {
  if (pgtype.value === 'edit') {
    getDetailById()
  }
  getMallList()
})
const getDetailById = async () => {
  const res: any = await dyGetLiteAppDetailByIdAPI({ id: route.query.id })
  if (res?.m === 1 && res?.d) {
    formHeaders.value.appName = res.d.AppName || ''
    formHeaders.value.jifen = res.d.jifen || '积分'
    formHeaders.value.appData = [
      { id: res.d.AppDataId, appId: res.d.AppId, MallIds: res.d.MallIds, updateTime: res.d.AppUpdateTime, updator: res.d.AppUpdator },
    ]
    formHeaders.value.templateData = [
      {
        id: res.d.TemplateDataId,
        SubmitVersion: res.d.SubmitVersion,
        Desc: res.d.Desc,
        ConfigID: res.d.ConfigId,
        OP_TemplateID: res.d.OP_TemplateId,
        ExtJSON: res.d.ExtJSON,
        VersionType: res.d.VersionType,
      },
    ]
  }
}
const getTemplateList = async () => {
  const res: any = await dyGetTemplateListAPI({ version: '', desc: '', pageIndex: formHeaders.value.pageIndex, pageSize: formHeaders.value.pageSize })
  if (res?.m === 1 && res?.d?.data?.length) {
    res.d.data.forEach((item: any) => {
      item.SubmitVersion = item.Version
    })
    tableData.value = res.d
  }
}
const getConfigList = async () => {
  const res: any = await getConfigFileListAPI({
    PageIndex: 1,
    createTime: '',
    LastUpdateTime: '',
    Desc: '',
  })
  if (res?.m === 1) {
    tableData.value.data = res.d
    dialogObj.value.showApp = true
    dialogObj.value.type = 'config'
  }
  console.log('获取了配置文件列表', res)
}
//获取所有授权的小程序列表
const getMiniAppAuthList = async () => {
  const res: any = await dyGetMiniAppAuthAllListAPI({})
  if (res.m === 1) {
    tableData.value.data = res.d.d
    dialogObj.value.showApp = true
    dialogObj.value.type = 'app'
  } else {
    ElMessage.error(res?.msg || '获取开放平台小程序失败，请重试！')
  }
  console.log(res, 'getMiniAppAuthList')
}
const btnshandler = async (type: string) => {
  if (type === 'appChoose') {
    getMiniAppAuthList()
  } else if (type === 'templateChoose') {
    //获取模板列表
    getTemplateList()
    dialogObj.value.showTemplate = true
    dialogObj.value.type = 'template'
  } else if (type === 'save') {
    if (dialogObj.value.type === 'app') {
      //保存选择的小程序
      const chooseappdata = tableData.value.data.filter((item: any) => item.id === selectedId.value)
      if (chooseappdata?.length < 1) {
        ElMessage.error('请选择小程序')
        return
      }
      formHeaders.value.appData = chooseappdata
      // formHeaders.value.appName = dialogObj.value.appData[0].appName
      // formHeaders.value.mallId = dialogObj.value.appData[0].mallId
      dialogObj.value.showApp = false
      getMiniAppInfo() //获取小程序名称
    } else if (dialogObj.value.type === 'template') {
      //保存选择的模板
      const choosetemplateData = tableData.value.data.filter((item: any) => item.id === selectedId.value)
      if (choosetemplateData?.length < 1) {
        ElMessage.error('请选择小程序')
        return
      }
      formHeaders.value.templateData = choosetemplateData
      dialogObj.value.showTemplate = false
    }
  } else if (type === 'add') {
    //新增小程序
    if (formHeaders.value.appData?.length < 1) {
      ElMessage.error('请选择小程序')
      return
    }
    if (formHeaders.value.templateData?.length < 1) {
      ElMessage.error('请选择模板')
      return
    }
    let extmallId = formHeaders.value.appData[0].MallIds[0]
    // if (formHeaders.value.isGroup && formHeaders.value.MallId == '') {
    //   ElMessage.error('输入集团小程序对应的MallId')
    //   return
    // } else {
    //   extmallId = formHeaders.value.MallId
    // }
    let extjson = JSON.parse(formHeaders.value.templateData[0].ExtJSON)
    extjson = {
      extEnable: true,
      extAppid: formHeaders.value.appData[0].appId,
      directCommit: false,
      ext: {
        mallId: extmallId,
        appId: formHeaders.value.appData[0].appId,
        appName: formHeaders.value.appName,
        appVersion: '1.0.0',
        jifen: formHeaders.value.jifen,
        currentVersion: '1.0.0',
      },
    }
    extjson = JSON.stringify(extjson)
    const postdata = {
      AppDataId: formHeaders.value.appData[0].id,
      TemplateDataId: formHeaders.value.templateData[0].id,
      OP_TemplateId: formHeaders.value.templateData[0].OP_TemplateID,
      IsvAppId: formHeaders.value.appData[0].isvAppId,
      AppId: formHeaders.value.appData[0].appId,
      AppUpdateTime: formHeaders.value.appData[0].updateTime,
      AppUpdator: formHeaders.value.appData[0].updator,
      MallIds: formHeaders.value.appData[0].MallIds,
      MallName: formHeaders.value.MallName,
      ExtJSON: extjson,
      VersionType: formHeaders.value.templateData[0].VersionType,
      Desc: formHeaders.value.templateData[0].Desc,
      ConfigId: formHeaders.value.templateData[0].ConfigID,
      SubmitVersion: formHeaders.value.templateData[0].SubmitVersion,
      IsNormal: formHeaders.value.templateData[0].VersionType,
      AppName: formHeaders.value.appName,
      IsGroup: formHeaders.value.isGroup,
      jifen: formHeaders.value.jifen,
      operator: store.getters.name,
    }
    let res: any = null
    if (pgtype.value === 'edit') {
      res = await dyGetLiteAppEditAPI({ ...postdata, id: route.query.id })
    } else {
      res = await dyAddLiteAppAPI(postdata)
    }
    if (res?.m === 1 && res?.d) {
      ElMessage.success('操作成功')
      router.push({
        name: 'douyin-list',
      })
    } else {
      ElMessage.error(res?.e || '操作失败，请重试！')
    }
  } else if (type === 'search') {
    getMiniAppAuthList()
  }
}
const getMiniAppInfo = async () => {
  const res: any = await dyGetMiniAppInfoAPI({ appId: formHeaders.value.appData[0].appId })
  if (res.d?.errno === 0 && res?.d?.data) {
    formHeaders.value.appName = res.d.data.app_name
  } else {
    ElMessage.error(res.d.message || '请求失败')
  }
}
const hanlderAPPNamerefresh = () => {
  getMiniAppInfo()
}
</script>
<style lang="scss" scoped>
.codeimg {
  width: 200px;
  height: 200px;
}
</style>
