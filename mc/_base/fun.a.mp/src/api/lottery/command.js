import { request } from '@/utils/request'

//大转盘活动
export function addCommand(data) {
  return request({
    url: '/Lottery/V1/Command/AddCommand',
    data,
  })
}
export function copyCommand(data) {
  return request({
    url: '/Lottery/V1/Command/CopyCommand',
    data,
  })
}
export function getCommandList(data) {
  return request({
    url: '/Lottery/V1/Command/GetCommandList',
    data,
  })
}
export function modifyBaseCommand(data) {
  return request({
    url: '/Lottery/V1/Command/ModifyBaseCommand',
    data,
  })
}
export function modifyPrizeCommand(data) {
  return request({
    url: '/Lottery/V1/Command/ModifyPrizeCommand',
    data,
  })
}
export function deleteCommand(data) {
  return request({
    url: '/Lottery/V1/Command/DeleteCommand',
    data,
  })
}

export function getCommandByID(data) {
  return request({
    url: '/Lottery/V1/Command/GetCommandByID',
    data,
  })
}
export function publish(data) {
  return request({
    url: '/Lottery/V1/Command/Publish',
    data,
  })
}
export function shelfOff(data) {
  return request({
    url: '/Lottery/V1/Command/ShelfOff',
    data,
  })
}
export function closeCommand(data) {
  return request({
    url: '/Lottery/V1/Command/CloseCommand',
    data,
  })
}


//机会规则
export function editRuleConfig(data) {
  return request({
    url: '/Lottery/V1/Command/EditRuleConfig',
    data,
  })
}
export function getRuleConfigByID(data) {
  return request({
    url: '/Lottery/V1/Command/GetRuleConfigByID',
    data,
  })
}
//奖品
export function addPrizeMulti(data) {
  return request({
    url: '/Lottery/V1/Command/AddPrizeMulti',
    data,
  })
}
export function getPrizeMultiApi(data) {
  return request({
    url: '/Lottery/V1/Command/GetPrizeMulti',
    data,
  })
}
export function getPrizeApi(data) {
  return request({
    url: '/Lottery/V1/MultiPrize/GetPrize',
    data,
  })
}
export function prizeShelfOff(data) {
  return request({
    url: '/Lottery/V1/Command/PrizeShelfOff',
    data,
  })
}
export function prizeShelfOn(data) {
  return request({
    url: '/Lottery/V1/Command/PrizeShelfOn',
    data,
  })
}
export function adjustPrizeCount(data) {
  return request({
    url: '/Lottery/V1/Command/AdjustPrizeCount',
    data,
  })
}
export function existsShelfOnPrize(data) {
  return request({
    url: '/Lottery/V1/Command/ExistsShelfOnPrize',
    data,
  })
}

//界面设置
export function editUIConfig(data) {
  return request({
    url: '/Lottery/V1/Command/EditUIConfig',
    data,
  })
}
export function getUIConfigByID(data) {
  return request({
    url: '/Lottery/V1/Command/getUIConfigByID',
    data,
  })
}


//参与、中奖记录
export function getDrawRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Command/GetDrawRecordPageList',
    data,
  })
}
export function exportDrawRecordList(data) {
  return request({
    url: '/Lottery/V1/Command/ExportDrawRecordList',
    data,
  })
}

export function getWinRecordPageList(data) {
  return request({
    url: '/Lottery/V1/Command/GetWinRecordPageList',
    data,
  })
}
export function exportWinRecordList(data) {
  return request({
    url: '/Lottery/V1/Command/ExportWinRecordList',
    data,
  })
}

export function getPrizeList(data) {
  return request({
    url: '/Lottery/V1/Command/GetPrizeMulti',
    data
  })
}

export function getMallCommandList(data) {
    return request({
      url: "/Lottery/V1/Command/GetMallCommandList",
      data
    });
  }
  
  
  export function addMallCommand(data) {
    return request({
      url: "/Lottery/V1/Command/AddMallCommand",
      data
    });
  }
  
  
  export function shelfOnMallCommand(data) {
    return request({
      url: "/Lottery/V1/Command/ShelfOnMallCommand",
      data
    });
  }
  
  
  export function shelfOffMallCommand(data) {
    return request({
      url: "/Lottery/V1/Command/ShelfOffMallCommand",
      data
    });
  }

  export function deleteMallCommand(data) {
    return request({
      url: "/Lottery/V1/Command/DeleteMallCommand",
      data
    });
  }
  
   
  
  export function getAllMallCommand(data) {
    return request({
      url: "/Lottery/V1/Command/GetAllMallCommand",
      data
    });
  }
 
  export function getAllCommand(data) {
    return request({
      url: "/Lottery/V1/Command/GetAllCommand",
      data
    });
  }
  export function getWecomConfig(data) {
    return request({
      url: "/Lottery/V1/GlobalConfig/GetWecomConfig",
      data
    });
  }
  





