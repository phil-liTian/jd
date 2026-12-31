<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getPlateNoList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号：">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="车牌号：">
                  <el-input placeholder="车牌号" v-model="searchData.plateNo" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="会员卡级：" prop="cardLevel">
                  <el-select v-model="searchData.cardLevel" clearable placeholder="请选择会员卡级" style="width: 100%">
                    <el-option v-for="item in memberCardList" :key="item.cardLevel" :label="item.title"
                      :value="item.cardLevel">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="车牌类型：" prop="type">
                  <el-select v-model="searchData.type" clearable placeholder="请选择车牌类型" style="width: 100%">
                    <el-option v-for="item in plateNoTypeStr" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="绑定状态：" prop="bindingStatus">
                  <el-select v-model="searchData.bindingStatus" clearable placeholder="请选择绑定状态" style="width: 100%">
                    <el-option v-for="item in bindingStatusStr" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="绑定时间：">
                  <custom-date-time ref="bindTimeRange" v-model="searchData" beginKey="bindTimeStart"
                    endKey="bindTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="解绑时间：">
                  <custom-date-time ref="unbindTimeRange" v-model="searchData" beginKey="unbindTimeStart"
                    endKey="unbindTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('SJ_PlateNoConfig')" @click="getConfig()"
            type="primary">车牌绑定配置</el-button>
          <el-button plain size="small" v-if="checkPermission('SJ_PlateNoExport')" @click="Export()"
            type="primary">导出</el-button>
          <el-button plain size="small" v-if="checkPermission('SJ_PlateNoBind')" @click="BindPlateNoDialogVisible = true;"
            type="primary">绑车牌</el-button>
          <el-button plain size="small" v-if="checkPermission('SJ_PlateNoList')" @click="gotoUserBingdingList()"
            type="primary">用户车牌记录</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="150" label="记录编号"></el-table-column>
          <el-table-column prop="plateNo" width="110" label="车牌号"></el-table-column>
          <el-table-column prop="mobile" width="110" label="手机号"></el-table-column>
          <el-table-column prop="userId" width="110" label="用户UID"></el-table-column>
          <el-table-column prop="userName" width="120" label="姓名"></el-table-column>
          <el-table-column prop="cardNo" width="130" label="会员卡号"></el-table-column>
          <el-table-column prop="cardTitle" label="卡等级"></el-table-column>
          <el-table-column prop="type" width="90" label="车牌类型">
            <template slot-scope="{ row }">
              <el-tag :type="plateNoTypeCssInit(row.type)">{{
                plateNoTypeStrInit(row.type)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="bindingTime" width="150" label="绑定时间	"></el-table-column>
          <el-table-column prop="bindingStatus" width="90" label="绑定状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.bindingStatus)">{{
                orderStatusStrInit(row.bindingStatus)
              }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="unbindingTime" width="150" label="解绑时间	"></el-table-column>
          <el-table-column prop="unbindingTypeStr" width="150" label="解绑方式">
            <template slot-scope="{ row }">
              <span>{{ row.unbindingTypeStr }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="remark" width="90" label="解绑备注"></el-table-column>
          <el-table-column prop="certificateImage" width="100" label="备注证件">
            <template slot-scope="{ row }">
              <el-image v-if="row.certificateImage !=null " style="width: 100px; height: 100px" :src="formatImgUrl(row.certificateImage, 0, 0)"
                  fit="fill" :preview-src-list="[formatImgUrl(row.certificateImage, 0, 0)]"></el-image>
            </template>
          </el-table-column>


          <el-table-column prop="operation" width="100" label="操作">
            <template slot-scope="{ row }">
              <el-button v-if="checkPermission('SJ_PlateNoUnbind') && row.bindingStatus == 1" type="text" size="small"
                @click=" changeStatus(row.id)">解绑
              </el-button>
              <span v-else>无</span>

            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog width="60%" title="车牌绑定配置" :visible.sync="UpLimitCount" append-to-body>
      <el-form ref="formLimitCount" label-width="200px" size="large">
        <el-form-item label="用户每月添加车牌次数：" prop="UpdateLimitCount">
          <el-row :gutter="20">
            <el-col :span="18">
              <el-select v-model="configureRightsForm.limitCount" clearable placeholder="请选择每月限制次数" style="width: 100%">
                <el-option v-for="     item      in      UpdateLimitCountStr     " :key="item.value" :label="item.label"
                  :value="item.value">
                </el-option>
              </el-select>
            </el-col>
          </el-row>
        </el-form-item>

        <el-form-item label="车牌每日添加次数：" prop="UpdateDailyLimitCount">
          <el-row :gutter="20">
            <el-col :span="18">
              <el-select v-model="configureRightsForm.dailyLimitCount" clearable placeholder="请选择每日限制次数"
                style="width: 100%">
                <el-option v-for="item in UpdateDailyLimitCountStr" :key="item.value" :label="item.label"
                  :value="item.value">
                </el-option>
              </el-select>
            </el-col>
          </el-row>
        </el-form-item>
        <el-form-item label="全生命周期用户车牌号数量：" prop="UpdateLifetimeLimitCount">
          <el-row :gutter="20">
            <el-col :span="14">
              <el-select v-model="configureRightsForm.lifetimeLimitCount" clearable placeholder="请选择限制数量"
                style="width: 100%">
                <el-option v-for="item in UpdateLifetimeLimitCountStr" :key="item.value" :label="item.label"
                  :value="item.value">
                </el-option>
              </el-select>
            </el-col>
            <el-col :span="4">
              <el-button type="primary" size="small" @click="configureRights">配置权益</el-button>
            </el-col>
          </el-row>
        </el-form-item>
      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="
          UpLimitCount = false;
        UpdateLimitCount = 0;
        UpdateDailyLimitCount = 0;
        ">取 消</el-button>
        <el-button size="small" type="primary" @click="UpLimitCountClick">保 存</el-button>
      </span>
    </el-dialog>


    <el-dialog width="60%" title="绑车牌" :visible.sync="BindPlateNoDialogVisible" append-to-body>
      <el-form ref="bindPlateNoModel" :model="bindPlateNoModel" :rules="rules" label-width="170px" size="large">
        <el-form-item label="会员卡号：" prop="cardNo">
          <el-input placeholder="请输入会员卡号" v-model="bindPlateNoModel.cardNo" clearable></el-input>
        </el-form-item>

        <el-form-item label="手机号：" prop="mobile">
          <el-input placeholder="请输入用户手机号" v-model="bindPlateNoModel.mobile" clearable></el-input>
        </el-form-item>

        <el-form-item label="车牌类型：" prop="type">
          <el-select v-model="bindPlateNoModel.type" clearable placeholder="请选择车牌类型" style="width: 100%">
            <el-option v-for="   item    in    plateNoTypeStr     " :key="item.value" :label="item.label"
              :value="item.value">
            </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="车牌号：" prop="plateNo">
          <el-input placeholder="请输入车牌号" v-model="bindPlateNoModel.plateNo" clearable></el-input>
        </el-form-item>

      </el-form>

      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="
          BindPlateNoDialogVisible = false;
        ">取 消</el-button>
        <el-button size="small" type="primary" @click="BindPlateNoClick">确 定</el-button>
      </span>
    </el-dialog>

    <!-- 配置权益对话框 -->
    <el-dialog title="配置权益" :visible.sync="configureRightsDialogVisible" width="80%">
      <el-form :model="configureRightsForm" :rules="rules" label-width="200px" ref="configureRightsForm">
        <el-form-item label="全生命周期用户车牌号数量：">
          <el-select v-model="configureRightsForm.childLifetimeLimitCount" clearable placeholder="请选择限制数量"
            style="width: 100%">
            <el-option v-for="item in UpdateLifetimeLimitCountStr" :key="item.value" :label="item.label"
              :value="item.value">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="高级条件限制：">
          <el-switch v-model="configureRightsForm.advancedCondition"></el-switch>
          <el-radio-group style="margin-left: 25px;" v-model="configureRightsForm.conditionType"
            v-if="configureRightsForm.advancedCondition">
            <el-radio :label="1">需下列条件全部满足</el-radio>
            <el-radio :label="2">需满足下列条件之一</el-radio>
          </el-radio-group>
        </el-form-item>
        <template v-if="configureRightsForm.advancedCondition">
          <!-- <el-form-item label="">
            <el-radio-group v-model="configureRightsForm.conditionType">
              <el-radio :label="1">需下列条件全部满足</el-radio>
              <el-radio :label="2">需满足下列条件之一</el-radio>
            </el-radio-group>
          </el-form-item> -->
          <el-form-item label="会员卡等级：">
            <el-switch v-model="configureRightsForm.memberCardLevel"></el-switch>
          </el-form-item>
          <el-form-item v-if="configureRightsForm.memberCardLevel" label="">
            <el-checkbox-group v-model="configureRightsForm.selectedCardLevels">
              <el-checkbox v-for="item in memberCardList" :key="item.cardLevel" :label="item.cardLevel">
                {{ item.title }}
              </el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item label="用户标签条件：">
            <el-switch v-model="configureRightsForm.userTagCondition"></el-switch>
            <el-link type="primary" :href="tagsrc" target="_blank" class="mg-l-20"
              v-show="configureRightsForm.userTagCondition"
              :disabled="!configureRightsForm.userTagCondition">去配置标签</el-link>
          </el-form-item>
          <template v-if="configureRightsForm.userTagCondition">
            <el-form-item label="" label-width="85px">
              <el-form-item label="选择标签：" prop="selectedTagNames">
                <el-select v-model="configureRightsForm.selectedTagNames" multiple placeholder="请选择标签"
                  style="width: 100%">
                  <el-option v-for="item in tagOptions" :key="item.id" :label="item.name" :value="item.name">
                  </el-option>
                </el-select>
                <div class="help-block">标签D+1更新，无当日新增数据</div>
              </el-form-item>
              <el-form-item label="判断逻辑：" prop="tagLogic">
                <el-radio-group v-model="configureRightsForm.tagLogic">
                  <el-radio :label="1">有以上任意标签时</el-radio>
                  <el-radio :label="2">需拥有以上全部时</el-radio>
                  <el-radio :label="3">
                    需拥有
                    <el-input-number v-model="configureRightsForm.tagCount" :min="1" :max="99"
                      size="mini"></el-input-number>
                    个时
                  </el-radio>
                </el-radio-group>
              </el-form-item>
            </el-form-item>
          </template>
        </template>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="saveConfigureRights">确 定</el-button>
      </span>
    </el-dialog>



    <!-- 添加新的el-dialog组件 -->
    <el-dialog title="拍照上传" :visible.sync="photoUploadDialogVisible" width="60%">
      <el-form :model="photoUploadForm" label-width="100px">

        <el-form-item label="拍照上传:">
          <div class="grid-content bg-purple">

            <customUpload :style="{
              width: '450px',
              height: '450px',
              transform: `rotate(${photoUploadForm.transform}deg)`
            }" v-model="photoUploadForm" fKey="photo" :ShowSty="{
  width: '450',
  height: '450'
}" :check="false" :Iconfontsize="60" :PreviewSrcList="[photoUploadForm.photo]"
              :preSize="{ width: 1732, height: 1048 }">
            </customUpload>
            <div class="takpic">
              <i class="el-icon-refresh-left uppicbtn" @click="transform(-90)">向左旋转</i>
              <el-button class="uppicbtn" @click="$refs.camera.open()" type="primary">拍照</el-button>
              <el-upload class="uppicbtn" action="#" :show-file-list="false" :http-request="handleUploadSuccess">
                <el-button type="primary">上传</el-button>
              </el-upload>
              <i class="el-icon-refresh-right uppicbtn" @click="transform(90)">向右旋转</i>
            </div>
          </div>

        </el-form-item>


        <el-form-item label="备注说明:">
          <el-input type="textarea" v-model="photoUploadForm.remark" :rows="3"></el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="photoUploadDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="submitPhotoUpload">确 定</el-button>
      </span>
    </el-dialog>

    <camera-upload ref="camera" v-model="photoUploadForm" fKey="photo" :width="400" :height="500"></camera-upload>

  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import CameraUpload from "@/components/CameraUpload";
import customUpload from "@/components/customUpload";

import { mapGetters } from "vuex";
import { GetPlateNoList, UnbindingPlateNo, GetParkPlateNoConfig, UpdateParkPlateNoConfig, AdminBindPlateNo, ExportPlateNoList, GetMallTags } from "@/api/shangjia-api";
import { GetMemberCardConfig } from "@/api/xhj-api";
import { formatImgUrl, uploadSuccess } from "@/utils";

export default {
  components: {
    CameraUpload,
    customUpload,
    customTable,
    customDateTime
  },
  data() {
    return {
      tagsrc: "",
      UpdateLimitCountStr: [
        {
          value: 0,
          label: "不限制"
        },
        {
          value: 1,
          label: "每月1次"
        },
        {
          value: 2,
          label: "每月2次"
        },
        {
          value: 3,
          label: "每月3次"
        },
        {
          value: 4,
          label: "每月4次"
        },
        {
          value: 5,
          label: "每月5次"
        },
        {
          value: 6,
          label: "每月6次"
        },
        {
          value: 7,
          label: "每月7次"
        },
        {
          value: 8,
          label: "每月8次"
        },
        {
          value: 9,
          label: "每月9次"
        },
        {
          value: 10,
          label: "每月10次"
        }
      ],
      UpdateDailyLimitCountStr: [
        {
          value: 0,
          label: "不限制"
        },
        {
          value: 1,
          label: "每日1次"
        },
        {
          value: 2,
          label: "每日2次"
        },
        {
          value: 3,
          label: "每日3次"
        },
        {
          value: 4,
          label: "每日4次"
        },
        {
          value: 5,
          label: "每日5次"
        },
        {
          value: 6,
          label: "每日6次"
        },
        {
          value: 7,
          label: "每日7次"
        },
        {
          value: 8,
          label: "每日8次"
        },
        {
          value: 9,
          label: "每日9次"
        },
        {
          value: 10,
          label: "每日10次"
        }
      ],
      bindingStatusStr: [
        {
          value: 1,
          label: "正常"
        },
        {
          value: 2,
          label: "已解绑"
        }
      ],
      plateNoTypeStr: [
        {
          value: 2,
          label: "至尊车牌"
        },
        {
          value: 1,
          label: "普通车牌"
        }
      ],
      UpdateLifetimeLimitCountStr: [
        {
          value: 0,
          label: "不限制"
        },
        {
          value: 1,
          label: "1个"
        },
        {
          value: 2,
          label: "2个"
        },
        {
          value: 3,
          label: "3个"
        },
        {
          value: 4,
          label: "4个"
        },
        {
          value: 5,
          label: "5个"
        }
      ],
      UpLimitCount: false,
      searchData: {
        cardNo: "",
        cardLevel: null,
        mobile: "",
        plateNo: "",
        type: null,
        bindingStatus: null,
        bindTimeStart: "",
        bindTimeEnd: "",
        unbindTimeStart: "",
        unbindTimeEnd: ""
      },
      configureRightsDialogVisible: false,
      configureRightsForm: {
        limitCount: 0,
        dailyLimitCount: 0,
        lifetimeLimitCount: 0,
        childLifetimeLimitCount: 0,
        advancedCondition: false,
        conditionType: 0, // 默认选择"需下列条件全部满足"
        memberCardLevel: false,
        selectedCardLevels: [],
        userTagCondition: false,
        selectedTagNames: [],
        tagLogic: 0,
        tagCount: 0
      },
      BindPlateNoDialogVisible: false,
      bindPlateNoModel: {},
      rules: {
        // cardNo: [{ required: true, message: "请输入会员卡号", trigger: "blur" }],
        type: [{ required: true, message: "请选择车牌号类型", trigger: "blur" }],
        plateNo: [{ required: true, message: "请输入车牌号", trigger: "blur" }],
        selectedTagNames: [{ required: true, message: "请选择标签", trigger: "change" }],
        tagLogic: [{ required: true, message: "请选择判断逻辑", trigger: "change" }]
      },
      memberCardList: [],
      tagOptions: [],
      curritem: null,
      cameraImg: {
        path: ""
      },
      photoUploadDialogVisible: false,
      photoUploadForm: {
        photo: "",
        transform: 0,
        remark: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMemberCardConfig()
    this.getMallTags()
    this.tagsrc = `${process.env.VUE_APP_TAG_SRC}?mallID=${this.mallId}`;
  },
  methods: {
    getPlateNoList: GetPlateNoList,
    getMemberCardConfig() {
      GetMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            this.memberCardList = response.d.data;
          }
        })
        .catch(() => { });
    },
    getMallTags() {
      GetMallTags({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            this.tagOptions = response.d.data;
          }
        })
        .catch(() => { });
    },
    Export() {
      debugger
      ExportPlateNoList(this.searchData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this
              .$confirm("导出成功,请前往下载中心下载?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
              })
              .then(() => {
                let gourl = process.env.VUE_APP_LOCAL + 'a/home/export/mlist?mallID=' + this.mallId + "&groupID=6";
                console.log(gourl)
                window.open(gourl);
              })
              .catch(() => { });

          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "danger";
      else return "info";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "正常";
      else if (status == 2) return "已解绑";
      else return "未知";
    },
    plateNoTypeCssInit(status) {
      if (status == 2) return "warning";
      else if (status == 1) return "primary";
      else return "info";
    },
    plateNoTypeStrInit(status) {
      if (status == 2) return "至尊车牌";
      else if (status == 1) return "普通车牌";
      else return "未知";
    },
    UpLimitCountClick() {
      if (this.configureRightsForm.limitCount > 0 && this.configureRightsForm.dailyLimitCount > this.configureRightsForm.limitCount) {
        this.$message.error("每日限额不能大于每月限额");
        return;
      }

      if (this.configureRightsForm.advancedCondition) {
        if (!this.configureRightsForm.conditionType || (this.configureRightsForm.conditionType !== 1 && this.configureRightsForm.conditionType !== 2)) {
          this.$message.error("请选择高级条件限制类型");
          return;
        }

        if (this.configureRightsForm.memberCardLevel && this.configureRightsForm.selectedCardLevels.length === 0) {
          this.$message.error("请选择会员卡等级");
          return;
        }

        if (this.configureRightsForm.userTagCondition) {
          if (this.configureRightsForm.selectedTagNames.length === 0) {
            this.$message.error("请选择用户标签");
            return;
          }
          if (!this.configureRightsForm.tagLogic || (this.configureRightsForm.tagLogic !== 1 && this.configureRightsForm.tagLogic !== 2 && this.configureRightsForm.tagLogic !== 3)) {
            this.$message.error("请选择标签判断逻辑");
            return;
          }
          if (this.configureRightsForm.tagLogic === 3 && (!this.configureRightsForm.tagCount || this.configureRightsForm.tagCount < 1)) {
            this.$message.error("请输入正确的标签数量");
            return;
          }
        }


        if (this.configureRightsForm.lifetimeLimitCount > 0 && this.configureRightsForm.lifetimeLimitCount < this.configureRightsForm.childLifetimeLimitCount) {
          this.$message.error("全生命周期用户车牌号数量限制必须大于等于配置权益中的限制数量");
          return;
        }
      }

      UpdateParkPlateNoConfig({
        MallID: this.mallId,
        ...this.configureRightsForm
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "更新配置成功",
              type: "success",
              onClose: () => {
                this.UpLimitCount = false;
                this.configureRightsForm = {
                  limitCount: 0,
                  dailyLimitCount: 0,
                  lifetimeLimitCount: 0,
                  childLifetimeLimitCount: 0,
                  advancedCondition: false,
                  conditionType: 0,
                  memberCardLevel: false,
                  selectedCardLevels: [],
                  userTagCondition: false,
                  selectedTagNames: [],
                  tagLogic: 0,
                  tagCount: 0
                };
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    changeStatus(rid) {
      var self = this;
      self
        .$confirm("此操作将会解绑该用户当前车牌, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {

          this.photoUploadDialogVisible = true;
          // 保存当前操作的记录ID，以便后续提交时使用
          this.currentRecordId = rid;
          // UnbindingPlateNo({ Id: rid, MallID: this.mallId }).then(response => {
          //   if (response.m == 1) {
          //     if (response.d.bizCode == 1 && response.d.data) {
          //       self.$message({
          //         message: "解绑成功",
          //         type: "success",
          //         onClose: () => {
          //           this.$refs.customTab.getList();
          //         }
          //       });
          //     } else {
          //       self.$message.error(response.d.msg);
          //     }
          //   } else {
          //     self.$message.error(response.e);
          //   }
          // });
        })
        .catch(() => { });
    },
    getConfig() {
      GetParkPlateNoConfig({ MallID: this.mallId }).then(response => {
        this.UpLimitCount = true;
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data) {
            this.configureRightsForm = response.d.data;
          }
        }
      });
    },
    BindPlateNoClick() {

      this.$refs["bindPlateNoModel"].validate(valid => {
        if (valid) {
          this.bindPlateNoModel.mallId = this.mallId;
          AdminBindPlateNo(this.bindPlateNoModel).then(response => {
            this.BindPlateNoDialogVisible = false;
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                this.$message({
                  message: "绑车牌成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
                  }
                });
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }
          });
        }
      });
    },
    resetFun() {
      this.searchData = {
        cardNo: "",
        cardLevel: null,
        mobile: "",
        plateNo: "",
        type: null,
        bindingStatus: null,
        bindTimeStart: "",
        bindTimeEnd: "",
        unbindTimeStart: "",
        unbindTimeEnd: ""
      };
      this.$refs.bindTimeRange.reset();
      this.$refs.unbindTimeRange.reset();
    },

    configureRights() {
      this.configureRightsDialogVisible = true;
      // 这里可以添加获取当前配置的逻辑，并更新 configureRightsForm
    },
    saveConfigureRights() {
      // 这里添加保存配置的逻辑

      if (this.configureRightsForm.advancedCondition) {
        if (!this.configureRightsForm.conditionType || (this.configureRightsForm.conditionType !== 1 && this.configureRightsForm.conditionType !== 2)) {
          this.$message.error("请选择高级条件限制类型");
          return;
        }

        if (this.configureRightsForm.memberCardLevel && this.configureRightsForm.selectedCardLevels.length === 0) {
          this.$message.error("请选择会员卡等级");
          return;
        }

        if (this.configureRightsForm.userTagCondition) {
          if (this.configureRightsForm.selectedTagNames.length === 0) {
            this.$message.error("请选择用户标签");
            return;
          }
          if (!this.configureRightsForm.tagLogic || (this.configureRightsForm.tagLogic !== 1 && this.configureRightsForm.tagLogic !== 2 && this.configureRightsForm.tagLogic !== 3)) {
            this.$message.error("请选择标签判断逻辑");
            return;
          }
          if (this.configureRightsForm.tagLogic === 3 && (!this.configureRightsForm.tagCount || this.configureRightsForm.tagCount < 1)) {
            this.$message.error("请输入正确的标签数量");
            return;
          }
        }

        if (this.configureRightsForm.lifetimeLimitCount > 0 && this.configureRightsForm.lifetimeLimitCount < this.configureRightsForm.childLifetimeLimitCount) {
          this.$message.error("全生命周期用户车牌号数量限制必须大于等于配置权益中的限制数量");
          return;
        }
      }

      // 您可以在这里添加API调用来保存配置
      this.configureRightsDialogVisible = false;
    },
    configureUserTags() {
      // 这里添加配置用户标签的逻辑
      console.log('配置用户标签');
      // 您可以在这里添加打开新对话框或跳转到标签配置页面的逻辑
    },

    // 添加新的方法
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    transform(val) {
      this.photoUploadForm.transform += val;
      if (Math.abs(this.photoUploadForm.transform) == 360) {
        this.photoUploadForm.transform = 0;
      }
    },

    async handleUploadSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, {});
        this.photoUploadForm.photo = res.path;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },

    submitPhotoUpload() {
      // 在这里处理拍照上传和备注的提交逻辑
      // 可以调用解绑API，并传入拍照和备注信息
      UnbindingPlateNo({
        Id: this.currentRecordId,
        MallID: this.mallId,
        Photo: this.photoUploadForm.photo,
        Remark: this.photoUploadForm.remark
      }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data) {
            this.$message({
              message: "解绑成功",
              type: "success",
              onClose: () => {
                this.$refs.customTab.getList();
                this.photoUploadDialogVisible = false;
              }
            });
          } else {
            this.$message.error(response.d.msg);
          }
        } else {
          this.$message.error(response.e);
        }
      });
    },
    gotoUserBingdingList(){
      this.$router.push(`UserBindingList?mallid=${this.mallId}`);
    },

  }
};
</script>
<style lang="scss" scoped>
.help-block {
  font-size: 14px;
  color: #999;
  margin-top: 10px;
}


.bg-purple {
  // border: #eeeeee 1px solid;
  text-align: center;
}

.bg-purple-light {
  padding: 30px;
}

.grid-content {
  border-radius: 4px;
  min-height: 500px;
}

.takpic {
  width: 100%;
  float: left;
  margin-top: 10px;

  .uppicbtn {
    margin-left: 40px;
    float: left;
  }

  i {
    margin-top: 10px;
  }

  i:hover {
    color: #44a0df;
    cursor: pointer;
  }
}
</style>
































