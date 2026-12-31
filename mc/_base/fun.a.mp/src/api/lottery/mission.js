import { request } from '@/utils/request'
//IMS触发明细
export function getIMSTriggerRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Mission/GetIMSTriggerRecordPageList',
    data,
  })
}
//助力明细
export function getShareAssistRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Mission/GetShareAssistRecordPageList',
    data,
  })
}
//机会券明细
export function getMissionJoinDetailRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Mission/GetMissionJoinDetailRecordPageList',
    data,
  })
}
//任务记录
export function getJoinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Mission/GetJoinRecordPageList',
    data,
  })
}
export function exportJoinRecordList(data) {
  return request({
    url: '/Lottery/V1/Mission/ExportJoinRecordList',
    data,
  })
}
//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Mission/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Mission/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
    return request({
      url: '/Lottery/V1/Mission/GetWinRecordPageList',
      data,
    })
  }
  export function exportWinRecordList(data) {
    return request({
      url: '/Lottery/V1/Mission/ExportWinRecordList',
      data,
    })
  }

  export function getGlobalConfig(data) {
    return request({
      url: '/Lottery/V1/Mission/GetGlobalConfig',
      data,
    })
  }
  
  export function editGlobalConfig(data) {
    return request({
      url: '/Lottery/V1/Mission/EditGlobalConfig',
      data,
    })
  }

  export function getMissionList(data) {
    return request({
      url: '/Lottery/V1/Mission/GetMissionList',
      data,
    })
  }
  export function publish(data) {
    return request({
      url: '/Lottery/V1/Mission/Publish',
      data,
    })
  }

  export function closeMission(data) {
    return request({
      url: '/Lottery/V1/Mission/Close',
      data,
    })
  }

  export function deleteMission(data) {
    return request({
      url: '/Lottery/V1/Mission/Delete',
      data,
    })
  }

  export function shelfOff(data) {
    return request({
      url: '/Lottery/V1/Mission/ShelfOff',
      data,
    })
  }

  export function addMission(data) {
    return request({
      url: '/Lottery/V1/Mission/AddMission',
      data,
    })
  }

  export function copyMission(data) {
    return request({
      url: '/Lottery/V1/Mission/Copy',
      data,
    })
  }

  export function GetMissionByID(data) {
    return request({
      url: '/Lottery/V1/Mission/GetMissionByID',
      data,
    })
  }
  export function modifyBaseMission(data) {
    return request({
      url: '/Lottery/V1/Mission/ModifyBaseMission',
      data,
    })
  }
  export function editRuleConfig(data) {
    return request({
      url: '/Lottery/V1/Mission/EditRuleConfig',
      data,
    })
  }
  export function getRuleConfigByID(data) {
    return request({
      url: '/Lottery/V1/Mission/GetRuleConfigByID',
      data,
    })
  }
  //奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Mission/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Mission/GetPrizeMulti',
    data,
  })
}

export function getImsRulesList(data) {
  return request({
    url: "/Lottery/V1/Mission/GetImsRulesList",
    data
  });
}


export function getLotteryMissionList(data) {
  return request({
    url: "/Lottery/V1/Mission/GetLotteryMissionList",
    data
  });
}


export function addLotteryMission(data) {
  return request({
    url: "/Lottery/V1/Mission/AddLotteryMission",
    data
  });
}


export function shelfOnLotteryMission(data) {
  return request({
    url: "/Lottery/V1/Mission/ShelfOnLotteryMission",
    data
  });
}


export function shelfOffLotteryMission(data) {
  return request({
    url: "/Lottery/V1/Mission/ShelfOffLotteryMission",
    data
  });
}

 
export function getAllMission(data) {
  return request({
    url: "/Lottery/V1/Mission/GetAllMission",
    data
  });
}

export function getAllLotteryMission(data) {
  return request({
    url: "/Lottery/V1/Mission/GetAllLotteryMission",
    data
  });
}

export function getJoinRecordCount(data) {
  return request({
    url: "/Lottery/V1/Mission/GetJoinRecordCount",
    data
  });
}
