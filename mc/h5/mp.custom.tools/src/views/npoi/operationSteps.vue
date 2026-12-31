<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-loading="areaLoading" element-loading-text="加载中。。。">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>1 数据初始化</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-edit-outline"
                    @click="gotoUpload(form.PID)"
                    >进入</el-button
                  >
                </el-row>
              </div>
              <div class="line-bottom"></div>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8" :hidden="!form.IsMember">
                <div class="el-row-mg-data-btns">
                  <el-button
                    class="mg-data-btn"
                    type="primary"
                    size="medium"
                    @click="gotoUploadData(form.PID, 'member', form.MemberUploadStatus)"
                    >会员信息数据</el-button
                  >
                  <div class="mg-state-spans1">
                    <span>上传数据</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.MemberUploadStatus >= 2 ? 'primary' : ''"
                      :icon="form.MemberUploadStatus >= 2 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                  <div class="mg-state-spans2">
                    <span>表字段关联</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.MemberUploadStatus >= 3 ? 'primary' : ''"
                      :icon="form.MemberUploadStatus >= 3 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                </div>
              </el-col>

              <el-col :span="8" :hidden="!form.IsPoint">
                <div class="el-row-mg-data-btns">
                  <el-button
                    class="mg-data-btn"
                    type="primary"
                    size="medium"
                    @click="gotoUploadData(form.PID, 'point', form.PointUploadStatus)"
                    >积分明细记录</el-button
                  >
                  <div class="mg-state-spans1">
                    <span>上传数据</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.PointUploadStatus >= 2 ? 'primary' : ''"
                      :icon="form.PointUploadStatus >= 2 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                  <div class="mg-state-spans2">
                    <span>表字段关联</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.PointUploadStatus >= 3 ? 'primary' : ''"
                      :icon="form.PointUploadStatus >= 3 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                </div>
              </el-col>

              <el-col :span="8" :hidden="!form.IsUpgrade">
                <div class="el-row-mg-data-btns">
                  <el-button
                    class="mg-data-btn"
                    type="primary"
                    size="medium"
                    @click="gotoUploadData(form.PID, 'upgrade', form.UpgradeUploadStatus)"
                    >升降级记录表</el-button
                  >
                  <div class="mg-state-spans1">
                    <span>上传数据</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.UpgradeUploadStatus >= 2 ? 'primary' : ''"
                      :icon="form.UpgradeUploadStatus >= 2 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                  <div class="mg-state-spans2">
                    <span>表字段关联</span>
                    <el-button
                      class="mg-state-btn"
                      :type="form.UpgradeUploadStatus >= 3 ? 'primary' : ''"
                      :icon="form.UpgradeUploadStatus >= 3 ? 'el-icon-check' : ''"
                    ></el-button>
                  </div>
                </div>
              </el-col>
            </el-row>

            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>2 映射关系建立</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-edit-outline"
                    @click="gotoMapping(form.PID, 'mall')"
                    >进入</el-button
                  >
                </el-row>
              </div>
              <div class="line-bottom"></div>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="3" v-for="(item, index) in mappingInfo.mappingList" :key="index">
                <el-result
                  :title="
                    form[item.Key] == 0 ? '未完成' : form[item.Key] == 2 ? '进行中' : '已完成'
                  "
                  v-if="form[item.Source] == true || form[item.Source] > 0"
                >
                  <template slot="icon">
                    <el-button
                      style="font-size: 25px"
                      :type="
                        form[item.Key] == 0 ? 'info' : form[item.Key] == 2 ? 'warning' : 'primary'
                      "
                      :icon="
                        form[item.Key] == 0
                          ? 'el-icon-warning-outline'
                          : form[item.Key] == 2
                          ? 'el-icon-loading'
                          : 'el-icon-check'
                      "
                      circle
                    ></el-button>
                  </template>
                  <template slot="title">
                    <span style="font-size: 18px">{{
                      form[item.Key] == 0 ? "未完成" : form[item.Key] == 2 ? "进行中" : "已完成"
                    }}</span>
                  </template>
                  <template slot="extra">
                    <el-button
                      type="primary"
                      size="medium"
                      @click="gotoMapping(form.PID, item.Tab)"
                      >{{ item.Value }}</el-button
                    >
                  </template>
                </el-result>
              </el-col>
            </el-row>

            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>3 数据清洗</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-connection"
                    @click="checkData(form.PID)"
                    >开始清洗</el-button
                  >
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-download"
                    @click="exportData(form.PID)"
                    >导出清洗成功数据</el-button
                  >
                </el-row>
              </div>
              <div class="line-bottom"></div>
            </el-row>

            <el-row>
              <div class="mg-number-txt">
                <el-row :hidden="form.MemberUploadStatus < 4"
                  >会员数据：校验成功 {{ number.MemberNumber }} 条</el-row
                >
                <el-row :hidden="form.MemberUploadStatus < 4"
                  >会员数据：校验失败 {{ number.MemberErrorNumber }} 条</el-row
                >
                <el-row :hidden="form.PointUploadStatus < 4"
                  >积分数据：校验成功 {{ number.PointNumber }} 条</el-row
                >
                <el-row :hidden="form.PointUploadStatus < 4"
                  >积分数据：校验失败 {{ number.PointErrorNumber }} 条</el-row
                >
                <el-row :hidden="form.UpgradeUploadStatus < 4"
                  >升降级数据：校验成功 {{ number.UpgradeNumber }} 条</el-row
                >
                <el-row :hidden="form.UpgradeUploadStatus < 4"
                  >升降级数据：校验失败 {{ number.UpgradeErrorNumber }} 条</el-row
                >
              </div>
            </el-row>

            <el-row :gutter="24">
              <div class="" style="margin: 10px 50px; padding-bottom: 50px">
                <el-col :span="4">
                  <el-button
                    v-if="form.IsMember"
                    icon="el-icon-download"
                    type="primary"
                    size="small"
                    @click="exportMemberErrorData(form.PID)"
                    >导出会员问题数据</el-button
                  >
                </el-col>

                <el-col :span="4">
                  <el-tooltip
                    :content="'修复数据上传' + number.AgainMemberNumber + '条'"
                    placement="top"
                    v-if="form.IsMember && form.MemberUploadStatus >= 5"
                  >
                    <el-upload
                      :action="uploadMemberFile"
                      :on-success="handleSuccess"
                      :before-upload="uploading"
                      :show-file-list="false"
                      style="padding: 0 10px"
                    >
                      <el-button type="success" icon="el-icon-upload2" size="small"
                        >上传会员修复数据</el-button
                      >
                    </el-upload>
                  </el-tooltip>
                </el-col>

                <el-col :span="4">
                  <el-tooltip
                    content="请完成会员修复数据上传后再进行清洗操作"
                    placement="top"
                    v-if="form.IsMember && form.MemberUploadStatus >= 6"
                  >
                    <el-button
                      icon="el-icon-connection"
                      type="warning"
                      size="small"
                      @click="againCheckData(form.PID, 1)"
                      >清洗修复后会员数据</el-button
                    >
                  </el-tooltip>
                </el-col>

                <el-col :span="4">
                  <el-button
                    v-if="form.IsPoint"
                    icon="el-icon-download"
                    type="primary"
                    size="small"
                    @click="exportPointErrorData(form.PID)"
                    >导出积分问题数据</el-button
                  >
                </el-col>

                <el-col :span="4">
                  <el-tooltip
                    :content="'修复数据上传' + number.AgainPointNumber + '条'"
                    placement="top"
                    v-if="form.IsPoint && form.PointUploadStatus >= 5"
                  >
                    <el-upload
                      :action="uploadPointFile"
                      :on-success="handleSuccess"
                      :before-upload="uploading"
                      :show-file-list="false"
                      style="padding: 0 10px"
                    >
                      <el-button type="success" icon="el-icon-upload2" size="small"
                        >上传积分修复数据</el-button
                      >
                    </el-upload>
                  </el-tooltip>
                </el-col>

                <el-col :span="4">
                  <el-tooltip
                    content="请完成积分修复数据上传后再进行清洗操作"
                    placement="top"
                    v-if="form.IsPoint && form.PointUploadStatus >= 6"
                  >
                    <el-button
                      icon="el-icon-connection"
                      type="warning"
                      size="small"
                      @click="againCheckData(form.PID, 2)"
                      >清洗修复后积分数据</el-button
                    >
                  </el-tooltip>
                </el-col>
              </div>
            </el-row>

            <el-row v-if="form.IsMember && form.IsPoint">
              <div class="mg-tit-bar-h2">
                <h2>4 目标数据合法校验</h2>
                <el-row class="bar-btn-row">
                  <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-connection"
                    @click="checkNewData(form.PID)"
                    >开始校验</el-button
                  >
                </el-row>
              </div>
              <div class="line-bottom"></div>
            </el-row>

            <el-row v-if="form.IsMember && form.IsPoint">
              <div class="mg-number-txt">
                <el-row v-if="form.PointUploadStatus < 10 && taskInfo.PointImportStatus < 2"
                  >积分变更记录找不到会员信息 {{ number.PointNewErrorNumber }} 条</el-row
                >
              </div>
            </el-row>

            <el-row :gutter="24">
              <div class="" style="margin: 10px 50px; padding-bottom: 50px">
                <el-col :span="4">
                  <el-button
                    v-if="form.IsPoint && form.PointUploadStatus >= 0"
                    icon="el-icon-download"
                    type="primary"
                    size="small"
                    @click="exportPointNewErrorData(form.PID)"
                    >导出积分记录问题数据</el-button
                  >
                </el-col>

                <el-col :span="4">
                  <el-upload
                    v-if="form.IsPoint && form.PointUploadStatus >= 0"
                    :action="uploadNewPointFile"
                    :on-success="handleSuccess"
                    :before-upload="uploading"
                    :show-file-list="false"
                    style="padding: 0 10px"
                  >
                    <el-button type="success" icon="el-icon-upload2" size="small"
                      >上传修复数据</el-button
                    >
                  </el-upload>
                </el-col>
              </div>
            </el-row>

            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>&ensp;&ensp;创建导入任务</h2>
                <el-row class="bar-btn-row">
                  <!-- <el-button
                    class="bar-btn"
                    type="text"
                    icon="el-icon-plus"
                    @click="createImportTask(form.PID)"
                    >创建任务</el-button
                  > -->
                </el-row>
              </div>
              <div class="line-bottom"></div>
            </el-row>

            <el-row v-if="form.IsMember">
              <div class="block" style="margin: 50px 20px">
                <el-col :span="8">
                  <el-form-item label="会员执行时间" prop="MemberImportTime">
                    <div class="block" style="display: flex">
                      <el-date-picker
                        v-model="taskInfo.MemberImportTime"
                        type="datetime"
                        default-time="01:00:00"
                        format="yyyy-MM-dd HH:mm:ss"
                        value-format="yyyy-MM-dd HH:mm:ss"
                        :picker-options="pickerOptions"
                        placeholder="选择日期时间"
                        style="width: 220px"
                      >
                      </el-date-picker>
                    </div>
                    <span class="demonstration">请选择 00:30-7:30 之间</span>
                  </el-form-item>
                </el-col>
                <el-col :span="4"  v-if="taskInfo.MemberImportStatus >= 2">
                  <span style="font-size: 18px"
                    >会员导入任务异常数据 {{ number.MemberNewErrorNumber }} 条</span
                  >
                  <el-button
                    style="margin-top: 10px"
                    icon="el-icon-download"
                    type="primary"
                    size="small"
                    @click="exportImportMemberNewErrorData(form.PID)"
                    >导出会员问题数据</el-button
                  >
                </el-col>
              </div>
            </el-row>

            <el-row>
              <div class="" style="margin: 10px 50px">
                <el-button
                  type="primary"
                  size="small"
                  icon="el-icon-plus"
                  @click="createImportTask(form.PID, 1)"
                  >创建会员导入任务</el-button
                >
              </div>
            </el-row>

            <el-row v-if="form.IsPoint">
              <div class="block" style="margin: 50px 20px">
              <el-col :span="8">
                <el-form-item label="积分执行时间" prop="PointImportTime">
                  <div class="block" style="display: flex">
                    <el-date-picker
                      v-model="taskInfo.PointImportTime"
                      type="datetime"
                      default-time="01:00:00"
                      :picker-options="pickerOptions"
                      format="yyyy-MM-dd HH:mm:ss"
                      value-format="yyyy-MM-dd HH:mm:ss"
                      placeholder="选择日期时间"
                      style="width: 220px"
                    >
                    </el-date-picker>
                  </div>
                  <span class="demonstration">请选择 00:30-7:30 之间</span>
                </el-form-item>
              </el-col>


                <el-col :span="4" v-if="form.IsPoint && taskInfo.PointImportStatus >= 2">
                  <span style="font-size: 18px"
                    >积分导入任务异常数据 {{ number.PointNewErrorNumber }} 条</span
                  >
                  <el-button
                    style="margin-top: 10px"
                    icon="el-icon-download"
                    type="primary"
                    size="small"
                    @click="exportImportPointNewErrorData(form.PID)"
                    >导出积分问题数据</el-button
                  >
                </el-col>
              </div>

            </el-row>
            <el-row v-if="form.IsPoint">
              <div class="" style="margin: 10px 50px; padding-bottom: 50px">
                <el-button
                  type="primary"
                  size="small"
                  icon="el-icon-plus"
                  @click="createImportTask(form.PID, 2)"
                  >创建积分导入任务</el-button
                >
              </div>
            </el-row>

            <!-- <el-row v-if="form.IsPoint && taskInfo.PointImportStatus >= 2">
              <div class="mg-number-txt">
                <el-row>积分导入任务异常数据 {{ number.PointNewErrorNumber }} 条</el-row>
                <el-button
                  style="margin-top: 10px"
                  icon="el-icon-download"
                  type="primary"
                  size="small"
                  @click="exportImportPointNewErrorData(form.PID)"
                  >导出积分问题数据</el-button
                >
              </div>
            </el-row> -->

            <!-- 底部按钮 -->
            <!-- <el-row>
              <div class="bottom-btn">
                <el-button
                  size="medium"
                  type="primary"
                  icon="el-icon-download"
                  @click="exportData(form.PID)"
                  >导出目标数据</el-button
                >
                <el-button
                  size="medium"
                  type="primary"
                  icon="el-icon-delete"
                  @click="deleteData(form.PID)"
                  >清除数据</el-button
                >
                <el-tooltip content="慎重：该操作将清除所有数据以及映射关系" placement="top">
                  <el-button
                    size="medium"
                    type="danger"
                    icon="el-icon-refresh"
                    @click="emptyData(form.PID)"
                    >从头开始</el-button
                  >
                </el-tooltip>
              </div>
            </el-row> -->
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
  GetMigrateNumber,
  MallDataConversion,
  MemberDataConversionAgain,
  PointDataConversionAgain,
  ExportData,
  ExportErrorData,
  PointDataValidityVerification,
  ImportTask,
  GetImportTask
} from "@/api/npoi";
export default {
  components: {},
  data() {
    return {
      DownloadMemberTemplateUrl:
        process.env.VUE_APP_CustomTools + "/Migrate/DownloadErrorMemberRawData?ID=",
      DownloadPointTemplateUrl:
        process.env.VUE_APP_CustomTools + "/Migrate/DownloadErrorPointRawData?ID=",
      DownloadPointNewErrorTemplateUrl:
        process.env.VUE_APP_CustomTools + "/Migrate/DownloadPointNewErrorData?ID=",

      DownloadImportMemberNewErrorTemplateUrl:
        process.env.VUE_APP_CustomTools + "/Migrate/DownloadImportMemberNewErrorData?ID=",
      DownloadImportPointNewErrorTemplateUrl:
        process.env.VUE_APP_CustomTools + "/Migrate/DownloadImportPointNewErrorData?ID=",

      uploadMemberFile:
        process.env.VUE_APP_CustomTools +
        "/Migrate/UploadMemberSourceFileAgain?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      uploadPointFile:
        process.env.VUE_APP_CustomTools +
        "/Migrate/UploadPointSourceFileAgain?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
      uploadNewPointFile:
        process.env.VUE_APP_CustomTools +
        "/Migrate/UploadPointNewErrorFile?id=" +
        (this.$route.query["id"] || this.$route.query["ID"] || this.$route.query["Id"]),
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
        MappingDeviceTypeUploadStatus: 0,
        MallList: []
      },
      number: {
        MemberNumber: 0,
        MemberErrorNumber: 0,
        AgainMemberNumber: 0,
        PointNumber: 0,
        PointErrorNumber: 0,
        AgainPointNumber: 0,
        PointNewErrorNumber: 0,
        MemberNewErrorNumber: 0,
        UpgradeNumber: 0,
        UpgradeErrorNumber: 0
      },
      areaLoading: false,
      areaLoadText: "请求中。。。",
      mappingInfo: {
        mappingList: [
          {
            Key: "MappingMallUploadStatus",
            Source: "PID",
            Value: "Mall",
            Tab: "mall"
          },
          {
            Key: "MappingShopUploadStatus",
            Source: "IsPoint",
            Value: "商户",
            Tab: "shop"
          },
          {
            Key: "MappingCardLeaveUploadStatus",
            Source: "IsMember",
            Value: "会员等级",
            Tab: "level"
          },
          {
            Key: "MappingGenderUploadStatus",
            Source: "IsMember",
            Value: "性别",
            Tab: "gender"
          },
          {
            Key: "MappingIntergralActionUploadStatus",
            Source: "IsPoint",
            Value: "积分动作",
            Tab: "action"
          },
          {
            Key: "MappingPointDataSourceUploadStatus",
            Source: "IsPoint",
            Value: "积分来源",
            Tab: "source"
          },
          {
            Key: "MappingDataSourceUploadStatus",
            Source: "IsMember",
            Value: "开卡来源",
            Tab: "open"
          }
          // {
          //   Key: "MappingDeviceTypeUploadStatus",
          //   Source: "PID",
          //   Value: "设备类型",
          //   Tab: "device"
          // }
        ]
      },
      pickerOptions: {
        shortcuts: [
          {
            text: "今天",
            onClick(picker) {
              picker.$emit("pick", new Date());
            }
          },
          {
            text: "明天",
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() + 3600 * 1000 * 24);
              picker.$emit("pick", date);
            }
          },
          {
            text: "一周后",
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() + 3600 * 1000 * 24 * 7);
              picker.$emit("pick", date);
            }
          }
        ]
      },
      taskInfo: {
        MemberImportTime: "",
        MemberImportStatus: 0,
        PointImportTime: "",
        PointImportStatus: 0
      }
    };
  },
  created() {},
  mounted() {
    this.form.PID = this.$route.query.id || "0";
    this.getProjectConfig(this.form.PID);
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
      }
    },
    getProjectConfig(pid) {
      this.areaLoading = true;
      GetProjectConfig({ ID: pid })
        .then(response => {
          this.areaLoading = false;
          if (response.m == 1 && response.d != null) {
            this.form = response.d;
            if (this.form.IsMember || this.form.IsPoint || this.form.IsUpgrade) {
              this.form.IsDataTable = true;
              if (
                this.form.MemberUploadStatus >= 4 ||
                this.form.PointUploadStatus >= 4 ||
                this.form.UpgradeUploadStatus >= 4
              ) {
                this.getMigrateNumber(this.form.PID);
              }

              this.getImportTask(this.form.PID);
            }
            // console.error(this)
          }
        })
        .catch(error => {
          this.areaLoading = false;
        });
    },
    // 清洗数据
    checkData(pid) {
      this.areaLoading = true;
      MallDataConversion({ ID: pid })
        .then(response => {
          this.areaLoading = false;
          if (response.m == 1 && response.d == true) {
            this.$message({
              type: "success",
              message: "数据清洗中，请稍后!"
            });
          }
        })
        .catch(error => {
          this.areaLoading = false;
          this.$message({
            type: "error",
            message: error.e != null || error.e != "" ? error.e : "校验失败!"
          });
        });
    },
    // 清洗数据
    againCheckData(pid, type) {
      this.areaLoading = true;
      if (type == 1) {
        MemberDataConversionAgain({ ID: pid })
          .then(response => {
            this.areaLoading = false;
            if (response.m == 1 && response.d == true) {
              this.$message({
                type: "success",
                message: "数据清洗中，请稍后!"
              });
            }
          })
          .catch(error => {
            this.areaLoading = false;
            this.$message({
              type: "error",
              message: error.e != null || error.e != "" ? error.e : "校验失败!"
            });
          });
      } else {
        PointDataConversionAgain({ ID: pid })
          .then(response => {
            this.areaLoading = false;
            if (response.m == 1 && response.d == true) {
              this.$message({
                type: "success",
                message: "数据清洗中，请稍后!"
              });
            }
          })
          .catch(error => {
            this.areaLoading = false;
            this.$message({
              type: "error",
              message: error.e != null || error.e != "" ? error.e : "校验失败!"
            });
          });
      }
    },
    // 校验数据
    checkNewData(pid) {
      this.areaLoading = true;
      PointDataValidityVerification({ ID: pid })
        .then(response => {
          this.areaLoading = false;
          if (response.m == 1 && response.d == true) {
            this.$message({
              type: "success",
              message: "校验中，请稍后!"
            });
          }
        })
        .catch(error => {
          this.areaLoading = false;
          this.$message({
            type: "error",
            message: error.e != null || error.e != "" ? error.e : "校验失败!"
          });
        });
    },
    exportMemberErrorData(pid) {
      if (this.form.IsMember) {
        var templateUrl = this.DownloadMemberTemplateUrl + this.form.PID;
        if (this.form.MemberUploadStatus >= 5) {
          //上传完成 可以下载
          window.open(templateUrl);
          return true;
        } else {
          this.$message.error("请先完成会员源数据清洗");
          return false;
        }
      }
    },
    exportPointErrorData(pid) {
      if (this.form.IsPoint) {
        var templateUrl = this.DownloadPointTemplateUrl + this.form.PID;
        if (this.form.PointUploadStatus >= 5) {
          //上传完成 可以下载
          window.open(templateUrl);
          return true;
        } else {
          this.$message.error("请先完成积分源数据清洗");
          return false;
        }
      }
    },
    exportPointNewErrorData(pid) {
      if (this.form.IsPoint) {
        var templateUrl = this.DownloadPointNewErrorTemplateUrl + this.form.PID;
        if (this.form.PointUploadStatus >= 7) {
          //上传完成 可以下载
          window.open(templateUrl);
          return true;
        } else {
          this.$message.error("请先完成积分明细合法性校验");
          return false;
        }
      }
    },
    exportImportPointNewErrorData(pid) {
      if (this.form.IsPoint) {
        var templateUrl = this.DownloadImportPointNewErrorTemplateUrl + this.form.PID;
        if (this.taskInfo.PointImportStatus >= 2) {
          //上传完成 可以下载
          window.open(templateUrl);
          return true;
        } else {
          this.$message.error("请先完成积分导入任务");
          return false;
        }
      }
    },
    exportImportMemberNewErrorData(pid) {
      if (this.form.IsPoint) {
        var templateUrl = this.DownloadImportMemberNewErrorTemplateUrl + this.form.PID;
        if (this.taskInfo.MemberImportStatus >= 2) {
          //上传完成 可以下载
          window.open(templateUrl);
          return true;
        } else {
          this.$message.error("请先完成会员导入任务");
          return false;
        }
      }
    },
    //导出错误数据
    exportErrorData(pid) {
      this.areaLoading = true;
      ExportErrorData({ ID: pid })
        .then(response => {
          this.areaLoading = false;
          if (response.m == 1 && response.d == true) {
            this.$confirm("导出成功是否到下载中心下载?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                debugger;
                let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=10000`;
                window.open(gourl);
              })
              .catch(() => {});
          }
        })
        .catch(error => {
          this.areaLoading = false;
          this.$message({
            type: "error",
            message: error.e != null || error.e != "" ? error.e : "导出失败!"
          });
        });
    },
    createImportTask(pid, type) {
      var importTime = this.taskInfo.MemberImportTime;
      if (type == 2) {
        importTime = this.taskInfo.PointImportTime;
      }
      if (this.form.MallList.length > 0) {
        var mid = this.form.MallList[0].MallID;

        ImportTask({ PID: pid, ImportType: type, ImportTime: importTime, MallID: mid })
          .then(response => {
            if (response.m == 1 && response.d != null) {
              this.$message({
                type: "success",
                message: "创建成功!"
              });
            }
          })
          .catch(error => {});
      }
    },
    getImportTask(pid) {
      if (this.form.MallList.length > 0) {
        var mid = this.form.MallList[0].MallID;
        if (this.form.IsMember) {
          GetImportTask({ MallID: mid })
            .then(response => {
              if (response.m == 1 && response.d != null) {
                response.d.forEach(element => {
                  if (element.ImportType == 1) {
                    this.taskInfo.MemberImportTime = element.ImportTime;
                    this.taskInfo.MemberImportStatus = element.ImportStatus;
                  } else if (element.ImportType == 2) {
                    this.taskInfo.PointImportTime = element.ImportTime;
                    this.taskInfo.PointImportStatus = element.ImportStatus;
                  }
                });
              }
            })
            .catch(error => {});
        }
      }
    },
    //导出数据
    exportData(pid) {
      this.areaLoading = true;
      ExportData({ ID: pid })
        .then(response => {
          this.areaLoading = false;

          if (response.m == 1 && response.d == true) {
            this.$confirm("导出成功请稍后到下载中心下载?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                debugger;
                let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=10000`;
                window.open(gourl);
              })
              .catch(() => {});
          }
        })
        .catch(error => {
          this.areaLoading = false;
          this.$message({
            type: "error",
            message: error.e != null || error.e != "" ? error.e : "导出失败!"
          });
        });
    },
    getMigrateNumber(pid) {
      GetMigrateNumber({ ID: pid })
        .then(response => {
          if (response.m == 1 && response.d != null) {
            this.number = response.d;
          }
        })
        .catch(error => {});
    },
    //删除源数据
    deleteData(pid) {
      this.areaLoading = true;
    },
    //清空相关所有数据
    emptyData(pid) {},
    //进入映射关系维护页面
    gotoMapping(pid, tabIndex) {
      this.$router.push("/npoi/mapping?id=" + pid + "&type=" + tabIndex);
    },
    //进入源数据上传页面
    gotoUpload(pid) {
      this.$router.push("/npoi/uploadData?id=" + pid);
    },
    //进入源数据上传 或 映射关系维护页面
    gotoUploadData(pid, typeStr, status) {
      if (status < 2) {
        //统一进入 源数据上传页面
        this.$router.push("/npoi/uploadData?id=" + pid);
      } else {
        //进入各自映射维护页面
        if (typeStr == "member") {
          this.$router.push("/npoi/memberMapping?id=" + pid);
        } else if (typeStr == "point") {
          this.$router.push("/npoi/pointMapping?id=" + pid);
        } else if (typeStr == "Upgrade") {
          this.$router.push("/npoi/upgradeMapping?id=" + pid);
        }
      }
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
  justify-content: space-between;
  height: 65px;
  line-height: 65px;
  padding: 0px 20px;
  /* background-color: #eeeeee; */
  /* margin-bottom: 10px; */
  margin-top: 10px;
}
.line-bottom {
  width: 95%;
  height: 1px;
  border-top: solid #9b9ea1 1px;
  margin-left: 50px;
}
.mg-tit-bar-h2 h2 {
  margin: 0px;
  font-size: 35px;
  color: #2a82e4;
}
.mg-tit-bar-h2 .bar-btn-row .bar-btn {
  margin: 0px;
  font-size: 20px;
  color: #2a82e4;
  margin-right: 40px;
  margin-top: 25px;
}

.el-row-mg-data-btns {
  padding: 30px 50px;
  display: flex;
  flex-direction: row;
}
.el-row-mg-data-btns .mg-state-spans1 {
  padding: 0 20px;
}
.el-row-mg-data-btns .mg-state-spans2 {
  padding: 0 20px;
  margin-left: -150px;
  margin-top: 20px;
}
.el-row-mg-data-btns .mg-state-btn {
  width: 15px;
  height: 15px;
  padding: 0;
  border-radius: 50%;
}
.mg-state-spans1 .mg-state-btn {
  margin-left: 40px;
}
.mg-state-spans2 .mg-state-btn {
  margin-left: 25px;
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
  width: 320px;
  height: 160px;
  line-height: 160px;
  text-align: center;
}
.avatar {
  width: 320px;
  height: 160px;
  display: block；;
}

.bottom-btn {
  margin-left: 100px;
  margin-top: 50px;
}
.bottom-btn .el-button {
  margin: 50px;
}
.mg-number-txt {
  padding: 25px 50px;
}
.mg-number-txt div {
  padding: 5px 0;
  font-size: 18px;
}
</style>