<template>
  <!-- 通用预约表单对话框 -->
  <el-dialog
    :title="dialogTitle"
    :visible.sync="dialogVisible"
    width="600px"
    @close="handleClose"
    append-to-body
    destroy-on-close
  >
    <!-- 编辑模式下显示当前预约信息 -->
    <div v-if="mode === 'edit' && reservation && reservation.id" class="current-reservation-info">
      <el-alert title="当前预约信息" type="info" :closable="false" show-icon class="info-header" />
      <div class="reservation-details">
        <div class="detail-row">
          <span class="detail-label">预约日期:</span>
          <span class="detail-value">{{ formatReservationDate(reservation.reservationDate) }}</span>
        </div>
        <div class="detail-row">
          <span class="detail-label">预约时段:</span>
          <span class="detail-value">{{ reservation.reservationSession || "未设置" }}</span>
        </div>
        <div class="detail-row">
          <span class="detail-label">预约人数:</span>
          <span class="detail-value">{{ reservation.personCount }}人</span>
        </div>
        <div class="detail-row" v-if="reservation.tableName">
          <span class="detail-label">当前餐台:</span>
          <span class="detail-value">{{ reservation.tableName }}</span>
        </div>
        <div class="detail-row" v-if="reservation.customerName">
          <span class="detail-label">预约客户:</span>
          <span class="detail-value">{{ reservation.customerName }}</span>
        </div>
        <div class="detail-row" v-if="reservation.customerMobile">
          <span class="detail-label">联系电话:</span>
          <span class="detail-value">{{ reservation.customerMobile }}</span>
        </div>
        <div class="detail-row" v-if="reservation.afternoonTeaPackage">
          <span class="detail-label">下午茶:</span>
          <span class="detail-value">{{ reservation.afternoonTeaPackage.packageName }}（{{ reservation.packageNum || 0 }} 份）</span>
        </div>
      </div>
    </div>

    <el-form
      :model="formData"
      :rules="formRules"
      ref="reservationForm"
      label-width="120px"
      size="large"
    >
      <!-- 客户搜索 - 仅新建模式显示 -->
      <el-form-item label="预约客户:" prop="customer" required v-if="mode === 'create'">
        <el-input v-model="formData.customer" placeholder="请输入手机号/会员卡号">
          <el-button
            slot="append"
            type="primary"
            @click="handleSearchCustomer"
            :loading="searchLoading"
          >
            查询
          </el-button>
        </el-input>
      </el-form-item>

      <template v-if="canReservation || mode === 'edit'">
        <!-- 预约类型 - 仅新建模式显示 -->
        <el-form-item label="预约类型:" prop="type" required v-if="mode === 'create'">
          <el-radio-group v-model="formData.type" @change="handleTypeChange">
            <el-radio :label="1">提前预约</el-radio>
            <el-radio :label="2">临时入场</el-radio>
          </el-radio-group>
        </el-form-item>

        <!-- 预约人数 - 仅新建模式显示 -->
        <el-form-item label="预约人数:" prop="peopleCount" required v-if="mode === 'create'">
          <el-input-number
            v-model="formData.peopleCount"
            :min="1"
            :max="20"
            placeholder="请输入人数"
            style="width: 100%"
            @change="handlePeopleCountChange"
          >
          </el-input-number>
        </el-form-item>

        <!-- 预约日期 -->
        <el-form-item :label="mode === 'create' ? '预约日期:' : '调整日期:'" prop="date">
          <el-select
            v-model="formData.date"
            :placeholder="mode === 'create' ? '选择日期' : '请选择新的预约日期'"
            style="width: 100%"
            @change="handleDateChange"
          >
            <el-option
              v-for="item in filteredAvailableDates"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </el-form-item>

        <!-- 预约时次 -->
        <el-form-item label="预约场次:" prop="timeSlot">
          <el-select
            v-model="formData.timeSlot"
            placeholder="选择时段"
            style="width: 100%"
            :disabled="!formData.date"
            @change="handleTimeSlotChange"
          >
            <el-option
              v-for="item in availableTimeSlots"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </el-form-item>

        <!-- 餐台选择 - 仅调整模式显示 -->
        <el-form-item
          label="餐台:"
          prop="restaurant"
          v-if="mode === 'edit' || showRestaurantOption"
        >
          <el-select v-model="formData.restaurant" placeholder="请选择餐台" style="width: 100%">
            <el-option
              v-for="item in availableRestaurants"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            >
            </el-option>
          </el-select>
        </el-form-item>

        <!-- 预约说明显示 -->
        <el-form-item label="预约说明:" v-if="reservationDescription">
          <div class="reservation-description">
            <el-alert
              :title="reservationDescription"
              type="info"
              :closable="false"
              show-icon
              class="description-alert"
            />
          </div>
        </el-form-item>

        <!-- 下午茶套餐选择 -->
        <el-form-item label="下午茶套餐:">
          <el-select
            v-model="formData.teaPackage"
            placeholder="请选择下午茶套餐（可选）"
            style="width: 100%"
            clearable
          >
            <el-option
              v-for="pkg in availablePackages"
              :key="pkg.packageId"
              :label="pkg.packageName"
              :value="pkg.packageId"
            >
              <div class="tea-package-option">
                <span class="package-name">({{ pkg.packageCode }}){{ pkg.packageName }}</span>
              </div>
            </el-option>
          </el-select>
        </el-form-item>

        <!-- 下午茶份数 - 新建模式 -->
        <el-form-item label="下午茶份数:" v-if="formData.teaPackage && mode === 'create'">
          <el-input-number
            v-model="formData.packageNum"
            :min="1"
            :max="9999"
            :step="1"
            :precision="0"
            placeholder="请输入下午茶份数"
            style="width: 100%"
          >
          </el-input-number>
        </el-form-item>

        <!-- 下午茶份数调整 - 编辑模式 -->
        <el-form-item label="下午茶份数调整:" v-if="formData.teaPackage && mode === 'edit'">
          <div class="package-num-adjust">
            <el-input-number
              v-model="formData.changePackageNum"
              :min="changePackageNumMin"
              :max="changePackageNumMax"
              :step="1"
              :precision="0"
              placeholder="负数减少，正数增加"
              style="width: 200px;"
            >
            </el-input-number>
            <span style="margin-left: 10px; color: #909399;">
              当前: {{ reservation.packageNum || 0 }} 份
            </span>
            <div style="width: 100%; margin-top: 5px; font-size: 12px; color: #909399;">
              输入负数表示减少，输入正数表示增加，0表示不变
            </div>
          </div>
        </el-form-item>

        <!-- 备注 -->
        <el-form-item label="添加备注:">
          <el-input
            type="textarea"
            v-model="formData.remarks"
            :rows="3"
            maxlength="200"
            show-word-limit
            placeholder="请输入备注信息（可选）"
          >
          </el-input>
        </el-form-item>
      </template>
    </el-form>

    <div slot="footer" class="dialog-footer">
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="confirmLoading">
        {{ mode === "create" ? "新增" : "保存" }}
      </el-button>
    </div>
  </el-dialog>
</template>

<script>
import { checkReservationQualification } from "@/api/sltTaikoo/vicReservation";
import reservationCancelMixin from "./reservationCancelMixin";
import mixins from "./mixins";
import { formValidationMixin } from "@/utils/formValidationUtils";

export default {
  name: "ReservationFormDialog",

  mixins: [reservationCancelMixin, mixins, formValidationMixin],

  props: {
    // 对话框标题
    title: {
      type: String,
      default: ""
    },
    // 控制对话框显示
    visible: {
      type: Boolean,
      default: false
    },
    // 组件模式：create-新建预约, edit-调整预约
    mode: {
      type: String,
      default: "create",
      validator: value => ["create", "edit"].includes(value)
    },
    // 初始表单数据
    initialData: {
      type: Object,
      default: () => ({})
    },
    // 预约数据 - 调整模式使用
    reservation: {
      type: Object,
      default: () => ({})
    },
    // 是否显示餐台选择
    showRestaurantOption: {
      type: Boolean,
      default: false
    },
    // 预约说明内容
    reservationDescription: {
      type: String,
      default: ""
    },
    // 可用的下午茶套餐
    availablePackages: {
      type: Array,
      default: () => []
    }
  },

  data() {
    return {
      canReservation: false,
      // 表单数据
      formData: {
        customer: "",
        type: 1, // 1:提前预约, 2:临时入场
        peopleCount: 1,
        date: "",
        timeSlot: "",
        restaurant: "",
        teaPackage: "", // 下午茶套餐ID
        packageNum: 1, // 下午茶份数
        changePackageNum: 0, // 下午茶份数调整（负数减少，正数增加）
        remarks: ""
      },

      // 原始数据 - 用于跟踪编辑模式下的字段变化
      originalData: {
        date: "",
        timeSlot: "",
        restaurant: ""
      },

      // 表单验证规则
      formRules: {},

      // 加载状态
      searchLoading: false,
      confirmLoading: false,

      // 可选数据
      availableTimeSlots: [],
      availableRestaurants: []
    };
  },

  computed: {
    // 对话框显示状态
    dialogVisible: {
      get() {
        return this.visible;
      },
      set(value) {
        this.$emit("update:visible", value);
      }
    },

    // 对话框标题
    dialogTitle() {
      if (this.title) {
        return this.title;
      }
      return this.mode === "create" ? "新建预约" : "调整预约";
    },

    // 根据预约类型过滤可用日期
    filteredAvailableDates() {
      // 编辑模式直接使用原有的availableDates
      if (this.mode === "edit") {
        return this.availableDates;
      }

      const reservationDays = this.reservationConfig?.reservationDays || 3;
      const dates = [];
      const today = new Date();

      if (this.formData.type === 1) {
        // 提前预约：不可选择当天，从明天开始
        for (let i = 1; i <= reservationDays; i++) {
          const date = new Date(today);
          date.setDate(today.getDate() + i);

          const year = date.getFullYear();
          const month = String(date.getMonth() + 1).padStart(2, "0");
          const day = String(date.getDate()).padStart(2, "0");

          const dateStr = `${year}-${month}-${day}`;
          const labelStr = i === 1 ? `明天 (${month}-${day})` : `${month}月${day}日`;

          dates.push({
            value: dateStr,
            label: labelStr
          });
        }
      } else if (this.formData.type === 2) {
        // 临时入场：只能选择当天
        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, "0");
        const day = String(today.getDate()).padStart(2, "0");

        const dateStr = `${year}-${month}-${day}`;
        const labelStr = `今天 (${month}-${day})`;

        dates.push({
          value: dateStr,
          label: labelStr
        });
      }
 
      return dates;
    },
    
    // 计算属性：下午茶份数调整的最小值（负数最多减少到当前数量）
    changePackageNumMin() {
      if (this.mode !== 'edit' || !this.reservation) {
        return 0;
      }
      const currentPackageNum = this.reservation.packageNum || 0;
      // 最小值为当前数量的负数，即最多只能减少到0
      return -currentPackageNum;
    },
    
    // 计算属性：下午茶份数调整的最大值
    changePackageNumMax() {
      if (this.mode !== 'edit' || !this.reservation) {
        return 9999;
      }
      // 增加模式，最大值为9999
      return 9999;
    }
  },

  watch: {
    // 监听对话框显示状态
    visible(newVal) {
      if (newVal) {
        this.initForm();
      }
    }
  },

  methods: {
    // 初始化表单
    initForm() {
      // 设置表单验证规则
      this.setFormRules();

      if (this.mode === "create") {
        this.resetForm();
      } else if (this.mode === "edit") {
        this.initEditForm(this.reservation);
      }
    },

    // 设置表单验证规则
    setFormRules() {
      const rules = {
      
      };

      // 新建模式的验证规则
      if (this.mode === "create") {
        rules.date = [
          {
            required: true,
            message: this.mode === "create" ? "请选择预约日期" : "请选择调整日期",
            trigger: "change"
          }
        ]
        rules.timeSlot = [{ required: true, message: "请选择预约时段", trigger: "change" }]
        rules.customer = [
          { required: true, message: "请输入手机号或会员卡号", trigger: "blur" },
          {
            pattern: /^1[3-9]\d{9}$|^\d{10,20}$/,
            message: "请输入正确的手机号或会员卡号",
            trigger: "blur"
          }
        ];
        rules.type = [
          { required: true, message: "请选择预约类型", trigger: "change" },
          {
            type: "number",
            message: "预约类型必须为数字",
            trigger: "change"
          }
        ];
        rules.peopleCount = [
          { required: true, message: "请输入预约人数", trigger: "blur" },
          {
            type: "number",
            min: 1,
            max: 20,
            message: "人数必须在1-20之间",
            trigger: "blur"
          }
        ];
      }

      this.formRules = this.mode === "create" ? rules : {};
      // 重置表单校验状态
      this.$nextTick(() => {
        if (this.$refs.reservationForm) {
          this.$refs.reservationForm.clearValidate();
        }
      });
    },

    // 初始化调整表单
    initEditForm(reservation = {}) {
      const { reservationDate, reservationSession, personCount, tableId, remark, packageId, packageNum } = reservation;
      
      // 保存原始数据用于变化检测
      this.originalData = {
        date: reservationDate || "",
        timeSlot: reservationSession || "",
        restaurant: tableId || "",
        personCount,
        remark,
        teaPackage: packageId || "",
        packageNum: packageNum || 1,
        changePackageNum: 0
      };
      
      this.formData = {
        ...this.formData,
        peopleCount: personCount,
        teaPackage: packageId || "",
        packageNum: packageNum || 1,
        changePackageNum: 0,
        // date: reservationDate || "",
        // timeSlot: reservationSession || "",
        // restaurant: tableId || "",
        remarks: remark
      };
      this.generateAvailableDates();
      // this.loadTimeSlots(reservationDate, personCount);
      // this.loadRestaurants(reservationDate, reservationSession, personCount);
    },

    // 从预约数据获取时段
    getTimeSlotFromReservation(reservation) {
      if (!reservation.startTime || !reservation.endTime) return "";

      const startTime = new Date(reservation.startTime);
      const endTime = new Date(reservation.endTime);

      const startHour = startTime.getHours();
      const endHour = endTime.getHours();

      return `${startHour}:00-${endHour}:00`;
    },

    // 重置表单
    resetForm() {
      this.formData = {
        customer: "",
        type: 1, // 1:提前预约, 2:临时入场
        peopleCount: 1,
        date: "",
        timeSlot: "",
        restaurant: "",
        teaPackage: "",
        packageNum: 1,
        changePackageNum: 0, // 下午茶份数调整（负数减少，正数增加）
        remarks: "",
        ...this.initialData
      };

      // 重置表单验证
      this.$nextTick(() => {
        if (this.$refs.reservationForm) {
          this.$refs.reservationForm.clearValidate();
        }
      });
    },

    // 搜索客户
    async handleSearchCustomer() {
      if (!this.formData.customer.trim()) {
        this.$message.warning("请输入手机号或会员卡号");
        return;
      }

      this.searchLoading = true;
      try {
        // 调用预约资格查询接口
        const response = await checkReservationQualification({
          MallID: this.mallId,
          searchKey: this.formData.customer
        });

        if (response.d.bizCode === 1 && response.d.data) {
          const qualificationData = response.d.data;
          // 检查是否有预约资格
          if (qualificationData.canReservation) {
            this.canReservation = true;
          } else {
            this.setFieldError(
              "reservationForm",
              "customer",
              "该客户暂无预约资格，请联系客服或确认会员信息"
            );
          }
        } else {
          // 使用可复用工具设置表单错误
          const errorMessage = response.d.msg || "客户查询失败，请检查手机号或会员卡号";
          this.setFieldError("reservationForm", "customer", errorMessage);
        }
      } catch (error) {
        console.error("搜索客户失败:", error);
        this.$message.error("搜索客户失败，请重试");
      } finally {
        this.searchLoading = false;
      }
    },

    // 关闭对话框
    handleClose() {
      this.resetForm();
      // 完全重置组件状态
      this.resetComponentState();
      // 重置表单验证规则
      this.formRules = {};
      // 清除表单验证状态
      this.$nextTick(() => {
        if (this.$refs.reservationForm) {
          this.$refs.reservationForm.clearValidate();
        }
      });
      this.$emit("close");
    },

    resetComponentState() {
      // 重置所有数据到初始状态
      this.canReservation = false;
      this.searchLoading = false;
      this.confirmLoading = false;
      this.availableTimeSlots = [];
      this.availableRestaurants = [];

      // 清空表单数据
      this.formData = {
        customer: "",
        type: 1,
        peopleCount: 1,
        date: "",
        timeSlot: "",
        restaurant: "",
        teaPackage: "",
        packageNum: 1,
        changePackageNum: 0, // 下午茶份数调整（负数减少，正数增加）
        remarks: ""
      };

      // 重置表单验证规则为空对象，保持数据类型一致
      this.formRules = {};

      // 清除表单验证状态
      this.$nextTick(() => {
        if (this.$refs.reservationForm) {
          this.$refs.reservationForm.clearValidate();
          this.$refs.reservationForm.resetFields();
        }
      });
    },

    // 处理日期变化
    async handleDateChange(selectedDate) {
      // 清空时次选择和餐台选择
      this.formData.timeSlot = "";
      this.formData.restaurant = "";
      this.availableTimeSlots = [];
      this.availableRestaurants = [];

      // 如果选择了日期且有预约人数，则获取可用时次
      if (selectedDate && this.formData.peopleCount) {
        await this.loadTimeSlots();
      }
    },

    // 加载可用时次
    async loadTimeSlots() {
      try {
        if (!this.formData.peopleCount || this.formData.peopleCount <= 0) {
          this.$message.error("请选择预约人数");
          return;
        }
        // 校验必要参数
        if (!this.formData.date) {
          this.$message.error("请选择预约日期");
          return;
        }
        // 调用mixins中的方法获取可用场次
        await this.loadAvailableSessions(this.formData.date, this.formData.peopleCount);

        // 将场次数据映射为时次选项
        this.availableTimeSlots = this.availableSessions.map(session => ({
          value: session.sessionTime,
          label: this.formatSessionInfo(session),
          disabled: !this.isSessionAvailable(session)
        }));
      } catch (error) {
        console.error("加载时次失败:", error);
        this.availableTimeSlots = [];
        // 显示错误提示
        this.$message.error(error.message || "加载时次失败，请稍后重试");
      }
    },

    // 处理时段变化
    async handleTimeSlotChange(selectedTimeSlot) {
      // 清空餐台选择
      this.formData.restaurant = "";
      this.availableRestaurants = [];

      // 如果选择了时段且有日期，则获取可用餐台
      if (selectedTimeSlot && this.formData.date) {
        await this.loadRestaurants();
      }
    },

    // 加载可用餐台
    async loadRestaurants() {
      try {
        if (!this.formData.peopleCount || this.formData.peopleCount <= 0) {
          this.$message.error("请选择预约人数");
          return;
        }
        // 校验必要参数
        if (!this.formData.date) {
          this.$message.error("请选择预约日期");
          return;
        }
        if (!this.formData.timeSlot) {
          this.$message.error("请选择预约场次");
          return;
        }

        // 调用mixins中的方法获取可用餐台
        await this.loadAvailableTables(
          this.formData.date,
          this.formData.timeSlot,
          this.formData.peopleCount,
          this.mode === "edit"
        );

        // 将餐台数据映射为下拉选项
        this.availableRestaurants = this.availableTables.map(table => ({
          value: table.tableId || table.id,
          label: this.formatTableInfo(table),
          disabled: !this.isTableAvailable(table)
        }));
      } catch (error) {
        console.error("加载餐台失败:", error);
        this.availableRestaurants = [];
        // 显示错误提示
        this.$message.error(error.message || "加载餐台失败，请稍后重试");
      }
    },

    // 处理人数变化
    handlePeopleCountChange(newVal) {
      // 清空时次选择和餐台选择
      this.formData.timeSlot = "";
      this.formData.restaurant = "";
      this.availableRestaurants = [];

      // 如果已经选择了日期，重新加载时次
      if (this.formData.date && newVal) {
        this.loadTimeSlots();
      }
    },

    // 处理预约类型变化
    handleTypeChange(newType) {
      // 清空预约日期和相关选择
      this.formData.date = "";
      this.formData.timeSlot = "";
      this.formData.restaurant = "";
      this.availableTimeSlots = [];
      this.availableRestaurants = [];

      // 注意：不需要手动生成日期，computed属性会自动响应formData.type的变化
    },

    // 根据预约类型生成可用日期
    generateAvailableDatesByType(type) {
      const reservationDays = this.reservationConfig?.reservationDays || 3;
      const dates = [];
      const today = new Date();

      if (type === 1) {
        // 提前预约：不可选择当天，从明天开始
        for (let i = 1; i <= reservationDays; i++) {
          const date = new Date(today);
          date.setDate(today.getDate() + i);

          const year = date.getFullYear();
          const month = String(date.getMonth() + 1).padStart(2, "0");
          const day = String(date.getDate()).padStart(2, "0");

          const dateStr = `${year}-${month}-${day}`;
          const labelStr = i === 1 ? `明天 (${month}-${day})` : `${month}月${day}日`;

          dates.push({
            value: dateStr,
            label: labelStr
          });
        }
      } else if (type === 2) {
        // 临时入场：只能选择当天
        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, "0");
        const day = String(today.getDate()).padStart(2, "0");

        const dateStr = `${year}-${month}-${day}`;
        const labelStr = `今天 (${month}-${day})`;

        dates.push({
          value: dateStr,
          label: labelStr
        });
      }

      this.availableDates = dates;
    },

    // 确认保存
    async handleConfirm() {
      // 表单验证
      const isValid = await this.validateForm();
      if (!isValid) {
        return;
      }

      this.confirmLoading = true;
      try {
        if (this.mode === "create") {
          await this.handleCreateReservation();
        } else if (this.mode === "edit") {
          await this.handleAdjustReservation();
        }
      } catch (error) {
        console.error("操作失败:", error);
      } finally {
        this.confirmLoading = false;
      }
    },

    // 处理新建预约
    async handleCreateReservation() {
      try {
        const { createCustomerServiceReservation } = await import("@/api/sltTaikoo/vicReservation");

        // 构造预约参数
        const reservationData = {
          mobile: this.formData.customer,
          reservationDate: this.formData.date,
          tableId: this.formData.restaurant,
          personCount: this.formData.peopleCount,
          reservationSession: this.formData.timeSlot,
          reservationCategory: this.formData.type, // 1:提前预约, 2:临时入场
          packageId: this.formData.teaPackage || null, // 下午茶套餐ID
          packageNum: this.formData.packageNum || 1, // 下午茶份数
          remark: this.formData.remarks || ""
        };
        const response = await createCustomerServiceReservation(reservationData);

        if (response.d.bizCode === 1) {
          this.$message.success("预约创建成功");
          this.$emit("refresh");
          this.handleClose();
        } else {
          this.$message.error(response.d.msg || "预约创建失败");
        }
      } catch (error) {
        console.error("创建预约失败:", error);
        this.$message.error("预约创建失败，请重试");
      }
    },

    // 处理调整预约
    async handleAdjustReservation() {
      try {
        const { adjustReservation } = await import("@/api/sltTaikoo/vicReservation");
 
        // 构造调整参数
        const adjustData = {
          reservationId: this.reservation.id,
          newReservationDate: this.formData.date || this.originalData.date,
          newTableId: this.formData.restaurant || this.originalData.restaurant,
          personCount: this.formData.peopleCount || this.reservation.personCount,
          newReservationSession: this.formData.timeSlot || this.originalData.timeSlot,
          packageId: this.formData.teaPackage || null, // 下午茶套餐ID
          remark: this.formData.remarks || ""
        };

        // 计算调整后的下午茶份数（changePackageNum：负数减少，正数增加，0不变）
        const currentPackageNum = this.reservation.packageNum || 0;
        const changeNum = this.formData.changePackageNum || 0;
        adjustData.packageNum = currentPackageNum + changeNum;
        adjustData.changePackageNum = changeNum; // 传递调整数量（负数减少，正数增加）

        // 如果选择了时段，需要处理时间格式
        if (this.formData.timeSlot) {
          adjustData.reservationTime = this.formData.timeSlot;
        }

        const response = await adjustReservation(adjustData);

        if (response.d.bizCode === 1) {
          this.$message.success("预约调整成功");
          this.$emit("refresh");
          this.handleClose();
        } else {
          this.$message.error(response.d.msg || "预约调整失败");
        }
      } catch (error) {
        console.error("调整预约失败:", error);
        this.$message.error("预约调整失败，请重试");
      }
    },

    // 表单验证
    validateForm() {
      return new Promise(resolve => {
        // 清除之前的错误提示
        this.clearFormErrors();
        
        // 如果是编辑模式，执行自定义校验逻辑
        if (this.mode === 'edit') {
          const customValidationResult = this.performCustomValidation();
          if (!customValidationResult.isValid) {
            this.$message.error("请完善表单信息");
            resolve(false);
            return;
          }
        }
        // 执行基础表单校验
        this.$refs.reservationForm.validate(valid => {
          if (!valid) {
            this.$message.error("请完善表单信息");
          }
          resolve(valid);
        });
      });
    },

    // 执行自定义校验逻辑（编辑模式）
    performCustomValidation() {
      const errors = [];
      
      // 检测日期是否发生变化
      const dateChanged = this.hasFieldChanged('date');
      // 检测时间是否发生变化
      const timeSlotChanged = this.hasFieldChanged('timeSlot');
     
      // 规则1: 编辑时，日期发生变化时才需要校验时间、桌台是否必填
      if (dateChanged) {
        // 如果日期变化了，时间和桌台必须填写
        if (!this.formData.timeSlot) {
          errors.push({
            field: 'timeSlot',
            message: '日期发生变化时，预约时段为必填项'
          });
        }
        if (!this.formData.restaurant) {
          errors.push({
            field: 'restaurant',
            message: '日期发生变化时，餐台为必填项'
          });
        }
      }
      
      // 规则2: 时间发生变化时，才需要校验桌台是否必填
      if (timeSlotChanged && !dateChanged) {
        // 如果只是时间变化了，桌台必须填写
        if (!this.formData.restaurant) {
          errors.push({
            field: 'restaurant',
            message: '时间发生变化时，餐台为必填项'
          });
        }
      }
      
      // 设置错误提示
      if (errors.length > 0) {
        this.setFormErrors(errors);
        return { isValid: false, errors };
      }
      
      return { isValid: true, errors: [] };
    },

    // 检测字段是否发生变化
    hasFieldChanged(fieldName) {
      if (!this.originalData || this.mode !== 'edit') {
        return false;
      }
   
      return (this.originalData[fieldName] !== this.formData[fieldName]) && this.formData[fieldName];
    },

    // 设置表单字段错误
    setFormErrors(errors) {
      this.$nextTick(() => {
        errors.forEach(error => {
          // 使用 Element UI 的 setFieldError 方法设置字段错误
          if (this.$refs.reservationForm) {
            this.$refs.reservationForm.fields.forEach(field => {
              if (field.prop === error.field) {
                field.validateState = 'error';
                field.validateMessage = error.message;
              }
            });
          }
        });
      });
    },

    // 清除表单错误提示
    clearFormErrors() {
      this.$nextTick(() => {
        if (this.$refs.reservationForm) {
          this.$refs.reservationForm.clearValidate();
        }
      });
    },

    // 格式化预约日期显示
    formatReservationDate(dateStr) {
      if (!dateStr) return "未设置";

      try {
        // 如果是标准日期格式，直接格式化
        const date = new Date(dateStr);
        if (!isNaN(date.getTime())) {
          const year = date.getFullYear();
          const month = String(date.getMonth() + 1).padStart(2, "0");
          const day = String(date.getDate()).padStart(2, "0");
          const weekDays = ["周日", "周一", "周二", "周三", "周四", "周五", "周六"];
          const weekDay = weekDays[date.getDay()];
          return `${year}-${month}-${day} (${weekDay})`;
        }

        // 如果是其他格式，尝试直接返回
        return dateStr;
      } catch (error) {
        console.warn("日期格式化失败:", error);
        return dateStr || "未设置";
      }
    }
  }
};
</script>

<style scoped>
.dialog-footer {
  text-align: right;
}

.dialog-footer .el-button {
  margin-left: 10px;
}

/* 下午茶份数调整样式 */
.package-num-adjust {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
}

.reservation-description {
  margin-bottom: 16px;
}

.description-alert {
  background-color: #f4f4f5;
  border: 1px solid #e1e3e9;
}

.description-alert .el-alert__title {
  color: #606266;
  font-size: 14px;
  line-height: 1.5;
  white-space: pre-wrap;
  word-break: break-word;
}

/* 当前预约信息样式 */
.current-reservation-info {
  margin-bottom: 20px;
  border: 1px solid #e1e3e9;
  border-radius: 4px;
  background-color: #fafafa;
}

.current-reservation-info .info-header {
  margin-bottom: 0;
  border-radius: 4px 4px 0 0;
}

.current-reservation-info .info-header .el-alert__title {
  font-weight: 600;
  color: #409eff;
}

.reservation-details {
  padding: 16px 20px;
  background-color: #fff;
  border-radius: 0 0 4px 4px;
}

.detail-row {
  display: flex;
  align-items: center;
  margin-bottom: 12px;
  line-height: 1.5;
}

.detail-row:last-child {
  margin-bottom: 0;
}

.detail-label {
  flex-shrink: 0;
  width: 80px;
  font-weight: 500;
  color: #606266;
  font-size: 14px;
}

.detail-value {
  flex: 1;
  color: #303133;
  font-size: 14px;
  font-weight: 400;
}

/* 下午茶套餐选项样式 */
.tea-package-option {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}

.tea-package-option .package-name {
  flex: 1;
  color: #303133;
  font-size: 14px;
}

.tea-package-option .package-price {
  color: #f56c6c;
  font-weight: 600;
  margin-left: 12px;
}
</style>
