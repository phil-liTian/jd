<template>
  <div class="">
    <h4>欢迎语配置：</h4>
    <div style="margin-top: 20px">
      <el-button plain type="primary" @click="addRule">新增欢迎语规则</el-button>
    </div>
    <div style="margin-top: 20px">
      <el-table :data="tableData.data" stripe style="width: 1000px; max-width: 100%">
        <el-table-column label="入群欢迎语ID" width="180" prop="id"></el-table-column>
        <el-table-column label="内容" width="200">
          <template v-slot="scope">
            {{ sliceName(scope.row.text, 20) }}
          </template>
        </el-table-column>
        <el-table-column label="附件类型" width="180">
          <template v-slot="scope"> 图片 </template>
        </el-table-column>
        <el-table-column label="附件" width="180">
          <template v-slot="scope">
            <el-image
              style="width: 80px; height: 80px"
              :src="scope.row.picture"
              :zoom-rate="1.2"
              :preview-src-list="[scope.row.picture]"
              preview-teleported
              :initial-index="0"
              :z-index="3000"
              fit="cover"
            />
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="200">
          <template v-slot="scope">
            <el-button link type="primary" size="small" @click="editData(scope.row)">编辑</el-button>
            <el-popconfirm title="是否确定删除?" confirm-button-text="确定" cancel-button-text="取消" @confirm="deleteData(scope.row.id)">
              <template #reference>
                <el-button link type="primary" size="small">删除</el-button>
              </template>
            </el-popconfirm>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <el-dialog v-model="showModel" title="欢迎语模板内容配置" width="800px" @close="resetForm(searchFormRef)">
      <el-form ref="searchFormRef" :model="searchForm" :rules="searchFormRules" label-width="100px" hide-required-asterisk>
        <el-form-item label="标题内容" prop="text">
          <el-input type="textarea" v-model="searchForm.text" clearable placeholder="" :rows="10" style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item label="图片内容" prop="file">
          <Upload
            :setting="{
              fileList: fileList,
              size: 2,
              fileType: 1,
              listType: 'picture',
              accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
              tip: '仅支持PNG\\JPEG\\JPG\\GIF格式，图片大小不超过2mb',
              autoUpload: false,
              limit: 1,
            }"
            @change="handleUploadImg($event, 'fileList')"
          ></Upload>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" :disabled="isSubmit" @click="submitForm(searchFormRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules, UploadUserFile } from 'element-plus'
import Upload from '@/components/Upload/index.vue'
import { addWelcomeConfigApi, deleteWelcomeConfigApi, getWelcomeConfigListApi, updateWelcomeConfigApi } from '@/api/wecom/welcome'

const route = useRoute()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const isSubmit = ref(false)

let searchForm: any = reactive({
  id: 0,
  mallId: mallID.value,
  text: '',
  file: '',
})

let fileList = ref<UploadUserFile[]>([])

const searchFormRef = ref<FormInstance>()
const searchFormRules = reactive<FormRules>({
  text: [{ required: true, message: '请输入文字内容', trigger: 'blur' }],
  file: [{ required: true, message: '请上传图片', trigger: 'blur' }],
})
let showModel = ref(false)

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
}

const handleUploadImg = (e: any, type: string) => {
  if (e.length) {
    searchForm.file = e[0].file
  } else {
    fileList.value = []
    searchForm.file = ''
  }
}

const editData = (row: any) => {
  Object.assign(searchForm, {
    id: row.id,
    mallId: row.mallId,
    text: row.text,
    file: row.picture,
  })
  fileList.value = [
    {
      name: '图片',
      url: row.picture,
    },
  ]
  showModel.value = true
}

const sliceName = (name: string, length: number) => {
  if (name?.length > length) {
    return name.slice(0, length) + '...'
  } else {
    return name
  }
}

const deleteData = async (id: any) => {
  const res: any = await deleteWelcomeConfigApi({
    id,
    status: -1,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    getData()
  }
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  try {
    const param = new FormData()
    param.append('mallId', searchForm.mallId)
    param.append('text', searchForm.text)
    if (typeof searchForm.file !== 'string') {
      param.append('file', searchForm.file)
    }
    if (searchForm.id) {
      param.append('id', searchForm.id)
      const res: any = await updateWelcomeConfigApi(param)
      if (res.bizCode === 1) {
        showModel.value = false
        ElMessage({
          message: '修改成功',
          type: 'success',
        })
        getData()
      }
    } else {
      param.append('type', '2')
      const res: any = await addWelcomeConfigApi(param)
      if (res.bizCode === 1) {
        showModel.value = false
        ElMessage({
          message: '新增成功',
          type: 'success',
        })
        getData()
      }
    }
  } catch (e) {}

  isSubmit.value = false
}

const addRule = () => {
  showModel.value = true
  Object.assign(searchForm, {
    id: 0,
    mallId: mallID,
    text: '',
    file: '',
  })
  fileList.value = []
}

const getData = async () => {
  let res: any = await getWelcomeConfigListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    type: 2,
  })
  if (res.bizCode === 1) {
    if (res.data?.data?.length) {
      Object.assign(tableData, {
        data: res.data.data,
        totalCount: res.data?.totalCount || 0,
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss" scoped></style>
