<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules" label-width="220px" size="large">
          <el-form-item label="场景ID" prop="idNo" style="width: 40%">
            <el-input v-model="settingForm.idNo" size="default" :disabled="settingForm.id != ''" />
          </el-form-item>
          <el-form-item label="场景名" prop="name" style="width: 40%">
            <el-input v-model="settingForm.name" size="default" clearable />
          </el-form-item>
          <el-form-item label="AI类型" prop="aiType" style="width: 40%">
              <el-select v-model="settingForm.aiType" placeholder="请选择">
                <el-option :value="1" label="Azure OpenAI"></el-option>
                <el-option :value="2" label="京东集团大模型网关"></el-option>
                <el-option :value="3" label="京东JoyBuilder"></el-option>
              </el-select>
          </el-form-item>
          <el-form-item label="Key" prop="key" style="width: 40%">
            <el-input v-model="settingForm.key" size="default" clearable />
          </el-form-item>
          <el-form-item label="ApiVersion" prop="apiVersion" style="width: 40%">
            <el-input v-model="settingForm.apiVersion" size="default" clearable />
          </el-form-item>
          <el-form-item label="资源名称" prop="resourceName" style="width: 40%">
            <el-input v-model="settingForm.resourceName" size="default" clearable />
          </el-form-item>
          <el-form-item label="商场" style="width: 40%">
            <el-select-v2 v-model="settingForm.mallIdList" :options="mallList" multiple filterable placeholder="请选择" style="width: 100%"/>
          </el-form-item>
          <el-form-item label="超参" prop="argList">
            <el-button plain size="small" type="primary" @click="argListAdd">新增</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" style="width: 100%">
            <div>
              <el-table :data="settingForm.argList" style="width: 100%">
                <el-table-column label="参数名" width="200">
                  <template v-slot="scope">
                    <el-select v-model="scope.row.key" style="width: 100%" filterable placeholder="请选择">
                      <template #default>
                        <el-option
                        v-for="(item,index) in options"
                        :key="index"
                        :label="item.label"
                        :value="item.value" />
                      </template>
                    </el-select>

                  </template>
                </el-table-column>
                <el-table-column label="参数值" width="300">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.value" size="default" clearable />
                  </template>
                </el-table-column>
                <el-table-column label="描述" width="470">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.desc" size="default" clearable />
                  </template>
                </el-table-column>
                <el-table-column width="100" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" @click="argListDelete(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
          <el-form-item label="保留历史对话轮数" style="width: 40%">
            <el-input v-model="settingForm.historyMaxCount" type="number" size="small" step="1" />
          </el-form-item>
          <el-form-item label="单次对话允许调用次数上限" style="width: 40%">
            <el-input v-model="settingForm.oneCallSessionMaxCount" type="number" size="small" step="1" />
          </el-form-item>
          <el-form-item label="自动清除此前对话的tool history">
            <el-switch v-model="settingForm.autoCleanToolHistory" size="large" />
          </el-form-item>
          <el-form-item label="支持引入字段">
            <span>{business_prompt_n} {index_prompt_n} {user_input_n} {current_date}<br /><span class="grey">(n为序号，从1开始，最大到20结束)</span></span>
          </el-form-item>
          <el-form-item label="预设配置">
            <el-button plain size="small" type="primary" @click="promptListAdd">新增</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="promptList" style="width: 100%">
            <div>
              <el-table :data="settingForm.promptList" style="width: 100%">
                <el-table-column label="角色" width="150">
                  <template v-slot="scope">
                    <el-select v-model="scope.row.role" style="width: 100%" clearable placeholder="请选择">
                      <el-option :value="1" label="system"></el-option>
                      <el-option :value="2" label="assistant"></el-option>
                      <el-option :value="3" label="user "></el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="参数值" width="820">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.content" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column width="100" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" @click="promptListDelete(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
          <el-form-item label="用户输入配置">
            <el-button plain size="small" type="primary" @click="inputListAdd">新增</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="inputList" style="width: 100%">
            <div>
              <el-table :data="settingForm.inputList" style="width: 100%">
                <el-table-column label="角色" width="150">
                  <template v-slot="scope">
                    <el-select v-model="scope.row.role" style="width: 100%" clearable placeholder="请选择">
                      <el-option :value="1" label="system"></el-option>
                      <el-option :value="2" label="assistant"></el-option>
                      <el-option :value="3" label="user "></el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="参数值" width="820">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.content" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column width="100" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" @click="inputListDelete(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
          <el-form-item label="tool 配置">
            <el-button plain size="small" type="primary" @click="functionListAdd">新增</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="functionList" style="width: 100%">
            <div>
              <el-table :data="settingForm.functionList" style="width: 100%">

                <el-table-column label="name" width="250">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.name" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column label="description" width="350">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.description" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column label="parameters" width="350">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.parameters" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column width="120" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" @click="functionListDelete(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
          <el-form-item label="使用索引文件">
            <el-switch v-model="settingForm.useIndex" @change="uploadChage" size="large" />
          </el-form-item>
          <el-form-item label="上传文件" v-if="settingForm.useIndex" prop="fileList">
            <el-upload
              v-model:file-list="settingForm.fileList"
              class="upload-demo"
              action="#"
              multiple="false"
              :limit="1"
              :before-upload="hanldeBeforeFiles"
              :http-request="handleSuccessFiles"
              :show-file-list="false"
            >
              <el-button :icon="Upload" size="default">上传文件</el-button>
              <template #tip>
                <div class="uploadtips">仅支持上传{{ uploadFileLimit.type }}文件，且不可超过{{ uploadFileLimit.size }}MB</div>
                <ul class="el-upload-list el-upload-list--text">
                  <li class="el-upload-list__item is-success" v-for="(item, i) in settingForm.fileList" :key="i" :tabindex="i">
                    <a class="el-upload-list__item-name"
                      ><el-icon><Document /></el-icon>{{ item.name }}</a
                    >
                    <label class="el-upload-list__item-status-label"
                      ><el-icon class="el-icon--upload-success el-icon--circle-check" style="margin-top: 3px"><CircleCheck /></el-icon
                    ></label>
                    <el-icon class="el-icon--close" @click="handleRemoveFiles(i)"><Close /></el-icon>
                  </li>
                </ul>
              </template>
            </el-upload>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="submitForm(settingFormRef)" v-if="checkPermission('scenarioEdit')">提交</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <div>
      <div class="mg-tit-bar">
        <el-button type="primary" @click.stop="isShow = !isShow">调试台</el-button>
      </div>
      <div class="mg-search-box" v-if="isShow" ref="box">
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules" label-width="170px" size="large">
          <el-form-item label="预设配置内容">
            <el-button plain size="small" type="primary" @click="userPromptListAdd">新增</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="userPromptList" style="width: 100%">
            <div>
              <el-table :data="settingForm.userPromptList" style="width: 100%">
                <el-table-column label="文本内容" width="350">
                  <template v-slot="scope">
                    <el-input v-model="scope.row.content" size="default" clearable autosize type="textarea" />
                  </template>
                </el-table-column>
                <el-table-column label="index" width="250">
                  <template v-slot="scope">
                    <el-input-number v-model="scope.row.index" size="small" :min="0" :max="9" @change="handleChange" />
                  </template>
                </el-table-column>
                <el-table-column width="120" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" @click="userPromptListDelete(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
        </el-form>
        <el-form label-width="170px" size="large" v-if="isChatShow">
          <el-form-item label="聊天会话">
            <el-button plain size="small" type="danger" @click="chatListClear">清除聊天</el-button>
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="" style="width: 100%">
            <div class="chat-lay">
              <div class="list" id="chatList">
                <div class="item" :class="item.right ? 'right' : ''" v-for="(item, i) in chatData.chatList" :key="i">
                  <!-- loading样式 -->
                  <div class="chat_content" v-if="item.isLoading">
                    <div class="loading_main">
                      <img class="loading_img" src="https://i1.mallcoo.cn/sp_mall/70i2h312-dde8-4b61-8e4a-194cbae69a09.gif" alt="" />...
                    </div>
                  </div>

                  <span v-if="item.left && !item.isLoading">chatgpt：</span>
                  <div class="dialog" v-if="item.left">{{ item.left }}</div>
                  <div class="dialog right" v-if="item.right">{{ item.right }}</div>
                  <span v-if="item.right">：用户</span>
                </div>
              </div>
              <div class="input-lay">
                <el-input v-model="chatData.chatInput" type="textarea" placeholder="请输入文本" class="input" />
                <el-button plain size="large" type="primary" v-if="checkPermission('scenarioEdit') && !chatData.isLoading" @click="send(settingFormRef)"
                  >发送</el-button
                >
              </div>
            </div>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, version } from 'vue'
import { ElMessage, ElLoading } from 'element-plus'
import { Upload } from '@element-plus/icons-vue'
import type { ElForm } from 'element-plus'
import { getMallList } from '@/api/service/index'
import { add, update, getScenario, uploadFile } from '@/api/aigc/index'
import { useRoute, useRouter } from 'vue-router'
import config from '@/utils/config'

const router = useRoute()
const use_Router = useRouter()
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const settingFormRef = ref<FormInstance>()
let chatListElement
const uploadFileLimit = {
  type: 'txt',
  size: 5,
}

let isShow = ref(false)

let mallList = reactive([])
let isChatShow = ref(true)
let chatData = reactive({
  chatList: [{ left: '', right: '', isLoading: false }],
  chatInput: '',
  isLoading: false,
})

// aiType为1 openai时的入参
let options =  reactive([
		{value: 'model', label: 'model'},
		{value: 'temperature', label: 'temperature' },
    {value: 'top_p', label: 'top_p' },
    {value: 'n', label: 'n' },
    {value: 'max_tokens', label: 'max_tokens' },
    {value: 'presence_penalty', label: 'presence_penalty' },
    {value: 'frequency_penalty', label: 'frequency_penalty' },
    {value: 'stream', label: 'stream' },
    {value: 'stop', label: 'stop' },
    {value: 'functionCall', label: 'functionCall' },
    {value: 'toolChoice', label: 'toolChoice' },
    {value: 'parallel_tool_calls', label: 'parallel_tool_calls' },
 	])


let settingForm = reactive({
  id: '',
  idNo: '',
  aiType: 1,
  name: '',
  desc: '',
  key: '',
  apiVersion: '',
  resourceName: '',
  mallIdList: [],
  indexFileList: [],
  argList: [],
  promptList: [],
  inputList: [],
  useIndex: false,
  fileList: [],
  file: '',
  functionList: [],
  autoCleanToolHistory:false,
  historyMaxCount:0,
  oneCallSessionMaxCount:0,
  vectorUrl: '',
  userPromptList: [],
  userInputList: [],
  //会话入参需要调整为随机数
  sessionID: '',
})

let settingF = reactive({
  id: '',
  idNo: '',
  aiType: 1,
  name: '',
  desc: '',
  key: '',
  apiVersion: '',
  resourceName: '',
  mallIdList: '[]',
  indexFileList: '[]',
  argList: '[]',
  promptList: '[]',
  inputList: '[]',
  useIndex: false,
  fileList: '[]',
  file: '',
  vectorUrl: '',
  userPromptList: '[]',
  userInputList: '[]',
  //会话入参需要调整为随机数
  sessionID: '',
  autoCleanToolHistory:false,
  historyMaxCount:0,
  oneCallSessionMaxCount:0
})

const settingFormRules = reactive<FormRules>({
  // idNo: [{ required: true, message: '请输入场景ID', trigger: 'blur' }],
  name: [{ required: true, message: '请输入场景名', trigger: 'blur' }],
  key: [{ required: true, message: '请输入Key值', trigger: 'blur' }],
  apiVersion: [{ required: true, message: '请输入ApiVersion', trigger: 'blur' }],
  resourceName: [{ required: true, message: '请输入资源名称', trigger: 'blur' }],
  // argList: [{ required: true, message: '请新增参数', trigger: 'blur' }],
  fileList: [{ required: false, message: '请上传文件', trigger: 'blur' }],
})
let isCopy = ref(false)

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.map((item: any) => {
      mallList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}

const num = ref(1)
const handleChange = (value: number) => {
  console.log(value)
}

const argListAdd = () => {
  settingForm.argList.push({
    key: '',
    value: '',
    desc: '',
  })
}
const argListDelete = (index) => {
  settingForm.argList.splice(index, 1)
}
const promptListAdd = () => {
  settingForm.promptList.push({
    role: '',
    content: '',
  })
}
const promptListDelete = (index) => {
  settingForm.promptList.splice(index, 1)
}
const inputListAdd = () => {
  settingForm.inputList.push({
    role: '',
    content: '',
  })
}
const inputListDelete = (index) => {
  settingForm.inputList.splice(index, 1)
}
const functionListAdd = () => {
  settingForm.functionList.push({
    name: '',
    description: '',
    parameters: '',
  })
}
const functionListDelete = (index) => {
  settingForm.functionList.splice(index, 1)
}

const userPromptListAdd = () => {
  settingForm.userPromptList.push({
    content: '',
    index: '',
  })
}
const chatListAdd = () => {
  if (!chatData.chatInput) return
  chatData.chatList.push({
    left: '',
    right: chatData.chatInput,
    isLoading: false,
  })
  // 用户提问入参
  settingForm.userInputList.push({
    index: 0,
    content: chatData.chatInput,
  })
  chatData.chatInput = ''
  chatListElement = document.getElementById('chatList')
  if (chatListElement && chatListElement.scrollHeight) {
    setTimeout(() => {
      chatListElement.scrollTop = chatListElement.scrollHeight
    }, 1)
  }
}
const chatListClear = () => {
  chatData.chatList = []
  settingForm.sessionID = ''
}
const userPromptListDelete = (index) => {
  settingForm.userPromptList.splice(index, 1)
}
const uploadChage = (e) => {
  settingFormRules.fileList[0].required = e
}
const hanldeBeforeFiles = (file: { size: number; name: string }) => {
  settingForm.vectorUrl = ''
  settingForm.file = ''
  if (settingForm.fileList.length > 0) {
    ElMessage.error(`只能上传一个文件`)
    return false
  }
  const { size, name } = file
  if (size > uploadFileLimit.size * 1024 * 1024) {
    ElMessage.error(`上传文件的大小不能超过${uploadFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadFileLimit.type.includes(type)) {
    ElMessage.error(`请上传${uploadFileLimit.type}格式!`)
    return false
  }
}
const handleRemoveFiles = (_index) => {
  const uploadFile = settingForm.fileList[_index]
  const i = settingForm.fileList.findIndex((item) => item.uid === uploadFile.uid)
  if (i > -1) {
    settingForm.fileList.splice(i, 1)
  }
}

const handleSuccessFiles = async (options: any) => {
  settingForm.file = options.file
  settingForm.fileList.push({
    name: options.file.name,
    url: '',
  })
}
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      submit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submit = async () => {
  const loading = ElLoading.service({ fullscreen: true })
  let req = new FormData()
  if (settingForm.file) {
    req.append('file', settingForm.file)
  }
  req.append('aiType', settingForm.aiType)
  if (!settingForm.id) {
    req.append('idNo', settingForm.idNo)
  }
  if (!isCopy.value) {
    req.append('idNo', settingForm.idNo)
  }
  if (settingForm.id) {
    if(isCopy.value){
      req.append('referenceIdNo', settingForm.idNo)
    }
    req.append('id', settingForm.id)


    req.append('indexFileList', JSON.stringify(settingForm.indexFileList))
  }
  req.append('desc', settingForm.desc)
  req.append('key', settingForm.key)
  req.append('name', settingForm.name)
  req.append('apiVersion', settingForm.apiVersion)
  req.append('resourceName', settingForm.resourceName)
  req.append('useIndex', settingForm.useIndex)
  req.append('mallIdList', JSON.stringify(settingForm.mallIdList))
  req.append('argList', JSON.stringify(settingForm.argList))
  req.append('inputList', JSON.stringify(settingForm.inputList))
  req.append('promptList', JSON.stringify(settingForm.promptList))
  req.append('functionList', JSON.stringify(settingForm.functionList))
  req.append('autoCleanToolHistory',settingForm.autoCleanToolHistory)
  req.append('historyMaxCount',settingForm.historyMaxCount)
  req.append('oneCallSessionMaxCount',settingForm.oneCallSessionMaxCount)

  const res: any = isCopy.value ? await add(req) : await update(req)
  loading.close()
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    use_Router.back()
  } else {
    ElMessage.error(res.d.msg)
  }
}

const send = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      chatListAdd()

      chatData.chatList.push({
        left: '',
        right: '',
        isLoading: true,
      })
      chatData.isLoading = true
      sendSubmit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

// 生成不会重复的随机数
function generateRandomString(length) {
  const characters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'
  let randomString = ''

  while (randomString.length < length) {
    const randomIndex = Math.floor(Math.random() * characters.length)
    randomString += characters[randomIndex]
  }

  return randomString
}

//处理流式数据块 v1版本
async function handleDataV1(resList, index) {
  try {
    let chatindex = 0
    console.log(resList)
    for (var item in resList) {
      if (!resList[item]) return
      let taskData = resList[item]
      if (taskData.code === 1) {
        let obj = taskData.data
        chatindex = obj.data.choices[0].index

        if (chatData.chatList.hasOwnProperty(index + chatindex)) {
          // 下标已经存在
        } else {
          //下标不存在新增
          let newItem = { left: '', right: '', isLoading: true }
          chatData.chatList.splice(index + chatindex, 0, newItem)
        }
        chatData.chatList[index + chatindex].left = chatData.chatList[index + chatindex].left + obj.data.choices[0].text
        chatData.chatList[index + chatindex].isLoading = false
        await sleep(100)
      } else {
        throw '出错了'
      }
    }
    chatData.chatList = [...chatData.chatList]
  } catch (error) {
    alert(error)
  }
}
//处理流式数据块 v2版本
async function handleDataV2(resList, index) {
  try {
    let chatindex = 0
    console.log(resList)
    for (var item in resList) {
      if (!resList[item]) return
      let taskData = resList[item]
      if (taskData.m === 1 && taskData.d != null && taskData.d.bizCode == 1) {
        let obj = taskData.d
        chatindex = obj.data.choices[0].index

        if (chatData.chatList.hasOwnProperty(index + chatindex)) {
          // 下标已经存在
        } else {
          //下标不存在新增
          let newItem = { left: '', right: '', isLoading: true }
          chatData.chatList.splice(index + chatindex, 0, newItem)
        }
        chatData.chatList[index + chatindex].left = chatData.chatList[index + chatindex].left + obj.data.choices[0].message.content
        chatData.chatList[index + chatindex].isLoading = false
        await sleep(100)
      } else {
        throw '出错了'
      }
    }
    chatData.chatList = [...chatData.chatList]
  } catch (error) {
    alert(error)
  }
}
function sleep(ms) {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

const sendSubmit = async () => {
  var req = {
    ...settingF,
  }
  req.idNo = settingForm.idNo
  req.key = settingForm.key
  req.apiVersion = settingForm.apiVersion
  req.resourceName = settingForm.resourceName
  // 索引文件必传 有上传索引文件 索引文件路径为空 调上传索引文件接口生成向量文件
  if (settingForm.useIndex && settingForm.file && settingForm.vectorUrl === '') {
    let formdata = new FormData()
    formdata.append('key', settingForm.key)
    formdata.append('resourceName', settingForm.resourceName)
    formdata.append('apiVersion', settingForm.apiVersion)
    if (settingForm.file) {
      formdata.append('file', settingForm.file)
    }
    const res: any = await uploadFile(formdata)

    if (res.d.bizCode === 1) {
      settingForm.vectorUrl = res.d.data
      console.log('settingForm.vectorUrl' + settingForm.vectorUrl)
    }
  }
  req.vectorUrl = settingForm.vectorUrl
  req.userPromptList = JSON.stringify(settingForm.userPromptList)
  req.userInputList = JSON.stringify(settingForm.userInputList)
  if (settingForm.sessionID) {
    req.sessionID = settingForm.sessionID
  } else {
    settingForm.sessionID = 'chatDebug' + generateRandomString(10)
    req.sessionID = settingForm.sessionID
  }
  req.aiType = settingForm.aiType

  if (settingForm.id) {
    req.indexFileList = JSON.stringify(settingForm.indexFileList)
  }

  req.useIndex = settingForm.useIndex
  req.argList = JSON.stringify(settingForm.argList)
  req.inputList = JSON.stringify(settingForm.inputList)
  req.promptList = JSON.stringify(settingForm.promptList)

  req.autoCleanToolHistory = settingForm.autoCleanToolHistory
  req.historyMaxCount = settingForm.historyMaxCount
  req.oneCallSessionMaxCount = settingForm.oneCallSessionMaxCount

  //清空用户提问入参
  settingForm.userInputList = []

  console.log(JSON.stringify(req))
  let index = chatData.chatList.length - 1

  var urlVersion = 1;
  var url = `${config.aiApi}/scenario/chatDebug`
  let apiVersionNumber = convertApiVersionToNumber(req.apiVersion);
  if(apiVersionNumber >= 20231201){
    url = `${config.aiApi}/scenario/v2/chatDebug`
    urlVersion = 2;
  }

  fetch(url, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(req),
  })
    .then((response) => {
      if (!response.body) {
        throw new Error('ReadableStream not supported in this browser.')
      }
      const reader = response.body.getReader()
      // 定义处理数据的逻辑
      var resList = []
      const processChunk = ({ done, value }) => {
        if (done) {
          if(urlVersion == 1){
            handleDataV1(resList, index)
          }else{
            handleDataV2(resList, index)
          }
          console.log('Stream finished.')
          chatData.isLoading = false
          return
        }
        // 将收到的数据块转为字符串并处理
        const chunk = new TextDecoder('utf-8').decode(value)
        // const chunk = decodeURIComponent(String.fromCharCode.apply(null, new Uint8Array(value)))
        // 在这里处理数据块
        resList = resList.concat(eval(`([${chunk.replace(/\n/g, ',')}])`))

        // 继续处理下一个数据块
        return reader.read().then(processChunk)
      }
      // 开始处理第一个数据块
      return reader.read().then(processChunk)
    })
    .catch((error) => {
      chatData.isLoading = false
      console.log('Error:', error)
    })
}

const getScenarioInfo = async () => {
  const res: any = await getScenario({ id: settingForm.id })
  if (res.d.bizCode === 1) {
    settingForm.aiType = res.d.data.aiType
    settingForm.apiVersion = res.d.data.apiVersion
    settingForm.argList = res.d.data.argList || []
    settingForm.desc = res.d.data.desc
    settingForm.idNo = res.d.data.idNo
    settingForm.inputList = res.d.data.inputList || []
    settingForm.key = res.d.data.key
    settingForm.name = res.d.data.name
    settingForm.mallIdList = res.d.data.mallIdList || []
    settingForm.indexFileList = res.d.data.indexFileList || []
    settingForm.promptList = res.d.data.promptList || []
    settingForm.functionList = res.d.data.functionList || []
    settingForm.resourceName = res.d.data.resourceName
    settingForm.useIndex = res.d.data.useIndex
    settingForm.autoCleanToolHistory = res.d.data.autoCleanToolHistory
    settingForm.historyMaxCount = res.d.data.historyMaxCount
    settingForm.oneCallSessionMaxCount = res.d.data.oneCallSessionMaxCount
    if (res.d.data.indexFileList && res.d.data.indexFileList.length > 0) {
      settingForm.fileList.push({
        name: res.d.data.indexFileList[0].fileName,
        url: '',
      })
    }
  } else {
    ElMessage.error(res.d.msg)
  }
}

// 将 ApiVersion 转换为数字
function convertApiVersionToNumber(apiVersion) {
      // 检查inputString是否存在
      if (!apiVersion) {
        return 0; // 或者返回空字符串 ''
      }
      // 使用正则表达式匹配日期格式的部分并提取数字
      const result = apiVersion.match(/\d+/g).join('');
      // 将提取后的字符串转换为数字
      const resultNumber = parseInt(result, 10);
      // 返回转换后的数字
      return resultNumber;
}

onMounted(() => {
  // 初始进入后加载数据
  settingForm.id = router.query.id || ''
  isCopy.value = router.query.isCopy === 'true'
  settingForm.sessionID = 'chatDebug' + generateRandomString(10)
  getMallData()
  if (settingForm.id) {
    getScenarioInfo()
  }
  chatListElement = document.getElementById('chatList')
  if (chatListElement && chatListElement.scrollHeight) {
    chatListElement.scrollTop = chatListElement.scrollHeight
  }
})
</script>
<style lang="scss" scoped>
.grey {
  color: #999;
  font-size: 14px;
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}

.chat-lay {
  width: 50%;
  .list {
    height: 400px;
    width: 100%;
    padding: 10px;
    overflow: scroll;
    color: #666;
    .item {
      width: 100%;
      padding: 10px 0;
      display: flex;
      align-items: center;
      &.right {
        justify-content: end;
      }
      .dialog {
        background-color: #f4f4f5;
        border: 1px solid #e9e9eb;
        color: #909399;
        padding: 2px 5px;
        border-radius: 5px;
        font-size: 13px;
        max-width: 600px;
        word-wrap: break-word;
        line-height: 20px;
        &.right {
          background-color: #f0f9eb;
          border: 1px solid #e1f3d8;
          color: #67c23a;
          margin-right: 5px;
        }
      }
    }
  }
  .input-lay {
    display: flex;
    padding: 10px;
    justify-content: space-between;
    align-items: center;
    .input {
      width: 90%;
    }
  }
  border: 2px solid #ebeef5;
}
</style>
