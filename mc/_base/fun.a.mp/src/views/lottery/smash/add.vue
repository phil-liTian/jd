<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}{{ this.$route.query.id ? "" : "新增活动" }}</h1>
       <div class="act">  <h1><a @click="goBack">←返回活动列表</a></h1></div>
    </div>
    <div class="pg-box">
      <el-row>
        <el-form
          :model="formData"
          ref="Form"
          label-width="250px"
          :rules="formRules"
          :disabled="isDetail"
        >
          <div v-show="isFirstStep">
            <div class="box-t1">
              <div class="t">活动基本设置</div>
            </div>
            <el-form-item label="活动名称" prop="Name">
              <el-input v-model="formData.Name" class="wd-350" maxlength="10"></el-input>
            </el-form-item>
            <el-form-item label="活动时间" prop="DateTime">
              <el-date-picker
                v-model="formData.DateTime"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                style="width:350px"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="砸金蛋提示文案" prop="Explain">
              <el-input v-model="formData.Explain" class="wd-350"></el-input>
            </el-form-item>
            <el-form-item label="规则说明" prop="Content">
              <div class="edit-zindexout">
                <Editor v-model="formData.Content" class="ht-350 wd-800" refN1="c" />
                <div class="edit-zindex height343style" v-if="isDetail"></div>
              </div>
            </el-form-item>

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
                :http-request="handleAvatarSuccess"
              >
                <img
                  v-if="formData.WeixinRelay.Photo"
                  :src="form.img"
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
            <div class="box-t1">
              <div class="t">规则设置</div>
            </div>
            <el-form-item label="兑奖过期时间（天）" prop="ExpireTime">
              <el-input v-model.number="formData.ExpireTime" class="wd-350"></el-input>*设置为0为则没有过期时间
            </el-form-item>
            <el-form-item label="免费砸蛋次数" prop="CountByFree">
              <el-input-number :min="0" v-model="formData.CountByFree" label="描述文字"></el-input-number>个每人每天
            </el-form-item>
            <el-form-item label="参与积分" prop="Bonus">
              <el-input v-model="formData.Bonus" class="wd-350"></el-input>积分/个
            </el-form-item>

            <el-form-item label="积分换金蛋" prop="CountLimitByDay">
              <el-input v-model.number="formData.CountLimitByDay" class="wd-350"></el-input>个每人每天
            </el-form-item>
            <el-form-item label="活动期间用户可获特殊碎片值上限" prop="SpecialPieceLimit">
              <el-input v-model.number="formData.SpecialPieceLimit" class="wd-350"></el-input>
            </el-form-item>
            <el-form-item label="活动期间用户可获普通碎片值上限" prop="NormalPieceLimit">
              <el-input v-model.number="formData.NormalPieceLimit" class="wd-350"></el-input>
            </el-form-item>

            <el-form-item label="概率配置">
              <template>
                <el-table :data="formData.ChanceList" border style="width:402px;">
                  <el-table-column prop="ChancePrizeType" label="碎片类型" width="80">
                    <template
                      slot-scope="scope"
                    >{{convertChangePrizeType(scope.row.ChancePrizeType)}}</template>
                  </el-table-column>
                  <el-table-column prop="PieceCount" label="碎片值" width="80"></el-table-column>

                  <el-table-column prop="DailyChance" label="日常掉落概率%" width="120">
                    <template slot-scope="scope">
                      <el-form :model="scope.row" :disabled="isDetail">
                        <el-form-item
                          size="mini"
                          :rules="[{ required: true, message: '必填'}]"
                          class="form-selfitem"
                        >
                          <el-input
                            v-if="scope.$index>2"
                            v-model.number="scope.row.DailyChance"
                            type="number"
                          ></el-input>
                          <span v-else class="cell self-cell">{{scope.row.DailyChance}}</span>
                        </el-form-item>
                      </el-form>
                    </template>
                  </el-table-column>
                  <el-table-column prop="SpecialChance" label="限时掉落概率%" width="120">
                    <template slot-scope="scope">
                      <el-form :model="scope.row" :disabled="isDetail">
                        <el-form-item
                          size="mini"
                          :rules="[{ required: true, message: '必填'}]"
                          class="form-selfitem"
                        >
                          <el-input type="number" v-model.number="scope.row.SpecialChance"></el-input>
                          <!-- <span v-else>{{scope.row.SpecialChance}}</span> -->
                        </el-form-item>
                      </el-form>
                    </template>
                  </el-table-column>
                </el-table>
              </template>
            </el-form-item>
            <el-form-item label-width="140px"></el-form-item>


            <div class="box-t1" v-if="IsCanWechatConfig || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd">
              <div class="t">企微活动配置<span style="margin-left: 10px;color:red;">需开通企微管家方可使用</span></div>
            </div>
            <qwForm :formData="formData3" ref="qwForm" :details="formData" v-if="IsCanWechatConfig  || formData3.IsOpenJoinThreshold || formData3.IsOpenAddWeComContacts || formData3.IsOpenAddWeComCrowd"/>


          </div>
          <div v-show="isShowPrize">
            <div class="box-t1">
              <div class="t">奖池列表</div>
            </div>
            <el-form-item label style="white-space:nowrap;">
              <el-col :span="6">
                <el-button type="primary" @click="selectPrize(false)" round>选择奖品</el-button>
              </el-col>
            </el-form-item>
            <el-form-item>
              <template>
                <el-table :data="specialTable" border>
                  <el-table-column prop="PrizeType" label="奖品类型" width="80">
                    <template slot-scope="scope">{{convertChangePrizeType(scope.row.PrizeType)}}</template>
                  </el-table-column>
                  <el-table-column prop="Name" label="奖品名称" min-width="80"></el-table-column>
                  <el-table-column prop="Code" label="奖品编号" width="80"></el-table-column>
                  <el-table-column prop="PrizeCategory" label="奖品等级" width="120">
                    <template slot-scope="scope">{{convertPrizeCategory(scope.row.PrizeCategory)}}</template>
                  </el-table-column>
                  <el-table-column prop="AssetType" label="碎片类型" width="120">
                    <template slot-scope="scope">{{convertAssetType(scope.row.AssetType)}}</template>
                  </el-table-column>
                  <el-table-column prop="AssetValue" label="碎片值" width="120"></el-table-column>
                  <el-table-column prop="ShelfStatus" label="奖品状态" width="120">
                    <template slot-scope="scope">{{scope.row.ShelfStatus==1?'下架':'上架'}}</template>
                  </el-table-column>
                  <el-table-column prop="StartTime" label="每日开放时间" min-width="150">
                    <template
                      slot-scope="scope"
                    >{{scope.row.StartTime?scope.row.StartTime+'-'+scope.row.EndTime:""}}</template>
                  </el-table-column>
                  <el-table-column prop="TotalPrizeCount" label="初始配额" min-width="80"></el-table-column>
                  <el-table-column prop="PrizeCount" label="剩余配额" min-width="80"></el-table-column>

                  <el-table-column fixed="right" label="操作" min-width="100">
                    <template slot-scope="scope">
                      <el-button type="text" @click="editSpecialPrize(scope.row,scope.$index)">编辑</el-button>
                      <el-button
                        type="text"
                        v-if="scope.row.ShelfStatus==1 && scope.row.ID != undefined && scope.row.ID > 0"
                        @click="prizeShelfOnOp(scope.row,scope.$index)"
                      >上架</el-button>
                      <el-button type="text" v-if="scope.row.ShelfStatus==2 && scope.row.ID != undefined && scope.row.ID > 0" @click="prizeShelfOffOp(scope.row,scope.$index)">下架</el-button>
                      <el-button
                        v-if="checkPermission('Smash_AdjustPrizeCount') && scope.row.ID != undefined && scope.row.ID > 0"
                        @click="changePrizeCount(scope.row)"
                        type="text"
                        size="small"
                      >调整配额</el-button>
                      <el-button type="text" v-if="scope.row.ID == undefined || scope.row.ID == 0" @click="prizeShelfDel(scope.$index)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </template>
            </el-form-item>
            <el-form-item label-width="140px"></el-form-item>
          </div>
        </el-form>
        <el-row>
          <el-button type="primary" @click="save()" v-show="isFirstStep">下一步</el-button>
          <el-button class="mg-t-10" type="primary" @click="prev()" v-show="isShowPrize">上一步</el-button>
          <el-button
            class="mg-t-10"
            type="primary"
            @click="allSave()"
            v-show="!isDetail && isShowPrize"
          >保存</el-button>
        </el-row>
      </el-row>
      <Prize ref="prizeRef" @rowSelecteds="rowSelected"></Prize>
    </div>
    <el-dialog :visible.sync="dspecial" width="50%" title="编辑奖品">
      <el-form :model="specialrow" label-width="120px" :rules="specialRules" ref="specialForm">
        <el-form-item v-if="!specialrow.ID && specialrow.PrizeType!=4">
          <span>当前库存数量{{specialrow.StockCount}}</span>
        </el-form-item>       
        <el-form-item  label="奖品名称" prop="Name">
          <el-input v-model="specialrow.Name" style="width:50%"></el-input>
            <span v-if="specialrow.PrizeType==4" style="color:red"><br> *修改积分类型奖项的奖品名称后，生效积分值不变，如有需求请下架该奖项后进行新增奖项</span>
        </el-form-item>
         <el-form-item v-if="specialrow.PrizeType==4 && specialrow.Bonus>0" label="积分值">
            <span>{{specialrow.Bonus}}积分</span>
          </el-form-item>
        <el-form-item label="奖品等级" prop="PrizeCategory">
          <el-select
            v-model="specialrow.PrizeCategory"
            style="width:50%"
            @change="selectPrizeCategory"
          >
            <el-option :label="'特等奖'" :value="2"></el-option>
            <el-option :label="'普通奖'" :value="1"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item v-if="!specialrow.ID" label="奖品数量" prop="PrizeCount">
          <el-input v-model="specialrow.PrizeCount" style="width:50%"></el-input>
        </el-form-item>

        <!-- <el-form-item label="碎片类型" prop="AssetType">
          <el-select v-model="specialrow.AssetType" style="width:50%">
            <el-option :label="'特殊碎片'" :value="2"></el-option>
            <el-option :label="'普通碎片'" :value="1"></el-option>
          </el-select>
        </el-form-item>-->
        <el-form-item label="碎片值" prop="AssetValue">
          <el-input v-model="specialrow.AssetValue" style="width:50%"></el-input>
        </el-form-item>

        <el-form-item label="奖品数量" prop="ChangeCount" v-if="specialrow.ID>0">
          <span v-if="specialrow.ID>0">{{specialrow.PrizeCount}}</span>
        </el-form-item>
        <el-form-item prop="DateTime" label="每日开放时间" v-if="specialrow.PrizeCategory==2">
          <el-time-picker
            is-range
            v-model="specialrow.DateTime"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            placeholder="选择时间范围"
            style="width:50%"
          ></el-time-picker>
        </el-form-item>
        <el-form-item prop="Photo" label="奖品图">
          <el-upload
            action="#"
            :show-file-list="false"
            class="avatar-uploader"
            :http-request="handleAvatarPrize"
          >
            <img v-if="formPrize.img" :src="formPrize.img" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon"></i>
            <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
          </el-upload>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dspecial=false">取 消</el-button>
        <el-button type="primary" @click="saveSpecialRow()">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog
      title="调整奖品数量"
      :visible.sync="dialogPrizeCountVisible"
      style="width:50%;margin:0 auto"
    >
      <el-form :model="formData">
        <el-form-item label="当前奖品数量">{{prizeCountFormData.PrizeCount}}</el-form-item>
        <el-form-item label="调整数量" label-width="100px">
          <el-input-number v-model="prizeCountFormData.ChangeCount"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveChangePrizeCount()">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import Editor from '@/components/Editor'
import { UpLoad } from '@/api/upload'
import Prize from '@/components/Prize'
import { getWecomConfig } from '@/api/lottery/globalconfig'
import {
  addPrizeMultiApi,
  getPrizeMultiApi,
  getPrizeApi,
  addApi,
  getByIDApi,
  updateApi,
  getFakeDatasApi,
  checkWinRecordApi,
  changeShelfStatusApi,
  prizeShelfOnApi,
  prizeShelfOffApi,
  adjustPrizeCount,
} from '@/api/lottery/smash'
import { formatImgUrl, uploadSuccess, parseFilePath, uploadFile } from '@/utils'
import Pagination from '@/components/Pagination'
import imgup from '@/components/ImgUp'
import qwForm from '@/components/qw/qwForm'
import config from '@/utils/config'
export default {
  components: { Prize, Editor, Pagination, imgup,qwForm },
  data() {
    let checkExplain = (rule, value, callback) => {
      debugger
      if (!value) {
        callback(new Error('必填'))
      } else if (value.length > 16) {
        callback(new Error('字数限制16个字符以内'))
      }

      callback()
    }
    return {
      form: {
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
      },
      formPrize: {
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
      },

      dpVisible: false,
      isDetail: false,
      isPrizeList: false,
      StockCount: -1,
      IsCanWechatConfig:false,
      formData: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        DateTime: [],
        Name: '',
        Content: '',
        Explain: '',
        ExpireTime: 7,
        //Bonus: 1,
        PrizeName: '',
        //Degree: 1,
        Photo: '',
        //InitCount: 0,
        ImgUrl: '',
        WeixinRelay: { Title: '', Content: '', Photo: '' },
        ChanceList: [
          { ChancePrizeType: 5, PieceCount: 1, DailyChance: 0, SpecialChance: 15 },
          { ChancePrizeType: 5, PieceCount: 5, DailyChance: 0, SpecialChance: 10 },
          { ChancePrizeType: 5, PieceCount: 10, DailyChance: 0, SpecialChance: 5 },
          { ChancePrizeType: 6, PieceCount: 0, DailyChance: 80, SpecialChance: 20 },
          { ChancePrizeType: 6, PieceCount: 1, DailyChance: 5, SpecialChance: 10 },
          { ChancePrizeType: 6, PieceCount: 5, DailyChance: 3, SpecialChance: 30 },
          { ChancePrizeType: 6, PieceCount: 10, DailyChance: 12, SpecialChance: 10 },
        ],
        //SpecialPieceLimit: 800,
        //NormalPieceLimit: 600,
        //CountByFree: 0,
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
      prizeCountFormData: [],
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
      dialogPrizeCountVisible: false,
      formRules: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
        ExpireTime: [
          { required: true, message: '必填', trigger: 'blur' },
          { type: 'number', message: '必须为数字' },
        ],
        PrizeCount: [{ required: true, message: '必填', trigger: 'blur' }],
        Photo: [{ required: true, message: '必填', trigger: 'blur' }],
        Content: [{ required: true, message: '必填', trigger: 'blur' }],
        Degree: [{ required: true, message: '必填', trigger: 'blur' }],
        FreeCountByDay: [{ required: true, message: '必填', trigger: 'blur' }],
        Bonus: [{ required: true, message: '必填', trigger: 'blur' }],
        FeeCountByDay: [
          { required: true, message: '必填', trigger: 'blur' },
          { type: 'number', message: '必须为数字' },
        ],
        ConditionType: [{ required: true, message: '必填', trigger: 'change' }],
        DateTime: [{ required: true, message: '必填', trigger: 'change' }],
        Explain: [{ required: true, validator: checkExplain, trigger: 'blur' }],
        CountLimitByDay: [{ required: true, message: '必填', trigger: 'blur' }],
        SpecialPieceLimit: [{ required: true, message: '必填', trigger: 'blur' }],
        NormalPieceLimit: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      specialRules: {
        PrizeCategory: [{ required: true, message: '必填', trigger: 'change' }],
        DateTime: [{ required: true, message: '必填', trigger: 'change' }],
        Name: [{ required: true, message: '必填', trigger: 'change' }],
        PrizeCount: [{ required: true, message: '必填', trigger: 'blur' }],
        AssetValue: [{ required: true, message: '必填', trigger: 'blur' }],
        Photo: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      timestamp: 0,
      prizeCountDisable: true,
      refID: 0,
      isNormal: false,
      normalTable: [],
      specialTable: [],
      dnormal: false,
      dspecial: false,
      normalrow: {},
      specialrow: { Photo: '',DateTime:[new Date(new Date().getFullYear(),1,1,8,10),new Date(new Date().getFullYear(),1,1,20,10)] },
      rowIndex: -1,
      isShowPrize: false,
      isFirstStep: true,
      specialForm: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      isShowDateTime: true,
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
    let isPrizeList = this.$route.query.isPrizeList == 'true' ? true : false
    if (isPrizeList) {
      this.isShowPrize = true
      this.isFirstStep = false
    }
    if (id) {
      this.getByID(id)
    }
  },
  methods: {
    goBack(){  let params = {mallID:this.$route.query.mallID,lotteryType:3}; this.$router.push({name:process.env.VUE_APP_BASE_PUBLICPAGE == "2"?"SmashIndex":"GameIndex",query:params})},
    async prizeShelfOnOp(data,index) {      
      if (!data.ID || data.ID <= 0) {
        this.$message.warning('请先编辑奖品信息')
        return
      }
      this.rowIndex = index
      let res = await prizeShelfOnApi({ ID: data.ID, lotteryID: data.LotteryID })
      if (res.m == 1) {
        this.$message.success('上架成功')
        //this.getPrizeMulti(data.LotteryID)        
        this.getOnePrizeMulti(data.ID,true)
      } else {
        this.$message.error(res.e)
      }
    },
    async getConfig() {      
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.IsCanWechatConfig = d
    },
    prizeShelfDel(index){     
      this.specialTable.splice(index,1);
    },
    async prizeShelfOffOp(data,index) {
      this.rowIndex = index
      let res = await prizeShelfOffApi({ ID: data.ID, lotteryID: data.LotteryID })
      if (res.m == 1) {
        this.$message.success('下架成功')
        //this.getPrizeMulti(data.LotteryID)
        this.getOnePrizeMulti(data.ID,true)
      } else {
        this.$message.error(res.e)
      }
    },
    async saveChangePrizeCount() {
      let res = await adjustPrizeCount(this.prizeCountFormData)
      if (res.m == 1) {
        debugger
        this.$message.success('更新成功')
        this.dialogPrizeCountVisible = false
        this.getPrizeMulti(this.prizeCountFormData.LotteryID)
      } else {
        this.$message.error(res.e)
      }
    },
    changePrizeCount(row) {
      if (!row.ID || row.ID <= 0) {
        this.$message.warning('请先编辑奖品信息')
        return
      }
      debugger
      this.prizeCountFormData = _.cloneDeep(row)
      console.log(this.prizeCountFormData)
      this.dialogPrizeCountVisible = true
      this.prizeCountFormData.LotteryID = row.LotteryID
    },
    selectPrizeCategory(e) {
      this.specialrow.AssetType = e
      if (e == 1) {
        this.isShowDateTime = false
      } else {
        this.isShowDateTime = true
      }
    },
    allSave() {
      if (this.specialTable.length > 0) {
        this.$message.success('保存成功')
      } else {
        this.$message.warning('请选择奖品')
      }
    },
    prev() {
      this.isShowPrize = false
      this.isFirstStep = true
    },
    convertAssetType(type) {
      if (!type) {
        return ''
      }
      switch (type) {
        case 1:
          return '普通碎片'
          break
        default:
          return '特殊碎片'
          break
      }
    },
    convertPrizeCategory(type) {
      if (!type) {
        return ''
      }
      switch (type) {
        case 1:
          return '普通奖'
          break
        default:
          return '特等奖'
          break
      }
    },
    saveNormalRow() {
      let row = this.normalTable[this.rowIndex]
      row.PrizeCount = this.normalrow.PrizeCount
      row.ChangeCount = this.normalrow.ChangeCount
      row.AssetValue = this.normalrow.AssetValue
      this.dnormal = false
    },
   saveSpecialRow() {
      if (this.specialrow.PrizeCategory == 2) {
        debugger
        this.specialrow.StartTime = this.specialrow.DateTime[0].getHours()+":"+this.specialrow.DateTime[0].getMinutes()+":"+this.specialrow.DateTime[0].getSeconds()
        this.specialrow.EndTime = this.specialrow.DateTime[1].getHours()+":"+this.specialrow.DateTime[1].getMinutes()+":"+this.specialrow.DateTime[1].getSeconds()
        console.log(this.specialrow.StartTime)
      } else {
        this.specialrow.StartTime = null
        this.specialrow.EndTime = null
      }

      this.specialrow.LotteryID = this.formData.ID
      this.specialrow.lotteryType = 3
      this.$refs.specialForm.validate(val => {
        if (val) {
          this.addPrizeMulti()
        }
      })
    },
    async handleRemove() {
      this.form.img = ``
      this.formData.WeixinRelay.Photo = ``
      return false
    },
    // resetTotalChanceAdjust(){
    //   let totalChance = 0
    //   this.specialTable.forEach(d => {
    //       if (d.ShelfStatus == 2) {
    //         totalChance = this.addNum(d.Chance, totalChance)
    //       }
    //   })
    //   this.totalChance = totalChance
    // },
    setPrizeValue(d,isadjust){
        this.specialTable.splice(this.rowIndex,1,d);
        // 是否计算中奖概率
        if(isadjust){
         // this.resetTotalChanceAdjust()
        }
    },
    async addPrizeMulti() {
      let res = await addPrizeMultiApi(this.specialrow)
      if (res.m == 1) {
        this.dspecial = false
        //this.getPrizeMulti(this.specialrow.LotteryID)
         if(this.specialrow.ID>0){
           this.getOnePrizeMulti(res.d,false)
        }else{
           this.getOnePrizeMulti(res.d,false)
        }
      } else {
        this.$message.error(res.e)
      }
    },
    async getPrizeMulti(lotteryID) {
      debugger
      let res = await getPrizeMultiApi({ lotteryID: lotteryID, lotteryType: 3 })
      if (res.d) {
        res.d.forEach(d => {
          if (d.PrizeCategory == 2) {
            d.StartTime = d.StartTime.substring(11, 19) 
            d.EndTime = d.EndTime.substring(11, 19) 
          }
        })
        this.specialTable = res.d
      }
    },

    editNormalPrize(e, index) {
      this.rowIndex = index
      this.normalrow = e
      this.dnormal = true
    },
    getOnePrizeMulti(id,isadjust){
      let lotteryID = this.formData.ID
       getPrizeApi({ID:id, lotteryID: lotteryID,LotteryType:3 }).then(res => {
        if (res.d) {
          // 设置数据
          this.setPrizeValue(res.d,isadjust)
        }
      })
    },
    editSpecialPrize(e, index) {
      let row = _.cloneDeep(e)
      this.specialrow=[]
      this.formPrize.img=""
      if (row.Photo) {
        let file = parseFilePath(row.Photo)
        this.formPrize.img = `${file.prev}`
      }
      this.rowIndex = index
      this.specialrow = row
      if (row.PrizeCategory == 2) {
        this.specialrow.DateTime = [new Date(`2020-01-01 ${row.StartTime}`), new Date(`2020-01-01 ${row.EndTime}`)]
      }
      this.specialrow = Object.assign({}, this.specialrow)
      this.dspecial = true
      console.log(this.specialrow)
    },
    convertChangePrizeType(type) {
      switch (type) {
        case 1:
          return '实物'
          break
        case 2:
          return '虚拟商品'
          break
        case 3:
          return '券'
          break
        case 4:
          return '积分'
          break
        case 5:
          return '特殊碎片'
          break
        default:
          return '普通碎片'
          break
      }
    },

    conditionTypeSelect(e) {
      if (e == 1) {
        delete this.formData.ChanceByBonus
      } else {
        delete this.formData.ChanceByCount
      }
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
    async getByID(id) {
      let res = await getByIDApi({ id: id })
      if (res.d.WeixinRelay.Photo) {
        let file = parseFilePath(res.d.WeixinRelay.Photo)
        this.form.img = `${file.prev}`
      }

      if (res.d.PrizeMultiList) {
        res.d.PrizeMultiList.forEach(d => {
          if (d.PrizeCategory == 2) {
            d.StartTime = d.StartTime.substring(11, 19) 
            d.EndTime = d.EndTime.substring(11, 19)
          }
        })

        this.specialTable = res.d.PrizeMultiList
        this.specialTable.forEach(row => {
          row.DateTime = [row.StartTime, row.EndTime]
        })
      }

      this.refID = res.d.RefID
      res.d.DateTime = [res.d.StartTime, res.d.EndTime]
      this.formData = res.d
      this.formData.Status = res.d.SmashStatus
      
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

    save() {
      if (this.isDetail) {
        this.isShowPrize = true
        this.isFirstStep = false
        return
      }
      this.$refs.Form.validate(val => {
        if (val) {
          let dailyChanceSum = 0
          let specialChanceSum = 0
          let minus = false
          this.formData.ChanceList.forEach(item => {
            if (item.DailyChance < 0 || item.SpecialChance < 0) {
              minus = true
            }
            dailyChanceSum += item.DailyChance
            specialChanceSum += item.SpecialChance
          })
          if (minus) {
            this.$message.warning('概率不得为负数')
            return
          }

          if (dailyChanceSum != 100) {
            this.$message.warning('日常掉落概率和必须为100')
            return
          }

          if (specialChanceSum != 100) {
            this.$message.warning('限时掉落概率和必须为100')
            return
          }
          if (this.formData.ID > 0) {
            console.log(this.formData)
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
        this.$router.push({ name: 'SmashList', query: { mallID: this.$route.query.mallID } })
      } else if (res.m == 2002) {
        this.$message.error('活动名称已存在')
      } else {
        this.$message.error('保存失败')
      }
    },
    async add() {
      this.formData.PrizeMultiParamList = this.specialTable
      this.formData.StartTime = this.formData.DateTime[0]
      this.formData.EndTime = this.formData.DateTime[1]

      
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
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        this.formData.ID = res.d
        this.isShowPrize = true
        this.isFirstStep = false
      }
      // this.resultCallback(res)
    },
    async update() {
      this.formData.StartTime = this.formData.DateTime[0]
      this.formData.EndTime = this.formData.DateTime[1]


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
      if (res.m != 1) {
        this.$message.error(res.e)
        return
      } else {
        this.isShowPrize = true
        this.isFirstStep = false
      }
      // this.resultCallback(res)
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
        this.formData.WeixinRelay.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    async handleAvatarPrize(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.formPrize.img = `${prev}`
        this.specialrow.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    rowSelected(e) {
      e.ShelfStatus = 1      
      //this.specialTable.push(e)
       for(var i=0;i<e.length;i++){
         //this.specialTable.push(e[i])
          var tableItem = e[i]         
        if(tableItem.PrizeType == 3){
          // 若是券 判断是否存在 若存在则无须再次添加
          var isCanAdd = true
          for(var j=0;j<this.specialTable.length;j++){
            var specialItem = this.specialTable[j];
            if(specialItem.PrizeType == tableItem.PrizeType && specialItem.RefID == tableItem.RefID){
              isCanAdd = false
            }
          }
          if(isCanAdd){
          this.specialTable.push(tableItem)
          }
        }else{
          this.specialTable.push(tableItem)
        }
      }
    },
    selectPrize(e) {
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
.form-selfitem {
  margin-bottom: 0px !important;
}
.self-cell {
  font-size: 12px;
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