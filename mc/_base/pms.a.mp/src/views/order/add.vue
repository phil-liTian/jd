<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="0" finish-status="success" simple style="margin-top: 20px">
        <el-step v-if="orderId > 0" title="编辑工单" icon="el-icon-edit"></el-step>
        <el-step v-else title="创建工单" icon="el-icon-edit"></el-step>
        <el-step title="销管审核" icon="el-icon-user-solid"></el-step>
        <el-step title="完成" icon="el-icon-success"></el-step>
      </el-steps>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item prop="orderType" label="使用方式">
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
              <el-switch v-model="form.feeType" :active-value="1" :inactive-value="0"> </el-switch>
              <el-popover
                placement="top-start"
                width="200"
                trigger="hover"
                content="打开后，可申请合同外的产品赠送，审核通过后，即可上线。"
              >
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <div
              v-if="addType == 2"
              class="wd-1000"
              style="margin-left: 145px; margin-bottom: 20px"
            >
              <strong style="font-size: 18px">应用产品</strong>
            </div>
            <el-form-item v-if="addType == 2" label="选择集团" prop="groupIdList">
              <el-select
                v-model="form.groupIdList"
                style="width: 55%"
                placeholder="请选择集团"
                clearable
                filterable
                multiple
                :multiple-limit="20"
              >
                <el-option
                  v-for="item in groupBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="addType == 2" label="选择产品" prop="groupProdIdList">
              <div class="check-group" v-for="(item, index) in groupProdGroupList" :key="index">
                <el-checkbox
                  v-model="item.checked"
                  @change="handleCheckAllChange(index, 2)"
                  :indeterminate="item.isIndeterminate"
                  ><el-tag>{{ item.prodName }}</el-tag>
                </el-checkbox>
                <div v-for="(child, cindex) in item.categoryChild" :key="cindex" class="pd-l-25">
                  <template v-if="child.cprods.length">
                    <p>{{ child.cName }}</p>
                    <div>
                      <el-checkbox-group
                        v-model="item.ids"
                        @change="handleCheckedCitiesChange($event, index, 2)"
                      >
                        <el-checkbox
                          v-for="childItem in child.cprods"
                          :label="childItem.id"
                          @change="changeHandle($event, childItem.id, index, 2)"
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
            <div
              v-if="addType == 1"
              class="wd-1000"
              style="margin-left: 145px; margin-bottom: 20px"
            >
              <strong style="font-size: 18px">应用产品</strong>
            </div>
            <el-form-item v-if="addType == 1" label="选择项目" prop="mallIdList">
              <el-select
                v-model="form.mallIdList"
                style="width: 55%"
                placeholder="请选择项目"
                clearable
                filterable
                multiple
                :multiple-limit="20"
              >
                <el-option
                  v-for="item in mallBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name + ' - ' + getMallTypeText(item.mallType)"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="addType == 1" label="选择产品" prop="mallProdIdList">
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
            <div
              v-if="addType == 1"
              class="wd-1000"
              style="margin-left: 145px; margin-bottom: 20px"
            >
              <strong style="font-size: 18px">数据产品</strong>
            </div>
            <el-form-item v-if="addType == 1" label="选择BI项目组" prop="projectIdList">
              <el-select
                v-model="form.projectIdList"
                style="width: 55%"
                placeholder="请选择BI项目组"
                clearable
                filterable
                multiple
                :multiple-limit="20"
              >
                <el-option
                  v-for="item in projectBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="addType == 1" label="选择产品" prop="projectProdIdList">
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
              <el-date-picker type="date" v-model="form.startTime" placeholder="选择日期" />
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
                placeholder="请输入合同编号"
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
              ></el-input>
            </el-form-item>
            <el-form-item
              label="申请人"
              prop="applicantName"
            >
              <el-input
                class="wd-400"
                v-model="form.applicantName"
                placeholder="请输入申请人姓名"
                maxlength="30"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.push({ name: 'orderList' })">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit">提交工单</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="产品开通校验" :visible.sync="dialogVisible" @close="dialogVisible = false">
      <div :hidden="relationList.length == 0" style="margin-left: 10px; margin-bottom: 20px">
        <span>以下产品需开通另一款产品才可使用，请确认是否直接开通</span>
      </div>
      <el-table
        :hidden="relationList.length == 0"
        title="产品依赖"
        ref="relationList"
        :data="relationList"
      >
        <el-table-column label="开通产品" width="200">
          <template slot-scope="scope">
            <span>{{ scope.row.prodName }}</span>
          </template>
        </el-table-column>
        <el-table-column label="依赖产品" width="200">
          <template slot-scope="scope">
            <span>{{ scope.row.relationName }}</span>
          </template>
        </el-table-column>
      </el-table>

      <div
        :hidden="repeatList.length == 0"
        style="margin-left: 10px; margin-bottom: 20px; margin-top: 20px"
      >
        <span>以下产品因存在开通历史，审核可能不通过，请确认是否继续开通</span>
      </div>
      <el-table
        :hidden="repeatList.length == 0"
        title="重复开通"
        ref="repeatList"
        :data="repeatList"
      >
        <el-table-column prop="orderItemNo" label="订单编号" width="200">
          <template slot-scope="scope">
            <el-link type="primary" @click="gotoOrderItem(scope.row.orderItemNo)">{{
              scope.row.orderItemNo
            }}</el-link>
          </template>
        </el-table-column>
        <el-table-column prop="prodName" label="产品" width="150" />
        <el-table-column prop="mallId" label="项目" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.mallId > 0 ? '[' + scope.row.mallId + ']' + scope.row.mallName : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column prop="groupId" label="集团" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.groupId > 0 ? '[' + scope.row.groupId + ']' + scope.row.groupName : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column prop="projectId" label="BI项目组" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.projectId > 0
                  ? '[' + scope.row.projectId + ']' + scope.row.projectName
                  : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column prop="orderType" label="订单类型" width="150">
          <template slot-scope="scope">
            <div v-html="showEnumData.prodOrderType[scope.row.orderType]" />
          </template>
        </el-table-column>
        <el-table-column prop="approveStatus" label="审核状态" width="150">
          <template slot-scope="scope">
            <div v-html="showEnumData.prodOrderApproveStatus[scope.row.approveStatus]" />
          </template>
        </el-table-column>
        <el-table-column prop="onlineTime" label="上线时间" width="200" />
      </el-table>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取消开通</el-button>
        <el-button type="primary" @click="dilagConfirm">继续开通</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getMallBriList, getGroupBriList, getProjectBriList } from "@/api/service";
import { getProductBriList, getProductSimList } from "@/api/product";
import { getCategoryList } from "@/api/prodcategory";
import { uploadImg } from "@/utils/img";
import enumData from "@/utils/enum";
import _ from "lodash";
import {
  getOrderInfo,
  getOrderItemList,
  addFreeOrder,
  addFeeOrder,
  updateFreeOrder,
  updateFeeOrder
} from "@/api/order";
export default {
  components: { System },
  data() {
    return {
      form: {
        orderType: 2,
        groupIdList: [],
        mallIdList: [],
        projectIdList: [],
        groupProdIdList: [],
        mallProdIdList: [],
        projectProdIdList: [],
        signType: 1,
        contractDays: null,
        contractNo: "",
        fileList: [],
        giveDateRange: [],
        giveDays: 0,
        applicantName:this.$store.getters.userInfo.NickName
      },
      rules: {
        orderType: [{ required: true, message: "请选择使用方式", trigger: "blur" }],
        groupIdList: [{ required: true, message: "请选择集团", trigger: "blur" }],
        // mallIdList: [{ required: true, message: "请选择项目", trigger: "blur" }],
        // projectIdList: [{ required: true, message: "请选择集团", trigger: "blur" }],
        groupProdIdList: [{ required: true, message: "请选择产品", trigger: "blur" }],
        // mallProdIdList: [{ required: true, message: "请选择产品", trigger: "blur" }],
        // projecProdIdList: [{ required: true, message: "请选择产品", trigger: "blur" }],
        startTime: [{ required: true, message: "请选择开始日期", trigger: "blur" }],
        signType: [{ required: true, message: "请选择签约类型", trigger: "blur" }],
        contractDays: [
          { required: true, message: "请输入签约时长", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字" }
        ],
        fileList: [{ required: true, message: "请上传附件", trigger: "blur" }],
        contractNo: [{ required: true, message: "请输入合同编号", trigger: "blur" }],
        giveDateRange: [{ required: true, message: "请选择赠送时长", trigger: "blur" }],
        remark: [{ required: true, message: "请输入赠送说明", trigger: "blur" }],
        applicantName: [{ required: true, message: "请输入申请人姓名", trigger: "blur" }]
      },
      showEnumData: {},
      addType: 2,
      orderId: 0,
      orderInfo: {},
      prodSimList: [],
      prodProbationSimList: [],
      categoryList: [],
      // 集团、项目、项目下拉数据
      groupBriList: [],
      mallBriList: [],
      projectBriList: [],
      //集团、项目、项目 产品分组数据
      groupProdGroupList: [],
      mallProdGroupList: [],
      projectProdGroupList: [],

      request: {},
      saveMethod: addFreeOrder,
      dialogVisible: false,
      relationList: [],
      repeatList: []
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  async mounted() {
    this.addType = this.$route.query.addType;
    this.orderId = this.$route.query.orderId;
    await this.getOrder();
    await this.LoadSelectData();
  },
  methods: {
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
        case 2:
          let { groupProdGroupList } = this;
          let { id: groupid, ids: groupids } = groupProdGroupList[index];

          if (val && pid != groupid && !groupids.includes(groupid)) {
            groupids = [...groupids, groupid];
          }

          groupProdGroupList[index].ids = [...groupids];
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

      //this.$forceUpdate();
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
        case 2:
          let { groupProdGroupList } = this;
          let gm = groupProdGroupList[index] || { categoryChild: [] };
          let { checked: gchecked } = groupProdGroupList[index];
          let garr = gm.categoryChild.reduce((init, item) => init.concat(item.cprods), []);
          let gidsarr = garr.map(item => item.id);

          groupProdGroupList[index].ids = gchecked ? [...gidsarr] : [];
          groupProdGroupList[index].isIndeterminate = false;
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
        case 2:
          let { groupProdGroupList } = this;
          let { categoryChild: groupCategoryChild } = groupProdGroupList[index];
          let groupCprods = groupCategoryChild.reduce((init, item) => init.concat(item.cprods), []);
          let groupLength = groupProdGroupList[index].ids.length;

          groupProdGroupList[index].checked = groupLength == groupCprods.length;
          groupProdGroupList[index].isIndeterminate =
            groupLength > 0 && groupLength < groupCprods.length;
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

      //加载产品下拉数据
      getProductSimList({}).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.prodSimList = res.d.data;
          this.prodProbationSimList = res.d.data.filter(obj => {
            return obj.isProbation == 1;
          });
          this.onOrderTypeChange(this.form.orderType);
        }
      });
      //加载项目下拉数据
      getMallBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载集团下拉数据
      getGroupBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.groupBriList = res.d.data;
        }
      });

      // 加载项目下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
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

    // 加载订单数据
    async getOrder() {
      if (this.orderId > 0) {
        //订单主表
        var orderRes = await getOrderInfo({ id: this.orderId });
        if (orderRes.m == 1 && orderRes.d.bizCode == 1) {
          this.orderInfo = orderRes.d.data;
          this.form.orderType = orderRes.d.data.orderType;
          this.form.feeType = orderRes.d.data.feeType;
          this.form.startTime = orderRes.d.data.startTime;
          this.form.signType = orderRes.d.data.signType;
          this.form.contractDays = orderRes.d.data.contractDays;
          this.form.contractNo = orderRes.d.data.contractNo;
          this.form.remark = orderRes.d.data.remark;
          this.form.giveDateRange = [orderRes.d.data.giveStartTime, orderRes.d.data.giveEndTime];
          this.form.giveDays = this.form.contractDays;
          if (orderRes.d.data.orderType == 2) {
            this.form.fileList = orderRes.d.data.fileList;
          }
        }
        //订单明细（开通的产品明细）
        var orderItemListRes = await getOrderItemList({ prodOrderId: this.orderId });
        if (orderItemListRes.m == 1 && orderItemListRes.d.bizCode == 1) {
          //集团
          var groupIds = orderItemListRes.d.data
            .filter(x => {
              return x.groupId > 0;
            })
            .map(function (x) {
              return x.groupId;
            });
          var groupProdIds = orderItemListRes.d.data
            .filter(x => {
              return x.groupId > 0;
            })
            .map(function (x) {
              return x.prodId;
            });
          //项目
          var mallIds = orderItemListRes.d.data
            .filter(x => {
              return x.mallId > 0;
            })
            .map(function (x) {
              return x.mallId;
            });
          var mallProdIds = orderItemListRes.d.data
            .filter(x => {
              return x.mallId > 0;
            })
            .map(function (x) {
              return x.prodId;
            });
          //项目组
          var projectIds = orderItemListRes.d.data
            .filter(x => {
              return x.projectId > 0;
            })
            .map(function (x) {
              return x.projectId;
            });
          var projectProdIds = orderItemListRes.d.data
            .filter(x => {
              return x.projectId > 0;
            })
            .map(function (x) {
              return x.prodId;
            });

          //判断是羡慕产品还是集团产品
          if (groupIds.length > 0) {
            this.addType = 2;
            groupIds.forEach(x => {
              if (this.form.groupIdList.indexOf(x) < 0) {
                this.form.groupIdList.push(x);
              }
            });
            groupProdIds.forEach(x => {
              if (this.form.groupProdIdList.indexOf(x) < 0) {
                this.form.groupProdIdList.push(x);
              }
            });
          } else {
            this.addType = 1;
            mallIds.forEach(x => {
              if (this.form.mallIdList.indexOf(x) < 0) {
                this.form.mallIdList.push(x);
              }
            });
            mallProdIds.forEach(x => {
              if (this.form.mallProdIdList.indexOf(x) < 0) {
                this.form.mallProdIdList.push(x);
              }
            });
            projectIds.forEach(x => {
              if (this.form.projectIdList.indexOf(x) < 0) {
                this.form.projectIdList.push(x);
              }
            });
            projectProdIds.forEach(x => {
              if (this.form.projectProdIdList.indexOf(x) < 0) {
                this.form.projectProdIdList.push(x);
              }
            });
          }
        }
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
            //把运营平台添加到cprods里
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
        if (prodLabel == 2) {
          let inters = this.form.groupProdIdList.filter(x => {
            return childIds.indexOf(x) >= 0;
          });
          prod.ids = inters;
          if (inters.length == childIds.length) {
            prod.checked = true;
          }
          this.groupProdGroupList.push(prod);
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
    onSubmit() {
      var f = this.form;
      f.mallProdIdList = [];
      f.projectProdIdList = [];
      f.groupProdIdList = [];
      this.mallProdGroupList.forEach(val => {
        if (val.ids.length > 0) {
          f.mallProdIdList = f.mallProdIdList.concat(val.ids);
        }
      });
      this.projectProdGroupList.forEach(val => {
        if (val.ids.length > 0) {
          f.projectProdIdList = f.projectProdIdList.concat(val.ids);
        }
      });
      this.groupProdGroupList.forEach(val => {
        if (val.ids.length > 0) {
          f.groupProdIdList = f.groupProdIdList.concat(val.ids);
        }
      });
      
      this.$refs.form.validate(async val => {
        if (val != true) return;
        var req = this.form;
        if (req.groupIdList && req.groupIdList.length > 0) {
          req.groupList = this.groupBriList.filter(obj => {
            return req.groupIdList.indexOf(obj.id) >= 0;
          });
        } else {
          req.groupList = [];
        }
        if (req.mallIdList && req.mallIdList.length > 0) {
          req.mallList = this.mallBriList.filter(obj => {
            return req.mallIdList.indexOf(obj.id) >= 0;
          });
        } else {
          req.mallList = [];
        }
        if (req.projectIdList && req.projectIdList.length > 0) {
          req.projectList = this.projectBriList.filter(obj => {
            return req.projectIdList.indexOf(obj.id) >= 0;
          });
        } else {
          req.projectList = [];
        }
        if (
          req.addType == 1 &&
          (req.mallIdList == null || req.projectIdList.length == 0) &&
          (req.projectIdList == null || req.projectIdList.length == 0)
        ) {
          this.$message.error("请选择项目或BI项目组");
          return;
        }
        if (req.groupProdIdList && req.groupProdIdList.length > 0) {
          req.groupProdList = this.prodSimList.filter(obj => {
            return req.groupProdIdList.indexOf(obj.id) >= 0;
          });
          if (req.groupProdList != null && req.groupProdList.length > 0) {
            req.groupProdList.forEach(element => {
              element.code = element.prodCode;
              element.name = element.prodName;
            });
          }
        } else {
          req.groupProdList = [];
        }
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
        if (
          req.addType == 1 &&
          (req.mallProdIdList == null || req.mallProdIdList.length == 0) &&
          (req.projectProdIdList == null || req.projectProdIdList.length == 0)
        ) {
          this.$message.error("请选择产品");
          return;
        }

        this.request = req;
        this.$confirm("确认提交吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        })
          .then(async () => {
            var res = {};
            var success = true;
            var message = "";
            if (this.orderId > 0) {
              req.orderId = this.orderId;
              if (req.orderType == 1) {
                req.startTime = this.moment(req.startTime).format("YYYY-MM-DD HH:mm:ss");
                this.saveMethod = updateFreeOrder;
              } else {
                this.saveMethod = updateFeeOrder;
              }
            } else {
              if (req.orderType == 1) {
                req.startTime = this.moment(req.startTime).format("YYYY-MM-DD HH:mm:ss");
                this.saveMethod = addFreeOrder;
              } else {
                this.saveMethod = addFeeOrder;
              }
            }
            res = await this.saveMethod(req);
            success = res.m == 1 && res.d.bizCode == 1;
            message = res.m != 1 ? res.e : res.d.msg;
            var that = this;
            if (success) {
              that.$message({
                type: "success",
                message: "提交成功!"
              });
              setTimeout(function () {
                that.$router.push({ name: "orderList" });
              }, 1000);
            } else {
              if (res.m == 1 && res.d.bizCode == 501) {
                this.relationList = res.d.data.productRelations;
                this.repeatList = res.d.data.productRepeats;
                this.dialogVisible = true;
              } else {
                this.$message({
                  type: "error",
                  message: message
                });
                console.log(message);
              }
            }
          })
          .catch(e => {
            console.log(e);
          });
      });
    },

    async dilagConfirm() {
      if (this.saveMethod == null) {
        return;
      }
      var req = this.request;
      req.secondSubmit = true;
      var res = await this.saveMethod(req);
      var success = res.m == 1 && res.d.bizCode == 1;
      var message = res.m != 1 ? res.e : res.d.msg;
      var that = this;
      if (success) {
        this.dialogVisible = false;
        this.saveMethod = null;

        that.$message({
          type: "success",
          message: "提交成功!"
        });
        setTimeout(function () {
          that.$router.push({ name: "orderList" });
        }, 500);
      } else {
        this.$message({
          type: "error",
          message: message
        });
        console.log(message);
      }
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
    gotoOrderItem(val) {
      this.$router.push({ name: "itemlist", query: { orderItemNo: val } });
    },
    getMallTypeText(mallType) {
      return mallType == 1 ? "正式" : "测试";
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