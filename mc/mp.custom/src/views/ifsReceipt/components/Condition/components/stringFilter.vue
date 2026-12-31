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
              @keyup.native="handleAltSave"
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
            <el-input
              v-if="isUseSelectShop(showrow)"
              type="text"
              @click.stop.native="handleClickSelectShop(true)"
              v-model="selectValue"
              placeholder="请选择"
              readonly
              :style="'width: auto;' + (isMatch(showrow) ? 'margin-right: 10px' : '')"
            />
            <el-autocomplete
              v-else
              ref="elAutocompleteRef"
              :style="'width: auto;' + (isMatch(showrow) ? 'margin-right: 10px' : '')"
              v-model="selectValue"
              :fetch-suggestions="handleFetchSuggestions"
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
    <el-form-item v-else :prop="'conditions.' + index + '.values'">
      <template v-if="isUseSelectShop(showrow)">
        <div class="custom-input">
          <el-input
            type="text"
            @click.stop.native="handleClickSelectShop(false)"
            v-model="showrow.values[0]"
            placeholder="请选择"
            readonly
            />
          <el-button
            v-if="showrow.values[0]"
            class="custom-delete-button"
            @click.stop.native="handleClear"
            type="text"
            icon="el-icon-circle-close"
          ></el-button>
        </div>
        <slot name="operate"></slot>
      </template>
      <template v-else>
        <el-autocomplete
          style="width: auto"
          v-model="showrow.values[0]"
          :fetch-suggestions="handleFetchSuggestions"
          placeholder="请输入"
          clearable
          @blur="handleBlur"
          @select="autocompleteSelect"
        />
        <slot name="operate"></slot>
      </template>
    </el-form-item>
    <!-- 选择商户组件 -->
    <select-shop
      v-if="isUseSelectShop(showrow)"
      ref="selectShopRef"
      status="1"
      @select-info="getShopInfo"
    ></select-shop>
  </fragment>
</template>

<script>
import SelectShop from "./MASelectShop/index.vue";
import _ from "lodash";
import { checkMEPropOptions, postMEPropOptions } from "@/api/ifsReceipt-api";
import { Fragment } from 'vue-fragment'

export default {
  name: "StringFilter",
  components: {
    SelectShop,
    Fragment
  },
  props: {
    inBI: {
      type: Boolean,
      default: false
    },
    operators: {
      type: Array,
      default: () => []
    },
    value: {
      type: Object,
      default: () => ({})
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
      useMuti: false,
      debounceSearch: null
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
    // 是否需要校验输入内容(不等于、等于、在...之间、不在...之间)
    needValid() {
      return ["notequals", "equals", "in", "notin"].includes(this.showrow.operator);
    },
    // 获取全局store中的isGroupProject
    isGroupProject() {
      return false; //this.$store.getters.isGroupProject || false
    }
  },
  created() {
    // 创建防抖函数
    this.debounceSearch = _.debounce(this.autocompleteSearch, 500, {
      trailing: true
    });
  },

  // 添加组件销毁时的内存清理
  beforeDestroy() {
    // 取消防抖函数
    if (this.debounceSearch && this.debounceSearch.cancel) {
      this.debounceSearch.cancel();
    }

    // 清理数据
    this.selectValue = "";
    this.multValues = "";
    this.debounceSearch = null;

    // 清理组件引用
    if (this.$refs.elAutocompleteRef) {
      this.$refs.elAutocompleteRef = null;
    }
    if (this.$refs.selectShopRef) {
      this.$refs.selectShopRef = null;
    }
  },
  methods: {
    removeValues(idx) {
      if (this.disabled) return;
      this.showrow.values.splice(idx, 1);
    },

    handleFetchSuggestions(que, cb) {
      this.debounceSearch(que, cb);
    },

    async autocompleteSearch(que, cb) {
      const param = {
        inBI: this.inBI,
        keyword: que,
        prop: this.showrow.code,
        sendEvent: this.sendEvent
      };
      try {
        let res = await postMEPropOptions(param);
        if (res.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
          let results = res.d?.data.opList
            ? res.d?.data.opList.map(x => ({ value: x, label: x }))
            : [];
          let rest = results.filter(x => !this.showrow.values.includes(x.value));
          cb(rest);
        } else {
          cb([]);
        }
      } catch (error) {
        cb([]);
      }
    },

    autocompleteSelect(e) {
      // 模糊查询【单选-单个】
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
      // 模糊查询失去焦点【单选-单个】
      const inputVal = (this.showrow.values[0] || "")
        .replace(/(^\s*)|(\s*$)/g, "")
        .replace(/(^\t*)|(\t*$)/g, "");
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
      //   this.$refs.elAutocompleteRef.blur();
      // }
      if (e.value === "" || this.showrow.values.includes(e.value)) return;
      // 模糊查询【多选-单个】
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

    // 切换操作类型，清空选中值
    handleChange() {
      this.showrow.values = [];
    },

    toggleMuti() {
      this.useMuti = !this.useMuti;
    },

    async handleAltSave(event) {
      // 批量录入【多选-多个】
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

    // 校验数据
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
        console.error("校验数据失败:", e);
      }
    },

    isMatch(showrow) {
      // 手机号、卡号、店铺名、店铺ID、店铺自定义编号、一级业态、二级业态支持批量输入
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

    isUseSelectShop(showrow) {
      // 选择 店铺名 使用商户选择组件 (集团版先隐藏)
      return ["shopname_group", "shopname"].includes(showrow.code) && !this.isGroupProject;
    },

    handleClickSelectShop(isMultiple) {
      if (this.$refs.selectShopRef) {
        this.$refs.selectShopRef.init({
          isMultiple
        });
      }
    },

    getShopInfo(e) {
      if (e.isMultiple) {
        // 多选
        const values = e.data.map(item => item.Name);
        this.showrow.values = [...new Set(this.showrow.values.concat(values))];
      } else {
        // 单选
        if (e.data.length) {
          const value = e.data[0].Name;
          this.showrow.values = [value];
        }
      }
    },

    handleClear(e) {
      e.stopPropagation();
      this.showrow.values = [""];
    }
  }
};
</script>

<style lang="scss" scoped>
.tag-ul {
  list-style: none;
  padding: 0;
  margin: 0 0 10px 0;
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.tag-li {
  background: #f0f2f5;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
  display: flex;
  align-items: center;
  gap: 6px;

  span {
    color: #1890ff;
    cursor: pointer;
    font-size: 12px;

    &:hover {
      color: #40a9ff;
    }
  }
}

.auto-width {
  width: auto;
}

.custom-input {
  position: relative;

  &:hover {
    .custom-delete-button {
      display: block;
    }
  }

  .el-input {
    .el-input__inner {
      margin-right: 20px;
    }
  }

  .custom-delete-button {
    display: none;
    position: absolute;
    right: 10px;
    top: 50%;
    transform: translateY(-50%);
    cursor: pointer;
    color: #999;
    line-height: 1;
  }
}
</style>
