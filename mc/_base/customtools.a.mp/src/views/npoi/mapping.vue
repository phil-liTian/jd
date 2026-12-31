<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-loading="areaLoading" element-loading-text="保存中...">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>映射关系建立</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="primary"
                    size="small"
                    icon="el-icon-download"
                    style="width: 135px; height: 35px"
                    @click="downloadTemplate()"
                    >下载映射表模板</el-button
                  >
                  <el-upload
                    :action="uploadMappingFile"
                    :on-success="handleSuccess"
                    :before-upload="uploading"
                    :show-file-list="false"
                    style="padding: 0 10px"
                  >
                    <el-button
                      class="bar-btn"
                      type="primary"
                      icon="el-icon-upload2"
                      size="small"
                      style="width: 115px; height: 35px"
                      >上传映射表</el-button
                    >
                  </el-upload>
                </el-row>
              </div>
            </el-row>

            <el-row>
              <el-tabs v-model="activeName" @tab-click="handleClick">
                <el-tab-pane label="Mall" name="mall">
                  <el-row>
                    <el-table :data="mallTableData" stripe style="width: 65%" height="600">
                      <el-table-column prop="GroupID" label="集团ID" width="80"> </el-table-column>
                      <el-table-column prop="MallID" label="MallID" width="80"> </el-table-column>
                      <el-table-column prop="MallName" label="项目名称"> </el-table-column>
                      <el-table-column prop="CRMGroupID" label="私有化CRM集团ID" width="150">
                      </el-table-column>
                      <el-table-column prop="CRMMallID" label="私有化CRMMallID" width="150">
                      </el-table-column>
                      <el-table-column prop="CRMMallName" label="私有化CRM项目名称">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyMallID" label="第三方MallID" width="120">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyMallName" label="第三方项目名称">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="商户" name="shop" v-if="form.IsPoint">
                  <el-row>
                    <el-col :span="12">
                      <el-table :data="shopTableData" stripe style="width: 100%" height="600">
                        <el-table-column prop="ShopID" label="ShopID"> </el-table-column>
                        <el-table-column prop="ShopName" label="商户名称"> </el-table-column>
                        <el-table-column prop="ShopCode" label="商户自定义编号"> </el-table-column>
                        <el-table-column prop="ThirdPartyID" label="第三方ShopID">
                        </el-table-column>
                        <el-table-column prop="ThirdPartyName" label="第三方商户名称">
                        </el-table-column>
                        <el-table-column prop="ThirdPartyMallID" label="第三方MallID">
                        </el-table-column>
                      </el-table>
                    </el-col>

                    <el-col :span="4">
                      <el-button
                        type="primary"
                        size="small"
                        icon="el-icon-download"
                        style="margin: 0 50px"
                        @click="downloadShopTemplate()"
                        >导出未完成映射商户</el-button
                      >
                    </el-col>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="会员等级" name="level">
                  <el-row>
                    <el-table :data="levelTableData" stripe style="width: 50%" height="600">
                      <el-table-column prop="CardID" label="猫酷会员卡ID"> </el-table-column>
                      <el-table-column prop="CardTitle" label="猫酷会员卡名称"> </el-table-column>
                      <el-table-column prop="CardCode" label="猫酷会员卡代码"> </el-table-column>
                      <el-table-column prop="ThirdPartyID" label="第三方会员卡ID">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyName" label="第三方会员卡名称">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyMallID" label="第三方MallID">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="性别" name="gender">
                  <el-row>
                    <el-table :data="genderTableData" stripe style="width: 40%" height="600">
                      <el-table-column prop="EnumID" label="性别ID"> </el-table-column>
                      <el-table-column prop="EnumName" label="性别名称"> </el-table-column>
                      <el-table-column prop="ThirdPartyID" label="第三方性别ID"> </el-table-column>
                      <el-table-column prop="ThirdPartyName" label="第三方性别名称">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="积分动作" name="action" v-if="form.IsPoint">
                  <el-row>
                    <el-table :data="actionTableData" stripe style="width: 40%" height="600">
                      <el-table-column prop="EnumID" label="积分动作ID"> </el-table-column>
                      <el-table-column prop="EnumName" label="积分动作名称"> </el-table-column>
                      <el-table-column prop="ThirdPartyID" label="第三方积分动作ID">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyName" label="第三方积分动作名称">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="积分来源" name="source" v-if="form.IsPoint">
                  <el-row>
                    <el-table :data="sourceTableData" stripe style="width: 50%" height="600">
                      <el-table-column prop="EnumID" label="消费积分来源ID"> </el-table-column>
                      <el-table-column prop="EnumName" label="消费积分来源名称"> </el-table-column>
                      <el-table-column prop="ThirdPartyID" label="第三方消费积分来源ID">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyName" label="第三方消费积分来源名称">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
                <el-tab-pane label="开卡来源" name="open">
                  <el-row>
                    <el-table :data="openTableData" stripe style="width: 40%" height="600">
                      <el-table-column prop="EnumID" label="开卡来源ID"> </el-table-column>
                      <el-table-column prop="EnumName" label="开卡来源名称"> </el-table-column>
                      <el-table-column prop="ThirdPartyID" label="第三方开卡来源ID">
                      </el-table-column>
                      <el-table-column prop="ThirdPartyName" label="第三方开卡来源名称">
                      </el-table-column>
                    </el-table>
                  </el-row>
                </el-tab-pane>
              </el-tabs>
            </el-row>
            <el-row>
              <el-form-item>
                <el-tooltip content="保存操作会将上传的映射关系表信息更新到项目中" placement="top">
                  <el-button style="margin: 20px" type="primary" @click="SaveMappingField"
                    >保存</el-button
                  >
                </el-tooltip>

                <el-button style="margin: 20px" @click="Cancel">返回</el-button>
              </el-form-item>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>


<script>
import {
  GetProjectMappingTempModelList,
  GetProjectMappingModelList,
  SaveMappingField,
  GetProjectConfig
} from "@/api/npoi";
import config from "@/utils/config";
export default {
  components: {},
  data() {
    return {
      DownloadTemplateUrl: config.customToolsApi + "/Migrate/ExportMappingTemplate?ID=",
      DownloadShopTemplateUrl:
        config.customToolsApi + "/Migrate/ExportImportShopTemplate?ID=",
      form: {
        PID: 0,
        IsMember: false,
        MemberUploadStatus: 0,
        IsPoint: false,
        PointUploadStatus: 0,
        IsUpgrade: false,
        UpgradeUploadStatus: 0,
        MappingMallUploadStatus: 0,
        MappingShopUploadStatus: 0,
        MappingCardLeaveUploadStatus: 0,
        MappingGenderUploadStatus: 0,
        MappingIntergralActionUploadStatus: 0,
        MappingPointDataSourceUploadStatus: 0,
        MappingDataSourceUploadStatus: 0,
        MappingDeviceTypeUploadStatus: 0
      },
      activeName: "mall",
      uploadMappingFile:
        config.customToolsApi +
        "/Migrate/UploadMappingFile?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      areaLoading: false,
      tableData: [],
      mallTableData: [],
      shopTableData: [],
      levelTableData: [],
      genderTableData: [],
      actionTableData: [],
      sourceTableData: [],
      openTableData: []
    };
  },
  created() {},
  mounted() {
    this.form.PID = this.$route.query.id || "0";
    this.activeName = this.$route.query.type || "mall";
    if (this.form.PID > 0) {
      this.GetProjectConfig();
      this.GetProjectMappingModelList();
    }
  },
  methods: {
    uploading(e) {
      this.areaLoading = true;
    },
    handleSuccess(e) {
      this.areaLoading = false;
      if (e.m == 0) {
        this.$message({
          type: "error",
          message: e.e
        });
      } else {
        this.$message({
          type: "success",
          message: "上传成功!"
        });
        this.GetProjectMappingTempModelList();
      }
    },
    handleClick(tab, event) {
      console.log(tab, event);
    },
    GetProjectConfig() {
      GetProjectConfig({ ID: this.form.PID }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.form = response.d;
        }
      });
    },
    GetProjectMappingTempModelList() {
      GetProjectMappingTempModelList({ ID: this.form.PID }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.mallTableData = response.d.MallList;
          this.shopTableData = response.d.ShopList;
          this.levelTableData = response.d.LevelList;
          this.genderTableData = response.d.GenderList;
          this.actionTableData = response.d.ActionList;
          this.sourceTableData = response.d.SourceList;
          this.openTableData = response.d.OpenList;
        }
      });
    },
    GetProjectMappingModelList() {
      GetProjectMappingModelList({ ID: this.form.PID }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.mallTableData = response.d.MallList;
          this.shopTableData = response.d.ShopList;
          this.levelTableData = response.d.LevelList;
          this.genderTableData = response.d.GenderList;
          this.actionTableData = response.d.ActionList;
          this.sourceTableData = response.d.SourceList;
          this.openTableData = response.d.OpenList;
        }
      });
    },
    SaveMappingField() {
      SaveMappingField({ ID: this.form.PID }).then(response => {
        if (response.m == 1 && response.d) {
          this.$message({
            type: "success",
            message: "保存成功!"
          });

          // this.GetProjectMappingModelList();

          this.$router.push("/npoi/operationSteps?id=" + pid);
        }
      });
    },
    downloadShopTemplate() {
      if (this.form.IsPoint) {
        this.DownloadShopTemplateUrl = this.DownloadShopTemplateUrl + this.form.PID;
        if (this.form.PointUploadStatus >= 2) {
          //上传完成 可以下载
          window.open(this.DownloadShopTemplateUrl);
          return true;
        } else {
          this.$message.error("请先完成积分源数据上传");
          return false;
        }
      }
    },
    downloadTemplate() {
      // this.DownloadTemplateUrl = "http://localhost:12932/Migrate/TestDownloadExcel?ID=2&MallID=0",
      // window.open(this.DownloadTemplateUrl);

      if (this.form.IsMember || this.form.IsPoint) {
        this.DownloadTemplateUrl = this.DownloadTemplateUrl + this.form.PID;
        if (this.form.IsMember && this.form.IsPoint) {
          if (this.form.MemberUploadStatus >= 2 && this.form.PointUploadStatus >= 2) {
            //上传完成 可以下载
            window.open(this.DownloadTemplateUrl);
          } else {
            this.$message.error("请先完成源数据上传");
          }
        } else {
          if (this.form.IsMember) {
            if (this.form.MemberUploadStatus >= 2) {
              //上传完成 可以下载
              window.open(this.DownloadTemplateUrl);
              return true;
            } else {
              this.$message.error("请先完成会员源数据上传");
              return false;
            }
          }
          if (this.form.IsPoint) {
            if (this.form.PointUploadStatus >= 2) {
              //上传完成 可以下载
              window.open(this.DownloadTemplateUrl);
              return true;
            } else {
              this.$message.error("请先完成积分源数据上传");
              return false;
            }
          }
        }
      }
    },
    uploadMappingExcel() {},
    Cancel() {
      this.$router.go(-1);
    }
  },
  watch: {}
};
</script>




<style scoped>
.mg-tit-bar-h2 {
  display: flex;
  justify-content: space-between;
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
.bar-btn-row {
  display: flex;
}
</style>