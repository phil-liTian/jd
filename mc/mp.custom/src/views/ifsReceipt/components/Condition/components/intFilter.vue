<template>
  <fragment>
    <el-form-item :prop="'conditions.' + index + '.operator'">
      <el-select
        class="auto-width"
        v-model="showrow.operator"
        placeholder="请选择"
        @change="handleChange"
      >
        <el-option
          v-for="ope in operators"
          :key="ope.code"
          :label="ope.name"
          :value="ope.code"
        ></el-option>
      </el-select>
    </el-form-item>

    <el-form-item
      v-if="['in', 'notin'].includes(showrow.operator)"
      :prop="'conditions.' + index + '.values'"
      style="max-width: 100%"
    >
      <div style="width: 100%">
        <ul class="tag-ul" v-if="showrow.values && showrow.values.length">
          <li class="tag-li" v-for="(v, i) in showrow.values" :key="v + i">
            {{ v }}
            <span @click="removeValues(i)">删除</span>
          </li>
        </ul>
        <div v-if="useMuti">
          <el-form-item style="margin-bottom: 0px">
            <el-input
              v-model="multValues"
              type="textarea"
              :placeholder="`每行一个\n全部输入后按【Alt键】保存`"
              :rows="3"
              style="width: 320px; margin-right: 10px"
              @keyup="handleAltSave"
            ></el-input>
          </el-form-item>
          <el-button
            style="margin-top: 15px"
            v-if="isMatch(showrow)"
            type="primary"
            @click="toggleMuti"
            >{{ useMuti ? "单个录入" : "批量录入" }}</el-button
          >
          <slot name="operate"></slot>
        </div>
        <div v-else>
          <el-form-item style="margin-bottom: 0px">
            <el-autocomplete
              ref="elAutocompleteRef"
              style="width: auto"
              v-model="selectValue"
              :fetch-suggestions="debounceSearch"
              placeholder="输入后按Enter键"
              :maxlength="30"
              @select="handleSelect"
              :select-when-unmatched="true"
            />
            <el-button v-if="isMatch(showrow)" type="primary" @click="toggleMuti">{{
              useMuti ? "单个录入" : "批量录入"
            }}</el-button>
            <slot name="operate"></slot>
          </el-form-item>
        </div>
      </div>
    </el-form-item>

    <el-form-item v-else-if="['inrange'].includes(showrow.operator)">
      <el-input
        style="width: 88px"
        v-model.trim="showrow.values[0]"
        v-input.int
        @blur="handleBlur1"
      ></el-input>
      &nbsp;~&nbsp;
      <el-input
        style="width: 88px"
        v-model.trim="showrow.values[1]"
        v-input.int
        @blur="handleBlur2"
      ></el-input>
    </el-form-item>

    <el-form-item v-else :prop="'conditions.' + index + '.values'">
      <el-autocomplete
        style="width: auto"
        v-model="showrow.values[0]"
        :fetch-suggestions="debounceSearch"
        placeholder="请输入"
        clearable
        @blur="handleBlur"
        @select="autocompleteSelect"
      />
      <slot name="operate"></slot>
    </el-form-item>
  </fragment>
</template>

<script>
import _ from "lodash";
import { checkMEPropOptions } from "@/api/ifsReceipt-api";
import { Fragment } from "vue-fragment";

export default {
  name: "IntFilter",
  components: {
    Fragment
  },
  props: {
    inBI: {
      type: Boolean,
      default: false
    },
    operators: {
      type: Array,
      default: function() {
        return [];
      }
    },
    value: {
      type: Object,
      default: function() {
        return {};
      }
    },
    index: {
      type: Number,
      default: 0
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
      selectValue: "",
      multValues: "",
      useMuti: false
    };
  },
  computed: {
    showrow: {
      get() {
        return this.value;
      },
      set(value) {
        this.$emit("update:value", value);
      }
    },
    needValid() {
      return ["notequals", "equals", "in", "notin"].includes(this.showrow.operator);
    }
  },

  // 添加生命周期钩子
  created() {
    // 在created中创建防抖函数
    this.debounceSearch = _.debounce(this.autocompleteSearch, 500, {
      trailing: true
    });
  },

  beforeDestroy() {
    // 取消防抖函数
    if (this.debounceSearch && this.debounceSearch.cancel) {
      this.debounceSearch.cancel();
    }

    // 清理数据
    this.selectValue = "";
    this.multValues = "";
    this.debounceSearch = null;
  },

  methods: {
    removeValues(idx) {
      if (this.disabled) return;
      this.showrow.values.splice(idx, 1);
    },

    async autocompleteSearch(que, cb) {
      const param = {
        inBI: this.inBI,
        keyword: que,
        prop: this.showrow.code,
        sendEvent: this.sendEvent
      };
      try {
        let res = await this.postMEPropOptions(param);
        if (res.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
          let results = res.d.data.opList
            ? res.d.data.opList.map(x => ({ value: x, label: x }))
            : [];
          let rest = results.filter(x => !this.showrow.values.includes(x.value));
          cb(rest);
        }
      } catch (e) {
        cb([]);
      }
    },

    autocompleteSelect(e) {
      if (e.value === "") {
        this.selectValue = "";
        return;
      }
      if (this.needValid) {
        this.validValues({
          data: {
            options: [e.value],
            multiple: false
          },
          success: res => {
            this.showrow.values = [...res.result];
          },
          fail: res => {
            this.showrow.values = [];
            this.$message.error(res.errMsg);
          }
        });
      } else {
        this.showrow.values = [e.value];
      }
    },

    handleBlur() {
      const inputVal = this.showrow.values[0]
        ? this.showrow.values[0].replace(/(^\s*)|(\s*$)/g, "").replace(/(^\t*)|(\t*$)/g, "")
        : "";
      if (this.needValid) {
        if (inputVal !== "") {
          this.validValues({
            data: {
              options: [inputVal],
              multiple: false
            },
            success: res => {
              this.showrow.values = [...res.result];
            },
            fail: res => {
              this.showrow.values = [];
              this.$message.error(res.errMsg);
            }
          });
        } else {
          this.showrow.values = [];
        }
      } else {
        this.showrow.values = [inputVal];
      }
    },

    handleSelect(e) {
      this.selectValue = "";
      // if (this.$refs.elAutocompleteRef) {
      //   this.$refs.elAutocompleteRef.blur()
      // }
      if (e.value === "" || this.showrow.values.includes(e.value)) return;

      if (this.needValid) {
        this.validValues({
          data: {
            options: [e.value],
            multiple: false
          },
          success: res => {
            this.showrow.values = [...new Set([...this.showrow.values, ...res.result])];
          },
          fail: res => {
            this.$message.error(res.errMsg);
          }
        });
      } else {
        this.showrow.values = [...new Set([...this.showrow.values, e.value])];
      }
    },

    handleChange(e) {
      if (e === "inrange") {
        this.showrow.values = ["", ""];
      } else {
        this.showrow.values = [];
      }
    },

    toggleMuti() {
      this.useMuti = !this.useMuti;
    },

    async handleAltSave(event) {
      if (event.key === "Alt") {
        const str = this.multValues
          .replace(/(^\s*)|(\s*$)/g, "")
          .replace(/(^\t*)|(\t*$)/g, "")
          .replace(/(\n){2,}/g, "\n");
        if (str === "") {
          this.multValues = "";
          return;
        }
        let inputArr = str.split("\n");
        if (inputArr.length) {
          inputArr = inputArr
            .map(item => item.replace(/(^\s*)|(\s*$)/g, "").replace(/(^\t*)|(\t*$)/g, ""))
            .filter(item => item !== "");
          if (!inputArr.length) return;
          this.validValues({
            data: {
              options: inputArr,
              multiple: true
            },
            success: res => {
              this.showrow.values = [...new Set([...this.showrow.values, ...res.result])];
            },
            fail: res => {
              this.$message.error(res.errMsg);
            }
          });
        }
        this.multValues = "";
      }
    },

    async validValues(opt) {
      try {
        const res = await checkMEPropOptions({
          inBI: this.inBI,
          prop: this.showrow.code,
          options: opt.data.options,
          sendEvent: this.sendEvent
        });
        if (res.m === 1 && res.d?.bizCode === 1) {
          if (res.d.data && res.d.data.hasOptions) {
            if (res.d.data.opList && res.d.data.opList.length) {
              const validValues = opt.data.options.filter(item => res.d.data.opList.includes(item));
              const errValues = opt.data.options.filter(item => !res.d.data.opList.includes(item));

              if (errValues.length) {
                const errMsg = `${errValues.join("，")} 不存在！`;
                if (opt.data.multiple) {
                  this.$confirm(errMsg, "批量录入", {
                    confirmButtonText: "确定",
                    showCancelButton: false,
                    showClose: false,
                    roundButton: true,
                    type: "error"
                  });
                } else {
                  opt.fail({ errMsg: errMsg });
                }
              }
              if (validValues.length) {
                opt.success({ result: validValues });
              }
            } else {
              opt.fail({ errMsg: "未查询到数据！" });
            }
          } else {
            opt.success({ result: opt.data.options });
          }
        }
      } catch (e) {
        // Handle error
      }
    },

    isMatch(showrow) {
      return (
        ["in", "notin"].includes(showrow.operator) &&
        [
          "_mobile",
          "_membercard_id",
          "shopname_group",
          "shopname",
          "shopCode",
          "shopID",
          "commercialtypename",
          "subcommercialtypename"
        ].includes(showrow.code)
      );
    },

    handleBlur1() {
      if (this.showrow.values.length > 1) {
        if (+this.showrow.values[0] > +this.showrow.values[1] && this.showrow.values[1] !== "") {
          this.showrow.values[0] = "";
        }
      }
    },

    handleBlur2() {
      if (this.showrow.values.length > 1) {
        if (+this.showrow.values[1] < +this.showrow.values[0] && this.showrow.values[0] !== "") {
          this.showrow.values[1] = "";
        }
      }
    },

    // 需要注入这些API方法，或者通过props传入
    async postMEPropOptions(param) {
      // 这里需要根据实际项目调用API
      return { bizCode: 1, data: { opList: [] } };
    }
  }
};
</script>