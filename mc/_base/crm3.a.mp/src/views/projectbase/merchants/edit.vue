<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="ht == 2 ? '查看商户' : '编辑商户'" :link="-1" />
      <div class="m-tabs">
        <div class="set-main">
          <el-form
            ref="formData"
            :model="formData"
            label-width="170px"
            size="large"
            :rules="rules"
            :disabled="ht == 2"
          >
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目" prop="consumeProject">
                  <span>{{ formData.consumeProject }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户id" prop="id">
                  <span>{{ formData.id }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户名称" prop="name">
                  <el-input
                    v-model.trim="formData.name"
                    clearable
                    placeholder="请输入"
                    maxlength="25"
                    @change="formatName($event, 'name')"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户别称" prop="secondaryName">
                  <el-input
                    v-model.trim="formData.secondaryName"
                    clearable
                    placeholder="请输入"
                    maxlength="25"
                    @change="formatName($event, 'secondaryName')"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="名称拼音" prop="pinyin" class="with-text-btn">
                  <el-input
                    v-model.trim="formData.pinyin"
                    clearable
                    placeholder="请输入"
                    maxlength="100"
                  />
                  <el-button v-if="ht == 1" class="text-btn" type="text" @click="getPY"
                    >获取拼音</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="第三方商户id" prop="thirdShopId">
                  <el-input
                    v-model.trim="formData.thirdShopId"
                    clearable
                    placeholder="请输入"
                    maxlength="32"
                    @change="formatId($event, 'thirdShopId')"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="地址" prop="address">
                  <el-input
                    v-model="formData.address"
                    clearable
                    placeholder="请输入"
                    maxlength="50"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="快速查询号" prop="searchNum">
                  <el-input
                    v-model="formData.searchNum"
                    clearable
                    placeholder="请输入"
                    maxlength="20"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户所属业态" prop="format">
                  <el-cascader
                    v-model="formData.format"
                    :options="parentOptions"
                    style="width: 100%"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户类型" prop="shopType">
                  <el-radio-group v-model="formData.shopType">
                    <el-radio :label="1">普通</el-radio>
                    <el-radio :label="2">餐饮</el-radio>
                    <el-radio :label="3">影院</el-radio>
                    <el-radio :label="4">KTV</el-radio>
                    <el-radio :label="5">冰场</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="联系电话" prop="telPhoneList" class="with-text-btn">
                  <div class="flex-box-3">
                    <el-input
                      v-model="formData.phoneRemark"
                      placeholder="号码说明"
                      style="width: 200px"
                      @blur="phoneInput($event, 'phoneRemark')"
                    />
                    <span>:</span>
                    <el-input
                      v-model="formData.phoneBefore"
                      placeholder="区号"
                      style="width: 180px"
                    />
                    <span>-</span>
                    <el-input
                      v-model="formData.phone"
                      placeholder="电话号码"
                      @blur="phoneInput($event, 'phone')"
                    />
                  </div>
                  <div v-if="errorTip" class="el-form-item__error">{{ errorTip }}</div>
                  <el-button v-if="ht == 1" class="text-btn" type="text" @click="addTel"
                    >确认添加</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label prop>
                  <div v-for="(item, index) in formData.telPhoneList" :key="index" class="tag-item">
                    <el-tag size="medium" type="info" closable @close="removeTel(index)">
                      <span>{{ item.phoneRemark }}:</span>
                      <span v-if="item.phoneBefore">{{ item.phoneBefore }} -</span>
                      <span>{{ item.phone }}</span>
                    </el-tag>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="商户简介" prop="bizDesc">
                  <el-input
                    v-model="formData.bizDesc"
                    type="textarea"
                    clearable
                    placeholder="请输入"
                    maxlength="150"
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <el-form label-width="170px" size="large">
            <el-row style="margin-top: 20px">
              <el-col :span="24">
                <el-form-item label prop>
                  <template v-if="ht == 1">
                    <el-button
                      type="primary"
                      :loading="loading"
                      :disabled="!checkPermission('ShopEdit')"
                      @click="submitHandle"
                      >提 交</el-button
                    >
                  </template>
                  <el-button @click="$router.go(-1)">取 消</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getProjecDetail } from "@/api/memberpool";
import { getProjectFormat, getFullPY, updateMerchant, getMerchantDetail } from "@/api/projectbase";
export default {
  name: "ProjectbaseMerchantedit",
  data() {
    return {
      name: "format-add",
      formData: {
        consumeProject: "",
        name: "",
        secondaryName: "",
        pinyin: "",
        thirdShopId: "",
        address: "",
        searchNum: "",
        format: "",
        shopType: "",
        telPhoneList: [],
        phoneRemark: "",
        phone: "",
        phoneBefore: "",
        id: "",
        bizDesc: ""
      },
      rules: {
        name: [{ required: true, trigger: "blur", message: "请输入商户名称" }],
        pinyin: [{ required: true, trigger: "blur", message: "请输入名称拼音" }],
        format: [{ required: true, trigger: "change", message: "请选择商户所属业态" }],
        shopType: [{ required: true, trigger: "change", message: "请选择商户类型" }]
      },
      levelOptions: [
        { id: 1, name: "一级" },
        { id: 2, name: "二级" }
      ],
      parentOptions: [],
      loading: false,
      errorTip: "",
      errorFrom: ""
    };
  },
  created() {
    this.ht = this.$route.query.ht;
    this.getProjecDetail();
    this.getOptions();
    this.getMerchantDetail();
  },
  methods: {
    getMerchantDetail() {
      getMerchantDetail({ id: this.$route.query.id })
        .then(res => {
          if (res && res.bizCode == 1) {
            Object.assign(this.formData, res.data);
            this.$nextTick(() => {
              this.formData.format = [res.data.commercialTypeId, res.data.subCommercialTypeId];
            });
            if (res.data.telPhoneList && res.data.telPhoneList.length) {
              this.formData.telPhoneList = res.data.telPhoneList.map(m => {
                let phoneBefore = "",
                  phone = "";
                if (m.phone.indexOf("-") != -1) {
                  phoneBefore = m.phone.split("-")[0];
                  phone = m.phone.split("-")[1];
                } else {
                  phone = m.phone;
                }
                return {
                  phoneRemark: m.phoneRemark,
                  phone: phone,
                  phoneBefore: phoneBefore
                };
              });
            }
          }
        })
        .catch(err => {});
    },
    phoneInput(val, type) {
      if (val && this.errorFrom === type) {
        this.errorTip = "";
        this.errorFrom = "";
      }
    },
    removeTel(i) {
      this.formData.telPhoneList.splice(i, 1);
    },
    addTel() {
      if (!this.formData.phoneRemark) {
        this.errorTip = "请输入号码说明";
        this.errorFrom = "phoneRemark";
        return;
      }
      if (!this.formData.phone) {
        this.errorTip = "请输入号码";
        this.errorFrom = "phone";
        return;
      }
      this.formData.telPhoneList.push({
        phoneRemark: this.formData.phoneRemark,
        phone: this.formData.phone,
        phoneBefore: this.formData.phoneBefore
      });
      this.formData.phoneRemark = "";
      this.formData.phone = "";
      this.formData.phoneBefore = "";
    },
    getPY() {
      this.$refs.formData.validateField("name", err => {
        if (!err) {
          getFullPY({ chinese: this.formData.name })
            .then(res => {
              if (res && res.bizCode == 1) {
                this.formData.pinyin = res.data && res.data.length ? res.data.join(",") : "";
              }
            })
            .catch(err => {});
        }
      });
    },
    formatName(value, prop) {
      this.formData[prop] = value.replace(/^\s+|\s+$/g, "");
      if (prop === "name" && !value) {
        this.formData.pinyin = "";
      }
    },
    formatId(value, prop) {
      this.formData[prop] = value.replace(/\s+/g, "");
    },
    getProjecDetail() {
      getProjecDetail({ id: this.$store.getters.projectId })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.formData.consumeProject = res.data.pjName;
          }
        })
        .catch(err => {});
    },
    getOptions() {
      getProjectFormat({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.parentOptions = res.data.map(m => {
              const children =
                m.children && m.children.length
                  ? m.children.map(_m => {
                      return {
                        label: _m.name,
                        value: _m.code
                      };
                    })
                  : [];
              return {
                label: m.name,
                value: m.code,
                children: children
              };
            });
          }
        })
        .catch(err => {});
    },
    submitHandle() {
      this.$refs.formData.validate(val => {
        if (val) {
          this.loading = true;
          const telPhoneList = this.formData.telPhoneList.length
            ? this.formData.telPhoneList.map(m => {
                return {
                  phone: m.phoneBefore ? m.phoneBefore + "-" + m.phone : m.phone,
                  phoneRemark: m.phoneRemark
                };
              })
            : [];

          updateMerchant({
            address: this.formData.address,
            bizDesc: this.formData.bizDesc,
            commercialTypeId:
              this.formData.format && this.formData.format[0] ? this.formData.format[0] : "",
            commercialTypeName:
              this.formData.format && this.formData.format[0] ? this.getFormatName(1) : "",
            groupId: this.$store.getters.groupId,
            id: this.formData.id || 0,
            name: this.formData.name,
            pinyin: this.formData.pinyin,
            projectId: this.$store.getters.projectId,
            searchNum: this.formData.searchNum,
            secondaryName: this.formData.secondaryName,
            shopType: this.formData.shopType,
            subCommercialTypeId:
              this.formData.format && this.formData.format[1] ? this.formData.format[1] : "",
            subCommercialTypeName:
              this.formData.format && this.formData.format[1] ? this.getFormatName(2) : "",
            thirdShopId: this.formData.thirdShopId,
            telPhoneList: telPhoneList
          })
            .then(res => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: `提交成功!`
                });
                setTimeout(() => {
                  this.$router.push(
                    `/projectbase/merchantlist?projectId=${this.$route.query.projectId}&groupId=${this.$store.getters.groupId}`
                  );
                }, 500);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {});
        }
      });
    },
    getFormatName(t) {
      const parentId = this.formData.format[0];
      const childId = this.formData.format[1];
      if (t == 1) {
        return this.parentOptions.find(f => f.value == parentId).label;
      } else {
        return this.parentOptions
          .find(f => f.value == parentId)
          .children.find(f => f.value == childId).label;
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 20px;
  .flex-box-3 {
    display: flex;
    justify-content: space-between;
  }
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
  }
  ::v-deep .el-form-item__content {
    width: 380px;
  }
  .with-text-btn {
    position: relative;
    .text-btn {
      position: absolute;
      top: 0;
      left: 390px;
    }
  }
}
</style>
