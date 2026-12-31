#!/usr/bin/env python3
"""
荟聚绿能 MP后台接口调用脚本
用于通过命令行或外部工具调用接口

使用方式:
    1. 命令行: python api_client.py -d test -s "mp_session=xxx" -a get_task_list -p "{\"mallID\": 1001}"
    2. Python导入: 
       from api_client import HuiJuEnergyAPIClient
       client = HuiJuEnergyAPIClient("https://test-mp.xxx.com", "mp_session=xxx")
       result = client.get_task_list(mall_id=1001, page_index=0, page_size=20)
    3. 环境变量: 
       export HJ_ENERGY_DOMAIN="https://test-mp.xxx.com"
       export HJ_ENERGY_SESSION="mp_session=xxx"
"""

import argparse
import json
import os
import requests
from typing import Dict, Any, Optional

# 默认域名配置
DEFAULT_DOMAINS = {
    "dev": "https://mp-t.mallcoo.cn/api/customv3",
    "test": "https://mp-t.mallcoo.cn/api/customv3",
    "prod": "https://mp.mallcoo.cn/api/customv3"
}

# 支持环境变量配置
def _get_config_from_env() -> Dict:
    """从环境变量获取配置"""
    return {
        "domain": os.environ.get("HJ_ENERGY_DOMAIN"),
        "session": os.environ.get("HJ_ENERGY_SESSION"),
    }

class HuiJuEnergyAPIClient:
    """荟聚绿能接口客户端"""
    
    def __init__(self, domain: str, cookie: str):
        self.base_url = domain.rstrip('/')
        self.session = requests.Session()
        self.session.headers.update({
            "Content-Type": "application/json",
            "Cookie": cookie
        })
    
    def _call(self, path: str, method: str = "POST", data: Optional[Dict] = None) -> Dict:
        """调用接口"""
        url = f"{self.base_url}/HJEnergy/{path}"
        
        if method == "GET":
            response = self.session.get(url, params=data)
        else:
            response = self.session.post(url, json=data)
        
        response.raise_for_status()
        return response.json()
    
    #region 分类相关
    def get_task_classification(self, mall_id: int) -> Dict:
        """查询任务分类"""
        return self._call("GetTaskClassification", data={"mallID": mall_id})
    
    def get_task_type(self, mall_id: int) -> Dict:
        """查询任务形式"""
        return self._call("GetTaskType", data={"mallID": mall_id})
    #endregion
    
    #region 基础配置
    def get_green_energy_config(self, mall_id: int) -> Dict:
        """查询基础配置"""
        return self._call("GetGreenEnergyConfig", data={"mallID": mall_id})
    
    def update_extend_config(self, mall_id: int, extend_title: str = None, extend_desc: str = None,
                            extend_url: str = None, show_type: int = None) -> Dict:
        """更新推广配置"""
        data = {"mallID": mall_id}
        if extend_title: data["extendTitle"] = extend_title
        if extend_desc: data["extendDesc"] = extend_desc
        if extend_url: data["extendUrl"] = extend_url
        if show_type: data["showType"] = show_type
        return self._call("UpdateExtendConfig", data=data)
    
    def update_skin_config(self, mall_id: int, skin_type: int) -> Dict:
        """更新皮肤配置"""
        return self._call("UpdateSkinConfig", data={"mallID": mall_id, "skinType": skin_type})
    
    def update_share_config(self, mall_id: int, share_title: str = None, share_desc: str = None,
                           share_url: str = None, share_icon: str = None) -> Dict:
        """更新分享配置"""
        data = {"mallID": mall_id}
        if share_title: data["shareTitle"] = share_title
        if share_desc: data["shareDesc"] = share_desc
        if share_url: data["shareUrl"] = share_url
        if share_icon: data["shareIcon"] = share_icon
        return self._call("UpdateShareConfig", data=data)
    
    def update_activity_guide(self, mall_id: int, activity_guide: str) -> Dict:
        """更新活动攻略"""
        return self._call("UpdateActivityGuide", data={"mallID": mall_id, "activityGuide": activity_guide})
    
    def update_base_config(self, mall_id: int, energy_per_carbon: int = None, 
                          max_daily_energy: int = None, task_show_type: int = None) -> Dict:
        """更新基础规则"""
        data = {"mallID": mall_id}
        if energy_per_carbon: data["energyPerCarbon"] = energy_per_carbon
        if max_daily_energy: data["maxDailyEnergy"] = max_daily_energy
        if task_show_type: data["taskShowType"] = task_show_type
        return self._call("UpdateBaseConfig", data=data)
    
    def update_energy_shop(self, mall_id: int, shops: list) -> Dict:
        """更新联盟商户"""
        return self._call("UpdateEnergyShop", data={"mallID": mall_id, "shops": shops})
    
    def update_gps_config(self, mall_id: int, gps_radius: int) -> Dict:
        """更新GPS半径配置"""
        return self._call("UpdateGPSConfig", data={"mallID": mall_id, "gpsRadius": gps_radius})
    
    def update_sapling_config(self, mall_id: int, sapling_name: str = None, 
                             sapling_image: str = None, grow_energy: int = None) -> Dict:
        """更新树苗配置"""
        data = {"mallID": mall_id}
        if sapling_name: data["saplingName"] = sapling_name
        if sapling_image: data["saplingImage"] = sapling_image
        if grow_energy: data["growEnergy"] = grow_energy
        return self._call("UpdateSaplingConfig", data=data)
    #endregion
    
    #region 任务配置
    def get_task_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                     task_type: int = None, status: int = None, keyword: str = None) -> Dict:
        """查询绿能任务列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if task_type: data["taskType"] = task_type
        if status: data["status"] = status
        if keyword: data["keyword"] = keyword
        return self._call("GetTaskList", data=data)
    
    def get_task_detail(self, id: int, mall_id: int) -> Dict:
        """查询绿能任务详情"""
        return self._call("GetTaskDetail", data={"id": id, "mallID": mall_id})
    
    def update_task_detail(self, id: int = 0, mall_id: int = None, task_name: str = None,
                          task_type: int = None, energy_amount: int = None, status: int = None,
                          task_rule: str = None, task_desc: str = None) -> Dict:
        """保存/更新任务详情"""
        data = {"id": id}
        if mall_id: data["mallID"] = mall_id
        if task_name: data["taskName"] = task_name
        if task_type: data["taskType"] = task_type
        if energy_amount: data["energyAmount"] = energy_amount
        if status: data["status"] = status
        if task_rule: data["taskRule"] = task_rule
        if task_desc: data["taskDesc"] = task_desc
        return self._call("UpdateTaskDetail", data=data)
    
    def change_task_status(self, id: int, status: int) -> Dict:
        """修改任务状态"""
        return self._call("ChangeTaskStatus", data={"id": id, "status": status})
    
    def change_task_rank(self, id: int, task_rank: int) -> Dict:
        """修改任务权重"""
        return self._call("ChangeTaskRank", data={"id": id, "taskRank": task_rank})
    
    def update_task_check_in_point(self, id: int, mall_id: int) -> Dict:
        """更新扫码任务打卡点时间戳"""
        return self._call("UpdateTaskCheckInPoint", data={"id": id, "mallID": mall_id})
    #endregion
    
    #region 任务进度
    def get_task_progress_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                              user_id: int = None, task_type: int = None, status: int = None,
                              user_name: str = None, mobile: str = None,
                              time_start: str = None, time_end: str = None) -> Dict:
        """查询任务进度列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if user_id: data["userID"] = user_id
        if task_type: data["taskType"] = task_type
        if status: data["status"] = status
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        if time_start: data["timeStart"] = time_start
        if time_end: data["timeEnd"] = time_end
        return self._call("GetTaskProgressList", data=data)
    
    def get_task_audit_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                           audit_status: int = None, user_name: str = None, mobile: str = None,
                           time_start: str = None, time_end: str = None) -> Dict:
        """查询审核任务列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if audit_status is not None: data["auditStatus"] = audit_status
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        if time_start: data["timeStart"] = time_start
        if time_end: data["timeEnd"] = time_end
        return self._call("GetTaskAuditList", data=data)
    
    def export_task_audit_list(self, mall_id: int, **kwargs) -> bytes:
        """导出审核列表"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        url = f"{self.base_url}/HJEnergy/ExportTaskAuditList"
        response = self.session.get(url, params=data)
        response.raise_for_status()
        return response.content
    
    def get_task_progress_detail(self, id: int, mall_id: int) -> Dict:
        """查询任务进度明细"""
        return self._call("GetTaskProgressDetail", data={"id": id, "mallID": mall_id})
    
    def audit_task_progress(self, id: int, audit_status: int, mall_id: int = None, 
                           reject_reason: str = None) -> Dict:
        """审核任务"""
        data = {"id": id, "auditStatus": audit_status}
        if mall_id: data["mallID"] = mall_id
        if reject_reason: data["rejectReason"] = reject_reason
        return self._call("AuditTaskProgress", data=data)
    #endregion
    
    #region 兑换订单
    def get_exchange_order_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                               order_no: str = None, status: int = None,
                               user_name: str = None, mobile: str = None,
                               time_start: str = None, time_end: str = None) -> Dict:
        """兑换订单列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if order_no: data["orderNo"] = order_no
        if status: data["status"] = status
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        if time_start: data["timeStart"] = time_start
        if time_end: data["timeEnd"] = time_end
        return self._call("GetExchangeOrderList", data=data)
    
    def export_exchange_order_list(self, mall_id: int, **kwargs) -> bytes:
        """导出兑换订单列表"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        url = f"{self.base_url}/HJEnergy/ExportExchangeOrderList"
        response = self.session.get(url, params=data)
        response.raise_for_status()
        return response.content
    #endregion
    
    #region 绿能明细
    def get_energy_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                       user_id: int = None, energy_type: int = None,
                       user_name: str = None, mobile: str = None,
                       time_start: str = None, time_end: str = None) -> Dict:
        """绿能明细列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if user_id: data["userID"] = user_id
        if energy_type: data["energyType"] = energy_type
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        if time_start: data["timeStart"] = time_start
        if time_end: data["timeEnd"] = time_end
        return self._call("GetEnergyList", data=data)
    
    def export_energy_list(self, mall_id: int, **kwargs) -> bytes:
        """导出绿能明细列表"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        url = f"{self.base_url}/HJEnergy/ExportEnergyList"
        response = self.session.get(url, params=data)
        response.raise_for_status()
        return response.content
    #endregion
    
    #region 碳明细
    def get_carbon_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                       user_id: int = None, status: int = None,
                       user_name: str = None, mobile: str = None,
                       time_start: str = None, time_end: str = None) -> Dict:
        """碳明细列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if user_id: data["userID"] = user_id
        if status: data["status"] = status
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        if time_start: data["timeStart"] = time_start
        if time_end: data["timeEnd"] = time_end
        return self._call("GetCarbonList", data=data)
    
    def export_carbon_list(self, mall_id: int, **kwargs) -> bytes:
        """导出碳明细列表"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        url = f"{self.base_url}/HJEnergy/ExportCarbonList"
        response = self.session.get(url, params=data)
        response.raise_for_status()
        return response.content
    
    def carbon_retry(self, id: int, mall_id: int) -> Dict:
        """发碳重试"""
        return self._call("CarbonRetry", data={"id": id, "mallID": mall_id})
    #endregion
    
    #region 绿能账户
    def get_user_energy_list(self, mall_id: int, page_index: int = 0, page_size: int = 20,
                            user_name: str = None, mobile: str = None) -> Dict:
        """绿能账户列表"""
        data = {"mallID": mall_id, "pageIndex": page_index, "pageSize": page_size}
        if user_name: data["userName"] = user_name
        if mobile: data["mobile"] = mobile
        return self._call("GetUserEnergyList", data=data)
    
    def export_user_energy_list(self, mall_id: int, **kwargs) -> bytes:
        """导出绿能账户列表"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        url = f"{self.base_url}/HJEnergy/ExportUserEnergyList"
        response = self.session.get(url, params=data)
        response.raise_for_status()
        return response.content
    
    def export_user_energy_list_v2(self, mall_id: int, **kwargs) -> Dict:
        """导出绿能账户列表V2"""
        data = {"mallID": mall_id}
        data.update(kwargs)
        return self._call("ExportUserEnergyListV2", data=data)
    
    def modify_energy_by_id(self, id: int, mall_id: int, energy_amount: int, reason: str) -> Dict:
        """管理员手动调整绿能"""
        return self._call("ModifyEnergyByID", data={
            "id": id, 
            "mallID": mall_id, 
            "energyAmount": energy_amount, 
            "reason": reason
        })
    #endregion


def main():
    """命令行入口"""
    parser = argparse.ArgumentParser(description="荟聚绿能 MP后台接口调用工具")
    parser.add_argument("-d", "--domain", choices=["dev", "test", "prod"], 
                       help="环境: dev/test/prod")
    parser.add_argument("-s", "--session", type=str, 
                       help="Cookie session值")
    parser.add_argument("-a", "--action", type=str, required=True,
                       help="要调用的接口名称，如: get_task_list")
    parser.add_argument("-p", "--params", type=str, 
                       help="JSON格式的参数，如: '{\"mallID\": 1001}'")
    parser.add_argument("-o", "--output", type=str, 
                       help="输出文件路径(用于导出接口)")
    
    args = parser.parse_args()
    
    # 获取配置
    env_config = _get_config_from_env()
    
    # 确定域名
    if args.domain:
        domain = DEFAULT_DOMAINS.get(args.domain, "")
    elif env_config.get("domain"):
        domain = env_config["domain"]
    else:
        domain = DEFAULT_DOMAINS["test"]
    
    # 确定session
    if args.session:
        cookie = args.session
    elif env_config.get("session"):
        cookie = env_config["session"]
    else:
        print("Error: 请通过 -s 参数或 HJ_ENERGY_SESSION 环境变量提供session")
        return
    
    # 解析参数
    params = {}
    if args.params:
        try:
            params = json.loads(args.params)
        except json.JSONDecodeError:
            print("Error: 参数JSON格式错误")
            return
    
    # 创建客户端
    client = HuiJuEnergyAPIClient(domain, cookie)
    
    # 获取方法
    action = args.action
    if not hasattr(client, action):
        print(f"Error: 未知接口 '{action}'")
        return
    
    method = getattr(client, action)
    
    # 调用接口
    try:
        result = method(**params)
        
        # 判断是否是导出接口
        if args.output and isinstance(result, bytes):
            with open(args.output, "wb") as f:
                f.write(result)
            print(f"已导出到: {args.output}")
        else:
            print(json.dumps(result, ensure_ascii=False, indent=2))
            
    except Exception as e:
        print(f"Error: {e}")


if __name__ == "__main__":
    main()