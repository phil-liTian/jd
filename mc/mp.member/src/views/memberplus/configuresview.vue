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
                  <span v-if="form.cardConfigs === '2'">非会员</span>
                  <span v-else-if="form.includeAllCardConfig">全部会员等级</span>
                  <span v-else>{{ form.memberCardConfigs.map((m: any) => m.title || m.Title).join(',') }}</span>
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
                <template v-if="form.privilegeType === '1'">
                  <el-form-item label="参与分摊结算：">
                    <span>{{ form.joinPartInSettlement ? '开' : '关' }}</span>
                  </el-form-item>
                  <el-form-item label="发放规则：">
                    <span>{{ form.scheduleType === 1 ? '单次发放' : '循环发放' }}</span>
                  </el-form-item>
                  <el-form-item label="发放时效：" v-if="form.scheduleType === 1">
                    <span>{{ form.scheduleSingleRule === 1 ? '即时补发+实时触发' : '实时触发' }}</span>
                  </el-form-item>
                  <el-form-item label="发放周期：" v-if="form.scheduleType === 2">
                    <span>{{ form.scheduleCycle === 1 ? '月度权益（每月1号）' : '季度权益（每季度第1个月1号）' }}</span>
                  </el-form-item>
                  <el-form-item label="权益内容：">
                    <el-table :data="form.sendCoupons" style="width: 100%; min-width: 700px" border>
                      <el-table-column prop="type" label="种类" width="80" align="center">
                        <template #default="scope">
                          <span>
                            {{ scope.row.type === 1 ? '代金券' :
                               scope.row.type === 2 ? '折扣券' :
                               scope.row.type === 3 ? '兑换券' :
                               scope.row.type === 4 ? '优惠券' :
                               scope.row.type === 5 ? '停车券' :
                               scope.row.type === 6 ? '团购券' :
                               scope.row.type === 7 ? '入场券' :
                               '其他' }}
                          </span>
                        </template>
                      </el-table-column>
                      <el-table-column prop="ruleNo" label="券编号" width="150" align="center" />
                      <el-table-column prop="name" label="券名称" width="180" align="center" />
                      <el-table-column prop="storeCount" label="库存" width="80" align="center" />
                      <el-table-column prop="storeOverCount" label="可用" width="80" align="center" />
                      <el-table-column prop="generateCount" label="投放量" width="100" align="center" />
                      <el-table-column prop="leftCount" label="剩余量" width="80" align="center" />
                      <el-table-column prop="perUserLimit" label="每人每次发放" width="120" align="center" />
                    </el-table>
                    <span v-if="!form.sendCoupons || form.sendCoupons.length === 0" style="color: #909399;">暂无券信息</span>
                  </el-form-item>
                </template>
                <el-form-item label="选择权益：" prop="qualificationPrivilege" v-if="form.privilegeType === '2'">
                  <span v-if="form.qualificationPrivilege.Name">{{ '已选择：' + form.qualificationPrivilege.Name }}</span>
                </el-form-item>
                <el-form-item label="跳转链接：" prop="onlyShowPrivilege" v-if="form.privilegeType === '3'">
                  <span>{{ form.onlyShowPrivilege }}</span>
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
import { getMemberCards, getMemberDataPlus } from '@/api/member'
import { getMemberCategoryPlusList } from '@/api/memberCategory'
import { formatImgUrl } from '@/utils/index'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'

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
          columns: 6,
          documentColors: 12,
        },
      },
    }
  },
  components: {},
  setup(): any {
    const state: any = reactive({
      route: useRoute(),
      router: useRouter(),
      mallId: useStore().getters.mallId,
      ruleFormRef: ref<FormInstance>(),
      form: {
        title: '',
        subTitle: '',
        cardConfigs: '',
        memberCardConfigsList: [],
        includeAllCardConfig: false,
        includeAllCardConfigs: [''],
        memberCardConfigs: [],
        memberCardList: [],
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
        joinPartInSettlement: false,
        scheduleType: 1,
        scheduleSingleRule: 1,
        scheduleCycle: 1,
        sendCoupons: [],
      },
      imageUrl: '',
      editor: DecoupledEditor,
      loading: false,
      memberPrivilegeNo: 0,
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

    const initData = async () => {
      const res: any = await getMemberDataPlus({mallId: state.mallId, id: useRoute().query.id})
      if(res.m === 1 && res.d.bizCode === 1) {
        const _data = {...res.d.data}
        state.form.title = _data.title
        state.form.subTitle = _data.subTitle
        state.form.cardConfigs = (_data.includeAllCardConfig || (_data.memberCardConfigs?.length > 0)) && !_data.supportNormal ? '1' : '2'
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
        state.form.id = _data.id
        state.form.privilegeCategory = _data.privilegeCategory
        state.form.joinPartInSettlement = _data.JoinPartInSettlement || _data.joinPartInSettlement || false
        state.form.scheduleType = _data.ScheduleType || _data.scheduleType || 1
        state.form.scheduleSingleRule = _data.ScheduleSingleRule || _data.scheduleSingleRule || 1
        state.form.scheduleCycle = _data.ScheduleCycle || _data.scheduleCycle || 1

        if(state.form.privilegeType === '1') {
          // 处理券列表数据
          const coupons = _data.sendCoupons || _data.SendCoupons
          if (Array.isArray(coupons) && coupons.length > 0) {
            state.form.sendCoupons = coupons.map((coupon: any) => ({
              ruleId: coupon.ruleId || coupon.RuleId || 0,
              ruleNo: coupon.ruleNo || coupon.RuleNo || '',
              name: coupon.name || coupon.Name || '',
              storeCount: coupon.stock || coupon.Stock || coupon.storeCount || coupon.StoreCount || 0,
              storeOverCount: coupon.available || coupon.Available || coupon.storeOverCount || coupon.StoreOverCount || 0,
              generateCount: coupon.pimCount || coupon.PimCount || 0,
              leftCount: coupon.remaining || coupon.Remaining || coupon.leftCount || coupon.LeftCount || 0,
              perUserLimit: coupon.sendCount || coupon.SendCount || 0,
              type: coupon.type || coupon.Type || 0,
            }))
          } else {
            state.form.sendCoupons = []
          }
        } else if(state.form.privilegeType === '2') {
          state.form.qualificationPrivilege.ID = _data.thirdPrivilegeId
          state.form.qualificationPrivilege.Name = _data.thirdPrivilegeName
        } else {
          // 修复字段名大小写问题，兼容 ThirdPrivilegeUrl 和 thirdPrivilegeUrl
          state.form.onlyShowPrivilege = _data.thirdPrivilegeUrl || _data.ThirdPrivilegeUrl || ''
        }
        state.memberPrivilegeNo = _data.memberPrivilegeNo
      }else {
        ElMessage.error('获取详情失败')
      }
    }

    const initMemberCategoryList = async () => {
      const res: any = await getMemberCategoryPlusList({ mallId: state.mallId })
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