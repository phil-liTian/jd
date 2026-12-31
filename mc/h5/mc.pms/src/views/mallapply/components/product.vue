<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item prop="isApply" label="是否开通产品">
              <el-switch
                v-model="form.isApply"
                active-color="#13ce66"
                inactive-color="#dcdfe6"
                @click="changeApply"
              >
              </el-switch>
            </el-form-item>
            <div v-show="form.isApply">
              <el-form-item v-if="form.isApply" prop="orderType" label="使用方式">
                <el-radio-group
                  :disabled="orderId > 0"
                  v-model="form.orderType"
                  @change="onOrderTypeChange"
                >
                  <el-radio :label="2">付费</el-radio>
                  <el-radio :label="1">试用</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item v-if="form.orderType == 2" prop="feeType" label="合同外产品赠送">
                <el-switch v-model="form.feeType" :active-value="1" :inactive-value="0">
                </el-switch>
                <el-popover
                  placement="top-start"
                  width="200"
                  trigger="hover"
                  content="打开后，可申请合同外的产品赠送，审核通过后，即可上线。"
                >
                  <i slot="reference" class="el-icon-question mg-l-10"></i>
                </el-popover>
              </el-form-item>
              <el-form-item label="应用产品" prop="mallProdIdList">
                <div class="check-group" v-for="(item, index) in mallProdGroupList" :key="index">
                  <el-checkbox
                    v-model="item.checked"
                    @change="handleCheckAllChange(index, 1)"
                    :indeterminate="item.isIndeterminate"
                    ><el-tag>{{ item.prodName }}</el-tag>
                  </el-checkbox>
                  <div v-for="(child, cindex) in item.categoryChild" :key="cindex" class="pd-l-25">
                    <template v-if="child.cprods.length">
                      <p>{{ child.cName }}</p>
                      <div>
                        <el-checkbox-group
                          v-model="item.ids"
                          @change="handleCheckedCitiesChange($event, index, 1)"
                        >
                          <el-checkbox
                            v-for="childItem in child.cprods"
                            :label="childItem.id"
                            @change="changeHandle($event, childItem.id, index, 1)"
                            :key="childItem.prodName"
                          >
                            {{ childItem.prodName }}
                          </el-checkbox>
                        </el-checkbox-group>
                      </div>
                    </template>
                  </div>
                </div>
              </el-form-item>

              <el-form-item label="数据产品" prop="projectProdIdList">
                <div class="check-group" v-for="(item, index) in projectProdGroupList" :key="index">
                  <el-checkbox
                    v-model="item.checked"
                    @change="handleCheckAllChange(index, 3)"
                    :indeterminate="item.isIndeterminate"
                  >
                    <el-tag>{{ item.prodName }}</el-tag>
                  </el-checkbox>
                  <div
                    v-for="(child, cindex) in item.categoryChild"
                    :key="`${child.id}${cindex}`"
                    class="pd-l-25"
                  >
                    <template v-if="child.cprods.length">
                      <p>{{ child.cName }}</p>
                      <div>
                        <el-checkbox-group
                          v-model="item.ids"
                          @change="handleCheckedCitiesChange($event, index, 3)"
                        >
                          <el-checkbox
                            v-for="childItem in child.cprods"
                            :label="childItem.id"
                            @change="changeHandle($event, childItem.id, index, 3)"
                            :key="childItem.id"
                          >
                            {{ childItem.prodName }}
                          </el-checkbox>
                        </el-checkbox-group>
                      </div>
                    </template>
                  </div>
                </div>
              </el-form-item>
              <el-form-item v-if="form.orderType == 1" label="试用开始时间" prop="startTime">
                <el-date-picker
                  type="date"
                  v-model="form.startTime"
                  placeholder="选择日期"
                  value-format="yyyy-MM-dd HH:mm:ss"
                />
              </el-form-item>
              <el-form-item
                v-if="form.orderType == 2 && form.feeType == 0"
                prop="signType"
                label="签约类型"
              >
                <el-radio-group v-model="form.signType">
                  <el-radio :label="1">双签</el-radio>
                  <el-radio :label="2">无合同</el-radio>
                  <el-radio :label="3">无收入</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item
                v-if="form.orderType == 2 && form.feeType == 0"
                prop="fileList"
                label="附件"
              >
                <el-upload
                  action="#"
                  :multiple="true"
                  :limit="10"
                  :file-list="form.fileList"
                  :on-change="changeFileHandle"
                  :on-remove="removeFileHandle"
                >
                  <el-button size="small" type="primary">点击上传</el-button>
                  <el-tooltip style="margin-left: 30px" effect="dark" placement="right">
                    <div slot="content">
                      请按提示上传附件,最多上传10个文件<br />无合同:邮件截图<br />双签:合同<br />无收入:邮件截图
                    </div>
                    <i class="el-icon-question"></i>
                  </el-tooltip>
                </el-upload>
              </el-form-item>
              <el-form-item
                v-if="form.orderType == 2 && form.feeType == 0 && form.signType == 1"
                prop="contractNo"
                label="合同编号"
              >
                <el-input
                  class="wd-400"
                  v-model="form.contractNo"
                  clearable
                  maxlength="32"
                ></el-input>
              </el-form-item>
              <el-form-item
                v-if="form.orderType == 2 && form.feeType == 1"
                prop="giveDateRange"
                label="赠送时长"
              >
                <el-date-picker
                  v-model="form.giveDateRange"
                  type="daterange"
                  range-separator="至"
                  style="width: 50%"
                  value-format="yyyy-MM-dd"
                  @change="giveDateChange"
                ></el-date-picker>
                <span v-if="form.giveDays > 0"> {{ form.giveDays }} 天</span>
              </el-form-item>
              <el-form-item
                v-if="form.orderType == 2 && form.feeType == 1"
                prop="remark"
                label="说明"
              >
                <el-input
                  type="textarea"
                  :autosize="{ minRows: 3, maxRows: 6 }"
                  class="wd-600"
                  v-model="form.remark"
                  clearable
                  maxlength="200"
                  show-word-limit
                  @input="onInput"
                ></el-input>
              </el-form-item>
            </div>
            <el-form-item>
              <el-button @click="goBack">取消</el-button>
              <el-button @click.prevent="onSubmit(2)">保存草稿</el-button>
              <el-button type="primary" :disabled="preventDuplicate" @click.prevent="onSubmit(1)"
                >提交工单</el-button
              >
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getProductSimList } from "@/api/product";
import { getCategoryList } from "@/api/prodcategory";
import { addMallProdApply, getMallProdApply } from "@/api/mallapply";
import { uploadImg } from "@/utils/img";
import _ from "lodash";
export default {
  components: { System },
  props: {
    applyId: {
      type: Number,
      default: 0
    }
  },
  data() {
    return {
      form: {
        isApply: true,
        orderType: 2,
        feeType: 0,
        mallProdIdList: [],
        projectProdIdList: [],
        signType: 1,
        contractNo: "",
        fileList: [],
        giveDateRange: [],
        giveDays: 0
      },
      rules: {
        startTime: [{ required: true, message: "请选择开始日期", trigger: "blur" }],
        signType: [{ required: true, message: "请选择签约类型", trigger: "blur" }],
        fileList: [{ required: true, message: "请上传附件", trigger: "blur" }],
        contractNo: [{ required: true, message: "请输入合同编号", trigger: "blur" }],
        giveDateRange: [{ required: true, message: "请选择赠送时长", trigger: "blur" }],
        remark: [{ required: true, message: "请输入赠送说明", trigger: "blur" }]
      },
      prodSimList: [],
      prodProbationSimList: [],
      categoryList: [],
      mallProdGroupList: [],
      projectProdGroupList: [],
      // 防止重复提交
      preventDuplicate: false
    };
  },
  async mounted() {
    this.getDetail();
    await this.LoadSelectData();
  },
  methods: {
    infoHandle() {
      this.$emit("infoHandle", "info");
    },
    changeApply() {
      this.form.isApply = !this.form.isApply;
    },

    getDetail() {
      if (this.applyId > 0) {
        getMallProdApply({ id: this.applyId }).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.form.isApply = res.d.data.isEnable == 1;
            this.form.orderType = res.d.data.orderType;
            this.form.feeType = res.d.data.feeType;
            this.form.startTime = res.d.data.startTime;
            this.form.signType = res.d.data.signType;
            this.form.contractDays = res.d.data.contractDays;
            this.form.contractNo = res.d.data.contractNo;
            this.form.remark = res.d.data.remark;
            if (res.d.data.giveStartTime && res.d.data.giveEndTime) {
              this.form.giveDateRange = [res.d.data.giveStartTime, res.d.data.giveEndTime];
            }
            this.form.giveDays = this.form.contractDays;
            if (res.d.data.orderType == 2) {
              this.form.fileList = res.d.data.fileList;
            }
            if (res.d.data.mallProdList != null) {
              this.form.mallProdIdList = res.d.data.mallProdList.map(function (x) {
                return x.id;
              });
            }
            if (res.d.data.projectProdList != null) {
              this.form.projectProdIdList = res.d.data.projectProdList.map(function (x) {
                return x.id;
              });
            }
          }
        });
      }
    },

    /**
     * @Author: fdb
     * @Date: 2021-12-29 10:59:49
     * @Params: label 1是项目应用产品，2是集团应用产品，3是数据产品
     */
    changeHandle(val, pid, index, label) {
      switch (label) {
        case 1:
          let { mallProdGroupList } = this;
          let { id, ids } = mallProdGroupList[index];

          if (val && pid != id && !ids.includes(id)) {
            ids = [...ids, id];
          }
          mallProdGroupList[index].ids = [...ids];
          break;
        case 3:
          let { projectProdGroupList } = this;
          let { id: projectid, ids: projectids } = projectProdGroupList[index];

          if (val && pid != projectid && !projectids.includes(projectid)) {
            projectids = [...projectids, projectid];
          }
          projectProdGroupList[index].ids = [...projectids];
          break;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-12-29 10:59:49
     * @Params: label 1是项目应用产品，2是集团应用产品，3是数据产品
     */
    handleCheckAllChange(index, label) {
      switch (label) {
        case 1:
          let { mallProdGroupList } = this;
          let m = mallProdGroupList[index] || { categoryChild: [] };
          let { checked } = mallProdGroupList[index];
          let arr = m.categoryChild.reduce((init, item) => init.concat(item.cprods), []);
          let idsarr = arr.map(item => item.id);

          mallProdGroupList[index].ids = checked ? [...idsarr] : [];
          mallProdGroupList[index].isIndeterminate = false;
          break;
        case 3:
          let { projectProdGroupList } = this;
          let pm = projectProdGroupList[index] || { categoryChild: [] };
          let { checked: pchecked } = projectProdGroupList[index];
          let parr = pm.categoryChild.reduce((init, item) => init.concat(item.cprods), []);
          let pidsarr = parr.map(item => item.id);

          projectProdGroupList[index].ids = pchecked ? [...pidsarr] : [];
          projectProdGroupList[index].isIndeterminate = false;
          break;
      }

      this.$forceUpdate();
    },
    /**
     * @Author: fdb
     * @Date: 2021-12-29 10:59:49
     * @Params: label 1是项目应用产品，2是集团应用产品，3是数据产品
     */
    handleCheckedCitiesChange(val, index, label) {
      switch (label) {
        case 1:
          let { mallProdGroupList } = this;
          let { categoryChild } = mallProdGroupList[index];
          let cprods = categoryChild.reduce((init, item) => init.concat(item.cprods), []);
          let length = mallProdGroupList[index].ids.length;

          mallProdGroupList[index].checked = length == cprods.length;
          mallProdGroupList[index].isIndeterminate = length > 0 && length < cprods.length;
          break;
        case 3:
          let { projectProdGroupList } = this;
          let { categoryChild: projectCategoryChild } = projectProdGroupList[index];
          let projectCprods = projectCategoryChild.reduce(
            (init, item) => init.concat(item.cprods),
            []
          );
          let projectLength = projectProdGroupList[index].ids.length;

          projectProdGroupList[index].checked = projectLength == projectCprods.length;
          projectProdGroupList[index].isIndeterminate =
            projectLength > 0 && projectLength < projectCprods.length;
          break;
      }

      this.$forceUpdate();
    },
    //加载下拉框数据
    async LoadSelectData() {
      // 加载产品分类
      await getCategoryList({ type: 1 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.categoryList = res.d.data;
        }
      });

      //加载产品
      getProductSimList({}).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.prodSimList = res.d.data;
          this.prodProbationSimList = res.d.data.filter(obj => {
            return obj.isProbation == 1;
          });
          this.onOrderTypeChange(this.form.orderType);
        }
      });
    },
    //切换试用付费
    onOrderTypeChange(orderType) {
      var prodList = [];
      if (orderType == 1) {
        prodList = this.prodProbationSimList;
      } else {
        prodList = this.prodSimList;
      }
      this.groupProdGroupList = [];
      this.mallProdGroupList = [];
      this.projectProdGroupList = [];
      for (let lable = 1; lable <= 3; lable++) {
        var prodFilter = prodList.filter(obj => {
          return obj.prodLabel == lable;
        });
        this.prodToGroup(prodFilter, lable);
      }
    },

    //  为产品分组
    prodToGroup(prodList, prodLabel) {
      if (!prodList || prodList.lengrh == 0) {
        return;
      }
      var parentProds = prodList.filter(obj => {
        return obj.belongId == 0;
      });

      for (var index in parentProds) {
        var prod = parentProds[index];
        var prodCopy = {
          belongId: prod.belongId,

          id: prod.id,
          isProbation: prod.isProbation,
          prodCode: prod.prodCode,
          prodLabel: prod.prodLabel,
          prodName: prod.prodName,
          relationIds: prod.relationIds,
          categoryId: prod.categoryId
        };

        var childProd = prodList.filter(obj => {
          return obj.belongId == prod.id;
        });
        prod.childProd = [prodCopy, ...childProd];
        prod.categoryIds = [];
        prod.categoryNames = [];
        prod.ids = [];
        prod.checked = false;
        prod.childProd.forEach(element => {
          if (element.categoryId && prod.categoryIds.indexOf(element.categoryId) < 0) {
            prod.categoryIds.push(element.categoryId);
            var cat = this.categoryList.filter(x => {
              if (x.id == element.categoryId) {
                return x;
              }
            });
            if (cat && cat.length > 0) {
              prod.categoryNames.push(cat[0].catName);
            }
          }
        });
        if (prod.categoryIds && prod.categoryIds.length > 0) {
          prod.categoryChild = [];
          for (let index = 0; index < prod.categoryIds.length; index++) {
            var cid = prod.categoryIds[index];
            var cName = prod.categoryNames[index];
            var cProds = childProd.filter(obj => {
              return obj.categoryId == cid;
            });

            prod.categoryChild.push({
              cid: cid,
              cName: cName,
              cprods: cProds
            });
            if (index == prod.categoryIds.length - 1) {
              prod.categoryChild.unshift({
                cid: "",
                cName: "",
                cprods: [{ id: prod.id, prodName: prod.prodName }]
              });
            }
          }
        }
        let childIds = prod.childProd.map(function (x) {
          return x.id;
        });
        if (prodLabel == 1) {
          let inters = this.form.mallProdIdList.filter(x => {
            return childIds.indexOf(x) >= 0;
          });
          prod.ids = inters;
          if (inters.length == childIds.length) {
            prod.checked = true;
          }
          this.mallProdGroupList.push(prod);
        }
        if (prodLabel == 3) {
          let inters = this.form.projectProdIdList.filter(x => {
            return childIds.indexOf(x) >= 0;
          });
          prod.ids = inters;
          if (inters.length == childIds.length) {
            prod.checked = true;
          }
          this.projectProdGroupList.push(prod);
        }
      }
    },
    onSubmit(val) {
      if (!this.applyId) {
        this.$message.error("请先保存项目开通，再保存产品开通");
        return;
      }
      var req = this.form;
      req.tempStorage = val;
      req.mallApplyId = this.applyId;

      req.mallProdIdList = [];
      req.projectProdIdList = [];
      this.mallProdGroupList.forEach(val => {
        if (val.ids.length > 0) {
          req.mallProdIdList = req.mallProdIdList.concat(val.ids);
        }
      });
      this.projectProdGroupList.forEach(val => {
        if (val.ids.length > 0) {
          req.projectProdIdList = req.projectProdIdList.concat(val.ids);
        }
      });

      var valid = true;
      if (this.form.isApply) {
        this.$refs.form.validate(async a => {
          valid = a;
          if (a != true) return;
          if (req.mallProdIdList && req.mallProdIdList.length > 0) {
            req.mallProdList = this.prodSimList.filter(obj => {
              return req.mallProdIdList.indexOf(obj.id) >= 0;
            });
            if (req.mallProdList != null && req.mallProdList.length > 0) {
              req.mallProdList.forEach(element => {
                element.code = element.prodCode;
                element.name = element.prodName;
              });
            }
          } else {
            req.mallProdList = [];
          }
          if (req.projectProdIdList && req.projectProdIdList.length > 0) {
            req.projectProdList = this.prodSimList.filter(obj => {
              return req.projectProdIdList.indexOf(obj.id) >= 0;
            });
            if (req.projectProdList != null && req.projectProdList.length > 0) {
              req.projectProdList.forEach(element => {
                element.code = element.prodCode;
                element.name = element.prodName;
              });
            }
          } else {
            req.projectProdList = [];
          }
          if (req.mallProdIdList.length == 0 && req.projectProdIdList.length == 0) {
            this.$message.error("请选择应用产品或数据产品");
            valid = false;
            return;
          }
          if (req.orderType == 1 || req.feeType == 1) {
            //赠送和试用的申请  提交时清除文件
            req.fileList = [];
            req.signType = 0;
            req.contractNo = "";
          } else {
            //付费且不赠送的，签约时间清除
            req.contractDays = 0;
          }
        });
      }

      if (valid) {
        if (req.tempStorage == 1) {
          this.$confirm("确认提交吗?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning",
            center: true
          })
            .then(async () => {
              await this.commit(req);
            })
            .catch(e => {
              console.log(e);
            });
        } else {
          this.commit(req);
        }
      }
    },
    async commit(req) {
      // 防止重复提交
      this.preventDuplicate = true;
      var res = await addMallProdApply(req);
      var success = res.m == 1 && res.d.bizCode == 1;
      var message = res.m != 1 ? res.e : res.d.msg;
      var that = this;

      if (success) {
        that.$message({
          type: "success",
          message: req.tempStorage == 1 ? "提交成功!" : "保存成功！"
        });
        that.$router.push({
          name: "mallApplyList",
          query: { a: "1" }
        });
      } else {
        this.$message({
          type: "error",
          message: message
        });
      }
      this.preventDuplicate = false;
    },
    async changeFileHandle(data, datalist) {
      if (data.status == "ready") return;
      await uploadImg(data.raw).then(res => {
        if (res.err) {
          this.$message({
            type: "error",
            message: "不支持的文件类型!"
          });
          return;
        }
        if (!this.form.fileList) {
          this.form.fileList = [];
        }
        this.form.fileList.push({ name: res.fileName + "." + res.fileType, url: res.fullPath });
      });
    },
    removeFileHandle(data, fileList) {
      this.form.fileList = fileList;
    },

    giveDateChange(e) {
      this.form.startTime = e[0] + " 00:00:00";
      this.form.endTime = e[1] + " 00:00:00";

      this.form.giveDays = Math.floor(
        Math.abs(Date.parse(this.form.startTime) - Date.parse(this.form.endTime)) /
          (24 * 3600 * 1000) +
          1
      );

      this.form.contractDays = this.form.giveDays;
    },
    goBack() {
      this.$router.push({
        name: "mallApplyList",
        query: { a: "1" }
      });
    },
    onInput() {
      this.$forceUpdate();
    }
  }
};
</script>
<style>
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
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>