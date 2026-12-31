<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="route.meta.title" />
      <div class="mg-con-box pd-t-20">
        <div class="field-container">
          <el-row :gutter="100">
            <el-col :span="12">
              <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules" :hide-required-asterisk="true">
                <el-form-item label="配置平台"> {{ MiniAppType[appType] }} </el-form-item>
                <el-form-item label="平台应用ID"> {{ appId }} </el-form-item>
                <el-form-item label="对外联系方式" :prop="concatprop">
                  <el-row :gutter="10">
                    <el-col :span="6">
                      <el-select v-model="form.concattype" placeholder="请选择对外联系方式" @change="typeChangeHandle">
                        <el-option v-for="item in ConcatOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                      </el-select>
                    </el-col>
                    <el-col :span="18">
                      <el-input
                        v-model="form.concatvalue"
                        v-show="![1, 2].includes(form.concattype)"
                        placeholder="请输入"
                        :disabled="isEdit"
                        clearable
                        class=""
                      ></el-input>
                      <el-input v-model="form.email" v-show="form.concattype == 1" placeholder="请输入" :disabled="isEdit" clearable class=""></el-input>
                      <el-input v-model="form.mobile" v-show="form.concattype == 2" placeholder="请输入" :disabled="isEdit" clearable class=""></el-input>
                    </el-col>
                  </el-row>
                  <p class="mg-t-5 field-tip" style="line-height: normal; color: rgb(144, 146, 148)">
                    用户可在微信处获取您填写的该联系方式，以便用户行使查阅、复制、更正、删除等法定权利
                  </p>
                </el-form-item>

                <el-form-item label="隐私字段">
                  <p class="field-tip field-li mg-t-9">
                    请您按实际业务使用情况按法规在下列字段中勾选所有采集的用户信息，并填写信息使用目的，部分字段使用目的已预置，可自行修改。
                  </p>
                  <p class="mg-t-5 field-tip field-li">已经勾选且不可取消的为必填字段，必须填写使用目的</p>
                  <p class="mg-t-5 field-tip field-li">无需再带上“为了”或者“用于”这些字眼，小程序端的显示格式是为了xxx，因此只需要直接填写用途即可。</p>
                </el-form-item>

                <el-form-item
                  class="field-item"
                  label=" "
                  v-for="(item, index) in form.privacyFieldList"
                  :key="`${index}_field`"
                  :prop="'privacyFieldList.' + index + '.fieldValue'"
                  :rules="[{ required: item.isRequired, message: `请输入${item.fieldDesc}`, trigger: 'blur' }]"
                >
                  <span class="field-label">
                    <el-checkbox
                      v-model="item.checked"
                      :label="item.fieldDesc"
                      @change="fieldCheckedHandle(index, $event)"
                      :disabled="item.isRequired"
                    ></el-checkbox>
                  </span>
                  <el-input
                    v-model="item.fieldValue"
                    :placeholder="`请输入\''${item.fieldDesc}\''收集与使用目的`"
                    :disabled="isEdit"
                    clearable
                    class=""
                    maxlength="30"
                    @blur="blurHandle(index, $event)"
                    @input="inputHandle(index, $event)"
                    @clear="clearHandle(index)"
                    show-word-limit
                  ></el-input>
                  <p class="field-tip" v-if="item.remark">{{ item.remark }}</p>
                </el-form-item>
                <el-form-item class="mg-t-30">
                  <el-button type="primary" @click="saveHandle">保存</el-button>
                  <el-button plain @click="router.go(-1)">取消</el-button>
                </el-form-item>
              </el-form>
            </el-col>
            <el-col :span="12">
              <div class="">
                <p class="field-tip mg-t-9">说明：</p>
                <p class="mg-t-5 field-tip">
                  1. 此处隐私字段配置后，会在小程序的更多资料页和授权弹窗右上角的i展示。填写的信息使用目的，也会直接展示在对应的授权弹窗中。
                </p>
                <p class="mg-t-5 field-tip">2. 修改保存配置后，不会立即在现网版本的小程序生效，需要重新提交代码审核，且需要重新将代码发布上线才会生效</p>
                <img :src="FieldImg" class="field-img mg-t-20" />
              </div>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter, useRoute, LocationQueryValue } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { savePrivacyFields, getPrivacySetting } from '@/api/liteapp'
import { ConcatOptions, MiniAppType } from '@/utils/common'
import _ from 'lodash'
import PageHead from '@/components/PageHead/index.vue'
import { Checked } from '@element-plus/icons'
const FieldImg = require('@/assets/field.png')

export default defineComponent({
  components: {
    PageHead,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()

    let mallId: number = store.getters.mallId
    let appId: string | LocationQueryValue[] = route.query.appId || ''
    let appType = Number(route.query.miniAppType)
    let miniAppId = Number(route.query.miniAppId)

    let form = reactive({
      id: '',
      concattype: 1,
      concatvalue: '',
      email: '',
      mobile: '',
      privacyFieldList: [{ fieldValue: '', isRequired: false, checked: false }],
    })

    // 手机验证
    const validateMobile = (rule: any, value: string, callback: (arg?: Error) => void) => {
      if (rule.required && value == '') {
        callback(new Error('请输入手机号码'))
      } else if (value && /^\d{11}$/.test(value) == false) {
        callback(new Error('请输入正确格式的手机号码'))
      } else {
        callback()
      }
    }

    // 邮箱验证
    const validateEmail = (rule: any, value: string, callback: (arg?: Error) => void) => {
      if (rule.required && value == '') {
        callback(new Error('请输入邮箱'))
      } else if (value && /\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*/.test(value) == false) {
        callback(new Error('请输入正确格式的邮箱'))
      } else {
        callback()
      }
    }

    let rules = reactive({
      email: [{ validator: validateEmail, required: true, trigger: 'blur' }],
      mobile: [{ validator: validateMobile, required: true, trigger: 'blur' }],
    })

    let rform = ref(null)

    let concatprop = ref('email')
    let typeChangeHandle = (val: number) => {
      let arr = ['', 'email', 'mobile']
      concatprop.value = arr[val]
      ;(rform as any).value.clearValidate(['email', 'mobile'])
    }
    let saveHandle = () => {
      ;(rform as any).value.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }

        let { concattype: contractType, concatvalue: contractAddress, email, mobile, id, privacyFieldList } = form
        switch (contractType) {
          case 1:
            contractAddress = email
            break
          case 2:
            contractAddress = mobile
            break
        }
        let contractList = [{ contractType, contractAddress }]
        let arr = privacyFieldList.filter((item) => item.checked)
        let fieldList = arr.map((item: any) => ({ privacyFieldContext: item.fieldValue, privacyFieldType: item.privacyFieldType }))
        let data = { id, mallId, appId, miniAppId, miniAppType: appType, contractList, privacyFieldList: fieldList }
        let res: any = await savePrivacyFields(data)
        let m = res.m
        if (m == 1) {
          ElMessage({
            type: 'success',
            message: '保存成功!',
            offset: 200,
            onClose: () => {
              router.push({
                name: 'LiteappIndex',
                query: { mallID: store.getters.mallId },
              })
            },
          })
        }
      })
    }

    //清除操作
    let clearHandle = (index: number) => {
      let isRequired = form.privacyFieldList[index].isRequired
      if (!isRequired) {
        form.privacyFieldList[index].checked = false
      }
    }

    let blurHandle = (index: number, e: any) => {
      let isRequired = form.privacyFieldList[index].isRequired
      if (!isRequired && e.target.value) {
        form.privacyFieldList[index].checked = true
      }
    }

    let inputHandle = (index: number, val: string) => {
      let isRequired = form.privacyFieldList[index].isRequired
      if (!val && !isRequired) {
        form.privacyFieldList[index].checked = false
      }
    }

    let fieldCheckedHandle = (index: number, checked: boolean) => {
      let privacyFieldList: Array<any> = form.privacyFieldList
      let defaulttxt = privacyFieldList[index].defaultValue
      //form.privacyFieldList[index].isRequired = checked
      checked ? (form.privacyFieldList[index].fieldValue = defaulttxt) : (form.privacyFieldList[index].fieldValue = '')
    }

    let getPrivacy = async () => {
      if (!mallId) {
        return
      }
      let data = { mallId, appId, miniAppType: appType }
      let res: any = await getPrivacySetting(data)
      let { contractType = 1, contractAddress = '' } = res?.d?.contractList[0] || { contractType: 1 }
      form.id = res?.d?.id
      form.concattype = contractType
      let privacyFieldList = res?.d?.privacyFieldList
      privacyFieldList.forEach((item: any) => {
        let value = item.fieldValue
        let isRequired = item.isRequired
        let defaultValue = item.defaultValue

        if (isRequired && !value) {
          item.fieldValue = defaultValue
        }
        item.checked = value || isRequired ? true : false
      })
      form.privacyFieldList = privacyFieldList

      switch (contractType) {
        case 1:
          concatprop.value = 'email'
          form.email = contractAddress
          break
        case 2:
          form.mobile = contractAddress
          concatprop.value = 'mobile'
          break
        default:
          concatprop.value = ''
          form.concatvalue = contractAddress
      }
    }

    onMounted(() => {
      getPrivacy()
    })
    return {
      form,
      rules,
      ConcatOptions,
      FieldImg,
      typeChangeHandle,
      saveHandle,
      rform,
      concatprop,
      route,
      router,
      fieldCheckedHandle,
      MiniAppType,
      appId,
      appType,
      clearHandle,
      inputHandle,
      blurHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
.cfield-input {
}
.field-input {
  max-width: 450px;
}
.field-img {
  width: 100%;
  max-width: 700px;
}
.field-container {
  display: flex;
}
.field-tip {
  color: #909294;
  line-height: normal;
}
.field-label {
  display: inline-block;
}

:deep(.field-item) {
  .el-checkbox__input.is-disabled + span.el-checkbox__label {
    color: #409eff;
    cursor: default;
  }
  .el-form-item__error {
    // margin-left: 95px;
  }
}
</style>
