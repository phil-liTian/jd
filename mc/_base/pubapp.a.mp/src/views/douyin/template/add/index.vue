<template>
  <el-container style="background: #fff">
    <el-header>小程序{{ pgtype === 'add' ? '新增' : '编辑' }}模板</el-header>
    <el-main>
      <el-form label-width="150" :rules="formRules" ref="ruleFormRef" :model="formHeaders">
        <el-form-item label="描述：" prop="Desc">
          <el-input style="width: 300px" placeholder="请填写描述" v-model="formHeaders.Desc"></el-input>
        </el-form-item>
        <el-form-item label="是否标准：" prop="VersionType">
          <el-select style="width: 300px" v-model="formHeaders.VersionType" placeholder="请选择">
            <el-option :value="1" label="是"></el-option>
            <el-option :value="0" label="否"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="开放平台模板：" prop="templateObj">
          <el-button type="primary" @click="chooseHandler('template')">选择</el-button>
        </el-form-item>
        <el-form-item>
          <el-table center :data="formHeaders.templateObj" stripe>
            <el-table-column label="模板ID" width="180" property="template_id" />
            <el-table-column label="版本号" width="180" property="user_version" />
            <el-table-column label="描述" width="180" property="user_desc" :show-overflow-tooltip="true">
              <template v-slot="scope">
                <el-button link type="primary">{{ scope.row.user_desc }}</el-button>
              </template>
            </el-table-column>
            <el-table-column label="创建时间" width="180" property="create_time" />
          </el-table>
        </el-form-item>
        <el-form-item label="配置文件：" prop="configObj">
          <el-button type="primary" @click="chooseHandler('config')">选择</el-button>
        </el-form-item>
        <el-form-item>
          <el-table center :data="formHeaders.configObj" stripe>
            <el-table-column label="配置文件ID" width="200" property="ConfigID" />
            <el-table-column label="描述" show-overflow-tooltip width="180" property="Desc" />
            <el-table-column label="扩展json" width="300" property="Id">
              <template v-slot="scope">
                <el-tooltip effect="dark">
                  <template #content>
                    <div style="width: 800px">{{ scope.row.ExtJson }}</div>
                  </template>
                  <el-button type="primary" link>{{ scope.row.ExtJson }}</el-button>
                </el-tooltip>
              </template>
            </el-table-column>
            <!-- <el-table-column label="参数" width="180" property="Id" /> -->
            <el-table-column label="更新时间" width="180" property="LastUpdateTime" />
          </el-table>
        </el-form-item>
        <el-form-item label="版本介绍：" prop="Introduce">
          <el-input v-model="formHeaders.Introduce" style="width: 300px" :rows="5" type="textarea" placeholder="请输入版本简介"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="saveTemplateHandler(ruleFormRef)">保存</el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
  <el-dialog v-model="dialogObj.show" center width="80%">
    <template #header>
      <el-row :gutter="6">
        <el-col :span="4">{{ dialogObj.title }}</el-col>
        <el-col v-if="dialogObj.type === 'template'" :span="12"
          ><el-button type="danger" link> 模板库最多可添加200个，如果这边没有，请返回列表页查看是否提交的代码依旧在草稿中 </el-button></el-col
        >
      </el-row>
    </template>
    <el-form v-if="dialogObj.type === 'template'">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="版本号：">
            <el-input placeholder="请输入版本号"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="描述：">
            <el-input placeholder="请输入描述"></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item label-width="70">
        <el-button type="primary" :icon="Search" @click="dialogBtnHandler('search')">查询</el-button>
      </el-form-item>
      <el-form-item>
        <el-table center :data="tableData.data" stripe>
          <el-table-column label="选择" width="55">
            <template v-slot="scope">
              <el-checkbox v-model="scope.row.choose" @change="handleSelectionChange($event, scope.row.template_id)"></el-checkbox>
            </template>
          </el-table-column>
          <el-table-column label="模板ID" property="template_id" />
          <el-table-column label="版本号" property="user_version" />
          <el-table-column label="描述" width="180" property="user_desc" :show-overflow-tooltip="true">
            <template v-slot="scope">
              <el-button link type="primary">{{ scope.row.user_desc }}</el-button>
            </template>
          </el-table-column>
          <el-table-column label="模板创建时间" property="create_time" />
          <el-table-column label="操作">
            <template v-slot="scope">
              <el-button @click="btnHandlers('delete', scope.row)" link type="primary" :icon="CloseBold">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
    <el-form v-else>
      <el-form-item>
        <el-table center :data="tableData.data" stripe>
          <el-table-column label="选择" width="55">
            <template v-slot="scope">
              <el-checkbox v-model="scope.row.choose" @change="handleSelectionChange($event, scope.row.ID)"></el-checkbox>
            </template>
          </el-table-column>
          <el-table-column label="配置文件ID" property="ID" width="100" />
          <el-table-column label="描述" show-overflow-tooltip property="Desc" />
          <el-table-column label="扩展json" property="ExtJson" show-overflow-tooltip>
            <template v-slot="scope">
              <!-- <el-tooltip effect="dark" :content="scope.row.ExtJson" placement="top-start"> -->
              <el-button type="primary" link>{{ scope.row.ExtJson }}</el-button>
              <!-- </el-tooltip> -->
            </template>
          </el-table-column>
          <!-- <el-table-column label="参数" property="Id" /> -->
          <el-table-column label="更新时间" property="LastUpdateTime" />
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.show = false">关闭</el-button>
      <el-button type="primary" @click="dialogBtnHandler('save')">保存</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import store from '@/store'
import dayjs from 'dayjs'
import { Search, Download, Refresh, Delete, CloseBold } from '@element-plus/icons-vue'
const route = useRoute()
const router = useRouter()
const pgtype = ref(route.query.type || 'add') //edit add
const id = ref(route.query.id || 0)
const dialogObj = ref<any>({
  show: false,
  tableData: {},
  title: '',
  type: 'config', //config || template
  version: '',
  Desc: '',
  pageIndex: 1,
  pageSize: 10,
})
const ruleFormRef = ref<FormInstance>()
const formHeaders = ref<any>({
  VersionType: 1,
  Desc: '',
  Introduce: '',
  templateObj: [],
  configObj: [],
  pageIndex: 1,
  pageSize: 10,
})
const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
})
const mallList = ref<any>()
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  if (dialogObj.value.type === 'template') {
    getOptemplateList()
  } else {
    getConfigfileList()
  }
}
//获取列表数据
const getList = async () => {}
//选中table
const handleSelectionChange = (val: any, seId: any) => {
  tableData.value.data.forEach((item: any) => {
    item.choose = seId === item[dialogObj.value.type === 'template' ? 'template_id' : 'ID'] && val
  })
  console.log(val, '选择talbeone', seId)
}
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallList.value = res.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
    }))
    mallList.value.unshift({ nameN: '全部', id: '0' })
  }
}
onMounted(() => {
  if (pgtype.value === 'edit') {
    getTemplateDetail()
  }
  // getMallList()
  // getConfigfileList()
})
const getTemplateDetail = async () => {
  const res: any = await dyTemplateDetailsByIDAPI({ id: id.value })
  if (res?.m === 1 && res?.d) {
    const result = res.d
    formHeaders.value = {
      VersionType: result.VersionType,
      Desc: result.Desc,
      Introduce: result.Introduce,
      templateObj: [
        {
          template_id: result.OP_TemplateID,
          user_version: result.OP_TemplateID,
          user_desc: result.OP_TemplateID,
          create_time: result.OP_TemplateID,
        },
      ],
      configObj: [
        {
          ID: result.ConfigFileID,
          Desc: result.ConfigDesc,
          ExtJson: result.ExtJSON,
          LastUpdateTime: result.ConfigUpdateTime,
        },
      ],
      pageIndex: 1,
      pageSize: 10,
    }
  }
  console.log(res, 'byid')
}
//获取配置文件列表
const getConfigfileList = async () => {
  const res: any = await getConfigFileListAPI({ PageIndex: formHeaders.value.pageIndex })
  if (res?.m === 1 && res?.d) {
    tableData.value = {
      data: res.d,
      pageIndex: formHeaders.value.pageIndex,
      pageSize: 10,
      totalCount: res.totalCount,
    }
    dialogObj.value.show = true
  }
}
//获取模板小程序列表
const getDraftList = async () => {
  const res: any = await dyGetDraftListAPI({ pageSize: dialogObj.value.pageSize, pageIndex: dialogObj.value.pageSize })
  if (res?.m === 1) {
    const result = res.d
    result.data.forEach((item: any) => {
      item.create_time = dayjs.unix(item.create_time).format('YYYY-MM-DD HH:mm:ss')
    })
    dialogObj.value = {
      showDraft: true,
      data: res.d.data,
      pageIndex: res.d.pageIndex,
      pageSize: res.d.pageSize,
      totalCount: res.d.totalCount,
      totalPage: res.d.totalPage,
    }
  }
}
//保存模板
const saveTemplateHandler = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.validate(async (valid) => {
    if (valid) {
      const { Introduce, Desc, VersionType, configObj, templateObj } = formHeaders.value
      if (configObj?.length < 1) {
        ElMessage.error('请选择配置文件')
        return
      }
      if (templateObj?.length < 1) {
        ElMessage.error('请选择模板')
        return
      }
      const postData = {
        Introduce,
        Desc,
        VersionType,
        ConfigID: configObj[0].ID,
        ConfigDesc: configObj[0].Desc,
        ExtJSON: configObj[0].ExtJson,
        ConfigUpdateTime: configObj[0].LastUpdateTime,
        Version: templateObj[0].user_version,
        OP_TemplateID: templateObj[0].template_id,
        OP_TemplateDesc: templateObj[0].user_desc,
        OP_TemplateCreateTime: templateObj[0].create_time,
        Updater: store.getters.name, //useGlobalStore().name,
      }
      let res: any = null
      if (pgtype.value === 'edit') {
        res = await dyEditTemplateAPI({ id: id.value })
      } else {
        res = await dyAddTemplateAPI(postData)
      }
      if (res?.m === 1 && !!res?.d) {
        ElMessage.success('操作成功')
        router.push({ name: 'douyin-template-list' })
      } else {
        ElMessage.error(res?.d?.message || '操作失败，请重试')
      }
    } else {
      ElMessage.error('表单填写有误，请核对后提交')
    }
  })
}
//弹框按钮处理
const dialogBtnHandler = (type: string) => {
  if (type === 'save') {
    if (dialogObj.value.type === 'template') {
      formHeaders.value.templateObj = tableData.value.data.filter((item: any) => item.choose)
    } else {
      formHeaders.value.configObj = tableData.value.data.filter((item: any) => item.choose)
    }
    dialogObj.value.show = false
  } else {
    //查询
    getOptemplateList()
  }
}
const getOptemplateList = async () => {
  const res: any = await dyGetOpTemplateListAPI({ ...dialogObj.value })
  console.log(res, 'dddddd')
  if (res?.m === 1 && res?.d.data?.length) {
    res?.d.data.forEach((item: any) => {
      item.create_time = dayjs.unix(item.create_time).format('YYYY-MM-DD HH:mm:ss')
    })
    tableData.value = res.d
    dialogObj.value.show = true
  }
}
//选择按钮处理
const chooseHandler = async (type: string) => {
  dialogObj.value.type = type
  if (type === 'template') {
    getOptemplateList()
  } else {
    getConfigfileList()
  }
  dialogObj.value.title = type === 'config' ? '选择配置文件' : '选择开放平台模板'
}
const btnHandlers = async (type: string, data: any) => {
  if (type === 'delete') {
    //删除模板
    const res: any = await dyDelteOpTemplateAPI({ id: data.template_id })
    if (res?.d?.errno === 0) {
      ElMessage.success('删除成功')
      getOptemplateList()
    } else {
      ElMessage.error(res?.d?.message || '删除失败，请重试')
    }
  }
}
const validate = {
  validateInput(rule: any, value: any, callback: any) {
    console.log('ddd', rule, value)
    if (!!value) {
      callback()
    } else {
      callback(new Error('请输入'))
    }
  },
  validateObj(rule: any, value: any, callback: any) {
    if (!!value && value[dialogObj.value.type === 'template' ? 'template_id' : 'ID']) {
      callback()
    } else {
      callback(new Error('请选择'))
    }
  },
}
//规则校验
const formRules = reactive<FormRules<any>>({
  VersionType: [{ required: true, message: '请选择是否标准版本', trigger: 'change' }],
  Desc: [
    { required: true, message: '请输入描述版本', trigger: 'blur' },
    { validator: validate.validateInput, trigger: 'blur' },
  ],
  Introduce: [
    { required: true, message: '请输入版本介绍', trigger: 'change' },
    { validator: validate.validateInput, trigger: 'blur' },
  ],
})
</script>
<style lang="scss"></style>
