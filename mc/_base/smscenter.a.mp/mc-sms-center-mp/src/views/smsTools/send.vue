
import { ITEM_RENDER_EVT } from 'element-plus/es/components/virtual-list/src/defaults';
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-if="isShow">
        <div class="mg-edit-box wd-1000">
          <el-form ref="dataForm" :model="form" label-width="160px" size="large">
            <el-form-item label="项目:" prop="MallID" :rules="{ required: true, message: '请选择项目', trigger: 'blur' }">
              <el-select
              v-model="form.MallID"
                    filterable
                    remote
                    reserve-keyword
                    clearable
                    placeholder="请输入关键词"
                    default-first-option
                    style="width: 60%"
              >
                <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID"> </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="发送类型:" prop="SmsSendType" :rules="{ required: true, message: '请选择发送类型', trigger: 'blur' }">
              <el-select style="width: 60%" v-model="form.SmsSendType" clearable placeholder="请选择发送类型">
                <el-option :value="0" label="验证短信"></el-option>
                <el-option :value="1" label="营销短信"></el-option>
                <el-option :value="2" label="单发营销"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="手机号:" prop="Mobile" :rules="{ required: true, message: '请输入手机号', trigger: 'blur' }" v-if="form.SmsSendType!=1">
              <el-input v-model="form.Mobile" placeholder="请输入手机号" style="width: 60%"></el-input>
            </el-form-item>
            <el-form-item label="手机号:" prop="Mobiles" :rules="{ required: true, message: '请输入手机号', trigger: 'blur' }" v-if="form.SmsSendType==1"> 
              <el-button type="primary" @click.prevent="addMobiles">添加</el-button>
            </el-form-item>
            <el-form-item label="" :prop="'Mobiles.'+index" :rules="{ required: true, message: '请输入手机号', trigger: 'blur' }"  v-for="(item,index) in form.Mobiles" v-if="form.SmsSendType==1"> 
                  <el-input v-model="form.Mobiles[index]" placeholder="请输入手机号" style="width: 60%"></el-input>
            </el-form-item>
            <el-form-item label="短信内容:" prop="Message" :rules="{ required: true, message: '请输入短信内容', trigger: 'blur' }">
                <el-input v-model="form.Message" placeholder="请输入短信内容" style="width: 60%"></el-input>
              </el-form-item>
            <el-form-item>
              <el-button type="primary" @click.prevent="onSubmit">调用</el-button>
            </el-form-item>
            <el-form-item v-if="jsonData">
              <pre v-html="syntaxHighlight(jsonData)" class="custom-json-pre"></pre>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
  

<script lang="ts">
import { getEnumDataDict,getAllMallListV2 } from '@/api/common'
import { send } from '@/api/smsTools'
import { defineComponent, ref, reactive, onMounted } from 'vue'
import {  Plus } from '@element-plus/icons-vue'

export default defineComponent({
  setup() {
    let dataForm = ref(null)
    let mallList: any = ref([])
    let jsonData: any = ref(null)
    let form: any = ref({
      Message: '',
      MallID: '',
      Mobile: "",
      Mobiles:[""],
      e: 1,
      Source:"模拟发送",
      SmsSendType:'',
    })
    let enumDataDict: any = ref({})
    let getMallList = async () => {
      let res: any = await getAllMallListV2()
      if (res.d) mallList.value = res.d
    }
    let isShow=ref(false)
    onMounted(async () => {
      getEnumDict()
      getMallList()
      isShow.value=true
    })

    let onSubmit = async () => {
      ;(dataForm as any).value.validate(async (valid: boolean) => {
        if (valid) {
          let res: any = await send(form.value)
          jsonData.value = res;
        }
      })
    }
    let getEnumDict = async () => {
      let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsSendTypeEnum' }))
      if (response.m == 1 && response.d && response.d.data) {
        enumDataDict.value = { ...response.d.data }
      }
    }
    let syntaxHighlight: any = (json: any) => {
      if (!json) {
        return ''
      }
      if (typeof json != 'string') {
        json = JSON.stringify(json, undefined, 2)
      }
      json = json.replace(/&/g, '&').replace(/</g, '<').replace(/>/g, '>')
      return json.replace(/("(\\u[a-zA-Z0-9]{4}|\\[^u]|[^\\"])*"(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d*)?(?:[eE][+\-]?\d+)?)/g, (match: any) => {
        var cls = 'number'
        if (/^"/.test(match)) {
          if (/:$/.test(match)) {
            cls = 'key'
          } else {
            cls = 'string'
          }
        } else if (/true|false/.test(match)) {
          cls = 'boolean'
        } else if (/null/.test(match)) {
          cls = 'null'
        }
        return '<span class="' + cls + '">' + match + '</span>'
      })
    }
    let addMobiles = () => { 
      var mobiles = form.value.Mobiles
      mobiles.push("")
      form.value.Mobiles=mobiles
    }
    return {
      Plus,
      mallList,
      form,
      dataForm,
      onSubmit,
      enumDataDict,
      isShow,
      jsonData,
      syntaxHighlight,
      addMobiles
    }
  },
})
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.custom-json-pre {
  width: 100%;
  overflow-y: auto;
  max-height: 400px;
  display: block;
  padding: 9.5px;
  margin: 0 0 10px;
  font-size: 13px;
  line-height: 1.428571429;
  color: #333;
  word-break: break-all;
  word-wrap: break-word;
  background-color: #f5f5f5;
  border: 1px solid #ccc;
  border-radius: 4px;
}

.custom-json-pre .string {
  color: green;
}

.custom-json-pre .number {
  color: darkorange;
}

.custom-json-pre .boolean {
  color: blue;
}

.custom-json-pre .null {
  color: magenta;
}

.custom-json-pre .key {
  color: red;
}
.el-custom-form-item{
  margin-bottom: 0px;
}
.el-dialog__body {
    padding: 10px;
}
</style>