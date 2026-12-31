<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ title }}</h1>
      </div>
      <div class="mg-con-box pd-t-20">
        <div class="field-container">
          <el-row>
            <el-col :span="12">
              <el-form ref="ruleFormRef" label-width="170px" size="large" :model="form" :rules="rules" :status-icon="false">
                <el-row>
                  <div class="sub-title"><h3>基础信息</h3></div>
                </el-row>
                <el-form-item label="权益名称" prop="name">
                  <el-input v-model="form.name" :disabled="isReadonly" placeholder="请输入权益名称" clearable class="wd-400" maxlength="10"  ></el-input>
                </el-form-item>
                <el-form-item label="副标题" prop="subName">
                  <el-input v-model="form.subName" :disabled="isReadonly" placeholder="请输入副标题" clearable class="wd-400" maxlength="10"  ></el-input>
                </el-form-item>
                <el-form-item label="付费会员卡级" prop="cardLevelEle" class="is-required">
                  <el-checkbox-group v-model="form.includeAllCardConfigs" :disabled="isReadonly" style="margin-right: 30px" @change="includeAllCardConfigHandle">
                    <el-checkbox label='1'>全部付费会员</el-checkbox>
                  </el-checkbox-group>
                  <el-checkbox-group v-model="form.supportCardList"  :disabled="isReadonly" @change="memberCardConfigsHandle">
                    <el-checkbox :label="item.ID" :disabled="item.disabled" v-for="item in form.cardLevelList" :key="item.ID">{{ item.CardLevelName }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item label="展示期限" prop="showTime">
                  <el-radio-group v-model="form.showTime" :disabled="isReadonly">
                    <el-radio :label="1" style="width: 100%">长期</el-radio>
                    <el-radio :label="2">
                      <el-date-picker  value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime" v-model="form.showTimeRange" :disabled="isReadonly" type="datetimerange" range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" style="width: 100%" >
                      </el-date-picker>
                    </el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="排序权重" prop="rank">
                  <el-input-number v-model="form.rank" :precision="0" :step="1" :max="9999" :min="0" :disabled="isReadonly" />
                </el-form-item>
                <el-form-item label="权益图标" prop="photo">
                  <div style="width: 100%">
                    <el-upload
                      class="avatar-uploader"
                      action="#"
                      :show-file-list="false"
                      :http-request="handleIconSuccess" :disabled="isReadonly"
                    >
                      <img v-if="imageUrl" :src="imageUrl" class="avatar" />
                      <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
                    </el-upload>
                  </div>
                  <p class="tips">请上传宽、高1:1，最小宽度 200PX，大小在4M以内的图片。</p>
                  <p class="tips">建议尺寸200PX*200PX。支持png/jpg/jpeg/gif格式，RGB模式。</p>
                </el-form-item>
                <el-form-item label="权益详情" prop="content"> 
                  <div class="wd-900">
                    <ckeditor
                      :editor="editor"
                      v-model="form.content"
                      :config="editorConfig"
                      @ready="onEditorReady"
                      @blur="editorBlur"
                    ></ckeditor>
                  </div>
                  <p class="tips" style="margin-top: 10px">若要上传图片，请上传大小在5MB以内的图片。</p>
                </el-form-item>
                <el-row>
                  <div class="sub-title"><h3>权益设置</h3></div>
                </el-row>
                <el-form-item label="权益类型" prop="privilegeType">
                  <div class="auto-tips-p">
                    <el-tooltip :content="tipcontent" :raw-content='true' placement="top-start" effect="dark">
                      <el-icon class="auto-tips"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </div>
                  <el-radio-group v-model="form.privilegeType" :disabled="isReadonly">
                    <el-radio label="3">自动发放类权益</el-radio>
                    <el-radio label="5">参与资格类权益</el-radio>
                    <el-radio label="1">展示类权益</el-radio>
                    <el-radio label="2">第三方权益</el-radio>
                  </el-radio-group>
                </el-form-item>
                <!-- 参与资格类权益 - 选择权益 -->
                <el-form-item label="选择权益" prop="qualificationPrivilege" v-if="form.privilegeType === '5'">
                  <span v-if="form.qualificationPrivilege.Name">{{ '已选择：' + form.qualificationPrivilege.Name }}</span>
                  <span v-else>未选择</span>
                  <el-button type="text" size='small' style="margin-left: 10px" @click="showSelectDialog">选择权益</el-button>
                </el-form-item>
             
                <!-- 自动营销 - 新增营销计划 -->
                <el-form-item label="营销计划" prop="autoPrivilege" v-if="form.privilegeType === '3'">
                  <div style="max-width: 980px">
                    <imsiframe ref="imsref" :imsOptions="imsOptions" :editData="{ planID: planID }" :isReadonly="isReadonly" @table-change="changeImsInfo"/>
                  </div>
                  <div>
                    <p class="tips">选择营销对象时，建议选择“按属性筛选-付费会员等于生效中”，否则可能会引起非付费会员人能享受权益的问题。</p>
                  </div>
                  <div class="exa-box">
                      <el-button type="text" size='large' @mousemove="showimsexa = true" @mouseout="showimsexa = false">示例</el-button>
                      <img class="exa-pic" v-show="showimsexa" src="@/assets/imsexa.png" alt="" srcset="">
                    </div>
                </el-form-item>
                <!-- 权益价值 -->
                 <el-form-item label="权益价值" prop="privilegeCost" v-if="form.privilegeType === '3' || form.privilegeType === '5'">
                  <!-- <el-input v-model="form.privilegeCost" placeholder="请输入权益价值" clearable class="wd-400" maxlength="10" :disabled="isReadonly"></el-input> -->
                  <el-input-number clearable placeholder="请输入权益价值" v-model="form.privilegeCost" auto-complete="off" :precision="2" :controls="false" :disabled="isReadonly"></el-input-number>
                </el-form-item>
                <!-- 是否显示权益领取进度条 -->
                <el-form-item label="是否显示权益领取进度" prop="progressBarVisible" v-if="form.privilegeType === '5'">
                  <el-switch v-model="form.progressBarVisible" :disabled="isReadonly"></el-switch>
                </el-form-item>
                 <!-- 底部按钮是否显示 -->
                <el-form-item label="底部按钮是否显示" prop="bottomMenuVisible" v-if="form.privilegeType === '3' || form.privilegeType === '1'|| form.privilegeType === '2'">
                  <el-switch v-model="form.bottomMenuVisible" :disabled="isReadonly"></el-switch>
                </el-form-item>
                <!-- 底部按钮名称 -->
                <el-form-item label="底部按钮名称" prop="bottomMenuName" v-if="form.bottomMenuVisible && (form.privilegeType === '3' || form.privilegeType === '1'|| form.privilegeType === '2')">
                  <el-input v-model="form.bottomMenuName" placeholder="请输入底部按钮名称" clearable class="wd-400" maxlength="10" :disabled="isReadonly"></el-input>
                </el-form-item>
                <!-- 底部按钮跳转地址 -->
                <el-form-item label="底部按钮跳转地址" prop="bottomMenuUrl" v-if="form.bottomMenuVisible && (form.privilegeType === '3' || form.privilegeType === '1'|| form.privilegeType === '2')">
                  <el-input v-model="form.bottomMenuUrl" placeholder="请输入包含http://或https://协议头的链接地址" clearable class="wd-400" maxlength="100" :disabled="isReadonly"></el-input>
                  <div class="exa-box">
                    <el-button type="text" size='large' @mousemove="showexa = true" @mouseout="showexa = false">示例</el-button>
                    <img class="exa-pic" v-show="showexa" src="@/assets/exa.png" alt="" srcset="">
                  </div>
                </el-form-item>

                <el-form-item class="mg-t-30">
                  <el-button v-if="isReadonly==false" type="primary" @click="saveHandle(ruleFormRef)" :loading="loading">提交</el-button>
                  <el-button plain @click="router.go(-1)">取消</el-button>
                </el-form-item>
              </el-form>
            </el-col>
          </el-row>
        </div>
        <privilegeSelect ref="privilegeSelectref" @getqualificationPrivilege="getqualificationPrivilege" />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { reactive, toRefs, onMounted, ref } from 'vue'
import { EnablePlan, GetIMSProjectID } from '@/api/member'
import { saveOnePrivilege, getOnePrivilege } from '@/api/vip'
import { uploadSuccess, formatImgUrl } from '@/utils/index'
import { useStore } from 'vuex'
import { Plus, QuestionFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import privilegeSelect from '@/views/member/privilegeSelect.vue'
import { imsiframe } from 'ims_market'

import type { ElForm } from 'element-plus'
type FormInstance = InstanceType<typeof ElForm>

import DecoupledEditor from '@ckeditor/ckeditor5-build-decoupled-document'
import '@ckeditor/ckeditor5-build-decoupled-document/build/translations/zh-cn'

import { uploadImg } from '@/utils/img'
import config from '@/utils/config'
class MyUploadAdapter {
  loader: any
  constructor(loader: any) {
    this.loader = loader
  }
  upload() {
    return new Promise((resolve, reject) => {
      this.loader.file.then(
      (file: any) => {
        this.uploadFile(file, resolve, reject)
      })
    })
  }

  uploadFile(file: any, resolve: { (value: unknown): void; (arg0: { default: any }): void }, reject: { (value: unknown): void; (arg0: { default: any }): void }) {
    uploadImg({ file }, { isValid: false, size: 5, unit: 'm' }).then((res) => {
      resolve({ default: res.fullPath })
    }).catch(e => {
      reject(e)
    })
  }
}

export default {
  data() {
    return {
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      editorConfig: {
        toolbar: {
          items: [
            'heading',
            '|',
            'bold',
            'italic',
            'underline',
            'strikethrough',
            'fontFamily',
            'fontsize',
            'fontColor',
            'link',
            'fontBackgroundColor',
            'bulletedList',
            'numberedList',
            'alignment',
            'uploadImage',
            //"imageUpload",
            'insertTable',

            'insertImage',
            'undo',
            'redo',
            'code',
            'subscript',
            'superscript',
            'sourceEditing',
            'specialCharacters',
          ],
          removeItems: ['blockQuote', 'mediaEmbed'],
        },
        link: {
          addTargetToExternalLinks: true,
        },

        shouldNotGroupWhenFull: true,

        placeholder: '请输入模板内容',
        language: 'zh-cn',
        fontSize: {
          options: ['9px', '10px', '11px', '12px', '13px', '14px', '15px'],
        },
        fontColor: {
          // Display 6 columns in the color grid.
          columns: 6,
          // And 12 document colors (2 rows of them).
          documentColors: 12,
        },

      },
      tipcontent: '自动发放类权益：指通过IMS的自动营销计划，根据不同场景不同人群预先设置有针对性的权益发放，可自动化执行。<br />参与资格类权益：指权益具有一定的领取门槛（不是所有人都可以领取），只有获取参与资格才能领取该权益。<br />展示类权益：指纯展示的权益，适用于不需要在线上实现的权益，或在权益页面中只需要展示出即可。<br />第三方权益：指由第三方平台发放的权益（猫酷系统外的其他系统），可在不同的第三方平台上享受相应的权益。'
    }
  },
  components: {
    Plus,
    privilegeSelect,
    imsiframe,
    QuestionFilled,
  },
  setup(): any {
    const uid = useStore().getters.userInfo.ID
    const uname = useStore().getters.userInfo.Name
    const state: any = reactive({
      route: useRoute(),
      router: useRouter(),
      mallId: useStore().getters.mallId,
      ruleFormRef: ref<FormInstance>(),
      title: '新增权益',
      isEdit: false,
      isReadonly:false,
      form: {
        name: '',
        subName: '',
        cardLevelEle: [], // 会员等级选择组件Element
        includeAllCardConfig: false, // 是否全部会员等级
        includeAllCardConfigs: [] as string[], // 是否全部会员等级
        supportCardList: [], // 付费会员卡级选择的集合
        cardLevelList: [], //付费会员所有卡级列表
        showTime: 1,
        showTimeRange: ['', ''],
        showForever: false,
        rank: 0,
        photo: '',
        content: '',
        privilegeType: '',
        qualificationPrivilege: {
          ID: '',
          Name: '',
          url: '',
          type:'',
        },
        autoPrivilege: {
          id: '',
          name: ''
        },
        id: '',
        privilegeCost:null,
        progressBarVisible:false,//是否显示权益领取进度条
        bottomMenuVisible:false,//底部按钮是否显示
        bottomMenuName:"",//底部按钮名称
        bottomMenuUrl:"",//底部按钮跳转地址
      },
      rules: {
        name: [
          { required: true, message: '请输入权益名称', trigger: 'blur' },
        ],
        cardLevelEle: [
          { trigger: 'change', validator: (rules: any, value: any, callback: any) => {
            if(!state.form.includeAllCardConfigs.length && !state.form.supportCardList.length) {
                callback(new Error('请选择付费会员等级'))
              }else {
                callback()
              }
          } }
        ],
        showTime: [
          { required: true, message: '请选择展示期限', trigger: 'change' },
          {
            validator: (rules: any, value: number | string, callback: any) => {
              if(value === 2) {
                if(!state.form.showTimeRange || !state.form.showTimeRange[0]) {
                  callback(new Error('请选择时间范围'))
                }
                callback()
              }else if(value === 0 || value === '') {
                callback(new Error('请选择展示期限'))
              }
              callback()
            }
          }
        ],
        photo: [
          { required: true, message: '请上传权益图标', trigger: 'change' }
        ],
        content: [
          { required: true, message: '请输入权益详情', trigger: 'change, blur' },
          // { trigger: 'change', validator: (rules: any, value: any, callback: any) => {
          //   if(value.includes("<img>")) {
          //     callback(new Error('图片大小最大仅支持5MB及以内'))
          //   } else {
          //     callback()
          //   }
          // } }
        ],
        privilegeType: [
          { required: true, message: '请选择权益类型', trigger: 'change' }
        ],
        qualificationPrivilege: [
          { required: true, message: '请选择权益', trigger: 'change' },
          {
            validator: (rules: any, value: any, callback: any) => {
              if(!value.ID) {
                callback(new Error('请选择权益'))
              }
              callback()
            }
          }
        ],
        autoPrivilege: [
          { required: true, message: '请选择权益', trigger: 'change' },
          {
            validator: (rules: any, value: any, callback: any) => {
              if(!value.id) {
                callback(new Error('请选择权益'))
              }
              callback()
            }
          }
        ],
      },
      imageUrl: '',
      editor: DecoupledEditor,
      imsOptions: {
        domain: config.imsUrl,
        domain_new: config.imsNewUrl,
        mallID: useStore().getters.mallId,
        userInfos: {
          userID: useStore().getters.userInfo.ID,
          userName: useStore().getters.userInfo.Name,
        },
        businessActivityID: '',
        businessType:"MP_VipPrivilege",
        querys:"targetType=3&prop=_member_plus_status,equals,生效中",
        useCDP: process.env.VUE_APP_LOCAL_IMS_CDP === 'true'
      },
      loading: false,
      planID: 0,
      showexa: false,
      showimsexa:false,
    })

    const includeAllCardConfigHandle = (val: string[]) => {
      state.form.includeAllCardConfig = !!val.length
      console.log(val)
      if(val.length) {
        state.form.supportCardList = []
        state.form.cardLevelList.forEach((f: any) => {
          f.disabled = true
        })
      }else {
        state.form.cardLevelList.forEach((f: any) => {
          f.disabled = false
        })
      }
    }

    const memberCardConfigsHandle = (val: string[]) => {
      state.form.cardLevelEle = state.form.supportCardList
      state.form.includeAllCardConfig = !val.length
    }

    const updateStatus = async () => {
      let projectId = ''
      const res1: any = await GetIMSProjectID({
        mallID: state.mallId,
      })
      if (res1.m === 1 && res1.d?.bizCode === 1) {
        projectId = res1.d.data
      }
      await EnablePlan(
        {
          planID: state.form.autoPrivilege.id,
          status: 1,
        },
        { projectID: projectId }
      )
    }

    const saveHandle = (formEl: FormInstance | undefined) => {
      if(state.form.privilegeType === '3') {
        getImsInfo()
      }
      formEl.validate(async (val: boolean) => {
        if(val) {
          state.loading = true

          let autoMarketingRules = []
          let autoMarketingRule={}
          if(state.form.privilegeType === '3') {
            autoMarketingRule = {
              RuleID: state.form.autoPrivilege.id,
              Name: state.form.autoPrivilege.name,
              Cost:state.form.privilegeCost
            }
            autoMarketingRules.push(autoMarketingRule)
          }else if(state.form.privilegeType === '5') {
            autoMarketingRule = {
              RuleID: state.form.qualificationPrivilege.ID,
              Name: state.form.qualificationPrivilege.Name,
              Cost:state.form.privilegeCost,
              Url: state.form.qualificationPrivilege.url,
              Type:state.form.qualificationPrivilege.type,
            }
            autoMarketingRules.push(autoMarketingRule)
          }
          const _data = {
            Content: state.form.content,
            Photo: state.form.photo,
            ID: state.form.id,
            MallId: state.mallId,

            IncludeAllCardConfig: state.form.includeAllCardConfig ,
            
            SupportCardList: state.form.supportCardList.join(','),
            
            PrivilegeType: state.form.privilegeType,
            ShowEndTime: state.form.showTimeRange[1],
            ShowForever: state.form.showTime === 1,
            ShowStartTime: state.form.showTimeRange[0],
            Rank: state.form.rank,
            SubName: state.form.subName,
            Name: state.form.name,
            AutoMarketingRules:autoMarketingRules,
            ProgressBarVisible:state.form.progressBarVisible,
            BottomMenuVisible:state.form.bottomMenuVisible,
            BottomMenuName:state.form.bottomMenuName,
            BottomMenuUrl:state.form.bottomMenuUrl,
          }
          // console.log(_data)
          const res: any = await saveOnePrivilege({..._data})
          state.loading = false
          if(res.m === 1) {
             ElMessage.success('提交成功')
             state.form.id=res.d
              setTimeout(() => {
                  state.router.push({name: 'privilegelist', query: {mallID: state.mallId} })
              }, 500)
              if(state.form.privilegeType === '3' && !state.isEdit) {
                updateStatus()
              }
          }
        }
      })
    }

    const handleIconSuccess = async (obj: any) => {
      uploadSuccess(obj, {minWidth: 200, size: 4, proportion: true})
        .then((res) => {
          const prev = formatImgUrl(res.path, 200, 200)
          state.imageUrl = `${prev}`
          state.form.photo = res.path
          state.ruleFormRef?.validateField('photo')
        })
        .catch((res) => {
          ElMessage.error(res)
        })
    }

    const onEditorReady = (editor: any) => {
      editor.ui.getEditableElement().parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement())
      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }

    const editorBlur = () => {
      state.ruleFormRef?.validateField('content')
    }

    let privilegeSelectref: any = ref()
    const showSelectDialog = () => {
      privilegeSelectref.value?.openHandle()
    }

    const imsref: any = ref()
    const getImsInfo = () => {
      const obj = imsref.value?.getSelectedPlan()
      if(obj && obj.PlanID) {
        state.form.autoPrivilege.id = obj.PlanID
        state.form.autoPrivilege.name = obj.PlanName
      } else {
        state.form.autoPrivilege.id = ''
        state.form.autoPrivilege.name = ''
      }
    }
    const changeImsInfo = () => {
      getImsInfo()
      state.ruleFormRef?.validateField('autoPrivilege')
    }

    const getqualificationPrivilege = (obj: any) => {
      const { ID, Name, url,type } = obj
      state.form.qualificationPrivilege = { ID, Name, url,type }
      state.ruleFormRef?.validateField('qualificationPrivilege')
    }

    const initData = async () => {
      const _request = {
            ID: useRoute().query.id,
            MallID: state.mallId,
          }
      const res: any = await getOnePrivilege( {..._request})
      if(res.m === 1 ) {
        const _data = {...res.d}
        state.form.name = _data.Name
        state.form.subName = _data.SubName
        state.form.includeAllCardConfig = _data.IncludeAllCardConfig
        state.form.includeAllCardConfigs = _data.IncludeAllCardConfig ? ['1'] : []
        if(_data.includeAllCardConfig) {
          includeAllCardConfigHandle(['1'])
        }
        state.form.supportCardList = _data.SupportCardList?_data.SupportCardList.split(',').map((m:any)=>{
              return m-0
        }):[]

        state.form.cardLevelList = _data.CardLevelList.map((m: any) => {
          m.disabled = false
          return m
        })

        state.form.showTime = _data.ShowForever ? 1 : 2
        state.form.showTimeRange = [_data.ShowStartTime, _data.ShowEndTime]
        state.form.showForever = _data.ShowForever
        state.form.rank = _data.Rank
        state.form.photo = _data.Photo
        state.imageUrl = formatImgUrl(_data.Photo, 200, 200)
        state.form.content = _data.Content
        state.form.privilegeType = String(_data.PrivilegeType)
        state.form.id = _data.ID
        state.form.progressBarVisible=_data.ProgressBarVisible
        state.form.bottomMenuVisible=_data.BottomMenuVisible
        state.form.bottomMenuName=_data.BottomMenuName
        state.form.bottomMenuUrl=_data.BottomMenuUrl
        if(state.form.privilegeType === '3') {
          if(_data.AutoMarketingRules!=null)
          {
            var autoMarketingRule=_data.AutoMarketingRules[0]
            state.form.autoPrivilege.id =autoMarketingRule.RuleID
            state.form.autoPrivilege.name = autoMarketingRule.Name
            state.planID = Number(autoMarketingRule.RuleID)

            state.form.privilegeCost=autoMarketingRule.Cost
          }
        }else if(state.form.privilegeType === '5') {
           if(_data.AutoMarketingRules!=null)
          {
            var autoMarketingRule=_data.AutoMarketingRules[0]
            state.form.qualificationPrivilege.ID = autoMarketingRule.RuleID
            state.form.qualificationPrivilege.Name = autoMarketingRule.Name
            state.form.qualificationPrivilege.url = autoMarketingRule.Url
            state.form.qualificationPrivilege.type = autoMarketingRule.Type

            state.form.privilegeCost=autoMarketingRule.Cost
          }
        }
        state.imsOptions.businessActivityID = _data.ID
      }
    }

    onMounted(() => {
      state.isReadonly = useRoute().params.readOnly=="true"?true:false; 

      initData()
      if(useRoute().query.id) {
        state.title = '编辑权益'
        state.isEdit = true
      }else {
        state.title = '新增权益'
        state.isEdit = false
      }
    })

    return {
      ...toRefs(state),
      includeAllCardConfigHandle,
      memberCardConfigsHandle,
      saveHandle,
      handleIconSuccess,
      onEditorReady,
      editorBlur,
      showSelectDialog,
      privilegeSelectref,
      getqualificationPrivilege,
      imsref,
      changeImsInfo,
    }
  }
}
</script>

<style lang="scss">
  .sub-title {
    width: 170px;
    text-align: right;
    padding-right: 40px;
    margin-bottom: 20px;
  }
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
  .el-icon.avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 178px;
    height: 178px;
    text-align: center;
  }
  .avatar {
    width: 178px;
    height: 178px;
    display: block;
  }
  .tips {
    color: #ccc;
    line-height: 18px;
    margin: 2px 0;
    font-size: 12px;
  }
  .exa-box {
    position: relative;
    display: inline-block;
    margin-left: 10px;
    .exa-pic {
      position: absolute;
      z-index: 10000;
      left: 0;
      bottom: 42px;
      box-shadow: 0 0 10px #8c939d;
    }
  }
  .auto-tips-p {
    position: relative;
    .auto-tips {
      position: absolute;
      z-index: 1;
      left: -16px;
      top: -19px;
    }
  }
</style>