<template>
  <el-container style="background: #fff">
    <el-main>
      <el-form label-width="100">
        <el-row>
          <el-col :span="6">
            <el-form-item label="版本号:" prop="version">
              <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.version" placeholder="请输入版本号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="版本介绍:" prop="desc">
              <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.desc" placeholder="请输入版本介绍"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-space :size="24">
            <el-button :icon="Search" type="primary">搜索</el-button>
          </el-space>
        </el-form-item>
        <el-form-item label-width="0">
          <el-space :size="16" wrap>
            <el-button link>小程序代码模板</el-button>
            <el-button plain type="primary" @click="handleTempBtn(item)" :icon="item.icon" v-for="(item, index) in btnArr" :key="index">{{
              item.Name
            }}</el-button>
          </el-space>
        </el-form-item>
        <el-form-item label-width="0">
          <el-table center :data="tableData.data" stripe highlight-current-row>
            <!-- <el-table-column type="selection" width="55" /> -->
            <el-table-column label="ID" width="100" property="id" />
            <el-table-column label="开放平台模板ID" property="OP_TemplateID" />
            <el-table-column label="版本号" property="Version" />
            <el-table-column label="是否标准" property="VersionType">
              <template v-slot="scope">{{ scope.row.VersionType === 1 ? '是' : '否' }}</template>
            </el-table-column>
            <el-table-column label="配置ID" property="ConfigID" />
            <el-table-column label="描述" property="Desc" />
            <el-table-column label="修改人" property="Updater" />
            <el-table-column label="修改时间" width="200" property="upateTime" />
            <el-table-column label="操作" property="Id" width="300">
              <template v-slot="scope">
                <el-space wrap :size="16">
                  <el-button
                    @click="btnHandlers(item.name, scope.row)"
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
        </el-form-item>
        <el-form-item label-width="0">
          <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
  <el-dialog title="小程序草稿管理" v-model="dialogObj.showDraft" center style="width: 90%">
    <el-form>
      <el-form-item>
        <el-table center :data="dialogObj.data" stripe>
          <el-table-column label="草稿ID" width="100" property="draft_id" />
          <el-table-column label="版本号" width="120" property="user_version" />
          <el-table-column label="描述" width="180" property="user_desc" :show-overflow-tooltip="true">
            <template v-slot="scope">
              <el-button link type="primary">{{ scope.row.user_desc }}</el-button>
            </template>
          </el-table-column>
          <el-table-column label="时间" width="160" property="create_time" />
          <el-table-column label="源小程序" width="200" property="app_name" />
          <el-table-column label="源小程序appid" width="200" property="tpl_app_id" />
          <el-table-column label="开发者" property="nick_name" />
          <el-table-column label="操作">
            <template v-slot="scope">
              <el-button @click="btnHandlers('addDraft', scope.row)" link type="primary" :icon="Plus">添加模板</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="dialogObj.pageIndex" v-model:limit="dialogObj.pageSize" :total="dialogObj.totalCount" @pagination="doPagination1" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.showDraft = false">关闭</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import { Search, Download, Plus } from '@element-plus/icons-vue'
const route = useRoute()
const user_Router = useRouter()
const multipleSelection = ref<any>([])
const headerWidth = ref(240)
const versiontTypeObj = ref<any>({
  1: '标准',
  2: '定制',
})
const formHeaders = ref({
  version: '',
  desc: '',
  pageIndex: 1,
  pageSize: 10,
})
const dialogObj = ref<any>({
  showDraft: false,
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  data: [],
})

const operationArr = ref([{ name: '编辑', icon: 'Edit' }])
const mallList = ref<any>()
const btnArr = ref([
  { icon: 'Plus', Name: '新增抖音小程序模板' },
  { icon: 'Plus', Name: '草稿管理' },

  // { icon: 'UploadFilled', Name: '批量提交构建' },
  // { icon: 'UploadFilled', Name: '批量提交体验版' },
  // { icon: 'Refresh', Name: '刷新体验版状态' },
  // { icon: 'UploadFilled', Name: '提交审核' },
  // { icon: 'Refresh', Name: '刷新审核状态' },
  // { icon: 'UploadFilled', Name: '提交发布' },
  // { icon: 'UploadFilled', Name: '设置普通二维码' },
])
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 20,
  totalPage: 2,
})
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
const doPagination1 = (e: any) => {
  dialogObj.value.pageIndex = e.page
  dialogObj.value.pageSize = e.limit
  getDraftList()
}
//获取列表数据
const getList = async () => {
  const res: any = await dyGetTemplateListAPI({ version: '', desc: '', pageIndex: formHeaders.value.pageIndex, pageSize: formHeaders.value.pageSize })
  console.log(res, '模板列表接口')
  if (res?.m === 1 && res?.d?.data?.length) {
    res.d.data.forEach((item: any) => {
      item.upateTime = dayjs(item.upateTime).format('YYYY-MM-DD HH:mm:ss')
    })
    tableData.value = res.d
  }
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
  getList()
  // getMallList()
})
const getDraftList = async () => {
  const res: any = await dyGetDraftListAPI({ pageSize: dialogObj.value.pageSize, pageIndex: dialogObj.value.pageIndex })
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
const handleTempBtn = async (item: any) => {
  if (item.Name === '新增抖音小程序模板') {
    user_Router.push({
      name: 'douyin-template-add',
      query: {},
    })
  } else if (item.Name === '草稿管理') {
    getDraftList()
  }
}
const btnHandlers = async (type: string, data: any) => {
  if (type === 'addDraft') {
    //添加模板
    const res: any = await dyAddDraftAPI({ id: data.draft_id })
    if (res?.m === 1 && res?.d?.errno == 0) {
      ElMessage.success('添加成功')
      dialogObj.value.showDraft = false
      getList()
    } else {
      ElMessage.error(res?.d?.message || '添加失败')
    }
  } else if (type === '编辑') {
    //编辑模板
    user_Router.push({
      name: 'douyin-template-add',
      query: { type: 'edit', id: data.id },
    })
  }
}
</script>
<style lang="scss"></style>
