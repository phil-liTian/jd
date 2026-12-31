<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form
            ref="form"
            class="search-form"
            size="large"
            :model="form"
            :rules="rules"
            label-width="170px"
          >
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则编号" prop="id">
                  <el-input
                    v-model.number="form.id"
                    maxlength="15"
                    autocomplete="off"
                    placeholder="请输入规则编号"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则名称" prop="name">
                  <el-input
                    v-model="form.ruleName"
                    :maxlength="20"
                    clearable
                    autocomplete="off"
                    placeholder="请输入规则名称"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态" prop="bizStatus">
                  <el-select
                    v-model="form.bizStatus"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in bizStatusList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员等级" prop="cardNo">
                  <el-select
                    v-model="form.cardConfig"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in cardLevelConfigList"
                      :key="item.id"
                      :label="item.title"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户" prop="shopId">
                  <el-select
                    v-model="form.shopId"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in shopList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业态" prop="categoryId">
                  <el-select
                    v-model="form.categoryId"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in categoryList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="15">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="search('form')"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="pg-operation-box">
          <el-button
            v-if="checkPermission('BonusActivityRuleEdit')"
            type="primary"
            plain
            @click="handleAdd"
            >新 增</el-button
          >
          <el-button type="primary" icon="el-icon-s-tools" @click="openSettingDialog()"
            >全局配置</el-button
          >
          <el-button
            type="primary"
            icon="el-icon-warning-outline"
            @click="dialogUseDescVisible = true"
            >功能使用说明</el-button
          >
          <el-button
            v-if="setting.activityRulesVersion == 1"
            type="primary"
            @click="showUpgradeDialog"
            >升级消费积分活动规则</el-button
          >
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <!-- 规则列表 -->
            <el-table v-if="list.length" :data="list">
              <el-table-column label="规则编号" prop="id" min-width="80px" />
              <el-table-column label="规则名称" prop="ruleName" min-width="160" />
              <el-table-column label="积分倍率" prop="multipleCN" min-width="80px" />
              <el-table-column label="适用等级" prop="cardBonusRulesCN" min-width="160" />
              <el-table-column label="可否叠加" prop="enjoyAloneCN" min-width="160" />
              <el-table-column label="生效日期" prop="startTime" min-width="160" />
              <el-table-column label="失效日期" prop="endTime" min-width="160" />
              <el-table-column label="最后修改" prop="updateDesc" min-width="160" />
              <el-table-column label="状态" min-width="100px">
                <template slot-scope="scope">
                  <span :class="getStatusClass(scope.row.bizStatus)">
                    {{ scope.row.statusCN }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="操作" min-width="160" fixed="right">
                <template slot-scope="scope">
                  <template v-if="checkPermission('BonusActivityRuleEdit')">
                    <el-button
                      v-if="scope.row.bizStatus == 1 || scope.row.bizStatus == 2"
                      size="mini"
                      type="text"
                      @click="handleEdit(scope.row.id)"
                      >编辑</el-button
                    >
                    <el-button
                      v-if="scope.row.bizStatus == 1 || scope.row.bizStatus == 2"
                      size="mini"
                      type="text"
                      @click="handleDelete(scope.row.id)"
                      >删除</el-button
                    >
                    <el-button
                      v-if="scope.row.bizStatus == 1"
                      size="mini"
                      type="text"
                      @click="handleDisable(scope.row.id)"
                      >禁用</el-button
                    >
                    <el-button
                      v-if="scope.row.bizStatus == 2"
                      size="mini"
                      type="text"
                      @click="handleEnable(scope.row.id)"
                      >启用</el-button
                    >
                  </template>
                  <el-button size="mini" type="text" @click="handleView(scope.row.id)"
                    >查看</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !list.length" />
        </div>
        <div v-if="totalCount" class="pg-pagination-box">
          <el-pagination
            :hide-on-single-page="false"
            layout="total, prev, pager, next"
            :current-page="pageIndex"
            :page-size="pageSize"
            :total="totalCount"
            @current-change="currentPageChange"
          />
        </div>

        <div>
          <el-dialog
            title="消费积分活动规则功能说明"
            :visible.sync="dialogUseDescVisible"
            width="50%"
          >
            <p style="height: 500px; overflow-y: auto">
              <span style="font-weight: bold">【功能介绍】</span>
              <br />新版本消费积分活动规则，支持以下消费积分翻倍活动玩法：
              <br />①活动期间消费积分翻倍，活动时间按照消费时间计算，时间可设置到年月日；
              <br />②支持不同商户，不同业态不同活动倍数； <br />③
              会员生日当天、当月消费积分翻倍玩法；
              <br />④支持同时有多个活动生效，可设置该活动的倍数是否与其他活动叠加；
              <br />⑤支持类似会员日玩法，即该活动每周固定周几生效、每月固定日期生效；
              <br />⑥支持通过消费积分活动获得的积分提前清零，如：国庆大促活动消费积分双倍，但是该部分积分需要在10月份使用掉，未使用掉的10月31日清零。
              <br />
              <br />
              <span style="font-weight: bold">【功能使用说明】</span>
              <br />1. 一笔消费最终获得积分=
              <span
                v-if="setting.activityRulesVersion == 1"
                style="font-weight: bold; color: #f59a23; font-size: 15px"
                >消费基础积分*消费积分活动倍数</span
              >
              <span v-else style="font-weight: bold; color: #f59a23; font-size: 15px"
                >基础积分+（基础积分*倍率）</span
              >
              。（这里不考虑触发积分上限的情况）
              <br />2.
              <span style="font-weight: bold; color: #f59a23; font-size: 15px">消费基础积分</span
              >是通过
              <span style="font-weight: bold; color: #f59a23; font-size: 15px">“消费积分规则”</span>
              计算出来的。例：在A业态下消费每1元积1分，用户消费150元，则基础消费积分为150分。
              <br />3. 通过“消费积分活动规则”判断后，可以得出一笔消费的
              <span style="font-weight: bold; color: #f59a23; font-size: 15px">“活动倍数”</span
              >,计算过程如下：
              <br />
              <span style="font-weight: bold">Step1</span>
              判断该笔消费满足哪些消费积分活动规则，并获得该笔消费满足的所有规则对应的倍数。（如果没有匹配的活动规则，那么该笔消费就直接
              按消费
              <span style="color: #f59a23">基础积分</span>进行积分，不用执行剩下的步骤）
              <br />
              <span style="font-weight: bold">Step2</span>
              把所有匹配的活动规则中“是否可叠加”选择为“是”的倍数相加，得到可叠加活动倍数之和。
              <br />
              <span style="font-weight: bold">Step3</span>
              把所有匹配的活动规则中“是否可叠加”选择为“否”的所
              有倍数分别与可叠加活动倍数之和作比较，取最高的倍数。
              <br />
              <span style="font-weight: bold">Step4</span>
              判断最高倍数是否超出“消费积分活动规则
              中”全局配置里设置的“最高活动倍数”，如果超过，该笔积分按设置的“最高倍数”进行积分，如果没有超过，则按Step3中得出的最高倍数积分。
              <br />
              <br />例： <br />Step1
              一笔消费满足消费积分活动规则R1、R2、R3...Rn，并且该笔消费在这些规则中对应的活动倍数为P1、P2、P3...Pn；
              <br />Step2 R1、R2、R3...Rn中，R1、R4是“可叠加”的，那么Psum=P1+P4。 <br />Step3
              在Psum、P2、P3、P5...Pn中得到最高的倍数Pmax <br />Step4
              Pmax大于全局配置里设置的“最高活动倍数”Plimit，则最终活动倍数取Plimit
              <br />
              <br />4. 一笔消费
              <span style="color: #f59a23">是否可以参与这个消费积分规则</span>需要满足以下全部条件：
              <br />①消费积分活动规则处于生效中；
              <br />②消费时间在“活动生效时间”范围内，如果规则设置了“每周”、“每月”生效，那么消费时间需要满足这个时间要求；
              <br />③如果设置了会员生日或者子女生日的“当日“、“当周”、“当月”，那么用户的会员资料中的生日和子女生日需要满足此条件；
              <br />④会员的当前等级符合规则中的设置的等级要求；
              <br />⑤该笔消费对应的商户在倍率设置中有匹配的设置；
              <br />
              <br />5.消费满足活动规则参与条件时，该活动规则的倍率取值逻辑是：
              <br />先判断规则的倍率设置中商户层规则中是否有该笔消费对应的商户，如果有就取这个商户的倍率，没有就进下一步；
              <br />判断规则的倍率设置中业态层规则中是否有该笔消费对应的商户的业态，如果有就取这个业态的倍率，没有就进下一步；
              <br />判断规则的倍率设置中是否有项目层倍率，如果有就取项目层的倍率。没有则该笔消费无法参与这个消费积分活动。
              <br />
              <br />6.消费活动积分定期清零玩法，当消费积分规则A设置了“活动积分清零时间”为“固定时间点清零”或“一定时长后清零”时。当一笔
              消费最终命中这个规则获得了消费积分时，这笔消费积分中通过规则A获得的部分将会被设置一个清零时间点T。这个时间点T前，这部分消
              费积分如果没有被使用掉，那么在T时间点，剩余未使用的积分将会被清零。
              <br />
              <br />例：
              <span v-if="setting.activityRulesVersion == 1">
                <br />一笔消费基础消费积分为100，命中R1和R2两个消费积分活动规则，对应倍数分别为4倍、6倍。其中R1规则设置了在15天后清零。那么这笔消费积分一共1000积分，其中400积分是在15天后清零的。用户在15天内使用掉了300积分，那么在第15天后，用户有100积分被清零。
                <br />（这里的例子不考虑用户有其他积分需要清零的情况，实际上，用户使用积分时，先过期的积分先用。）
              </span>
              <span v-else>
                <br />一笔消费基础消费积分为100，命中R1和R2两个消费积分活动规则，对应倍数分别为4倍、6倍，规则可叠加。其中R1规则设置了在15天后清零、R2规则设置了不单独清零。那么这笔消费积分一共1100积分，其中400积分是在15天后清零的，用户在15天内使用掉了300积分，那么在第15天后，用户有100积分被清零，剩余的600活动积分和100基础积分根据统一的清零时间清零。
                <br />（这里的例子不考虑用户有其他积分需要清零的情况，实际上，用户使用积分时，先过期的积分先用。）
              </span>
              <br />
              <br />
              <span style="font-weight: bold">【注意】</span>
              <br />消费积分活动配置时应注意以下问题
              <br />①原则上每个活动建立一条规则，在该条规则中设置活动参与条件，参与的商户、业态及对应倍数。
              <br />②同时生效的活动尽量小于10条，过期的、未到生效时间的消费积分活动规则请禁用掉。
              <br />
              <span v-if="setting.activityRulesVersion == 2">
                <br />7.每人额外赠送积分最大值：支持配置在某个活动期间内，每个人额外最多可获得多少赠送积分。举例：【每人额外赠送积分最大值】设置的值为10，客户在活动期间内触发了2次积分活动规则，第一次获得了5个赠送积分，第二次获得了6个赠送积分，那么其实客户实际只能获得10个赠送积分。
                <br />
              </span>
            </p>
            <span slot="footer" class="dialog-footer">
              <el-button type="primary" @click="dialogUseDescVisible = false">知道了</el-button>
            </span>
          </el-dialog>
        </div>

        <div>
          <el-dialog title="全局配置" :visible.sync="dialogSettingVisible" width="40%">
            <el-form ref="settingForm" :model="setting" :rules="rules" label-width="180px">
              <el-row>
                <el-col>
                  <el-form-item label="最高活动倍数：" prop="maxMultple">
                    <el-input
                      v-model.number="setting.maxMultple"
                      maxlength="4"
                      autocomplete="off"
                      placeholder="请输入最高活动倍数"
                    />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col>
                  <el-form-item label="额外赠送积分最大值：" prop="extraMaxBonus">
                    <el-input
                      v-model.number="setting.extraMaxBonus"
                      :max="99999999"
                      autocomplete="off"
                      placeholder="请输入额外赠送积分最大值"
                    />
                    <br />
                    <span class="grayTitle">整笔积分扣除基础积分后的部分就是额外赠送的积分</span>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
            <span slot="footer" class="dialog-footer">
              <el-button :disabled="disabled" @click="dialogSettingVisible = false"
                >取 消</el-button
              >
              <el-button
                v-if="checkPermission('BonusRuleSettingEdit')"
                type="primary"
                :disabled="disabled"
                @click="settingSubmit()"
                >确 定</el-button
              >
            </span>
          </el-dialog>
        </div>

        <div>
          <el-dialog
            title="升级消费积分活动规则"
            :visible.sync="upgradeDialogVisible"
            :before-close="closeUpgradeDialog"
            width="40%"
          >
            <div v-if="upgradeDialogStep == 1" class="upgrade-content">
              背景：之前积分的计算规则为：最终实际获得积分=基础积分*倍率，无法拆分基础积分和活动积分，导致活动积分无法单独清零。
              <br /><br />
              <span style="font-weight: bold">功能说明</span>
              <br /><br />
              1.消费积分活动规则支持区分计算基础积分与活动积分，新版活动积分的计算逻辑：活动积分=基础积分*倍率，<span
                style="color: #f59a23"
                >一笔消费最终实际获得积分=基础积分+（基础积分*倍率）</span
              >。 <br /><br />
              2.由于活动积分的计算逻辑进行了升级优化，<span style="color: #f59a23"
                >升级后请按照新的计算逻辑配置规则</span
              >，之前的计算逻辑：最终实际获得积分=基础积分*倍率，比如之前倍率配置了2倍，基础积分为100，最终可获得：100*2=200积分，新版计算逻辑变为：100+（100*2）=300积分，对于历史已配好的消费积分活动规则，若不想增加赠送积分成本，请将倍率修改为1倍，此时获得的积分仍然是之前的：100+（100*1）=200积分。
              <br /><br />
              3.活动积分单独清零：当活动积分清零时间选择【无需单独清零】时，额外赠送的活动积分将和基础积分根据统一时间清零；若选择【在固定时间点清零】、【消费后在一定时长内清零（多少天后）】，则额外赠送的活动积分根据设置的时间单独进行清零<span
                style="color: #f59a23"
                >（基础积分不会被清零）</span
              >。 <br /><br />
              4.新增【每人额外赠送积分最大值】功能，支持配置在某个活动期间内，每个人额外最多可获得多少赠送积分。举例：【每人额外赠送积分最大值】设置的值为10，客户在活动期间内触发了2次积分活动规则，第一次获得了5个赠送积分，第二次获得了6个赠送积分，那么其实客户实际只能获得10个赠送积分。
            </div>
            <div v-if="upgradeDialogStep == 2" class="upgrade-content">
              功能升级说明：
              <br /><br />
              1.功能升级后，系统会自动把商场目前旧版功能中已有的规则自动创建到新版功能中，保证升级前后会员消费积分平滑过渡。
              <br /><br />
              2.升级后，之前的历史消费数据不会重算，但是新的消费会按照新版逻辑计算：<span
                style="color: #f59a23"
                >一笔消费最终实际获得积分=基础积分+（基础积分*倍率）</span
              >，若不想增加赠送积分成本，请修改倍率。
            </div>
            <span slot="footer" class="dialog-footer">
              <el-button
                v-if="upgradeDialogStep == 2"
                style="left: 20px; position: absolute"
                type="primary"
                @click="preStep"
                >上一步</el-button
              >
              <el-button @click="closeUpgradeDialog">取 消</el-button>
              <el-button v-if="upgradeDialogStep == 1" type="primary" @click="nextStep"
                >下一步</el-button
              >
              <el-button
                v-if="upgradeDialogStep == 2"
                type="primary"
                :disabled="upgradeSubmited"
                @click="upgradeSubmit"
                >确 定</el-button
              >
            </span>
          </el-dialog>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { bizStatusEnum } from "@/utils/enum/enums";
import {
  getBonusActivityRulePage,
  enableBonusActivityRule,
  disableBonusActivityRule,
  deleteBonusActivityRule,
  getBonusRuleSetting,
  updateBonusRuleSetting,
  upgradeBonusRuleSetting
} from "@/api/pointrule";
import { getMemberCardConfigs, getShopList } from "@/api/member";
import EmptyArea from "@/components/user/empty";
import { getProjectFormat } from "@/api/projectbase/index";
export default {
  name: "PointActivityRules",
  components: {
    EmptyArea
  },
  props: {},
  data() {
    // 规则编号校验
    const checkNumber = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (!Number.isInteger(value) || Number(value) <= 0) {
          return callback(new Error("请输入正整数"));
        }
      }
      callback();
    };

    // 验证“全局配置”的额外赠送积分最大值
    const checkExtraMaxBonus = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (!Number.isInteger(value)) {
          return callback(new Error("请输入整数"));
        }
        if (value <= 0 || value > 99999999) {
          return callback(new Error("范围在 1 - 99999999的整数"));
        }
      }

      callback();
    };
    // 验证“全局配置”的最高活动倍数
    const checkMaxMultple = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (!Number.isInteger(value)) {
          return callback(new Error("请输入整数"));
        }
        if (value <= 0 || value > 1000) {
          return callback(new Error("范围在 1 - 1000的整数"));
        }
      }

      callback();
    };

    return {
      disabled: false,

      dialogUseDescVisible: false, // 功能使用说明弹窗
      dialogSettingVisible: false, // 全局配置弹窗
      pageIndex: 1,
      pageSize: 20,
      totalCount: 0,
      enums: {
        statusList: []
      },
      cardLevelConfigList: [],
      form: {},
      setting: {
        extraMaxBonus: "",
        maxMultple: "",
        activityRulesVersion: ""
      },
      loading: true,
      list: [],
      shopList: [],
      categoryList: [],
      // 状态及对应描述
      bizStatusList: [
        { value: 1, label: "已启用" },
        { value: 2, label: "已禁用" },
        { value: 3, label: "已删除" }
      ],
      rules: {
        id: [{ validator: checkNumber, trigger: "blur" }],
        extraMaxBonus: [{ validator: checkExtraMaxBonus, trigger: "blur" }],
        maxMultple: [{ validator: checkMaxMultple, trigger: "blur" }]
      },
      // 升级消费积分活动规则dialog
      upgradeDialogVisible: false,
      upgradeDialogStep: 1,
      upgradeSubmited: false
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "pointActivityRuleEdit") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.buildStatusEnum();
    this.getBonusActivityRulePageAsync();
    this.getMemberCardConfigsAsync();
    this.getShopListAsync();
    this.getCategoryListAsync();
    this.getSettingAsync();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.buildStatusEnum();
    this.getBonusActivityRulePageAsync();
    this.getMemberCardConfigsAsync();
    this.getShopListAsync();
    this.getCategoryListAsync();
    this.getSettingAsync();
  },
  methods: {
    // 获取状态样式
    getStatusClass(bizStatus) {
      if (bizStatus === 1) {
        return "status-green";
      } else if (bizStatus === 2) {
        return "status-orange";
      } else {
        return "status-red";
      }
    },
    buildStatusEnum() {
      if (this.enums.statusList.length == 0) {
        this.enums.statusList = bizStatusEnum.getList().filter(t => t.value != 3);
      }
    },
    // 新增
    handleAdd() {
      this.$router.push({
        name: "pointActivityRuleEdit",
        query: {
          ht: 1, // 新增
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 编辑
    handleEdit(id) {
      this.$router.push({
        name: "pointActivityRuleEdit",
        query: {
          id: id,
          ht: 2, // 编辑
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 查看
    handleView(id) {
      this.$router.push({
        name: "pointActivityRuleEdit",
        query: {
          id: id,
          ht: 3, // 查看
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 切换分页
    currentPageChange(pageIndex) {
      this.pageIndex = pageIndex;
      this.getBonusActivityRulePageAsync();
    },
    // 搜索
    search(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.loading = true;
          this.list = [];
          this.pageIndex = 1;
          this.getBonusActivityRulePageAsync();
        }
      });
    },
    // 启用规则
    async handleEnable(id) {
      this.$confirm("您确定要启用该规则吗？", "提示", {
        confirmButtonText: "确 定",
        cancelButtonText: "取 消",
        type: "warning"
      }).then(async () => {
        const res = await enableBonusActivityRule({ id: id });
        if (res.bizCode == 1) {
          this.$message.success("启用成功");
          await this.getBonusActivityRulePageAsync();
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 禁用规则
    async handleDisable(id) {
      this.$confirm("您确定要禁用该规则吗？", "提示", {
        confirmButtonText: "确 定",
        cancelButtonText: "取 消",
        type: "warning"
      }).then(async () => {
        const res = await disableBonusActivityRule({ id: id });
        if (res.bizCode == 1) {
          this.$message.success("禁用成功");
          await this.getBonusActivityRulePageAsync();
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 删除规则
    async handleDelete(id) {
      this.$confirm("您确定要删除该规则吗？", "提示", {
        confirmButtonText: "确 定",
        cancelButtonText: "取 消",
        type: "warning"
      }).then(async () => {
        const res = await deleteBonusActivityRule({ id: id });
        if (res.bizCode == 1) {
          this.$message.success("删除成功");
          await this.getBonusActivityRulePageAsync();
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 打开全局配置弹窗
    async openSettingDialog() {
      await this.getSettingAsync();
      this.dialogSettingVisible = true;
    },
    // 获取全局配置
    async getSettingAsync() {
      const res = await getBonusRuleSetting({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        if (res.data) {
          this.setting.extraMaxBonus = res.data.extraMaxBonus > 0 ? res.data.extraMaxBonus : "";
          this.setting.maxMultple = res.data.maxMultple > 0 ? res.data.maxMultple : "";
        }

        this.setting.activityRulesVersion = res.data == null ? 1 : res.data.activityRulesVersion;
      } else {
        this.$message.error("全局配置加载失败");
      }
    },
    // 保存全局配置
    settingSubmit() {
      this.disabled = true;
      this.$refs["settingForm"].validate(valid => {
        if (valid) {
          this.settingUpdate();
          this.dialogSettingVisible = false;
        }
      });
      this.disabled = false;
    },
    async settingUpdate() {
      const res = await updateBonusRuleSetting({
        groupId: this.groupId,
        projectId: this.projectId,
        extraMaxBonus: this.setting.extraMaxBonus,
        maxMultple: this.setting.maxMultple
      });
      if (res.bizCode == 1) {
        this.$message.success("保存成功");
      } else {
        this.$message.error("保存失败");
      }
    },
    // 查询会员卡等级配置列表
    async getMemberCardConfigsAsync() {
      if (this.cardLevelConfigList.length == 0) {
        const res = await getMemberCardConfigs({
          groupId: this.groupId,
          projectId: this.projectId
        });
        if (res.bizCode == 1) {
          this.cardLevelConfigList = res.data;
        } else {
          this.$message.error("会员等级加载失败");
        }
      }
    },
    // 查询列表
    async getBonusActivityRulePageAsync() {
      const param = {
        groupId: this.groupId,
        projectId: this.projectId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        ...this.form
      };
      const res = await getBonusActivityRulePage(param);
      this.loading = false;
      if (res.bizCode == 1 && res.data) {
        this.parseRuleList(res.data);
      } else {
        this.$message.error(res.msg);
      }
    },
    // 解析规则列表
    parseRuleList(data) {
      this.list = data.list.map(item => {
        // 获取积分倍率
        const multiples = [];
        if (item.multiple) {
          multiples.push(item.multiple);
        }
        if (item.categories) {
          item.categories.forEach(t => {
            multiples.push(t.multiple);
          });
        }
        if (item.shops) {
          item.shops.forEach(t => {
            multiples.push(t.multiple);
          });
        }

        const newMultiples = Array.from(
          new Set(
            multiples.sort((m, n) => {
              return m - n;
            })
          )
        );
        let multipleCN = "";
        if (newMultiples.length == 1) {
          multipleCN = `${newMultiples[0]}(倍)`;
        } else if (newMultiples.length > 1) {
          multipleCN = `${newMultiples[0]}-${newMultiples[newMultiples.length - 1]}(倍)`;
        }

        return {
          enjoyAloneCN: item.enjoyAlone ? "是" : "否",
          multipleCN: multipleCN,
          statusCN: this.bizStatusList.find(t => t.value == item.bizStatus)?.label,
          cardBonusRulesCN: item.cardBonusRules
            .map(item2 => {
              return item2.title;
            })
            .join("，"),
          updateDesc: item.updateTime + "," + item.updater,
          ...item
        };
      });
      this.totalCount = data.totalCount;
    },
    // 查询商户配置列表
    async getShopListAsync() {
      const res = await getShopList({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        this.shopList = res.data;
      } else {
        this.$message.error("业态加载失败");
      }
    },
    // 查询业态配置列表
    async getCategoryListAsync() {
      const res = await getProjectFormat({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        this.categoryList = res.data;
      } else {
        this.$message.error("业态加载失败");
      }
    },
    preStep() {
      this.upgradeDialogStep = 1;
    },
    nextStep() {
      this.upgradeDialogStep = 2;
    },
    showUpgradeDialog() {
      this.upgradeSubmited = false;
      this.upgradeDialogVisible = true;
      this.upgradeDialogStep = 1;
    },
    closeUpgradeDialog() {
      this.upgradeDialogVisible = false;
    },
    upgradeSubmit() {
      this.upgradeSubmited = true;
      upgradeBonusRuleSetting({ projectId: this.projectId }).then(res => {
        if (res.bizCode == 1) {
          this.$message({
            message: "升级成功",
            type: "success",
            onClose: () => {
              this.getSettingAsync();
              this.closeUpgradeDialog();
            }
          });
        } else {
          this.$message({
            message: res.msg,
            type: "warning"
          });
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.normal-bg {
  padding: 10px;
  margin: 10px;
  background-color: #fff;
}
.my-table-expand {
  font-size: 0;
}
.my-table-expand label {
  width: 80px;
  color: #99a9bf;
}
.my-table-expand .el-form-item {
  margin-right: 0;
  margin-bottom: 0;
  width: 100%;
}
.upgrade-content .upgrade-title {
  font-size: 20px;
}
.upgrade-content .upgrade-row {
  margin: 10px 0;
}
.upgrade-font {
  font-weight: bold;
  color: red;
}
.subTitle-content {
  margin-left: 10px;
}
.subTitle-content > div {
  margin: 5px 0;
}
.subTitle {
  margin: 5px 0;
}
.grayTitle {
  color: gray;
  font-size: 12px;
}

.upgrade-content {
  height: 320px;
}
</style>

<style scoped>
::v-deep .el-dialog__body {
  overflow-y: scroll;
}
</style>
