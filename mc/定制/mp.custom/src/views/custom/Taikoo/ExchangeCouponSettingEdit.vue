<template>
  <div class="app-container">
    <div class="mg-box" v-loading="pageLoading">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}{{ formData.id > 0 ? "编辑" : "新增" }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item
              label="权益配置名称"
              prop="settingName"
              class="wd-600"
              :rules="[{ required: true, message: '请输入权益配置名称', trigger: 'blur' }]"
            >
              <el-input
                type="textarea"
                :rows="2"
                placeholder="请输入权益配置名称"
                v-model="formData.settingName"
              >
              </el-input>
            </el-form-item>
            <el-form-item
              label="一级分类"
              prop="categoryId"
              class="wd-600"
              :rules="[{ required: true, message: '请选择一级分类', trigger: 'blur' }]"
            >
              <el-select
                v-model="formData.categoryId"
                placeholder="请选择一级分类"
                style="width: 100%"
                @change="categoryChange"
              >
                <el-option
                  v-for="item in categoryList"
                  :key="item.id"
                  :value="parseInt(item.id)"
                  :label="item.label"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item
              label="二级分类"
              prop="subCategoryId"
              v-if="formData.categoryId > 0"
              class="wd-600"
              :rules="[{ required: true, message: '请选择二级分类', trigger: 'blur' }]"
            >
              <el-select
                v-model="formData.subCategoryId"
                placeholder="请选择二级分类"
                style="width: 100%"
                @change="subCategoryChange"
              >
                <el-option
                  v-for="item in subCategoryList"
                  :key="item.id"
                  :value="parseInt(item.id)"
                  :label="item.label"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="前端展示" prop="show">
              <el-switch
                active-text="展示"
                inactive-text="隐藏"
                v-model="formData.show"
              ></el-switch>
            </el-form-item>
            <el-form-item label="是否支持邮寄" prop="postage">
              <el-switch
                active-text="支持"
                inactive-text="不支持"
                v-model="formData.postage"
              ></el-switch>
            </el-form-item>
            <el-form-item
              label="邮寄邮箱"
              class="wd-600"
              prop="email"
              v-if="formData.postage"
              :rules="[{ required: true, message: '请输入邮寄邮箱', trigger: 'blur' }]"
            >
              <el-input v-model="formData.email" placeholder="请输入邮寄邮箱"></el-input>
            </el-form-item>
            <el-form-item
              label="样式标签"
              prop="styleTags"
              class="wd-600"
              :rules="[{ required: true, message: '请选择样式标签', trigger: 'change' }]"
            >
              <el-select
                v-model="formData.styleTags"
                style="width: 100%"
                filterable
                clearable
                multiple
                placeholder="请选择"
              >
                <el-option
                  v-for="item in styleTags"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option>
              </el-select>
            </el-form-item>
            <!-- <el-form-item
              label="分组备注"
              prop="groupRemark"
              class="wd-600"
              v-if="formData.groupCode"
              :rules="[{ required: true, message: '请输入分组备注', trigger: 'blur' }]"
            >
              <el-input v-model="formData.groupRemark" placeholder="请输入分组备注"></el-input>
            </el-form-item> -->
            <el-form-item
              label="权重"
              prop="weight"
              :rules="[{ required: true, message: '请输入权重', trigger: 'blur' }]"
            >
              <el-input-number
                v-model="formData.weight"
                :min="0"
                :step="1"
                :precision="0"
              ></el-input-number>
              <span style="padding-left:8px;color:#ccc;">数值越小，显示越靠前</span>
            </el-form-item>
            <el-form-item
              label="库存"
              prop="stockCount"
              :rules="[{ required: true, message: '请输入库存', trigger: 'blur' }]"
            >
              <el-input-number
                v-model="formData.stockCount"
                :min="1"
                :step="1"
                :disabled="formData.id > 0 ? true : false"
                :precision="0"
                @change="sendStockChange()"
              ></el-input-number>
            </el-form-item>
            <el-form-item
              label="限购量"
              prop="exLimit"
              :rules="[{ required: true, message: '请输入限购量', trigger: 'blur' }]"
            >
              <el-input-number
                v-model="formData.exLimit"
                :min="0"
                :step="1"
                :precision="0"
              ></el-input-number>
              <span style="padding-left:8px;color:#ccc;"
                >该礼品单个用户可兑换数量,0 表示无限制</span
              >
            </el-form-item>

            <el-form-item
              label="展示时间"
              prop="showStartTime"
              class="wd-600"
              :rules="[{ required: true, message: '请选择有效期', trigger: 'blur' }]"
            >
              <custom-date-time
                ref="showTimeRef"
                v-model="formData"
                beginKey="showStartTime"
                endKey="showEndTime"
              ></custom-date-time>
            </el-form-item>

            <el-form-item
              label="兑券有效期"
              prop="exchangeStartTime"
              class="wd-600"
              :rules="[{ required: true, message: '请选择有效期', trigger: 'blur' }]"
            >
              <custom-date-time
                ref="exchangeTimeRef"
                v-model="formData"
                beginKey="exchangeStartTime"
                endKey="exchangeEndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item label="支持退款" prop="refundable">
              <el-switch
                active-text="支持"
                inactive-text="不支持"
                v-model="formData.refundable"
              ></el-switch>
            </el-form-item>
            <el-form-item
              label="列表图"
              prop="listPic"
              :rules="[{ required: true, message: '请上传详情页图片', trigger: 'blur' }]"
            >
              <customUpload
                :Iconfontsize="48"
                :ShowSty="listImgSty"
                :tipwidth="'320px'"
                :checkTip="'仅支持上传png/jpg/jpeg图片，且不可超过2MB'"
                fKey="listPic"
                v-model="formData"
              >
              </customUpload>
            </el-form-item>
            <el-form-item
              label="详情图"
              prop="detailPics"
              :rules="[{ required: true, message: '请上传详情页图片', trigger: 'blur' }]"
            >
              <customUpload
                :Iconfontsize="48"
                :ShowSty="listImgSty"
                :tipwidth="'320px'"
                :checkTip="'仅支持上传png/jpg/jpeg图片，且不可超过2MB'"
                fKey="detailPics"
                :multiple="true"
                v-model="formData"
              >
              </customUpload>
            </el-form-item>

            <el-form-item
              label="使用券类型"
              prop="useCouponType"
              class="wd-600"
              :rules="[{ required: true, message: '请选择使用券类型', trigger: 'blur' }]"
            >
              <el-select
                v-model="formData.useCouponType"
                placeholder="请选择使用券类型"
                style="width: 100%"
                @change="useCouponTypeChange"
              >
                <el-option :key="0" :value="0" label="第三方权益"></el-option>
                <el-option :key="1" :value="1" label="购物中心权益"></el-option>
              </el-select>
            </el-form-item>
            <div v-if="formData.useCouponType == 0">
              <el-form-item
                label="券"
                :rules="[{ required: true, message: '请选择券', trigger: 'blur' }]"
                prop="coupons"
              >
                <el-button @click="selectCoupon()" type="primary">选择券</el-button>
              </el-form-item>
              <el-form-item label="">
                <el-table :data="formData.coupons" class="wd-900" empty-text="暂未配置券">
                  <el-table-column label="券编号" align="center">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.ruleID }}
                      </el-form-item>
                    </template>
                  </el-table-column>

                  <el-table-column label="券名称" width="150" align="center">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.couponName }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="券类型">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.typeName }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="库存">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.storeCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="可用库存">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.storeOverCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="单次发放量" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'coupons[' + $index + '].sendCount'"
                        :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                        style="margin-bottom: 0px"
                      >
                        <el-input-number
                          v-model="row.sendCount"
                          :min="0"
                          :step="1"
                          :precision="0"
                          @change="sendCountChange($index)"
                        ></el-input-number>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="投放量" width="80">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.putInCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="剩余量" width="80">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.remainCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="一级标题" align="center" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].title'"
                      >
                        <el-input v-model="row.title" placeholder="券一级标题"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="二级标题" align="center" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].subTitle'"
                      >
                        <el-input v-model="row.subTitle" placeholder="券二级标题"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="券备注" align="center" width="160">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].remark'"
                      >
                        <el-input
                          type="textarea"
                          rows="2"
                          v-model="row.remark"
                          placeholder="请输入券备注"
                        ></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="60" fixed="right" align="center">
                    <template slot-scope="{ $index }">
                      <el-button type="text" size="small" @click="delCoupon($index)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>
            <div v-if="formData.useCouponType == 1">
              <el-form-item
                label="券"
                :rules="[{ required: true, message: '请配置券', trigger: 'blur' }]"
                prop="coupons"
              >
                <el-button @click="addCoupon()" type="primary">新增券</el-button>
              </el-form-item>
              <el-form-item label="">
                <el-table :data="formData.coupons" class="wd-900" empty-text="暂未配置券">
                  <el-table-column label="券编号" align="center" width="120">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].ruleNo'"
                        :rules="{ required: true, message: '请输入券编号', trigger: 'blur' }"
                      >
                        <el-input v-model="row.ruleNo" placeholder="券编号"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>

                  <el-table-column label="券名称" align="center" width="120">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].couponName'"
                        :rules="{ required: true, message: '请输入券名称', trigger: 'blur' }"
                      >
                        <el-input v-model="row.couponName" placeholder="券名称"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="单次发放量" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'coupons[' + $index + '].sendCount'"
                        :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                        style="margin-bottom: 0px"
                      >
                        <el-input-number
                          v-model="row.sendCount"
                          :min="0"
                          :step="1"
                          :precision="0"
                          @change="sendCountChange($index)"
                        ></el-input-number>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="投放量" width="80">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.putInCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="剩余量" width="80">
                    <template slot-scope="{ row }">
                      <el-form-item style="margin-bottom: 0px">
                        {{ row.remainCount }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="一级标题" align="center" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].title'"
                      >
                        <el-input v-model="row.title" placeholder="券一级标题"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="二级标题" align="center" width="150">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].subTitle'"
                      >
                        <el-input v-model="row.subTitle" placeholder="二级标题"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="券备注" align="center" width="160">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-bottom: 0px"
                        :prop="'coupons[' + $index + '].remark'"
                      >
                        <el-input
                          type="textarea"
                          rows="2"
                          v-model="row.remark"
                          placeholder="请输入券备注"
                        ></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="60" fixed="right" align="center">
                    <template slot-scope="{ $index }">
                      <el-button type="text" size="small" @click="delCoupon($index)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>
            <div v-if="formData.subCategoryId > 0">
              <el-form-item label="是否支持折扣价" prop="discount">
                <el-switch
                  active-text="支持"
                  inactive-text="不支持"
                  v-model="formData.discount"
                ></el-switch>
              </el-form-item>

              <el-form-item
                label="折扣价有效期"
                v-if="formData.discount"
                prop="discountStartTime"
                class="wd-600"
                :rules="[{ required: true, message: '请选择折扣价有效期', trigger: 'change' }]"
              >
                <custom-date-time
                  ref="showDiscountStartTimeRef"
                  v-model="formData"
                  beginKey="discountStartTime"
                  endKey="discountEndTime"
                ></custom-date-time>
              </el-form-item>

              <el-form-item
                label="兑换限制"
                :rules="[{ required: true, message: '请配置兑换限制', trigger: 'change' }]"
                prop="exchangeLimit"
              >
                <el-button @click="addLimit()" type="primary">添加</el-button>
              </el-form-item>
              <el-form-item label="">
                <el-table
                  :data="formData.exchangeLimit"
                  class="wd-900"
                  empty-text="暂未配置兑换限制"
                >
                  <el-table-column label="商场" align="center">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'exchangeLimit[' + $index + '].mallCode'"
                        :rules="[{ required: true, message: '请选择商场', trigger: 'blur' }]"
                      >
                        <el-select
                          v-model="row.mallCode"
                          placeholder="请选择商场"
                          @change="mallChange($event, row)"
                        >
                          <el-option
                            v-for="item in row.mallLevels"
                            :key="item.relatedMallCode"
                            :value="item.relatedMallCode"
                            :label="item.relatedMallName"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>

                  <el-table-column label="等级" width="150" align="center">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'exchangeLimit[' + $index + '].cardLevelId'"
                        :rules="[{ required: true, message: '请选择卡级', trigger: 'blur' }]"
                      >
                        <el-select v-model="row.cardLevelId" placeholder="请选择卡级">
                          <el-option
                            v-for="item in row.cardLevels"
                            :key="item.cardLevelId"
                            :value="item.cardLevelId"
                            :label="item.cardTypeName"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="实际积分值">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'exchangeLimit[' + $index + '].realBonus'"
                        :rules="[{ required: true, message: '请输入', trigger: 'blur' }]"
                      >
                        <el-input-number
                          v-model="row.realBonus"
                          :min="0"
                          :step="1"
                          :precision="0"
                        ></el-input-number>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="折扣积分值" v-if="formData.discount">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        :prop="'exchangeLimit[' + $index + '].lineBonus'"
                        :rules="[{ required: true, message: '请输入', trigger: 'blur' }]"
                      >
                        <el-input-number
                          v-model="row.lineBonus"
                          :min="0"
                          :step="1"
                          :precision="0"
                        ></el-input-number>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="120" fixed="right" align="center">
                    <template slot-scope="{ $index }">
                      <el-button type="text" size="small" @click="delLimit($index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>

            <el-form-item label="有效期" prop="exchangeRule">
              <!-- <quill-editor
                id="exchangeRule"
                ref="text"
                :value="formData.exchangeRule"
                v-model="formData.exchangeRule"
                class="myQuillEditor wd-900"
              /> -->
              <el-input
                class="wd-900"
                type="textarea"
                :rows="6"
                placeholder="请输入有效期"
                v-model="formData.exchangeRule"
              >
              </el-input>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="showSelectCouponVisible"
      append-to-body
    >
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUploadV3";
import customDateTime from "@/components/customDateTimeV2";
import coupon from "@/components/Coupon";
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import {
  CategoryList,
  ExchangeSetting,
  MemberSpLevels,
  SaveExchangeSetting
} from "@/api/taikoo-api";

export default {
  components: {
    customUpload,
    customDateTime,
    coupon,
    QuillEditor
  },
  data() {
    return {
      formData: {
        id: 0,
        categoryId: null,
        subCategoryId: null,
        show: true,
        weight: 0,
        exLimit: 0,
        listPic: null,
        detailPics: [],
        coupons: [],
        exchangeLimit: [],
        styleTag: "",
        styleTags: [], //样式标签
        postage: false, //是否支持邮寄
        email: null,
        discount: true, //是否支持折扣价
        groupCode: null, //分组编码
        groupRemark: null,
        useCouponType: 0 //使用券类型0：猫酷券 1:第三方券
      },
      categoryList: [],
      subCategoryList: [],
      memberLevels: [],
      listImgSty: { width: 148, height: 148 },
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      },
      showSelectCouponVisible: false,
      isCopy: false,
      pageLoading: false,
      styleTags: [
        { value: "到场礼赏", label: "到场礼赏" },
        { value: "私人定制旅行", label: "私人定制旅行" },
        { value: "每月限领四次", label: "每月限领四次" },
        { value: "每月重置剩余数量", label: "每月重置剩余数量" },
        { value: "同组不共享领取次数", label: "同组不共享领取次数" },
        { value: "此权益限领两次", label: "此权益限领两次" },
        { value: "此权益限领三次", label: "此权益限领三次" },
        { value: "每月限领一次", label: "每月限领一次" },
        { value: "VIP Lounge", label: "VIP Lounge" },
        { value: "一级业态-Hotel", label: "一级业态-Hotel" },
        { value: "一级业态-Hospital", label: "一级业态-Hospital" },
        { value: "一级业态-Pop Mart", label: "一级业态-Pop Mart" },
        { value: "一级业态-TRAVEL", label: "一级业态-TRAVEL" },
        { value: "一级业态-Others", label: "一级业态-Others" },
        { value: "二级业态-体检类", label: "二级业态-体检类" },
        { value: "二级业态-医美类", label: "二级业态-医美类" },
        { value: "二级业态-免费升级房型券", label: "二级业态-免费升级房型券" },
        { value: "二级业态-免费品酒会券", label: "二级业态-免费品酒会券" },
        { value: "二级业态-体验类", label: "二级业态-体验类" },
        { value: "二级业态-游玩类", label: "二级业态-游玩类" },
        { value: "二级业态-其他", label: "二级业态-其他" }
      ]
    };
  },
  async mounted() {
    this.pageLoading = true;
    this.formData.id = this.$route.query.id || "0";
    this.isCopy = this.$route.query.flag || 0;
    await this.loadInitData();
    this.getExchangeSetting();
    this.pageLoading = false;
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    useCouponTypeChange() {
      this.formData.coupons = [];
    },
    mallChange(ev, row) {
      row.cardLevelId = null;
      row.cardLevels = row.mallLevels.find(e => e.relatedMallCode == ev).memberLevels;
    },
    delLimit(index) {
      var coupon = this.formData.exchangeLimit[index];
      if (coupon != null) {
        this.formData.exchangeLimit.splice(index, 1);
      }
    },
    addLimit() {
      var limit = {
        mallCode: null,
        cardLevelId: null,
        realBonus: null,
        lineBonus: null,
        mallLevels: [],
        cardLevels: []
      };
      // 判断
      var limits = this.formData.exchangeLimit;
      var mallLevels = [];
      this.memberLevels.forEach(element => {
        console.log(element);
        var cardLevelCount = element.memberLevels.length;
        var currele = limits.filter(op => op.mallCode == element.relatedMallCode);
        if (currele.length < cardLevelCount) {
          mallLevels.push(element);
        }
      });

      // 卡级别总数
      if (mallLevels.length == 0) {
        this.$message.error("卡级已全部配置");
        return;
      }

      limit.mallLevels = this.memberLevels;
      this.formData.exchangeLimit.push(limit);
    },
    async loadMemberLevel(data) {
      try {
        var category = this.categoryList.find(option => option.id == data.categoryId);
        this.subCategoryList = category.children;
        let level_res = await MemberSpLevels({ subCategoryId: data.subCategoryId });
        console.log(1111, level_res, data);
        this.memberLevels = level_res.d.data;

        var limits = data.exchangeLimit;
        limits.forEach(element => {
          element.mallLevels = this.memberLevels;
          var matchLevel = this.memberLevels.find(e => e.relatedMallCode == element.mallCode);
          element.cardLevels = [];
          if (matchLevel != null) element.cardLevels = matchLevel.memberLevels;
        });
        return limits;
      } catch (ex) {
        console.log(ex);
      }
    },
    sendStockChange() {
      var coupons = this.formData.coupons;
      if (coupons != null && coupons.length > 0) {
        // 循环处理
        for (var i = 0; i < coupons.length; i++) {
          this.sendCountChange(i);
        }
      }
    },
    sendCountChange(index) {
      var coupon = this.formData.coupons[index];
      if (coupon != null) {
        // 单次发送量
        var sendCount = coupon.sendCount || 0;
        var putInCount = sendCount * (this.formData.stockCount || 0);
        if (putInCount > coupon.storeOverCount) {
          this.$message.error("该券可用库存不足");
          coupon.putInCount = "";
          coupon.sendCount = "";
          return;
        }
        coupon.putInCount = putInCount;
        coupon.remainCount = putInCount;
      }
    },
    delCoupon(index) {
      var coupon = this.formData.coupons[index];
      if (coupon != null) {
        this.formData.coupons.splice(index, 1);
      }
    },
    selectCoupon() {
      this.showSelectCouponVisible = true;
    },
    doSelectCoupon(data) {
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      var couponInfo = data.returnItem;
      console.log(couponInfo);
      if (this.formData.coupons != null) {
        if (this.formData.coupons.some(item => item.ruleID == couponInfo.ID)) {
          this.$message.error("该券已添加，请勿重复选择");
          return;
        }
      }
      if (this.deleteCouponRuleList != null) {
        var delCouponIndex = this.deleteCouponRuleList.findIndex(
          item => item.ruleID == couponInfo.ID //添加了已删除券
        );
        if (delCouponIndex > -1) {
          this.$message.error("该券已投放，请先删除保存配置后重新选择投放");
          return;
        }
      }
      this.formData.coupons.push({
        putID: 0,
        ruleID: couponInfo.ID, //券模板ID
        ruleNo: couponInfo.RuleNo, //券模板编号
        couponName: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        type: couponInfo.Type,
        typeName: couponInfo.TypeName,
        hasPwdForVerify: couponInfo.IsPwdForVerify,
        mallOrShopName: couponInfo.MallOrShopName,
        putInCount: "",
        remainCount: "",
        rewardCount: "",
        sendCount: "",
        couponYXQ: couponInfo.YXQ,
        isDel: false,
        title: "",
        subTitle: "",
        remark: ""
      });
      console.log("整理券信息：", couponInfo);
      this.showSelectCouponVisible = false;
    },
    addCoupon() {
      this.formData.coupons.push({
        putID: 0,
        ruleID: 0, //券模板ID
        ruleNo: "", //券模板编号
        couponName: null,
        type: 0,
        storeOverCount: 999999999,
        putInCount: "",
        remainCount: "",
        rewardCount: "",
        sendCount: "",
        isDel: false,
        title: "",
        subTitle: "",
        remark: ""
      });
    },
    async loadInitData() {
      let category_res = await CategoryList({});
      this.categoryList = category_res.d.data;
    },
    async subCategoryChange(e) {
      console.log(e);
      if (e) {
        let level_res = await MemberSpLevels({ subCategoryId: this.formData.subCategoryId });
        this.memberLevels = level_res.d.data;
        // 删除无需展示的mallCode
        var limits = this.formData.exchangeLimit;
        console.log(limits);
        if (limits != null && limits.length > 0) {
          this.formData.exchangeLimit = this.formData.exchangeLimit.filter(item => {
            console.log(item);
            return this.memberLevels.some(e => e.relatedMallCode === item.mallCode);
          });
          console.log(this.formData.exchangeLimit);
        }
      }
    },

    categoryChange(e) {
      var mall = this.categoryList.find(option => option.id == e);
      console.log(mall);
      this.subCategoryList = mall.children;
      this.formData.subCategoryId = null;
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getExchangeSetting() {
      if (this.formData.id > 0) {
        ExchangeSetting({ id: this.formData.id })
          .then(async response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                // load等级数据
                response.d.data.exchangeLimit = await this.loadMemberLevel(response.d.data);
                if (this.isCopy == 1) {
                  // copy
                  response.d.data.coupons = [];
                  response.d.data.id = 0;
                  response.d.data.groupCode = null;
                  response.d.data.groupRemark = null;
                }
                this.formData = _.cloneDeep(response.d.data);
                console.log("formData", this.formData);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    hasDuplicateCardLevelId(exchangeLimit) {
      const seenCardLevelIds = new Set();

      for (const element of exchangeLimit) {
        if (seenCardLevelIds.has(element.cardLevelId)) {
          return true; // 发现重复
        }
        seenCardLevelIds.add(element.cardLevelId);
      }
      return false; // 没有重复
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          console.log(this.formData);
          // 校验卡级别是否重复
          if (this.hasDuplicateCardLevelId(this.formData.exchangeLimit)) {
            this.$message.error("兑换限制中卡级不能重复");
            return;
          }
          SaveExchangeSetting({ ...this.formData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.push(`ExchangeCouponSettingList?mallid=${this.mallId}`);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.certificate-item {
  width: 346px;
  height: 242px;
  margin-top: 38px;
  position: relative;
}
.certificate-item img {
  width: 346px;
  height: 242px;
}
.certificate-item-content {
  position: absolute;
  top: 62px;
  left: 0;
}
.certificate-item-content .nickname {
  padding: 0 32px 10px;
  font-size: 12px;
  color: #000000;
  line-height: 18px;
  font-weight: 400;
}
.certificate-item-content .text {
  font-family: PingFangSC-Regular;
  font-size: 10px;
  color: #000000;
  line-height: 14px;
  font-weight: 400;
  padding: 0 18px;
  text-indent: 14px;
  margin-top: 5px;
}
</style>
