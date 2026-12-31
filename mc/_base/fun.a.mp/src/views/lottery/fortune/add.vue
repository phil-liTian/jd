

<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}{{ this.$route.query.id ? "" : "新增活动" }}</h1>
     
      <div class="act">  <h1><a @click="goBack">←返回活动列表</a></h1></div>
    </div>
    <!-- 容器 -->
    <div class="pg-box">
      <el-row v-loading="this.loading">
        <el-col :span="24">
          <el-form
            :model="formData"
            status-icon
            :rules="rules"
            ref="formData"
            label-width="100px"
            :disabled="isDetail"
          >
            <div class="box-t1">
              <div class="t">基础配置</div>
            </div>
            <el-form-item label="活动名称" prop="Name">
              <el-input maxlength="10" class="wd-400" v-model="formData.Name"></el-input>
            </el-form-item>
            <el-form-item label="主图" prop="Photo">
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
            <el-form-item label="开始时间" prop="StartTime">
              <div class="block">
                <el-date-picker
                  v-model="formData.StartTime"
                  type="datetime"
                  placeholder="选择日期时间"
                  align="right"
                  style="width: 400px !important;"
                ></el-date-picker>
              </div>
            </el-form-item>
            <el-form-item label="截止条件" prop="ConditionType">
              <el-radio-group v-model="formData.ConditionType"  @change="handleConditionTypeChange">
                <el-radio :label="1">只判断人数</el-radio>
                <el-radio :label="2">只判断时间</el-radio>
                <el-radio :label="3">任一条件满足</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="截止人数" prop="LimitCount" v-if="formData.ConditionType == 1 || formData.ConditionType == 3">
              <el-input
              
                v-model="formData.LimitCount"
               
                class="wd-400"
              ></el-input>
             
            </el-form-item>
            <el-form-item label="截止时间" prop="EndTime" v-if="formData.ConditionType == 2 || formData.ConditionType == 3">
              <div class="block">
                <el-date-picker
                  v-model="formData.EndTime"
                  type="datetime"
                  placeholder="选择日期时间"
                  style="width: 400px !important;"
                ></el-date-picker>
              </div>
            </el-form-item>
            <el-form-item label="过期时间" prop="ExpireTime" style="white-space:nowrap;">
              <el-input v-model="formData.ExpireTime" class="wd-400"></el-input>
              <span style="margin-left:10px">天*设置为0为没有过期时间</span>
            </el-form-item>

            <el-form-item label="参与积分" prop="Bonus">
              <el-input v-model="formData.Bonus" class="wd-400"></el-input>
            </el-form-item>

            <el-form-item label="奖品选择" style="white-space:nowrap;">
              <el-col :span="2">
                <el-button type="primary" @click="selectPrize" round>选择奖品</el-button>
              </el-col>
              <span v-if="this.StockCount>=0">{{this.PrizeName}} 库存:{{this.StockCount}}</span>
              <span v-else>{{this.PrizeName}}</span>
            </el-form-item>
            <el-form-item label="奖品编号" prop="Code" v-if="this.formData.Code">
              <span>{{this.formData.Code}}</span>
            </el-form-item>
            <el-form-item label="奖品名称" prop="PrizeName">
              <el-input v-model="formData.PrizeName" class="wd-400"></el-input>
            <span v-if="formData.PrizeType==4" style="color:red">*修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请更换奖项</span>
            </el-form-item>
          <el-form-item v-if="formData.PrizeType==4 && formData.BonusPrize>0" label="积分值">
            <span>{{formData.BonusPrize}}积分</span>
          </el-form-item>
            <el-form-item label="奖品数量" prop="PrizeCount">
              <el-input
                v-if="this.id>0 && isDisable"
                v-model="formData.PrizeCount"
                disabled="disabled"
                class="wd-400"
              ></el-input>
              <el-input v-else v-model="formData.PrizeCount" class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="奖品说明" prop="PrizeDesc">
              <div class="edit-zindexout">
                <Editor v-model="formData.PrizeDesc" class="ht-250 wd-800" refN1="b" />
                <div class="edit-zindex height243style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            <el-form-item label="展示价" prop="Price">
              <el-input v-model="formData.Price" class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="排序号" prop="Rank">
              <el-input v-model="formData.Rank" class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="领奖说明:" prop="Explain">
              <div class="edit-zindexout">
                <Editor v-model="formData.Explain" class="ht-250 wd-800" refN1="b" />
                <div class="edit-zindex height243style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            <el-form-item label="详细介绍" prop="Content">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item>
            
            <div class="box-t1" v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData3" ref="qwForm" :details="formData" v-if="IsCanWechatConfig  || formData3.IsOpenJoinThreshold"/>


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
              <el-button type="primary" @click="submitForm('formData')" v-show="!isDetail">保存</el-button>
            </el-form-item>
            <Prize ref="prizeRef" :isMultipleChoice="false" :isMultipleCoupon="false" @rowSelecteds="rowSelected($event)"></Prize>
          </el-form>
        </el-col>
      </el-row>
    </div>
  </div>
</template>
<script>
import Editor from '@/components/Editor'
import { UpLoad } from '@/api/upload'
import Prize from '@/components/Prize'
import { formatImgUrl, uploadSuccess, parseFilePath } from '@/utils'
import { addFortune, editFortune, getFortuneByID } from '@/api/lottery/fortune'
import { getWecomConfig } from '@/api/lottery/globalconfig'

import qwForm from '@/components/qw/qwForm'
export default {
  components: { Prize, Editor,qwForm },
  data() {
    var checkStartTime = (rule, value, callback) => {
      if (!value) {
        return callback(new Error('请选择日期'))
      } else if (value <= new Date()) {
        return callback(new Error('时间不得小于当前时间'))
      }
      callback()
    }
    var checkEndTime = (rule, value, callback) => {
      if (!value) {
        return callback(new Error('请选择日期'))
      } else if (value <= new Date()) {
        return callback(new Error('时间不得小于当前时间'))
      } else if (value <= this.formData.StartTime) {
        return callback(new Error('截止时间应大于开始时间'))
      }
      callback()
    }
    let checkPrizeCount = (rule, value, callback) => {
      if (!value) {
        callback(new Error('请输入奖品数量'))
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
        const r = /^\+?[1-9][0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入整数'))
        }
      }
      callback()
    }
    let checkExpireTime = (rule, value, callback) => {
      if (value == 0) {
        callback()
      } else if (!value || value < 0) {
        callback(new Error('请输入非负整数'))
      } else {
        const r = /^\+?[1-9][0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入非负整数'))
        }
      }

      callback()
    }
    let checkRank = (rule, value, callback) => {
      if (!value) {
        callback()
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
        const r = /^\+?[1-9][0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入整数'))
        }
      }

      callback()
    }
    let checkPrice = (rule, value, callback) => {
      if (!value) {
        callback()
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
       //const r = /^\+?[1-9][0-9]*$/
       const r = /^[0-9]+(\.[0-9]{1,5})?$/
        if (!r.test(value)) {
          return callback(new Error('请输入展示价'))
        }
      }

      callback()
    }
    let checkBonus = (rule, value, callback) => {
      if (!value) {
        callback(new Error('请输入积分'))
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
        const r = /^[0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入整数'))
        }
      }

      callback()
    }
    let checkLimitCount =(rule,value,callback) =>{
      if(this.formData.ConditionType != 2){
      if (!value) {
        callback(new Error('请输入截止人数'))
      } else if (value < 0) {
        callback(new Error('不能输入负数'))
      } else {
        const r = /^\+?[1-9][0-9]*$/
        if (!r.test(value)) {
          return callback(new Error('请输入正整数'))
        }
      }
      }
      callback()
    }
    return {
      form: {
        name: '',
        region: 'beijing',
        img: '',
        img1: '',
        txt: '<p>hello world!!</p>',
      },
      serverUrl: process.env.VUE_APP_UPLOAD_API,
      file: null,
      IsCanWechatConfig:false,
      formData: {
        MallID: this.$route.query.mallID,
        ExpireTime: 7,
        ConditionType: 1,
        PrizeName: '',
        Photo: '',
        Rank: 0,
        WeixinRelay: { Title: '', Content: '', Photo: '' },
        BonusPrize:0,
        PrizeType:0,
        Status:0
      },
      oldFormData: {
        PrizeID: '',
        RefID: '',
      },
      formData3: {
        IsNotShowChanceAdd:true,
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
      StockCount: -1,
      PrizeName: '',
      loading: true,
      id: 0,
      isDisable: true,
      isDetail: false,
      rules: {
        Name: [{ required: true, message: '请输入活动名称', trigger: 'blur' }],
        //LimitCount: [{ required: true, message: '请输入截止人数', trigger: 'change' }],
        LimitCount: [{ validator: checkLimitCount, trigger: 'blur' }],
        StartTime: [{ required: true, validator: checkStartTime, trigger: 'blur' }],
        EndTime: [{ required: true, validator: checkEndTime, trigger: 'blur' }],
        //Bonus: [{ required: true, message: '请输入参与积分', trigger: 'change' }],
        Bonus: [{ validator: checkBonus, trigger: 'blur' }],
        PrizeCount: [{ required: true, validator: checkPrizeCount, trigger: 'blur' }],
        PrizeName: [{ required: true, message: '请选择奖品', trigger: 'blur' }],
        Photo: [{ required: true, message: '请上传图片', trigger: 'blur' }],
        ExpireTime: [{ required: true, validator: checkExpireTime, trigger: 'blur' }],
        Price: [{ validator: checkPrice, trigger: 'blur' }],
        Rank: [{ validator: checkRank, trigger: 'blur' }],
        PrizeDesc: [{ required: true, message: '请填写奖品说明', trigger: 'blur' }],
      },
    }
  },
  created() {
    var id = this.$route.query.id
    this.getConfig()
    this.isDetail = this.$route.query.isDetail == 'true' ? true : false
     this.$route.meta.title="";
     if (id && id > 0) {
      if (this.isDetail) {
        this.$route.meta.title = "活动详情";
      } else {
        this.$route.meta.title = "编辑活动";
      }
    }
    this.id = id
    if (id > 0) {
      this.getFortuneByID(id)
    } else {
      this.loading = false
    }
  },
  mounted() {},
  methods: {
    goBack(){  let params = {mallID:this.$route.query.mallID,lotteryType:1}; 
    this.$router.push({name:process.env.VUE_APP_BASE_PUBLICPAGE == "2"?"FortuneIndex":"GameIndex",query:params})},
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
    async getConfig() {
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    async handleWeixinRelayPhotoSuccess(obj) {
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
    async save() {
      var id = this.$route.query.id
      let res
      if (!this.formData.RefID && this.formData.PrizeType != 4) {
        this.$message.error('未获取到奖品品ID,请重新选择奖品')
        return
      }
      this.formData.MallName = this.$store.getters.mallInfo.MallName
      console.log(this.formData)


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
      }

        this.formData.IsOpenAddWeComContacts = false
        this.formData.WeComContactsSendChance = 1
        this.formData.WeComContactsConfig = ''
        this.formData.WeComContactsQrCode = ''
         this.formData.IsOpenAddWeComCrowd = false
        this.formData.WeComCrowdSendChance = 1
        this.formData.WeComCrowdConfig = ''
        this.formData.WeComCrowdQrCode = ''


      if (id > 0) {
        this.formData.ID = id
        res = await editFortune(this.formData)
      } else {
        if(this.formData.ConditionType == 2){
          this.formData.RemnantCount = 0;
        }else{
        this.formData.RemnantCount = this.formData.LimitCount
        }
        res = await addFortune(this.formData)
      }

      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'fortuneManage', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
    async getFortuneByID(id) {
      let res = await getFortuneByID({ id: id })
      if (res.m == 1) {
        this.formData = res.d
        this.formData.Status = res.d.ShelfStatus == -1?0:res.d.ShelfStatus
        this.loading = false
        let file = parseFilePath(res.d.Photo)
        this.form.img = `${file.prev}`
        let file1 = parseFilePath(res.d.WeixinRelay.Photo)
        this.form.img1 = `${file1.prev}`
        //保存原来奖品值
        this.oldFormData.RefID = this.formData.RefID
        this.oldFormData.PrizeCount = this.formData.PrizeCount

        this.formData3.IsNotShowChanceAdd=true
        this.formData3.IsOpenJoinThreshold=res.d.IsOpenJoinThreshold
        this.formData3.ThresholdType= res.d.ThresholdType
        this.formData3.ThresholdFirstID= res.d.ThresholdFirstID ==''?"0":res.d.ThresholdFirstID
        this.formData3.ThresholdSecondID= res.d.ThresholdSecondID ==''?"0":res.d.ThresholdSecondID

        this.formData3.IsOpenAddWeComContacts= false
        this.formData3.WeComContactsSendChance= 1
        this.formData3.IsOpenAddWeComCrowd= false
        this.formData3.WeComCrowdSendChance= 1
        this.formData3.WeComContactsConfig= '' //机会加赠企微联系人配置
        this.formData3.WeComContactsQrCode= '' //机会加赠企微
        this.formData3.WeComCrowdConfig= '' //机会加赠企微群
        this.formData3.WeComCrowdQrCode= '' //机会加赠企微群码配置

      }
    },
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save()
        } else {
          return false
        }
      })
    },
    async handleRemove() {
      this.form.img = ``
      this.formData.WeixinRelay.Photo = ``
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
      var id = this.$route.query.id

      if (JSON.stringify(e) != '{}') {
        this.formData.PrizeType = e.PrizeType
        this.formData.RefID = e.RefID
        this.formData.PrizeName = e.Name
        this.formData.Code = e.Code
        this.formData.PrizeDesc = e.Desc
        this.formData.PrizeBonus = e.Bonus
        this.formData.CVRID = e.CVRID
        this.formData.CVRNo = e.CVRNo
        this.formData.CVRName = e.CVRName
        this.formData.CVTypeID = e.CVTypeID
        this.formData.CVTypeName = e.CVTypeName
        this.StockCount = e.StockCount
        this.PrizeName = e.Name
        if (id > 0) {
          if (!(this.oldFormData.RefID == e.RefID)) {
            this.isDisable = false
            this.formData.PrizeCount = ''
          } else {
            this.isDisable = true
            this.formData.PrizeCount = this.oldFormData.PrizeCount
          }
        }
      }
    },
    selectPrize() {
      if (this.formData.ShelfStatus == 1) {
        this.$confirm('活动已上架，请谨慎更换奖品', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            this.$refs.prizeRef.showDialog()
          })
          .catch(() => {})
      } else {
        this.$refs.prizeRef.showDialog()
      }
    },
    handleConditionTypeChange () {
      this.$refs["formData"].clearValidate(['LimitCount', 'EndTime'])
    }
  },
}
</script>
<style lang="scss">
.height243style {
  width: 800px;
  height: 243px;
}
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