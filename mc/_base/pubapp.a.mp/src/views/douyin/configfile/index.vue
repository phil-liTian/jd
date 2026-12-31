<template>
  <div style="padding:10px">
    <el-container style="background: #fff">
      <el-header>查询</el-header>
      <el-main>
        <el-form label-width="100">
          <el-row>
            <el-col :span="6">
              <el-form-item label="描述:" prop="name">
                <el-input :style="`width:${headerWidth}px`" v-model="formHeaders.name" placeholder="请输入描述"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button :icon="Search" type="primary" @click="btnhandlers('search', null)">搜索</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <el-space :size="16" wrap>
              <el-button link>配置文件列表</el-button>
              <el-button plain type="primary" icon="Plus" @click="btnhandlers('add', null)">新增</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe>
              <el-table-column label="文件ID" property="id" />
              <el-table-column label="描述" property="name" />
              <el-table-column label="创建时间" property="createTime" />
              <el-table-column label="最后修改时间" property="updateTime" />
              <el-table-column label="操作" width="300" fixed="right">
                <template v-slot="scope">
                  <el-space wrap :size="16">
                    <el-button size="small" link type="primary" :icon="item.icon" v-for="(item, index) in operationArr"
                      :key="index" @click="btnhandlers({ id: scope.row.id, name: item.name }, null)">{{ item.name
                      }}</el-button>
                  </el-space>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize"
              :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
  </div>
  <el-dialog title="新增配置文件" v-model="dialogObj.show" center>
    <el-form ref="ruleFormRef" :rules="formRules" :model="diaForms" label-width="100">
      <el-form-item label="描述：" prop="name">
        <el-input v-model="diaForms.name" type="textarea" rows="3" maxlength="100"
          placeholder="请输入描述内容，100字以内"></el-input>
      </el-form-item>
      <el-form-item label="配置信息：" prop="content">
        <el-input type="textarea" v-model="diaForms.content" rows="20" placeholder="输入配置文件，支持json"></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="danger" link>内容格式 "extAppid": "{{ 'extAppid--描述--string' }}",目前只支持string,bool类型
        </el-button>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="btnhandlers('diaSave', ruleFormRef)">保存</el-button>
      </el-form-item>
    </el-form>
  </el-dialog>
</template>
<script lang="ts" setup>
import dayjs from "dayjs";
import { Search, Download } from '@element-plus/icons-vue'
const route = useRoute()
const ruleFormRef = ref<FormInstance>()
const headerWidth = ref(240)
const formHeaders = ref({
  name: '',
  pageIndex: 1,
  pageSize: 10,
})
const operationArr = ref([
  { name: '编辑', icon: 'Edit' },
  { name: '删除', icon: 'CloseBold' },
])

const tableData = ref({
  data: [
    { Id: 1, name: '大悦城', mall: '大悦城' },
  ],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 20,
  totalPage: 1,
})
const dialogObj = ref<any>({
  show: false,
  type: 'add',// edit
})
const diaForms = ref<any>({
  name: '',
  content: '',
  id: '',
})

const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {
  const res: any = await dyGetCongfigFileListAPI(formHeaders.value)
  if (res?.m === 1 && res?.d?.data) {
    console.log(res.d.data)
    const result = res.d.data
    result.forEach((item: any) => {
      item.createTime = dayjs(item.createTime).format('YYYY-MM-DD HH:mm:ss')
      item.updateTime = dayjs(item.updateTime).format('YYYY-MM-DD HH:mm:ss')
    })
    tableData.value = res.d
  } else {
    tableData.value = {
      data: [],
      pageIndex: 1,
      pageSize: 10,
      totalCount: 0,
      totalPage: 0,
    }

  }
}
//选中table
const btnhandlers = async (type: any, formEl: FormInstance | undefined) => {
  if (type === 'add') {
    //保存新增配置文件
    dialogObj.value = { show: true, type: 'add' }
  } else if (type === 'search') {
    //列表查询按钮
    tableData.value = {
      data: [],
      pageIndex: 1,
      pageSize: 10,
      totalCount: 0,
      totalPage: 0,
    }
    getList()
  } else if (type === 'diaSave') {
    //新增文件
    if (!formEl) return
    formEl.validate(async (valid: any) => {
      if (valid) {
        console.log('submit!')
        if (dialogObj.value.type === 'add') {
          const res: any = await dyGetConfigFileAddAPI(diaForms.value)
          if (res?.m === 1) {
            dialogObj.value.show = false
            ElMessage.success('新增成功')
            getList()
          } else {
            ElMessage.error(res?.e || '保存失败，请重试')
          }
        } else {
          //编辑
          const res: any = await dyGetConfigFileEditAPI(diaForms.value)
          if (res?.m === 1) {
            dialogObj.value.show = false
            ElMessage.success('修改成功')
            getList()
          } else {
            ElMessage.error(res?.e || '保存失败，请重试')
          }
        }

      } else {
        ElMessage.error('表单填写有误，请核对后提交')
      }
    })
  } else if (type.name === '编辑') {
    const res: any = await dyGetConfigFileDetailAPI({ id: type.id })
    if (res?.m === 1) {
      diaForms.value = {
        content: res.d.content,
        name: res.d.name,
        id: type.id
      }
      dialogObj.value = { show: true, type: 'edit' }
    } else {
      ElMessage.error(res?.e || '获取详情失败，请重试')
    }
  } else if (type.name === '删除') {
    ElMessageBox({
      title: '提示',
      message: '确定要删除配置文件？',
      type: 'warning',
      showCancelButton: true,
      center: true,
    }).then(async (Action: any) => {
      if (Action === 'confirm') {
        const res: any = await dyGetConfigFileDeleteAPI({ id: type.id })
        if (res?.m === 1) {
          ElMessage.success('删除成功')
          getList()
        } else {
          ElMessage.error(res?.e || '删除失败，请重试')
        }
      }
    })
  }
}

const validate = {
  validateInput(rule: any, value: any, callback: any) {
    console.log('ddd', rule, value);
    if (!!value) {
      callback()
    } else {
      callback(new Error('请输入'))
    }
  },
}
//规则校验
const formRules = reactive<FormRules<any>>({
  isNormal: [
    { required: true, message: '请选择是否标准版本', trigger: 'change' },
  ],
  name: [
    { required: true, message: '请输入描述版本', trigger: 'blur' },
    { validator: validate.validateInput, trigger: 'blur' }
  ],
})
onMounted(() => {
  getList()
})
</script>
<style lang="scss"></style>
