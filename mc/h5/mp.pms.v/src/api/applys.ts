import request from '@/utils/request'
import request_download from '@/utils/request_download'
const api = '/api/pms'

export function GetBriList(): Promise<unknown> {
  return request({
    url: api + '/pmsCompany/getBriList',
  })
}

export function GetGroupList(): Promise<unknown> {
  return request({
    url: api + "/service/getGroupBriList",
  });
}

export function GetBasicData(data: any): Promise<unknown> {
  return request({
    url: api + "/service/getBasicData",
    data,
  });
}

export function GetCategory(): Promise<unknown> {
  return request({
    url: api + "/product/category/getList",
    data: {
      type: 1
    },
  });
}

export function GetSimList(data: any): Promise<unknown> {
  return request({
    url: api + "/product/getSimList",
    data,
  });
}

export function GetMallBriList(data: any): Promise<unknown> {
  return request({
    url: api + "/service/getMallSimListV2",
    data,
  });
}

export function GetProjectBriList(): Promise<unknown> {
  return request({
    url: api + "/service/getProjectBriList",
  });
}

export function GetGroupBriList(): Promise<unknown> {
  return request({
    url: api + "/service/getGroupBriList",
  });
}

export function GetSimpleList(): Promise<unknown> {
  return request({
    url: api + "/order/getSimpleList",
  });
}

export function GetByOrderId(data: any): Promise<unknown> {
  return request({
    url: api + "/order/contract/getByOrderId",
    data,
  });
}

export function GetByOrder(data: any): Promise<unknown> {
  return request({
    url: api + "/order/item/getByOrder",
    data,
  });
}

export function addOrder(data: any): Promise<unknown> {
  return request({
    url: api + "/order/add",
    data,
  });
}

export function GetDetail(data: any): Promise<unknown> {
  return request({
    url: api + "/order/getDetail",
    data,
  });
}

export function Approve(data: any): Promise<unknown> {
  return request({
    url: api + "/order/approve",
    data,
  });
}

export function Update(data: any): Promise<unknown> {
  return request({
    url: api + "/order/update",
    data,
  });
}

export function Replenish(data: any): Promise<unknown> {
  return request({
    url: api + "/order/replenish",
    data,
  });
}

export function MaintConfirm(data: any): Promise<unknown> {
  return request({
    url: api + "/order/maintConfirm",
    data,
  });
}

export function OrderItemDetail(data: any): Promise<unknown> {
  return request({
    url: api + "/order/item/get",
    data,
  });
}

export function GetDownList(): Promise<unknown> {
  return request({
    url: api + "/order/contract/getDownList",
  });
}

export function GetContractDetail(data: any): Promise<unknown> {
  return request({
    url: api + "/order/contract/getDetail",
    data,
  });
}

export function Exportcheck(data: any): Promise<unknown> {
  return request_download({
    url: api + "/order/exportcheck",
    data,
    responseType: "blob"
  });
}

export function GetLoginStatic(data: any): Promise<unknown> {
  return request({
    url: api + "/operateInfo/getLoginStatic",
    data,
  });
}

export function GetSatisfaction(data: any): Promise<unknown> {
  return request({
    url: api + "/operateInfo/getSatisfaction",
    data,
  });
}

export function GetYearAmount(data: any): Promise<unknown> {
  return request({
    url: api + "/operateInfo/getYearAmount",
    data,
  });
}

//更新订单子订单-审核编辑
export function Apupdate(data: any): Promise<unknown> {
  return request({
    url: api + "/order/apupdate",
    data,
  });
}

//校验合同开通产品订单
export function CheckOrder(data: any): Promise<unknown> {
  return request({
    url: api + "/order/checkOrder",
    data,
  });
}