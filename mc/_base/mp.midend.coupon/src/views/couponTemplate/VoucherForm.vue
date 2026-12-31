<template>
  <div class="voucher-form-wrapper">
    <el-card shadow="never">
      <!-- 步骤条-->
      <el-steps :active="currentStep" align-center class="form-steps">
        <el-step title="基础信息" />
        <el-step title="使用规则" />
      </el-steps>

      <!-- Step 1: 基础信息 -->
      <el-form
        v-show="currentStep === 0"
        ref="step1Ref"
        :model="form"
        :rules="isView ? undefined : step1Rules"
        label-width="140px"
        class="voucher-form"
        @submit.prevent
      >
        <!-- 券模板编号-->
        <el-form-item label="券模板编号">
          <el-input
            v-if="!isEdit && !isView"
            v-model="form.voucherCode"
            disabled
            placeholder="创建后自动生成"
          />
          <span v-else>{{ props.voucherCode }}</span>
        </el-form-item>

        <!-- * 券名称（标题）-->
        <el-form-item label="券名称（标题）" prop="name">
          <el-input
            v-model="form.name"
            :disabled="fieldDisabled('name')"
            maxlength="20"
            show-word-limit
            placeholder="请输入券名称"
          />
        </el-form-item>

        <!-- 副标题-->
        <el-form-item label="副标题">
          <el-input
            v-model="form.subTitle"
            :disabled="isView"
            maxlength="18"
            show-word-limit
            placeholder="18个汉字以内"
          />
        </el-form-item>

        <!-- 单张成本（元）-->
        <el-form-item label="单张成本">
          <el-input
            v-model="form.unitCost"
            :disabled="isView"
            placeholder="请输入单张成本"
            class="number-input"
            @input="form.unitCost = formatDecimal(form.unitCost)"
          >
            <template #append>¥</template>
          </el-input>
        </el-form-item>

        <!-- 单张补贴（元）题停车券隐藏-->
        <el-form-item v-if="props.voucherType !== 5" label="单张补贴">
          <el-input
            v-model="form.unitSubsidy"
            :disabled="isView"
            placeholder="请输入单张补贴"
            class="number-input"
            @input="form.unitSubsidy = formatDecimal(form.unitSubsidy)"
          >
            <template #append>¥</template>
          </el-input>
        </el-form-item>

        <!-- * 减免金额 — 兑换券/入场券为文本输入，优惠券/停车券隐藏 -->
        <el-form-item
          v-if="props.voucherType !== 4 && props.voucherType !== 5"
          :label="discountLabel"
          prop="discountAmount"
        >
          <el-input
            v-if="props.voucherType === 3 || props.voucherType === 7"
            v-model="form.discountAmount"
            :disabled="isView"
            type="textarea"
            :rows="3"
            :maxlength="props.voucherType === 7 ? 400 : 300"
            show-word-limit
            :placeholder="props.voucherType === 3 ? '请输入兑换说明' : '请输入入场说明'"
          />
          <el-input
            v-else
            v-model="form.discountAmount"
            :disabled="isView"
            placeholder="请输入金额"
            class="number-input"
            @input="form.discountAmount = formatDecimal(form.discountAmount)"
          >
            <template #append>{{ discountUnit }}</template>
          </el-input>
        </el-form-item>

        <!-- * 优惠说明 题仅优惠券显示 -->
        <el-form-item v-if="props.voucherType === 4" label="优惠说明" prop="discountAmount">
          <el-input
            v-model="form.discountAmount"
            :disabled="isView"
            type="textarea"
            :rows="3"
            maxlength="300"
            show-word-limit
            placeholder="请输入优惠说明"
          />
        </el-form-item>

        <!-- * 优惠内容 题仅停车券显示 -->
        <el-form-item v-if="props.voucherType === 5" label="优惠内容" prop="parkingBenefitType">
          <el-radio-group v-model="form.parkingBenefitType" :disabled="isView">
            <el-radio value="fee">抵消停车费</el-radio>
            <el-radio value="duration">抵消停车时长</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item
          v-if="props.voucherType === 5 && form.parkingBenefitType === 'fee'"
          label="抵消金额"
          prop="parkingBenefitValue"
        >
          <el-input
            v-model="form.parkingBenefitValue"
            :disabled="isView"
            placeholder="请输入金额"
            class="number-input"
            @input="form.parkingBenefitValue = formatDecimal(form.parkingBenefitValue)"
          >
            <template #append>¥</template>
          </el-input>
        </el-form-item>
        <el-form-item
          v-if="props.voucherType === 5 && form.parkingBenefitType === 'duration'"
          label="抵消时长"
          prop="parkingBenefitValue"
        >
          <el-input
            v-model="form.parkingBenefitValue"
            :disabled="isView"
            placeholder="请输入分钟数"
            class="number-input"
            @input="form.parkingBenefitValue = formatInteger(form.parkingBenefitValue)"
          >
            <template #append>分钟</template>
          </el-input>
        </el-form-item>

        <!-- 抵扣条件（元）— 兑换券、优惠券、停车券、入场券不显示 -->
        <el-form-item
          v-if="
            props.voucherType !== 3 &&
            props.voucherType !== 4 &&
            props.voucherType !== 5 &&
            props.voucherType !== 7
          "
          label="抵扣条件"
        >
          <el-input
            v-model="form.conditionAmount"
            :disabled="isView"
            placeholder="消费满多少可用，不填默认任意金额可用"
            class="number-input"
            @input="form.conditionAmount = formatDecimal(form.conditionAmount)"
          >
            <template #append>¥</template>
          </el-input>
        </el-form-item>

        <!-- 券转赠-->
        <el-form-item v-if="visibility.isDonation" label="券转赠">
          <el-checkbox v-model="form.transferEnabled" :disabled="isView" label="开启" />
        </el-form-item>

        <!-- 可转赠次数-->
        <el-form-item v-if="visibility.isDonation && form.transferEnabled" label="可转赠次数">
          <el-input
            v-model="form.transferCount"
            :disabled="isView"
            placeholder="请输入可转赠次数"
            class="number-input"
            @input="form.transferCount = formatInteger(form.transferCount)"
          />
        </el-form-item>

        <!-- * 创建方-->
        <el-form-item label="创建方" prop="creator">
          <jd-project-selector
            valueField="id"
            :key="'creator-' + orgBindKey"
            ref="creatorSelectorRef"
            v-model="creatorId"
            v-model:visible="creatorSelectorVisible"
            selector-type="project"
            select-mode="single"
            show-trigger
            triggerWidth="100%"
            :disabled="isView"
            placeholder="请选择创建方"
            @confirm="handleCreatorConfirm"
            @cancel="creatorSelectorVisible = false"
          />
        </el-form-item>
        <!-- * 券可发放方-->
        <el-form-item label="券可发放方" prop="issuer">
          <jd-project-selector
            valueField="id"
            :key="'issuer-' + orgBindKey"
            ref="issuerSelectorRef"
            v-model:modelValueList="issuerIds"
            v-model:visible="issuerSelectorVisible"
            selector-type="organization"
            select-mode="multiple"
            show-trigger
            triggerWidth="100%"
            :disabled="isView"
            placeholder="请选择券可发放方"
            @confirm="handleIssuerConfirm"
            @cancel="issuerSelectorVisible = false"
          />
        </el-form-item>

        <!-- * 券可核销方-->
        <el-form-item label="券可核销方" prop="verifier">
          <jd-project-selector
            valueField="id"
            :key="'verifier-' + orgBindKey"
            ref="verifierSelectorRef"
            v-model:modelValueList="verifierIds"
            v-model:visible="verifierSelectorVisible"
            selector-type="organization"
            select-mode="multiple"
            show-trigger
            triggerWidth="100%"
            :disabled="isView"
            placeholder="请选择券可核销方"
            @confirm="handleVerifierConfirm"
            @cancel="verifierSelectorVisible = false"
          />
        </el-form-item>

        <!-- Step 1 操作按钮 -->
        <div class="form-actions">
          <template v-if="isView">
            <el-button type="primary" @click="currentStep = 1">下一步</el-button>
            <el-button @click="emit('cancel')">返回</el-button>
          </template>
          <template v-else>
            <el-button @click="emit('cancel')">返回</el-button>
            <el-button type="primary" @click="handleNextStep">下一步</el-button>
          </template>
        </div>
      </el-form>

      <!-- Step 2: 使用规则 -->
      <el-form
        v-show="currentStep === 1"
        ref="step2Ref"
        :model="form"
        :rules="isView ? undefined : step2Rules"
        label-width="140px"
        class="voucher-form"
        @submit.prevent
      >
        <!-- 是否使用第三方券码-->
        <el-form-item label="是否使用第三方券码">
          <el-checkbox
            v-model="form.thirdPartyCodeEnabled"
            :disabled="fieldDisabled('isThirdVCode')"
            label="开启"
          />
          <div class="form-item-tip">开启后券码将由第三方平台生成，本平台不维护券码库存</div>
        </el-form-item>

        <template v-if="form.thirdPartyCodeEnabled">
          <!-- 三方名-->
          <el-form-item label="三方名" prop="thirdPartyName">
            <el-input
              v-model="form.thirdPartyName"
              :disabled="isView"
              placeholder="请输入三方名称"
            />
          </el-form-item>

          <!-- 三方券模板编号-->
          <el-form-item label="三方券模板编号" prop="thirdPartyTemplateId">
            <el-input
              v-model="form.thirdPartyTemplateId"
              :disabled="isView"
              placeholder="请输入三方券模板编号"
            />
          </el-form-item>

          <!-- 三方券自定义参数 -->
          <el-form-item label="三方券自定义参数">
            <el-input
              v-model="form.thirdPartyCustomParams"
              :disabled="isView"
              placeholder="请输入三方券自定义参数"
            />
          </el-form-item>
        </template>

        <!-- * 库存（第三方券码时隐藏） -->
        <el-form-item v-if="!form.thirdPartyCodeEnabled" label="库存" prop="stock">
          <el-input
            v-model="form.stock"
            :disabled="fieldDisabled('storeCount')"
            placeholder="请输入库存"
            class="number-input"
            @input="form.stock = formatInteger(form.stock)"
          />
        </el-form-item>

        <!-- * 券模板有效期 -->
        <el-form-item label="券模板有效期" prop="templateStart">
          <el-date-picker
            v-model="form.templateStart"
            :disabled="isView"
            type="datetime"
            placeholder="开始时间"
            value-format="YYYY-MM-DD HH:mm:ss"
            class="datetime-input"
          />
          <span class="time-sep">至</span>
          <el-date-picker
            v-model="form.templateEnd"
            :disabled="isView"
            type="datetime"
            placeholder="结束时间"
            value-format="YYYY-MM-DD HH:mm:ss"
            class="datetime-input"
          />
        </el-form-item>

        <!-- * 券码有效期-->
        <template v-if="visibility.indateType">
          <el-form-item label="券码有效期" prop="validityMode">
            <el-radio-group v-model="form.validityMode" :disabled="isView">
              <el-radio :value="2">固定时间</el-radio>
              <el-radio :value="3">发放后按区间生效</el-radio>
              <el-radio :value="4">发放后立即生效</el-radio>
            </el-radio-group>
          </el-form-item>

          <!-- 固定时间子表 -->
          <template v-if="form.validityMode === 2">
            <el-form-item label="生效日期">
              <el-date-picker
                v-model="form.fixedStartDate"
                :disabled="isView"
                type="datetime"
                placeholder="生效开始时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                class="datetime-input"
              />
              <span class="time-sep">至</span>
              <el-date-picker
                v-model="form.fixedEndDate"
                :disabled="isView"
                type="datetime"
                placeholder="生效结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                class="datetime-input"
              />
            </el-form-item>
          </template>

          <!-- 发放后按区间生效子表 -->
          <template v-if="form.validityMode === 3">
            <el-form-item label="开始生效">
              <el-select
                v-model="form.afterReceiveStartDay"
                :disabled="isView"
                placeholder="选择天数"
                class="day-select"
              >
                <el-option
                  v-for="opt in START_DAY_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
              <el-time-picker
                v-model="form.afterReceiveStartTime"
                :disabled="isView"
                placeholder="开始时间"
                format="HH:mm"
                value-format="HH:mm"
                class="time-input"
              />
            </el-form-item>
            <el-form-item label="结束生效">
              <el-select
                v-model="form.afterReceiveEndDay"
                :disabled="isView"
                placeholder="选择天数"
                class="day-select"
              >
                <el-option
                  v-for="opt in END_DAY_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
              <el-time-picker
                v-model="form.afterReceiveEndTime"
                :disabled="isView"
                placeholder="结束时间"
                format="HH:mm"
                value-format="HH:mm"
                class="time-input"
              />
            </el-form-item>
          </template>

          <!-- 发放后立即生效子表-->
          <template v-if="form.validityMode === 4">
            <el-form-item label="生效周期">
              <el-select
                v-model="form.afterReceiveCycleUnit"
                :disabled="isView"
                placeholder="选择周期"
                class="day-select"
              >
                <el-option
                  v-for="opt in CYCLE_UNIT_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
          </template>
        </template>

        <!-- * 可用时段 -->
        <template v-if="visibility.timeSlot">
          <el-form-item label="可用时段">
            <el-checkbox-group v-model="form.availableWeekdays" :disabled="isView">
              <el-checkbox v-for="opt in WEEKDAY_OPTIONS" :key="opt.value" :value="opt.value">
                {{ opt.label }}
              </el-checkbox>
            </el-checkbox-group>
          </el-form-item>

          <el-form-item label="时段限制">
            <el-checkbox
              v-model="form.enableDailyTimeSlots"
              :disabled="isView"
              label="启用时段限制"
            />
          </el-form-item>

          <template v-if="form.enableDailyTimeSlots">
            <el-form-item label="添加时段">
              <div v-for="(slot, idx) in form.dailyTimeSlots" :key="slot.id" class="time-slot-row">
                <el-time-picker
                  v-model="slot.start"
                  :disabled="isView"
                  placeholder="开始时间"
                  format="HH:mm"
                  value-format="HH:mm"
                />
                <span class="time-sep">至</span>
                <el-time-picker
                  v-model="slot.end"
                  :disabled="isView"
                  placeholder="结束时间"
                  format="HH:mm"
                  value-format="HH:mm"
                />
                <el-button v-if="!isView" type="danger" link @click="removeTimeSlot(idx)"
                  >删除</el-button
                >
              </div>
              <el-button v-if="!isView" type="primary" link @click="addTimeSlot"
                >+ 添加时段</el-button
              >
            </el-form-item>
          </template>
        </template>

        <!-- * 券码展示 -->
        <el-form-item label="券码展示" prop="codeDisplayMode">
          <el-radio-group
            v-model="form.codeDisplayMode"
            :disabled="isView"
            class="code-display-group"
          >
            <div
              v-for="opt in CODE_DISPLAY_MODE_OPTIONS"
              :key="opt.value"
              class="code-display-option"
            >
              <el-radio :value="opt.value">{{ opt.label }}</el-radio>
              <img
                v-if="opt.icon === 'qrcode'"
                src="/QRCode.png"
                alt="二维码"
                class="code-display-img"
              />
              <img
                v-else-if="opt.icon === 'barcode'"
                src="/BarCode.png"
                alt="条形码"
                class="code-display-img"
              />
              <div v-else class="code-display-placeholder" />
            </div>
          </el-radio-group>
        </el-form-item>

        <!-- * 券适用业务 -->
        <el-form-item label="券适用业务" prop="issueBiz">
          <el-checkbox
            v-model="form.issueBizAll"
            :disabled="isView"
            label="全部业务"
            @change="(val: string | number | boolean) => handleIssueBizAllChange(!!val)"
          />
          <el-checkbox-group v-model="form.issueBiz" :disabled="isView">
            <el-checkbox v-for="opt in ISSUE_BIZ_OPTIONS" :key="opt.value" :value="opt.value">
              {{ opt.label }}
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- * 可核销业务 -->
        <el-form-item label="可核销业务" prop="verifyBiz">
          <el-checkbox-group v-model="form.verifyBiz" :disabled="isView">
            <el-checkbox v-for="opt in VERIFY_BIZ_OPTIONS" :key="opt.value" :value="opt.value">
              {{ opt.label }}
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- * 使用须知 -->
        <el-form-item label="使用须知" prop="usageRule">
          <div v-if="isView" class="rich-text-readonly" v-html="form.usageRule" />
          <div v-else class="usage-rule-editor">
            <jd-rich-text
              ref="usageRuleEditorRef"
              v-model="form.usageRule"
              :height="400"
              :rows="40"
              tools="simple"
              placeholder="请输入使用须知"
            />
          </div>
        </el-form-item>

        <!-- 核销方应用配置（仅编辑且 canApplyAll）-->
        <el-form-item v-if="isEdit && canApplyAll" label="核销方应用配置">
          <el-switch v-model="form.applyToAll" />
          <span class="form-item-tip inline-tip">
            将本次核销方修改的配置，应用至所有已发出的券
          </span>
        </el-form-item>

        <!-- 券消息提醒设置-->
        <el-form-item v-if="visibility.isExpireMsg" label="券消息提醒设置">
          <el-switch v-model="form.messageReminderEnabled" :disabled="isView" />
        </el-form-item>
        <template v-if="visibility.isExpireMsg && form.messageReminderEnabled">
          <el-form-item label="提醒天数">
            <span>到期前</span>
            <el-input
              v-model="form.expirationReminderDaysBefore"
              :disabled="isView"
              placeholder="天数"
              class="distance-input"
              @input="
                form.expirationReminderDaysBefore = formatInteger(form.expirationReminderDaysBefore)
              "
            />
            <span>天提醒</span>
          </el-form-item>
          <el-form-item label="提醒时间">
            <el-time-picker
              v-model="form.expirationReminderTime"
              :disabled="isView"
              placeholder="提醒时间"
              format="HH:mm"
              value-format="HH:mm"
            />
          </el-form-item>
        </template>

        <!-- Step 2 操作按钮 -->
        <div class="form-actions">
          <template v-if="isView">
            <el-button @click="currentStep = 0">上一步</el-button>
            <el-button @click="emit('cancel')">返回</el-button>
          </template>
          <template v-else>
            <el-button @click="emit('cancel')">返回</el-button>
            <el-button @click="currentStep = 0">上一步</el-button>
            <el-button type="primary" :loading="submitting" @click="handleSubmit">
              {{ isEdit ? '保存' : '提交' }}
            </el-button>
          </template>
        </div>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
  import type { FormInstance, FormRules } from 'element-plus';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import type { VoucherFormData, VoucherType } from './types';

  const JdRichText = defineAsyncComponent(() => import('remoteApp/JDRichText'));
  import {
    DISCOUNT_AMOUNT_LABEL,
    START_DAY_OPTIONS,
    END_DAY_OPTIONS,
    CYCLE_UNIT_OPTIONS,
    WEEKDAY_OPTIONS,
    CODE_DISPLAY_MODE_OPTIONS,
    ISSUE_BIZ_OPTIONS,
    VERIFY_BIZ_OPTIONS,
    FIELD_VISIBILITY,
    EDIT_LOCKED_FIELDS,
  } from './constants';
  type FormMode = 'create' | 'edit' | 'view';

  const props = defineProps<{
    mode: FormMode;
    voucherType: VoucherType;
    voucherCode?: string;
  }>();

  const emit = defineEmits<{
    submitted: [];
    cancel: [];
  }>();

  const isEdit = computed(() => props.mode === 'edit');
  const isView = computed(() => props.mode === 'view');

  defineOptions({ name: 'VoucherForm' });

  /** 字段可见性*/
  const visibility = computed(() => FIELD_VISIBILITY[props.voucherType] ?? FIELD_VISIBILITY[1]);

  /** 减免金额标签（按券类型变化） */
  const discountLabel = computed(() => DISCOUNT_AMOUNT_LABEL[props.voucherType]);
  const discountUnit = computed(() => {
    if (props.voucherType === 2) return '元';
    return '元';
  });

  /** 字段是否禁用 */
  function fieldDisabled(field: string): boolean {
    if (isView.value) return true;
    if (isEdit.value && (EDIT_LOCKED_FIELDS as readonly string[]).includes(field)) return true;
    return false;
  }

  /** 限制只能输入非负整数 */
  function formatInteger(val: string): string {
    return val.replace(/[^\d]/g, '');
  }

  /** 限制只能输入非负数字，小数最多2位 */
  function formatDecimal(val: string): string {
    // 先去掉非法字符，只保留数字和第一个小数点
    let v = val.replace(/[^\d.]/g, '');
    // 只保留第一个小数点
    const dotIdx = v.indexOf('.');
    if (dotIdx !== -1) {
      v = v.slice(0, dotIdx + 1) + v.slice(dotIdx + 1).replace(/\./g, '');
    }
    // 小数最多2位
    const match = v.match(/^(\d+\.\d{0,2}|\d+\.?)/);
    return match ? match[0] : '';
  }

  /** 表单初始值*/
  function createEmptyForm(): VoucherFormData {
    return {
      voucherCode: '',
      name: '',
      subTitle: '',
      unitCost: '',
      unitSubsidy: '',
      discountAmount: '',
      conditionAmount: '',
      parkingBenefitType: props.voucherType === 5 ? 'fee' : '',
      parkingBenefitValue: '',
      transferEnabled: false,
      transferCount: '',
      creator: 0,
      issuer: [],
      verifier: [],
      thirdPartyCodeEnabled: false,
      thirdPartyTemplateId: '',
      thirdPartyName: '',
      thirdPartyCustomParams: '',
      stock: '',
      templateStart: '',
      templateEnd: '',
      validityMode: 2,
      fixedStartDate: '',
      fixedEndDate: '',
      afterReceiveStartDay: 0,
      afterReceiveStartTime: '',
      afterReceiveEndDay: 1,
      afterReceiveEndTime: '',
      afterReceiveCycleUnit: 1,
      enableDailyTimeSlots: false,
      availableWeekdays: [1, 2, 3, 4, 5, 6, 7],
      dailyTimeSlots: [],
      codeDisplayMode: 1,
      ctaEnabled: false,
      ctaName: '',
      ctaType: 1,
      ctaSystemPage: '',
      ctaCustomUrl: '',
      ctaMiniAppId: '',
      ctaMiniPath: '',
      ctaMiniExtraData: '',
      issueBizAll: false,
      issueBiz: [],
      verifyBiz: [],
      usageRule: '',
      usageScopeEnabled: false,
      usageScopeDistance: '',
      messageReminderEnabled: false,
      expirationReminderDaysBefore: '',
      expirationReminderTime: '',
      applyToAll: false,
    };
  }

  const step1Ref = ref<FormInstance>();
  const step2Ref = ref<FormInstance>();
  const form = reactive<VoucherFormData>(createEmptyForm());
  const usageRuleEditorRef = ref<InstanceType<typeof JdRichText>>();
  const creatorSelectorRef = ref();
  const issuerSelectorRef = ref();
  const verifierSelectorRef = ref();
  const creatorSelectorVisible = ref(false);
  const issuerSelectorVisible = ref(false);
  const verifierSelectorVisible = ref(false);
  const loadedCreatorOrgs = ref<import('./types').CardVoucherRuleOrgDTO[]>([]);
  const loadedOrgSendList = ref<import('./types').CardVoucherRuleOrgDTO[]>([]);
  const loadedOrgVerifyList = ref<import('./types').CardVoucherRuleOrgDTO[]>([]);
  /** 回填完成后递增，强制选择器带着已赋值的 ID 重新挂载反显 */
  const orgBindKey = ref(0);
  const submitting = ref(false);
  const currentStep = ref(0);

  /** 编辑接口：是否允许展示核销方应用配置 */
  const canApplyAll = ref(false);

  /** 与 channel/putIn/Edit 一致：用 computed 包一层给选择器 v-model */
  const creatorId = computed({
    get: () => form.creator || 0,
    set: (val: number) => {
      form.creator = val || 0;
    },
  });
  const issuerIds = computed({
    get: () => form.issuer,
    set: (val: number[]) => {
      form.issuer = val?.length ? val : [];
    },
  });
  const verifierIds = computed({
    get: () => form.verifier,
    set: (val: number[]) => {
      form.verifier = val?.length ? val : [];
    },
  });

  type SelectorConfirmItem = {
    code?: number;
    id?: number;
    name?: string;
    type?: number;
    parentId?: number;
    relatedId?: string;
  };

  /** 与 channel 一致：confirm 回调用 item.code 赋值 */
  function pickConfirmIds(selectedList?: SelectorConfirmItem[]): number[] {
    if (!selectedList?.length) return [];
    return selectedList.map(item => Number(item.code ?? item.id) || 0).filter(id => id > 0);
  }

  function handleCreatorConfirm(selectedList?: SelectorConfirmItem[]) {
    const ids = pickConfirmIds(selectedList);
    if (selectedList) {
      loadedCreatorOrgs.value = collectSelectorOrgs(selectedList);
      form.creator = ids[0] ?? 0;
    }
    creatorSelectorVisible.value = false;
  }

  function handleIssuerConfirm(selectedList?: SelectorConfirmItem[]) {
    if (selectedList) {
      loadedOrgSendList.value = collectSelectorOrgs(selectedList);
      form.issuer = pickConfirmIds(selectedList);
    }
    issuerSelectorVisible.value = false;
  }

  function handleVerifierConfirm(selectedList?: SelectorConfirmItem[]) {
    if (selectedList) {
      loadedOrgVerifyList.value = collectSelectorOrgs(selectedList);
      form.verifier = pickConfirmIds(selectedList);
    }
    verifierSelectorVisible.value = false;
  }

  function syncSelectorOrgs() {
    const creator = collectSelectorOrgs(
      creatorSelectorRef.value?.confirmedItems,
      loadedCreatorOrgs.value
    );
    if (creator.length) loadedCreatorOrgs.value = creator;
    const send = collectSelectorOrgs(
      issuerSelectorRef.value?.confirmedItems,
      loadedOrgSendList.value
    );
    if (send.length) loadedOrgSendList.value = send;
    const verify = collectSelectorOrgs(
      verifierSelectorRef.value?.confirmedItems,
      loadedOrgVerifyList.value
    );
    if (verify.length) loadedOrgVerifyList.value = verify;
  }

  function getSubmitOrgLists() {
    syncSelectorOrgs();
    return {
      creator: resolveOrgList(
        form.creator ? [form.creator] : [],
        creatorSelectorRef.value?.confirmedItems,
        loadedCreatorOrgs.value
      ),
      send: resolveOrgList(
        form.issuer,
        issuerSelectorRef.value?.confirmedItems,
        loadedOrgSendList.value
      ),
      verify: resolveOrgList(
        form.verifier,
        verifierSelectorRef.value?.confirmedItems,
        loadedOrgVerifyList.value
      ),
    };
  }

  /** 开启第三方券码时，库存置 0 */
  watch(
    () => form.thirdPartyCodeEnabled,
    val => {
      if (val) form.stock = '0';
    }
  );

  /** Step 1 校验规则 */
  const step1Rules = reactive<FormRules<VoucherFormData>>({
    name: [{ required: true, message: '请输入券名称', trigger: 'blur' }],
    creator: [{ required: true, message: '请选择创建方', trigger: 'change' }],
    issuer: [{ type: 'array', required: true, message: '请选择券可发放方', trigger: 'change' }],
    verifier: [{ type: 'array', required: true, message: '请选择券可核销方', trigger: 'change' }],
    discountAmount: [
      {
        required: true,
        message:
          props.voucherType === 3
            ? '请输入兑换说明'
            : props.voucherType === 4
              ? '请输入优惠说明'
              : props.voucherType === 7
                ? '请输入入场说明'
                : '请输入减免金额',
        trigger: 'blur',
      },
    ],
    parkingBenefitType: [{ required: true, message: '请选择优惠内容', trigger: 'change' }],
    parkingBenefitValue: [{ required: true, message: '请输入优惠内容值', trigger: 'blur' }],
  });

  /** Step 2 校验规则 */
  const step2Rules = reactive<FormRules<VoucherFormData>>({
    stock: [{ required: true, message: '请输入库存', trigger: 'blur' }],
    templateStart: [{ required: true, message: '请选择券模板有效期开始日期', trigger: 'change' }],
    templateEnd: [{ required: true, message: '请选择券模板有效期结束日期', trigger: 'change' }],
    validityMode: [{ required: true, message: '请选择券码有效期类型', trigger: 'change' }],
    codeDisplayMode: [{ required: true, message: '请选择券码展示方式', trigger: 'change' }],
    issueBiz: [{ type: 'array', required: true, message: '请选择券适用业务', trigger: 'change' }],
    verifyBiz: [{ type: 'array', required: true, message: '请选择可核销业务', trigger: 'change' }],
    usageRule: [{ required: true, message: '请输入使用须知', trigger: 'change' }],
  });

  /** 券适用业务全选联动*/
  function handleIssueBizAllChange(val: boolean) {
    if (val) {
      form.issueBiz = ISSUE_BIZ_OPTIONS.map(o => o.value);
    } else {
      form.issueBiz = [];
    }
  }

  /** 单个选项变化时同步全选状态*/
  watch(
    () => form.issueBiz,
    val => {
      const allValues = ISSUE_BIZ_OPTIONS.map(o => o.value);
      form.issueBizAll = val.length === allValues.length;
    },
    { deep: true }
  );

  /** 添加时段 */
  /** 启用时段限制时自动添加一个时段行 */
  watch(
    () => form.enableDailyTimeSlots,
    val => {
      if (val && form.dailyTimeSlots.length === 0) addTimeSlot();
      if (!val) form.dailyTimeSlots.splice(0);
    }
  );

  function addTimeSlot() {
    form.dailyTimeSlots.push({ id: Date.now().toString(), start: '', end: '' });
  }

  /** 删除时段 */
  function removeTimeSlot(idx: number) {
    form.dailyTimeSlots.splice(idx, 1);
  }

  /** Step 1 / Step 2 */
  async function handleNextStep() {
    const valid = await step1Ref.value?.validate().catch(() => false);
    if (!valid) return;
    syncSelectorOrgs();
    currentStep.value = 1;
  }

  /** 加载编辑/查看数据（与 channel/putIn/Edit 一样：一次写好绑定 ID，选择器 watch 反显） */
  async function loadEditData() {
    if (!props.voucherCode) return;
    try {
      if (isView.value) {
        const dto = await getVoucherDetail(props.voucherCode);
        applyOrgFormData(apiToForm(dto), {
          createNodeId: dto.createNodeId,
          createNodeName: dto.createNodeName,
          createNodeType: dto.createNodeType,
          orgSendList: dto.orgSendList,
          orgVerifyList: dto.orgVerifyList,
        });
      } else {
        const res = await getEditData(props.voucherCode);
        applyOrgFormData(apiToForm(res), res);
        canApplyAll.value = res.canApplyAll === true;
        form.applyToAll = canApplyAll.value ? (res.applyToAll ?? false) : false;
      }
    } catch (e) {
      console.error('[loadEditData] error:', e);
      ElMessage.error(e instanceof Error ? e.message : '获取数据失败');
    }
  }

  function applyOrgFormData(
    formFromApi: VoucherFormData,
    source: {
      createNodeId?: number;
      createNodeName?: string;
      createNodeType?: number;
      orgSendList?: import('./types').CardVoucherRuleOrgDTO[];
      orgVerifyList?: import('./types').CardVoucherRuleOrgDTO[];
    }
  ) {
    const sendOrgs = pickSelectedOrgs(source.orgSendList);
    const verifyOrgs = pickSelectedOrgs(source.orgVerifyList);
    const creatorNodeId = Number(source.createNodeId) || 0;
    const creatorOrgs = pickSelectedOrgs(
      creatorNodeId
        ? {
            nodeId: creatorNodeId,
            nodeName: source.createNodeName,
            nodeType: source.createNodeType,
            selected: true,
          }
        : undefined
    );

    loadedOrgSendList.value = sendOrgs;
    loadedOrgVerifyList.value = verifyOrgs;
    loadedCreatorOrgs.value = creatorOrgs;

    // apiToForm 后 issuer/verifier 恒为空数组，先回填其它字段，再显式写三个绑定值
    form.voucherCode = props.voucherCode || formFromApi.voucherCode;
    Object.assign(form, {
      ...formFromApi,
      voucherCode: props.voucherCode || formFromApi.voucherCode,
      creator: creatorNodeId || creatorOrgs[0]?.nodeId || 0,
      issuer: sendOrgs.map(o => o.nodeId),
      verifier: verifyOrgs.map(o => o.nodeId),
    });

    // creatorId/issuerIds/verifierIds 是 computed，读的就是上面这三个字段
    orgBindKey.value += 1;
  }

  /** 提交 */
  async function handleSubmit() {
    // 富文本v-model 仅在失焦时同步，提交前主动取最新 HTML
    const editor = usageRuleEditorRef.value as { getHtml?: () => string } | undefined;
    if (typeof editor?.getHtml === 'function') {
      form.usageRule = editor.getHtml();
    }

    const valid = await step2Ref.value?.validate().catch(() => false);
    if (!valid) return;

    // 第三方券码模式下库存非必填
    if (!form.thirdPartyCodeEnabled && !form.stock) {
      ElMessage.warning('请输入库存');
      return;
    }

    submitting.value = true;
    try {
      const { creator, send, verify } = getSubmitOrgLists();
      const apiData = formToApi(form, props.voucherType, [...creator, ...send, ...verify]);
      apiData.orgSendList = send;
      apiData.orgVerifyList = verify;
      if (creator[0]) {
        apiData.createNodeId = creator[0].nodeId;
        apiData.createNodeType = creator[0].nodeType;
        apiData.createNodeName = creator[0].nodeName;
      }
      if (isEdit.value) {
        await modifyVoucher(apiData);
        ElMessage.success('保存成功');
      } else {
        await addVoucher(apiData);
        ElMessage.success('创建成功');
      }
      emit('submitted');
    } catch (e) {
      ElMessage.error(e instanceof Error ? e.message : isEdit.value ? '保存失败' : '创建失败');
    } finally {
      submitting.value = false;
    }
  }

  onMounted(loadEditData);
</script>

<style scoped lang="less">
  .voucher-form-wrapper {
    padding: 16px;

    .form-steps {
      margin-bottom: 24px;
    }

    .voucher-form {
      max-width: 720px;

      .w-full {
        width: 100%;
      }

      .number-input {
        width: 200px;
      }

      .datetime-input {
        width: 220px;
      }

      .day-select {
        width: 120px;
      }

      .time-sep {
        margin: 0 8px;
        color: #909399;
      }

      .distance-input {
        width: 80px;
        margin: 0 4px;
      }

      .code-display-group {
        display: flex;
        flex-wrap: wrap;
        gap: 16px;

        .code-display-option {
          display: flex;
          flex-direction: column;
          align-items: flex-start;
          gap: 6px;

          .code-display-img {
            width: 60px;
            height: 60px;
            object-fit: contain;
          }

          .code-display-placeholder {
            width: 60px;
            height: 60px;
          }
        }
      }

      .time-slot-row {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-bottom: 8px;
      }

      .form-item-tip {
        font-size: 12px;
        color: #909399;
        margin-top: 4px;
        line-height: 1.4;

        &.inline-tip {
          margin-top: 0;
          margin-left: 8px;
        }
      }
    }

    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 12px;
      margin-top: 24px;
      padding-top: 16px;
      border-top: 1px solid #ebeef5;
    }

    .rich-text-readonly {
      padding: 8px 12px;
      border: 1px solid var(--el-border-color);
      border-radius: 4px;
      background: var(--el-fill-color-blank);
      min-height: 80px;
      width: 100%;
      line-height: 1.6;
      word-break: break-word;
    }
  }
</style>

<style lang="less">
  .usage-rule-editor {
    width: 100%;
    height: 430px;
    margin-bottom: 20px;
    position: relative;

    // 穿透MF 远程组件所有可能的容器/iframe/textarea
    div,
    iframe,
    textarea,
    .xhEditor,
    .xheditor,
    [class*='editor'],
    [class*='Editor'] {
      height: 400px !important;
      min-height: 400px !important;
    }
  }
</style>
