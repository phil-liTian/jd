<template>
  <div class="mmp-lr-main">
    <div class="mmp-l-title">
      <strong>升级规则</strong>
      <div class="p">
        升级规则修改后，发生积分、消费的会员会立即按新规则计算升级。
        <el-button v-if="checkPermission('GradeChangeRuleList')" size="small" type="danger" plain :disabled="disabled"
          @click="showUpRules('dialogUp')">修改规则</el-button>
      </div>
    </div>
    <div class="mmp-l-table">
      <el-table v-loading="loading" :data="table1" stripe>
        <el-table-column prop="currentMccId" label="当前等级" width="120px">
          <template slot-scope="{ row }">
            <span>{{ row.currentMccId ? optionsValue.activeLevel[row.currentMccId] : "" }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="positionMccId" label="目标等级" width="120px">
          <template slot-scope="{ row }">
            <span>{{ row.positionMccId ? optionsValue.activeLevel[row.positionMccId] : "" }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="conditionType" label="条件关系" width="120px">
          <template slot-scope="{ row }">
            <span v-if="row.gradeConditions && row.gradeConditions.length > 1">{{
              row.conditionType ? optionsValue.conditionType[row.conditionType] : ""
            }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="upgradeTimeCondition" label="时间范围">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                {{
                  _item.upgradeTimeCondition ? optionsValue.upTime[_item.upgradeTimeCondition] : ""
                }}
                {{
                  _item.gradetimeYearCondition
                    ? findOptValChildren(
                      _item.upgradeTimeCondition,
                      _item.gradetimeYearCondition,
                      "upTime"
                    )
                    : ""
                }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="upgradeCondition" label="升级条件">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                {{ _item.upgradeCondition ? optionsValue.upLimit[_item.upgradeCondition] : "" }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="conditionValue" label="条件值">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                {{ _item.conditionValue }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="shopIds" label="适用范围" width="380px">
          <template slot="header">
            <div>
              <span>适用范围</span>
              <el-tooltip class="item" effect="dark" placement="bottom">
                <div slot="content">
                  当升级条件为 “获得积分值大于等于” 时，无法选择商户，<br />若想设置适用商户，建议使用
                  “消费积分大于等于” 的升级条件 <br />可配置情况下如未做“适用范围”配置，显示为“全部”，其他任何配置情况显示为“部分”
                </div>
                <i class="el-icon-question" />
              </el-tooltip>
            </div>
          </template>
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                <div v-if="_item.upgradeCondition == 1 || _item.upgradeCondition == 3">
                  <div
                    v-if="!_item.shopIds || (_item.shopIds.length == 0 && _item.notShopIds.length == 0 && _item.notProjectIds.length == 0 && _item.projectIds.length == 0)">
                    全部</div>
                  <div v-else>
                    <span>部分</span>
                    <!-- <span v-if="disabled">
                      <span>，本项目包含</span>
                      <span v-if="_item.currentShops.length == 0">0家商户</span>
                      <el-link v-else type="primary" style="position: absolute" :underline="false"
                        @click="showCurrentShops(_item.currentShops)">{{ _item.currentShops.length }}家商户</el-link>
                    </span> -->
                  </div>
                </div>
              </div>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mmp-l-title">
      <strong>降级规则</strong>
      <div class="p">
        降级规则修改后，需要重新计算所有会员降级/保级 进度。
        <el-button v-if="checkPermission('GradeChangeRuleList')" size="small" type="danger" plain :disabled="disabled"
          @click="showDownRules('dialogDown')">修改规则</el-button>
      </div>
    </div>
    <div class="mmp-l-table">
      <el-table v-loading="loading" :data="table2" stripe>
        <el-table-column prop="currentMccId" label="当前等级" width="120px">
          <template slot-scope="{ row }">
            <span>{{ row.currentMccId ? optionsValue.activeLevel[row.currentMccId] : "" }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="positionMccId" label="目标等级" width="120px">
          <template slot-scope="{ row }">
            <span>{{ row.positionMccId ? optionsValue.activeLevel[row.positionMccId] : "" }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="degradeTimeCondition" label="时间范围">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div class="inner-row-item">
                {{
                  row.gradeConditions[0].degradeTimeCondition
                    ? optionsValue.downTime[row.gradeConditions[0].degradeTimeCondition]
                    : ""
                }}
                {{
                  row.gradeConditions[0].gradetimeYearCondition
                    ? findOptValChildren(
                      row.gradeConditions[0].degradeTimeCondition,
                      row.gradeConditions[0].gradetimeYearCondition,
                      "downTime",
                      row.gradeConditions[0].customNumber
                    )
                    : ""
                }}
              </div>
            </div>
          </template>
        </el-table-column> 
        <el-table-column prop="conditionType" label="条件关系" width="120px">
          <template slot-scope="{ row }">
            <span v-if="row.gradeConditions && row.gradeConditions.length > 1">{{
              row.conditionType ? optionsValue.conditionType[row.conditionType] : ""
            }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="degradeCondition" label="降级条件">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                :class="{ 'with-before': _index !== 0 }">
                {{ _item.degradeCondition ? optionsValue.downLimit[_item.degradeCondition] : "" }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="conditionValue" label="条件值">
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                {{ _item.conditionValue }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="shopIds" label="适用范围" width="380px">
          <template slot="header">
            <div>
              <span>适用范围</span>
              <el-tooltip class="item" effect="dark" placement="bottom">
                <div slot="content">
                  当降级条件为 “获得积分值小于” 时，无法选择商户，<br />若想设置适用商户，建议使用
                  “消费积分小于” 的降级条件。<br />可配置情况下如未做“适用范围”配置，显示为“全部”，其他任何配置情况显示为“部分”
                </div>
                <i class="el-icon-question" />
              </el-tooltip>
            </div>
          </template>
          <template slot-scope="{ row }">
            <div class="inner-row-box">
              <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item">
                <div v-if="
                  _item.degradeCondition == 2 ||
                  _item.degradeCondition == 3 ||
                  _item.degradeCondition == 5 ||
                  _item.degradeCondition == 4
                ">
                  <div
                    v-if="!_item.shopIds || (_item.shopIds.length == 0 && _item.notShopIds.length == 0 && _item.notProjectIds.length == 0 && _item.projectIds.length == 0)">
                    全部</div>
                  <div v-else>
                    <span>部分</span>
                    <!-- <span v-if="disabled">
                      <span>，本项目包含</span>
                      <span v-if="_item.currentShops.length == 0">0家商户</span>
                      <el-link v-else type="primary" style="position: absolute" :underline="false"
                        @click="showCurrentShops(_item.currentShops)">{{ _item.currentShops.length }}家商户</el-link>
                    </span> -->
                  </div>
                </div>
              </div>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <el-dialog title="升级规则调整" :visible.sync="dialogUp.dialogVisible" width="1450px" :before-close="dialogUphandleClose"
      :close-on-click-modal="false">
      <div slot="title">
        <span class="el-dialog__title">升级规则调整</span>
        <el-tooltip
          content="当时间范围选择“变为当前等级之日起”或者“办卡之日起”时，以周期计算，举例：若设置时间为一年内，升级条件为消费金额大于等于某个值，一年内没有发生任何消费时，则会计算下一周期（即下一个一年内）是否有消费行为，以此类推。"
          placement="bottom-start"
          style="margin-left: 5px"
        >
          <i class="el-icon-warning-outline" />
        </el-tooltip>
      </div>
      <div class="dialog-table">
        <div class="mmp-l-title">
          <strong>升级规则：</strong>
          <el-button size="small" type="primary" icon="el-icon-plus" plain @click="addRow('dialogUp')">增加</el-button>
        </div>
        <div class="mmp-l-table">
          <el-form ref="dialogUpForm" :model="dialogUp">
            <el-table :data="dialogUp.table" stripe>
              <el-table-column prop="currentMccId" label="当前等级" width="120px">
                <template slot-scope="{ $index }">
                  <el-form-item :prop="'table.' + $index + '.currentMccId'" :rules="rules.currentMccId">
                    <el-select v-model="dialogUp.table[$index].currentMccId" style="width: 100px" placeholder="请选择">
                      <el-option :value="-1" label="不限" />
                      <el-option v-for="(_item, _index) in options.activeLevel" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="positionMccId" label="目标等级" width="120px">
                <template slot-scope="{ $index }">
                  <el-form-item :prop="'table.' + $index + '.positionMccId'" :rules="rules.positionMccId">
                    <el-select v-model="dialogUp.table[$index].positionMccId" style="width: 100px" placeholder="请选择">
                      <el-option v-for="(_item, _index) in options.activeLevel" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="conditionType" label="条件关系" width="120px">
                <template slot-scope="{ row, $index }">
                  <el-form-item v-if="row.gradeConditions && row.gradeConditions.length > 1"
                    :prop="'table.' + $index + '.conditionType'" :rules="rules.conditionType">
                    <el-select v-model="dialogUp.table[$index].conditionType" style="width: 90px" placeholder="请选择">
                      <el-option v-for="(_item, _index) in options.conditionType" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="upgradeTimeCondition" label="时间范围" width="220px" colspan="2">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item :prop="'table.' + $index + '.gradeConditions.' + _index + '.upgradeTimeCondition'
                        " :rules="rules.upgradeTimeCondition">
                        <el-select v-model="dialogUp.table[$index].gradeConditions[_index].upgradeTimeCondition
                          " style="width: 100%" @change="changeTimeF($event, 'dialogUp', $index, _index)">
                          <el-option v-for="(__item, __index) in options.upTime" :key="__index" :value="__item.value"
                            :label="__item.label" />
                        </el-select>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="gradetimeYearCondition" label width="120px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item v-if="
                        getTimeCOpt(
                          'upTime',
                          dialogUp.table[$index].gradeConditions[_index].upgradeTimeCondition
                        ).length
                      " :key="'table.' +
                        $index +
                        '.gradeConditions.' +
                        _index +
                        '.gradetimeYearCondition'
                        " :prop="'table.' +
                          $index +
                          '.gradeConditions.' +
                          _index +
                          '.gradetimeYearCondition'
                          " :rules="rules.gradetimeYearCondition">
                        <el-select v-model="dialogUp.table[$index].gradeConditions[_index].gradetimeYearCondition
                          " style="width: 100%">
                          <el-option v-for="(__item, __index) in getTimeCOpt(
                            'upTime',
                            dialogUp.table[$index].gradeConditions[_index].upgradeTimeCondition
                          )" :key="__index" :value="__item.value" :label="__item.name" />
                        </el-select>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="upgradeCondition" label="升级条件" width="190px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item :prop="'table.' + $index + '.gradeConditions.' + _index + '.upgradeCondition'
                        " :rules="rules.upgradeCondition">
                        <el-select v-model="dialogUp.table[$index].gradeConditions[_index].upgradeCondition"
                          style="width: 100%">
                          <el-option v-for="(__item, __index) in options.upLimit" :key="__index" :value="__item.value"
                            :label="__item.label" />
                        </el-select>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="conditionValue" label="条件值" width="140px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item :prop="'table.' + $index + '.gradeConditions.' + _index + '.conditionValue'"
                        :rules="rules.conditionValue">
                        <el-input v-model="dialogUp.table[$index].gradeConditions[_index].conditionValue" size="small"
                          style="width: 100%" maxlength="9" />
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column label="适用范围" width="140px">
                <template slot="header">
                  <div>
                    <span>适用范围</span>
                    <el-tooltip class="item" effect="dark" placement="bottom">
                      <div slot="content">
                        当升级条件为 “获得积分值大于等于” 时，无法选择商户，<br />若想设置适用商户，建议使用
                        “消费积分大于等于” 的升级条件<br />可配置情况下如未做“适用范围”配置，显示为“全部”，其他任何配置情况显示为“部分”
                      </div>
                      <i class="el-icon-question" />
                    </el-tooltip>
                  </div>
                </template>
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item>
                        <el-link v-if="
                          (!_item.shopIds || (_item.shopIds.length == 0 && _item.notShopIds.length == 0 && _item.projectIds.length == 0 && _item.notProjectIds.length == 0)) &&
                          (_item.upgradeCondition == 1 || _item.upgradeCondition == 3)
                        " type="primary" :underline="false"
                          @click="selectShopBtnHandle('dialogUp', $index, _index)">全部</el-link>
                        <el-link v-if="
                          _item.shopIds &&
                          (_item.shopIds.length > 0 || _item.notShopIds.length > 0 || _item.projectIds.length > 0 || _item.notProjectIds.length > 0) &&
                          (_item.upgradeCondition == 1 || _item.upgradeCondition == 3)
                        " type="primary" :underline="false"
                          @click="selectShopBtnHandle('dialogUp', $index, _index)">部分</el-link>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop label width="140px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item>
                        <el-button v-if="_index == 0 && row.gradeConditions.length < 4" type="default" plain
                          icon="el-icon-plus" size="mini" @click="addRowItem('dialogUp', $index)" />
                        <el-button type="default" plain icon="el-icon-minus" size="mini"
                          @click="deleteRowItem('dialogUp', $index, _index)" />
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop label="操作">
                <template slot-scope="{ row, $index }">
                  <el-form-item>
                    <el-button class="delete-color" type="text" size="small"
                      @click="showDelete(row, 'dialogUp', $index)">删除</el-button>
                  </el-form-item>
                </template>
              </el-table-column>
            </el-table>
          </el-form>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogUphandleClose">取 消</el-button>
        <el-button type="primary" :loading="dialogUp.loading" :disabled="!dialogUp.table.length"
          @click="updateLevelRule('dialogUp')">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog title="降级规则调整" :visible.sync="dialogDown.dialogVisible" width="1500px"
      :before-close="dialogDownhandleClose" :close-on-click-modal="false">
      <div class="dialog-table">
        <div class="mmp-l-title">
          <strong>降级规则：</strong>
          <el-button size="small" type="primary" icon="el-icon-plus" plain @click="addRow('dialogDown')">增加</el-button>
        </div>
        <div class="mmp-l-table">
          <el-form ref="dialogDownForm" :model="dialogDown">
            <el-table :data="dialogDown.table" stripe>
              <el-table-column prop="currentMccId" label="当前等级" width="120px">
                <template slot-scope="{ $index }">
                  <el-form-item :prop="'table.' + $index + '.currentMccId'" :rules="rules.currentMccId">
                    <el-select v-model="dialogDown.table[$index].currentMccId" style="width: 100px">
                      <el-option v-for="(_item, _index) in options.activeLevel" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="positionMccId" label="目标等级" width="120px">
                <template slot-scope="{ $index }">
                  <el-form-item :prop="'table.' + $index + '.positionMccId'" :rules="rules.positionMccId">
                    <el-select v-model="dialogDown.table[$index].positionMccId" style="width: 100px">
                      <el-option v-for="(_item, _index) in options.activeLevel" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="degradeTimeCondition" label="时间范围" width="220px" colspan="2">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <el-form-item :prop="'table.' + $index + '.gradeConditions.0.degradeTimeCondition'"
                      :rules="rules.upgradeTimeCondition">
                      <el-select v-model="dialogDown.table[$index].gradeConditions[0].degradeTimeCondition"
                        style="width: 100%" @change="changeTimeF($event, 'dialogDown', $index, 0)">
                        <el-option v-for="(__item, __index) in options.downTime" :key="__index" :value="__item.value"
                          :label="__item.label" />
                      </el-select>
                    </el-form-item>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="gradetimeYearCondition" label width="170px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <el-form-item v-if="
                      getTimeCOpt(
                        'downTime',
                        dialogDown.table[$index].gradeConditions[0].degradeTimeCondition
                      ).length
                    " :prop="'table.' + $index + '.gradeConditions.0.gradetimeYearCondition'"
                      :rules="rules.upgradeTimeCondition">
                      <el-input v-model="dialogDown.table[$index].gradeConditions[0].customNumber" style="width: 60%" />
                      <el-select v-model="dialogDown.table[$index].gradeConditions[0].gradetimeYearCondition"
                        style="width: 40%">
                        <el-option v-for="(__item, __index) in getTimeCOpt(
                          'downTime',
                          dialogDown.table[$index].gradeConditions[0].degradeTimeCondition
                        )" :key="__index" :value="__item.value" :label="__item.name" />
                      </el-select>
                    </el-form-item>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="conditionType" label="条件关系" width="120px">
                <template slot-scope="{ row, $index }">
                  <el-form-item v-if="row.gradeConditions && row.gradeConditions.length > 1"
                    :prop="'table.' + $index + '.conditionType'" :rules="rules.conditionType">
                    <el-select v-model="dialogDown.table[$index].conditionType" style="width: 90px" placeholder="请选择">
                      <el-option v-for="(_item, _index) in options.conditionType" :key="_index" :value="_item.value"
                        :label="_item.label" />
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column prop="degradeCondition" label="降级条件" width="160px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0, 'with-before': _index !== 0 }">
                      <el-form-item :prop="'table.' + $index + '.gradeConditions.' + _index + '.degradeCondition'
                        " :rules="rules.upgradeCondition">
                        <el-select v-model="dialogDown.table[$index].gradeConditions[_index].degradeCondition
                          " style="width: 100%">
                          <el-option v-for="(__item, __index) in options.downLimit" :key="__index" :value="__item.value"
                            :label="__item.label" />
                        </el-select>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="conditionValue" label="条件值" width="140px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item :prop="'table.' + $index + '.gradeConditions.' + _index + '.conditionValue'"
                        :rules="rules.conditionValue">
                        <el-input v-model="dialogDown.table[$index].gradeConditions[_index].conditionValue" size="small"
                          style="width: 100%" maxlength="9" />
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column label="适用范围" width="140px">
                <template slot="header">
                  <div>
                    <span>适用范围</span>
                    <el-tooltip class="item" effect="dark" placement="bottom">
                      <div slot="content">
                        当降级条件为 “获得积分值小于” 时，无法选择商户，<br />若想设置适用商户，建议使用
                        “消费积分小于” 的降级条件。<br />可配置情况下如未做“适用范围”配置，显示为“全部”，其他任何配置情况显示为“部分”
                      </div>
                      <i class="el-icon-question" />
                    </el-tooltip>
                  </div>
                </template>
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item>
                        <el-link v-if="
                          (!_item.shopIds || (_item.shopIds.length == 0 && _item.notShopIds.length == 0 && _item.projectIds.length == 0 && _item.notProjectIds.length == 0)) &&
                          (_item.degradeCondition == 2 ||
                            _item.degradeCondition == 3 ||
                            _item.degradeCondition == 5 ||
                            _item.degradeCondition == 4)
                        " type="primary" :underline="false"
                          @click="selectShopBtnHandle('dialogDown', $index, _index)">全部</el-link>
                        <el-link v-if="
                          _item.shopIds &&
                          (_item.shopIds.length > 0 || _item.notShopIds.length > 0 || _item.projectIds.length > 0 || _item.notProjectIds.length > 0) &&
                          (_item.degradeCondition == 2 ||
                            _item.degradeCondition == 3 ||
                            _item.degradeCondition == 5 ||
                            _item.degradeCondition == 4)
                        " type="primary" :underline="false" @click="selectShopBtnHandle('dialogDown', $index, _index)">
                          <!-- 已选择{{ _item.shopIds.length}}家商户 -->
                          部分
                        </el-link>
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop label width="140px">
                <template slot-scope="{ row, $index }">
                  <div class="inner-row-box">
                    <div v-for="(_item, _index) in row.gradeConditions" :key="_index" class="inner-row-item"
                      :class="{ 'margin-top': _index !== 0 }">
                      <el-form-item>
                        <el-button v-if="_index == 0 && row.gradeConditions.length < 4" type="default" plain
                          icon="el-icon-plus" size="mini" @click="addDownRowItem('dialogDown', $index)" />
                        <el-button type="default" plain icon="el-icon-minus" size="mini"
                          @click="deleteRowItem('dialogDown', $index, _index)" />
                      </el-form-item>
                    </div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop label="操作">
                <template slot-scope="{ row, $index }">
                  <el-form-item>
                    <el-button class="delete-color" type="text" size="small"
                      @click="showDelete(row, 'dialogDown', $index)">删除</el-button>
                  </el-form-item>
                </template>
              </el-table-column>
            </el-table>
          </el-form>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogDownhandleClose">取 消</el-button>
        <el-button type="primary" :loading="dialogDown.loading" :disabled="!dialogDown.table.length"
          @click="updateLevelRule('dialogDown')">确 定</el-button>
      </span>
    </el-dialog>

    <select-shop ref="selectShopCom" :alldata="alldata" :selectTable='selectTable' :activeids="activeids"
      :is-remove-selected="false" :is-edit="isEdit" @select="selectShopHandle" />

    <el-dialog title="商户列表" width="450px" :visible.sync="shopTableVisible">
      <el-table :data="shopTableData" height="500">
        <el-table-column property="id" label="商户ID" />
        <el-table-column property="name" label="商户名称" />
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getLevelRules, removeLevelRule, updateLevelRule, deleteGradeRow } from "@/api/memberpool";
import { getShopsByMemberPoolId } from "@/api/projectbase";
import options from "./mixins/options";
import SelectShop from "@/components/SelectShopV2";
export default {
  name: "Levelrule",
  components: {
    SelectShop
  },
  mixins: [options],
  props: ["id", "disabled"],
  data () {
    return {
      table1: [],
      table2: [],
      loading: false,
      dialogUp: {
        dialogVisible: false,
        loading: false,
        table: []
      },
      dialogDown: {
        dialogVisible: false,
        loading: false,
        table: []
      },
      upDownType: "", // 当前操作的是升级规则，还是降级规则
      alldata: [],
      activeids: [],
      isEdit: false,
      currentIndexArray: [0, 0], // 记录当前操作的某条规则进行选择商户
      shopTableVisible: false, // 适用范围的商户对话框
      shopTableData: [], // 适用范围的商户列表
      rules: {
        currentMccId: [{ required: true, trigger: "change", message: "请选择会员等级" }],
        positionMccId: [{ required: true, trigger: "change", message: "请选择会员等级" }],
        conditionType: [{ required: true, trigger: "change", message: "请选择条件关系" }],
        upgradeTimeCondition: [{ required: true, trigger: "change", message: "请选择时间" }],
        gradetimeYearCondition: [{ required: true, trigger: "change", message: "请选择年限" }],
        upgradeCondition: [{ required: true, trigger: "change", message: "请选择条件" }],
        conditionValue: [
          { required: true, trigger: "blur", message: "请输入积分/金额" },
          { pattern: /^\+?[1-9]\d*$/, message: "请输入不小于1的整数" }
        ]
      },
      selectTable: {}
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created () {
    this.getLevelRules();
  },
  methods: {
    findOptValChildren (f, c, n, customNumber) {
      const obj_f = this.options[n].find(_f => _f.value === f);
      if (obj_f && obj_f.children && obj_f.children.length) {
        if (customNumber) {
          return customNumber + obj_f.children.find(_f => _f.value === c).name;
        }
        return obj_f.children.find(_f => _f.value === c).name;
      }
    },
    getTimeCOpt (n, f) {
      const obj_f = this.options[n].find(_f => _f.value === f);
      if (obj_f && obj_f.children && obj_f.children.length) {
        return obj_f.children;
      }
      return [];
    },
    changeTimeF (e, n, $index, index) {
      if (n == "dialogDown") {
        if (e == 2) {
          this[n].table[$index].gradeConditions[index].gradetimeYearCondition = null;
        }
        if (e == 3) {
          this[n].table[$index].gradeConditions[index].gradetimeYearCondition = 1001;
        }

        this[n].table[$index].gradeConditions[index].customNumber = null;
      } else {
        this[n].table[$index].gradeConditions[index].gradetimeYearCondition = null;
      }
    },
    getLevelRules () {
      this.loading = true;
      getLevelRules({ memberPoolId: this.id, projectId: this.projectId })
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            if (!res.data || !res.data.length) return;
            this.table1 = res.data.filter(f => f.gradeType == 1);
            this.table2 = res.data.filter(f => f.gradeType == 2);
            this.dialogUp.table = JSON.parse(JSON.stringify(this.table1));
            this.dialogDown.table = JSON.parse(JSON.stringify(this.table2));
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.loading = false;
        });
    },
    dialogUphandleClose () {
      this.dialogUp.dialogVisible = false;
    },
    dialogDownhandleClose () {
      this.dialogDown.dialogVisible = false;
    },
    showUpRules (n) {
      this[n].table = JSON.parse(JSON.stringify(this.table1));
      this[n].table.forEach(f => {
        if (f.currentMccId && !this.optionsValue.activeLevel[f.currentMccId]) {
          f.currentMccId = "";
        }
        if (f.positionMccId && !this.optionsValue.activeLevel[f.positionMccId]) {
          f.positionMccId = "";
        }
      });
      this[n].dialogVisible = true;
    },
    showDownRules (n) {
      this[n].table = JSON.parse(JSON.stringify(this.table2));
      this[n].table.forEach(f => {
        if (f.currentMccId && !this.optionsValue.activeLevel[f.currentMccId]) {
          f.currentMccId = "";
        }
        if (f.positionMccId && !this.optionsValue.activeLevel[f.positionMccId]) {
          f.positionMccId = "";
        }
      });
      this[n].dialogVisible = true;
    },
    showDelete (row, n, index) {
      if (row.id === 0) {
        this[n].table.splice(index, 1);
        return;
      }
      this.$confirm("确认要删除该条数据？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          removeLevelRule({ id: row.id })
            .then(res => {
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "删除成功",
                  type: "success"
                });
                this.getLevelRules();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.$message.error(err.e);
            });
        })
        .catch(() => { });
    },
    updateLevelRule (n) {
      this.$message.closeAll();
      this.$refs[n + "Form"].validate(val => {
        if (val) {
          this[n].loading = true;
          const arr = this[n].table.map(m => {
            return {
              memberPoolId: m.memberPoolId,
              currentMccId: m.currentMccId || -1,
              gradeType: n === "dialogUp" ? 1 : 2,
              groupId: this.$store.getters.groupId,
              // groupId: this.$store.getters.groupId || this.$route.query.groupId,
              id: m.id,
              positionMccId: m.positionMccId || -1,
              conditionType: m.conditionType || 1,
              conditions: m.gradeConditions.map(_m => {
                return {
                  conditionValue: _m.conditionValue,
                  gradeCondition: n === "dialogUp" ? _m.upgradeCondition : _m.degradeCondition,
                  gradetimeYearCondition:
                    n === "dialogUp"
                      ? _m.gradetimeYearCondition || 0
                      : m.gradeConditions[0].gradetimeYearCondition,
                  id: _m.id,
                  timeCondition:
                    n === "dialogUp"
                      ? _m.upgradeTimeCondition
                      : m.gradeConditions[0].degradeTimeCondition,
                  customNumber:
                    n === "dialogUp" ? _m.customNumber || 0 : m.gradeConditions[0].customNumber,
                  shopIds: _m.shopIds,
                  notShopIds: _m.notShopIds,
                  projectIds: _m.projectIds,
                  notProjectIds: _m.notProjectIds
                };
              })
            };
          });

          // 若为降级规则，校验时长
          let errorMsg = "";
          const deArr = arr.filter(t => t.gradeType == 2);
          for (let i = 0; i < deArr.length; i++) {
            const item = deArr[i];
            const conditions = item.conditions;
            for (let j = 0; j < conditions.length; j++) {
              const condition = conditions[j];
              // 自定义年
              if (condition.gradetimeYearCondition == 1000) {
                if (condition.customNumber < 1 || condition.customNumber > 99) {
                  errorMsg = "请输入1到99年的时长!";
                  break;
                }
              }
              // 自定义月
              if (condition.gradetimeYearCondition == 1001) {
                if (condition.customNumber < 1 || condition.customNumber > 1188) {
                  errorMsg = "请输入1到1188月的时长";
                  break;
                }
              }
              // 自定义日
              if (condition.gradetimeYearCondition == 1002) {
                if (condition.customNumber < 3 || condition.customNumber > 36135) {
                  errorMsg = "请输入3到36135日的时长!";
                  break;
                }
              }
            }
          }

          if (errorMsg) {
            this.$message.error(errorMsg);
            this[n].loading = false;
            return;
          }
          updateLevelRule(arr)
            .then(res => {
              this[n].loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success"
                });
                this.getLevelRules();
                this[n].dialogVisible = false;
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this[n].loading = false;
            });
        }
      });
    },
    addRowItem (tableName, $index) {
      if (this[tableName].table[$index].gradeConditions.length >= 4) {
        this.$message.error("至多可添加4个升级条件!");
        return;
      }
      this[tableName].table[$index].gradeConditions.push({
        upgradeTimeCondition: null,
        upgradeCondition: null,
        degradeTimeCondition: null,
        degradeCondition: null,
        conditionValue: null,
        gradetimeYearCondition: null,
        id: 0,
        shopIds: [],
        notShopIds: [],
        projectIds: [],
        notProjectIds: []
      });
    },
    addDownRowItem (tableName, $index) {
      const conditions = this[tableName].table[$index].gradeConditions;
      if (conditions.length >= 4) {
        return;
      }
      this[tableName].table[$index].gradeConditions.push({
        upgradeTimeCondition: null,
        upgradeCondition: null,
        degradeTimeCondition: conditions[0].degradeTimeCondition,
        degradeCondition: null,
        conditionValue: null,
        gradetimeYearCondition: conditions[0].gradetimeYearCondition,
        id: 0,
        shopIds: [],
        notShopIds: [],
        projectIds: [],
        notProjectIds: []
      });
    },
    deleteRowItem (tableName, $index, _index) {
      if (this[tableName].table[$index].gradeConditions.length == 1) {
        this.$message.error("至少保留一个升级或降级条件!");
        return false;
      }
      if (this[tableName].table[$index].gradeConditions[_index].id == 0) {
        this[tableName].table[$index].gradeConditions.splice(_index, 1);
      } else {
        this.$confirm("确认要删除该条数据？", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            deleteGradeRow({
              gradeConditionId: this[tableName].table[$index].gradeConditions[_index].id
            })
              .then(res => {
                if (res && res.bizCode == 1) {
                  this.$message({
                    message: "删除成功",
                    type: "success"
                  });
                  this[tableName].table[$index].gradeConditions.splice(_index, 1);
                  this.getLevelRules();
                } else {
                  this.$message.error(res.msg);
                }
              })
              .catch(err => {
                this.$message.error(err.e);
              });
          })
          .catch(() => { });
      }
    },
    addRow (n) {
      this[n].table.push({
        currentMccId: null,
        positionMccId: null,
        gradeType: 1,
        memberPoolId: this.id,
        id: 0,
        conditionType: 1,
        gradeConditions: [
          {
            upgradeTimeCondition: null,
            upgradeCondition: null,
            degradeTimeCondition: null,
            degradeCondition: null,
            conditionValue: null,
            gradetimeYearCondition: null,
            id: 0,
            customNumber: null,
            shopIds: [],
            notShopIds: [],
            projectIds: [],
            notProjectIds: []
          }
        ]
      });
    },
    selectShopBtnHandle (upDownType, firstIndex, secondIndex) {
      getShopsByMemberPoolId({ memberPoolId: this.id }).then(res => {
        if (res && res.bizCode == 1) {
          this.alldata = res.data;
          console.log(res)
          // const { table } = this.dialogUp;
          this.upDownType = upDownType;
          const table = this[upDownType].table;
          console.log(table[firstIndex].gradeConditions[secondIndex], 'table')
          this.activeids = table[firstIndex].gradeConditions[secondIndex].shopIds;
          this.selectTable = table[firstIndex].gradeConditions[secondIndex]
          this.currentIndexArray = [firstIndex, secondIndex];
          this.$refs.selectShopCom.show();
        }
      });
    },
    selectShopHandle (data) {
      const index = this.currentIndexArray[0];
      const index2 = this.currentIndexArray[1];
      // const { table } = this.dialogUp;
      const table = this[this.upDownType].table;
      table[index].gradeConditions[index2].shopIds = data.shopIds;
      table[index].gradeConditions[index2].notShopIds = data.notShopIds
      table[index].gradeConditions[index2].projectIds = data.projectIds
      table[index].gradeConditions[index2].notProjectIds = data.notProjectIds
      console.log(data)
      // this.dialogUp.table = [...table];
      this[this.upDownType].table = [...table];
    },
    // 显示当前项目下有规则的商户
    showCurrentShops (shops) {
      if (shops && shops.length > 0) {
        this.shopTableData = shops;
        this.shopTableVisible = true;
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.mmp-lr-main {
  .mmp-l-title {
    display: flex;
    justify-content: space-between;

    strong {
      line-height: 32px;
      font-size: 16px;
    }

    .p {
      color: #ccc;
    }
  }

  .mmp-l-table {
    margin: 20px 0 60px;

    ::v-deep .delete-color {
      &.el-button--text {
        color: #f56c6c;
      }
    }
  }

  .inner-row-box {
    .inner-row-item {
      min-height: 32px;

      // &.with-before::before {
      //   content: "或";
      //   position: absolute;
      //   left: -10px;
      // }

      &.margin-top {
        margin-top: 24px;
      }
    }
  }

  ::v-deep .el-dialog__footer {
    border-top: 1px solid #e4e7ed;
  }

  ::v-deep .el-dialog .el-input {
    width: auto;
  }

  ::v-deep .el-table .cell {
    min-height: 32px;
    line-height: 32px;
  }
}
</style>
