<template>
  <div>
    <el-form
      ref="childForm"
      :model="form"
      :rules="formRules"
      :disabled="disabled"
      style="width: 100%"
    >
      <andor-box
        v-if="conditions.length && conditionsData.length"
        :value="operator === 'and' ? 0 : 1"
        :show-root="conditions.length > 1"
        :disabled="disabled"
        margin="14"
        @change="andSwitch"
      >
        <template #content>
          <div class="condition-container">
            <div
              class="rowitem"
              :ref="'itemRef' + index"
              v-show="conditions.length > 0"
              v-for="(item, index) in conditions"
              :key="item.code + '_' + index + '_' + (item.operator || '')"
            >
              <div class="rowitem-inner">
                <el-form-item :prop="'conditions.' + index + '.code'">
                  <el-select
                    class="auto-width"
                    v-model="form.conditions[index].code"
                    placeholder="请选择"
                    @change="code => changProp(code, index)"
                  >
                    <el-option
                      v-for="item2 in conditionsData"
                      :key="item2.code"
                      :label="item2.name"
                      :value="item2.code"
                    />
                  </el-select>
                </el-form-item>
                <template v-if="getDataType(item) === 'double'">
                  <double-filter
                    :inBI="isBI(item)"
                    :operators="getOperators(item)"
                    :index="index"
                    :disabled="disabled"
                    :value.sync="conditions[index]"
                  >
                    <template #operate>
                      <span
                        class="rowitem-unit text-color-regular"
                        v-if="getUnit(item)"
                        style="margin-left: 10px"
                        >{{ getUnit(item) }}</span
                      >
                    </template>
                  </double-filter>
                </template>
                <template v-if="getDataType(item) === 'string'">
                  <string-filter
                    :sendEvent="sendEvent"
                    :inBI="isBI(item)"
                    :operators="getOperators(item)"
                    :index="index"
                    :disabled="disabled"
                    :value.sync="conditions[index]"
                  >
                    <template #operate>
                      <span
                        class="rowitem-unit text-color-regular"
                        v-if="getUnit(item)"
                        style="margin-left: 10px"
                        >{{ getUnit(item) }}</span
                      >
                    </template>
                  </string-filter>
                </template>
                <template v-if="getDataType(item) === 'bool'">
                  <bool-filter
                    :operators="getOperators(item)"
                    :index="index"
                    :value.sync="conditions[index]"
                    :disabled="disabled"
                  >
                    <template #operate>
                      <span
                        class="rowitem-unit text-color-regular"
                        v-if="getUnit(item)"
                        style="margin-left: 10px"
                        >{{ getUnit(item) }}</span
                      >
                    </template>
                  </bool-filter>
                </template>
                <template v-if="getDataType(item) === 'int'">
                  <int-filter
                    :sendEvent="sendEvent"
                    :inBI="isBI(item)"
                    :operators="getOperators(item)"
                    :index="index"
                    :disabled="disabled"
                    :value.sync="conditions[index]"
                  >
                    <template #operate>
                      <span
                        class="rowitem-unit text-color-regular"
                        v-if="getUnit(item)"
                        style="margin-left: 10px"
                        >{{ getUnit(item) }}</span
                      >
                    </template>
                  </int-filter>
                </template>
                <template v-if="getDataType(item) === 'date'">
                  <date-filter
                    :operators="getOperators(item)"
                    :dateOptions="getDateOptions(item)"
                    :userDateOptions="getUserDateOptions(item)"
                    :index="index"
                    :disabled="disabled"
                    :value.sync="conditions[index]"
                  >
                    <template #operate>
                      <span class="rowitem-unit" v-if="getUnit(item)" style="margin-left: 10px">{{
                        getUnit(item)
                      }}</span>
                    </template>
                  </date-filter>
                </template>
                <!-- 操作按钮 -->
                <div class="rowitem-btns">
                  <el-popover v-if="getHint(item)" :width="300">
                    <template #reference>
                      <span class="rowitem-btn">?</span>
                    </template>
                    <div
                      style="word-wrap: break-word; word-break: break-all; white-space: pre-wrap"
                      v-html="formatText(getHint(item))"
                    ></div>
                  </el-popover>
                  <span class="rowitem-btn-line" v-if="getHint(item)"></span>
                  <i class="el-icon-close rowitem-btn" @click="delFilter(index)"></i>
                </div>
              </div>
            </div>
          </div>
        </template>
      </andor-box>
      <el-button v-if="conditionsData.length" type="text" @click="addFilters" style="font-size: 14px;">+ 添加条件</el-button>
    </el-form>
  </div>
</template>

<script>
import stringFilter from "./components/stringFilter.vue";
import boolFilter from "./components/boolFilter.vue";
import intFilter from "./components/intFilter.vue";
import dateFilter from "./components/dateFilter.vue";
import doubleFilter from "./components/doubleFilter.vue";
import andorBox from "./components/andOrBox.vue";

export default {
  name: "Condition",
  components: {
    stringFilter,
    boolFilter,
    intFilter,
    dateFilter,
    doubleFilter,
    andorBox
  },
  props: {
    type: {
      type: String,
      default: "conditions"
    },
    propDates: {
      type: Array,
      default: () => []
    },
    propConditions: {
      type: Array,
      default: () => []
    },
    propOperators: {
      type: Array,
      default: () => []
    },
    propDatevals: {
      type: Array,
      default: () => []
    },
    propUserDatevals: {
      type: Array,
      default: () => []
    },
    conditions: {
      type: Array,
      default: () => []
    },
    operator: {
      type: String,
      default: "and"
    },
    sendEvent: {
      type: String,
      default: ""
    },
    disabled: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      refList: [],
      form: {
        conditions: []
      },
      formRules: {}
    };
  },
  computed: {
    // 根据类型返回筛选项
    conditionsData() {
      if (this.type === "dates") {
        return this.propDates;
      } else if (this.type === "conditions") {
        return this.propConditions;
      }
      return [];
    }
  },
  watch: {
    conditions: {
      handler(value) {
        this.form.conditions = JSON.parse(JSON.stringify(value || []));
        this.$nextTick(() => {
          this.updateFormRules();
        });
      },
      immediate: true,
      deep: true,
    }
  },
  methods: {
    getDataType(item) {
      const findProp = this.conditionsData.find(item2 => item2.code === item.code);
      return findProp?.valType || "";
    },

    isBI(item) {
      const findProp = this.conditionsData.find(item2 => item2.code === item.code);
      return findProp?.optionsInBI || false;
    },

    getOperators(item) {
      const findProp = this.conditionsData.find(item2 => item2.code === item.code);
      let operators = this.getOperatorsList(findProp?.valType, item.code);
      return operators;
    },

    getHint(item) {
      // 生日区间特殊处理
      if (item.code === "_birthday" && item.operator === "relativeLater") {
        return '如果今天是1月1日，"3天内"指的是1月1日到1月3日';
      } else if (item.code === "eventHoliday") {
        return `
        法定节假日：由国家法律规定的节假日以及连续的假期，如：端午（3天）、五一（5天）、国庆（7天）；
        非法定节假日：即法定节假日以外的休息日，如：周六、周日（不含调休日，如2023/10/7（周六）本应是休息日，实际调整为工作日）；
        非节假日：即工作日，如：周一至周五（不含调休日，如2023/9/29（周五）原本是工作日，实际调整为休息日）。
        `;
      } else {
        const findProp = this.conditionsData.find(item2 => item2.code === item.code);
        return findProp?.hint || "";
      }
    },

    getUnit(item) {
      const findProp = this.conditionsData.find(item2 => item2.code === item.code);
      return findProp?.unit || "";
    },

    getDateOptions(item) {
      let d = this.propDatevals.filter(item2 => item2.showIn.includes(item.code));
      return d;
    },

    getUserDateOptions(item) {
      let d = this.propUserDatevals.filter(item2 => item2.showIn.includes(item.code));
      return d;
    },

    getItem(findProp) {
      let operators = this.getOperatorsList(findProp.valType, findProp.code);
      return {
        code: findProp.code,
        operator: operators[0] && operators[0].code,
        values: [],
        cycle: findProp.cycle || "",
        relativeState: findProp.relativeState || ""
      };
    },

    addFilters() {
      let findProp = this.conditionsData[0];
      // 如果配置了第一项默认则每次新增取第一项,没有配置第一项则取下拉框的第一项
      if (this.conditions.length) {
        const tItem = this.conditionsData.find(item => item.code === this.conditions[0].code);
        if (tItem) {
          findProp = tItem;
        }
      }
      if (findProp) {
        const newConditions = [...this.conditions, this.getItem(findProp)];
        this.$nextTick(() => {
          this.$emit("update:conditions", newConditions);
        });
      } else {
        this.$message.error("当前事件没有可选属性！");
      }
    },

    changProp(code, index) {
      const findProp = this.conditionsData.find(item2 => item2.code === code);
      const newConditions = [...this.conditions];
      newConditions[index] = this.getItem(findProp);
      this.$emit("update:conditions", newConditions);

      this.$nextTick(() => {
        this.$emit("update:conditions", newConditions);
      });
    },

    delFilter(index) {
      if (this.disabled) return;
      const newConditions = [...this.conditions];
      newConditions.splice(index, 1);
      this.$nextTick(() => {
        this.$emit("update:conditions", newConditions);
      });
    },

    andSwitch(command) {
      if (this.disabled) return;
      const newOperator = command === 0 ? "and" : "or";
      this.$emit("update:operator", newOperator);
    },

    getOperatorsList(valType, code) {
      if (this.type === "dates") {
        return this.propOperators.filter(item =>
          valType === "date"
            ? item.valType === valType && item.code === "relativedate"
            : item.valType === valType && (!item.showIn || item.showIn.includes(code))
        );
      } else if (this.type === "conditions") {
        return this.propOperators.filter(
          item => item.valType === valType && (!item.showIn || item.showIn.includes(code))
        );
      }
      return [];
    },

    validateForm() {
      return new Promise(async resolve => {
        try {
          const valid = await this.$refs.childForm?.validate();
          resolve(valid);
        } catch (e) {
          resolve(false);
        }
      });
    },

    formatText(text) {
      if (text === "") return "";

      // 使用空格或制表符分隔文本
      const paragraphs = text.split(/[\t\s]+/);

      // 去除每个元素的前后空白，并包装在 <p> 标签中
      const formattedParagraphs = paragraphs.map(paragraph => {
        return `<p>${paragraph.trim()}</p>`;
      });

      // 将所有段落连接起来
      const formattedText = formattedParagraphs.join("");

      return formattedText;
    },

    updateFormRules() {
      const rules = {};
      this.conditions.forEach((item, index) => {
        rules[`conditions.${index}.code`] = [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ];
        rules[`conditions.${index}.operator`] = [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ];
        rules[`conditions.${index}.values`] = [
          {
            type: "array",
            required: true,
            message: ["relativeLater", "inrange"].includes(item.operator) ? "请输入" : "请选择",
            trigger: ["change", "blur"],
            validator: (rule, value, callback) => {
              if (
                (!value?.length || value.every(item => item === "")) &&
                ["date", "int", "string"].includes(this.getDataType(item))
              ) {
                callback(new Error(rule.message));
              } else {
                callback();
              }
            }
          }
        ];
      });

      this.formRules = rules;
    }
  }
};
</script>

<style lang="scss">
.condition-container {
  .auto-width {
    // min-width: 88px;
    // width: auto !important;
    .el-select__selection {
      gap: 0;
    }
    .el-select__selected-item {
      position: relative;
      top: initial;
      transform: none;
      line-height: 1;
    }
  }
  .rowitem {
    position: relative;
    &:not(:last-child) {
      padding-bottom: 5px;
    }
    .rowitem-inner {
      display: flex;
      flex-wrap: wrap;
      padding: 14px 14px 0;
      border-radius: 6px;
      &:hover {
        background: #f8f8f8;
        .rowitem-btns {
          display: flex;
        }
      }
    }
    .rowitem-btns {
      display: none;
      align-items: center;
      position: absolute;
      height: 20px;
      top: -10px;
      right: -10px;
      border: 1px solid #d9d9d9;
      border-radius: 10px;
      background: #fff;
      color: #999;
      font-size: 14px;
      white-space: nowrap;
      .rowitem-btn-line {
        height: 10px;
        width: 1px;
        background: #eee;
      }
      .rowitem-btn {
        min-width: 18px;
        line-height: 1;
        text-align: center;
        font-size: 12px;
        margin: 0;
        cursor: pointer;
      }
    }
    .el-form-item {
      &:not(:last-child) {
        margin-right: 10px;
      }
      margin-bottom: 15px;
    }
    > .el-icon {
      height: 32px;
      line-height: 32px;
      font-size: 16px;
      margin-left: 2px;
      cursor: pointer;
      display: inline-flex;
      align-items: center;
      color: var(--el-color-primary);
    }
  }
  .rowitem-unit {
    line-height: 32px;
    font-size: 14px;
  }
  .tag-ul {
    .tag-li {
      display: inline-block;
      vertical-align: top;
      min-width: 90px;
      max-width: 100%;
      line-height: 28px;
      min-height: 30px;
      border-radius: 20px;
      background: #e9f3ff;
      border: 1px solid #cdd6e1;
      font-size: 14px;
      color: #666;
      position: relative;
      // margin-bottom: 10px;
      // margin-right: 10px;
      padding: 0 8px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      cursor: pointer;
      text-align: center;
      &:hover {
        > span {
          visibility: visible;
        }
      }
      > span {
        display: flex;
        align-items: center;
        justify-content: center;
        visibility: hidden;
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        line-height: 32px;
        -moz-border-radius: 30px;
        border-radius: 30px;
        background: #929daa;
        border: 1px solid #929daa;
        color: #fff;
        i {
          margin: 0 5px;
        }
      }
    }
  }
}
</style>
