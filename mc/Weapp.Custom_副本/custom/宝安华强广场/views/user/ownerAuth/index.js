import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {
  getCommunityList,
  getCommunityBuildings,
  submitOwnerVerifyInfo,
  getOwnerVerifyInfo,
  OWNER_VERIFY_STATUS
} from '../../../extra/apis/ownerAuth'
import {goBack} from '../../../extra/extraUtils/extraUtils'
 
Page(master.build({
  data: {
    formData: {
      name: '',
      idCard: '',
      communityId: '',
      communityName: '',
      buildingId: '',
      buildingName: '',
      floorId: '',
      floorName: '',
      roomId: '',
      roomName: '',
      attachments: [],
    },
    communityList: [],
    buildingList: [],
    floorList: [],
    roomList: [],
    selectedBuilding: null,
    isFormValid: false,
    // Picker 相关数据
    communityOptions: [],
    buildingOptions: [],
    floorOptions: [],
    roomOptions: [],
    communityIndex: -1,
    buildingIndex: -1,
    floorIndex: -1,
    roomIndex: -1,
    // 状态弹窗相关数据
    showStatusModal: false,
    authStatus: 'pending', // success, failed, pending
    authFailedReason: '',
  },

  onLoad () {
    // 页面加载时初始化
    this.loadCommunityList()
    // 查看申请状态
    this.checkOwnerVerifyStatus()
  },

  // 加载小区列表
  loadCommunityList () {
    getCommunityList({})
      .then(res => {
        if(res.d.bizCode !==1 ) {
          return
        }
        const data = res.d.data
        const communityList = data.map(item => ({
          id: item.communityCode,
          name: item.communityName,
          code: item.communityCode,
          sort: item.communitySort,
        }))
        
        this.setData({
          communityList,
          communityOptions: communityList.map(item => item.name),
        })
      })
      .catch(err => {
        console.error('获取小区列表失败:',err)
        // 使用模拟数据作为降级方案
        this.setData({
          communityList: [
          ],
        })
      })
  },

  // 查看业主认证申请状态
  checkOwnerVerifyStatus () {
    this.getOwnerVerifyInfoWithForm()
  },

  // 获取业主认证信息方法（不接受参数，用获取的数据设置formData）
  getOwnerVerifyInfoWithForm () {
    getOwnerVerifyInfo({})
      .then(res => {
        if (res.d && res.d.bizCode === 1 && res.d.data) {
          const verifyInfo = res.d.data
          // 用获取到的数据设置当前 formData
          this.setFormDataFromVerifyInfo(verifyInfo)
          
          // 如果有认证记录，根据状态显示相应的弹窗
          if (verifyInfo.reviewStatus !== undefined) {
            let authStatus = ''
            let failedReason = ''
            switch (verifyInfo.reviewStatus) {
            case OWNER_VERIFY_STATUS.PENDING:
              authStatus = 'pending'
              break
            case OWNER_VERIFY_STATUS.APPROVED:
              authStatus = 'success'
              break
            case OWNER_VERIFY_STATUS.REJECTED:
              authStatus = 'failed'
              failedReason = verifyInfo.reviewDesc || '审核未通过'
              break
            default:
            }

            // 显示状态弹窗
            this.showAuthStatusModal(authStatus, failedReason)
          }
        }
      })
      .catch(err => {
        console.error('查询业主认证状态失败:', err)
        // 查询失败不影响正常流程，继续允许用户填写表单
      })
  },

  // 用认证信息设置表单数据
  setFormDataFromVerifyInfo (verifyInfo) {
    if (!verifyInfo) return
    
    const updateData = {}
    
    // 设置基本信息
    if (verifyInfo.ownerName) {
      updateData['formData.name'] = verifyInfo.ownerName
    }
    if (verifyInfo.ownerIDNumber) {
      updateData['formData.idCard'] = verifyInfo.ownerIDNumber
    }
    
    // 设置小区信息
    if (verifyInfo.communityName) {
      updateData['formData.communityName'] = verifyInfo.communityName
    }
    if (verifyInfo.communityCode) {
      updateData['formData.communityId'] = verifyInfo.communityCode
      
      // 查找匹配的小区并设置索引
      const { communityList } = this.data
      const communityIndex = communityList.findIndex(item => item.code === verifyInfo.communityCode)
      if (communityIndex !== -1) {
        updateData.communityIndex = communityIndex
      }
    }
    
    // 设置楼栋信息
    if (verifyInfo.buildingName) {
      updateData['formData.buildingName'] = verifyInfo.buildingName
    }
    if (verifyInfo.buildingCode) {
      updateData['formData.buildingId'] = verifyInfo.buildingCode
    }
    
    // 设置楼层信息
    if (verifyInfo.floor) {
      updateData['formData.floorName'] = `${verifyInfo.floor}`
      updateData['formData.floorId'] = verifyInfo.floor.toString()
    }
    
    // 设置房间信息
    if (verifyInfo.roomNo) {
      updateData['formData.roomName'] = verifyInfo.roomNo
      updateData['formData.roomId'] = verifyInfo.roomNo
    }
    
    // 设置附件信息
    if (verifyInfo.affixes && Array.isArray(verifyInfo.affixes)) {
      updateData['formData.attachments'] = verifyInfo.affixes?.map(n => ({
        path: common.formatImgUrl(n),
        filePath: n,
      }))
    }
    
    
    // 批量更新数据
    this.setData(updateData)
    
    // 直接调用现有的 change 方法进行级联设置
    this.cascadeSetFormDataByChange(verifyInfo)
    
    // 重新验证表单
    this.validateForm()
  },

  // 通过调用现有 change 方法进行级联设置
  async cascadeSetFormDataByChange (verifyInfo) {
    // 1. 设置小区
    if (verifyInfo.communityCode) {
      const { communityList } = this.data
      const communityIndex = communityList.findIndex(item => item.code === verifyInfo.communityCode)
      
      if (communityIndex !== -1) {
        // 直接调用小区选择方法，传递 skipReset 参数
        await this.onCommunityChange({
          detail: { value: communityIndex.toString() },
        },true)
        
        this.setCascadeBuildingData(verifyInfo)
      }
    }
  },

  // 设置楼栋级联数据
  setCascadeBuildingData (verifyInfo) {
    if (verifyInfo.buildingCode) {
      const { buildingList } = this.data
      const buildingIndex = buildingList.findIndex(item => item.code === verifyInfo.buildingCode)
     
      if (buildingIndex !== -1) {
        // 直接调用楼栋选择方法，传递 skipReset 参数
        this.onBuildingChange({
          detail: { value: buildingIndex.toString() },
        }, true)
        
        // 等待楼栋数据加载完成后，设置楼层
        setTimeout(() => {
          this.setCascadeFloorData(verifyInfo)
        }, 100)
      }
    }
  },

  // 设置楼层级联数据
  setCascadeFloorData (verifyInfo) {
    if (verifyInfo.floor) {
      const {floorList}=this.data
      const floorIndex=floorList.findIndex(item => item.floor.toString()===verifyInfo.floor.toString())
  
      if (floorIndex !== -1) {
        // 直接调用楼层选择方法，传递 skipReset 参数
        this.onFloorChange({
          detail: { value: floorIndex.toString() },
        }, true)
        
        // 等待楼层数据加载完成后，设置房间
        setTimeout(() => {
          this.setCascadeRoomData(verifyInfo)
        }, 100)
      }
    }
  },

  // 设置房间级联数据
  setCascadeRoomData (verifyInfo) {
    if (verifyInfo.roomNo) {
      const { roomList } = this.data
      const roomIndex = roomList.findIndex(item => item.roomNo === verifyInfo.roomNo)
      
      if (roomIndex !== -1) {
        // 直接调用房间选择方法，传递 skipReset 参数
        this.onRoomChange({
          detail: { value: roomIndex.toString() },
        }, true)
      }
    }
  },

  // 刷新业主认证状态
  refreshOwnerVerifyStatus () {
    wx.showLoading({
      title: '刷新中...',
    })
    
    this.getOwnerVerifyInfoWithForm()
      .finally(() => {
        wx.hideLoading()
      })
  },

  // 用认证信息填充表单（已通过认证的情况）
  fillFormWithVerifyInfo (verifyInfo) {
    if (!verifyInfo) return
    
    this.setData({
      'formData.name': verifyInfo.ownerName || '',
      'formData.idCard': verifyInfo.ownerIDNumber || '',
      'formData.communityName': verifyInfo.communityName || '',
      'formData.buildingName': verifyInfo.buildingName || '',
      'formData.floorName': verifyInfo.floor || '',
      'formData.roomName': verifyInfo.roomNo || '',
    })
    
    // 重新验证表单
    this.validateForm()
  },

  // 输入姓名
  onNameInput (e) {
    this.setData({
      'formData.name': e.detail.value,
    })
    this.validateForm()
  },

  // 输入身份证号码
  onIdCardInput (e) {
    this.setData({
      'formData.idCard': e.detail.value,
    })
    this.validateForm()
  },

  // 小区选择事件
  async onCommunityChange (e, skipReset = false) {
    const index = parseInt(e.detail.value)
    const {communityList} = this.data
    const selected = communityList[index]
    
    if (selected) {
      const updateData = {
        communityIndex: index,
        'formData.communityId': selected.id,
        'formData.communityName': selected.name,
      }
      
      // 只有手动修改时才重置后续选择
      if (!skipReset) {
        Object.assign(updateData, {
          // 重置后续选择
          'formData.buildingId': '',
          'formData.buildingName': '',
          'formData.floorId': '',
          'formData.floorName': '',
          'formData.roomId': '',
          'formData.roomName': '',
          buildingIndex: -1,
          floorIndex: -1,
          roomIndex: -1,
          buildingOptions: [],
          floorOptions: [],
          roomOptions: [],
        })
      }
      
      this.setData(updateData)
      
      await this.loadBuildingList(selected.code)
      
      this.validateForm()
    }
  },

  // 加载楼栋列表
  loadBuildingList (communityCode, callback) {
    return getCommunityBuildings({communityCode})
      .then(res => {
        if(res.d.bizCode !==1 ) {
          return
        }
        const data = res.d.data
        const buildingList = data.map(building => ({
          id: building.buildingCode,
          name: building.buildingName,
          code: building.buildingCode,
          sort: building.buildingSort,
          floorList: building.floorList,
          roomSuffixes: building.roomSuffixes,
        }))

        this.setData({
          buildingList,
          buildingOptions: buildingList.map(item => item.name),
          floorList: [],
          roomList: [],
          floorOptions: [],
          roomOptions: [],
        })
        
        // 如果有回调函数，在数据加载完成后执行
        if (callback && typeof callback === 'function') {
          callback()
        }
      })
      .catch(err => {
        console.error('获取楼栋列表失败:',err)
        // 使用模拟数据作为降级方案
        this.setData({
          buildingList: [
       
          ],
        })
      })
  },

  // 楼栋选择事件
  onBuildingChange (e, skipReset = false) {
    const index = parseInt(e.detail.value)
    const {buildingList} = this.data
    const selected = buildingList[index]
    
    if (selected) {
      const updateData = {
        buildingIndex: index,
        'formData.buildingId': selected.id,
        'formData.buildingName': selected.name,
      }
      
      // 只有手动修改时才重置后续选择
      if (!skipReset) {
        Object.assign(updateData, {
          // 重置后续选择
          'formData.floorId': '',
          'formData.floorName': '',
          'formData.roomId': '',
          'formData.roomName': '',
          floorIndex: -1,
          roomIndex: -1,
          floorOptions: [],
          roomOptions: [],
        })
      }
      
      this.setData(updateData)
      this.loadFloorList(selected)
      this.validateForm()
    }
  },

  // 加载楼层列表
  loadFloorList (building) {
    if (!building || !building.floorList || !Array.isArray(building.floorList)) {
      console.error('楼栋数据无效:', building)
      this.setData({
        floorList: [],
        roomList: [],
        floorOptions: [],
        roomOptions: [],
        selectedBuilding: null,
      })
      return
    }

    const floorList = building.floorList.map(floor => ({
      id: floor.toString(),
      name: `${floor}`,
      floor: floor,
    }))

    this.setData({
      floorList,
      floorOptions: floorList.map(item => item.name),
      roomList: [],
      roomOptions: [],
      selectedBuilding: building, // 保存选中的楼栋信息
    })
  },

  // 楼层选择事件
  onFloorChange (e, skipReset = false) {
    const index = parseInt(e.detail.value)
    const {floorList} = this.data
    const selected = floorList[index]
    if (selected) {
      const updateData = {
        floorIndex: index,
        'formData.floorId': selected.id.toString(),
        'formData.floorName': selected.name,
      }
      
      // 只有手动修改时才重置后续选择
      if (!skipReset) {
        Object.assign(updateData, {
          // 重置房间选择
          'formData.roomId': '',
          'formData.roomName': '',
          roomIndex: -1,
          roomOptions: [],
        })
      }
      
      this.setData(updateData)
      this.loadRoomList(selected)
      this.validateForm()
    }
  },

  // 加载房间列表
  loadRoomList (floor) {
    const {selectedBuilding} = this.data
    const roomList = []

    // 根据楼层和房间号后缀生成房间列表
    if (selectedBuilding && selectedBuilding.roomSuffixes) {
      selectedBuilding.roomSuffixes.forEach(suffix => {
        const roomNo = `${floor.floor}${suffix}`
        roomList.push({
          id: roomNo,
          name: roomNo,
          roomNo: roomNo,
        })
      })
    }

    this.setData({
      roomList,
      roomOptions: roomList.map(item => item.name),
    })
  },

  // 房间选择事件
  onRoomChange (e ) {
    const index = parseInt(e.detail.value)
    const {roomList} = this.data
    const selected = roomList[index]
    if (selected) {
      this.setData({
        roomIndex: index,
        'formData.roomId': selected.id,
        'formData.roomName': selected.name,
      })
      this.validateForm()
    }
  },

  // mc-uploadImg 组件上传事件处理
  onUploadEvent (e) {
    const { pics, baseFilePaths, folderFilePaths } = e.detail
    console.log('上传事件:', { pics, baseFilePaths, folderFilePaths })
    
    // 更新 formData 中的 attachments
    this.setData({
      'formData.attachments': pics,
    })
    
    // 重新验证表单
    this.validateForm()
  },
  // 表单验证
  validateForm () {
    const {formData}=this.data
    const isValid=formData.name&&
      formData.idCard&&
      formData.communityId&&
      formData.buildingId&&
      formData.floorId&&
      formData.roomId&&
      formData.attachments.length>0

    this.setData({
      isFormValid: isValid,
    })
  },

  // 提交认证
  submitAuth () {
    if(!this.data.isFormValid) {
      wx.showToast({
        title: '请完善所有信息',
        icon: 'none',
      })
      return
    }

    const {formData}=this.data

    // 身份证号码格式验证
    const idCardReg=/(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/
    if(!idCardReg.test(formData.idCard)) {
      wx.showToast({
        title: '身份证号码格式不正确',
        icon: 'none',
      })
      return
    }

    wx.showLoading({
      title: '提交中...',
    })

    // 构建提交数据
    const submitData={
      ownerName: formData.name,
      ownerIDNumber: formData.idCard,
      communityName: formData.communityName,
      communityCode: formData.communityId,
      buildingName: formData.buildingName,
      buildingCode: formData.buildingId,
      floor: formData.floorName,
      roomNo: formData.roomName,
      affixes: formData.attachments.map(item => item.filePath || item.url || item.path),
    }

    // 调用提交API
    submitOwnerVerifyInfo(submitData)
      .then(res => {
        wx.hideLoading()
        
        // 根据返回结果判断认证状态
        if (res.d && res.d.bizCode === 1) {
          // 假设返回的数据中包含认证状态
          const authResult = res.d.data
          const status = authResult?.status || 'pending' // success, failed, pending
          
          // 显示状态弹窗
          this.showAuthStatusModal(status, authResult?.failedReason)
        } else {
          // 提交失败
          this.showAuthStatusModal('failed', res.d?.msg || '提交失败，请重试')
        }
      })
      .catch(err => {
        wx.hideLoading()
        console.error('提交业主认证失败:', err)
        this.showAuthStatusModal('failed', err.msg || '网络异常，请重试')
      })
  },

  // 显示认证状态弹窗
  showAuthStatusModal (status, failedReason = '') {
    this.setData({
      showStatusModal: true,
      authStatus: status,
      authFailedReason: failedReason,
    })
  },

  // 隐藏认证状态弹窗
  hideAuthStatusModal () {
    this.setData({
      showStatusModal: false,
    })
  },

  // 状态弹窗确认事件
  onStatusModalConfirm (e) {
    const { status } = e.detail
    this.hideAuthStatusModal()
    if(status==='success') {
  
      // 认证成功，返回上一页
      goBack()
    } else if (status === 'pending') {
      // 审核中，返回上一页
      goBack()
    }
  },

  // 状态弹窗取消事件
  onStatusModalCancel () {
    this.hideAuthStatusModal()
  },

  // 状态弹窗重试事件
  onStatusModalRetry () {
    this.hideAuthStatusModal()
    // 重新认证，可以清空表单或重新提交
    // 这里可以根据需求决定是否清空表单
  },

  // 状态弹窗关闭事件
  onStatusModalClose () {
    this.hideAuthStatusModal()
  },
}))

