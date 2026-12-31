<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="config-section">
        <el-form :model="formData" ref="formRef" label-width="120px" class="config-form">
          <div class="section-title">预约资格管理</div>

          <!-- 预约卡级配置 -->
          <div class="config-section">
            <el-form-item label="预约卡级：" class="card-level"  style="width: 1100px;" required>
              <el-select
                v-model="formData.cardLevel"
                placeholder="请选择"
                style="width: 800px"
                size="large"
                clearable
                multiple
                
                @change="handleCardLevelChange"
              >
                <el-option
                  v-for="item in memberCardList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                />
              </el-select>
            </el-form-item>
            </div>
        <div class="config-section">
          <el-form-item  style="width: 1100px;">
            <el-table
              :data="formData.cardConfigs"
              border
              v-if="formData.cardConfigs.length > 0"
            >
              <el-table-column prop="cardTypeName" label="会员卡级" width="120" fixed></el-table-column>

              <el-table-column label="提前预约" align="center">
                <el-table-column width="180">
                  <template slot="header">
                    <span style="color: #f56c6c; margin-right: 4px;">*</span>每月免费次数
                  </template>
                  <template slot-scope="scope">
                    <el-input-number
                      v-model="scope.row.advanceReservationFreeCount"
                      :min="0"
                      size="small"
                      controls-position="right"
                      style="width: 120px"
                    ></el-input-number>
                    <span style="margin-left: 5px">次</span>
                  </template>
                </el-table-column>
                <el-table-column width="200">
                  <template slot="header">
                    <span style="color: #f56c6c; margin-right: 4px;">*</span>超出免费次数
                  </template>
                  <template slot-scope="scope">
                    <el-input
                      v-model="scope.row.exceedPointsPerTime"
                      type="number"
                      size="small"
                      style="width: 120px"
                    ></el-input>
                    <span style="margin-left: 5px">积分/次</span>
                  </template>
                </el-table-column>
              </el-table-column>

              <el-table-column label="临时入场" align="center">
                <el-table-column width="180">
                  <template slot="header">
                    <span style="color: #f56c6c; margin-right: 4px;">*</span>每月免费次数
                  </template>
                  <template slot-scope="scope">
                    <el-input-number
                      v-model="scope.row.tempEntryFreeCount"
                      :min="0"
                      size="small"
                      controls-position="right"
                      style="width: 120px"
                    ></el-input-number>
                    <span style="margin-left: 5px">次</span>
                  </template>
                </el-table-column>
                <el-table-column label="超出免费次数C端提示文案">
                  <template slot-scope="scope">
                    <el-input
                      v-model="scope.row.exceedPromptText"
                      placeholder="请输入提示文案"
                      type="textarea"
                      :rows="2"
                      maxlength="120"
                      size="small"
                    ></el-input>
                  </template>
                </el-table-column>
              </el-table-column>
            </el-table>
            </el-form-item>
            </div>
          

          <!-- 提前人数配置 -->
          <div class="config-section">
            <el-form-item label="预约人数：" class="advance-reservation">
              <div class="inline-form-group">
                <span>单次预约人数上限</span>
                <el-input-number
                  v-model="formData.personLimitCount"
                  style="width: 120px; margin: 0 8px"
                  type="number"
                  :min="1"
                />
              </div>
            </el-form-item>
          </div>

          <!-- 预约说明配置 -->
          <div class="config-section">
            <el-form-item label="预约说明：" style="width: 1100px;" class="reservation-description">
              <el-input
                v-model="formData.reservationDescription"
                type="textarea"
                :rows="4"
                placeholder="请输入预约说明内容，将在预约时显示给用户"
                maxlength="500"
                show-word-limit
                class="description-textarea"
              />
            </el-form-item>
          </div>

          <!-- 预约时间管理 -->
          <div class="config-section">
            <div class="section-title">预约时间管理</div>



            <!-- 预约时间 -->
            <el-form-item label="预约时间：" class="reservation-time">
              <div class="inline-form-group">
                <span>未来</span>
                <el-input-number
                  v-model="formData.reservationTime.futureDays"
                  style="width: 120px; margin: 0 8px"
                  :min="1"
                  :max="30"
                />
                <span>天</span>
              </div>
            </el-form-item>

            <!-- 预约时长 -->
            <el-form-item label="预约时长：" class="reservation-duration">
              <div class="inline-form-group">
                <span>单次可预约</span>
                <el-input-number
                  v-model="formData.reservationTime.singleDuration"
                  style="width: 120px; margin: 0 8px"
                  :min="30"
                  :step="30"
                />
                <span>分钟</span>
              </div>
            </el-form-item>

            <!-- 场次间隔 -->
            <el-form-item label="场次间隔：" class="session-interval">
              <div class="inline-form-group">
                <el-input-number
                  v-model="formData.reservationTime.sessionInterval"
                  style="width: 120px; margin: 0 8px"
                  :min="30"
                  :step="30"
                />
                <span>分钟</span>
              </div>
            </el-form-item>

            <!-- 预约时段 -->
            <el-form-item label="预约时段：" class="reservation-period">
              <div class="inline-form-group">
                <span>每日可预约时段</span>
                <el-time-select
                  v-model="formData.reservationTime.startTime"
                  placeholder="开始时间"
                  :picker-options="{
                    step: '00:10',
                    start: '00:00',
                    end: '23:50'
                  }"
                  style="width: 120px; margin: 0 8px"
                />
                <span>-</span>
                <el-time-select
                  v-model="formData.reservationTime.endTime"
                  value-format="HH:mm"
                  placeholder="结束时间"
                  :picker-options="{
                    step: '00:10',
                    start: formData.reservationTime.startTime,
                    end: '23:50'
                  }"
                  style="width: 120px; margin: 0 8px"
                />
              </div>
            </el-form-item>

            <!-- 取消规则 -->
            <el-form-item label="取消规则：" class="cancel-rule">
              <div class="inline-form-group">
                <span>预约日前一天</span>
                <el-time-select
                  v-model="formData.reservationTime.cancelDeadline"
                  format="HH:mm"
                  value-format="HH:mm"
                  placeholder="取消截止时间"
                  style="width: 160px; margin: 0 8px"
                  :picker-options="{
                    step: '00:30',
                    start: '00:00',
                    end: '23:50'
                  }"
                />
                <span>前取消不扣减次数/积分</span>
                <span style="color: #f56c6c; margin-left: 8px">(仅针对包含下午茶的预约订单)</span>
              </div>
            </el-form-item>

            <!-- 提前入场时间 -->
            <el-form-item label="提前入场时间：" class="early-entry-time">
              <div class="inline-form-group">
                <span>可提前</span>
                <el-input-number
                  v-model="formData.reservationTime.earlyEntryMinutes"
                  style="width: 120px; margin: 0 8px"
                  :min="0"
                  :max="60"
                  :step="5"
                />
                <span>分钟入场</span>
              </div>
            </el-form-item>
          </div>

          <!-- 预约图片管理 -->
          <div class="config-section">
            <div class="section-title">预约图片管理</div>

            <el-form-item label="预约图片：" required class="table-image-upload">
              <div class="upload-container">
                <custom-upload
                  :height="150"
                  :width="150"
                  :check="false"
                  :ShowSty="{
                    width: 150,
                    height: 150
                  }"
                  fKey="tableImage"
                  v-model="formData"
                />
                <div class="upload-tip">支持上传JPG/PNG，750 * 750</div>
              </div>
            </el-form-item>
          </div>

          <!-- 首页图片管理 -->
          <div class="config-section">
            <div class="section-title">首页图片管理</div>

            <el-form-item label="首页图片：" required class="home-image-upload">
              <div class="upload-container">
                <custom-upload
                  :height="150"
                  :width="150"
                  :check="false"
                  :ShowSty="{
                    width: 150,
                    height: 150
                  }"
                  fKey="homePageImg"
                  v-model="formData"
                />
                <div class="upload-tip">支持上传JPG/PNG，750 * 2000</div>
              </div>
            </el-form-item>
          </div>

          <!-- 休息室信息配置 -->
          <div class="config-section">
            <div class="section-title">休息室信息配置</div>

            <el-form-item label="休息室名称：" class="lounge-name">
              <el-input
                v-model="formData.loungeName"
                placeholder="请输入休息室名称"
                maxlength="50"
                show-word-limit
                style="width: 400px"
              />
            </el-form-item>

            <el-form-item label="休息室地址：" class="lounge-address">
              <el-input
                v-model="formData.loungeAddress"
                type="textarea"
                :rows="3"
                placeholder="请输入休息室详细地址"
                maxlength="200"
                show-word-limit
                style="width: 400px"
              />
            </el-form-item>
          </div>

          <!-- 地理位置配置 -->
          <div class="config-section">
            <el-form-item label="经纬度：" class="longitude">
              <map-picker
                v-model="coordinateValue"
                :address="formData.loungeAddress"
                @change="handleCoordinateChange"
              />
            </el-form-item>
          </div>

          <!-- 系统配置 -->
          <div class="config-section">
            <div class="section-title">预约码配置</div>
            <el-form-item label="限制距离：" class="distance-limit">
              <div class="inline-form-group">
                <el-input-number
                  v-model="formData.scanCodeDistance"
                  style="width: 120px; margin-right: 8px"
                  :min="0"
                  :max="10000"
                />
                <span>米</span>
              </div>
            </el-form-item>
            <el-form-item label="预约码有效期：" class="refresh-time">
              <div class="inline-form-group">
                <el-input-number
                  v-model="formData.codeRefreshSecs"
                  style="width: 120px; margin-right: 8px"
                  :min="1"
                  :max="3600"
                />
                <span>秒</span>
              </div>
            </el-form-item>
          </div>

          <!-- 下午茶管理 -->
          <div class="config-section">
            <div class="section-title">下午茶管理</div>

            <!-- 下午茶列表 -->
            <div class="afternoon-tea-table">
              <el-table :data="formData.afternoonTeaList">
                <el-table-column prop="packageName" label="套餐名称" width="150" align="center">
                  <template slot="header">
                    <span class="required-label">* 套餐名称</span>
                  </template>
                </el-table-column>
                <el-table-column prop="packageCode" label="套餐Code" width="120" align="center">
                  <template slot="header">
                    <span class="required-label">* 套餐Code</span>
                  </template>
                </el-table-column>
                <el-table-column
                  show-overflow-tooltip
                  prop="packageDescription"
                  label="套餐描述"
                  width="180"
                  align="center"
                >
                  <template slot="header">
                    <span class="required-label">* 套餐描述</span>
                  </template>
                </el-table-column>
                <el-table-column prop="packageImage" label="套餐图片" width="250" align="center">
                  <template slot="header">
                    <span class="required-label">* 套餐图片</span>
                  </template>
                  <template slot-scope="scope">
                    <div class="table-image-cell">
                      <img
                        v-if="scope.row.packageImage"
                        :src="formatImgUrl(scope.row.packageImage, 40, 40)"
                        class="table-image"
                        alt="套餐图片"
                      />
                      <div v-else class="no-image">无图片</div>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="exceedDeductPoints"
                  label="超出抵扣积分"
                  width="250"
                  align="center"
                >
                  <template slot="header">
                    <span class="required-label">* 超出抵扣积分</span>
                  </template>
                </el-table-column>
                <el-table-column prop="status" label="套餐状态" width="100">
                  <template slot-scope="scope">
                    <el-tag
                      :type="scope.row.status === 1 ? 'success' : 'danger'"
                    >{{ scope.row.status === 1 ? "启用" : "禁用" }}</el-tag>
                  </template>
                </el-table-column>
                <el-table-column label="操作" align="center" width="250">
                  <template slot-scope="scope">
                    <el-button
                      v-if="checkPermission('TKLVICReservationConfigManager')"
                      type="text"
                      size="small"
                      @click="editAfternoonTea(scope.$index)"
                    >编辑</el-button>
                    <el-button
                      v-if="checkPermission('TKLVICReservationConfigManager')"
                      type="text"
                      size="small"
                      @click="deleteAfternoonTea(scope.$index)"
                    >删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>

            <div class="add-tea-button">
              <el-button
                v-if="checkPermission('TKLVICReservationConfigManager')"
                type="text"
                @click="openAddTeaDialog"
                icon="el-icon-plus"
              >添加套餐</el-button>
            </div>

            <!-- 免费次数配置 -->
            <el-form-item label="免费次数：" class="free-count-config">
              <div class="inline-form-group">
                <span>每人免费</span>
                <el-input-number
                  v-model="formData.afternoonTeaFreeCount"
                  style="width: 120px; margin: 0 8px"
                  :min="0"
                />
                <span>次/月</span>
              </div>
            </el-form-item>
          </div>

          <!-- 下午茶套餐弹窗 -->
          <el-dialog
            :title="dialogTitle"
            :visible.sync="teaDialogVisible"
            width="800px"
            @close="closeTeaDialog"
          >
            <el-form
              :model="newAfternoonTea"
              ref="teaFormRef"
              label-width="120px"
              :rules="teaFormRules"
            >
              <el-form-item label="套餐名称：" prop="name" required>
                <el-input
                  v-model="newAfternoonTea.name"
                  placeholder="请输入套餐名称"
                  maxlength="20"
                  show-word-limit
                />
              </el-form-item>

              <el-form-item label="套餐Code：" prop="packageCode" required>
                <el-input
                  v-model="newAfternoonTea.packageCode"
                  placeholder="请输入套餐Code"
                  maxlength="50"
                  show-word-limit
                />
              </el-form-item>

              <el-form-item label="套餐描述：" prop="description" required>
                <div class="rich-text-editor">
                  <el-input type="textarea" v-model="newAfternoonTea.description" />
                </div>
              </el-form-item>

              <el-form-item label="套餐图片：" prop="image" required>
                <custom-upload
                  :height="750"
                  :width="750"
                  :check="false"
                  :ShowSty="{
                    width: 100,
                    height: 100
                  }"
                  fKey="image"
                  v-model="newAfternoonTea"
                />
                <div class="el-upload__tip" style="margin-top: 8px">建议上传图片尺寸为750*750PX的图片</div>
              </el-form-item>

              <el-form-item label="抵扣积分：" prop="points" required>
                <el-input-number
                  v-model="newAfternoonTea.points"
                  :min="1"
                  placeholder="请输入抵扣积分"
                  style="width: 200px"
                />
              </el-form-item>

              <el-form-item label="套餐状态：" prop="status">
                <el-radio-group v-model="newAfternoonTea.status">
                  <el-radio :label="1">启用</el-radio>
                  <el-radio :label="0">禁用</el-radio>
                </el-radio-group>
              </el-form-item>
            </el-form>

            <div slot="footer" class="dialog-footer">
              <el-button @click="closeTeaDialog">取消</el-button>
              <el-button
                v-if="checkPermission('TKLVICReservationConfigManager')"
                type="primary"
                @click="saveAfternoonTea"
                :loading="dialogLoading"
              >{{ isEditMode ? "更新" : "保存" }}</el-button>
            </div>
          </el-dialog>

          <!-- 操作按钮 -->
          <div class="form-actions">
            <el-form-item>
              <el-button
                v-if="checkPermission('TKLVICReservationConfigManager')"
                type="primary"
                @click="handleSave"
                :loading="loading"
              >保存</el-button>
              <el-button @click="handleReset">重置</el-button>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { getMemberCardConfig } from "@/api/common";
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import MapPicker from "@/components/MapPicker";
import { getReservationConfig, updateReservationConfig } from "@/api/sltTaikoo/vicReservation";
import { formatImgUrl } from "@/utils/img";

export default {
  name: "ReservationConfig",
  components: {
    QuillEditor,
    customUpload,
    MapPicker
  },
  data() {
    return {
      loading: false,
      formData: {
        // advanceReservation 和 temporaryEntry 已经移到 cardConfigs 中
        cardLevel: [],
        cardConfigs: [], // 新增：存储卡级配置
        reservationTime: {
          futureDays: 1,
          singleDuration: 30,
          sessionInterval: 30,
          startTime: "",
          endTime: "",
          cancelDeadline: "",
          earlyEntryMinutes: 15
        },
        tableImage: "",
        afternoonTeaList: [],
        afternoonTeaFreeCount: 0,
        reservationDescription: "",
        personLimitCount:4,
        // 新增字段
        homePageImg: "",
        longitude: "",
        latitude: "",
        scanCodeDistance: 100,
        codeRefreshSecs: 30,
        loungeName: "",
        loungeAddress: ""
      },
      memberCardList: [],
      newAfternoonTea: {
        name: "",
        packageCode: "",
        description: "",
        image: "",
        points: "",
        status: 1
      },
      teaDialogVisible: false,
      dialogLoading: false,
      isEditMode: false,
      editingIndex: -1,
      dialogTitle: "添加套餐",
      teaFormRules: {
        name: [
          { required: true, message: "请输入套餐名称", trigger: "blur" },
          {
            min: 1,
            max: 20,
            message: "套餐名称长度在1到20个字符",
            trigger: "blur"
          }
        ],
        packageCode: [
          { required: true, message: "请输入套餐Code", trigger: "blur" },
          {
            min: 1,
            max: 50,
            message: "套餐Code长度在1到50个字符",
            trigger: "blur"
          }
        ],
        description: [{ required: true, message: "请输入套餐描述", trigger: "blur" }],
        points: [
          { required: true, message: "请输入抵扣积分", trigger: "blur" }
        ],
        image: [{ required: true, message: "请上传套餐图片", trigger: "blur" }]
      }
    };
  },
  computed: {
    mallId() {
      return this.$store.getters.mallId;
    },
    // 地图选择器的坐标值
    coordinateValue: {
      get() {
        return {
          longitude: this.formData.longitude,
          latitude: this.formData.latitude
        };
      },
      set(value) {
        // 当MapPicker通过v-model更新坐标时，更新formData中的经纬度
        if (value && value.longitude !== undefined && value.latitude !== undefined) {
          this.formData.longitude = value.longitude;
          this.formData.latitude = value.latitude;
        }
      }
    }
  },
  mounted() {
    this.loadConfig();
    this.getMemberCardConfig();
  },
  methods: {
    formatImgUrl,
    // 获取会员卡级配置
    getMemberCardConfig() {
      getMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            // 转换为下拉选项格式
            this.memberCardList = response.d.data.map(item => ({
              label: item.Title,
              value: item.ID
            }));
          }
        })
        .catch(error => {
          console.error("获取会员卡级配置失败:", error);
          this.$message.error("获取会员卡级配置失败");
        });
    },

    // 处理卡级选择变化
    handleCardLevelChange(val) {
      // 1. 获取当前选中的所有卡级ID
      const selectedIds = val || [];
      
      // 2. 移除已经取消选择的配置
      this.formData.cardConfigs = this.formData.cardConfigs.filter(config =>
        selectedIds.includes(config.cardTypeID)
      );

      // 3. 为新选择的卡级添加默认配置
      selectedIds.forEach(id => {
        // 检查是否已经存在配置
        const exists = this.formData.cardConfigs.some(config => config.cardTypeID === id);
        if (!exists) {
          const cardInfo = this.memberCardList.find(item => item.value === id);
          if (cardInfo) {
            this.formData.cardConfigs.push({
              cardTypeID: id,
              cardTypeName: cardInfo.label,
              advanceReservationFreeCount: 0,
              exceedPointsPerTime: 0,
              tempEntryFreeCount: 0,
              exceedPromptText: ''
            });
          }
        }
      });
    },

    /**
     * 构建支持的卡级列表
     * @returns {Array}
     */
    buildSupportCardLevels() {
      // 直接返回表格配置数据，因为这已经是API需要的格式（包含了额外配置字段）
      return this.formData.cardConfigs;
    },

    // 加载配置数据
    async loadConfig() {
      try {
        this.loading = true;

        // 调用API获取预约配置数据
        const response = await getReservationConfig({
          mallId: this.mallId
        });

        // 处理响应数据
        if (response.d && response.d.bizCode === 1) {
          // 更新表单数据，映射API返回的字段到组件数据结构
          const config = response.d.data;

          // 转换时间对象为字符串格式的辅助函数
          const convertApiTimeToString = timeObj => {
            // 时间对象直接作为字符串处理，无需转换
            return timeObj;
          };

          // 处理支持的卡级数据
          const supportCardLevels = config.supportCardLevels || [];
          const cardLevelIds = supportCardLevels.map(item => item.cardTypeID);

          this.formData = {
            cardLevel: cardLevelIds,
            cardConfigs: supportCardLevels.map(item => ({
              cardTypeID: item.cardTypeID,
              cardTypeName: item.cardTypeName,
              advanceReservationFreeCount: item.advanceReservationFreeCount || 0,
              exceedPointsPerTime: item.exceedPointsPerTime || 0,
              tempEntryFreeCount: item.tempEntryFreeCount || 0,
              exceedPromptText: item.exceedPromptText || ""
            })),
            reservationTime: {
              futureDays: config.reservationDays || 3,
              singleDuration: config.reservationDuration || 2,
              sessionInterval: config.reservationInterval || 30,
              // 转换时间对象为字符串格式
              startTime: convertApiTimeToString(config.dailyReservationStartTime),
              endTime: convertApiTimeToString(config.dailyReservationEndTime),
              cancelDeadline: convertApiTimeToString(config.teaCancellationDeadlineTime),
              earlyEntryMinutes: config.comeInBefore || 15
            },
            tableImage: config.tableImage || "",
            afternoonTeaList: config.afternoonTeaPackages || [],
            afternoonTeaFreeCount: config.afternoonTeaFreeCount || 4,
            reservationDescription: config.reservationDesc || "",
            // 新增字段映射
            homePageImg: config.homePageImg || "",
            longitude: config.vicLocation?.longitude?.toString() || "",
            latitude: config.vicLocation?.latitude?.toString() || "",
            scanCodeDistance: config.scanCodeDistance || 100,
            codeRefreshSecs: config.codeRefreshSecs || 30,
            loungeName: config.vicName || "",
            loungeAddress: config.vicAddress || "",
            personLimitCount:config.personLimitCount||4
          };
        }
      } catch (error) {
        console.error("Load config error:", error);
        this.$message.error("加载配置数据失败");
      } finally {
        this.loading = false;
      }
    },

    // 保存配置
    async handleSave() {
      try {
        this.loading = true;

        // 验证表单数据
        if (!this.validateForm()) {
          return;
        }

        // 处理下午茶套餐数据格式
        const processAfternoonTeaPackages = packages => {
          return packages.map(pkg => ({
            ...pkg,
            exceedDeductPoints:
              typeof pkg.exceedDeductPoints === "object" && pkg.exceedDeductPoints?.points
                ? pkg.exceedDeductPoints.points
                : pkg.exceedDeductPoints
          }));
        };

        // 使用解构赋值优化代码，避免重复的属性访问
        const {
          futureDays: reservationDays,
          singleDuration: reservationDuration,
          sessionInterval: reservationInterval,
          startTime: dailyReservationStartTime,
          endTime: dailyReservationEndTime,
          cancelDeadline: teaCancellationDeadlineTime,
          earlyEntryMinutes: comeInBefore
        } = this.formData.reservationTime;

        // 构造API需要的数据格式 - 根据接口文档调整字段名和数据结构
        const configData = {
          MallID: this.mallId, // 使用大写的 MallID
          reservationDays,
          reservationDuration,
          reservationInterval,
          dailyReservationStartTime,
          dailyReservationEndTime,
          teaCancellationDeadlineTime,
          // advanceReservationFreeCount, // 这些字段移到 supportCardLevels 中
          // tempEntryFreeCount,
          // exceedPointsPerTime,
          // exceedPromptText,
          afternoonTeaFreeCount: this.formData.afternoonTeaFreeCount,
          personLimitCount: this.formData.personLimitCount,
          tableImage: this.formData.tableImage,
          comeInBefore,
          supportCardLevels: this.buildSupportCardLevels(), // 这里返回包含配置的完整数组
          afternoonTeaPackages: processAfternoonTeaPackages(this.formData.afternoonTeaList || []),
          reservationDesc: this.formData.reservationDescription,
          // 新增字段
          homePageImg: this.formData.homePageImg,
          scanCodeDistance: this.formData.scanCodeDistance,
          codeRefreshSecs: this.formData.codeRefreshSecs,
          vicName: this.formData.loungeName,
          vicAddress: this.formData.loungeAddress,
          vicLocation: {
            longitude: this.formData.longitude ? parseFloat(this.formData.longitude) : 0,
            latitude: this.formData.latitude ? parseFloat(this.formData.latitude) : 0
          }
        };

        // 调用API保存配置数据
        const response = await updateReservationConfig(configData);

        // 检查响应结果
        if (response.d && response.d.bizCode === 1) {
          this.$message.success("保存成功");
        } else {
          this.$message.error("保存失败");
        }
      } catch (error) {
        this.$message.error("保存失败");
        console.error("Save config error:", error);
      } finally {
        this.loading = false;
      }
    },

    // 重置表单
    handleReset() {
      this.formData = {
        cardLevel: [],
        cardConfigs: [],
        reservationTime: {
          futureDays: 1,
          singleDuration: 0.5,
          sessionInterval: 5,
          startTime: "",
          endTime: "",
          cancelDeadline: "",
          earlyEntryMinutes: 15
        },
        tableImage: "",
        afternoonTeaList: [],
        afternoonTeaFreeCount: 0,
        reservationDescription: ""
      };
      this.newAfternoonTea = {
        name: "",
        description: "",
        image: "",
        points: "",
        status: 1
      };
      this.teaDialogVisible = false;
      this.dialogLoading = false;
      this.isEditMode = false;
      this.editingIndex = -1;
      this.dialogTitle = "添加套餐";
      this.$message.info("已重置为默认值");
    },

    // 验证表单
    validateForm() {
      const { reservationTime, cardConfigs } = this.formData;

      // 验证卡级配置
      if (cardConfigs.length === 0) {
        // 如果业务允许不配置卡级，可以去掉此验证
        this.$message.warning("请至少配置一个预约卡级");
        return false;
      }

      for (const config of cardConfigs) {
        if (config.advanceReservationFreeCount === undefined || config.advanceReservationFreeCount === null || config.advanceReservationFreeCount === '') {
          this.$message.error(`卡级【${config.cardTypeName}】提前预约-每月免费次数不能为空`);
          return false;
        }
        if (config.advanceReservationFreeCount < 0) {
          this.$message.error(`卡级【${config.cardTypeName}】提前预约免费次数不能小于0`);
          return false;
        }

        if (config.exceedPointsPerTime === undefined || config.exceedPointsPerTime === null || config.exceedPointsPerTime === '') {
          this.$message.error(`卡级【${config.cardTypeName}】提前预约-超出免费次数不能为空`);
          return false;
        }
        if (config.exceedPointsPerTime < 0) {
          this.$message.error(`卡级【${config.cardTypeName}】提前预约超出积分不能小于0`);
          return false;
        }

        if (config.tempEntryFreeCount === undefined || config.tempEntryFreeCount === null || config.tempEntryFreeCount === '') {
          this.$message.error(`卡级【${config.cardTypeName}】临时入场-每月免费次数不能为空`);
          return false;
        }
        if (config.tempEntryFreeCount < 0) {
          this.$message.error(`卡级【${config.cardTypeName}】临时入场免费次数不能小于0`);
          return false;
        }
      }

      // 验证预约时间管理字段
      if (reservationTime.futureDays < 1) {
        this.$message.error("预约时间应大于1");
        return false;
      }

      if (!reservationTime.startTime || !reservationTime.endTime) {
        this.$message.error("请设置预约时段的开始和结束时间");
        return false;
      }

      // 验证时间段逻辑
      const startTime = new Date(`2000-01-01 ${reservationTime.startTime}:00`);
      const endTime = new Date(`2000-01-01 ${reservationTime.endTime}:00`);
      if (startTime >= endTime) {
        this.$message.error("预约结束时间必须晚于开始时间");
        return false;
      }

      if (!reservationTime.cancelDeadline) {
        this.$message.error("请设置取消规则的截止时间");
        return false;
      }

      // 验证提前入场时间
      if (reservationTime.earlyEntryMinutes < 0 || reservationTime.earlyEntryMinutes > 60) {
        this.$message.error("提前入场时间应在0-60分钟之间");
        return false;
      }

      return true;
    },

    // 打开添加套餐弹窗
    openAddTeaDialog() {
      this.isEditMode = false;
      this.editingIndex = -1;
      this.dialogTitle = "添加套餐";
      this.clearNewAfternoonTea();
      this.teaDialogVisible = true;
    },

    // 关闭弹窗
    closeTeaDialog() {
      this.teaDialogVisible = false;
      this.dialogLoading = false;
      this.clearNewAfternoonTea();
      if (this.$refs.teaFormRef) {
        this.$refs.teaFormRef.clearValidate();
      }
    },

    // 保存下午茶套餐
    saveAfternoonTea() {
      this.$refs.teaFormRef.validate(valid => {
        if (valid) {
          try {
            this.dialogLoading = true;

            // 构造保存数据 - 字段名对应接口文档
            const teaData = {
              packageName: this.newAfternoonTea.name,
              packageDescription: this.newAfternoonTea.description,
              packageImage: this.newAfternoonTea.image,
              exceedDeductPoints: this.newAfternoonTea.points,
              status: this.newAfternoonTea.status,
              packageCode: this.newAfternoonTea.packageCode || "",
              packageId: this.newAfternoonTea.packageId || ""
            };

            if (this.isEditMode && this.editingIndex >= 0) {
              // 编辑模式：更新现有套餐
              this.$set(this.formData.afternoonTeaList, this.editingIndex, {
                ...this.formData.afternoonTeaList[this.editingIndex],
                ...teaData
              });
            } else {
              this.formData.afternoonTeaList.push(teaData);
            }
            this.closeTeaDialog();
          } catch (error) {
            console.error("Save afternoon tea error:", error);
            this.$message.error("保存失败");
          } finally {
            this.dialogLoading = false;
          }
        } else {
          this.$message.error("请完善表单信息");
        }
      });
    },

    // 清空新下午茶表单
    clearNewAfternoonTea() {
      this.newAfternoonTea = {
        name: "",
        packageCode: "",
        description: "",
        image: "",
        points: "",
        status: 1
      };
    },

    // 编辑下午茶套餐
    editAfternoonTea(index) {
      const item = this.formData.afternoonTeaList[index];
      // 字段映射：接口字段 -> 表单字段
      this.newAfternoonTea = {
        name: item.packageName || "",
        packageCode: item.packageCode || "",
        description: item.packageDescription || "",
        image: item.packageImage || "",
        points: item.exceedDeductPoints || 0,
        status: item.status !== undefined ? item.status : 1,
        packageCode: item.packageCode || "",
        packageId: item.packageId || ""
      };
      this.isEditMode = true;
      this.editingIndex = index;
      this.dialogTitle = "编辑套餐";
      this.teaDialogVisible = true;
    },

    // 删除下午茶套餐
    deleteAfternoonTea(index) {
      this.$confirm("确定要删除这个套餐吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.formData.afternoonTeaList.splice(index, 1);
          this.$message.success("删除成功");
        })
        .catch(() => {
          // 用户取消删除
        });
    },

    // 处理地图选择器坐标变化
    handleCoordinateChange(coordinates) {
      console.log("%c ===>", "font-size:20px;color:#5c5c;", coordinates);
      this.formData.longitude = coordinates.longitude;
      this.formData.latitude = coordinates.latitude;
    }
  }
};
</script>
<style scoped lang="scss">
.section-title {
  font-size: 16px;
  font-weight: 600;
  width: 100%;
  color: #303133;
  margin-bottom: 20px;
  padding: 8px 12px;
  margin: 20px 0;
  background: #f5f7fa;
  border-left: 4px solid #409eff;
}

.config-section {
  padding: 0 10px;
  border-radius: 4px;
}

.inline-form-group {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
}

.inline-form-group span {
  color: #606266;
  font-size: 14px;
  white-space: nowrap;
}

.textarea-section {
  margin-top: 12px;
}

.prompt-textarea {
  width: 400px;
}

.form-actions {
  margin-top: 30px;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
}

/* 响应式布局 */
@media (max-width: 768px) {
  .reservation-qualification-management {
    padding: 16px;
  }

  .config-form {
    max-width: 100%;
  }

  .inline-form-group {
    flex-direction: column;
    align-items: flex-start;
  }

  .prompt-textarea {
    width: 100%;
  }
}

/* Element UI 组件样式调整 */
.el-form-item {
  margin-bottom: 16px;
}

.el-form-item__label {
  color: #606266;
  font-weight: 500;
}

.el-input__inner {
  border-radius: 4px;
}

.el-textarea__inner {
  border-radius: 4px;
  resize: vertical;
}

.el-button {
  border-radius: 4px;
}

/* 桌台图片管理样式 */
.table-image-upload .upload-container {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
}

.image-uploader .upload-area {
  width: 150px;
  height: 150px;
  border: 2px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: border-color 0.3s;
}

.image-uploader .upload-area:hover {
  border-color: #409eff;
}

.upload-icon {
  font-size: 28px;
  color: #8c939d;
}

.uploaded-image {
  width: 150px;
  height: 150px;
  object-fit: cover;
  border-radius: 6px;
}

.upload-tip {
  margin-top: 8px;
  color: #606266;
  font-size: 12px;
}

/* 下午茶管理样式 */
.afternoon-tea-table {
  margin-bottom: 20px;
  width: 1100px;
}

.table-image-cell {
  display: flex;
  align-items: center;
  justify-content: center;
}

.table-image {
  width: 40px;
  height: 40px;
  object-fit: cover;
  border-radius: 4px;
}

.no-image {
  color: #909399;
  font-size: 12px;
}

.add-row {
  display: flex;
  align-items: center;
  padding: 12px;
  border: 1px solid #ebeef5;
  border-top: none;
  background: #fafafa;
  gap: 10px;
  flex-wrap: wrap;
}

.image-upload-cell {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 150px;
}

.table-image-uploader .mini-upload-area {
  width: 60px;
  height: 60px;
  border: 1px dashed #d9d9d9;
  border-radius: 4px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: border-color 0.3s;
}

.table-image-uploader .mini-upload-area:hover {
  border-color: #409eff;
}

.mini-uploaded-image {
  width: 60px;
  height: 60px;
  object-fit: cover;
  border-radius: 4px;
}

.mini-upload-tip {
  margin-top: 4px;
  color: #606266;
  font-size: 10px;
  text-align: center;
}

.action-buttons {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.add-tea-button {
  margin: 16px 0;
}

.free-count-config {
  margin-top: 20px;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
}

/* 响应式调整 */
@media (max-width: 768px) {
  .add-row {
    flex-direction: column;
    align-items: flex-start;
  }

  .add-row > * {
    width: 100% !important;
    margin-right: 0 !important;
    margin-bottom: 8px;
  }

  .image-upload-cell {
    width: 100%;
  }

  .action-buttons {
    flex-direction: row;
    width: 100%;
    justify-content: space-between;
  }
}

/* 弹窗样式 */
.dialog-upload-container {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
}

.dialog-image-uploader .dialog-upload-area {
  width: 200px;
  height: 200px;
  border: 2px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  transition: border-color 0.3s;
  background: #fafafa;
}

.dialog-image-uploader .dialog-upload-area:hover {
  border-color: #409eff;
}

.dialog-uploaded-image {
  width: 200px;
  height: 200px;
  object-fit: cover;
  border-radius: 6px;
}

.upload-text {
  margin-top: 8px;
  color: #8c939d;
  font-size: 14px;
}

.dialog-upload-tip {
  margin-top: 8px;
  color: #606266;
  font-size: 12px;
  line-height: 1.4;
}

.dialog-footer {
  text-align: right;
}

.dialog-footer .el-button {
  margin-left: 10px;
}

/* 富文本编辑器样式 */
.rich-text-editor {
  border-radius: 4px;
}

.mr-10 {
  margin-right: 10px;
}
</style>
