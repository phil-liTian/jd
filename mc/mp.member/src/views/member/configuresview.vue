<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pd-t-20">
        <div class="field-container">
          <el-row>
            <el-col :span="12">
              <el-form ref="ruleFormRef" label-width="170px" size="large" :status-icon="false">
                <el-row>
                  <div class="sub-title"><h3>基础信息</h3></div>
                </el-row>
                <el-form-item label="权益分类：" prop="privilegeCategory">
                  <span>{{ memberCategoryList.find((mCategory: any) => mCategory.value === form.privilegeCategory)?.label }}</span>
                </el-form-item>
                <el-form-item label="权益名称：" prop="title">
                  <span>{{ form.title }}</span>
                </el-form-item>
                <el-form-item label="权益简介：" prop="subTitle">
                  <span>{{ form.subTitle }}</span>
                </el-form-item>
                <el-form-item label="可解锁卡级：" prop="cardConfigs">
                  <span>{{ {'1': '会员', '2': '非会员'}[form.cardConfigs] }}</span>
                </el-form-item>
                <el-form-item label="会员等级：" prop="memberCardConfigsList" v-if="form.cardConfigs === '1'">
                  <!-- <span v-if="form.includeAllCardConfig">全部会员等级</span> -->
                  <span>{{ form.memberCardConfigs.map(m => m.title).join(',') }}</span>
                </el-form-item>
                <el-form-item label="展示期限：" prop="showTime">
                  <span v-if="form.showForever">长期</span>
                  <span v-else>{{ `${form.showTimeRange[0]} - ${form.showTimeRange[1]}` }}</span>
                </el-form-item>
                <el-form-item label="排序权重：" prop="sortNo">
                  <span>{{ form.sortNo }}</span>
                </el-form-item>
                <el-form-item label="权益图标：" prop="iconUrl">
                  <div class="avatar-uploader">
                    <div class="el-upload el-upload--text">
                      <img v-if="imageUrl" :src="imageUrl" class="avatar" />
                    </div>
                  </div>
                </el-form-item>
                <el-form-item label="权益详情：" prop="content">
                  <div class="wd-900">
                    <ckeditor
                      :editor="editor"
                      :disabled="true"
                      v-model="form.content"
                      :config="editorConfig"
                      @ready="onEditorReady"
                    ></ckeditor>
                  </div>
                </el-form-item>
                <el-row>
                  <div class="sub-title"><h3>权益设置</h3></div>
                </el-row>
                <el-form-item label="权益类型：" prop="privilegeType">
                  <span>{{ {'1': '自动发放类权益', '2': '参与资格类权益', '3': '展示类权益'}[form.privilegeType] }}</span>
                </el-form-item>
                <el-form-item label="选择权益：" prop="qualificationPrivilege" v-if="form.privilegeType === '2'">
                  <span v-if="form.qualificationPrivilege.Name">{{ '已选择：' + form.qualificationPrivilege.Name }}</span>
                </el-form-item>
                <el-form-item label="跳转链接：" prop="onlyShowPrivilege" v-if="form.privilegeType === '3'">
                  <span>{{ form.onlyShowPrivilege }}</span>
                </el-form-item>
                <el-form-item label="自动发放类权益：" prop="autoPrivilege" v-if="form.privilegeType === '1'">
                  <div style="max-width: 980px">
                    <imsiframe ref="imsref" :imsOptions="imsOptions" :editData="{ planID: planID }" :isReadonly="true" />
                  </div>
                </el-form-item>

                <el-form-item class="mg-t-30">
                  <el-button plain @click="router.go(-1)">返回</el-button>
                </el-form-item>
              </el-form>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { reactive, toRefs, onMounted, ref } from 'vue'
import { getMemberCards, getMemberData } from '@/api/member'
import { getMemberCategoryList } from '@/api/memberCategory'
import { formatImgUrl } from '@/utils/index'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { imsiframe } from 'ims_market'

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
    }
  },
  components: {
    imsiframe,
  },
  setup(): any {
    const state: any = reactive({
      route: useRoute(),
      router: useRouter(),
      mallId: useStore().getters.mallId,
      ruleFormRef: ref<FormInstance>(),
      form: {
        title: '',
        subTitle: '',
        cardConfigs: '', // 适用范围
        memberCardConfigsList: [], // 会员等级选择
        includeAllCardConfig: false, // 是否全部会员等级
        includeAllCardConfigs: [''], // 是否全部会员等级
        memberCardConfigs: [], // 具体卡等级
        memberCardList: [], //会员卡列表
        isShowCardConfigsList: false,
        showTime: 0,
        showTimeRange: ['', ''],
        showForever: false,
        sortNo: 0,
        iconUrl: '',
        content: '',
        privilegeType: '',
        qualificationPrivilege: {
          ID: '',
          Name: ''
        },
        onlyShowPrivilege: '',
        autoPrivilege: {
          id: '',
          name: ''
        },
        id: '',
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
      memberPrivilegeNo: 0,
      planID: 0,
      memberCategoryList: [],
    })

    const includeAllCardConfigHandle = (val: string[]) => {
      state.form.includeAllCardConfig = !!val.length
      if(val.length) {
        state.form.memberCardConfigs = []
        state.form.memberCardList.forEach((f: any) => {
          f.disabled = true
        })
      }else {
        state.form.memberCardList.forEach((f: any) => {
          f.disabled = false
        })
      }
    }

    const getMemberCardList = async () => {
      const res: any = await getMemberCards({mallId: state.mallId})
      if(res.m === 1) {
        state.form.memberCardList = res.d.data.map((m: any) => {
          m.disabled = false
          return m
        })
      }
    }

    const onEditorReady = (editor: any) => {
      editor.ui.getEditableElement().parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement())
      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }

    const imsref: any = ref()
    const getImsInfo = () => {
      const plan = imsref.value?.getSelectedPlan()
      return plan
    }

    const initData = async () => {
      const res: any = await getMemberData({mallId: state.mallId, id: useRoute().query.id})
      if(res.m === 1 && res.d.bizCode === 1) {
        const _data = {...res.d.data}
        state.form.title = _data.title
        state.form.subTitle = _data.subTitle
        state.form.cardConfigs = (_data.includeAllCardConfig || _data.memberCardConfigs.length) && !_data.supportNormal ? '1' : '2'
        state.form.includeAllCardConfig = _data.includeAllCardConfig
        state.form.includeAllCardConfigs = _data.includeAllCardConfig ? ['1'] : []
        if(_data.includeAllCardConfig) {
          includeAllCardConfigHandle(['1'])
        }
        state.form.memberCardConfigs = _data.memberCardConfigs
        state.form.showTime = _data.showForever ? 1 : 2
        state.form.showTimeRange = [_data.showStartTime, _data.showEndTime]
        state.form.showForever = _data.showForever
        state.form.sortNo = _data.sortNo
        state.form.iconUrl = _data.iconUrl
        state.imageUrl = formatImgUrl(_data.iconUrl, 200, 200)
        state.form.content = _data.content
        state.form.privilegeType = String(_data.privilegeType)
        state.form.autoPrivilege.id = _data.thirdPrivilegeId
        state.form.autoPrivilege.name = _data.thirdPrivilegeName
        state.form.id = _data.id
        if(state.form.privilegeType === '1') {
          state.form.autoPrivilege.id = _data.thirdPrivilegeId
          state.form.autoPrivilege.name = _data.thirdPrivilegeName
          state.planID = Number(_data.thirdPrivilegeId)
        }else if(state.form.privilegeType === '2') {
          state.form.qualificationPrivilege.ID = _data.thirdPrivilegeId
          state.form.qualificationPrivilege.Name = _data.thirdPrivilegeName
        }else {
          state.form.onlyShowPrivilege = _data.thirdPrivilegeUrl
        }
        state.memberPrivilegeNo = _data.memberPrivilegeNo
        state.imsOptions.businessActivityID = _data.memberPrivilegeNo
        state.form.privilegeCategory = _data.privilegeCategory
      }else {
        ElMessage.error('获取详情失败')
      }
    }

    const initMemberCategoryList = async () => {
      
      const res: any = await getMemberCategoryList({ mallId: state.mallId })
      if (res.m === 1) {
        state.memberCategoryList = res.d.data?.map((m: any) => {
                        return {
                          value: +m.id,
                          label: m.title
                        }
                      })
      }
    }

    onMounted(() => {
      getMemberCardList()
      initMemberCategoryList()
      if(useRoute().query.id) {
        initData()
      }
    })

    return {
      ...toRefs(state),
      includeAllCardConfigHandle,
      onEditorReady,
      imsref,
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
</style>