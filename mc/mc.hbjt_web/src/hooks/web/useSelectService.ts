import http from '../../api/lostProperty';
export const useRemoteMethod = async (keyword)=>{
    // 获取服务区选项
  const {data} = await http.requestPostGetAreaList({usePage:true,areaStatus:1,pageSize:50,pageIndex:1,areaId:keyword})
  const arr = Array.isArray(data)
    ? data.map(i => ({ label: i.serviceAreaName, value: i.serviceAreaCode,phone:i.contactNumber }))
    : [];
    return arr
}