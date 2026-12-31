<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-if="isShow">
        <div class="mg-edit-box wd-1000">
          <el-form ref="dataForm" :model="form" label-width="160px" size="large">
            <el-form-item label="商场:" prop="MallID" :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.MallName }}
              </span>
              <el-select
                v-model="form.MallID"
                filterable
                remote
                reserve-keyword
                clearable
                default-first-option
                placeholder="请输入关键词"
                style="width: 60%"
                v-else
              >
                <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID"> </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="所属:" prop="Owner" :rules="{ required: true, message: '请选择所属', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.Owner_Desc }}
              </span>
              <el-select style="width: 60%" v-model="form.Owner" clearable placeholder="请选择所属" v-else>
                <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.Owner" :key="index"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="供应商:" prop="Supplier" :rules="{ required: true, message: '请输入供应商', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.Supplier }}
              </span>
              <el-input v-model="form.Supplier" placeholder="请输入供应商" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="企业ID:" prop="CompanyID">
              <span v-if="type == 2">
                {{ form.CompanyID }}
              </span>
              <el-input v-model="form.CompanyID" placeholder="请输入企业ID" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="账号:" prop="UserId" :rules="{ required: true, message: '请输入账号', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.UserId }}
              </span>
              <el-input v-model="form.UserId" placeholder="请输入账号" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="密码:" prop="Password">
              <span v-if="type == 2">
                {{ form.Password }}
              </span>
              <el-input v-model="form.Password" placeholder="请输入密码" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="短信类型:" prop="SmsType" :rules="{ required: true, message: '请选择短信类型', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.SmsType_Desc }}
              </span>
              <el-select style="width: 60%" v-model="form.SmsType" clearable placeholder="请选择短信类型" v-else>
                <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsType" :key="index"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="发送类型:" prop="SmsSendType" :rules="{ required: true, message: '请选择发送类型', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.SmsSendType_Desc }}
              </span>
              <el-select style="width: 60%" v-model="form.SmsSendType" clearable placeholder="请选择发送类型" v-else>
                <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsSendTypeEnum" :key="index"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="群发符号:" prop="SmsNonstandard.MobileSpit" v-if="form.SmsSendType == 1">
              <span v-if="type == 2">
                {{ form.MobileSpit }}
              </span>
              <el-input v-model="form.SmsNonstandard.MobileSpit" placeholder="群发符号" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="单次群发数量:" prop="SmsNonstandard.MaxMobiles" v-if="form.SmsSendType == 1">
              <span v-if="type == 2">
                {{ form.MaxMobiles }}
              </span>
              <el-input v-model="form.SmsNonstandard.MaxMobiles" placeholder="单次群发数量" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="签名:" prop="Sign">
              <span v-if="type == 2">
                {{ form.Sign }}
              </span>
              <el-input v-model="form.Sign" placeholder="签名" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="短信模板:" prop="SmsNonstandard.SMSContentTemplate">
              <span v-if="type == 2">
                {{ form.SMSContentTemplate }}
              </span>
              <el-input v-model="form.SmsNonstandard.SMSContentTemplate" placeholder="短信模板" style="width: 60%" v-else></el-input>
              <span class="custom-prompt" style="color: #f56c6c" v-if="type != 2">{0}代表短信内容,请勿删除</span>
            </el-form-item>
            <el-form-item label="接口地址:" prop="BaseUrl" :rules="{ required: true, message: '请输入接口地址', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.BaseUrl }}
              </span>
              <el-input v-model="form.BaseUrl" placeholder="接口地址" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="接口类型:" prop="SmsNonstandard.SMSInterfaceType" :rules="{ required: true, message: '请选择接口类型', trigger: 'blur' }">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.SMSInterfaceType_Desc }}
              </span>
              <el-select v-model="form.SmsNonstandard.SMSInterfaceType" clearable placeholder="请选择接口类型" style="width: 60%" v-else>
                <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SMSInterfaceType" :key="index"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="短信内容:" prop="SmsNonstandard.WebServiceTemplate" :rules="{ required: true, message: '请输入接口地址', trigger: 'blur' }" v-if="form.SmsNonstandard.SMSInterfaceType!=1">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.WebServiceTemplate }}
              </span>
              <el-input type="textarea" rows="8" placeholder="请输入内容" v-model="form.SmsNonstandard.WebServiceTemplate" style="width: 60%" v-else>
              </el-input>
            </el-form-item>
            <el-form-item label="参数:">
              <el-button type="primary" @click.prevent="addSmsNonstandardArg">新 增</el-button>
            </el-form-item>
            <el-form-item>
              <el-table :data="form.SmsNonstandard.SmsNonstandardArgs" style="width: 80%">
                <el-table-column prop="Name" label="名称" width="230"> </el-table-column>
                <el-table-column prop="Value" label="值">
                  <template v-slot="{ row }">
                    <span v-if="type == 2">
                      {{ row.Value }}
                    </span>
                    <el-input v-model="row.Value" placeholder="值" v-else></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="" label="操作" width="180" v-if="type != 2">
                  <template v-slot="{ $index }">
                    <el-button type="text" size="small" @click="form.SmsNonstandard.SmsNonstandardArgs.splice($index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="短信内容编码:" prop="SmsNonstandard.ContentEncoding">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ContentEncoding }}
              </span>
              <el-input v-model="form.SmsNonstandard.ContentEncoding" placeholder="短信内容编码" style="width: 60%" v-else></el-input>
              <span class="custom-prompt" v-if="type != 2">httpget默认会编码发送 </span>
            </el-form-item>
            <el-form-item label="短信内容特殊处理:" prop="SmsNonstandard.ContentEncodingOther">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ContentEncodingOther }}
              </span>
              <el-input v-model="form.SmsNonstandard.ContentEncodingOther" placeholder="短信内容特殊处理" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="Http内容类型:" prop="SmsNonstandard.ContentType">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ContentType }}
              </span>
              <el-select
                v-model="form.SmsNonstandard.ContentType"
                filterable
                allow-create
                default-first-option
                placeholder="Http内容类型"
                style="width: 60%"
                v-else
              >
                <el-option label="application/json;charset=UTF-8" value="application/json;charset=UTF-8"> </el-option>
                <el-option label="text/xml" value="text/xml"> </el-option>
                <el-option label="text/xml; charset=utf-8" value="text/xml; charset=utf-8"> </el-option>
                <el-option label="application/x-www-form-urlencoded" value="application/x-www-form-urlencoded"> </el-option>
                <el-option label="application/json" value="application/json"> </el-option>
              </el-select>
              <span class="custom-prompt" v-if="type != 2">例:text/xml|text/xml;charset=utf-8|application/x-www-form-urlencoded(默认)</span>
            </el-form-item>
            <el-form-item label="Http UserAgent:" prop="SmsNonstandard.UserAgent">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.UserAgent }}
              </span>
              <el-input v-model="form.SmsNonstandard.UserAgent" placeholder="Http UserAgent" style="width: 60%" v-else></el-input>
              <span class="custom-prompt" v-if="type != 2"
                >Mozilla/5.0(Windows NT 6.1)AppleWebKit/534.30(KHTML, like Gecko)Chrome/12.0.742.100 Safari/534.30(默认)|空</span
              >
            </el-form-item>
            <el-form-item label="自定义HttpHeader:" prop="SmsNonstandard.Headers">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.Headers }}
              </span>
              <el-input v-model="form.SmsNonstandard.Headers" placeholder="自定义HttpHeader" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="Http协议编码:" prop="SmsNonstandard.HttpEncoding">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.HttpEncoding }}
              </span>
              <el-input v-model="form.SmsNonstandard.HttpEncoding" placeholder="Http协议编码" style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="结果路径:" prop="SmsNonstandard.ResultPath">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ResultPath }}
              </span>
              <el-input v-model="form.SmsNonstandard.ResultPath"  style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="正确返回:" prop="SmsNonstandard.TrueResult">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ResultPath }}
              </span>
              <el-input v-model="form.SmsNonstandard.TrueResult"  style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="正确包含:" prop="SmsNonstandard.TrueResultContain">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.TrueResultContain }}
              </span>
              <el-input v-model="form.SmsNonstandard.TrueResultContain"  style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="唯一标识路径:" prop="SmsNonstandard.MsgIdPath">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.MsgIdPath }}
              </span>
              <el-input v-model="form.SmsNonstandard.MsgIdPath"  style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="异常路径:" prop="SmsNonstandard.ExceptionPath">
              <span v-if="type == 2">
                {{ form.SmsNonstandard.ExceptionPath }}
              </span>
              <el-input v-model="form.SmsNonstandard.ExceptionPath"  style="width: 60%" v-else></el-input>
            </el-form-item>
            <el-form-item label="异常返回值:">
              <el-button type="primary" @click.prevent="addWsException">新 增</el-button>
            </el-form-item>
            <el-form-item>
              <el-table :data="form.SmsNonstandard.WsExceptions" style="width: 80%">
                <el-table-column prop="Name" label="异常代码">
                  <template v-slot="{ row, $index }">
                    <el-form-item
                      label=""
                      :prop="'SmsNonstandard.WsExceptions.' + $index + '.Name'"
                      :rules="{ required: true, message: '请输入异常代码', trigger: 'blur' }"
                      label-width="0"
                    >
                      <span v-if="type == 2">
                        {{ row.Name }}
                      </span>
                      <el-input v-model="row.Name" placeholder="异常代码" v-else></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column prop="Value" label="异常提示">
                  <template v-slot="{ row }">
                    <span v-if="type == 2">
                      {{ row.Value }}
                    </span>
                    <el-input v-model="row.Value" placeholder="异常提示" v-else></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="" label="操作" width="180" v-if="type != 2">
                  <template v-slot="{ $index }">
                    <el-button type="text" size="small" @click="form.SmsNonstandard.WsExceptions.splice($index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="结果获取方式:" prop="ThirdPushMethod" >
              <span v-if="type == 2">
                {{ form.ThirdPushMethod_Desc }}
              </span>
              <el-select v-model="form.ThirdPushMethod" clearable placeholder="请选择短信发送结果的推送方式（需要单独对接）" style="width: 60%" v-else>
                <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.ThirdPushMethodEnum" :key="index"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="结果获取地址:" prop="ReportUrl" v-if="form.ThirdPushMethod">
              <span v-if="type == 2">
                {{ form.ReportUrl }}
              </span>
              <el-input v-model="form.ReportUrl"  style="width: 60%" v-else></el-input>
              <template v-if="type != 2">
                <span class="custom-prompt" v-if="form.ThirdPushMethod==1"
                >接收结果推送的接口地址（猫酷提供）</span
              >
              <span class="custom-prompt" v-if="form.ThirdPushMethod==2"
                >拉取结果状态的接口地址（供应商提供）</span
              >
              </template>

            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click.prevent="onSubmit">保 存</el-button>
              <el-button @click="$router.back()">返 回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog v-model="smsNonstandardArgsDialog" title="添加字符串参数">
      <el-form :model="smsNonstandardArgsForm" label-width="160px" size="large">
        <el-form-item label="名称">
          <el-select v-model="smsNonstandardArgsForm.Name" placeholder="请选择" filterable allow-create default-first-option style="width: 60%">
            <el-option :label="item" :value="item" v-for="(item, index) in nonstandardArgs" :key="index" />
          </el-select>
        </el-form-item>
        <el-form-item label="值">
          <el-input v-model="smsNonstandardArgsForm.Value" autocomplete="off" style="width: 60%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="smsNonstandardArgsDialog = false">取消</el-button>
          <el-button type="primary" @click="saveSmsNonstandardArgs"> 确定 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
  

<script lang="ts">
import { getSmsSetting, updateSmsSetting } from '@/api/smsSetting'
import { getEnumDataDict,getAllMallListV2 } from '@/api/common'
import { useStore } from 'vuex'
import { useRouter, useRoute } from 'vue-router'
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Edit, Plus } from '@element-plus/icons-vue'

export default defineComponent({
  setup() {
    const store = useStore()
    const router = useRouter()
    const route = useRoute()
    let dataForm = ref(null)
    let title = ref('礼品新增')
    let mallList: any = ref([])
    let nonstandardArgs: any = ref([
      '帐号',
      '密码',
      '密码(组合)',
      '密码(MD5加密)',
      '密码(MD5加密大写)',
      '手机号',
      '短信内容',
      '短信内容（code）',
      '短信内容(GBK编码)',
      '短信内容(UTF8编码)',
      '短信内容(UTF8-Base64)',
      '短信内容(Base64)',
      '短信内容Base64',
      'GuidToStringN',
      'Guid',
      '时间戳',
      '时间戳(MMddHHmmss)',
      'MD5(UserId+Password+时间戳毫秒)',
      '签名MD5',
      '签名MD5L',
      '密码MD5（密码+时间）',
      '密码MD5（密码MD5+时间）',
      '签名MD5-2',
      '流水号',
      '时间戳1',
      '时间戳（毫秒）',
    ])
    let form: any = ref({
      id: '',
      MallID: '',
      SmsNonstandard: {
        SMSContentTemplate:"{0}"
      },
      Owner:''
    })
    let smsNonstandardArgsForm: any = ref({
      Name: '',
      Value: '',
    })
    let type: any = ref(0)
    let selectLoading = ref(false)
    let smsNonstandardArgsDialog = ref(false)
    let enumDataDict: any = ref({})
    let getAllMall = async () => {
      let res: any = await getAllMallListV2()
      if (res.d) mallList.value = res.d
    }
    let isShow=ref(false)
    onMounted(async () => {
      getEnumDict()
      let res: any = await getAllMallListV2()
      if (res.d) mallList.value = res.d
      var typeStr = route.query.type?.toString() || '0'
      type.value = parseInt(typeStr)
      if (route.query.id && route.query.id != '0') {
        // 编辑
        let ret: any = await getSmsSetting({ id: route.query.id })
        var formData = ret.d.data
        if (formData) {
          formData.SmsNonstandard = formData.SmsNonstandard || {}
          if (route.query.type && route.query.type == '1') {
            formData.MallID = ''
            formData.MallName = ''
            formData.id = ''
          } else {
            if (!formData.MallName) {
            } else {
              let malls= mallList.value
              malls.push(
                {
                  MallID: formData.MallID,
                  MallName: formData.MallName,
                }),
              mallList.value=malls
            }
          }
          form.value = formData
        }
      }
      isShow.value=true
    })

    let onSubmit = async () => {
      ;(dataForm as any).value.validate(async (valid: boolean) => {
        if (valid) {
          mallList.value.some((item: any) => {
            if (item.MallID == form.value.MallID) {
              form.value.MallName = item.MallName
              return true
            } else {
              return false
            }
          })
          let res: any = await updateSmsSetting(form.value)
          if (res.m == 1 && res.d.bizCode == 1) {
            ElMessage({
              message: '保存成功',
              type: 'success',
              onClose: () => {
                router.back()
              },
              duration: 700,
            })
          } else {
            ElMessage({
              message: res.d.msg,
              type: 'error',
              duration: 700,
            })
          }
        }
      })
    }
    let getEnumDict = async () => {
      let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsSendTypeEnum,Owner,SmsType,SmsState,SMSInterfaceType,ThirdPushMethodEnum' }))
      if (response.m == 1 && response.d && response.d.data) {
        enumDataDict.value = { ...response.d.data }
      }
    }

    let saveSmsNonstandardArgs = () => {
      let smsNonstandard = form.value.SmsNonstandard
      let smsNonstandardArgs = smsNonstandard.SmsNonstandardArgs || []
      smsNonstandardArgs.push({ ...smsNonstandardArgsForm.value })
      smsNonstandard.SmsNonstandardArgs = smsNonstandardArgs
      form.SmsNonstandard = smsNonstandard
      smsNonstandardArgsDialog.value = false
    }

    let addSmsNonstandardArg = () => {
      smsNonstandardArgsDialog.value = true
    }
    let addWsException = () => {
      let smsNonstandard = form.value.SmsNonstandard
      let WsExceptions = smsNonstandard.WsExceptions || []
      WsExceptions.push({
        Name: '',
        Value: '',
      })
      smsNonstandard.WsExceptions = WsExceptions
      form.SmsNonstandard = smsNonstandard
    }
    return {
      Plus,
      title,
      mallList,
      form,
      selectLoading,
      dataForm,
      onSubmit,
      enumDataDict,
      smsNonstandardArgsDialog,
      smsNonstandardArgsForm,
      saveSmsNonstandardArgs,
      addSmsNonstandardArg,
      nonstandardArgs,
      addWsException,
      type,
      isShow
    }
  },
})
</script>
<style>
.custom-prompt {
  display: block;
  width: 100%;
  color: #909399;
  font-size: 13px;
  line-height: 14px;
}
.avatar-uploader .el-upload {
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
}

.avatar-uploader .el-upload:hover {
  border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
}
.avatar-uploader .avatar {
  width: 178px;
  height: 178px;
  display: block;
}
</style>