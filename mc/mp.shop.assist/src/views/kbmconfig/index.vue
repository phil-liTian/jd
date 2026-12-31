<!--知识库管理-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>知识库管理</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formDataRef" :model="formData" label-width="100px" size="large">
          <el-tabs v-model="activeName" @tab-click="handleClick">
            <el-tab-pane label="消费助手" :name="1"></el-tab-pane>
            <el-tab-pane label="客服助理" :name="2"></el-tab-pane>
          </el-tabs>

          <div class="mg-result-box">
            <el-alert title="注意：消费助手基于问答进行智能作答，已自动为您导入问答及答案，请核对后提交" type="warning" show-icon v-if="activeName == 1"> </el-alert>
            <el-alert title="注意：客服助理基于问答进行智能作答，已自动为您导入问答及答案，请核对后提交" type="warning" show-icon v-else> </el-alert>

            <!--tab-->
            <div class="knowadds">
              <el-button plain :type="item.primary" @click="handletab('#tag' + index)" :label="item.content" v-for="(item, index) in tablist" :key="index">{{ item.content }}</el-button>
              <el-button @click="addtab" v-if="!addnewtab">+</el-button>
              <template v-if="addnewtab">
                <div class="addbox">
                  <el-input v-model="addnewname" placeholder="正在录入" class="wd-100"></el-input>
                  <el-input style="display: none"></el-input>
                  <div class="linkurls">
                    <el-link type="primary" @click="savetab">确认</el-link>
                    <el-link type="primary" @click="addnewtab = !addnewtab">取消</el-link>
                  </div>
                </div>
              </template>
            </div>

            <!--问答内容-->
            <div class="msbox">
              <div class="msitem" v-for="(item, index) in idata" :key="index" :id="'tag' + index">
                <div class="mstit">
                  <h4 v-if="!ismodified">{{ item.content }}</h4>
                  <el-input v-model="item.content" class="wd-100" v-else></el-input>
                  <div class="linkurls">
                    <el-link type="primary" @click="modifyitem" v-if="!ismodified">修改</el-link>
                    <el-link type="primary" @click="savesettab(index)" v-else>确认</el-link>
                    <el-link type="primary" @click="deleteitem(item.id)">删除</el-link>
                  </div>
                </div>
                <div class="qabox">
                  <div v-for="(sitem, sindex) in item.conlist" :key="sindex">
                    <template v-if="item.op !== 'delete'">
                      <el-form-item :label="sitem.label1" :prop="`arrayField[${index}].conlist[${sindex}].question`" :rules="rules.value1">
                        <el-input v-model="sitem.question" class="wd-515" :placeholder="sitem.question || '请输入主题'" maxlength="50" show-word-limit></el-input>
                        <el-link type="primary" class="marl10" @click="deletebar(index, sindex)">删除</el-link>
                      </el-form-item>
                      <el-form-item :prop="`arrayField[${index}].conlist[${sindex}].answer`" :rules="rules.value2">
                        <el-input type="textarea" class="wd-515" v-model="sitem.answer" :autosize="{ minRows: 4, maxRows: 8 }" :placeholder="sitem.answer || '请输入解释说明'" maxlength="1500" show-word-limit></el-input>
                      </el-form-item>
                    </template>
                  </div>
                </div>

                <!--保存-->
                <el-form-item label-width="100px">
                  <el-button type="primary" plain @click="addnewbar(index)">新增问答</el-button>
                  <el-tooltip class="box-item" effect="light" content="若需配置行内文本超链接，格式为[链接显示的文本](链接地址)" placement="top-start">
                    <el-icon color="#999" style="margin-left: 10px"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </el-form-item>
              </div>
            </div>

            <!--保存页面-->
            <el-form-item label-width="200px">
              <el-button type="primary" style="margin-top: 20px" :disabled="isSubmit" @click="submitForm(formDataRef)">保存</el-button>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watchEffect } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { QuestionFilled } from 'element-plus'
import addqalist from './components/addqalist.vue'
import { isQuestionOrPlusOrMinusToken } from 'typescript'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '0')
const formDataRef = ref<FormInstance>()
const formData = ref({
  arrayField: [
    [
      {
        question: '',
        answer: '',
      },
    ],
  ],
})
const curtab = ref(0)
const addnewname = ref('')
const addnewtab = ref(false)
const tablist = ref([])
const activeName = ref(1)
const itemmdata = ref({})
const tabsave = ref(false)
const rules = reactive({
  value1: [{ required: true, message: '请输入主题', trigger: 'blur' }],
  value2: [{ required: true, message: '请输入解释说明', trigger: 'blur' }],
})
const delearr = ref([])
const isSubmit = ref(false)
const idata = ref({})
const idatacopy = ref({})
const queslistuse = ref([])
const queslistall = ref([])
const ismodified = ref(false)

//切换一级tab
const handleClick = (tab: TabsPaneContext, event: Event) => {
  activeName.value = tab.props.name
  addnewtab.value = false
  getDirectoryList()
}

// 切换二级tab
const handletab = (index: string) => {
  let a = index.indexOf('g')
  let b = index.substring(a + 1, index.length)
  curtab.value = b
  tablist.value.forEach((item) => {
    item.primary = ''
  })
  tablist.value[b].primary = 'primary'

  //自动定位锚点
  document.querySelector(index).scrollIntoView({
    behavior: 'smooth',
    block: 'start',
  })
}

// 点击添加
const addtab = () => {
  addnewtab.value = !addnewtab.value
  addnewname.value = ''
}

// 获取目录列表
const getDirectoryList = async () => {
  const res: any = await getDirectoryListApi({
    type: activeName.value,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : {}
    tablist.value = []
    idata.value = []
    result.forEach((item: any) => {
      tablist.value.push({
        ...item,
        component: addqalist,
        primary: '',
      })
    })
    //保存新tab时定位到当前新增tab下
    if (tabsave.value) {
      curtab.value = tablist.value.length - 1
      addnewcontent()
    } else {
      let id = ''
      if (curtab.value >= tablist.value.length) {
        id = tablist.value[curtab.value - 1].id
        tablist.value[curtab.value - 1].primary = 'primary'
      } else {
        id = tablist.value[curtab.value].id
        tablist.value[curtab.value].primary = 'primary'
      }
      getkList(id)
    }
  }
}

// 获取问题列表
const getkList = async (id) => {
  const res: any = await getListApi({
    type: activeName.value,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : {}

    let abc = groupById(result)
    formData.value = { arrayField: abc }

    itemmdata.value = Object.assign({ list: result, tablist: tablist.value })
    console.log('itemmdata', itemmdata.value)
  } else {
    itemmdata.value = Object.assign({ list: [], tablist: tablist.value })
  }
  //处理接口返回的数据
  handledatalist(itemmdata.value)
}

//把问题列表按id分组
const groupById = (list) => {
  const groups = {}
  list.forEach((item) => {
    if (!groups[item.directoryId]) {
      groups[item.directoryId] = []
    }
    groups[item.directoryId].push(item)
  })
  return Object.values(groups)
}

// 保存新增tab
const savetab = async () => {
  let ques = queslistwatch()
  if (ques) return
  const res: any = await saveDirectoryApi({
    type: activeName.value,
    mallId: mallID.value,
    content: addnewname.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    addnewtab.value = false
    tablist.value = []
    tabsave.value = true
    getDirectoryList()
  }
}

//添加新目录下的内容
const addnewcontent = () => {
  let curitem = tablist.value[curtab.value]
  let additem = {
    ...curitem,
    conlist: [
      {
        answer: '',
        directoryId: curitem.id,
        mallId: mallID.value,
        question: '',
        type: activeName.value,
      },
    ],
  }
  tabsave.value = false
  idatacopy.value.push(additem)
  idata.value = idatacopy.value
  numhandle(idata.value)
  setTimeout(() => {
    handletab(`#tag${curtab.value}`)
  }, 100)
}

// 点击整体修改
const modifyitem = () => {
  ismodified.value = !ismodified.value
}

//处理初始数据
const handledatalist = (data) => {
  let newlist = []
  data.tablist.map((sitem, index) => {
    let filteritem = []
    //筛选问题列表同样的id一组
    data.list.map((item, index) => {
      if (item.directoryId == sitem.id) {
        filteritem.push(item)
      }
    })

    newlist.push({ ...sitem, conlist: filteritem })

    //如果有目录但没有问题列表数据，则填充一组数据
    newlist.map((nitem) => {
      if (nitem.conlist.length == 0) {
        nitem.conlist.push({
          answer: '',
          directoryId: data.tablist[data.tablist.length - 1].id,
          mallId: mallID.value,
          question: '',
          type: activeName.value,
          label1: queslistall.value.length + 1,
        })
      }
    })
  })
  idata.value = newlist
  numhandle(newlist)
  console.log('newlist', newlist)
}

// 保存新增tab
const savesettab = async (index: number) => {
  let postdata = {
    type: activeName.value,
    mallId: mallID.value,
    content: idata.value[index].content,
    id: idata.value[index].id,
  }
  const res: any = await saveDirectoryApi(postdata)
  tablist.value[index].content = idata.value[index].content
  if (res.bizCode === 1) {
    ElMessage({
      message: '修改成功',
      type: 'success',
    })
    ismodified.value = false
    // getDirectoryList()
  }
}

// 删除目录
const deleteitem = async (id) => {
  const res: any = await deleteDirectoryApi({
    id: id,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    getDirectoryList()
  }
}

//删除问题
const deletebar = async (a, b) => {
  // a 第几组 b 第几条数据
  console.log('a', a, 'b', b)
  idatacopy.value = JSON.parse(JSON.stringify(idata.value))
  let deleitem = idatacopy.value[a].conlist[b]

  //删除的问题要把这条数据做个标识，保存时传给接口
  delearr.value.push({ ...deleitem, op: 'delete' })
  idatacopy.value[a].conlist.splice(b, 1)
  numhandle(idatacopy.value)
  idata.value = idatacopy.value
}

//获取当前所有问答列表
const getquestionlist = (data) => {
  let arr = []
  if (data.length > 0) {
    data.map((item) => {
      arr.push(...item.conlist)
    })
    return arr
  }
}

//序列号
const numhandle = (data) => {
  let arr = []
  data.map((item) => {
    item.conlist.forEach((item) => {
      arr.push(item)
    })
  })
  arr.forEach((item, index) => {
    item.label1 = index + 1
  })
}

const queslistwatch = () => {
  let uselg = queslistuse.value.length
  if (uselg >= 60) {
    ElMessage.warning('消费助手客服回复基于问答内容，为了问答的精准度，当前问答最多可支持配置60项，请配置核心场内问题内容。')
    return true
  }
}

//新增问答
const addnewbar = (idx) => {
  let lg = idata.value.length
  let ques = queslistwatch()
  if (ques) return
  idata.value[idx].conlist.push({
    answer: '',
    directoryId: idata.value[idx].id,
    mallId: mallID.value,
    question: '',
    type: activeName.value,
    label1: lg + 1,
  })
  numhandle(idata.value)
}

// 提交表单
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  if (isSubmit.value) return
  watchData(idata.value)
  await formEl.validate((valid, fields) => {
    if (valid) {
      isSubmit.value = true
      saveData({ knowledgeDTOList: queslistall.value }, () => {
        isSubmit.value = false
      })
      setTimeout(() => {
        getDirectoryList()
      }, 1000)
    } else {
      isSubmit.value = false
      console.log('error submit!', fields)
    }
  })
}

const saveData = async (data: any, cb) => {
  const res: any = await ksaveApi(data)
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
  }
  cb && cb()
}

//监听场景值
watch(
  () => idata.value,
  async (value) => {
    watchData(value)
  },
  {
    immediate: true,
    deep: true,
  }
)
function watchData(value: Object) {
  idatacopy.value = JSON.parse(JSON.stringify(value))
  let alllist = getquestionlist(idatacopy.value)
  queslistall.value = []
  queslistuse.value = alllist
  queslistall.value.push(...alllist, ...delearr.value)
  let abc = groupById(queslistall.value)
  formData.value = { arrayField: idatacopy.value }
}
onMounted(() => {
  getDirectoryList()
})
</script>
<style lang="scss" scoped>
.knowadds {
  margin-top: 30px;
  display: flex;
  align-items: center;
}

.wd-100 {
  width: 150px;
}

.disflex {
  display: flex;
  align-items: center;
}

.addbox {
  display: flex;
  align-items: center;
  margin-left: 12px;

  .linkurls {
    .el-link {
      margin-left: 12px;
    }
  }
}

.mstit {
  padding: 20px 0;
  display: flex;
  align-items: center;

  h4 {
    margin: 0;
  }
}

.wd-100 {
  width: 150px;
}

.disflex {
  display: flex;
  align-items: center;
}

.linkurls {
  display: flex;

  .el-link {
    margin-left: 20px;
  }
}

.marl10 {
  margin-left: 10px;
}
</style>
