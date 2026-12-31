<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-steps :active="tab" align-center>
          <el-step title="基本设置"></el-step>
          <el-step title="奖励配置"></el-step>
        </el-steps>
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px" v-if="tab == 1">
            <el-form-item
              label="活动名称："
              prop="Name"
              class="wd-600"
              :rules="[{ required: true, message: '请填写活动名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.Name" placeholder="请填写活动名称"></el-input>
            </el-form-item>
            <el-form-item
              label="列表图："
              prop="MainPicture"
              :rules="[{ required: true, message: '请选择列表图', trigger: 'change' }]"
            >
              <custom-upload
                :height="473"
                :width="512"
                :check="false"
                :ShowSty="{
                  width: 128,
                  height: 118
                }"
                fKey="MainPicture"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为512PX*473PX的图片</span
              >
            </el-form-item>
            <el-form-item
              label="背景图："
              prop="Background"
              :rules="[{ required: true, message: '请选择背景图', trigger: 'change' }]"
            >
              <custom-upload
                :height="1624"
                :width="750"
                :check="false"
                :ShowSty="{
                  width: 187,
                  height: 406
                }"
                fKey="Background"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为750PX*1624PX的图片</span
              >
            </el-form-item>
            <el-form-item
              prop="Pictures"
              label="详情图"
              :rules="[{ required: true, message: '请选择详情图', trigger: 'change' }]"
            >
              <div style="display: block; overflow: hidden; margin-bottom: 10px">
                <div class="imgBlock" v-for="(url, index) in formData.Pictures" :key="url">
                  <img style="width: 133px; height: 142px" :src="formatImgUrl(url)" :fit="url" />
                  <i class="el-icon-delete" @click="formData.Pictures.splice(index, 1)"></i>
                </div>

                <custom-upload
                  :height="566"
                  :width="533"
                  :check="false"
                  :ShowSty="{
                    width: 133,
                    height: 142
                  }"
                  fKey="Picture"
                  v-model="formData"
                  @change="pictureChange"
                  style="float: left"
                ></custom-upload>
              </div>

              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为533PX*566PX的图片</span
              >
            </el-form-item>
            <el-form-item
              label="规则："
              prop="Rule"
              :rules="[{ required: true, message: '请填写活动规则', trigger: 'change' }]"
            >
              <quill-editor
                id="rule"
                ref="rule"
                v-model="formData.Rule"
                class="myQuillEditor wd-800"
                :height="220"
              >
              </quill-editor>
            </el-form-item>
            <el-form-item label="权重：" prop="Rank" class="wd-600">
              <el-input v-model="formData.Rank" placeholder="" type="Number"></el-input>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <!-- <el-button size="medium" type="primary" @click="submitForm">保存</el-button> -->
              <el-button size="medium" type="primary" @click="nextTab(2)">下一步</el-button>
            </el-form-item>
          </el-form>
          <el-form ref="formData" :model="formData" label-width="180px" v-if="tab == 2">
            <h2 id="unicode-">分享奖励</h2>
            <hr />
            <el-form-item label="奖励上限：" class="wd-600" prop="ReceiveReward.RewardUpperLimit">
              <el-input-number
                v-model="formData.ReceiveReward.RewardUpperLimit"
                :min="0"
                label="填写奖励上限"
              ></el-input-number>
              <span
                class="el-upload__tip"
                style="color: #f56c6c;  padding: 10px; border-radius: 4px"
                >0或者不填表示不限制</span
              >
            </el-form-item>
            <el-form-item
              label="累计人数得奖励："
              class="wd-600"
              prop="ReceiveReward.Count"
              :rules="[{ required: true, message: '请填写分享人数', trigger: 'blur' }]"
            >
              <el-input-number
                v-model="formData.ReceiveReward.Count"
                :min="1"
                label="请填写分享人数"
              ></el-input-number>
            </el-form-item>
            <el-form-item label="是否奖励积分：" class="wd-600" prop="ReceiveReward.HasRewardBonus">
              <el-switch v-model="formData.ReceiveReward.HasRewardBonus"> </el-switch>
            </el-form-item>
            <el-form-item
              label="奖励积分："
              class="wd-600"
              v-if="formData.ReceiveReward && formData.ReceiveReward.HasRewardBonus"
              prop="ReceiveReward.RewardBonus"
              :rules="[{ required: true, message: '请填写积分', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.ReceiveReward.RewardBonus"
                placeholder="积分"
                type="Number"
              ></el-input>
            </el-form-item>
            <el-form-item label="是否奖励券：" class="wd-600" prop="isRewardCoupon">
              <el-switch v-model="formData.ReceiveReward.HasRewardCoupon"> </el-switch>
            </el-form-item>
            <el-form-item
              label="券："
              class="wd-600"
              :rules="[
                {
                  validator: rewardCouponValidator,
                  message: '请选择券',
                  trigger: 'change'
                }
              ]"
              prop="ReceiveReward.CouponRuleList"
              v-if="formData.ReceiveReward.HasRewardCoupon"
            >
              <el-button @click="selectCoupon(1)" type="primary">选择券</el-button>
            </el-form-item>
            <el-form-item label="" v-if="formData.ReceiveReward.HasRewardCoupon">
              <el-table
                :data="formData.ReceiveReward.CouponRuleList.filter(x => !x.HasDel)"
                style="width: 90%"
                empty-text="暂未配置参数"
              >
                <el-table-column label="券编号" align="center" width="70">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.RuleID }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="券名称">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Name }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="可用库存" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.StoreOverCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="投放量" width="150" align="center">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      v-if="row.PutID <= 0"
                      :prop="'ReceiveReward.CouponRuleList[' + $index + '].PutInCount'"
                      :rules="{ required: true, message: '请输入投放量', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                      width="100"
                    >
                      <el-input
                        v-model="row.PutInCount"
                        placeholder="请输入投放量"
                        style="width: 100px"
                        type="number"
                        @change="putInCountChange(1, $index)"
                      ></el-input>
                    </el-form-item>
                    <el-form-item style="margin-bottom: 0px" v-else>
                      <el-link type="primary" @click="showModify(1, $index)"
                        >{{ row.PutInCount }} &nbsp;&nbsp;<i class="el-icon-edit"></i
                      ></el-link>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="剩余量" align="center" width="70">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.RemainCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="单次发放量" width="150" align="center">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'ReceiveReward.CouponRuleList[' + $index + '].RewardCount'"
                      :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.RewardCount"
                        placeholder="请输入单次发放量"
                        style="width: 100px"
                        type="number"
                      >
                      </el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="180"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="{ $index }">
                    <el-button type="text" size="small" @click="delCoupon(1, $index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item
              label="是否奖励抽奖机会："
              class="wd-600"
              prop="ReceiveReward.HasRewardGame"
            >
              <el-switch v-model="formData.ReceiveReward.HasRewardGame"> </el-switch>
            </el-form-item>
            <el-form-item
              label="抽奖机会："
              class="wd-600"
              :rules="[{ required: true, message: '请选择抽奖机会', trigger: 'change' }]"
              prop="ReceiveReward.RewardGameList"
              v-if="formData.ReceiveReward.HasRewardGame"
            >
              <el-button @click="selectGame(1)" type="primary">添加抽奖机会</el-button>
            </el-form-item>
            <el-form-item label="" v-if="formData.ReceiveReward.HasRewardGame">
              <el-table
                :data="formData.ReceiveReward.RewardGameList"
                style="width: 90%"
                empty-text="暂未配置参数"
              >
                <el-table-column label="游戏类型" align="center" width="100">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.TypeName }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏名称" align="center" width="150">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Name }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏ID" align="center" width="100">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Id }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏有效期" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.EStartTime }}至
                      {{ row.EEndTime }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏机会" width="150">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'ReceiveReward.RewardGameList[' + $index + '].RewardCount'"
                      :rules="{ required: true, message: '请输入单次奖励机会', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.RewardCount"
                        placeholder="请输入单次奖励机会"
                        style="width: 100px"
                        type="number"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="100"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="{ $index }">
                    <el-button
                      type="text"
                      size="small"
                      @click="formData.ReceiveReward.RewardGameList.splice($index, 1)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <h2 id="unicode-">核销奖励</h2>
            <hr />
            <el-form-item label="奖励上限：" class="wd-600" prop="WriteOffReward.RewardUpperLimit">
              <el-input-number
                v-model="formData.WriteOffReward.RewardUpperLimit"
                :min="0"
                label="填写奖励上限"
              ></el-input-number>
              <span
                class="el-upload__tip"
                style="color: #f56c6c;  padding: 10px; border-radius: 4px"
                >0或者不填表示不限制</span
              >
            </el-form-item>
            <el-form-item
              label="累计人数得奖励："
              class="wd-600"
              prop="WriteOffReward.Count"
              :rules="[{ required: true, message: '请填写分享人数', trigger: 'blur' }]"
            >
              <el-input-number
                v-model="formData.WriteOffReward.Count"
                :min="1"
                label="请填写分享人数"
              ></el-input-number>
            </el-form-item>
            <el-form-item
              label="是否奖励积分："
              class="wd-600"
              prop="WriteOffReward.HasRewardBonus"
            >
              <el-switch v-model="formData.WriteOffReward.HasRewardBonus"> </el-switch>
            </el-form-item>
            <el-form-item
              label="奖励积分："
              class="wd-600"
              v-if="formData.WriteOffReward && formData.WriteOffReward.HasRewardBonus"
              prop="WriteOffReward.RewardBonus"
              :rules="[{ required: true, message: '请填写积分', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.WriteOffReward.RewardBonus"
                placeholder="积分"
                type="Number"
              ></el-input>
            </el-form-item>
            <el-form-item label="是否奖励券：" class="wd-600" prop="WriteOffReward.HasRewardCoupon">
              <el-switch v-model="formData.WriteOffReward.HasRewardCoupon"> </el-switch>
            </el-form-item>
            <el-form-item
              label="券："
              class="wd-600"
              :rules="[
                {
                  validator: rewardCouponValidator,
                  message: '请选择券',
                  trigger: 'change'
                }
              ]"
              prop="WriteOffReward.CouponRuleList"
              v-if="formData.WriteOffReward.HasRewardCoupon"
            >
              <el-button @click="selectCoupon(2)" type="primary">选择券</el-button>
            </el-form-item>
            <el-form-item label="" v-if="formData.WriteOffReward.HasRewardCoupon">
              <el-table
                :data="formData.WriteOffReward.CouponRuleList.filter(x => !x.HasDel)"
                style="width: 90%"
                empty-text="暂未配置参数"
              >
                <el-table-column label="券编号" align="center" width="70">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.RuleID }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="券名称">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Name }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="可用库存" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.StoreOverCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="投放量" width="150" align="center">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      v-if="row.PutID <= 0"
                      :prop="'WriteOffReward.CouponRuleList[' + $index + '].PutInCount'"
                      :rules="{ required: true, message: '请输入投放量', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                      width="100"
                    >
                      <el-input
                        v-model="row.PutInCount"
                        placeholder="请输入投放量"
                        style="width: 100px"
                        type="number"
                        @change="putInCountChange(2, $index)"
                      ></el-input>
                    </el-form-item>
                    <el-form-item style="margin-bottom: 0px" v-else>
                      <el-link type="primary" @click="showModify(2, $index)"
                        >{{ row.PutInCount }} &nbsp;&nbsp;<i class="el-icon-edit"></i
                      ></el-link>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="剩余量" align="center" width="70">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.RemainCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="单次发放量" width="150" align="center">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'WriteOffReward.CouponRuleList[' + $index + '].RewardCount'"
                      :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.RewardCount"
                        placeholder="请输入单次发放量"
                        style="width: 100px"
                        type="number"
                      >
                      </el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="180"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="{ $index }">
                    <el-button type="text" size="small" @click="delCoupon(2, $index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item
              label="是否奖励抽奖机会："
              class="wd-600"
              prop="WriteOffReward.HasRewardGame"
            >
              <el-switch v-model="formData.WriteOffReward.HasRewardGame"> </el-switch>
            </el-form-item>
            <el-form-item
              label="抽奖机会："
              class="wd-600"
              :rules="[{ required: true, message: '请选择抽奖机会', trigger: 'change' }]"
              prop="WriteOffReward.RewardGameList"
              v-if="formData.WriteOffReward.HasRewardGame"
            >
              <el-button @click="selectGame(2)" type="primary">添加抽奖机会</el-button>
            </el-form-item>
            <el-form-item label="" v-if="formData.WriteOffReward.HasRewardGame">
              <el-table
                :data="formData.WriteOffReward.RewardGameList"
                style="width: 90%"
                empty-text="暂未配置参数"
              >
                <el-table-column label="游戏类型" align="center" width="100">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.TypeName }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏名称" align="center" width="150">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Name }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏ID" align="center" width="100">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.Id }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏有效期" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.EStartTime }}至
                      {{ row.EEndTime }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="游戏机会" width="150">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'WriteOffReward.RewardGameList[' + $index + '].RewardCount'"
                      :rules="{ required: true, message: '请输入单次奖励机会', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.RewardCount"
                        placeholder="请输入单次奖励机会"
                        style="width: 100px"
                        type="number"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="100"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="{ $index }">
                    <el-button
                      type="text"
                      size="small"
                      @click="formData.WriteOffReward.RewardGameList.splice($index, 1)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="nextTab(1)">上一步</el-button>
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog width="80%" title="选择券" :visible.sync="showSelectCouponVisible" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>
    <el-dialog width="600" title="修改券投放量" :visible.sync="modifyDialogVisible" append-to-body>
      <el-form :model="modifyFormData" label-position="right" label-width="150px">
        <el-form-item label="调整投放量：">
          <el-input-number v-model="modifyFormData.count"></el-input-number>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >正数为增加数量,负数为减少数量</span
          >
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="modifyDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doModify">确 定</el-button>
      </span>
    </el-dialog>
    <!-- 游戏组件 -->
    <el-dialog :title="'选择游戏机会'" :visible.sync="dialogGameInfoVisible" width="1000px;">
      <iframe
        v-if="dialogGameInfoVisible"
        :src="iframeSrc"
        id="pageIframe"
        ref="pageIframe"
        @load="loadHandle"
        style="width: 100%; min-height: 500px; border: 0 none; overflow-y: scroll"
      ></iframe>

      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogGameInfoVisible = false">取 消</el-button>
        <el-button type="primary" @click="confirmGameHandle">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";

import { getInviteNewActivity, updateInviteNewActivity } from "@/api/xtd-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      tab: 1,
      formData: {
        ID: 0,
        Name: "",
        Background: "",
        Rule: "",
        Rank: 0,
        Picture: "",
        Pictures: [],
        MainPicture: "",
        ReceiveReward: {
          HasRewardBonus: false,
          HasRewardCoupon: false,
          RewardBonus: "",
          CouponRuleList: [],
          HasRewardGame: false,
          RewardGameList: [],
          Count: 1,
          RewardUpperLimit: ""
        },
        WriteOffReward: {
          HasRewardBonus: false,
          HasRewardCoupon: false,
          RewardBonus: "",
          CouponRuleList: [],
          HasRewardGame: false,
          RewardGameList: [],
          Count: 1,
          RewardUpperLimit: ""
        }
      },
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          "&platformsToShow=1&orgurl="
      },
      shopData: [],
      showSelectCouponVisible: false,
      selectCouponType: 0,
      selectCouponIndex: null,
      selectGameType: 0,
      modifyDialogVisible: false,
      modifyFormData: {
        count: 0
      },
      dialogGameInfoVisible: false,
      iframeSrc:
        process.env.VUE_APP_IFRAME_GAME_SRC +
        "?mallID=" +
        this.$store.getters.mallId +
        "&channelNo=23",
      gameSelected: null
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getActivity();
    this.getShopData();
    this.listenerGameComponent();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    loadHandle(e) {
      debugger;
      let LuckDrawType = 0;
      e.target.contentWindow.postMessage(
        {
          type: "mp-pagemessage",
          fromSource: { LuckDrawType }
        },
        "*"
      );
    },
    confirmGameHandle() {
      debugger;
      if (this.gameSelected && this.gameSelected.Id && this.gameSelected.Id > 0) {
        if (this.selectGameType == 1) {
          var rewardGameList = this.formData.ReceiveReward.RewardGameList || [];
          let selectGame = rewardGameList.find(c => c.Id == this.gameSelected.Id);
          if (selectGame && selectGame.Id > 0) {
            this.$message.warning("当前游戏机会已添加");
            return;
          }
          rewardGameList.push({ ...this.gameSelected });
          this.formData.ReceiveReward.RewardGameList = rewardGameList;
        } else if (this.selectGameType == 2) {
          var rewardGameList = this.formData.WriteOffReward.RewardGameList || [];
          let selectGame = rewardGameList.find(c => c.Id == this.gameSelected.Id);
          if (selectGame && selectGame.Id > 0) {
            this.$message.warning("当前游戏机会已添加");
            return;
          }
          rewardGameList.push({ ...this.gameSelected });
          this.formData.WriteOffReward.RewardGameList = rewardGameList;
        } else {
          this.$message.warning("参数异常");
          return;
        }
      }
      this.dialogGameInfoVisible = false;
    },
    listenerGameComponent() {
      window.addEventListener("message", e => {
        let { type, fromSource, searchData } = e.data;
        if (type == "mp-gamemessage") {
          debugger;
          console.log(type, fromSource, searchData);
          this.gameSelected = {
            TypeId: searchData.LotteryType,
            TypeName: fromSource.LotteryTypeName,
            Id: fromSource.LotteryID,
            Name: fromSource.LotteryName,
            EStartTime: fromSource.StarTime,
            EEndTime: fromSource.EndTime,
            Url: fromSource.Url,
            RewardCount: 1
          };
        }
      });
    },
    selectGame(type) {
      this.selectGameType = type;
      this.dialogGameInfoVisible = true;
    },
    rewardCouponValidator(rule, value, callback) {
      if (!value) {
        return callback(new Error("请选择券"));
      } else if (value.filter(x => !x.HasDel).length <= 0) {
        return callback(new Error("请选择券"));
      }
      return callback();
    },
    delCoupon(type, index) {
      if (type == 1) {
        var coupon = this.formData.ReceiveReward.CouponRuleList.filter(x => !x.HasDel)[index];
        if (coupon.PutID > 0) {
          coupon.HasDel = true;
        } else {
          this.formData.ReceiveReward.CouponRuleList.splice(index);
        }
      } else if (type == 2) {
        var coupon = this.formData.WriteOffReward.CouponRuleList.filter(x => !x.HasDel)[index];
        if (coupon.PutID > 0) {
          coupon.HasDel = true;
        } else {
          this.formData.WriteOffReward.CouponRuleList.splice(index);
        }
      } else {
        this.$message.warning("参数异常");
        return;
      }
    },
    showModify(type, index) {
      this.modifyFormData = _.cloneDeep({
        count: 0
      });
      this.selectCouponType = type;
      this.selectCouponIndex = index;
      this.modifyDialogVisible = true;
    },
    doModify() {
      if (!this.modifyFormData.count) {
        this.$message.error("请输入需要调整的投放量");
        return;
      }
      if (this.selectCouponIndex == null) {
        this.$message.error("参数异常");
        return;
      }
      if (this.selectCouponType == 1) {
        var coupon = this.formData.ReceiveReward.CouponRuleList.filter(x => !x.HasDel)[
          this.selectCouponIndex
        ];
        var newRemainCount = coupon.RemainCount + this.modifyFormData.count;
        if (newRemainCount < 0) {
          this.$message.error("剩余量不够扣减");
          return;
        }
        if (this.modifyFormData.count > coupon.StoreOverCount) {
          this.$message.warning("可用库存不够");
          return;
        }
        coupon.RemainCount = coupon.RemainCount + this.modifyFormData.count;
        coupon.PutInCount = coupon.PutInCount + this.modifyFormData.count;
        coupon.UpdatePutInCount = coupon.UpdatePutInCount + this.modifyFormData.count;
        coupon.StoreOverCount = coupon.StoreOverCount - this.modifyFormData.count;
      } else if (this.selectCouponType == 2) {
        var coupon = this.formData.WriteOffReward.CouponRuleList.filter(x => !x.HasDel)[
          this.selectCouponIndex
        ];
        var newRemainCount = coupon.RemainCount + this.modifyFormData.count;
        if (newRemainCount < 0) {
          this.$message.error("剩余量不够扣减");
          return;
        }
        if (this.modifyFormData.count > coupon.StoreOverCount) {
          this.$message.warning("可用库存不够");
          return;
        }
        coupon.RemainCount = coupon.RemainCount + this.modifyFormData.count;
        coupon.PutInCount = coupon.PutInCount + this.modifyFormData.count;
        coupon.UpdatePutInCount = coupon.UpdatePutInCount + this.modifyFormData.count;
        coupon.StoreOverCount = coupon.StoreOverCount - this.modifyFormData.count;
      } else {
        this.$message.warning("参数异常");
        return;
      }
      this.modifyDialogVisible = false;
    },
    putInCountChange(type, index) {
      if (type == 1) {
        var coupon = this.formData.ReceiveReward.CouponRuleList.filter(x => !x.HasDel)[index];
        if (coupon.PutInCount > coupon.StoreOverCount) {
          coupon.PutInCount = coupon.StoreOverCount;
          coupon.RemainCount = coupon.StoreOverCount;
        }
        coupon.RemainCount = coupon.PutInCount;
      } else if (type == 2) {
        var coupon = this.formData.WriteOffReward.CouponRuleList.filter(x => !x.HasDel)[index];
        if (coupon.PutInCount > coupon.StoreOverCount) {
          coupon.PutInCount = coupon.StoreOverCount;
          coupon.RemainCount = coupon.StoreOverCount;
        }
        coupon.RemainCount = coupon.PutInCount;
      } else {
        this.$message.warning("参数异常");
        return;
      }
    },
    selectCoupon(type) {
      this.selectCouponType = type;
      this.showSelectCouponVisible = true;
    },
    doSelectCoupon(data) {
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      var couponInfoRes = data.returnItem;
      if (couponInfoRes.StoreOverCount <= 0) {
        this.$message.warning("可用库存不足");
        return;
      }
      var couponInfo = {
        Name: couponInfoRes.Name,
        RuleID: couponInfoRes.ID,
        StoreCount: couponInfoRes.StoreCount,
        StoreOverCount: couponInfoRes.StoreOverCount,
        Type: couponInfoRes.Type,
        RewardCount: 1,
        PutInCount: 1,
        RemainCount: 1,
        PutID: 0,
        UpdatePutInCount: 0,
        HasDel: false
      };
      if (this.selectCouponType == 1) {
        this.formData.ReceiveReward.CouponRuleList =
          this.formData.ReceiveReward.CouponRuleList || [];
        var coupon = this.formData.ReceiveReward.CouponRuleList.find(
          x => x.RuleID == couponInfo.RuleID
        );
        if (coupon != null) {
          if (!coupon.HasDel) {
            this.$message.error("该券已添加，请勿重复选择");
            return;
          } else {
            coupon.HasDel = false;
          }
        } else {
          this.formData.ReceiveReward.CouponRuleList.push(couponInfo);
        }
      } else if (this.selectCouponType == 2) {
        this.formData.WriteOffReward.CouponRuleList =
          this.formData.WriteOffReward.CouponRuleList || [];
        var coupon = this.formData.WriteOffReward.CouponRuleList.find(
          x => x.RuleID == couponInfo.RuleID
        );
        if (coupon != null) {
          if (!coupon.HasDel) {
            this.$message.error("该券已添加，请勿重复选择");
            return;
          } else {
            coupon.HasDel = false;
          }
        } else {
          this.formData.WriteOffReward.CouponRuleList.push(couponInfo);
        }
      } else {
        this.$message.warning("参数异常");
        return;
      }
      this.showSelectCouponVisible = false;
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    pictureChange(value) {
      if (value) {
        this.formData.Pictures.push(value);
        this.formData.Picture = "";
      }
    },
    nextTab(tab) {
      if (tab == 1) {
        this.tab = tab;
      } else {
        this.$refs.formData.validate(valid => {
          if (valid) {
            this.tab = tab;
          }
        });
      }
    },
    getActivity() {
      var self = this;
      if (self.formData.id > 0) {
        getInviteNewActivity({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                response.d.data.ReceiveReward = response.d.data.ReceiveReward || {
                  HasRewardBonus: false,
                  HasRewardCoupon: false,
                  RewardBonus: "",
                  CouponRuleList: [],
                  HasRewardGame: false,
                  RewardGameList: [],
                  Count: 1,
                  RewardUpperLimit: ""
                };
                response.d.data.WriteOffReward = response.d.data.WriteOffReward || {
                  HasRewardBonus: false,
                  HasRewardCoupon: false,
                  RewardBonus: "",
                  CouponRuleList: [],
                  HasRewardGame: false,
                  RewardGameList: [],
                  Count: 1,
                  RewardUpperLimit: ""
                };
                self.formData = response.d.data;
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallId = this.mallId;
          updateInviteNewActivity(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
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
hr {
  height: 1px;
  border: 0;
  background: #e9e9e9;
  margin: 16px 0;
  clear: both;
}
.imgBlock {
  display: block;
  width: 133px;
  height: 142px;
  float: left;
  margin-right: 10px;
  position: relative;
}
.imgBlock .el-icon-delete {
  cursor: pointer;
  position: absolute;
  right: 0px;
  top: 0px;
  background: #fff;
  opacity: 0.6;
}
</style>
  