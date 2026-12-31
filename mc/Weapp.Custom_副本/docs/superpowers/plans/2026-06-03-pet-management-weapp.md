# 宠物管理小程序端 实现计划

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。

**目标：** 为光环集团小程序实现宠物管理功能模块，包含宠物列表、添加宠物（含品种选择弹窗）、宠物详情、服务协议展示

**架构：** 基于微信小程序原生开发，放在 `custom/光环集团/views/user/pet/` 分包目录下。使用项目已有的 API 请求封装、路由系统和 pageBehaviors。所有尺寸基于 750rpx 设计稿（从 390px UE 按 750/390 ≈ 1.923 倍换算）。

**技术栈：** 微信小程序原生 / SCSS / pageBehaviors

**项目：** 光环集团（Weapp.Custom/custom/光环集团）

**UE 参考：** `/Users/liuyong84/Desktop/列表页增加导入V4`（PetList / PetEdit / BreedSelectModal / Agreement）

**设计稿获取：** 使用 Deco getCode 工具，设计稿基于 390px，换算公式：`750/390 * px值 = rpx值`

---

## 文件结构

| 文件 | 职责 |
|------|------|
| `custom/光环集团/views/user/pet/index/index.js` | 宠物列表页逻辑 |
| `custom/光环集团/views/user/pet/index/index.wxml` | 宠物列表页模板 |
| `custom/光环集团/views/user/pet/index/index.wxss` | 宠物列表页样式 |
| `custom/光环集团/views/user/pet/index/index.json` | 宠物列表页配置 |
| `custom/光环集团/views/user/pet/edit/edit.js` | 添加/编辑宠物页逻辑 |
| `custom/光环集团/views/user/pet/edit/edit.wxml` | 添加/编辑宠物页模板 |
| `custom/光环集团/views/user/pet/edit/edit.wxss` | 添加/编辑宠物页样式 |
| `custom/光环集团/views/user/pet/edit/edit.json` | 添加/编辑宠物页配置 |
| `custom/光环集团/views/user/pet/agreement/agreement.js` | 协议页逻辑 |
| `custom/光环集团/views/user/pet/agreement/agreement.wxml` | 协议页模板 |
| `custom/光环集团/views/user/pet/agreement/agreement.wxss` | 协议页样式 |
| `custom/光环集团/views/user/pet/agreement/agreement.json` | 协议页配置 |
| `custom/光环集团/extra/components/pet-breed-select/index.js` | 品种选择弹窗组件逻辑 |
| `custom/光环集团/extra/components/pet-breed-select/index.wxml` | 品种选择弹窗组件模板 |
| `custom/光环集团/extra/components/pet-breed-select/index.wxss` | 品种选择弹窗组件样式 |
| `custom/光环集团/extra/components/pet-breed-select/index.json` | 品种选择弹窗组件配置 |
| `custom/光环集团/extra/apis/petApi.js` | 宠物相关 API 接口 |
| `custom/光环集团/config/route.js` | 路由配置（追加宠物相关路由） |

---

## 尺寸换算参考

UE 基于 390px，小程序使用 750rpx。换算系数：`750 / 390 ≈ 1.923`

| UE (px) | rpx |
|---------|-----|
| 12 | 23rpx |
| 13 | 25rpx |
| 14 | 27rpx |
| 16 | 31rpx |
| 24 | 46rpx |
| 32 | 62rpx |
| 44 | 85rpx |
| 48 | 92rpx |
| 60 | 115rpx |
| 80 | 154rpx |
| 120 | 231rpx |

---

## 任务 1：API 接口文件

**文件：**
- 创建：`custom/光环集团/extra/apis/petApi.js`

- [ ] **步骤 1：创建宠物 API 文件**

```javascript
const instance = require('../apis/instance')

/**
 * 获取品种列表
 */
function getPetBreedList(data) {
  return instance.post('/GH/GetPetBreedList', data)
}

/**
 * 获取当前会员宠物列表
 */
function getPetList(data) {
  return instance.post('/GH/GetPetList', data)
}

/**
 * 保存宠物（新增/编辑）
 */
function savePet(data) {
  return instance.post('/GH/SavePet', data)
}

/**
 * 删除宠物
 */
function deletePet(data) {
  return instance.post('/GH/DeletePet', data)
}

/**
 * 获取服务协议
 */
function getPetAgreement(data) {
  return instance.post('/GH/GetPetAgreement', data)
}

module.exports = {
  getPetBreedList,
  getPetList,
  savePet,
  deletePet,
  getPetAgreement
}
```

- [ ] **步骤 2：Commit**

```bash
git add custom/光环集团/extra/apis/petApi.js
git commit -m "feat(光环): 添加宠物管理 API 接口"
```

---

## 任务 2：路由配置

**文件：**
- 修改：`custom/光环集团/config/route.js`

- [ ] **步骤 1：追加宠物相关路由**

在 route.js 数组中追加：

```javascript
{ rule: 'mallcoo\\.cn\\/a\\/pet\\/\\d*$', path: '/pet/index/index', subpackage: 'views/user', auth: true },
{ rule: 'mallcoo\\.cn\\/a\\/petEdit\\/\\d*$', path: '/pet/edit/edit', subpackage: 'views/user', auth: true },
{ rule: 'mallcoo\\.cn\\/a\\/petAgreement\\/\\d*$', path: '/pet/agreement/agreement', subpackage: 'views/user' },
```

- [ ] **步骤 2：Commit**

```bash
git add custom/光环集团/config/route.js
git commit -m "feat(光环): 添加宠物页面路由配置"
```

---

## 任务 3：品种选择弹窗组件

**文件：**
- 创建：`custom/光环集团/extra/components/pet-breed-select/index.js`
- 创建：`custom/光环集团/extra/components/pet-breed-select/index.wxml`
- 创建：`custom/光环集团/extra/components/pet-breed-select/index.wxss`
- 创建：`custom/光环集团/extra/components/pet-breed-select/index.json`

- [ ] **步骤 1：创建组件 JSON 配置**

```json
{
  "component": true,
  "usingComponents": {}
}
```

- [ ] **步骤 2：创建组件 JS**

```javascript
const petApi = require('../../apis/petApi')

Component({
  properties: {
    visible: {
      type: Boolean,
      value: false
    }
  },
  data: {
    activeTab: 'dog',
    breedList: [],
    allBreeds: []
  },
  observers: {
    'visible': function(val) {
      if (val && this.data.allBreeds.length === 0) {
        this.loadBreeds()
      }
    }
  },
  methods: {
    async loadBreeds() {
      try {
        const res = await petApi.getPetBreedList({})
        if (res.d && res.d.list) {
          this.setData({
            allBreeds: res.d.list,
            breedList: res.d.list.filter(b => b.type === 'dog')
          })
        }
      } catch (e) {
        console.error('[pet-breed-select] loadBreeds error:', e)
      }
    },
    onTabChange(e) {
      const tab = e.currentTarget.dataset.tab
      this.setData({
        activeTab: tab,
        breedList: this.data.allBreeds.filter(b => b.type === tab)
      })
    },
    onSelect(e) {
      const breed = e.currentTarget.dataset.breed
      this.triggerEvent('select', { id: breed.id, name: breed.name, type: breed.type })
    },
    onClose() {
      this.triggerEvent('close')
    },
    onMaskTap() {
      this.triggerEvent('close')
    }
  }
})
```

- [ ] **步骤 3：创建组件 WXML**

```xml
<view class="breed-select-mask" wx:if="{{visible}}" bindtap="onMaskTap">
  <view class="breed-select-panel" catchtap="">
    <!-- 头部 -->
    <view class="breed-header">
      <text class="breed-title">选择宠物品种</text>
      <view class="breed-close" bindtap="onClose">
        <text class="close-icon">✕</text>
      </view>
    </view>

    <!-- Tab 切换 -->
    <view class="breed-tabs">
      <view 
        class="breed-tab {{activeTab === 'dog' ? 'active' : ''}}" 
        data-tab="dog" 
        bindtap="onTabChange"
      >狗狗</view>
      <view 
        class="breed-tab {{activeTab === 'cat' ? 'active' : ''}}" 
        data-tab="cat" 
        bindtap="onTabChange"
      >猫咪</view>
      <view 
        class="breed-tab {{activeTab === 'other' ? 'active' : ''}}" 
        data-tab="other" 
        bindtap="onTabChange"
      >其他</view>
    </view>

    <!-- 品种列表 -->
    <scroll-view class="breed-list" scroll-y>
      <view 
        class="breed-item" 
        wx:for="{{breedList}}" 
        wx:key="id"
        data-breed="{{item}}"
        bindtap="onSelect"
      >
        <text class="breed-item-name">{{item.name}}</text>
      </view>
    </scroll-view>
  </view>
</view>
```

- [ ] **步骤 4：创建组件 WXSS**

```css
.breed-select-mask {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.45);
  z-index: 1000;
  display: flex;
  align-items: flex-end;
}

.breed-select-panel {
  width: 100%;
  height: 70%;
  background: #fff;
  border-radius: 31rpx 31rpx 0 0;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.breed-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 31rpx;
  border-bottom: 1rpx solid #f0f0f0;
}

.breed-title {
  font-size: 31rpx;
  font-weight: 500;
  color: #1a1a1a;
}

.breed-close {
  padding: 8rpx;
}

.close-icon {
  font-size: 35rpx;
  color: #999;
}

.breed-tabs {
  display: flex;
  padding: 15rpx 31rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}

.breed-tab {
  padding-bottom: 15rpx;
  margin-right: 46rpx;
  font-size: 27rpx;
  color: #999;
}

.breed-tab.active {
  color: #2b6eff;
  font-weight: 500;
  border-bottom: 4rpx solid #2b6eff;
}

.breed-list {
  flex: 1;
  overflow: hidden;
}

.breed-item {
  padding: 27rpx 31rpx;
  border-bottom: 1rpx solid #f5f5f5;
}

.breed-item:active {
  background: #f8f8f8;
}

.breed-item-name {
  font-size: 27rpx;
  color: #333;
}
```

- [ ] **步骤 5：Commit**

```bash
git add custom/光环集团/extra/components/pet-breed-select/
git commit -m "feat(光环): 实现品种选择弹窗组件"
```

---

## 任务 4：宠物列表页

**文件：**
- 创建：`custom/光环集团/views/user/pet/index/index.js`
- 创建：`custom/光环集团/views/user/pet/index/index.wxml`
- 创建：`custom/光环集团/views/user/pet/index/index.wxss`
- 创建：`custom/光环集团/views/user/pet/index/index.json`

- [ ] **步骤 1：创建页面 JSON**

```json
{
  "usingComponents": {},
  "navigationBarTitleText": "我的宠物"
}
```

- [ ] **步骤 2：创建页面 JS**

```javascript
const petApi = require('../../../../extra/apis/petApi')
const common = require('../../../../utils/common')

Page({
  data: {
    petList: [],
    loading: true
  },

  onLoad() {
    this.loadPets()
  },

  onShow() {
    this.loadPets()
  },

  async loadPets() {
    try {
      const res = await petApi.getPetList({})
      if (res.d && res.d.list) {
        this.setData({
          petList: res.d.list,
          loading: false
        })
      }
    } catch (e) {
      this.setData({ loading: false })
    }
  },

  onAddPet() {
    common.goRoutePage('/a/petEdit/')
  },

  onPetTap(e) {
    const pet = e.currentTarget.dataset.pet
    // 可跳转详情或展开操作
  },

  async onUnbind(e) {
    const pet = e.currentTarget.dataset.pet
    const res = await wx.showModal({
      title: '提示',
      content: `确定要解除「${pet.name}」的认证吗？`
    })
    if (res.confirm) {
      try {
        await petApi.deletePet({ petId: pet.id })
        wx.showToast({ title: '已解除认证' })
        this.loadPets()
      } catch (e) {
        wx.showToast({ title: '操作失败', icon: 'none' })
      }
    }
  }
})
```

- [ ] **步骤 3：创建页面 WXML**

```xml
<view class="pet-page">
  <!-- 有宠物 -->
  <block wx:if="{{petList.length > 0}}">
    <view class="pet-list">
      <view 
        class="pet-card" 
        wx:for="{{petList}}" 
        wx:key="id"
        data-pet="{{item}}"
        bindtap="onPetTap"
      >
        <image 
          class="pet-avatar" 
          src="{{item.avatar || '/extra/images/pet-default.png'}}" 
          mode="aspectFill"
        />
        <view class="pet-info">
          <view class="pet-name-row">
            <text class="pet-name">{{item.name}}</text>
            <text class="pet-gender {{item.gender === 'boy' ? 'gender-boy' : 'gender-girl'}}">
              {{item.gender === 'boy' ? '♂' : '♀'}}
            </text>
          </view>
          <text class="pet-breed">品种：{{item.breedName}}</text>
        </view>
        <view class="pet-actions">
          <view class="pet-status">已认证</view>
          <view class="pet-unbind" data-pet="{{item}}" catchtap="onUnbind">解除认证</view>
        </view>
      </view>
    </view>
  </block>

  <!-- 无宠物空状态 -->
  <block wx:elif="{{!loading}}">
    <view class="empty-state">
      <view class="empty-icon">
        <text class="empty-paw">🐾</text>
      </view>
      <text class="empty-text">您还没有添加宠物哦</text>
    </view>
  </block>

  <!-- 底部按钮 -->
  <view class="bottom-bar">
    <view class="add-btn" bindtap="onAddPet">
      <text class="add-icon">+</text>
      <text class="add-text">添加并认证宠物</text>
    </view>
  </view>
</view>
```

- [ ] **步骤 4：创建页面 WXSS**

```css
.pet-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 150rpx;
}

.pet-list {
  padding: 31rpx;
  display: flex;
  flex-direction: column;
  gap: 23rpx;
}

.pet-card {
  background: #fff;
  border-radius: 23rpx;
  padding: 31rpx;
  display: flex;
  align-items: center;
  position: relative;
  overflow: hidden;
}

.pet-avatar {
  width: 115rpx;
  height: 115rpx;
  border-radius: 50%;
  background: #f0f0f0;
  flex-shrink: 0;
}

.pet-info {
  flex: 1;
  margin-left: 23rpx;
}

.pet-name-row {
  display: flex;
  align-items: center;
  gap: 15rpx;
  margin-bottom: 12rpx;
}

.pet-name {
  font-size: 31rpx;
  font-weight: bold;
  color: #1a1a1a;
}

.pet-gender {
  font-size: 23rpx;
}

.gender-boy {
  color: #3b82f6;
}

.gender-girl {
  color: #ec4899;
}

.pet-breed {
  font-size: 25rpx;
  color: #999;
}

.pet-actions {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}

.pet-status {
  font-size: 23rpx;
  color: #16a34a;
  background: #f0fdf4;
  padding: 8rpx 15rpx;
  border-radius: 8rpx;
  margin-bottom: 15rpx;
}

.pet-unbind {
  font-size: 25rpx;
  color: #999;
}

/* 空状态 */
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding-top: 230rpx;
}

.empty-icon {
  width: 231rpx;
  height: 231rpx;
  background: #f5f5f5;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 31rpx;
}

.empty-paw {
  font-size: 92rpx;
}

.empty-text {
  font-size: 27rpx;
  color: #999;
}

/* 底部按钮 */
.bottom-bar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  padding: 31rpx;
  background: #fff;
  border-top: 1rpx solid #f0f0f0;
}

.add-btn {
  width: 100%;
  height: 85rpx;
  background: #2b6eff;
  border-radius: 85rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 15rpx;
}

.add-icon {
  font-size: 31rpx;
  color: #fff;
}

.add-text {
  font-size: 31rpx;
  font-weight: 500;
  color: #fff;
}
```

- [ ] **步骤 5：Commit**

```bash
git add custom/光环集团/views/user/pet/index/
git commit -m "feat(光环): 实现宠物列表页"
```

---

## 任务 5：添加宠物页

**文件：**
- 创建：`custom/光环集团/views/user/pet/edit/edit.js`
- 创建：`custom/光环集团/views/user/pet/edit/edit.wxml`
- 创建：`custom/光环集团/views/user/pet/edit/edit.wxss`
- 创建：`custom/光环集团/views/user/pet/edit/edit.json`

- [ ] **步骤 1：创建页面 JSON**

```json
{
  "usingComponents": {
    "pet-breed-select": "/extra/components/pet-breed-select/index"
  },
  "navigationBarTitleText": "添加宠物"
}
```

- [ ] **步骤 2：创建页面 JS**

```javascript
const petApi = require('../../../../extra/apis/petApi')
const common = require('../../../../utils/common')

Page({
  data: {
    form: {
      name: '',
      breedId: null,
      breedName: '',
      type: '',
      gender: 'boy',
      birthday: '',
      avatar: ''
    },
    agreed: false,
    breedModalVisible: false,
    canSubmit: false
  },

  onLoad(options) {
    // 如果有 petId 表示编辑模式（可扩展）
  },

  checkCanSubmit() {
    const { name, breedName } = this.data.form
    const canSubmit = !!name && !!breedName && this.data.agreed
    this.setData({ canSubmit })
  },

  onNameInput(e) {
    this.setData({ 'form.name': e.detail.value })
    this.checkCanSubmit()
  },

  onGenderChange(e) {
    this.setData({ 'form.gender': e.currentTarget.dataset.gender })
  },

  onBirthdayChange(e) {
    this.setData({ 'form.birthday': e.detail.value })
  },

  onBreedTap() {
    this.setData({ breedModalVisible: true })
  },

  onBreedSelect(e) {
    const { id, name, type } = e.detail
    this.setData({
      'form.breedId': id,
      'form.breedName': name,
      'form.type': type,
      breedModalVisible: false
    })
    this.checkCanSubmit()
  },

  onBreedClose() {
    this.setData({ breedModalVisible: false })
  },

  onAvatarTap() {
    wx.chooseMedia({
      count: 1,
      mediaType: ['image'],
      success: (res) => {
        const tempPath = res.tempFiles[0].tempFilePath
        // 上传图片逻辑（根据项目实际上传接口实现）
        this.setData({ 'form.avatar': tempPath })
      }
    })
  },

  onAgreeChange() {
    this.setData({ agreed: !this.data.agreed })
    this.checkCanSubmit()
  },

  onAgreementTap() {
    common.goRoutePage('/a/petAgreement/')
  },

  async onSubmit() {
    if (!this.data.canSubmit) return
    try {
      wx.showLoading({ title: '提交中...' })
      await petApi.savePet(this.data.form)
      wx.hideLoading()
      wx.showToast({ title: '认证成功' })
      setTimeout(() => {
        wx.navigateBack()
      }, 1500)
    } catch (e) {
      wx.hideLoading()
      wx.showToast({ title: '提交失败', icon: 'none' })
    }
  }
})
```

- [ ] **步骤 3：创建页面 WXML**

```xml
<view class="edit-page">
  <!-- 头像上传 -->
  <view class="avatar-section" bindtap="onAvatarTap">
    <view class="avatar-wrapper">
      <image wx:if="{{form.avatar}}" class="avatar-img" src="{{form.avatar}}" mode="aspectFill" />
      <view wx:else class="avatar-placeholder">
        <text class="camera-icon">📷</text>
      </view>
      <view class="avatar-label">上传头像</view>
    </view>
    <text class="avatar-tip">完善宠物照片更容易通过认证哦</text>
  </view>

  <!-- 表单 -->
  <view class="form-section">
    <view class="form-item">
      <text class="form-label">宠物昵称<text class="required">*</text></text>
      <input 
        class="form-input" 
        placeholder="请输入宠物昵称" 
        value="{{form.name}}" 
        bindinput="onNameInput"
      />
    </view>

    <view class="form-item" bindtap="onBreedTap">
      <text class="form-label">宠物品种<text class="required">*</text></text>
      <view class="form-value-row">
        <text class="{{form.breedName ? 'form-value' : 'form-placeholder'}}">
          {{form.breedName || '请选择宠物品种'}}
        </text>
        <text class="arrow">›</text>
      </view>
    </view>

    <view class="form-item">
      <text class="form-label">宠物性别</text>
      <view class="gender-group">
        <view class="gender-item" data-gender="boy" bindtap="onGenderChange">
          <view class="radio-circle {{form.gender === 'boy' ? 'radio-active-boy' : ''}}">
            <view wx:if="{{form.gender === 'boy'}}" class="radio-dot-boy"></view>
          </view>
          <text class="gender-text">弟弟</text>
        </view>
        <view class="gender-item" data-gender="girl" bindtap="onGenderChange">
          <view class="radio-circle {{form.gender === 'girl' ? 'radio-active-girl' : ''}}">
            <view wx:if="{{form.gender === 'girl'}}" class="radio-dot-girl"></view>
          </view>
          <text class="gender-text">妹妹</text>
        </view>
      </view>
    </view>

    <view class="form-item">
      <text class="form-label">生日</text>
      <picker mode="date" bindchange="onBirthdayChange">
        <view class="form-value-row">
          <text class="{{form.birthday ? 'form-value' : 'form-placeholder'}}">
            {{form.birthday || '请选择宠物生日'}}
          </text>
          <text class="arrow">›</text>
        </view>
      </picker>
    </view>
  </view>

  <!-- 协议勾选 -->
  <view class="agree-section">
    <view class="checkbox {{agreed ? 'checkbox-checked' : ''}}" bindtap="onAgreeChange">
      <text wx:if="{{agreed}}" class="check-icon">✓</text>
    </view>
    <view class="agree-text">
      <text>我已阅读并同意 </text>
      <text class="agree-link" catchtap="onAgreementTap">《宠物管理服务协议》</text>
      <text>，承诺遵守商场携宠规范。</text>
    </view>
  </view>

  <!-- 提交按钮 -->
  <view class="bottom-bar">
    <view class="submit-btn {{canSubmit ? '' : 'disabled'}}" bindtap="onSubmit">
      提交认证
    </view>
  </view>

  <!-- 品种选择弹窗 -->
  <pet-breed-select 
    visible="{{breedModalVisible}}" 
    bind:select="onBreedSelect" 
    bind:close="onBreedClose"
  />
</view>
```

- [ ] **步骤 4：创建页面 WXSS**

```css
.edit-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 150rpx;
}

/* 头像区域 */
.avatar-section {
  background: #fff;
  padding: 31rpx;
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-bottom: 23rpx;
}

.avatar-wrapper {
  width: 154rpx;
  height: 154rpx;
  border-radius: 50%;
  background: #f0f0f0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  position: relative;
  overflow: hidden;
  margin-bottom: 23rpx;
}

.avatar-img {
  width: 100%;
  height: 100%;
}

.avatar-placeholder {
  display: flex;
  align-items: center;
  justify-content: center;
}

.camera-icon {
  font-size: 46rpx;
}

.avatar-label {
  position: absolute;
  bottom: 0;
  width: 100%;
  background: rgba(0, 0, 0, 0.3);
  color: #fff;
  font-size: 19rpx;
  text-align: center;
  padding: 4rpx 0;
}

.avatar-tip {
  font-size: 27rpx;
  color: #999;
}

/* 表单 */
.form-section {
  background: #fff;
  padding: 0 31rpx;
}

.form-item {
  display: flex;
  align-items: center;
  padding: 31rpx 0;
  border-bottom: 1rpx solid #f5f5f5;
}

.form-item:last-child {
  border-bottom: none;
}

.form-label {
  width: 154rpx;
  font-size: 27rpx;
  color: #333;
  flex-shrink: 0;
}

.required {
  color: #f56c6c;
}

.form-input {
  flex: 1;
  font-size: 27rpx;
  color: #1a1a1a;
}

.form-value-row {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.form-value {
  font-size: 27rpx;
  color: #1a1a1a;
}

.form-placeholder {
  font-size: 27rpx;
  color: #c0c4cc;
}

.arrow {
  font-size: 27rpx;
  color: #c0c4cc;
}

/* 性别 */
.gender-group {
  flex: 1;
  display: flex;
  gap: 46rpx;
}

.gender-item {
  display: flex;
  align-items: center;
  gap: 15rpx;
}

.radio-circle {
  width: 31rpx;
  height: 31rpx;
  border-radius: 50%;
  border: 2rpx solid #dcdfe6;
  display: flex;
  align-items: center;
  justify-content: center;
}

.radio-active-boy {
  border-color: #3b82f6;
  background: #eff6ff;
}

.radio-active-girl {
  border-color: #ec4899;
  background: #fdf2f8;
}

.radio-dot-boy {
  width: 15rpx;
  height: 15rpx;
  border-radius: 50%;
  background: #3b82f6;
}

.radio-dot-girl {
  width: 15rpx;
  height: 15rpx;
  border-radius: 50%;
  background: #ec4899;
}

.gender-text {
  font-size: 27rpx;
  color: #333;
}

/* 协议 */
.agree-section {
  display: flex;
  align-items: flex-start;
  padding: 31rpx;
  gap: 15rpx;
  margin-top: 15rpx;
}

.checkbox {
  width: 31rpx;
  height: 31rpx;
  border: 2rpx solid #dcdfe6;
  border-radius: 4rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  margin-top: 4rpx;
}

.checkbox-checked {
  background: #2b6eff;
  border-color: #2b6eff;
}

.check-icon {
  font-size: 19rpx;
  color: #fff;
}

.agree-text {
  font-size: 23rpx;
  color: #999;
  line-height: 38rpx;
}

.agree-link {
  color: #2b6eff;
}

/* 底部提交 */
.bottom-bar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  padding: 31rpx;
  background: #fff;
  border-top: 1rpx solid #f0f0f0;
}

.submit-btn {
  width: 100%;
  height: 85rpx;
  background: #2b6eff;
  border-radius: 85rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 31rpx;
  font-weight: 500;
  color: #fff;
}

.submit-btn.disabled {
  background: #c0c4cc;
}
```

- [ ] **步骤 5：Commit**

```bash
git add custom/光环集团/views/user/pet/edit/
git commit -m "feat(光环): 实现添加宠物页（含品种选择、性别、协议勾选）"
```

---

## 任务 6：服务协议展示页

**文件：**
- 创建：`custom/光环集团/views/user/pet/agreement/agreement.js`
- 创建：`custom/光环集团/views/user/pet/agreement/agreement.wxml`
- 创建：`custom/光环集团/views/user/pet/agreement/agreement.wxss`
- 创建：`custom/光环集团/views/user/pet/agreement/agreement.json`

- [ ] **步骤 1：创建页面 JSON**

```json
{
  "usingComponents": {},
  "navigationBarTitleText": "宠物管理服务协议"
}
```

- [ ] **步骤 2：创建页面 JS**

```javascript
const petApi = require('../../../../extra/apis/petApi')

Page({
  data: {
    title: '',
    content: ''
  },

  onLoad() {
    this.loadAgreement()
  },

  async loadAgreement() {
    try {
      const res = await petApi.getPetAgreement({})
      if (res.d) {
        this.setData({
          title: res.d.title || '',
          content: res.d.content || ''
        })
      }
    } catch (e) {
      wx.showToast({ title: '加载失败', icon: 'none' })
    }
  }
})
```

- [ ] **步骤 3：创建页面 WXML**

```xml
<view class="agreement-page">
  <view class="agreement-title">{{title}}</view>
  <rich-text class="agreement-content" nodes="{{content}}"></rich-text>
</view>
```

- [ ] **步骤 4：创建页面 WXSS**

```css
.agreement-page {
  min-height: 100vh;
  background: #fff;
  padding: 31rpx;
}

.agreement-title {
  font-size: 31rpx;
  font-weight: bold;
  color: #1a1a1a;
  text-align: center;
  margin-bottom: 23rpx;
}

.agreement-content {
  font-size: 27rpx;
  color: #666;
  line-height: 1.8;
}
```

- [ ] **步骤 5：Commit**

```bash
git add custom/光环集团/views/user/pet/agreement/
git commit -m "feat(光环): 实现服务协议展示页"
```

---

## 任务 7：获取设计稿代码并微调

**说明：** 此任务需要使用 Deco getCode 工具获取设计稿代码，然后将生成的代码适配为微信小程序原生格式。

- [ ] **步骤 1：宠物列表设计稿**

使用 Deco getCode: `//UI2Code?generateId=2062093552057344002&inspectRatio=1&styleUnit=px&type=vue`

获取后将 Vue 模板转为 WXML，px 值按 `750/390 * px` 转为 rpx，对照已创建的 `index.wxml` 和 `index.wxss` 微调样式。

- [ ] **步骤 2：增加宠物设计稿**

使用 Deco getCode: `//UI2Code?generateId=2062093642708811778&inspectRatio=1&styleUnit=px&type=vue`

获取后对照 `edit/edit.wxml` 和 `edit/edit.wxss` 微调。

- [ ] **步骤 3：选择宠物弹窗设计稿**

使用 Deco getCode: `//UI2Code?generateId=2062093340001722369&inspectRatio=1&rect=0_0_390_884&styleUnit=px&type=vue`

获取后对照 `pet-breed-select` 组件微调。

- [ ] **步骤 4：宠物列表空状态设计稿**

使用 Deco getCode: `//UI2Code?generateId=2062093128533282817&inspectRatio=1&rect=0_0_390_884&styleUnit=px&type=vue`

获取后对照 `index.wxml` 中空状态部分微调。

- [ ] **步骤 5：宠物详情设计稿**

使用 Deco getCode: `//UI2Code?generateId=2062094037229256705&inspectRatio=1&styleUnit=px&type=vue`

获取后如需单独详情页，创建 `detail/` 目录实现；若详情集成在列表中则微调列表卡片样式。

- [ ] **步骤 6：Commit**

```bash
git add custom/光环集团/
git commit -m "feat(光环): 根据设计稿微调宠物页面样式"
```

---
