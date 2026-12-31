<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getUserPlateNoList" :ResetFun="resetFun">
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
                <el-form-item label="启用时间：">
                  <custom-date-time ref="bindTimeRange" v-model="searchData" beginKey="bindTimeStart"
                    endKey="bindTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态：" prop="bindingStatus">
                  <el-select v-model="searchData.bindingStatus" clearable placeholder="请选择状态" style="width: 100%">
                    <el-option v-for="item in bindingStatusStr" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="160" label="记录编号"></el-table-column>
          <el-table-column prop="plateNo" width="110" label="车牌号"></el-table-column>
          <el-table-column prop="mobile" width="110" label="手机号"></el-table-column>
          <el-table-column prop="userId" width="110" label="用户UID"></el-table-column>
          <el-table-column prop="userName" width="120" label="姓名"></el-table-column>
          <el-table-column prop="cardNo" width="160" label="会员卡号"></el-table-column>
          <el-table-column prop="cardTitle" label="卡等级"></el-table-column>
          <el-table-column prop="bindingTime" width="150" label="启用时间	"></el-table-column>
          <el-table-column prop="bindingStatus" width="90" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.bindingStatus)">{{
                orderStatusStrInit(row.bindingStatus)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="bindingTypeStr" width="120" label="绑定方式"></el-table-column>
          <el-table-column prop="unbindingTime" width="150" label="禁用时间	"></el-table-column>
          <el-table-column prop="updateTime" width="120" label="禁用人">
            <template slot-scope="{ row }">
              <span v-if="row.updatorId > 0">{{ row.updatorId }}<br />{{ row.updator }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="remark" width="150" label="禁用备注"></el-table-column>
          <el-table-column prop="certificateImage" width="110" label="禁用附件">
            <template slot-scope="{ row }">
              <el-image v-if="row.certificateImage != null" style="width: 100px; height: 100px"
                :src="formatImgUrl(row.certificateImage, 0, 0)" fit="fill"
                :preview-src-list="[formatImgUrl(row.certificateImage, 0, 0)]"></el-image>
            </template>
          </el-table-column>

          <el-table-column prop="operation" width="100" label="操作">
            <template slot-scope="{ row }">
              <el-button v-if="checkPermission('SJ_PlateNoUnbind') && row.bindingStatus == 1" type="text" size="small"
                @click="disableUserBinding(row.id)">禁用
              </el-button>
              <span v-else>无</span>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 禁用对话框 -->
    <el-dialog title="禁用用户车牌" :visible.sync="photoUploadDialogVisible" width="60%">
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
        <el-button type="primary" @click="confirmDisable">确 定</el-button>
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
import { GetUserPlateNoList, AdminDisablePlateNo } from "@/api/shangjia-api";
import { GetMemberCardConfig } from "@/api/xhj-api";
import { formatImgUrl, uploadSuccess } from "@/utils";

export default {
  components: {
    customTable,
    customDateTime,
    CameraUpload,
    customUpload
  },
  data() {
    return {
      searchData: {
        cardNo: "",
        cardLevel: null,
        mobile: "",
        plateNo: "",
        type: null,
        bindingStatus: null,
        bindTimeStart: "",
        bindTimeEnd: ""
      },
      memberCardList: [],
      bindingStatusStr: [
        { value: 1, label: "启用" },
        { value: 2, label: "已禁用" }
      ],
      photoUploadDialogVisible: false,
      photoUploadForm: {
        photo: "",
        transform: 0,
        remark: ""
      },
      currentRecordId: null
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMemberCardConfig();
  },
  methods: {
    getUserPlateNoList: GetUserPlateNoList,
    getMemberCardConfig() {
      GetMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            this.memberCardList = response.d.data;
          }
        })
        .catch(() => { });
    },
    plateNoTypeCssInit(status) {
      if (status == 2) return "warning";
      else if (status == 1) return "primary";
      else return "info";
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "danger";
      else return "info";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "启用";
      else if (status == 2) return "已禁用";
      else return "未知";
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
        bindTimeEnd: ""
      };
      this.$refs.bindTimeRange.reset();
    },
    disableUserBinding(id) {
      var self = this;
      self
        .$confirm("此操作将会禁用该用户当前车牌, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          this.photoUploadDialogVisible = true;
          this.photoUploadForm = {
            photo: "",
            transform: 0,
            remark: ""
          };
          // 保存当前操作的记录ID，以便后续提交时使用
          this.currentRecordId = id;
        })
        .catch(() => { });
    },
    confirmDisable() {
      // 在这里处理拍照上传和备注的提交逻辑
      // 可以调用禁用API，并传入拍照和备注信息
      AdminDisablePlateNo({
        Id: this.currentRecordId,
        MallID: this.mallId,
        photo: this.photoUploadForm.photo,
        remark: this.photoUploadForm.remark
      }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data) {
            this.$message({
              message: "禁用成功",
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
    }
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
