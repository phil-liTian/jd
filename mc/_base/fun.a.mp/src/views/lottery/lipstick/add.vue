<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
       <h1>{{ this.$route.meta.title }}{{ this.$route.query.id ? "" : "新增活动" }}</h1>
       <div class="act">  <h1><a @click="goBack">←返回活动列表</a></h1></div>
    </div>
    <div class="pg-box">
      <div class="box-t1">
        <div class="t">活动基本规则</div>
      </div>
      <el-row>
        <el-form
          :model="formData"
          ref="Form"
          label-width="150px"
          :rules="formRules"
          :disabled="isDetail"
        >
          <el-form-item label="活动名称" prop="Name">
            <el-input v-model="formData.Name" class="wd-350" maxlength="10"></el-input>
          </el-form-item>
          <el-form-item label="活动时间" prop="StartTime">
            <el-date-picker
              v-model="DateTime"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              style="width:350px"
              @change="changeDateTime"
            ></el-date-picker>
          </el-form-item>
          <el-form-item label="兑奖过期时间（天）" prop="ExpireTime">
            <el-input v-model.number="formData.ExpireTime" class="wd-350"></el-input>*设置为0为则没有过期时间
          </el-form-item>
          <el-form-item label="初始在玩人数" prop="InitCount">
            <el-input v-model="formData.InitCount" class="wd-350"></el-input>
          </el-form-item>

          <el-form-item label="单人中奖次数限制" prop="WinCountLimit">
            <el-input v-model="formData.WinCountLimit" class="wd-350"></el-input>
            <span>*未设置则单人中奖次数无上限</span>
          </el-form-item>
          <div class="box-t1">
            <div class="t">配置游戏奖品</div>
          </div>
          <el-form-item label="奖品选择" style="white-space:nowrap;">
            <el-col :span="6">
              <el-button type="primary" @click="selectPrize" :disabled="isCheckWinrecord" round>选择奖品</el-button>
            </el-col>
            <span v-if="this.StockCount>=0">{{this.PrizeName}} 库存:{{this.StockCount}}</span>
            <span v-else>{{this.PrizeName}}</span>
          </el-form-item>
          <el-form-item label="奖品名称" prop="PrizeName">
            <el-input v-model="formData.PrizeName" class="wd-350"></el-input>
            <span v-if="formData.PrizeType==4" style="color:red">*修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请更换奖项</span>
          </el-form-item>
          <el-form-item v-if="formData.PrizeType==4 && formData.BonusPrize>0" label="积分值">
            <span>{{formData.BonusPrize}}积分</span>
          </el-form-item>
          <el-form-item label="奖品编号" prop="Code" v-if="this.formData.Code">
            <span>{{this.formData.Code}}</span>
          </el-form-item>
          <el-form-item label="奖品数量" prop="PrizeCount">
            <el-input
              v-model="formData.PrizeCount"
              :disabled="prizeCountDisable"
              type="number"
              class="wd-350"
            ></el-input>
          </el-form-item>
          <el-form-item label="展示价" prop="Price">
            <el-input v-model="formData.Price" type="number" class="wd-350"></el-input>
          </el-form-item>
          <el-form-item label="奖品图" prop="Photo">
            <el-upload
              action="#"
              :show-file-list="false"
              class="avatar-uploader"
              :http-request="handleAvatarSuccess"
            >
              <img v-if="formData.Photo" :src="form.img" class="avatar" alt width="100%" />
              <i v-else class="el-icon-plus avatar-uploader-icon"></i>
              <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
            </el-upload>
          </el-form-item>

          <el-form-item label="奖品介绍" prop="Content">
            <div class="edit-zindexout">
              <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
              <div class="edit-zindex height343style" v-if="isDetail"></div>
            </div>
          </el-form-item>

          <div class="box-t1">
            <div class="t">配置游戏规则</div>
          </div>
          <el-form-item label="试玩" prop="HasFreeTry">
            <el-switch v-model="formData.HasFreeTry" class="wd-350"></el-switch>
          </el-form-item>
          <!-- <el-form-item label="难度设置" prop="Degree">
            <el-input-number v-model="formData.Degree" :min="1" :max="4" label="描述文字"></el-input-number>
          </el-form-item>-->
          <el-form-item label="免费闯关次数" prop="FreeCountByDay">
            <el-input-number v-model="formData.FreeCountByDay" :min="0" :max="3" label="描述文字"></el-input-number>
          </el-form-item>
          <el-form-item label="参与积分" prop="Bonus">
            <el-input v-model="formData.Bonus" class="wd-350"></el-input>
          </el-form-item>

          <el-form-item label="付费闯关" prop="FeeCountByDay">
              <el-input-number
                  :min="1"
                  v-model="formData.FeeCountByDay"
                  :controls="false"
                  class="wd-350"
                ></el-input-number>
            次每人每天
          </el-form-item>
          <el-form-item label="出奖概率" prop="ConditionType">
            <el-select
              v-model="formData.ConditionType"
              class="wd-350"
              @change="conditionTypeSelect"
            >
              <el-option :value="1" label="局数限制"></el-option>
              <el-option :value="2" label="积分限制"></el-option>
            </el-select>
            <el-form-item
              style="display:inline-block"
              v-if="formData.ConditionType==1"
              prop="ChanceByCount"
              :rules="[{ required: true,message:'必填', trigger: 'blur' }]"
            >
              每
              <el-input v-model="formData.ChanceByCount" class="wd-100"></el-input>局出现一次
            </el-form-item>

            <el-form-item
              style="display:inline-block"
              v-if="formData.ConditionType==2"
              prop="ChanceByBonus"
              :rules="[{ required: true,message:'必填', trigger: 'blur' }]"
            >
              每消耗
              <el-input v-model="formData.ChanceByBonus" class="wd-100"></el-input>积分出一次
            </el-form-item>
          </el-form-item>


            <div class="box-t1" v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData3" ref="qwForm" :details="formData" v-if="IsCanWechatConfig  || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd"/>


          <div class="box-t1">
            <div class="t">分享配置</div>
          </div>
          <el-form-item label="转发标题" prop="WeixinRelay.Title">
            <el-input :maxlength="20" v-model="formData.WeixinRelay.Title" class="wd-350"></el-input>
          </el-form-item>
          <el-form-item label="转发内容" prop="WeixinRelay.Content">
            <el-input :maxlength="100" v-model="formData.WeixinRelay.Content" class="wd-350"></el-input>
          </el-form-item>
          <el-form-item label="显示图片" prop="WeixinRelay.Photo">
            <el-upload
              action="#"
              :show-file-list="false"
              class="avatar-uploader"
              :http-request="handleWeixinRelayPhotoSuccess"
            >
              <img
                v-if="formData.WeixinRelay.Photo"
                :src="form.img1"
                class="avatar"
                alt
                width="100%"
              />
              <i v-else class="el-icon-plus avatar-uploader-icon"></i>
              <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
            </el-upload>
            <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
          </el-form-item>
          <el-form-item label-width="140px">
            <el-button type="primary" @click="save()" v-show="!isDetail">保存</el-button>
          </el-form-item>
        </el-form>
      </el-row>
      <Prize ref="prizeRef" :isMultipleChoice="false" :isMultipleCoupon="false" @rowSelecteds="rowSelected"></Prize>
    </div>
    <el-dialog :visible.sync="dpVisible" width="50%">
      <div>
        <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" border>
          <el-table-column prop="UserName" label="姓名" width="100"></el-table-column>
          <el-table-column prop="WinTime" label="中奖时间" min-width="140"></el-table-column>
        </el-table>
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </el-dialog>
  </div>
</template>
<script>
import Editor from '@/components/Editor'
import { UpLoad } from '@/api/upload'
import Prize from '@/components/Prize'
import { getWecomConfig } from '@/api/lottery/globalconfig'
import { addApi, getByIDApi, updateApi, getFakeDatasApi, checkWinRecordApi } from '@/api/lottery/lipstick'
import { formatImgUrl, uploadSuccess, parseFilePath, uploadFile } from '@/utils'
import Pagination from '@/components/Pagination'
import qwForm from '@/components/qw/qwForm'
import config from '@/utils/config'
export default {
  components: { Prize, Editor, Pagination,qwForm },
  data() {
    return {
      form: {
        name: '',
        region: 'beijing',
        img: '',
        img1: '',
        txt: '<p>hello world!!</p>',
      },
      dpVisible: false,
      isDetail: false,
      StockCount: -1,
      PrizeName: '',
      IsCanWechatConfig:false,
      formData: {
        PrizeName: '',
        Degree: 1,
        Photo: '',
        InitCount: 0,
        WeixinRelay: { Title: '', Content: '', Photo: '' },
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 0,
        WeComContactsConfig: '',
        WeComContactsQrCode: '',
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 0,
        WeComCrowdConfig: '',
        WeComCrowdQrCode: '',
        Status:0,
        BonusPrize:0,
        PrizeType:0
      },
      formData3: {
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 1,
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        WeComContactsConfig: '', //机会加赠企微联系人配置
        WeComContactsQrCode: '', //机会加赠企微
        WeComCrowdConfig: '', //机会加赠企微群
        WeComCrowdQrCode: '', //机会加赠企微群码配置
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchData: {},
      DateTime: [],
      recordVisible: false,
      formRules: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
        StartTime: [{ required: true, message: '必填', trigger: 'blur' }],
        ExpireTime: [
          { required: true, message: '必填', trigger: 'blur' },
          { type: 'number', message: '必须为数字' },
        ],
        PrizeCount: [{ required: true, message: '必填', trigger: 'blur' }],
        PrizeName: [{ required: true, message: '必填', trigger: 'blur' }],
        Photo: [{ required: true, message: '必填', trigger: 'blur' }],
        Content: [{ required: true, message: '必填', trigger: 'blur' }],
        FreeCountByDay: [{ required: true, message: '必填', trigger: 'blur' }],
        Bonus: [{ required: true, message: '必填', trigger: 'blur' }],
        FeeCountByDay: [
          { required: true, message: '必填', trigger: 'blur' },
          { type: 'number', message: '必须为数字' },
        ],
        ConditionType: [{ required: true, message: '必填', trigger: 'change' }],
      },
      timestamp: 0,
      isCheckWinrecord: false,
      prizeCountDisable: true,
      refID: 0,
    }
  },
  created() {
    let id = this.$route.query.id
    this.isDetail = this.$route.query.isDetail == 'true' ? true : false
     this.$route.meta.title="";
     if (id && id > 0) {
      if (this.isDetail) {
        this.$route.meta.title = "活动详情";
      } else {
        this.$route.meta.title = "编辑活动";
      }
    }
    this.getConfig()
    if (id > 0) {
      this.getByID(id)
      this.checkWinRecord(id)
    }
  },
  methods: {    
    goBack(){  let params = {mallID:this.$route.query.mallID,lotteryType:2};
    this.$router.push({name:process.env.VUE_APP_BASE_PUBLICPAGE == "2"?"LipstickIndex":"GameIndex",query:params})},
    async checkWinRecord(id) {
      let res = await checkWinRecordApi({ id: id, lotteryType: 2 })
      this.isCheckWinrecord = res.d
    },
    conditionTypeSelect(e) {
      if (e == 1) {
        delete this.formData.ChanceByBonus
      } else {
        delete this.formData.ChanceByCount
      }
    },
    async getConfig() {      
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    getFakeDataOp() {
      this.getList()
      this.dpVisible = true
    },
    async getList() {
      if (this.formData.ID) {
        this.searchData.LotteryID = this.formData.ID
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getFakeDatasApi(this.searchData)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }
      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
    downloadTemplate() {
      window.location.href = '/a/fun/template/data.xlsx'
    },
    changeDateTime(e) {
      if (e) {
        this.formData.StartTime = e[0]
        this.formData.EndTime = e[1]
      } else {
        this.formData.StartTime = ''
        this.formData.EndTime = ''
      }
    },
    async getByID(id) {
      let res = await getByIDApi({ id: id })
      if (res.d.Photo) {
        let file = parseFilePath(res.d.Photo)
        this.form.img = `${file.prev}`
      }
      let file1 = parseFilePath(res.d.WeixinRelay.Photo)
      this.form.img1 = `${file1.prev}`
      this.formData = res.d
      this.refID = this.formData.RefID
      this.DateTime = [new Date(this.formData.StartTime), new Date(this.formData.EndTime)]
      
        this.formData3.IsOpenJoinThreshold = res.d.IsOpenJoinThreshold
        this.formData3.ThresholdType = res.d.ThresholdType
        this.formData3.ThresholdFirstID = res.d.ThresholdFirstID
        this.formData3.ThresholdSecondID = res.d.ThresholdSecondID
        this.formData3.IsOpenAddWeComContacts = res.d.IsOpenAddWeComContacts
        this.formData3.WeComContactsSendChance = res.d.WeComContactsSendChance
        this.formData3.WeComContactsConfig = res.d.WeComContactsConfig
        this.formData3.WeComContactsQrCode = res.d.WeComContactsQrCode
        this.formData3.IsOpenAddWeComCrowd = res.d.IsOpenAddWeComCrowd
        this.formData3.WeComCrowdSendChance = res.d.WeComCrowdSendChance
        this.formData3.WeComCrowdConfig = res.d.WeComCrowdConfig
        this.formData3.WeComCrowdQrCode = res.d.WeComCrowdQrCode
    },
    async handleRemove() {
      this.form.img = ``
      this.formData.WeixinRelay.Photo = ``
      return false
    },

    save() {
      this.$refs.Form.validate(val => {
        this.formData.MallName = this.$store.getters.mallInfo.MallName
        if (val) {
          if (this.formData.ID > 0) {
            this.update()
          } else {
            this.add()
          }
        }
      })
    },
    resultCallback(res) {
      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'LipstickList', query: { mallID: this.$route.query.mallID } })
      } else if (res.m == 2002) {
        this.$message.error('活动名称已存在')
      } else {
        this.$message.error(res.e)
      }
    },
    async add() {
      
      //企微
      if(this.$refs['qwForm'] == undefined){
        this.formData.IsOpenJoinThreshold = false
         // 未打开参与门槛限制
        this.formData.ThresholdType = 0
        this.formData.ThresholdFirstID = ''
        this.formData.ThresholdSecondID = ''
        this.formData.IsOpenAddWeComContacts = false
        this.formData.WeComContactsSendChance = 1
        this.formData.WeComContactsConfig = ''
        this.formData.WeComContactsQrCode = ''
        this.formData.IsOpenAddWeComCrowd = false
        this.formData.WeComCrowdSendChance = 1
        this.formData.WeComCrowdConfig = ''
        this.formData.WeComCrowdQrCode = ''
      }else{
      var wecomData = this.$refs['qwForm'].getData()
      this.formData.IsOpenJoinThreshold = wecomData.IsOpenJoinThreshold
      if (wecomData.IsOpenJoinThreshold) {
        if (wecomData.ThresholdType == '' || wecomData.ThresholdType == 0) {
          this.$message.error('请选择参与门槛')
          return
        }
        if (wecomData.ThresholdType == 1) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户联系人')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置联系人企微二维码')
            return
          }
        } else if (wecomData.ThresholdType == 2) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微群')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置企微群二维码')
            return
          }
        } else if (wecomData.ThresholdType == 3) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户')
            return
          }
        } else {
          this.$message.error('请选择参与门槛')
          return
        }

        // 打开了参与门槛限制
        this.formData.ThresholdType = wecomData.ThresholdType
        this.formData.ThresholdFirstID = wecomData.ThresholdFirstID
        this.formData.ThresholdSecondID = wecomData.ThresholdSecondID
      } else {
        // 未打开参与门槛限制
        this.formData.ThresholdType = 0
        this.formData.ThresholdFirstID = ''
        this.formData.ThresholdSecondID = ''
      }
      if (wecomData.IsOpenAddWeComContacts) {
          if (wecomData.WeComContactsSendChance == '' || wecomData.WeComContactsSendChance == 0) {
            this.$message.error('请配置机会加赠企微客户联系人赠送机会次数')
            return
          }
          if (wecomData.WeComContactsConfig == '' || wecomData.WeComContactsConfig == 0) {
            this.$message.error('请配置机会加赠的企微客户联系人')
            return
          }
          if (wecomData.WeComContactsQrCode == '' || wecomData.WeComContactsQrCode == 0) {
            this.$message.error('请配置机会加赠的联系人企微二维码')
            return
          }          
        this.formData.IsOpenAddWeComContacts = wecomData.IsOpenAddWeComContacts
        this.formData.WeComContactsSendChance = wecomData.WeComContactsSendChance
        this.formData.WeComContactsConfig = wecomData.WeComContactsConfig
        this.formData.WeComContactsQrCode = wecomData.WeComContactsQrCode
        }else{
        this.formData.IsOpenAddWeComContacts = false
        this.formData.WeComContactsSendChance = 1
        this.formData.WeComContactsConfig = ''
        this.formData.WeComContactsQrCode = ''
      }
      if (wecomData.IsOpenAddWeComCrowd) {
          if (wecomData.WeComCrowdSendChance == '' || wecomData.WeComCrowdSendChance == 0) {
            this.$message.error('请配置机会加赠企微群赠送机会次数')
            return
          }
          if (wecomData.WeComCrowdConfig == '' || wecomData.WeComCrowdConfig == 0) {
            this.$message.error('请配置机会加赠的企微群')
            return
          }
          if (wecomData.WeComCrowdQrCode == '' || wecomData.WeComCrowdQrCode == 0) {
            this.$message.error('请配置机会加赠的企微群二维码')
            return
          }
          
        this.formData.IsOpenAddWeComCrowd = wecomData.IsOpenAddWeComCrowd
        this.formData.WeComCrowdSendChance = wecomData.WeComCrowdSendChance
        this.formData.WeComCrowdConfig = wecomData.WeComCrowdConfig
        this.formData.WeComCrowdQrCode = wecomData.WeComCrowdQrCode
        }else{
        this.formData.IsOpenAddWeComCrowd = false
        this.formData.WeComCrowdSendChance = 1
        this.formData.WeComCrowdConfig = ''
        this.formData.WeComCrowdQrCode = ''
        }
      }
      let res = await addApi(this.formData)
      this.resultCallback(res)
    },
    async update() {
      
      
      //企微
      if(this.$refs['qwForm'] == undefined){
        this.formData.IsOpenJoinThreshold = false
         // 未打开参与门槛限制
        this.formData.ThresholdType = 0
        this.formData.ThresholdFirstID = ''
        this.formData.ThresholdSecondID = ''
        this.formData.IsOpenAddWeComContacts = false
        this.formData.WeComContactsSendChance = 1
        this.formData.WeComContactsConfig = ''
        this.formData.WeComContactsQrCode = ''
        this.formData.IsOpenAddWeComCrowd = false
        this.formData.WeComCrowdSendChance = 1
        this.formData.WeComCrowdConfig = ''
        this.formData.WeComCrowdQrCode = ''
      }else{
      var wecomData = this.$refs['qwForm'].getData()
      this.formData.IsOpenJoinThreshold = wecomData.IsOpenJoinThreshold
      if (wecomData.IsOpenJoinThreshold) {
        if (wecomData.ThresholdType == '' || wecomData.ThresholdType == 0) {
          this.$message.error('请选择参与门槛')
          return
        }
        if (wecomData.ThresholdType == 1) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户联系人')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置联系人企微二维码')
            return
          }
        } else if (wecomData.ThresholdType == 2) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微群')
            return
          }
          if (wecomData.ThresholdSecondID == '') {
            this.$message.error('请配置企微群二维码')
            return
          }
        } else if (wecomData.ThresholdType == 3) {
          if (wecomData.ThresholdFirstID == '') {
            this.$message.error('请配置企微客户')
            return
          }
        } else {
          this.$message.error('请选择参与门槛')
          return
        }

        // 打开了参与门槛限制
        this.formData.ThresholdType = wecomData.ThresholdType
        this.formData.ThresholdFirstID = wecomData.ThresholdFirstID
        this.formData.ThresholdSecondID = wecomData.ThresholdSecondID
      } else {
        // 未打开参与门槛限制
        this.formData.ThresholdType = 0
        this.formData.ThresholdFirstID = ''
        this.formData.ThresholdSecondID = ''
      }
      if (wecomData.IsOpenAddWeComContacts) {
          if (wecomData.WeComContactsSendChance == '' || wecomData.WeComContactsSendChance == 0) {
            this.$message.error('请配置机会加赠企微客户联系人赠送机会次数')
            return
          }
          if (wecomData.WeComContactsConfig == '' || wecomData.WeComContactsConfig == 0) {
            this.$message.error('请配置机会加赠的企微客户联系人')
            return
          }
          if (wecomData.WeComContactsQrCode == '' || wecomData.WeComContactsQrCode == 0) {
            this.$message.error('请配置机会加赠的联系人企微二维码')
            return
          }          
        this.formData.IsOpenAddWeComContacts = wecomData.IsOpenAddWeComContacts
        this.formData.WeComContactsSendChance = wecomData.WeComContactsSendChance
        this.formData.WeComContactsConfig = wecomData.WeComContactsConfig
        this.formData.WeComContactsQrCode = wecomData.WeComContactsQrCode
        }else{
        this.formData.IsOpenAddWeComContacts = false
        this.formData.WeComContactsSendChance = 1
        this.formData.WeComContactsConfig = ''
        this.formData.WeComContactsQrCode = ''
      }
      if (wecomData.IsOpenAddWeComCrowd) {
          if (wecomData.WeComCrowdSendChance == '' || wecomData.WeComCrowdSendChance == 0) {
            this.$message.error('请配置机会加赠企微群赠送机会次数')
            return
          }
          if (wecomData.WeComCrowdConfig == '' || wecomData.WeComCrowdConfig == 0) {
            this.$message.error('请配置机会加赠的企微群')
            return
          }
          if (wecomData.WeComCrowdQrCode == '' || wecomData.WeComCrowdQrCode == 0) {
            this.$message.error('请配置机会加赠的企微群二维码')
            return
          }
          
        this.formData.IsOpenAddWeComCrowd = wecomData.IsOpenAddWeComCrowd
        this.formData.WeComCrowdSendChance = wecomData.WeComCrowdSendChance
        this.formData.WeComCrowdConfig = wecomData.WeComCrowdConfig
        this.formData.WeComCrowdQrCode = wecomData.WeComCrowdQrCode
        }else{
        this.formData.IsOpenAddWeComCrowd = false
        this.formData.WeComCrowdSendChance = 1
        this.formData.WeComCrowdConfig = ''
        this.formData.WeComCrowdQrCode = ''
        }
      }


      let res = await updateApi(this.formData)
      this.resultCallback(res)
    },
    async uploadExcel(obj) {
      try {
        this.timestamp = Date.now()
        this.formData.Timestamp = this.timestamp + '' + this.$store.getters.mallInfo.MallID
        let param = '?timestamp=' + this.timestamp + '&mallID=' + this.$store.getters.mallInfo.MallID
        let res = await uploadFile(obj, config.uploadFileApi + param)
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.form.img = `${prev}`
        this.formData.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    async handleWeixinRelayPhotoSuccess(obj) {
      debugger
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.form.img1 = `${prev}`
        this.formData.WeixinRelay.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    rowSelected(data) {
      var e ={}
      debugger
      if(Array.isArray(data)){
        e = data[0]
      }else{
        e = data
      }
      this.formData.PrizeName = e.Name
      this.formData.Code = e.Code
      this.formData.PrizeType = e.PrizeType
      this.formData.PrizeID = e.PrizeID
      if (e.RefID != this.refID) {
        this.prizeCountDisable = false
      } else {
        this.prizeCountDisable = true
      }
      this.formData.RefID = e.RefID
      this.formData.Photo = e.Photo
      this.formData.Content = e.Desc
      this.formData.PrizeBonus = e.Bonus
      this.formData.CVRID = e.CVRID
      this.formData.CVRNo = e.CVRNo
      this.formData.CVRName = e.CVRName
      this.formData.CVTypeID = e.CVTypeID
      this.formData.CVTypeName = e.CVTypeName
      this.StockCount = e.StockCount
      this.PrizeName = e.Name
      let file = parseFilePath(e.Photo)

      this.form.img = `${file.prev}`
    },
    selectPrize() {
      this.$refs.prizeRef.showDialog()
    },
  },
}
</script>
<style lang="scss">
.height343style {
  width: 800px;
  height: 343px;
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
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  display: block;
}
</style>