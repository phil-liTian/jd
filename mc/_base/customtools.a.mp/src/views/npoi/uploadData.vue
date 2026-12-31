<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-loading="areaLoading" element-loading-text="文件上传中">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <div class="member" v-if="form.IsMember">
              <div class="mg-tit-bar-h2">
                <h2>会员信息数据</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-edit-outline"
                    @click="gotoMapping(form.PID, 'member')"
                    >表字段映射</el-button
                  >
                </el-row>
              </div>
              <div class="mg-operation-box">
                <el-row>
                  <el-col :span="4">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="memberNumberTost"
                      placement="bottom"
                    >
                      <el-upload
                        :action="uploadMemberUrl"
                        :on-success="handleMemberSuccess"
                        :before-upload="uploading"
                        :show-file-list="false"
                      >
                        <el-button size="medium" icon="el-icon-upload2" type="primary"
                          >上传会员数据</el-button
                        >
                      </el-upload>
                    </el-tooltip>
                  </el-col>
                  <el-col :span="4">
                    <el-button
                      size="medium"
                      type="danger"
                      icon="el-icon-delete"
                      @click="deleteSourceData('member')"
                      >删除已上传数据</el-button
                    >
                  </el-col>
                </el-row>
                <el-row>
                  <span class="msg-tips">注意：多数据表文件依次上传即可</span>
                </el-row>
              </div>
            </div>

            <div class="point" v-if="form.IsPoint">
              <div class="mg-tit-bar-h2">
                <h2>积分明细记录</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-edit-outline"
                    @click="gotoMapping(form.PID, 'point')"
                    >表字段映射</el-button
                  >
                </el-row>
              </div>

              <div class="mg-operation-box">
                <el-row>
                  <el-col :span="4">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="pointNumberTost"
                      placement="bottom"
                    >
                      <el-upload
                        :action="uploadPointUrl"
                        :on-success="handlePointSuccess"
                        :before-upload="uploading"
                        :show-file-list="false"
                      >
                        <el-button size="small" icon="el-icon-upload2" type="primary"
                          >上传积分记录数据</el-button
                        >
                      </el-upload>
                    </el-tooltip>
                  </el-col>
                  <el-col :span="4">
                    <el-button
                      size="medium"
                      type="danger"
                      icon="el-icon-delete"
                      @click="deleteSourceData('point')"
                      >删除已上传数据</el-button
                    >
                  </el-col>
                </el-row>
                <el-row>
                  <span class="msg-tips">注意：多数据表文件依次上传即可</span>
                </el-row>
              </div>
            </div>

            <div class="upgrade" v-if="form.IsUpgrade">
              <div class="mg-tit-bar-h2">
                <h2>升降级记录</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-edit-outline"
                    @click="gotoMapping(form.PID, 'upgrade')"
                    >表字段映射</el-button
                  >
                </el-row>
              </div>
              <div class="mg-operation-box">
                <el-row>
                  <el-col :span="4">
                    <el-tooltip
                      class="item"
                      effect="dark"
                      :content="upgradeNumberTost"
                      placement="bottom"
                    >
                      <el-upload
                        :action="uploadUpgradeUrl"
                        :on-success="handleUpgradeSuccess"
                        :before-upload="uploading"
                        :show-file-list="false"
                      >
                        <el-button size="small" icon="el-icon-upload2" type="primary"
                          >上传升降级数据</el-button
                        >
                      </el-upload>
                    </el-tooltip>
                  </el-col>
                  <el-col :span="4">
                    <el-button
                      size="medium"
                      type="danger"
                      icon="el-icon-delete"
                      @click="deleteSourceData('upgrade')"
                      >删除已上传数据</el-button
                    >
                  </el-col>
                </el-row>
                <el-row>
                  <span class="msg-tips">注意：多数据表文件依次上传即可</span>
                </el-row>
              </div>
            </div>
          </el-form>
        </div>
      </div>
      <!-- <el-dialog :visible.sync="dialogVisible">
        <img width="100%" :src="dialogImageUrl" alt="" />
      </el-dialog> -->
    </div>
  </div>
</template>

<script>
import {
  GetProjectConfig,
  DeleteTableByType,
  GetRawMemberNumber,
  GetRawPointNumber,
  GetRawUpgradeNumber
} from "@/api/npoi";
import config from "@/utils/config";
export default {
  components: {},
  data() {
    return {
      form: {
        PID: 0,
        IsMember: false,
        MemberUploadStatus: 0,
        IsPoint: false,
        PointUploadStatus: 0,
        IsUpgrade: false,
        UpgradeUploadStatus: 0,
        IsDataTable: null,
        MappingMallUploadStatus: 0,
        MappingShopUploadStatus: 0,
        MappingCardLeaveUploadStatus: 0,
        MappingGenderUploadStatus: 0,
        MappingIntergralActionUploadStatus: 0,
        MappingPointDataSourceUploadStatus: 0,
        MappingDataSourceUploadStatus: 0,
        MappingDeviceTypeUploadStatus: 0
      },
      memberNumberTost: "已导入会员数据0条",
      pointNumberTost: "已导入积分数据0条",
      upgradeNumberTost: "已导入升降级数据0条",
      uploadMemberUrl:
        config.customToolsApi +
        "/Migrate/UploadMemberFile?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      uploadPointUrl:
        config.customToolsApi +
        "/Migrate/UploadPointFile?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      uploadUpgradeUrl:
        config.customToolsApi +
        "/Migrate/UploadUpgradeFile?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      areaLoading: false
    };
  },
  created() {},
  mounted() {
    this.form.PID = this.$route.query.id || "0";
    this.getProjectConfig(this.form.PID);
    this.getRawMemberNumber(this.form.PID);
    this.getRawPointNumber(this.form.PID);
    this.getRawUpgradeNumber(this.form.PID);
  },
  methods: {
    getRawMemberNumber(cid) {
      GetRawMemberNumber({ ID: cid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.memberNumberTost = `已导入会员数据${response.d}条`;
        }
      });
    },
    getRawPointNumber(cid) {
      GetRawPointNumber({ ID: cid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.pointNumberTost = `已导入积分数据${response.d}条`;
        }
      });
    },

    getRawUpgradeNumber(cid) {
      GetRawUpgradeNumber({ ID: cid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.upgradeNumberTost = `已导入升降级数据${response.d}条`;
        }
      });
    },
    getProjectConfig(cid) {
      GetProjectConfig({ ID: cid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.form = response.d;
          if (this.form.IsMember || this.form.IsPoint || this.form.IsUpgrade) {
            this.form.IsDataTable = true;
          }
        }
      });
    },
    uploading(e) {
      console.log(e);
      this.areaLoading = true;
    },
    handleMemberSuccess(e) {
      this.areaLoading = false;
      if (e.m == 0) {
        this.$message({
          type: "error",
          message: e.e
        });
      } else {
        this.$message({
          type: "success",
          message: "数据文件上传成功！ 数据导入中。。。"
        });
        // this.getList(1);
      }
    },
    handlePointSuccess(e) {
      this.areaLoading = false;

      if (e.m == 0) {
        this.$message({
          type: "error",
          message: e.e
        });
      } else {
        this.$message({
          type: "success",
          message: "数据文件上传成功！ 数据导入中。。。"
        });
        // this.getList(1);
      }
    },
    handleUpgradeSuccess(e) {
      this.areaLoading = false;

      if (e.m == 0) {
        this.$message({
          type: "error",
          message: e.e
        });
      } else {
        this.$message({
          type: "success",
          message: "数据文件上传成功！ 数据导入中。。。"
        });
        // this.getList(1);
      }
    },
    // 删除已上传数据
    deleteSourceData(type) {
      var postData = {
        PID: this.form.PID
      };
      if (type == "member") {
        postData.IsMember = true;
      }
      if (type == "point") {
        postData.IsPoint = true;
      }
      DeleteTableByType(postData).then(response => {
        if (response.m == 1) {
          this.$message({
            message: "删除成功",
            type: "success"
          });
        } else {
          this.$message({
            message: response.e,
            type: "error"
          });
        }
      });
    },
    //进入映射关系维护页面
    gotoMapping(pid, type) {
      GetProjectConfig({ ID: pid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.form = response.d;
          if (type == "member") {
            if (this.form.MemberUploadStatus >= 2) {
              this.$router.push("/npoi/memberMapping?id=" + pid);
            } else if (this.form.MemberUploadStatus == 1) {
              this.$message({
                message: "数据导入中，请稍后再试...",
                type: "error"
              });
            } else {
              this.$message({
                message: "请先导入数据再建立映射关系",
                type: "error"
              });
            }
          }
          if (type == "point") {
            if (this.form.PointUploadStatus >= 2) {
              this.$router.push("/npoi/pointMapping?id=" + pid);
            } else if (this.form.PointUploadStatus == 1) {
              this.$message({
                message: "数据导入中，请稍后再试...",
                type: "error"
              });
            } else {
              this.$message({
                message: "请先导入数据再建立映射关系",
                type: "error"
              });
            }
          }
        }
      });
    },

    Cancel() {
      this.$router.go(-1);
    }
  },
  watch: {
    //   'form.Business':function(nv){
    //       console.log('初始化')
    //       this.form.ServiceProvider=null
    //   }
  }
};
</script>
<style scoped>
.mg-tit-bar-h2 {
  display: flex;
  /* justify-content: space-between; */
  height: 35px;
  line-height: 35px;
  padding: 0px 20px;
  background-color: #eeeeee;
  margin-bottom: 10px;
}
.mg-tit-bar-h2 h2 {
  margin: 0px;
  font-size: 15px;
  color: #303133;
}
.mg-tit-bar-h2 .bar-btn-row {
  /* background-color: rebeccapurple; */
  margin-left: 20px;
}
.mg-operation-box {
  border: none;
}
.msg-tips {
  color: coral;
  font-size: 14px;
  position: relative;
  top: 10px;
  padding: 10px;
}
</style>