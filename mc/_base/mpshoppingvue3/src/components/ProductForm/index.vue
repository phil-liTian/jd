<template>
  <el-card>
    <!-- <h3>商品新增</h3>
    <el-divider /> -->

    <el-form ref="formRef" :model="formData" :rules="rules" label-width="170px">
      <template v-if="ispcl">
        <!-- 所属渠道 -->
        <h3>所属渠道</h3>
        <el-divider />
        <el-form-item label="所属渠道：" required>
          <el-select v-model="formData.ChannelID" placeholder="请选择渠道" style="width: 400px"
            :disabled="pgtype === 'view'">
            <el-option v-for="item in channelList" :key="item.ID" :label="item.Name" :value="item.ID" />
          </el-select>
        </el-form-item>
      </template>

      <!-- 商品类型 -->
      <h3>商品类型</h3>
      <el-divider />

      <el-form-item label="商品类型：" required>
        <el-radio-group :disabled="isDouYin || !canEditProductType" v-model="formData.ProductPrepaidType"
          @change="handleProductTypeChange">
          <el-radio v-if="!isDouYin" :value="0" label="实物商品"></el-radio>
          <el-radio v-if="isDouYin ? true : (canEditProductType ? !ispcl : true)" :value="2">
          电子卡券
          <!-- 电子卡券平台选择（与商品类型同行展示） -->
          <template v-if="formData.ProductPrepaidType === 2">
            <!-- 抖音模式：编辑/复制时如果是猫酷券则展示猫酷券，否则只有抖音码 -->
            <el-select v-if="isDouYin && formData.ProductPlatform === 10" v-model="formData.ProductPlatform" placeholder="请选择平台"
              style="width: 120px;margin-left: 5px; " disabled>
              <el-option label="猫酷券" :value="10" />
            </el-select>
            <el-select v-else-if="isDouYin" v-model="formData.ProductPlatform" placeholder="请选择平台"
              style="width: 120px;margin-left: 5px; " disabled>
              <el-option label="抖音码" :value="20" />
            </el-select>
            <!-- 非抖音模式 -->
            <el-select v-else v-model="formData.ProductPlatform" placeholder="请选择平台"
              style="width: 120px;margin-left: 5px; " :disabled="!canEditProductType">
              <el-option label="猫酷券" :value="10" />
              <el-option v-if="checkPermission('XiGuaCoupon') || formData.ProductPlatform === 11" label="西瓜券" :value="11" />
            </el-select>
          </template>
          </el-radio>
          <el-radio v-if="showVirtualOption && !isDouYin" :value="3">虚拟商品
          <!-- 编辑模式下虚拟商品平台选择 -->
          <el-select v-if="formData.ProductPrepaidType === 3" v-model="formData.ProductPlatform" placeholder="请选择平台"
            style="width: 180px;margin-left: 5px;" :disabled="!canEditProductType">
            <el-option v-if="!ispcl && isVirtual" label="通联储值卡充值" :value="1" />
            <template v-if="ispcl && !isGroup">
              <el-option label="橙券_话费充值" :value="12" />
              <el-option label="橙券_直充商品" :value="13" />
              <el-option label="京东plus会员" :value="14" />
            </template>
            <el-option v-if="checkPermission('ShanGaoProduct')"  label="山高权益平台" :value="15" />
            <!-- v-if="checkPermission('ShanGaoProduct')" -->
          </el-select>
          </el-radio>
          <el-radio
            v-if="!ispcl && !isDouYin && (canEditProductType ? mallConfig.TakeOutProduct : formData.ProductPrepaidType === 4)"
            :value="4">餐饮类商品</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 商品来源 -->
      <el-form-item label="商品来源：" v-if="!isDouYin && mallConfig.AllowThirdProductType === 4">
        <el-radio-group v-model="formData.ProductSource3TP" :disabled="!canEditProductType">
          <el-radio :value="0" label="商家自营"></el-radio>
          <el-radio v-if="formData.ProductSource3TP === 10" :value="10" label="商场自营"></el-radio>
          <el-radio v-else :value="4" label="商场自营"></el-radio>
        </el-radio-group>
      </el-form-item>
      <!-- 商品分类 -->
      <h3>商品分类</h3>
      <el-divider />
      <CategorySelector v-model="formData.CustomerCategoryID" :is-take-out="formData.ProductPrepaidType === 4"
        :disabled="pgtype === 'view'" />

      <!-- 基本信息 -->
      <h3>商品属性</h3>
      <el-divider />
      <!-- 关联权益商品 - 仅山高权益平台时显示 -->
      <el-form-item v-if="isShanGao" label="关联权益商品：" required>
        <el-select
          v-model="shanGaoSelectedPackageId"
          placeholder="请选择权益商品"
          style="width: 400px"
          :disabled="!canEditProductType"
          @change="handleShanGaoPackageChange"
        >
          <el-option
            v-for="pkg in shanGaoEquityPackages"
            :key="pkg.packageId"
            :label="`${pkg.packageId} ${pkg.packageName}`"
            :value="pkg.packageId"
          />
        </el-select>
      </el-form-item>

      <el-form-item v-if="pgtype != 'add'" label="商品链接：" prop="Code" required>
        <el-input disabled style="width: 500px" clearable v-model="moreShowObj.productLink" />
      </el-form-item>
      <el-form-item label="商品编码：" prop="Code" required>
        <el-input v-model="formData.Code" placeholder="请输入商品编码" maxlength="20" style="width: 400px" clearable
          :disabled="pgtype === 'view' || moreShowObj.isThirdPartyProduct || isShanGao"
          @input="handleCodeInput" />
        <el-col>
          <el-text type="info">仅支持字母、数字、下划线、连字符，不支持中文及特殊字符</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="名称：" prop="Name" required>
        <el-input v-model="formData.Name" placeholder="请输入商品名称" maxlength="90" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>

      <el-form-item label="单位：" prop="Unit" required>
        <el-input v-model="formData.Unit" placeholder="请输入单位" maxlength="10" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>

      <el-form-item label="商品卖点：">
        <el-input v-model="formData.SellingPoints" placeholder="请输入商品卖点" maxlength="30" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>
      <!-- <el-form-item> -->
      <LabelSelector v-if="(!ispcl || formData.GroupID > 0)" v-model="formData.ServiceLabelIds"
        v-model:open-service-label="formData.OpenServiceLabel"
        :disabled="pgtype === 'view'" :ispcl="ispcl"
        :is-mall-shop="shopConfig?.IsMallShop ?? false"
        :group-id="formData.GroupID ?? 0" />
      <!-- </el-form-item> -->
      <el-form-item label="是否限购：">
        <el-switch v-model="formData.HasQtyLimit" :disabled="pgtype === 'view'" />
      </el-form-item>
      <template v-if="formData.HasQtyLimit">
        <el-form-item label="限购类型：">
          <el-radio-group v-model="formData.QtyLimitType" :disabled="pgtype === 'view'">
            <el-radio :value="1">总限购数量</el-radio>
            <el-radio v-if="!isDouYin" :value="2">周期性限购</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item v-if="formData.QtyLimitType === 1" label="限购数量：" required>
          <el-input-number v-model="formData.QtyLimit" :min="1" :max="99999" :precision="0" style="width: 200px"
            :disabled="pgtype === 'view'" />
          <el-col>
            <el-text type="info">如果限购数量为0则按20计算</el-text>
          </el-col>
        </el-form-item>

        <template v-if="formData.QtyLimitType === 2">
          <el-form-item label="周期类型：">
            <el-select v-model="formData.PeriodLimitType" style="width: 200px" :disabled="pgtype === 'view'">
              <el-option label="每天" :value="1" />
              <el-option label="每周" :value="2" />
              <el-option label="每月" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="限购数量：" required>
            <el-input-number v-model="formData.QtyLimit" :min="1" :max="99999" :precision="0" style="width: 200px"
              :disabled="pgtype === 'view'" />
          </el-form-item>
        </template>
      </template>

      <!-- 起售设置 -->
      <el-form-item label="起售数量：">
        <el-input-number v-model="formData.StartNum" :min="0" :max="1000" :precision="0" style="width: 200px"
          :disabled="pgtype === 'view'" />
        <el-col>
          <el-text type="info">起售数量超出商品库存时，买家无法购买该商品</el-text>
        </el-col>
      </el-form-item>

      <!-- 预设销量 -->
      <el-form-item label="预设商品销量：">
        <el-switch v-model="formData.OpenedPreSaleCount" :disabled="pgtype === 'view'" />
      </el-form-item>
      <el-form-item v-if="formData.OpenedPreSaleCount" label="预设销量：">
        <el-input-number v-model="formData.PreSaleCount" :min="0" :precision="0" style="width: 200px"
          :disabled="pgtype === 'view'" />
        <el-col>
          <el-text type="info">可以预先设定展示在C端商品的详情页的销量，不影响实际库存</el-text>
        </el-col>
      </el-form-item>
       <!-- 抖音相关设置 -->
      <template v-if="isDouYin">
        <!-- <h3>抖音商品设置</h3>
        <el-divider /> -->

        <el-form-item label="抖音商品类型：">
          <el-radio-group v-model="formData.TiktokProductType"
            :disabled="pgtype === 'view' || (pgtype !== 'add' && pgtype !== 'copy' && moreShowObj.douyinSaleStatus !== 0)">
            <el-radio :value="11">代金券</el-radio>
            <el-radio :value="1">团购套餐</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item label="仅直播间展示：">
          <el-switch v-model="formData.OnlyLiveBroadcast" :disabled="pgtype === 'view'" />
          <el-col>
            <el-text type="info">开启后，仅在直播间货架展示商品，其他poi货架均隐藏展示（小程序端同步隐藏展示入口）</el-text>
          </el-col>
        </el-form-item>

        <!-- 资金结算模式 - 仅开通了子账户时显示 -->
        <el-form-item v-if="moreShowObj.openSubAccount" label="资金结算模式：">
          <el-radio-group v-model="formData.TiktokSettleType" :disabled="pgtype === 'view'">
            <div>
              <el-radio :value="3">
                商场结算
                <div style="color: #938c8c; font-size: 13px; padding-left: 15px;">根据当前商场门店ID自动分账结算;</div>
              </el-radio>
            </div>
            <div>
              <el-radio :value="1">总部结算</el-radio>
            </div>
            <div>
              <el-radio :value="2">
                区域结算
                <div style="color: #938c8c; font-size: 13px; padding-left: 15px;">根据券核销门店所在区域自动分账结算</div>
              </el-radio>
            </div>
          </el-radio-group>
        </el-form-item>
      </template>

      <!-- 仓库编码 - 仅京东国际商品编辑时显示 -->
      <el-form-item v-if="pgtype !== 'add' && formData.ProductSource3TP === 7" label="商品仓库编码：">
        <el-input v-model="formData.WarehouseCode" placeholder="请输入仓库编码" maxlength="30" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>

      <!-- 包装费 - 仅餐饮类商品显示 -->
      <el-form-item v-if="formData.ProductPrepaidType === 4" label="包装费：">
        <el-input-number v-model="formData.ParkingFee" :min="0" :precision="2" style="width: 200px"
          :disabled="pgtype === 'view'" />
        <span style="margin-left: 8px;">元/件</span>
        <el-col>
          <el-text type="info">如果用户购买多件，则按件累计包装费，为空或输入0元则不计包装费</el-text>
        </el-col>
      </el-form-item>

      <!-- 充值账号类型 - 仅虚拟商品且橙券直充/话费充值时显示 -->
      <el-form-item v-if="formData.ProductPrepaidType === 3 && [12, 13].includes(formData.ProductPlatform)"
        label="充值账号类型：">
        <el-checkbox-group v-model="formData.RechargeAccountTypeList" :disabled="pgtype === 'view'">
          <el-checkbox :value="1">手机号</el-checkbox>
          <el-checkbox :value="2">微信号</el-checkbox>
          <el-checkbox :value="3">QQ号</el-checkbox>
          <el-checkbox :value="4">酷狗ID</el-checkbox>
          <el-checkbox :value="5">新浪微博用户昵称</el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <!-- 充值手机号限制 - 仅虚拟商品(通联/福禄)时显示 -->
      <el-form-item v-if="formData.ProductPrepaidType === 3 && [1, 2].includes(formData.ProductPlatform)"
        label="充值手机号限制：">
        <el-radio-group v-model="formData.PlatformLimitType" :disabled="pgtype === 'view'">
          <el-radio :value="1">限制下单用户手机号</el-radio>
          <el-radio :value="2">不限制</el-radio>
        </el-radio-group>
        <el-col v-if="formData.ProductPlatform === 2 && formData.PlatformLimitType === 1">
          <el-text type="danger">请确保充值账号一定是手机号码，否则可能导致充值失败或充值到其他账号而产生资损</el-text>
        </el-col>
      </el-form-item>

      <!-- 清关信息 - 仅实物商品时展示 -->
      <el-form-item v-if="formData.ProductPrepaidType === 0" label="清关信息填写：" >
        <el-switch v-model="formData.HasCustomClear" :disabled="pgtype === 'view'" />
      </el-form-item>

      <!-- 排序 - 仅非PCL时显示 -->
      <el-form-item v-if="!ispcl" label="排序：">
        <el-input-number v-model="formData.Rank" :min="0" :max="9999999" :precision="0" style="width: 200px"
          :disabled="pgtype === 'view'" />
        <el-text type="danger" style="margin-left: 10px">数值越大商品显示越靠前</el-text>
      </el-form-item>

      <!-- 商品规格/库存 -->
      <h3>规格/库存</h3>
      <el-divider />

      <el-form-item label="规格配置：">
        <el-button type="primary" @click="showSpecEditDialog = true" :disabled="pgtype === 'view'">编辑规格</el-button>
        <el-text type="info" style="margin-left: 10px">已配置 {{ specFormData.specs.length }} 个规格项目，{{
          specFormData.specCombinations.length }} 个规格组合</el-text>
      </el-form-item>
      <!-- 规格组合展示表格 -->
      <el-form-item v-if="specFormData.specCombinations.length > 0" label-width="150px">
        <el-table :data="specFormData.specCombinations" border style="width: 100%" max-height="300"
          :span-method="previewSpanMethod">
          <el-table-column v-for="(spec, index) in specFormData.specs" :key="index" :label="spec.name"
            :prop="`spec${index}`" min-width="120" />
          <el-table-column label="商品编码" width="150" prop="code" />
          <el-table-column label="划线价（元）" width="120" prop="marketPrice">
            <template #default="{ row }">
              {{ row.marketPrice || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="成本价（元）" width="120" prop="costPrice">
            <template #default="{ row }">
              {{ row.costPrice || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="销售价（元）" width="120" prop="sumPrice">
            <template #default="{ row }">
              {{ row.sumPrice || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="需支付（元）" width="120" prop="price">
            <template #default="{ row }">
              {{ row.price || '-' }}
            </template>
          </el-table-column>
          <el-table-column v-if="!isGroup" label="积分" width="100" prop="point">
            <template #default="{ row }">
              {{ row.point || 0 }}
            </template>
          </el-table-column>
          <el-table-column label="库存" width="100" prop="stock">
            <template #default="{ row }">
              {{ row.stock || 0 }}
            </template>
          </el-table-column>
          <el-table-column label="默认" width="80" align="center">
            <template #default="{ row }">
              <span>{{ row.isDefault ? '是' : '-' }}</span>
            </template>
          </el-table-column>
          <el-table-column label="是否销售" width="100" align="center">
            <template #default="{ row }">
              <span>{{ row.isSale !== false ? '是' : '否' }}</span>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <!-- 总库存 -->
      <el-form-item label="总库存：">
        <el-input-number v-model="formData.StoreCount" :min="1" :max="9999999" :precision="0" :disabled="true"
          style="width: 200px" />
      </el-form-item>

      <!-- 关联第三方SKU - 实物商品且商场自营(RMIS=4)时显示 -->
      <el-form-item v-if="formData.ProductPrepaidType === 0 && formData.ProductSource3TP === 4" label="关联第三方SKU：">
        <span style="color: #c5c5c5;">
          已关联 <strong>{{ formData.ThirdSkuList?.length || 0 }}</strong> 个SKU
        </span>
        <el-button
          v-if="formData.ThirdSkuList?.length > 0 || pgtype !== 'view'"
          type="primary"
          link
          style="margin-left: 12px;"
          @click="showThirdSkuDialog = true"
        >点此配置</el-button>
      </el-form-item>

      <!-- 抖音码配置 - 仅当 isDouYin 且 isTiktokCode 且平台为抖音码时显示 -->
      <template v-if="isDouYin && isTiktokCode && formData.ProductPlatform === 20">
        <h3>抖音码配置</h3>
        <el-divider />

        <!-- 抖音码可核销门店 -->
        <el-form-item label="抖音码可核销门店：" required>
          <div
            style="display: flex; align-items: center; gap: 8px; cursor: pointer;"
            @click="pgtype !== 'view' && selBusinessShopSelectRef?.open(formData.MallID, formData.TiktokShopIdList || [])"
          >
            <span style="color: #217cee; font-size: 14px;">
              已选 <strong>{{ formData.TiktokShopIdList?.length || 0 }}</strong> 家商户
            </span>
            <span style="color: #409eff; font-size: 14px;">修改</span>
            <el-icon style="color: #409eff;"><ArrowRight /></el-icon>
          </div>
        </el-form-item>

        <!-- 抖音码可用时效 -->
        <el-form-item label="抖音码可用时效：" required>
          <el-radio-group v-model="formData.TiktokCodeTimeType" :disabled="pgtype === 'view'">
            <el-radio :value="1">按固定时段</el-radio>
            <el-radio :value="2">按发码后有效期</el-radio>
          </el-radio-group>
        </el-form-item>

        <!-- 按固定时段：选择起止日期 -->
        <template v-if="formData.TiktokCodeTimeType === 1">
          <el-form-item label-width="170px">
            <el-space>
              <el-date-picker
                v-model="formData.TiktokCodeSTime"
                type="date"
                placeholder="生效起始时间"
                format="YYYY-MM-DD"
                value-format="YYYY-MM-DD"
                style="width: 180px"
                :disabled="pgtype === 'view'"
              />
              <span style="line-height: 32px;">00:00:00 生效，</span>
              <el-date-picker
                v-model="formData.TiktokCodeETime"
                type="date"
                placeholder="生效结束时间"
                format="YYYY-MM-DD"
                value-format="YYYY-MM-DD"
                style="width: 180px"
                :disabled="pgtype === 'view'"
              />
              <span style="line-height: 32px;">23:59:59 失效</span>
            </el-space>
          </el-form-item>
        </template>

        <!-- 按发码后有效期：输入天数 -->
        <template v-if="formData.TiktokCodeTimeType === 2">
          <el-form-item label-width="170px">
            <el-space>
              <span style="line-height: 32px;">按购买后</span>
              <el-input-number
                v-model="formData.TiktokCodeValidDay"
                :min="1"
                :max="9999"
                :precision="0"
                style="width: 150px"
                :disabled="pgtype === 'view'"
              />
              <span style="line-height: 32px;">天内可用</span>
            </el-space>
          </el-form-item>
        </template>
      </template>

      <!-- 电子券配置 -->
      <template v-if="formData.ProductPrepaidType === 2">
        <h3>电子券配置</h3>
        <el-divider />
        <CouponConfig v-model:storePickUpConfigID="formData.storePickUpConfigID"
          v-model:isExpireAutoRefund="formData.isExpireAutoRefund" v-model:isAnyRefund="formData.isAnyRefund"
          v-model:specCoupons="formData.specCoupons" :has-spec="!!formData.GuiGes && formData.GuiGes.length > 0"
          :spec-combinations="specFormData.specCombinations"
          :pick-up-list="pickUpList" :is-dou-yin="isDouYin" :is-tiktok-code="isTiktokCode"
          :disabled="pgtype === 'view'"
          :disabled-refund="pgtype === 'view'"
          :edit-mode="pgtype === 'edit'"
          :original-spec-keys="originalSpecKeysForCoupon"
          :extra-query="couponExtraQuery" />
      </template>


      <!-- 商品图片 -->
      <h3>商品与简介</h3>
      <el-divider />
      <ImageUploader v-model="formData.PictureOne" :limit="5" :disabled="pgtype === 'view'"
        tip="最多可上传5张图片，图片尺寸限制：640*640；图片格式支持：PNG、JPG、GIF、JPEG；最大支持4M" />
      <VideoUploader v-model="formData.Video" :disabled="pgtype === 'view'" />
      <!-- 商品详情 -->
      <h3>商品详情</h3>
      <el-divider />

      <!-- 全屏模式 -->
      <el-form-item>
        <el-checkbox v-model="formData.OpenedIsFullScreen" :disabled="pgtype === 'view'">全屏模式（左右无边距）</el-checkbox>
      </el-form-item>

      <RichEditor v-model="formData.Content" :required="false" :disabled="pgtype === 'view'" />

      <!-- 物流服务 - 电子卡券/虚拟商品/餐饮商品时隐藏 -->
      <template v-if="formData.ProductPrepaidType === 0">
        <h3>物流服务</h3>
        <el-divider />

        <!-- 运送方式 -->
        <el-form-item label="运送方式：" required>
          <el-checkbox-group v-model="formData.DeliverType" :disabled="pgtype === 'view'">
            <el-checkbox v-if="!isPCL" :value="1" @change="handleDeliverTypeChange">自提</el-checkbox>
            <el-checkbox :value="2" @change="handleDeliverTypeChange">物流</el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- 自提配置 - 仅非PCL或groupID>0时显示 -->
        <template v-if="(formData.DeliverType?.includes(1)) && (!ispcl || formData.GroupID > 0)">
          <!-- 自提有效期 -->
          <el-form-item label="自提有效期：" required>
            <el-radio-group v-model="formData.PickUpType" :disabled="pgtype === 'view'">
              <el-radio :value="1">下单后有效期内</el-radio>
              <el-radio :value="2">
                按固定时段
                <el-text type="danger" style="margin-left: 16px; font-weight: 600;">友情提醒：提货有效期一旦结束，该商品无法售卖</el-text>
              </el-radio>
              <el-radio :value="3">
                用户预约提货
                <el-button plain size="small" icon="Setting" @click="handleOpenPickUpTime" type="primary"
                  style="margin-left: 16px;">提货时段配置</el-button>
              </el-radio>
            </el-radio-group>
          </el-form-item>

          <!-- 下单后有效期内配置 -->
          <template v-if="formData.PickUpType === 1">
            <el-form-item label-width="150px">
              <el-space>
                <!-- <span style="text-align: right; width: 110px; line-height: 32px;">超过预约时段</span> -->
                <el-input-number v-model="formData.time" :min="1" :precision="0" style="width: 120px"
                  :disabled="pgtype === 'view'" />
                <el-select v-model="formData.TimeType" style="width: 100px" :disabled="pgtype === 'view'">
                  <el-option label="天" :value="2" />
                  <el-option label="小时" :value="1" />
                </el-select>
                <span style="line-height: 32px;">以内提货，逾期将</span>
                <el-select v-model="formData.overDueType" style="width: 150px" :disabled="pgtype === 'view'">
                  <el-option label="自动退款" :value="1" />
                  <el-option label="完成交易" :value="2" />
                </el-select>
              </el-space>
            </el-form-item>
          </template>

          <!-- 按固定时段配置 -->
          <template v-if="formData.PickUpType === 2">
            <el-form-item label-width="150px">
              <el-space>
                <el-date-picker v-model="formData.BeginTime" type="datetime" placeholder="开始时间"
                  format="YYYY-MM-DD HH:mm:00" value-format="YYYY-MM-DD HH:mm:00" style="width: 260px"
                  :disabled="pgtype === 'view'" />
                <span>-</span>
                <el-date-picker v-model="formData.EndTime" type="datetime" placeholder="结束时间"
                  format="YYYY-MM-DD HH:mm:59" value-format="YYYY-MM-DD HH:mm:59" style="width: 260px"
                  :disabled="pgtype === 'view'" />
                <span style="line-height: 32px;">以内提货，逾期将</span>
                <el-select v-model="formData.overDueType" style="width: 150px" :disabled="pgtype === 'view'">
                  <el-option label="自动退款" :value="1" />
                  <el-option label="完成交易" :value="2" />
                </el-select>
              </el-space>
            </el-form-item>
          </template>

          <!-- 用户预约提货配置 -->
          <template v-if="formData.PickUpType === 3">
            <el-form-item label-width="150px">
              <el-space>
                <span style="text-align: right; width: 110px; line-height: 32px;">超过预约时段</span>
                <el-input-number v-model="formData.time" :min="1" :precision="0" style="width: 120px"
                  :disabled="pgtype === 'view'" />
                <el-select v-model="formData.TimeType" style="width: 100px" :disabled="pgtype === 'view'">
                  <el-option label="天" :value="2" />
                  <el-option label="小时" :value="1" />
                </el-select>
                <span style="line-height: 32px;">以内提货，逾期将</span>
                <el-select v-model="formData.overDueType" style="width: 150px" :disabled="pgtype === 'view'">
                  <el-option label="自动退款" :value="1" />
                  <el-option label="完成交易" :value="2" />
                </el-select>
              </el-space>
            </el-form-item>
          </template>

          <!-- 选择自提点 -->
          <el-form-item label="选择自提点：" required>
            <template v-if="formData.PickUpType === 3">
              <!-- 用户预约提货：多选自提点，绑定 PickUpConfigIDList -->
              <el-select v-model="formData.PickUpConfigIDList" multiple filterable placeholder="请选择自提点（可多选）"
                style="width: 400px" :disabled="pgtype === 'view'">
                <el-option v-for="item in pickUpList" :key="item.ID"
                  :label="`${item.PText}${item.CText}${item.AText}${item.Address}`" :value="item.ID" />
              </el-select>
            </template>
            <template v-else>
              <!-- 下单后有效期内 / 按固定时段：单选自提点，绑定 storePickUpConfigID -->
              <el-select v-model="formData.storePickUpConfigID" placeholder="请选择" style="width: 400px"
                :disabled="pgtype === 'view'">
                <el-option label="请选择" :value="undefined" />
                <el-option v-for="item in pickUpList" :key="item.ID"
                  :label="`${item.PText}${item.CText}${item.AText}${item.Address}`" :value="item.ID" />
              </el-select>
            </template>
            <el-button size="small" plain icon="RefreshLeft" type="primary" style="margin-left: 10px"
              @click="handleRefreshPickUpList" :disabled="pgtype === 'view'">刷新</el-button>
            <el-button size="small" plain icon="Setting" type="primary" style="margin-left: 10px"
              @click="handleGoToConfig" :disabled="pgtype === 'view'">去配置</el-button>
            <el-col>
              <div style="color: #888; font-size: 14px; margin-top: 10px;">
                <template v-if="formData.PickUpType === 3">支持配置多个自提点，用户下单时可主动选择自提点提货</template>
              </div>
            </el-col>
          </el-form-item>
        </template>

        <!-- 物流配置 -->
        <template v-if="formData.DeliverType?.includes(2)">
          <el-form-item label="运费模板：" required>
            <el-select v-model="formData.DeliverTemplateID" placeholder="请选择运费模板" style="width: 400px"
              :disabled="pgtype === 'view'">
              <el-option v-for="template in deliverTemplates" :key="template.ID" :label="template.Name"
                :value="template.ID" />
            </el-select>
          </el-form-item>

          <!-- 支持预约配送时间 - 仅当运费模板包含京东配送时显示 -->
          <el-form-item v-if="showSBDTime" label="支持用户预约配送时间：">
            <el-switch v-model="formData.IsSBDTime" :disabled="pgtype === 'view'" />
          </el-form-item>
        </template>
      </template>
      <!-- 备用字段 -->
      <h3>备用字段</h3>
      <el-divider />
      <el-form-item label="备用字段1：">
        <el-input v-model="formData.Remark1" placeholder="" maxlength="200" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>
      <el-form-item label="备用字段2：">
        <el-input v-model="formData.Remark2" placeholder="" maxlength="200" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>

      <!-- 自动开售时间设置 -->
      <h3>自动开售时间设置</h3>
      <el-divider />
      <el-form-item label="自动开售时间设置：">
        <el-space>
          <el-date-picker v-model="formData.PutawayStartTime" type="datetime" placeholder="自动开售时间"
            format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm" style="width: 260px"
            :disabled="pgtype === 'view'" />
          <el-checkbox v-model="formData.BeforeStartTimeHide" :disabled="pgtype === 'view'">开售前隐藏C端展示</el-checkbox>
        </el-space>
      </el-form-item>
      <!-- 销售结束时间设置 -->
      <el-form-item label="销售结束时间设置：">
        <el-space>
          <el-date-picker v-model="formData.PutawayEndTime" type="datetime" placeholder="销售结束时间"
            format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm" style="width: 260px"
            :disabled="pgtype === 'view'" />
          <el-checkbox v-model="formData.OverEndTimeHide" :disabled="pgtype === 'view'">结束后隐藏C端展示</el-checkbox>
        </el-space>
      </el-form-item>

      <!-- 分享图设置 -->
      <h3>分享图设置<span style="font-size: 14px;">(仅支持小程序)</span></h3>
      <el-divider />
      <el-form-item label="分享标题：">
        <el-input v-model="formData.ShareTitle" placeholder="限制30字以内" maxlength="30" style="width: 400px" clearable
          :disabled="pgtype === 'view'" />
      </el-form-item>
      <el-form-item label="分享图：">
        <div style="display: flex; align-items: flex-start;">
          <mcCropper :options="shareImageOptions" @submit="handleShareImageSubmit" :key="shareImageOptions.initImgUrl"
            :disabled="pgtype === 'view'" />
        </div>
      </el-form-item>
      <el-form-item label="关闭分享：">
        <el-switch v-model="formData.CloseShare" :disabled="pgtype === 'view'" />
      </el-form-item>

      <!-- 底部按钮 -->
      <el-form-item label-width="150px">
        <el-space :size="12">
          <el-button type="primary" @click="handleSubmit" :disabled="pgtype === 'view'">提交</el-button>
          <el-button @click="handleReset" :disabled="pgtype === 'view'">重置</el-button>
        </el-space>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 规格编辑对话框 -->
  <SpecEditDialog ref="specEditDialogRef" v-model:show="showSpecEditDialog" v-model:form-data="specFormData"
    :image-options="specImageOptions" :is-group="isGroup" :disabled="pgtype === 'view'" :edit-mode="pgtype === 'edit' || pgtype === 'copy'" :disable-add-spec="pgtype === 'edit'" :is-shan-gao="isShanGao" />

  <!-- 抖音码可核销门店商户选择弹窗 -->
  <SelBusinessShopSelect
    v-if="isDouYin && isTiktokCode"
    ref="selBusinessShopSelectRef"
    @confirm="handleBusinessShopSelectConfirm"
  />

  <!-- 关联第三方SKU弹框 -->
  <ThirdSkuDialog
    v-model:show="showThirdSkuDialog"
    v-model="formData.ThirdSkuList"
    :mall-id="formData.MallID"
    :disabled="pgtype === 'view'"
  />

  <!-- 商品提交二次确认弹框 -->
  <SubmitConfirmDialog
    v-model:show="showConfirmDialog"
    :product-name="confirmDialogData.productName"
    :sku-list="confirmDialogData.skuList"
    :show-pick-up="confirmDialogData.showPickUp"
    :pick-up-addr="confirmDialogData.pickUpAddr"
    :pick-up-time-html="confirmDialogData.pickUpTimeHtml"
    :show-exchange="confirmDialogData.showExchange"
    :exchange-addr="confirmDialogData.exchangeAddr"
    :loading="loading"
    @confirm="handleConfirmSubmit"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, ArrowRight } from '@element-plus/icons-vue'
import { useRouter, useRoute } from 'vue-router'
import {
  addUpdateProductAPI,
  addUpdateProductPCLAPI,
  addUpdateDYProductAPI,
  addUpdateGroupProductAPI,
  preCheckProductAPI,
  getPickUpListAPI,
  getDeliverTemplateListAPI,
  getTiktokAppletConfigGetMallConfigAPI,
  getChannelListForPCLAPI,
  getChannelListAPI,
  getProductDetailAPI,
  getProductDetailForPCLAPI,
  getProductDetailForDouYinAPI,
  getShopConfigGetShopShowConfigByShopIDAPI,
  getShopBaseConfigAPI,
  getShopBaseConfigForPCLAPI,
  getShopBaseConfigForGroupAPI,
  getShanGaoEquityPackagesAPI,
  getShanGaoEquityPackageDetailAPI
} from './api'
import type { ProductFormData } from './etypes'
import { ProductPrepaidType } from './etypes'
import store from '@/store'
import {
  CategorySelector,
  ImageUploader,
  LabelSelector,
  RichEditor,
  VideoUploader,
  CouponConfig,
  SpecEditDialog,
  ThirdSkuDialog,
  SubmitConfirmDialog
} from './components'
import { mcCropper } from 'mc_cropper_v3'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
import SelBusinessShopSelect from '@/components/SelBusinessShopSelect/index.vue'
const router = useRouter()
const route = useRoute()
const douyinconfig = ref()
const isTiktokCode = computed(() => douyinconfig.value?.Version === 10)
const formRef = ref()
const loading = ref(false)
const ispcl = ref(route.query.ispcl === '1')
const isDouYin = ref(route.query.fromtype === 'douyin')
const isGroup = ref(store.getters.groupId > 0)
const showSpecEditDialog = ref(false)
const specEditDialogRef = ref()
const showThirdSkuDialog = ref(false)
// 编辑模式下记录原始规格组合的specValues标识，传给CouponConfig用于禁用老规格的券操作
const originalSpecKeysForCoupon = ref<string[]>([])
// 抖音码门店选择弹窗
const selBusinessShopSelectRef = ref()
// 已选中门店名称（用于 tag 展示）
const selectedShopNames = ref<string[]>([])
const mallConfig = ref(store.getters.mallConfig)
const shopConfig = ref()
const shopBaseConfig = ref<any>(null)
const storegetters = ref(store.getters)
const productId = ref(route.query.id || '')
const pgtype = ref(route.query.pgtype || 'view') // edit view copy add
const isVirtual = ref(checkPermission("Virtual_AllinPay"))
const channelList = ref()
const shanGaoEquityPackages = ref<Array<{ packageId: string; packageName: string }>>([])
const shanGaoSelectedPackageId = ref<string>('')
// 规格编辑表单数据
const specFormData = ref({
  specs: [],
  specCombinations: []
})
const moreShowObj = ref({
  productLink: `${config.local}/v/shopping/detail/detail?id=${route.query.id}&mid=${store.getters.mallId}`,
  isThirdPartyProduct: false,
  douyinSaleStatus: 0, // 抖音商品销售状态(0=None表示可编辑商品类型)
  openSubAccount: false, // 抖音是否开通子账户

})
const formData = ref<ProductFormData>({
  MallID: store.getters.mallId,
  ShopID:ispcl.value? 7777777: store.getters.shopId,
  GroupID: store.getters.groupId,
  ProductPrepaidType: ProductPrepaidType.Physical,
  ProductPlatform: null,
  HasQtyLimit: false,
  QtyLimitType: 1,
  QtyLimit: undefined,
  StartNum: 1,
  OpenedPreSaleCount: false,
  PreSaleCount: undefined,
  TiktokProductType: 0,
  OnlyLiveBroadcast: false,
  // 新增字段
  PictureOne: [],
  GuiGes: '',
  GuiGeDatas: '',
  CustomerCategoryID: [],
  ServiceLabelIds: [],
  ChannelID: undefined,
  PickUpConfigIDList: [],
  Content: '',
  Video: '',
  PutawayTimeRange: undefined,
  ShowTimeRange: undefined,
  storePickUpConfigID: undefined,
  isExpireAutoRefund: true,
  isAnyRefund: true,
  specCoupons: [],
  ProductSource3TP: 0,
  HasCustomClear: false,
  StoreCount: undefined,
  OpenedIsFullScreen: false,

  // 物流服务
  DeliverType: [],
  PickUpType: 1,
  time: undefined,
  TimeType: 2,
  overDueType: 1,
  BeginTime: undefined,
  EndTime: undefined,
  DeliverTemplateID: undefined,
  IsSBDTime: false,

  // 排序和备用字段
  Rank: 0,
  Remark1: '',
  Remark2: '',

  // 自动开售时间设置
  PutawayStartTime: undefined,
  BeforeStartTimeHide: false,

  // 销售结束时间设置
  PutawayEndTime: undefined,
  OverEndTimeHide: false,

  // 分享图设置
  ShareTitle: '',
  SharePhoto: '',
  CloseShare: false,
  //商品ID
  ProductID: null,
  // 编辑模式字段
  UpdateTime: '',
  WarehouseCode: '',
  ParkingFee: 0,
  RechargeAccountTypeList: [],
  PlatformLimitType: 2,
  TiktokSettleType: 1,
  OpenServiceLabel: false,
  // 抖音码配置
  TiktokShopIdList: [],
  TiktokCodeTimeType: 1,
  TiktokCodeSTime: undefined,
  TiktokCodeETime: undefined,
  TiktokCodeValidDay: 0,
  // 关联第三方SKU
  ThirdSkuList: [],
})

const pickUpList = ref([])
const deliverTemplates = ref([])
const acImage = ref({
  iconOptions: {}
})

// 规格图片配置
const specImageOptions = ref({
  uploadType: 'topBottom',
  content: '建议尺寸：200x200px，2MB以内，jpg/png格式。最多可上传1张',
  maxSize: 1,
  autoCrop: true,
  autoCropWidth: 200,
  autoCropHeight: 200,
  fixedNumber: [200, 200],
  initImgUrl: '',
})

// 分享图配置
const shareImageOptions = ref({
  uploadType: 'topBottom',
  content: '建议尺寸：200x200px，2MB以内，jpg/png格式。最多可上传1张',
  maxSize: 2,
  autoCrop: true,
  autoCropWidth: 200,
  autoCropHeight: 200,
  fixedNumber: [200, 200],
  initImgUrl: '',
  uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`

})

// 初始化分享图配置
shareImageOptions.value.initImgUrl = formData.value.SharePhoto

const isPCL = computed(() => route.query.isPCL === '1')

// CouponIframe 额外查询参数：非商场商户门店时，传 shopID 与 blevelType
const couponExtraQuery = computed(() => {
  if (shopConfig.value?.IsMallShop === false) {
    return `shopID=${store.getters.shopId}&blevelType=5`
  }
  return ''
})

// 预览表格规格列 rowspan 合并
const previewSpanMethod = ({ rowIndex, columnIndex }: { rowIndex: number; columnIndex: number }) => {
  const specCount = specFormData.value.specs.length
  if (columnIndex >= specCount) return { rowspan: 1, colspan: 1 }
  const combos = specFormData.value.specCombinations
  if (rowIndex > 0) {
    const prev = combos[rowIndex - 1]
    const curr = combos[rowIndex]
    let sameGroup = true
    for (let d = 0; d <= columnIndex; d++) {
      if (prev.specValues?.[d] !== curr.specValues?.[d]) { sameGroup = false; break }
    }
    if (sameGroup) return { rowspan: 0, colspan: 0 }
  }
  let span = 1
  const curr = combos[rowIndex]
  for (let r = rowIndex + 1; r < combos.length; r++) {
    let same = true
    for (let d = 0; d <= columnIndex; d++) {
      if (combos[r].specValues?.[d] !== curr.specValues?.[d]) { same = false; break }
    }
    if (same) span++
    else break
  }
  return { rowspan: span, colspan: 1 }
}

// 是否可编辑商品类型及其关联的平台/来源等核心属性（仅新增模式允许更改商品类型，编辑/复制模式禁止更改）
const canEditProductType = computed(() => pgtype.value === 'add')

// 虚拟商品选项展示条件（严格对应 Add.cshtml 第177-203行）：
// - 非PCL 且 有 Virtual_AllinPay 权限 且 非抖音 → 展示（通联储值卡充值）
// - PCL 且 groupID == 0 → 展示（橙券/京东plus）
// - 编辑/复制模式下当前已是虚拟商品 → 总是展示
const showVirtualOption = computed(() => {
  // 编辑/复制模式下如果当前商品就是虚拟商品，总是展示
  if (pgtype.value !== 'add' && formData.value.ProductPrepaidType === 3) {
    return true
  }
  // 非PCL + 有 Virtual_AllinPay 权限 + 非抖音
  if (!ispcl.value && checkPermission('Virtual_AllinPay') && !isDouYin.value) {
    return true
  }
  // PCL + groupID == 0
  if (ispcl.value && !formData.value.GroupID) {
    return true
  }
  return false
})

// 判断是否显示支持用户预约配送时间选项
const showSBDTime = computed(() => {  if (!formData.value.DeliverTemplateID) return false

  const selectedTemplate = deliverTemplates.value.find(
    (t: any) => t.ID === formData.value.DeliverTemplateID
  )

  if (!selectedTemplate?.TransportFormTypeList) return false

  // 检查运费模板是否包含京东配送类型
  return selectedTemplate.TransportFormTypeList.includes(4) // 4 = JDSend
})

const rules = {
  Code: [{ required: true, message: '请输入商品编码', trigger: 'blur' }],
  Name: [{ required: true, message: '请输入商品名称', trigger: 'blur' }],
  Unit: [{ required: true, message: '请输入单位', trigger: 'blur' }],
}

// 整理 SpecCoupons 数据格式以匹配 CouponConfig 组件要求
const formatSpecCouponsForComponent = (specCoupons: any[], specCombinations: any[]) => {
  if (!specCoupons || !specCoupons.length) {
    return []
  }

  // 如果后端返回的 SpecCoupons 已经是正确格式,直接返回
  if (specCoupons.length > 0 && specCoupons[0].specValues && specCoupons[0].coupons) {
    return specCoupons
  }

  // 根据规格组合构建 SpecCoupons 格式
  return specCombinations.map((combo: any) => {
    // 从 combo 中提取规格值
    const specValues = combo.specValues || []

    // 查找该规格组合对应的券数据
    // 假设后端返回的 specCoupons 是按照规格组合顺序排列的数组
    const specCouponData = specCoupons[specCombinations.indexOf(combo)] || {}

    // 整理券列表格式
    const coupons = (specCouponData.Coupons || []).map((coupon: any) => ({
      CVRID: coupon.CVRID || 0,
      Type: coupon.Type || 0,
      TypeName: coupon.TypeName || '',
      RuleNo: coupon.RuleNo || '',
      Name: coupon.Name || '',
      Stock: coupon.Stock || 0,
      Issuer: coupon.Issuer || '',
      SupportPassword: !!coupon.SupportPassword,
      IsThirdParty: !!coupon.IsThirdParty,
      ValidityPeriod: coupon.ValidityPeriod || ''
    }))

    return {
      specValues: specValues,
      coupons: coupons,
      isExpireAutoRefund: specCouponData.isExpireAutoRefund !== false,
      isAnyRefund: specCouponData.isAnyRefund !== false
    }
  })
}

// 商品编码输入拦截：只允许字母、数字、下划线、连字符
const handleCodeInput = (val: string) => {
  formData.value.Code = val.replace(/[^\w\-]/g, '')
}

// 是否是山高权益商品
const isShanGao = computed(() => formData.value.ProductPrepaidType === 3 && formData.value.ProductPlatform === 15)

// 获取山高权益包列表
const loadShanGaoEquityPackages = async () => {
  try {
    const res: any = await getShanGaoEquityPackagesAPI({ mallID: store.getters.mallId })
    if (res.Code === 1 && res.Data) {
      shanGaoEquityPackages.value = res.Data
    }
  } catch (error) {
    console.error('获取山高权益包列表失败:', error)
  }
}

// 选择山高权益包后处理
const handleShanGaoPackageChange = async (packageId: string) => {
  const pkg = shanGaoEquityPackages.value.find(p => p.packageId === packageId)
  if (!pkg) return

  formData.value.Code = pkg.packageId
  formData.value.Name = pkg.packageName

  try {
    const res: any = await getShanGaoEquityPackageDetailAPI({
      equityPackageId:packageId,
      mallID: store.getters.mallId
    })
    if (res.Code === 1 && res.Data?.etcEquitys) {
      const etcEquitys: Array<{ equityLogo: string; remark: string }> = res.Data.etcEquitys
      const html = etcEquitys.map(item => {
        let block = ''
        if (item.equityLogo) {
          block += `<p><img src="${item.equityLogo}" /></p>`
        }
        if (item.remark) {
          block += `<p>${item.remark}</p>`
        }
        return block
      }).join('')
      formData.value.Content = html
    }
  } catch (error) {
    console.error('获取山高权益包详情失败:', error)
  }
}

// 商品类型切换
const handleProductTypeChange = (type: ProductPrepaidType) => {
  // 切换到电子卡券时，重置平台为猫酷券（10），避免残留虚拟商品的平台值
  if (type === ProductPrepaidType.Coupon) {
    if (!formData.value.ProductPlatform || formData.value.ProductPlatform === 1) {
      formData.value.ProductPlatform = isDouYin.value && isTiktokCode.value ? 20 : 10
    }
  }
  // 切换到虚拟商品时，重置平台为通联储值卡（1）
  if (type === ProductPrepaidType.Virtual) {
    formData.value.ProductPlatform = 1
    shanGaoSelectedPackageId.value = ''
  }
  // 其他类型清空平台
  if (type === ProductPrepaidType.Physical || type === ProductPrepaidType.TakeOut) {
    formData.value.ProductPlatform = null
  }
}

// 运送方式变化处理
const handleDeliverTypeChange = () => {
  // 根据运送方式的变化来处理相关逻辑
  console.log('运送方式变化:', formData.value.DeliverType)

  // 如果选择了物流，默认选中（PCL模式下）
  if (isPCL.value) {
    if (!formData.value.DeliverType?.includes(2)) {
      formData.value.DeliverType = [...(formData.value.DeliverType || []), 2]
    }
  }

  // 如果没有选择任何运送方式，默认选中自提（非PCL模式下）
  if (!isPCL.value && (!formData.value.DeliverType || formData.value.DeliverType.length === 0)) {
    formData.value.DeliverType = [1]
  }
}

// 刷新自提点列表
const handleRefreshPickUpList = async () => {
  try {
    const result:any = await getPickUpListAPI({
      MallID: formData.value.MallID,
      ShopID: formData.value.ShopID,
    })
    if (result.Code === 1 && result.Data) {
      pickUpList.value = result.Data
      ElMessage.success('自提点列表刷新成功')
    } else {
      ElMessage.error(result.Message || '刷新自提点列表失败')
    }
  } catch (error) {
    console.error('刷新自提点列表失败:', error)
    ElMessage.error('刷新自提点列表失败')
  }
}

// 去配置自提点（新标签页打开）
const handleGoToConfig = () => {
  const groupId = formData.value.GroupID
  const shopId = formData.value.ShopID
  let routeData: any = null

  if (isGroup.value && groupId) {
    routeData = router.resolve({
      name: 'DeliverTemplate-Index',
      query: { mgroupID: groupId, mallID: formData.value.MallID }
    })
  } else if (shopId) {
    routeData = router.resolve({
      name: 'DeliverTemplate-Index',
      query: { shopID: shopId, mallID: formData.value.MallID }
    })
  } else {
    ElMessage.warning('无法获取配置信息')
    return
  }
  window.open(routeData.href, '_blank')
}

// 分享图上传处理
const handleShareImageSubmit = (e: any) => {
  const url = e.fullPath || ''
  shareImageOptions.value.initImgUrl = url
  formData.value.SharePhoto = url
}

// 规格数据校验函数（参考JS版本的guigeSaveCheck）
const validateSpecData = () => {
  // 如果没有配置规格数据，直接返回成功
  if (!formData.value.GuiGes || formData.value.GuiGes.length === 0) {
    return { valid: true }
  }

  try {
    const specs = JSON.parse(formData.value.GuiGes)
    const specCombinations = JSON.parse(formData.value.GuiGeDatas || '[]')

    // 校验1: 检查是否有规格定义
    if (!specs || specs.length === 0) {
      return {
        valid: false,
        message: '请设置商品规格'
      }
    }

    // 校验2: 检查每个规格是否有规格值
    for (let i = 0; i < specs.length; i++) {
      const spec = specs[i]
      if (!spec.option || spec.option.length === 0) {
        return {
          valid: false,
          message: `请给"${spec.name || spec.select}"设置规格值`
        }
      }

      // 校验3: 检查规格值名称是否包含引号或逗号
      for (let j = 0; j < spec.option.length; j++) {
        const option = spec.option[j]
        const optionName = option.name || option
        if (typeof optionName === 'string') {
          if (optionName.indexOf("'") >= 0 || optionName.indexOf('"') >= 0) {
            return {
              valid: false,
              message: '规格值不能包含单引号或双引号'
            }
          }
          if (optionName.indexOf(',') >= 0) {
            return {
              valid: false,
              message: '规格值不能包含英文逗号'
            }
          }
        }
      }
    }

    // 校验4: 检查是否有规格组合数据
    if (!specCombinations || specCombinations.length === 0) {
      return {
        valid: false,
        message: '请完善规格组合数据'
      }
    }

    // 校验5: 检查每个规格组合的必填字段
    for (let i = 0; i < specCombinations.length; i++) {
      const combo = specCombinations[i]

      // 检查库存
      if (!combo.stock || combo.stock === '' || parseInt(combo.stock) <= 0) {
        return {
          valid: false,
          message: `请设置第${i + 1}个规格组合的库存`
        }
      }

      // 检查销售价
      if (!combo.sumPrice || combo.sumPrice === '' || parseFloat(combo.sumPrice) <= 0) {
        return {
          valid: false,
          message: `请设置第${i + 1}个规格组合的销售价`
        }
      }

      // 检查需支付价格
      if (combo.price === '' || parseFloat(combo.price) < 0) {
        return {
          valid: false,
          message: `请设置第${i + 1}个规格组合的需支付价格`
        }
      }

      // 检查需支付价格不能大于销售价
      if (parseFloat(combo.price) > parseFloat(combo.sumPrice)) {
        return {
          valid: false,
          message: `第${i + 1}个规格组合的需支付价格不能大于销售价`
        }
      }

      // 检查SKU编码
      const code = combo.code || ''
      if (code && (code.indexOf("'") >= 0 || code.indexOf('"') >= 0)) {
        return {
          valid: false,
          message: `第${i + 1}个规格组合的SKU编码不能包含单引号或双引号`
        }
      }

      // 检查默认SKU是否设置销售
      if (combo.isDefault && combo.isSale === false) {
        return {
          valid: false,
          message: '默认SKU必须设置为销售状态'
        }
      }
    }

    return { valid: true }
  } catch (error) {
    console.error('规格数据校验失败:', error)
    return {
      valid: false,
      message: '规格数据格式错误'
    }
  }
}

// 计算自提有效期 TimeType 转换值（buildSubmitData 与确认弹框共用）：
// 非实物商品无自提有效期配置，TimeType=0（None），跳过后端自提校验
// 实物商品：PickUpType=1→原值(1=小时/2=天)，PickUpType=2→3，PickUpType=3→小时4/天5
const calcTimeTypeValue = () => {
  const isPhysical = formData.value.ProductPrepaidType === 0
  if (!isPhysical) return 0
  let timeTypeValue = formData.value.TimeType || 2
  if (formData.value.PickUpType === 2) {
    timeTypeValue = 3
  } else if (formData.value.PickUpType === 3) {
    timeTypeValue = formData.value.TimeType === 1 ? 4 : 5
  }
  return timeTypeValue
}

// 构建确认弹框展示数据（对齐老版 product.js setConfirmModal 逻辑）
const buildConfirmModalData = (submitData: any) => {
  const redSpan = (str: any) => `<span style="color:red;">${str}</span>`

  // 自提点地址文本
  const getPickUpAddrText = (id: number) => {
    const item: any = pickUpList.value.find((p: any) => p.ID === id)
    return item ? `${item.PText || ''}${item.CText || ''}${item.AText || ''}${item.Address || ''}` : ''
  }

  // sku 表格行
  const skuList = (specFormData.value.specCombinations || []).map((combo: any) => ({
    skuName: (combo.specValues || []).join(','),
    marketPrice: combo.marketPrice,
    costPrice: combo.costPrice,
    sumPrice: combo.sumPrice,
    price: combo.price,
    point: combo.point,
    stock: combo.stock
  }))

  // 提货点 + 提货有效期（实物商品且选了自提时显示）
  const showPickUp = formData.value.ProductPrepaidType === 0 && !!formData.value.DeliverType?.includes(1)
  let pickUpAddr = ''
  let pickUpTimeHtml = ''
  if (showPickUp) {
    const pickUpType = formData.value.PickUpType
    const timeTypeValue = submitData?.PickUpConfig?.TimeType ?? calcTimeTypeValue()
    if (pickUpType === 3) {
      // 用户预约提货：展示已选的多个自提点
      const selectedIds = formData.value.PickUpConfigIDList || []
      pickUpAddr = pickUpList.value
        .filter((p: any) => selectedIds.includes(p.ID))
        .map((p: any) => `<div>${p.PText || ''}${p.CText || ''}${p.AText || ''}${p.Address || ''}</div>`)
        .join('')
      pickUpTimeHtml = '超过预约时段' + redSpan(formData.value.time)
      if (timeTypeValue === 5) {
        pickUpTimeHtml += redSpan('天内')
      } else if (timeTypeValue === 4) {
        pickUpTimeHtml += redSpan('小时内')
      }
    } else if (pickUpType === 2) {
      pickUpAddr = getPickUpAddrText(formData.value.storePickUpConfigID)
      pickUpTimeHtml = redSpan(`${formData.value.BeginTime || ''} - ${formData.value.EndTime || ''} 内`)
    } else {
      // PickUpType === 1 下单后有效期内
      pickUpAddr = getPickUpAddrText(formData.value.storePickUpConfigID)
      pickUpTimeHtml = '下单后' + redSpan(formData.value.time)
      if (timeTypeValue === 2) {
        pickUpTimeHtml += redSpan('天内')
      } else if (timeTypeValue === 1) {
        pickUpTimeHtml += redSpan('小时内')
      }
    }
    pickUpTimeHtml += '提货有效，逾期将'
    if (formData.value.overDueType === 1) {
      pickUpTimeHtml += redSpan('自动退款')
    } else if (formData.value.overDueType === 2) {
      pickUpTimeHtml += redSpan('完成交易')
    }
  }

  // 兑换点（电子券时显示）
  const showExchange = formData.value.ProductPrepaidType === 2
  const exchangeAddr = showExchange ? getPickUpAddrText(formData.value.storePickUpConfigID) : ''

  return {
    productName: formData.value.Name || '',
    skuList,
    showPickUp,
    pickUpAddr,
    pickUpTimeHtml,
    showExchange,
    exchangeAddr
  }
}

// 构建提交入参
const buildSubmitData = () => {
  let guiGes: any[] = []
  let guiGeDatas: any[] = []
  try {
    guiGes = formData.value.GuiGes ? JSON.parse(formData.value.GuiGes) : []
    guiGeDatas = formData.value.GuiGeDatas ? JSON.parse(formData.value.GuiGeDatas) : []
  } catch (e) {
    console.error('解析规格数据失败:', e)
  }

  // 电子卡券：将 specCoupons 的券数据合并到对应 guiGeDatas 的 guigeCouponDatas 字段
  if (formData.value.ProductPrepaidType === 2 && formData.value.specCoupons?.length) {
    guiGeDatas = guiGeDatas.map((guige: any, idx: number) => {
      const specCoupon = formData.value.specCoupons[idx]
      return {
        ...guige,
        guigeCouponDatas: (specCoupon?.coupons || []).map((c: any) => ({
          CVRID: c.CVRID || 0,
          TypeName: c.TypeName || '',
          Type: c.Type || 0,
          RuleNo: c.RuleNo || '',
          Name: c.Name || '',
          StoreOverCount: 0,
          Provide: null,
          ProvideShopList: null,
          IsSupportPassword: c.SupportPassword || false,
          IsThirdVCode: c.IsThirdParty || false,
          YXQ: null
        })),
        expireAutoRefund: specCoupon?.isExpireAutoRefund !== false,
        anyRefund: specCoupon?.isAnyRefund !== false,
      }
    })
  }

  // 计算DeliverType值（对应 DeliverType 枚举）：
  // 电子卡券(2) → 4(Coupon)，虚拟商品(3) → 5(Virtual)
  // 餐饮商品(4) → 0（Service层入库时自动设为 StorePickup，前端不传避免触发自提校验）
  // 实物商品(0) → 按 UI 选择计算
  let deliverTypeValue = 0
  const isPhysical = formData.value.ProductPrepaidType === 0
  if (formData.value.ProductPrepaidType === 2) {
    deliverTypeValue = 4  // Coupon
  } else if (formData.value.ProductPrepaidType === 3) {
    deliverTypeValue = 5  // Virtual
  } else if (isPhysical) {
    if (formData.value.DeliverType?.includes(1) && formData.value.DeliverType?.includes(2)) {
      deliverTypeValue = 3
    } else if (formData.value.DeliverType?.includes(2)) {
      deliverTypeValue = 2
    } else if (formData.value.DeliverType?.includes(1)) {
      deliverTypeValue = 1
    }
  }

  // TimeType 转换（严格对应原始 product-add.js getData 逻辑）：
  // 非实物商品无自提有效期配置，TimeType=0（None），跳过后端自提校验
  // 实物商品：PickUpType=1→原值(1=小时/2=天)，PickUpType=2→3，PickUpType=3→小时4/天5
  let timeTypeValue = calcTimeTypeValue()

  // 取第一个规格组合的价格作为商品主价格
  const firstCombo = guiGeDatas[0] || {}

  const submitData: any = {
    ProductCategoryMapList: formData.value.ProductPrepaidType === 4 ? [] : (formData.value.CustomerCategoryID || []),
    Product: {
      ID: pgtype.value === 'copy' ? 0 : formData.value.ID || 0,
      GroupID: formData.value.GroupID || 0,
      MallID: formData.value.MallID || 0,
      ShopID: formData.value.ShopID || 0,
      ChannelID: formData.value.ChannelID || 0,
      ProductSource: ispcl.value ? 4 : (isGroup.value ? 5 : 1),
      ProductSource3TP: isShanGao.value ? 14 : (formData.value.ProductSource3TP || 0),
      ProductTypeID: 0,
      BrandID: 0,
      Name: formData.value.Name || '',
      Code: formData.value.Code || '',
      Price: firstCombo.price || 0,
      MarketPrice: firstCombo.marketPrice || 0,
      Bonus: 0,
      Unit: formData.value.Unit || '',
      SellingPoints: formData.value.SellingPoints || '',
      StoreCount: formData.value.StoreCount || 0,
      SaleCount: 0,
      HasQtyLimit: formData.value.HasQtyLimit || false,
      QtyLimit: formData.value.QtyLimit || 0,
      PeriodLimitType: formData.value.PeriodLimitType || 1,
      QtyLimitType: formData.value.QtyLimitType || 1,
      DeliverTemplateID: formData.value.DeliverTemplateID || 0,
      IsNeedBooking: false,
      IsAllowRefund: false,
      RefundDays: null,
      CouponValidityDays: null,
      DeliverType: deliverTypeValue,
      OnSaleTime: null,
      RejctOnSaleTime: null,
      OnSaleStatus: 3,
      Remark1: formData.value.Remark1 || null,
      Remark2: formData.value.Remark2 || null,
      Rank: formData.value.Rank || 0,
      RankByMall: 0,
      ProductPrepaidType: formData.value.ProductPrepaidType || 0,
      ProductPlatform: formData.value.ProductPlatform || 1,
      PlatformLimitType: formData.value.PlatformLimitType || 2,
      PutawayStartTime: formData.value.PutawayStartTime || null,
      BeforeStartTimeHide: formData.value.BeforeStartTimeHide || false,
      PutawayEndTime: formData.value.PutawayEndTime || null,
      OverEndTimeHide: formData.value.OverEndTimeHide || false,
      ExpensesType: 4,
      HasCustomClear: formData.value.HasCustomClear || false,
      IsOpenCLDiscount: false,
      IsSBDTime: formData.value.IsSBDTime || false,
      WarehouseCode: formData.value.WarehouseCode || null,
      ParkingFee: formData.value.ParkingFee || 0,
      Status: 1,
      CreatorID: 0,
      Creator: null,
      CreateTime: new Date().toISOString(),
      UpdatorID: 0,
      Updator: null,
      UpdateTime: formData.value.UpdateTime || new Date().toISOString()
    },
    GuiGes: guiGes,
    GuiGeDatas: guiGeDatas,
    Photos: formData.value.PictureOne || [],
    PhotoGuiges: (guiGes[0]?.option || []).map((opt: any) => opt.img || '').filter((img: string) => !!img),
    Content: formData.value.Content || '',
    Video: formData.value.Video || null,
    SharePhoto: formData.value.SharePhoto || null,
    ShareTitle: formData.value.ShareTitle || null,
    PickUpConfig: {
      ID: 0,
      GroupID: formData.value.GroupID || 0,
      MallID: formData.value.MallID || 0,
      ShopID: formData.value.ShopID || 0,
      ProductID: 0,
      ProductCode: null,
      StorePickUpConfigID: !isPhysical ? (formData.value.storePickUpConfigID || 0)
        : (formData.value.PickUpType === 3
          // 用户预约提货：PickUpConfigIDList 有值时取第一个满足后端 StorePickUpConfigID 校验，同时传 PickUpConfigIDList
          ? ((formData.value.PickUpConfigIDList && formData.value.PickUpConfigIDList.length > 0)
            ? formData.value.PickUpConfigIDList[0]
            : 0)
          : (formData.value.storePickUpConfigID || 0)),
      PickUpConfigIDList: isPhysical && formData.value.PickUpType === 3
        ? (formData.value.PickUpConfigIDList || [])
        : null,
      Time: isPhysical ? (formData.value.time || 0) : 0,
      TimeType: timeTypeValue,
      BeginTime: isPhysical ? (formData.value.BeginTime || null) : null,
      EndTime: isPhysical ? (formData.value.EndTime || null) : null,
      OverDueType: isPhysical ? (formData.value.overDueType || 1) : 1,
      Status: 0,
      CreateTime: '0001-01-01T00:00:00',
      CreatorID: 0,
      Creator: null,
      UpdateTime: '0001-01-01T00:00:00',
      UpdatorID: 0,
      Updator: null
    },
    IsLimitPickUp: false,
    Expand: {
      ID: 0,
      MallId: formData.value.MallID || 0,
      ShopId: formData.value.ShopID || 0,
      ProductId: formData.value.ID || 0,
      OpenedPreSaleCount: formData.value.OpenedPreSaleCount || false,
      PreSaleCount: formData.value.PreSaleCount || 0,
      StartNum: formData.value.StartNum || 0,
      Tax: 0,
      VATTax: 0,
      TaxCategoryCode: null,
      TaxProductCode: null,
      BanTax: false,
      RejectReson: null,
      IsFullScreen: formData.value.OpenedIsFullScreen || false,
      ThirdSkuList: (formData.value.ThirdSkuList || []).map((s: any) => ({
        SkuName: s.skuName,
        SkuCode: s.skuCode,
        SkuPrice: s.skuPrice
      })),
      OpenServiceLabel: formData.value.OpenServiceLabel || false,
      ServiceLabelIdList: formData.value.ServiceLabelIds || [],
      ThirdProductTemplateID: null,
      ThirdProductType: null,
      CloseShare: formData.value.CloseShare || false,
      OnlyLiveBroadcast: formData.value.OnlyLiveBroadcast || false,
      TiktokProductType: formData.value.TiktokProductType || 0,
      TiktokSettleType: formData.value.TiktokSettleType || 0,
      RechargeAccountTypeList: formData.value.RechargeAccountTypeList || null,
      TiktokShopIdList: (isDouYin.value && isTiktokCode.value) ? (formData.value.TiktokShopIdList || []) : null,
      TiktokShopList: null,
      TiktokCodeTimeType: (isDouYin.value && isTiktokCode.value) ? (formData.value.TiktokCodeTimeType || 1) : 1,
      TiktokCodeSTime: (isDouYin.value && isTiktokCode.value) ? (formData.value.TiktokCodeSTime || null) : null,
      TiktokCodeETime: (isDouYin.value && isTiktokCode.value) ? (formData.value.TiktokCodeETime || null) : null,
      TiktokCodeValidDay: (isDouYin.value && isTiktokCode.value) ? (formData.value.TiktokCodeValidDay || 0) : 0,
      CreateTime: '0001-01-01T00:00:00',
      CreatorID: 0,
      Creator: null,
      UpdateTime: '0001-01-01T00:00:00',
      UpdatorID: 0,
      Updator: null
    },
    CategoryIdList: formData.value.ProductPrepaidType === 4 ? (formData.value.CustomerCategoryID || []) : [],
    DeliveryChannelType: isDouYin.value ? 24 : 0
  }

  return submitData
}

// 确认弹框状态
const showConfirmDialog = ref(false)
const confirmDialogData = ref<any>({})
const pendingSubmitData = ref<any>(null)

// 真正提交落库（由确认弹框"确定无误"触发）
const doSubmit = async () => {
  const submitData = pendingSubmitData.value || buildSubmitData()
  loading.value = true
  try {
    // 提交数据（后端接收参数名为entity）
    const isPCL = route.query.ispcl === '1'
    const isGroup = route.query.isgroup === '1'

    let result: any = null
    if (isDouYin.value) {
      result = await addUpdateDYProductAPI( submitData)
    } else if (isGroup) {
      result = await addUpdateGroupProductAPI( submitData )
    } else if (isPCL) {
      result = await addUpdateProductPCLAPI(  submitData )
    } else {
      result = await addUpdateProductAPI(  submitData )
    }

    if (result.Code === 1) {
      router.push({
        name:isDouYin.value ? 'Product-DouYinProductList': 'Product-ProductList',
        query:{mallId: store.getters.mallId, shopId: store.getters.shopId,ispcl:route.query.ispcl,isgroup:route.query.isgroup,fromtype:route.query.fromtype}
      })
    } else {
      ElMessage.error(result.Message || (pgtype.value === 'add' || pgtype.value === 'copy' ? '添加失败' : '编辑失败'))
    }
  } catch (error: any) {
    console.error('提交失败:', error)
    if (error !== false) {
      ElMessage.error('提交失败')
    }
  } finally {
    loading.value = false
    pendingSubmitData.value = null
  }
}

// 确认弹框"确定无误"回调
const handleConfirmSubmit = () => {
  doSubmit()
}

// 提交表单
const handleSubmit = async () => {
  try {
    await formRef.value?.validate()

    // 前端规格数据校验
    const specValidationResult = validateSpecData()
    if (!specValidationResult.valid) {
      ElMessage.error(specValidationResult.message)
      return
    }

    // 电子卡券时必须选择券兑换地点（自提点）
    if (formData.value.ProductPrepaidType === 2 && !formData.value.storePickUpConfigID) {
      ElMessage.error('请选择券兑换地点')
      return
    }

    // 实物商品选了自提时，校验自提点是否已选
    if (formData.value.ProductPrepaidType === 0 && formData.value.DeliverType?.includes(1)) {
      if (formData.value.PickUpType === 3) {
        if (!formData.value.PickUpConfigIDList || formData.value.PickUpConfigIDList.length === 0) {
          ElMessage.error('请选择自提点')
          return
        }
      } else {
        if (!formData.value.storePickUpConfigID) {
          ElMessage.error('请选择自提点')
          return
        }
      }
    }

    loading.value = true

    // 构建提交数据（预校验与最终落库复用同一份数据）
    const submitData = buildSubmitData()

    // 提交前预校验（对齐老版 saveConfirm 的 PreCheck 流程）
    const preRes: any = await preCheckProductAPI(submitData)
    if (preRes.Code !== 1) {
      ElMessage.error(preRes.Message || '校验失败')
      return
    }

    // 预校验通过，根据商户配置决定是否弹出二次确认弹框
    pendingSubmitData.value = submitData
    if (isProductInfoConfirm.value) {
      confirmDialogData.value = buildConfirmModalData(submitData)
      showConfirmDialog.value = true
    } else {
      // 未开启二次确认，直接提交落库
      await doSubmit()
    }
  } catch (error: any) {
    console.error('提交失败:', error)
    if (error !== false) {
      ElMessage.error('提交失败')
    }
  } finally {
    loading.value = false
  }
}

// 重置表单
const handleReset = () => {
  formRef.value?.resetFields()
}
const getDouyinConfig = async () => {
  const res: any = await getTiktokAppletConfigGetMallConfigAPI({ mallId: store.getters.mallId, })
  if (res.Code === 1 && !isNullOrEmpty(res.Data)) {
    douyinconfig.value = res?.Data
    douyinconfig.value.Version  = res.Data?.Version || 10
    moreShowObj.value.openSubAccount = res.Data?.OpenSubAccount || false
  }else{
    douyinconfig.value = { Version:10,OpenSubAccount:false}
  }
}
const getshopConfig = async () => {
  const res: any = await getShopConfigGetShopShowConfigByShopIDAPI({ mallID: store.getters.mallId, shopId: store.getters.shopId, })
  if (res.Code === 1) {
    shopConfig.value = res.Data
  }
}

// 获取商户基础配置（用于判断是否需要商品信息二次确认）
const getshopBaseConfig = async () => {
  try {
    const params = {
      MallID: store.getters.mallId,
      ShopID: ispcl.value ? 7777777 : store.getters.shopId,
      GroupID: store.getters.groupId,
    }
    let res: any
    if (ispcl.value) {
      res = await getShopBaseConfigForPCLAPI(params)
    } else if (isGroup.value) {
      res = await getShopBaseConfigForGroupAPI(params)
    } else {
      res = await getShopBaseConfigAPI(params)
    }
    if (res.Code === 1 && res.Data) {
      shopBaseConfig.value = res.Data
    }
  } catch (error) {
    console.error('获取商户基础配置失败:', error)
  }
}

// 是否需要商品保存前的二次确认（由商户基础配置 IsProductInfoConfirm 控制）
const isProductInfoConfirm = computed(() => !!shopBaseConfig.value?.IsProductInfoConfirm)
onMounted(async () => {
  // 获取商场配置，判断是否为抖音商城
  // const deliveryChannelType = store.getters.mallConfig?.DeliveryChannelType
  //  isDouYin.value = deliveryChannelType === 24 // 抖音小程序

  await getDouyinConfig()

  await getshopConfig()

  await getshopBaseConfig()

  // 新建模式不预设运送方式，由用户自主选择；编辑/复制由 getDetailByProductID 回填
  if (pgtype.value !== 'add' && pgtype.value !== 'copy') {
    if (isPCL.value) {
      formData.value.DeliverType = [2]
    } else {
      formData.value.DeliverType = [1]
    }
  } else {
    formData.value.DeliverType = []
  }
  //获取渠道列表
  getChannelList()
  // 获取自提点列表
  try {
    const pickUpResult: any = await getPickUpListAPI({
      MallID: formData.value.MallID,
      ShopID: formData.value.ShopID,
    })
    if (pickUpResult.Code === 1 && pickUpResult.Data) {
      pickUpList.value = pickUpResult.Data
    }
  } catch (error) {
    console.error('获取自提点列表失败:', error)
  }

  // 获取运费模板列表
  try {
    const deliverResult: any = await getDeliverTemplateListAPI({
      MallID: formData.value.MallID,
      shopID: formData.value.ShopID,
      TierType: route.query.ispcl === '1' ? 2 : 1,
      PageIndex: 1,
      PageSize: 1000,
      Status: 1,

    })
    if (deliverResult.Code === 1 && deliverResult?.Data?.DeliverTemplates?.length) {
      deliverTemplates.value = deliverResult.Data.DeliverTemplates
    }
  } catch (error) {
    console.error('获取运费模板列表失败:', error)
  }
  if (pgtype.value === 'copy') {
    formData.value.Name = ''
    formData.value.ProductID = null
  }
  if (pgtype.value === 'copy' && ispcl.value) {
    //公共商品库层复制到商户层时，需要清空掉一二级分类选择
    //公共商品库层复制到商户层时，需要清空掉运费模板
    formData.value.Category1ID = undefined
    formData.value.Category2ID = undefined
    formData.value.DeliverTemplateID = undefined
  }
  // 抖音模式下默认选中电子卡券
  if (isDouYin.value) {
    formData.value.ProductPrepaidType = ProductPrepaidType.Coupon
    // 根据抖音配置版本设置平台：isTiktokCode(Version=10)选抖音码(20)，否则选猫酷券(10)
    formData.value.ProductPlatform = isTiktokCode.value ? 20 : 10
  }
  if (!isNullOrEmpty(productId.value)) {
    //编辑模式调用接口获取详情
    await getDetailByProductID()
  }




})
//获取商品详情
const getDetailByProductID = async () => {
  // 获取商品详情如果是编辑/copy 等情况
  try {
    let result: any = null
    if (isDouYin.value) {
      result = await getProductDetailForDouYinAPI({ id: productId.value, mallID: store.getters.mallId, shopId: store.getters.shopId })
    } else if (isPCL.value) {
      result = await getProductDetailForPCLAPI({ id: productId.value, mallID: store.getters.mallId, shopId: store.getters.shopId })
    } else {
      result = await getProductDetailAPI({ id: productId.value, mallID: store.getters.mallId, shopId: store.getters.shopId })
    }

    if (result.Code === 1 && result.Data) {
      const data = result.Data
      // isDouYin.value = data.ProductDeliveryChannels?.ChannelType === 24
      moreShowObj.value.isThirdPartyProduct = ![0, 1, 4, 7, 9, 12,].includes(data.Product?.ProductSource3TP)
      moreShowObj.value.douyinSaleStatus = data.ProductDeliveryChannels?.SaleStatus || 0
      moreShowObj.value.openSubAccount = douyinconfig.value?.OpenSubAccount || false
      // 基本商品信息
      formData.value.ProductID = data.Product?.ID
      formData.value.ID = data.Product?.ID
      formData.value.UpdateTime = data.Product?.UpdateTime || ''
      formData.value.WarehouseCode = data.Product?.WarehouseCode || ''
      formData.value.ParkingFee = data.Product?.ParkingFee || 0
      formData.value.PlatformLimitType = data.Product?.PlatformLimitType || 2
      formData.value.RechargeAccountTypeList = data.Expand?.RechargeAccountTypeList || []
      formData.value.TiktokSettleType = data.Expand?.TiktokSettleType || 1
      formData.value.Name = data.Product?.Name || ''
      formData.value.Code = data.Product?.Code || ''
      formData.value.Unit = data.Product?.Unit || ''
      formData.value.SellingPoints = data.Product?.SellingPoints || ''
      formData.value.StoreCount = data.Product?.StoreCount
      formData.value.Rank = data.Product?.Rank || 0
      formData.value.Remark1 = data.Product?.Remark1 || ''
      formData.value.Remark2 = data.Product?.Remark2 || ''

      // 商品类型
      formData.value.ProductPrepaidType = data.Product?.ProductPrepaidType || 0
      formData.value.ProductPlatform = data.Product?.ProductPlatform || 1
      // 商品来源：MallCoo(1)和None(0)都归为"商家自营"(0)
      const source3TP = data.Product?.ProductSource3TP || 0
      formData.value.ProductSource3TP = (source3TP === 0 || source3TP === 1) ? 0 : source3TP

      // 山高权益包回填（编辑/复制/查看时，用Code回填选中的权益包ID）
      if (data.Product?.ProductPlatform === 15 && data.Product?.Code) {
        shanGaoSelectedPackageId.value = data.Product.Code
      }

      // 限购设置
      formData.value.HasQtyLimit = data.Product?.HasQtyLimit || false
      formData.value.QtyLimit = data.Product?.QtyLimit || 0
      formData.value.QtyLimitType = data.Product?.QtyLimitType || 1
      formData.value.PeriodLimitType = data.Product?.PeriodLimitType || 1

      // 起售数量
      formData.value.StartNum = data.Expand?.StartNum || 1

      // 预设销量
      formData.value.OpenedPreSaleCount = data.Expand?.OpenedPreSaleCount || false
      formData.value.PreSaleCount = data.Expand?.PreSaleCount || 0

      // 清关信息
      formData.value.HasCustomClear = data.Product?.HasCustomClear || false

      // 分类：餐饮商品用 CategoryIdList，普通商品用 CustomerCategoryIDList
      if (data.Product?.ProductPrepaidType === 4) {
        formData.value.CustomerCategoryID = data.CategoryIdList || []
      } else {
        formData.value.CustomerCategoryID = data.CustomerCategoryIDList || []
      }

      // 商品详情
      formData.value.Content = data.ProductDesc?.Desc || ''

      // 图片（存 filePath/Url，ImageUploader 展示时会自动用 formatImgUrl 转换）
      if (data.Photos && data.Photos.length > 0) {
        formData.value.PictureOne = data.Photos.map((photo: any) => photo.Url || '')
      }

      // 视频
      formData.value.Video = data.Video || ''

      // 分享设置
      formData.value.ShareTitle = data.ProductDesc?.ShareTitle || ''
      formData.value.SharePhoto = data.SharePhoto || ''
      formData.value.CloseShare = data.Expand?.CloseShare || false

      // 全屏模式
      formData.value.OpenedIsFullScreen = data.Expand?.IsFullScreen || false

      // 标签
      formData.value.ServiceLabelIds = data.Expand?.ServiceLabelIdList || []
      formData.value.OpenServiceLabel = data.Expand?.OpenServiceLabel || false

      // 渠道
      formData.value.ChannelID = data.Product?.ChannelID || 0

      // 运送方式
      const deliverType = data.Product?.DeliverType || 1
      formData.value.DeliverType = []
      if (deliverType === 1 || deliverType === 3) {
        formData.value.DeliverType.push(1)
      }
      if (deliverType === 2 || deliverType === 3) {
        formData.value.DeliverType.push(2)
      }

      // 运费模板（0 表示未配置，不回填到下拉框）
      formData.value.DeliverTemplateID = data.Product?.DeliverTemplateID || undefined
      formData.value.IsSBDTime = data.Product?.IsSBDTime || false

      // 自提配置：后端 TimeType（PickUpTimeType 枚举）→ 前端 PickUpType（UI单选）+ TimeType（UI 1=小时/2=天）
      // None=0,Hour=1,Day=2,FixedInterval=3,PreBookHour=4,PreBookDay=5
      const backendTimeType = data.PickUpConfig?.TimeType ?? 0
      if (backendTimeType === 3) {
        formData.value.PickUpType = 2           // 按固定时段
        formData.value.TimeType = 2
      } else if (backendTimeType === 4) {
        formData.value.PickUpType = 3           // 用户预约提货（小时）
        formData.value.TimeType = 1
      } else if (backendTimeType === 5) {
        formData.value.PickUpType = 3           // 用户预约提货（天）
        formData.value.TimeType = 2
      } else if (backendTimeType === 1) {
        formData.value.PickUpType = 1           // 下单后有效期内（小时）
        formData.value.TimeType = 1
      } else {
        formData.value.PickUpType = 1           // 下单后有效期内（天，默认）
        formData.value.TimeType = 2
      }
      formData.value.time = data.PickUpConfig?.Time || 0
      formData.value.overDueType = data.PickUpConfig?.OverDueType || 1
      formData.value.BeginTime = data.PickUpConfig?.BeginTime || undefined
      formData.value.EndTime = data.PickUpConfig?.EndTime || undefined
      formData.value.isLimitPickUp = data.PickUpConfig?.IsLimitPickUp || false
      // PickUpType=3（用户预约提货）用多选 PickUpConfigIDList；其他用单选 storePickUpConfigID
      if (formData.value.PickUpType === 3) {
        formData.value.PickUpConfigIDList = data.PickUpConfig?.PickUpConfigIDList || []
        formData.value.storePickUpConfigID = undefined
      } else {
        formData.value.storePickUpConfigID = data.PickUpConfig?.StorePickUpConfigID || undefined
        formData.value.PickUpConfigIDList = []
      }

      // 自动开售/销售结束时间
      formData.value.PutawayStartTime = data.Product?.PutawayStartTime || undefined
      formData.value.PutawayEndTime = data.Product?.PutawayEndTime || undefined
      formData.value.BeforeStartTimeHide = data.Product?.BeforeStartTimeHide || false
      formData.value.OverEndTimeHide = data.Product?.OverEndTimeHide || false

      // 抖音相关
      formData.value.TiktokProductType = data.Expand?.TiktokProductType || 0
      formData.value.OnlyLiveBroadcast = data.Expand?.OnlyLiveBroadcast || false

      // 抖音码配置回填
      if (isDouYin.value) {
        formData.value.TiktokShopIdList = data.Expand?.TiktokShopIdList || []
        formData.value.TiktokCodeTimeType = data.Expand?.TiktokCodeTimeType || 1
        formData.value.TiktokCodeSTime = data.Expand?.TiktokCodeSTime || undefined
        formData.value.TiktokCodeETime = data.Expand?.TiktokCodeETime || undefined
        formData.value.TiktokCodeValidDay = data.Expand?.TiktokCodeValidDay || 0
        // 回填门店名称（TiktokShopList 包含门店信息）
        if (data.Expand?.TiktokShopList && Array.isArray(data.Expand.TiktokShopList)) {
          selectedShopNames.value = data.Expand.TiktokShopList.map((s: any) => s.ShopName || s.Name || String(s.ShopID || s.ID || ''))
        }
      }

      // 关联第三方SKU回填
      if (data.Expand?.ThirdSkuList && Array.isArray(data.Expand.ThirdSkuList)) {
        formData.value.ThirdSkuList = data.Expand.ThirdSkuList.map((s: any) => ({
          skuName: s.SkuName || '',
          skuCode: s.SkuCode || '',
          skuPrice: Number(s.SkuPrice) || 0
        }))
      }

      // 电子券配置
      formData.value.isExpireAutoRefund = true
      formData.value.isAnyRefund = true
      formData.value.specCoupons = []

      // 处理规格数据
      if (data.ProductPropertys && data.ProductPropertys.length > 0) {
        // 构建规格定义
        const specs = data.ProductPropertys.map((prop: any) => ({
          id: prop.ID,
          name: prop.Name,
          values: data.ProductPropertyValues
            .filter((val: any) => val.ProductPropertyID === prop.ID)
            .map((val: any) => ({
              id: val.ID,
              name: val.Name,
              image: val.ImgUrl || ''
            }))
        })).filter((spec: any) => spec.values.length > 0)

        // 构建规格组合
        const specCombinations = (data.ProductSpecs || []).map((spec: any) => {
          const expense = data.ProductSpecExpensess?.find((e: any) => e.ProductSpecID === spec.ID)
          const propertyNames = spec.PropertyValueNames?.split(',') || []
          const propertyIDs: number[] = spec.PropertyValueIds
            ? spec.PropertyValueIds.split(',').map(Number)
            : (spec.PropertyIds && spec.PropertyIds !== '-1'
              ? spec.PropertyIds.split(',').map(Number)
              : [])

          return {
            specID: spec.ID,
            specValues: propertyNames,
            option1ID: propertyIDs[0] || 0,
            option2ID: propertyIDs[1] || 0,
            option3ID: propertyIDs[2] || 0,
            code: spec.Code || '',
            marketPrice: expense?.MarketPrice || 0,
            costPrice: expense?.CostPrice || 0,
            sumPrice: expense?.SumPrice || 0,
            price: expense?.Price || 0,
            point: expense?.Points || 0,
            stock: spec.StoreCount || 0,
            isDefault: spec.IsDefault || false,
            isSale: spec.IsSale !== false
          }
        })

        // 按笛卡尔积顺序排序规格组合，确保表格单元格合并正确
        // 排序依据：每个规格值在对应规格定义中的索引位置
        specCombinations.sort((a: any, b: any) => {
          for (let d = 0; d < specs.length; d++) {
            const valuesOrder = specs[d].values.map((v: any) => v.name)
            const aIdx = valuesOrder.indexOf(a.specValues[d])
            const bIdx = valuesOrder.indexOf(b.specValues[d])
            if (aIdx !== bIdx) return aIdx - bIdx
          }
          return 0
        })

        // 更新 specFormData
        specFormData.value.specs = specs
        specFormData.value.specCombinations = specCombinations

        // 电子卡券：按 SpecID 分组 SpecCoupons，与规格组合对应重建 specCoupons
        if (data.Product?.ProductPrepaidType === 2 && data.SpecCoupons?.length) {
          const specCouponsBySpecID = new Map<number, any[]>()
            ; (data.SpecCoupons as any[]).forEach((sc: any) => {
              if (!specCouponsBySpecID.has(sc.SpecID)) {
                specCouponsBySpecID.set(sc.SpecID, [])
              }
              specCouponsBySpecID.get(sc.SpecID)!.push(sc)
            })

          formData.value.specCoupons = (data.ProductSpecs || []).map((spec: any) => {
            const couponList = specCouponsBySpecID.get(spec.ID) || []
            const first = couponList[0]
            return {
              specValues: spec.PropertyValueNames?.split(',') || [],
              coupons: couponList.map((sc: any) => ({
                CVRID: sc.CVRID || 0,
                Type: sc.Type || 0,
                TypeName: sc.TypeName || '',
                RuleNo: sc.RuleNo || '',
                Name: sc.Name || '',
                Stock: sc.StoreOverCount || 0,
                Issuer: sc.Provide || '',
                SupportPassword: !!sc.IsSupportPassword,
                IsThirdParty: !!sc.IsThirdVCode,
                ValidityPeriod: sc.YXQ || ''
              })),
              isExpireAutoRefund: first?.ExpireAutoRefund !== false,
              isAnyRefund: first?.AnyRefund !== false
            }
          })
        }

        // 编辑模式下记录原始规格组合的specValues标识（用于禁止老规格操作券）
        if (pgtype.value === 'edit') {
          originalSpecKeysForCoupon.value = specCombinations.map((combo: any) =>
            (combo.specValues || []).join(',')
          ).filter((key: string) => key)
        }

        // 同步到 formData 的字符串格式
        const guigeFormat = specs.map((spec: any) => ({
          selectID: spec.id || 0,
          select: spec.name,
          option: spec.values.map((v: any) => ({
            id: v.id,
            name: v.name,
            img: v.image
          }))
        }))

        const guigeDataFormat = specCombinations.map((combo: any) => ({
          option1: combo.specValues[0] || '',
          option2: combo.specValues[1] || '',
          option3: combo.specValues[2] || '',
          option1ID: combo.option1ID || 0,
          option2ID: combo.option2ID || 0,
          option3ID: combo.option3ID || 0,
          marketPrice: combo.marketPrice,
          costPrice: combo.costPrice,
          sumPrice: combo.sumPrice,
          price: combo.price,
          point: combo.point,
          stock: combo.stock,
          code: combo.code,
          isDefault: combo.isDefault,
          isSale: combo.isSale,
          expireAutoRefund: formData.value.isExpireAutoRefund,
          anyRefund: formData.value.isAnyRefund
        }))

        formData.value.GuiGes = JSON.stringify(guigeFormat)
        formData.value.GuiGeDatas = JSON.stringify(guigeDataFormat)

        // 为每个组合添加显示属性
        specFormData.value.specCombinations.forEach((combo: any) => {
          if (combo.specValues && specFormData.value.specs.length > 0) {
            combo.specValues.forEach((val: string, idx: number) => {
              (combo as any)[`spec${idx}`] = val
            })
          }
        })

// 计算总库存
        calculateTotalStock()
      }

      // 更新分享图配置
      shareImageOptions.value.initImgUrl = formData.value.SharePhoto || ''
    }
  } catch (error) {
    console.error('获取商品详情失败:', error)
    ElMessage.error('获取商品详情失败')
  }
}
const getChannelList = async () => {
  //获取渠道列表
  let res: any = null
  if (ispcl.value) {
    res = await getChannelListForPCLAPI({
      MallID: formData.value.MallID,
      ShopID: formData.value.ShopID,
      pageIndex: 1,
      pageSize: 1000,
    })
  } else {
    res = await getChannelListAPI({
      MallID: formData.value.MallID,
      ShopID: formData.value.ShopID,
      isPCL: 0,
      pageIndex: 1,
      pageSize: 1000,
    })
  }
  if (res.Code === 1 && res.Data?.ProductChannels) {
    channelList.value = res.Data.ProductChannels
  }
}
// 监听平台变化，当切换到山高权益平台时加载权益包列表
watch(
  () => formData.value.ProductPlatform,
  (newVal) => {
    if (newVal === 15 && shanGaoEquityPackages.value.length === 0) {
      loadShanGaoEquityPackages()
    }
    if (newVal !== 15) {
      shanGaoSelectedPackageId.value = ''
    }
  }
)
// 监听规格表单数据变化，同步到 formData
watch(
  () => specFormData.value,
  (newVal) => {
    // 将Vue规格数据格式转换为JS版本的数据格式
    const guigeFormat = newVal.specs.map((spec: any) => ({
      selectID: spec.id || 0,
      select: spec.name,
      option: (spec.values || []).map((v: any) => ({
        id: v.id || 0,
        name: v.name,
        img: v.image || ''
      }))
    }))

    // 将规格组合数据转换为JS版本的数据格式
    const guigeDataFormat = newVal.specCombinations.map((combo: any, index: number) => {
      const result: any = {
        option1: combo.specValues[0] || '',
        option2: combo.specValues[1] || '',
        option3: combo.specValues[2] || '',
        option1ID: combo.option1ID ?? '',
        option2ID: combo.option2ID ?? '',
        option3ID: combo.option3ID ?? '',
        marketPrice: combo.marketPrice ?? '',
        costPrice: combo.costPrice ?? '',
        sumPrice: combo.sumPrice ?? '',
        price: combo.price ?? '',
        point: combo.point ?? '',
        stock: combo.stock ?? '',
        code: combo.code || '',
        isDefault: combo.isDefault || false,
        isSale: combo.isSale !== false,
        expireAutoRefund: formData.value.isExpireAutoRefund !== false,
        anyRefund: formData.value.isAnyRefund !== false
      }

      // 为每个组合添加显示属性用于表格显示
      if (combo.specValues && newVal.specs.length > 0) {
        combo.specValues.forEach((val: string, idx: number) => {
          (combo as any)[`spec${idx}`] = val
        })
      }

      return result
    })

    formData.value.GuiGes = JSON.stringify(guigeFormat || [])
    formData.value.GuiGeDatas = JSON.stringify(guigeDataFormat || [])

    // 为每个组合添加显示属性用于表格显示
    newVal.specCombinations.forEach((combo: any) => {
      if (combo.specValues && newVal.specs.length > 0) {
        combo.specValues.forEach((val: string, idx: number) => {
          (combo as any)[`spec${idx}`] = val
        })
      }
    })

    // 自动计算总库存
    calculateTotalStock()

    // 电子卡券类型下，根据规格组合自动同步 specCoupons
    if (formData.value.ProductPrepaidType === 2 && newVal.specCombinations.length > 0) {
      const existingSpecCoupons = formData.value.specCoupons || []
      const updatedSpecCoupons = newVal.specCombinations.map((combo: any) => {
        const specValuesKey = (combo.specValues || []).join(',')
        // 尝试匹配已有的券数据（通过规格值匹配）
        const existing = existingSpecCoupons.find((sc: any) => {
          return (sc.specValues || []).join(',') === specValuesKey
        })
        if (existing) {
          return existing
        }
        // 新规格组合，初始化空券数据
        return {
          specValues: combo.specValues || [],
          coupons: [],
          isExpireAutoRefund: formData.value.isExpireAutoRefund !== false,
          isAnyRefund: formData.value.isAnyRefund !== false
        }
      })
      formData.value.specCoupons = updatedSpecCoupons
    }
  },
  { deep: true }
)

// 计算总库存
const calculateTotalStock = () => {
  if (specFormData.value.specCombinations && specFormData.value.specCombinations.length > 0) {
    // 计算所有规格组合库存的总和
    const totalStock = specFormData.value.specCombinations.reduce((sum: number, combo: any) => {
      return sum + (combo.stock || 0)
    }, 0)
    formData.value.StoreCount = totalStock
  } else {
    // 如果没有规格组合，总库存为 undefined
    formData.value.StoreCount = undefined
  }
}

// 初始化时如果有数据，解析到 specFormData
watch(
  () => [formData.value.GuiGes, formData.value.GuiGeDatas],
  ([guiGes, guiGeDatas]) => {
    if (guiGes && !specFormData.value.specs.length) {
      try {
        specFormData.value.specs = JSON.parse(guiGes)
      } catch (e) {
        console.error('解析规格数据失败:', e)
      }
    }
    if (guiGeDatas && !specFormData.value.specCombinations.length) {
      try {
        specFormData.value.specCombinations = JSON.parse(guiGeDatas)
        // 为每个组合添加显示属性
        specFormData.value.specCombinations.forEach((combo: any) => {
          if (combo.specValues && specFormData.value.specs.length > 0) {
            combo.specValues.forEach((val: string, idx: number) => {
              (combo as any)[`spec${idx}`] = val
            })
          }
        })
      } catch (e) {
        console.error('解析规格组合数据失败:', e)
      }
    }
  },
  { immediate: true }
)

// 监听分享图数据变化，同步到分享图配置（immediate 确保编辑回填后立即同步）
watch(
  () => formData.value.SharePhoto,
  (newVal) => {
    shareImageOptions.value.initImgUrl = newVal || ''
  },
  { immediate: true }
)
const handleOpenPickUpTime = () => {
  router.push({
    name: 'DeliverTemplate-Index',
    query: { mallId: formData.value.MallId, shopID: formData.value.ShopID }
  })
}

// 抖音码可核销门店选择回调
// SelBusinessShopSelect emit confirm: ShopItem[] (含 ID, Name 字段)
const handleBusinessShopSelectConfirm = (shops: any[]) => {
  if (!Array.isArray(shops)) return
  formData.value.TiktokShopIdList = shops.map((item: any) => item.ID)
  selectedShopNames.value = shops.map((item: any) => item.Name)
}

// 移除已选门店
const handleRemoveShop = (idx: number) => {
  formData.value.TiktokShopIdList?.splice(idx, 1)
  selectedShopNames.value.splice(idx, 1)
}
</script>

<style scoped lang="scss">
h3 {
  font-size: 16px;
  font-weight: 600;
}
</style>