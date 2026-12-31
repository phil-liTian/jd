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
                <el-form-item label="可解锁卡级" prop="memberCardConfigs" class="is-required">
                  <div v-if="form.includeAllCardConfig" class="include-all-card-config">
                    包含全部会员等级
                  </div>
                  <el-radio-group v-else v-model="form.memberCardConfigs" :disabled="isEdit">
                    <el-radio :label="item.cardConfigId" :disabled="item.disabled" v-for="item in form.memberCardList" :key="item.cardConfigId">
                      {{ item.title }}
                    </el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="展示期限" prop="showTime">
                  <el-radio-group v-model="form.showTime" :disabled="isEdit">
                    <el-radio :label="1" style="width: 100%" :disabled="isEdit">长期</el-radio>
                    <el-radio :label="2" :disabled="isEdit">
                      <el-date-picker
                        value-format="YYYY-MM-DD HH:mm:ss"
                        :default-time="defaultTime"
                        v-model="form.showTimeRange"
                        type="datetimerange"
                        range-separator="-"
                        start-placeholder="开始时间"
                        end-placeholder="结束时间"
                        style="width: 100%"
                        :disabled="isEdit"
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
                  <el-radio-group v-model="form.privilegeType" :disabled="isEdit">
                    <el-radio :label="1" :disabled="isEdit">自动发放类权益</el-radio>
                    <el-radio :label="3" :disabled="isEdit">展示类权益</el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="参与分摊结算" prop="joinPartInSettlement" class="is-required" v-if="form.privilegeType === 1">
                  <el-switch v-model="form.joinPartInSettlement" active-text="开" inactive-text="关" :disabled="isEdit"></el-switch>
                </el-form-item>
                <el-form-item label="发放规则" prop="scheduleType" class="is-required" v-if="form.privilegeType === 1">
                  <el-radio-group v-model="form.scheduleType" :disabled="isEdit">
                    <el-radio :label="1" :disabled="isEdit">单次发放</el-radio>
                    <el-radio :label="2" :disabled="isEdit">循环发放</el-radio>
                  </el-radio-group>
                  <p class="tips" v-if="form.scheduleType === 1">会员等级变更时即时发放，一个会员周期内（12个月）仅执行一次有效发放</p>
                  <p class="tips" v-if="form.scheduleType === 2">会员等级变更时即时发放当前周期权益，剩余权益周期性任务执行发放。权益保存生效后，当前周期内不执行任何发放，下个周期初开始执行</p>
                </el-form-item>
                <el-form-item label="发放时效" prop="scheduleSingleRule" class="is-required" v-if="form.privilegeType === 1 && form.scheduleType === 1">
                  <el-radio-group v-model="form.scheduleSingleRule" :disabled="isEdit">
                    <el-radio :label="1" :disabled="isEdit">即时补发+实时触发</el-radio>
                    <el-radio :label="2" :disabled="isEdit">实时触发</el-radio>
                  </el-radio-group>
                  <p class="tips" v-if="form.scheduleSingleRule === 1">即时补发：权益保存次日凌晨2:00执行补发任务，对在权益创建前已满足条件的会员执行权益内容补发。</p>
                  <p class="tips" v-if="form.scheduleSingleRule === 1">实时触发：权益保存生效后，发生等级变更时满足条件的会员可即时获得权益内容</p>
                  <p class="tips" v-if="form.scheduleSingleRule === 2">权益保存生效后，发生等级变更时满足条件的会员可即时获得权益内容</p>
                </el-form-item>
                <el-form-item label="发放周期" prop="scheduleCycle" class="is-required" v-if="form.privilegeType === 1 && form.scheduleType === 2">
                  <el-radio-group v-model="form.scheduleCycle" :disabled="isEdit">
                    <el-radio :label="1" :disabled="isEdit">月度权益（每月1号）</el-radio>
                    <el-radio :label="2" :disabled="isEdit">季度权益（每季度第1个月1号）</el-radio>
                  </el-radio-group>
                </el-form-item>
                <el-form-item label="权益内容" prop="sendCoupons" class="is-required" v-if="form.privilegeType === 1">
                  <el-button type="primary" @click="couponIframeRef.showData()" :disabled="isEdit">选择券</el-button>
                  <el-table :data="form.sendCoupons" style="width: 100%; margin-top: 16px; min-width: 900px" border>
                    <el-table-column prop="type" label="种类" width="80" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">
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
                    <el-table-column prop="ruleNo" label="券编号" width="150" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">{{ scope.row.ruleNo }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="name" label="券名称" width="180" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">{{ scope.row.name }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="storeCount" label="库存" width="80" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">{{ scope.row.storeCount }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="storeOverCount" label="可用" width="80" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">{{ scope.row.storeOverCount }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="投放量" width="120" align="center">
                      <template #default="scope">
                        <el-input v-model="scope.row.generateCount" type="number" :min="0" @input="(value) => updateCoupon(scope.row, 'generateCount', value)" placeholder="请输入投放量" style="width: 100%"></el-input>
                      </template>
                    </el-table-column>
                    <el-table-column prop="leftCount" label="剩余量" width="80" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;">{{ scope.row.leftCount }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="每人每次发放" width="120" align="center">
                      <template #default="scope">
                        <el-input v-model="scope.row.perUserLimit" type="number" :min="1" :max="100" @change="updateCoupon(scope.row, 'perUserLimit')" placeholder="请输入" style="width: 100%" v-if="!isEdit"></el-input>
                        <span class="readonly-field" style="cursor: not-allowed;" v-else>{{ scope.row.perUserLimit }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作" width="60" align="center">
                      <template #default="scope">
                        <span class="readonly-field" style="cursor: not-allowed;" v-if="isEdit">-</span>
                        <el-button link type="primary" size="small" @click="removeCoupon(scope.$index)" v-else>删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
                <el-form-item label="跳转链接" prop="onlyShowPrivilege" v-if="form.privilegeType === 3">
                  <el-input
                    v-model="form.onlyShowPrivilege"
                    placeholder="请输入包含http://或https://协议头的链接地址"
                    clearable
                    class="wd-400"
                    :disabled="isEdit"
                  ></el-input>
                  <div class="exa-box">
                    <el-button type="text" size="large" @mousemove="showexa = true" @mouseout="showexa = false" :disabled="isEdit">示例</el-button>
                    <img class="exa-pic" v-show="showexa" src="@/assets/exa.png" alt="" srcset="" />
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
        <coupon-iframe ref="couponIframeRef" @confirm="handleSelectCoupon" />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { reactive, toRefs, onMounted, ref, watch } from 'vue'
import { getMemberCards, saveMemberPlus, getMemberDataPlus, getUnusedMemberPrivilegeNo, EnablePlan, GetIMSProjectID } from '@/api/member'
import { uploadSuccess, formatImgUrl } from '@/utils/index'
import { useStore } from 'vuex'
import { Plus, QuestionFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import privilegeSelect from './privilegeSelect.vue'
import CouponIframe from '@/components/CouponIframe/index.vue'
import { getMemberCategoryPlusList } from '@/api/memberCategory'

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
    CouponIframe,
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
        memberCardConfigsList: [], // 会员等级选择
        includeAllCardConfig: false, // 是否全部会员等级
        includeAllCardConfigs: [] as string[], // 是否全部会员等级
        memberCardConfigs: null, // 具体卡等级（el-radio-group 单选值，number）
        memberCardList: [], //会员卡列表
        isShowCardConfigsList: false,
        showTime: 1,
        showTimeRange: ['', ''],
        showForever: false,
        sortNo: 0,
        iconUrl: '',
        content: '',
        privilegeType: null,
        onlyShowPrivilege: '',
        id: '',
        privilegeCategory: null,
        joinPartInSettlement: false,
        scheduleType: 1,
        scheduleSingleRule: 1,
        scheduleCycle: null,  // 改这里：默认空，只有选"循环发放"时才有值
        sendCoupons: [],
        supportNormal: false
      },
      rules: {
        title: [{ required: true, message: '请输入权益名称', trigger: 'blur' }],
        privilegeCategory: [{ required: true, message: '请选择权益分类', trigger: 'change' }],
        // cardConfigs: [{ required: true, message: '请选择适用范围', trigger: 'change' }],
        memberCardConfigs: [{
          validator: (rules: any, value: any, callback: any) => {
            // 新增模式：如果不是"包含全部会员等级"，必须选一个卡级
            if (!state.isEdit && !state.form.includeAllCardConfig && !value) {
              callback(new Error('请选择会员等级'))
              return
            }
            callback()
          },
          trigger: 'change'
        }],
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
        sendCoupons: [
          {
            validator: (rules: any, value: any, callback: any) => {
              if (state.form.privilegeType === 1 && (!value || value.length === 0)) {
                callback(new Error('请选择优惠券'))
                return
              }
              // 校验投放量和每人每次发放
              if (state.form.privilegeType === 1 && value && value.length > 0) {
                for (let i = 0; i < value.length; i++) {
                  const coupon = value[i]
                  if (!coupon.generateCount || coupon.generateCount <= 0) {
                    callback(new Error(`第${i + 1}行优惠券的投放量必须大于0`))
                    return
                  }
                  if (!coupon.perUserLimit || coupon.perUserLimit <= 0) {
                    callback(new Error(`第${i + 1}行优惠券的每人每次发放必须大于0`))
                    return
                  }
                }
              }
              callback()
            },
            trigger: 'change'
          },
        ],
      },
      imageUrl: '',
      editor: DecoupledEditor,
      loading: false,
      memberPrivilegeNo: '',
      showexa: false,
      memberCategoryList: []
    })

    const couponIframeRef = ref()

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
      formEl.validate(async (val: boolean) => {
        if (val) {
          state.loading = true

          // 构建基础数据 - 完全独立的新增和编辑模式处理
          let _data: any;

          if (state.isEdit) {
            // 编辑模式：使用用户提供的样例格式
            console.log('Edit mode - processing with user example format');
            const editMappedSendCoupons = state.form.sendCoupons.map((coupon: any) => {
              return {
                ruleId: coupon.ruleId || 0,
                name: coupon.name || '',
                ruleNo: coupon.ruleNo || '',
                picmId: coupon.picmId || 0,
                type: coupon.type || 0,
                yxq: coupon.yxq || '',
                sendCount: coupon.sendCount ? parseInt(coupon.sendCount) : 0,
                pimCount: coupon.pimCount ? parseInt(coupon.pimCount) : 0
              };
            });

            // 编辑模式：传递所有字段，确保数据完整性
            _data = {
              id: state.form.id,
              mallId: state.mallId,
              title: state.form.title,
              subTitle: state.form.subTitle,
              privilegeType: Number(state.form.privilegeType) || 1,
              iconUrl: state.form.iconUrl,
              content: state.form.content,
              showForever: state.form.showForever,
              showStartTime: state.form.showTimeRange[0],
              showEndTime: state.form.showTimeRange[1],
              sortNo: state.form.sortNo,
              supportNormal: state.form.supportNormal,
              includeAllCardConfig: state.form.includeAllCardConfig,
              // 包含全部卡级时传空数组，否则根据选择的卡级构造数组
              memberCardConfigs: state.form.includeAllCardConfig
                ? []
                : (state.form.memberCardConfigs
                  ? [{
                    CardConfigId: state.form.memberCardConfigs,
                    Title: state.form.memberCardList.find((f: any) => f.cardConfigId === state.form.memberCardConfigs)?.title
                  }]
                  : []),
              thirdPrivilegeId: state.form.thirdPrivilegeId,
              thirdPrivilegeName: state.form.thirdPrivilegeName,
              thirdPrivilegeUrl: state.form.thirdPrivilegeUrl,
              memberPrivilegeNo: state.memberPrivilegeNo,
              privilegeCategory: state.form.privilegeCategory,
              joinPartInSettlement: state.form.joinPartInSettlement,
              // 按发放规则互斥写入，避免无关字段残留
              scheduleType: state.form.scheduleType || 1,
              scheduleSingleRule: state.form.scheduleType === 1 ? (state.form.scheduleSingleRule || 1) : null,
              scheduleCycle: state.form.scheduleType === 2 ? (state.form.scheduleCycle || 1) : null,
              sendCoupons: editMappedSendCoupons,
              needInitSchedule: false
            };
          } else {
            // 新增模式：使用标准字段格式
            console.log('Add mode - processing with standard field format');
            const addMappedSendCoupons = state.form.sendCoupons.map((coupon: any) => {
              return {
                ruleId: coupon.ruleId || 0,
                name: coupon.name || '',
                ruleNo: coupon.ruleNo || '',
                picmId: coupon.picmId || 0,
                type: coupon.type || 0,
                yxq: coupon.yxq || '',
                sendCount: parseInt(coupon.sendCount) || 1,
                pimCount: parseInt(coupon.pimCount) || 100
              };
            });

            // 新增模式：传递所有字段
            _data = {
              id: state.form.id,
              mallId: state.mallId,
              title: state.form.title,
              subTitle: state.form.subTitle,
              privilegeType: Number(state.form.privilegeType) || 1,
              iconUrl: state.form.iconUrl,
              content: state.form.content,
              showForever: state.form.showTime === 1,
              showStartTime: state.form.showTimeRange[0],
              showEndTime: state.form.showTimeRange[1],
              sortNo: state.form.sortNo,
              supportNormal: state.form.supportNormal ?? false,
              includeAllCardConfig: state.form.includeAllCardConfig,
              // form.memberCardConfigs 是 el-radio-group 的单选值(number)，统一转成后期期望的 [{ CardConfigId, Title }] 结构
              memberCardConfigs: state.form.includeAllCardConfig
                ? []
                : (state.form.memberCardConfigs
                  ? [{
                    CardConfigId: state.form.memberCardConfigs,
                    Title: state.form.memberCardList.find((f: any) => f.cardConfigId === state.form.memberCardConfigs)?.title
                  }]
                  : []),  // 未选择卡级时传空数组，而不是包含空对象的数组
              thirdPrivilegeId: null,
              thirdPrivilegeName: null,
              thirdPrivilegeUrl: state.form.onlyShowPrivilege || null,
              memberPrivilegeNo: state.memberPrivilegeNo,
              privilegeCategory: state.form.privilegeCategory,
              joinPartInSettlement: state.form.joinPartInSettlement,
              // 按发放规则互斥写入，避免无关字段残留
              scheduleType: state.form.scheduleType || 1,
              scheduleSingleRule: state.form.scheduleType === 1 ? (state.form.scheduleSingleRule || 1) : null,
              scheduleCycle: state.form.scheduleType === 2 ? (state.form.scheduleCycle || 1) : null,
              sendCoupons: addMappedSendCoupons,
              needInitSchedule: true
            };
          }

          console.log('Final _data for backend:', _data);
          let thirdPrivilege = {}
          if (state.form.privilegeType === 3) {
            thirdPrivilege = {
              thirdPrivilegeUrl: state.form.onlyShowPrivilege,
            }
          }
          const res: any = await saveMemberPlus({ ..._data, ...thirdPrivilege })
          state.loading = false
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              ElMessage.success('提交成功')
              setTimeout(() => {
                state.router.push({ name: 'memberplusconfigures', query: { mallID: state.mallId } })
              }, 500)
              if (state.form.privilegeType === 1 && !state.isEdit) {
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
      const res: any = await getMemberDataPlus({ mallId: state.mallId, id: state.route.query.id })
      if (res.m === 1 && res.d.bizCode === 1) {
        const _data = { ...res.d.data }
        state.form.title = _data.title
        state.form.subTitle = _data.subTitle
        state.form.privilegeCategory = _data.privilegeCategory
        state.form.includeAllCardConfig = _data.includeAllCardConfig
        state.form.includeAllCardConfigs = _data.includeAllCardConfig ? ['1'] : []
        let cardList = state.form.memberCardList.map((m: any) => m.cardConfigId)
        state.form.memberCardConfigs = _data.memberCardConfigs && _data.memberCardConfigs.length > 0 ? _data.memberCardConfigs.filter((p: any) => cardList.indexOf(p.cardConfigId) != -1).map((m: any) => m.cardConfigId)[0] : null
        state.form.showForever = _data.showForever
        state.form.showTime = _data.showForever ? 1 : 2
        state.form.showTimeRange = [_data.showStartTime, _data.showEndTime]
        state.form.sortNo = _data.sortNo
        state.form.iconUrl = _data.iconUrl
        // 修复权益图标显示问题，处理外部URL
        if (_data.iconUrl && (_data.iconUrl.startsWith('http://') || _data.iconUrl.startsWith('https://'))) {
          state.imageUrl = _data.iconUrl
        } else {
          state.imageUrl = formatImgUrl(_data.iconUrl, 200, 200)
        }
        state.form.content = _data.content
        state.form.privilegeType = Number(_data.privilegeType)
        state.form.id = _data.id
        // 修复字段名大小写问题
        state.form.joinPartInSettlement = _data.JoinPartInSettlement || _data.joinPartInSettlement || false
        state.form.scheduleType = _data.ScheduleType || _data.scheduleType || 1
        state.form.scheduleSingleRule = _data.scheduleSingleRule || _data.ScheduleSingleRule || 1
        state.form.scheduleCycle = _data.ScheduleCycle || _data.scheduleCycle || 1
        state.form.supportNormal = _data.supportNormal
        state.form.thirdPrivilegeId = _data.thirdPrivilegeId
        state.form.thirdPrivilegeName = _data.thirdPrivilegeName
        state.form.thirdPrivilegeUrl = _data.thirdPrivilegeUrl
        state.form.onlyShowPrivilege = _data.thirdPrivilegeUrl
        // 保存FirstActiveTime字段，可根据需要在页面显示
        state.form.firstActiveTime = _data.FirstActiveTime || _data.firstActiveTime
        // 处理券信息 - 编辑模式使用独立逻辑
        console.log('Backend data (edit mode):', _data);
        const coupons = _data.sendCoupons || _data.SendCoupons;
        console.log('Edit coupons data:', coupons);
        if (Array.isArray(coupons) && coupons.length > 0) {
          // 编辑模式：直接使用后端返回的原始数据结构，不做任何字段转换
          state.form.sendCoupons = coupons.map((coupon: any) => {
            console.log('Processing edit coupon (raw mapping):', coupon);
            return {
              ruleId: coupon.ruleId || coupon.RuleId || 0,
              ruleNo: coupon.ruleNo || coupon.RuleNo || '',
              name: coupon.name || coupon.Name || '',
              storeCount: coupon.stock || coupon.Stock || coupon.storeCount || coupon.StoreCount || 0,
              storeOverCount: coupon.available || coupon.Available || coupon.storeOverCount || coupon.StoreOverCount || 0,
              generateCount: coupon.pimCount || coupon.PimCount || 100,
              leftCount: coupon.remaining || coupon.Remaining || coupon.leftCount || coupon.LeftCount || 0,
              perUserLimit: coupon.sendCount || coupon.SendCount || 1,
              pimCount: coupon.pimCount || coupon.PimCount || 100,
              sendCount: coupon.sendCount || coupon.SendCount || 1,
              type: coupon.type || coupon.Type || 0,
              yxq: coupon.yxq || coupon.Yxq || '',
              perUserLimitEdited: false
            }
          })
          console.log('Edit mode sendCoupons (raw mapping):', state.form.sendCoupons);
        } else {
          state.form.sendCoupons = []
          console.log('No coupons data in edit mode, setting sendCoupons to empty array');
        }
        if (state.form.privilegeType === 3) {
          state.form.onlyShowPrivilege = _data.thirdPrivilegeUrl
        }
        state.memberPrivilegeNo = _data.memberPrivilegeNo
      }
    }

    const handleSelectCoupon = (data: any) => {
      console.log('Selected coupons data (add mode):', data)
      if (!data || !data.returnItem) {
        console.error('Invalid coupon data:', data)
        return
      }

      // 处理单选模式返回的数据（对象）或多选模式返回的数据（数组）
      let firstCoupon: any
      if (Array.isArray(data.returnItem)) {
        // 多选模式：取数组第一个
        firstCoupon = data.returnItem[0]
      } else {
        // 单选模式：直接是对象
        firstCoupon = data.returnItem
      }

      if (!firstCoupon) {
        console.error('No coupon selected:', data)
        return
      }

      console.log('First coupon raw data (add mode):', firstCoupon)

      // 新增模式：直接从原始数据结构中提取字段
      const ruleId = firstCoupon.ID || 0

      console.log('Extracted ruleId (add mode):', ruleId, 'from firstCoupon:', firstCoupon)

      // 新增模式：构建符合新增API要求的数据结构
      const selectedCoupon = {
        ruleId: ruleId,
        ruleNo: firstCoupon.RuleNo || '',
        name: firstCoupon.Name || '',
        storeCount: firstCoupon.StoreCount || 0,
        storeOverCount: firstCoupon.StoreOverCount || 0,
        generateCount: '', // 投放量不填默认值，让用户自己填写
        leftCount: '', // 剩余量不填默认值
        perUserLimit: '', // 每人每次发放不填默认值，让用户自己填写
        pimCount: '', // 投放量不填默认值
        sendCount: '', // 每人每次发放不填默认值
        type: firstCoupon.Type || 0,
        yxq: firstCoupon.YXQ || '',  // 使用大写的YXQ字段
        perUserLimitEdited: false
      }

      console.log('Selected coupon (add mode):', selectedCoupon)
      // 替换现有的券，而不是添加
      state.form.sendCoupons = [selectedCoupon]
      console.log('Updated sendCoupons (add mode):', state.form.sendCoupons)

      // 设置权益类型为优惠券类型
      state.form.privilegeType = 1

    }

    const updateCoupon = (coupon: any, field: string, value: any) => {
      // 当每人每次发放字段被修改后，标记为已编辑，后续不可再修改
      if (field === 'perUserLimit') {
        coupon.perUserLimitEdited = true
        // 更新 sendCount 字段，与 perUserLimit 保持一致
        coupon.sendCount = coupon.perUserLimit
      }
      // 当投放量字段被修改后，同时更新 pimCount 字段和剩余量字段
      if (field === 'generateCount') {
        // 使用传入的值或当前值
        const currentValue = value || coupon.generateCount
        coupon.pimCount = currentValue
        // 投放量变化时，剩余量也应该相应变化
        coupon.leftCount = currentValue
      }
    }

    const removeCoupon = (index: number) => {
      state.form.sendCoupons.splice(index, 1)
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
        // 先加载会员分类列表，再初始化数据
        initMemberCategoryList().then(() => {
          initData()
          state.title = '编辑权益'
          state.isEdit = true
        })
      } else {
        getPreId()
        state.title = '新增权益'
        state.isEdit = false
      }
    }

    const initMemberCategoryList = async () => {

      const res: any = await getMemberCategoryPlusList({ mallId: state.mallId })
      if (res.m === 1) {
        // 新增/编辑权益时的"权益分类"下拉不应受分类排序权重影响，统一按分类ID升序展示
        state.memberCategoryList = res.d.data
          ?.filter((m: any) => +m.bizStatus == 1)
          ?.slice()
          ?.sort((a: any, b: any) => (+a.id) - (+b.id))
          ?.map((m: any) => {
            return {
              value: +m.id,
              label: m.title,
              disabled: m.bizStatus != 1
            }
          })
      }
      return res
    }

    // 监听发放规则变化，当选择循环发放时，默认选择月度权益（第一个选项）
    watch(() => state.form.scheduleType, (newVal) => {
      if (newVal === 2) {
        // 循环发放，默认选择月度权益
        state.form.scheduleCycle = 1
      }
    })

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
      couponIframeRef,
      handleSelectCoupon,
      removeCoupon,
      updateCoupon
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
.readonly-field {
  color: #909399;
}
.include-all-card-config {
  padding: 8px 0;
  color: #606266;
  font-weight: 500;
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