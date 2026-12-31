<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mgsearchtit">
        <div><el-button type="primary" @click="add">新增</el-button></div>
        <div class="mgsearchtit">
          <el-table ref="multipleTable" stripe :data="tableData" style="width: 100%">
            <el-table-column type="index" label="编号" width="180" />
            <el-table-column prop="question" label="常见问题" />
            <el-table-column prop="updator" label="最近修改人" />
            <el-table-column prop="updateTime" label="最近修改时间" />
            <el-table-column prop="sort" label="权重">
            </el-table-column>
            <el-table-column label="操作">
              <template #default="scope">
                <el-button link type="primary" size="small" @click="handleClick(scope.row)">编辑</el-button>
                <el-button link type="primary" size="small" @click="deleteClick(scope.row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="pagingation_foot">
          <pagination v-model:page="pageIndex" v-model:limit="pageSize" :total="totalCount"
            @pagination="doPagination" />
        </div>
      </div>
    </div>
  </div>
  <!-- 添加编辑常见问题配置弹窗 -->
  <el-dialog title="常见问题配置" v-model="questionStatus" width="656px">
    <el-form :model="questionForm" ref="questionFormRef" label-position="right" label-width="80px">
      <el-form-item :rules="{
        required: true,
        message: '问题内容不能为空',
        trigger: 'blur',
      }" prop="question" class="welcome_ul" label="问题：">
        <el-input placeholder="请输入常见问题内容，内容不超过20个汉字。" maxlength="20" show-word-limit type='textarea' :rows="3"
          v-model="questionForm.question" autocomplete="off" />
      </el-form-item>
      <el-form-item class="welcome_ul" label="权重：">
        <el-input v-model="questionForm.sort" placeholder="权重越大，优先排序；权重相同，优先排序创建时间早的问题。" type="number"
          autocomplete="off" />
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="closePop(questionFormRef)">取消</el-button>
        <el-button type="primary" @click="saveQuestionData(questionFormRef)">确认</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '0')
let tableData = ref([])
let pageIndex = ref(1), pageSize = ref(10), totalCount = ref(0)

let getList = async () => {
  let postData = {
    pageIndex: pageIndex.value,
    pageSize: pageSize.value,
    mallId: mallID.value,
    prePageIndex: pageIndex.value
  }
  try {
    let { data, bizCode } = await getCommonProblemsList(postData) as { data: any, bizCode: number }
    console.log(data)
    if (data && bizCode == 1) {
      tableData.value = data.data
      pageIndex.value = data.pageIndex
      pageSize.value = data.pageSize
      totalCount.value = data.totalCount
    }
  } catch (error) {
    console.log(error)
  }
}
let doPagination = (row) => {
  pageIndex.value = row.page
  pageSize.value = row.limit
  getList()
}
onMounted(async () => {
  getList()

})
let isEdit = ref(false)
let currentObj = ref<{ id: number }>({ id: 0 })
let handleClick = (row: any) => {
  isEdit.value = true
  currentObj.value = row
  questionStatus.value = true
  questionForm.value = {
    question: row.question,
    sort: row.sort
  }
}
let deleteClick = async (row: any) => {
  let data = {
    id: row.id,
    mallId: mallID.value
  }
  deleteCommonProblems(data).then(res => {
    if (res && res.bizCode == 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error('删除失败')
    }
  })
}
const questionFormRef = ref('')
let questionStatus = ref(false)
let questionForm = ref({
  question: '',
  sort: ''
})
let saveQuestionData = async (formEl: any) => {
  if (!formEl) return
  await formEl.validate((valid: any, fields: any) => {
    if (valid) {
      let data = {
        mallId: mallID.value,
        question: questionForm.value.question,
        sort: questionForm.value.sort
      }
      if (isEdit.value) {
        data.id = currentObj.value.id
      }
      saveCommonProblems(data).then((res: any) => {
        if (res && res.bizCode == 1) {
          ElMessage.success('保存成功')
          getList()
          closePop(questionFormRef)
        } else {
          ElMessage.error('保存失败')
        }
      })
    } else {
      console.log('error submit!', fields)
    }
  })
}

let add = () => {
  isEdit.value = false
  questionStatus.value = true
  questionForm.value = {
    question: '',
    sort: ''
  }
}
// let sortFn = ({ row, type }) => {
//   let data = {
//     mallId: mallID.value,
//     id: row.id,
//     optType: type
//   }
//   sortCommonProblems(data).then(res => {
//     if (res && res.bizCode == 1) {
//       ElMessage.success('操作成功')
//       getList()
//     } else {
//       ElMessage.error('操作失败')
//     }
//   })
// }
let closePop = (questionFormRef: any) => {
  questionStatus.value = false
  questionFormRef.resetFields()
}
</script>
<style lang="scss" scoped>
.marl10 {
  margin-top: 3px;
}

.icon_btn {
  margin-left: 10px;
  cursor: pointer;
}

.mgsearchtit {
  margin-top: 20px;
}

.el-table {
  .table-Header {
    background: red !important;
  }
}

.pagingation_foot {
  display: flex;
  justify-content: flex-end;
}
</style>
