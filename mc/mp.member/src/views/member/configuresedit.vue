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
                <el-form-item label="权益分类" prop="privilegeCategory">
                  <el-select v-model="form.privilegeCategory" class="wd-400" clearable filterable placeholder="请选择权益分类">
                    <el-option v-for="item in memberCategoryList" :value="item.value" :label="item.label" :key="item.label"></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item label="权益名称" prop="title">
                  <el-input v-model="form.title" placeholder="请输入权益名称" clearable class="wd-400" maxlength="20"></el-input>
                </el-form-item>
                <el-form-item label="权益简介" prop="subTitle">
                  <el-input v-model="form.subTitle" placeholder="请输入权益简介" clearable class="wd-400" maxlength="400"></el-input>
                </el-form-item>
                <!-- <el-form-item label="适用范围" prop="cardConfigs">
                  <el-radio-group v-model="form.cardConfigs" @change="cardConfigsHandle">
                    <el-radio label="1">会员</el-radio>
                    <el-radio label="2">非会员</el-radio>
                  </el-radio-group>
                </el-form-item> -->
                <el-form-item label="可解锁卡级" prop="memberCardConfigs" class="is-required">
                  <!-- <el-checkbox-group v-model="form.includeAllCardConfigs" style="margin-right: 30px" @change="includeAllCardConfigHandle">
                    <el-checkbox label="1">全部会员等级</el-checkbox>
                  </el-checkbox-group> -->
                  <!-- <el-radio-group v-model="form.memberCardConfigs" @change="memberCardConfigsHandle"> -->
                  <el-radio-group v-model="form.memberCardConfigs">
                    <el-radio :label="item.cardConfigId" :disabled="item.disabled" v-for="item in form.memberCardList" :key="item.cardConfigId">{{
                      item.title
                    }}</el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="展示期限" prop="showTime">
                  <el-radio-group v-model="form.showTime">
                    <el-radio :label="1" style="width: 100%">长期</el-radio>
                    <el-radio :label="2">
                      <el-date-picker
                        value-format="YYYY-MM-DD HH:mm:ss"
                        :default-time="defaultTime"
                        v-model="form.showTimeRange"
                        type="datetimerange"
                        range-separator="-"
                        start-placeholder="开始时间"
                        end-placeholder="结束时间"
                        style="width: 100%"
                      >
                      </el-date-picker>
                    </el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="排序权重" prop="sortNo">
                  <el-input-number v-model="form.sortNo" :precision="0" :step="1" :max="9999" :min="0" />
                </el-form-item>
                <el-form-item label="权益图标" prop="iconUrl">
                  <div style="width: 100%">
                    <el-upload class="avatar-uploader" action="#" :show-file-list="false" :http-request="handleIconSuccess">
                      <img v-if="imageUrl" :src="imageUrl" class="avatar" />
                      <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
                    </el-upload>
                  </div>
                  <p class="tips">请上传宽、高1:1，最小宽度 200PX，大小在4M以内的图片。</p>
                  <p class="tips">建议尺寸200PX*200PX。支持png/jpg/jpeg/gif格式，RGB模式。</p>
                </el-form-item>
                <el-form-item label="权益详情" prop="content">
                  <div class="wd-900">
                    <ckeditor :editor="editor" v-model="form.content" :config="editorConfig" @ready="onEditorReady" @blur="editorBlur"></ckeditor>
                  </div>
                  <p class="tips" style="margin-top: 10px">若要上传图片，请上传大小在5MB以内的图片。</p>
                </el-form-item>
                <el-row>
                  <div class="sub-title"><h3>权益设置</h3></div>
                </el-row>
                <el-form-item label="权益类型" prop="privilegeType">
                  <div class="auto-tips-p">
                    <el-tooltip :content="tipcontent" :raw-content="true" placement="top-start" effect="dark">
                      <el-icon class="auto-tips"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </div>
                  <el-radio-group v-model="form.privilegeType">
                    <el-radio label="1">自动发放类权益</el-radio>
                    <!-- <el-radio label="2">参与资格类权益</el-radio> -->
                    <el-radio label="3">展示类权益</el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="选择权益" prop="qualificationPrivilege" v-if="form.privilegeType === '2'">
                  <span v-if="form.qualificationPrivilege.Name">{{ '已选择：' + form.qualificationPrivilege.Name }}</span>
                  <span v-else>未选择</span>
                  <el-button type="text" size="small" style="margin-left: 10px" @click="showSelectDialog">选择权益</el-button>
                </el-form-item>
                <el-form-item label="跳转链接" prop="onlyShowPrivilege" v-if="form.privilegeType === '3'">
                  <el-input
                    v-model="form.onlyShowPrivilege"
                    placeholder="请输入包含http://或https://协议头的链接地址"
                    clearable
                    class="wd-400"
                  ></el-input>
                  <div class="exa-box">
                    <el-button type="text" size="large" @mousemove="showexa = true" @mouseout="showexa = false">示例</el-button>
                    <img class="exa-pic" v-show="showexa" src="@/assets/exa.png" alt="" srcset="" />
                  </div>
                </el-form-item>
                <el-form-item label="营销计划" prop="autoPrivilege" v-if="form.privilegeType === '1'">
                  <div style="max-width: 980px">
                    <imsiframe ref="imsref" :imsOptions="imsOptions" :editData="{ planID: planID }" :isReadonly="isReadonly" @table-change="changeImsInfo" />
                  </div>
                </el-form-item>

                <el-form-item class="mg-t-30">
                  <el-button type="primary" @click="saveHandle(ruleFormRef)" :loading="loading">提交</el-button>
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
import { getMemberCards, saveMember, getMemberData, getUnusedMemberPrivilegeNo, EnablePlan, GetIMSProjectID } from '@/api/member'
import { uploadSuccess, formatImgUrl } from '@/utils/index'
import { useStore } from 'vuex'
import { Plus, QuestionFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import privilegeSelect from './privilegeSelect.vue'
import { imsiframe } from 'ims_market'
import { getMemberCategoryList } from '@/api/memberCategory'

import type { ElForm } from 'element-plus'
type FormInstance = InstanceType<typeof ElForm>

import DecoupledEditor from '@ckeditor/ckeditor5-build-decoupled-document'
import '@ckeditor/ckeditor5-build-decoupled-document/build/translations/zh-cn'

import { uploadImg } from '@/utils/img'
class MyUploadAdapter {
  loader: any
  constructor(loader: any) {
    this.loader = loader
  }
  upload() {
    return new Promise((resolve, reject) => {
      this.loader.file.then((file: any) => {
        this.uploadFile(file, resolve, reject)
      })
    })
  }

  uploadFile(
    file: any,
    resolve: { (value: unknown): void; (arg0: { default: any }): void },
    reject: { (value: unknown): void; (arg0: { default: any }): void }
  ) {
    uploadImg({ file }, { isValid: false, size: 5, unit: 'm' })
      .then((res) => {
        resolve({ default: res.fullPath })
      })
      .catch((e) => {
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
      tipcontent:
        '自动发放类权益：指通过IMS的自动营销计划，根据不同场景不同人群预先设置有针对性的权益发放，可自动化执行。<br />展示类权益：指纯展示的权益，适用于不需要在线上实现的权益，或在权益页面中只需要展示出即可。',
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
      form: {
        title: '',
        subTitle: '',
        cardConfigs: '', // 适用范围
        memberCardConfigsList: [], // 会员等级选择
        includeAllCardConfig: false, // 是否全部会员等级
        includeAllCardConfigs: [] as string[], // 是否全部会员等级
        memberCardConfigs: [], // 具体卡等级
        memberCardList: [], //会员卡列表
        isShowCardConfigsList: false,
        showTime: 1,
        showTimeRange: ['', ''],
        showForever: false,
        sortNo: 0,
        iconUrl: '',
        content: '',
        privilegeType: '',
        qualificationPrivilege: {
          ID: '',
          Name: '',
          url: '',
        },
        onlyShowPrivilege: '',
        autoPrivilege: {
          id: '',
          name: '',
        },
        id: '',
        privilegeCategory: null
      },
      rules: {
        title: [{ required: true, message: '请输入权益名称', trigger: 'blur' }],
        privilegeCategory: [{ required: true, message: '请选择权益分类', trigger: 'change' }],
        // cardConfigs: [{ required: true, message: '请选择适用范围', trigger: 'change' }],
        memberCardConfigs: [{ required: true, message: '请选择会员等级', trigger: 'change' }],
        showTime: [
          { required: true, message: '请选择展示期限', trigger: 'change' },
          {
            validator: (rules: any, value: number | string, callback: any) => {
              if (value === 2) {
                if (!state.form.showTimeRange || !state.form.showTimeRange[0]) {
                  callback(new Error('请选择时间范围'))
                }
                callback()
              } else if (value === 0 || value === '') {
                callback(new Error('请选择展示期限'))
              }
              callback()
            },
          },
        ],
        iconUrl: [{ required: true, message: '请上传权益图标', trigger: 'change' }],
        content: [
          { required: true, message: '请输入权益详情', trigger: 'change, blur' },
          // {
          //   trigger: 'change',
          //   validator: (rules: any, value: any, callback: any) => {
          //     if (value.includes('<img>')) {
          //       callback(new Error('图片大小最大仅支持5MB及以内'))
          //     } else {
          //       callback()
          //     }
          //   },
          // },
        ],
        privilegeType: [{ required: true, message: '请选择权益类型', trigger: 'change' }],
        qualificationPrivilege: [
          { required: true, message: '请选择权益', trigger: 'change' },
          {
            validator: (rules: any, value: any, callback: any) => {
              if (!value.ID) {
                callback(new Error('请选择权益'))
              }
              callback()
            },
          },
        ],
        autoPrivilege: [
          { required: true, message: '请选择权益', trigger: 'change' },
          {
            validator: (rules: any, value: any, callback: any) => {
              if (!value.id) {
                callback(new Error('请选择权益'))
              }
              callback()
            },
          },
        ],
      },
      imageUrl: '',
      editor: DecoupledEditor,
      imsOptions: {
        domain: process.env.VUE_APP_LOCAL_IMS,
        domain_new: process.env.VUE_APP_LOCAL_IMS_NEW,
        mallID: useStore().getters.mallId,
        userInfos: {
          userID: useStore().getters.userInfo.ID,
          userName: useStore().getters.userInfo.Name,
        },
        businessActivityID: '',
        useCDP: process.env.VUE_APP_LOCAL_IMS_CDP === 'true'
      },
      loading: false,
      memberPrivilegeNo: '',
      planID: 0,
      showexa: false,
      memberCategoryList: []
    })

    const cardConfigsHandle = (val: string) => {
      state.form.isShowCardConfigsList = val === '1'
    }

    // const includeAllCardConfigHandle = (val: string[]) => {
    //   state.form.includeAllCardConfig = !!val.length
    //   console.log(val)
    //   if (val.length) {
    //     state.form.memberCardConfigs = []
    //     state.form.memberCardList.forEach((f: any) => {
    //       f.disabled = true
    //     })
    //   } else {
    //     state.form.memberCardList.forEach((f: any) => {
    //       f.disabled = false
    //     })
    //   }
    // }

    const memberCardConfigsHandle = (val: string) => {
      state.form.memberCardConfigsList = Array.of(state.form.memberCardConfigs)
      state.form.includeAllCardConfig = !val.length
    }

    const getMemberCardList = async () => {
      const res: any = await getMemberCards({ mallId: state.mallId })
      if (res.m === 1) {
        state.form.memberCardList = res.d.data.map((m: any) => {
          m.disabled = false
          return m
        })
      }
      initFunc()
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
      if (state.form.privilegeType === '1') {
        getImsInfo()
      }
      formEl.validate(async (val: boolean) => {
        if (val) {
          state.loading = true
          const _data = {
            content: state.form.content,
            iconUrl: state.form.iconUrl,
            id: state.form.id,
            includeAllCardConfig: state.form.includeAllCardConfig,
            mallId: state.mallId,
            memberCardConfigs : {
                      CardConfigId: state.form.memberCardConfigs,
                      Title: state.form.memberCardList.find((f: any) => f.cardConfigId === state.form.memberCardConfigs)?.title,
                    },
            privilegeType: state.form.privilegeType,
            showEndTime: state.form.showTimeRange[1],
            showForever: state.form.showTime === 1,
            showStartTime: state.form.showTimeRange[0],
            sortNo: state.form.sortNo,
            subTitle: state.form.subTitle,
            // supportNormal: state.form.cardConfigs === '2',
            supportNormal: false,
            title: state.form.title,
            memberPrivilegeNo: state.memberPrivilegeNo,
            privilegeCategory: state.form.privilegeCategory,
          }
          let thirdPrivilege = {}
          if (state.form.privilegeType === '1') {
            thirdPrivilege = {
              thirdPrivilegeId: state.form.autoPrivilege.id,
              thirdPrivilegeName: state.form.autoPrivilege.name,
            }
          } else if (state.form.privilegeType === '2') {
            thirdPrivilege = {
              thirdPrivilegeId: state.form.qualificationPrivilege.ID,
              thirdPrivilegeName: state.form.qualificationPrivilege.Name,
              thirdPrivilegeUrl: state.form.qualificationPrivilege.url,
            }
          } else {
            thirdPrivilege = {
              thirdPrivilegeUrl: state.form.onlyShowPrivilege,
            }
          }
          const res: any = await saveMember({ ..._data, ...thirdPrivilege })
          state.loading = false
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              ElMessage.success('提交成功')
              setTimeout(() => {
                state.router.push({ name: 'configures', query: { mallID: state.mallId } })
              }, 500)
              if (state.form.privilegeType === '1' && !state.isEdit) {
                updateStatus()
              }
            } else {
              ElMessage.error(res.d.msg)
            }
          }
        }
      })
    }

    const handleIconSuccess = async (obj: any) => {
      uploadSuccess(obj, { minWidth: 200, size: 4, proportion: true })
        .then((res) => {
          const prev = formatImgUrl(res.path, 200, 200)
          state.imageUrl = `${prev}`
          state.form.iconUrl = res.path
          state.ruleFormRef?.validateField('iconUrl')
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
      if (obj && obj.PlanID) {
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
      const { ID, Name, url } = obj
      state.form.qualificationPrivilege = { ID, Name, url }
      state.ruleFormRef?.validateField('qualificationPrivilege')
    }

    const initData = async () => {
      const res: any = await getMemberData({ mallId: state.mallId, id: state.route.query.id })
      if (res.m === 1 && res.d.bizCode === 1) {
        const _data = { ...res.d.data }
        state.form.title = _data.title
        state.form.subTitle = _data.subTitle
        state.form.privilegeCategory = _data.privilegeCategory
        state.form.cardConfigs = (_data.includeAllCardConfig || _data.memberCardConfigs.length) && !_data.supportNormal ? '1' : '2'
        state.form.includeAllCardConfig = _data.includeAllCardConfig
        state.form.includeAllCardConfigs = _data.includeAllCardConfig ? ['1'] : []
        // if (_data.includeAllCardConfig) {
        //   includeAllCardConfigHandle(['1'])
        // }
        let cardList = state.form.memberCardList.map((m: any) => m.cardConfigId)
        state.form.memberCardConfigs = _data.memberCardConfigs.filter((p: any) => cardList.indexOf(p.cardConfigId) != -1).map((m: any) => m.cardConfigId)[0]
        state.form.showTime = _data.showForever ? 1 : 2
        state.form.showTimeRange = [_data.showStartTime, _data.showEndTime]
        state.form.showForever = _data.showForever
        state.form.sortNo = _data.sortNo
        state.form.iconUrl = _data.iconUrl
        state.imageUrl = formatImgUrl(_data.iconUrl, 200, 200)
        state.form.content = _data.content
        state.form.privilegeType = String(_data.privilegeType)
        state.form.id = _data.id
        if (state.form.privilegeType === '1') {
          state.form.autoPrivilege.id = _data.thirdPrivilegeId
          state.form.autoPrivilege.name = _data.thirdPrivilegeName
          state.planID = Number(_data.thirdPrivilegeId)
        } else if (state.form.privilegeType === '2') {
          state.form.qualificationPrivilege.ID = _data.thirdPrivilegeId
          state.form.qualificationPrivilege.Name = _data.thirdPrivilegeName
          state.form.qualificationPrivilege.url = _data.thirdPrivilegeUrl
        } else {
          state.form.onlyShowPrivilege = _data.thirdPrivilegeUrl
        }
        state.memberPrivilegeNo = _data.memberPrivilegeNo
        state.imsOptions.businessActivityID = _data.memberPrivilegeNo
      }
    }

    const getPreId = async () => {
      const res: any = await getUnusedMemberPrivilegeNo({ mallId: state.mallId })
      if (res.m === 1) {
        state.memberPrivilegeNo = res.d.data
        state.imsOptions.businessActivityID = res.d.data
      }
    }

    const initFunc = () => {
      if (state.route.query.id) {
        initData()
        state.title = '编辑权益'
        state.isEdit = true
      } else {
        getPreId()
        state.title = '新增权益'
        state.isEdit = false
      }
    }

    const initMemberCategoryList = async () => {
      
      const res: any = await getMemberCategoryList({ mallId: state.mallId })
      if (res.m === 1) {
        state.memberCategoryList = res.d.data?.filter((m:any) => +m.bizStatus == 1)?.map((m: any) => {
                        return {
                          value: +m.id,
                          label: m.title,
                          disabled: m.bizStatus != 1 
                        }
                      })
      }
    }

    onMounted(() => {
      getMemberCardList()
      initMemberCategoryList()
    })

    return {
      // includeAllCardConfigHandle,
      ...toRefs(state),
      cardConfigsHandle,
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
  },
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
    z-index: 1;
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
