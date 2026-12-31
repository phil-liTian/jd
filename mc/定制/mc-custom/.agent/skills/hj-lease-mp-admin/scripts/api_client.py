#!/usr/bin/env python3
"""
荟聚物品租借 MP后台接口调用脚本
用于通过命令行或外部工具调用接口

使用方式:
    1. 命令行: python api_client.py -d test -c "mp_session=xxx" -a get_lease_order_list -p "{}"
    2. Python导入: 
       from api_client import HJLeaseAPIClient
       client = HJLeaseAPIClient("https://test-mp.xxx.com", "mp_session=xxx")
       result = client.get_lease_order_list(order_status=6, mall_id=1001)
    3. 环境变量: 
       export HJ_LEASE_DOMAIN="https://test-mp.xxx.com"
       export HJ_LEASE_SESSION="mp_session=xxx"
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
        "domain": os.environ.get("HJ_LEASE_DOMAIN"),
        "session": os.environ.get("HJ_LEASE_SESSION"),
    }

class HJLeaseAPIClient:
    """荟聚物品租借接口客户端"""
    
    def __init__(self, domain: str, cookie: str):
        self.base_url = domain.rstrip('/')
        self.session = requests.Session()
        self.session.headers.update({
            "Content-Type": "application/json",
            "Cookie": cookie
        })
    
    def _call(self, path: str, method: str = "POST", data: Optional[Dict] = None) -> Dict:
        """调用接口"""
        url = f"{self.base_url}/HJLease/{path}"
        
        if method == "GET":
            response = self.session.get(url, params=data)
        else:
            response = self.session.post(url, json=data)
        
        response.raise_for_status()
        return response.json()
    
    # --- 物品配置接口 ---
    
    def get_lease_item_list(self, title: str = None, status: int = None, page_index: int = 0, page_size: int = 10) -> Dict:
        """查询租借物品列表"""
        data = {"pageIndex": page_index, "pageSize": page_size}
        if title:
            data["title"] = title
        if status:
            data["status"] = status
        return self._call("GetLeaseItemList", data=data)
    
    def get_lease_item_detail(self, item_id: int, mall_id: int) -> Dict:
        """获取物品详情"""
        return self._call("GetLeaseItemDetail", data={"id": item_id, "mallID": mall_id})
    
    def change_lease_item_status(self, item_id: int, mall_id: int, status: int) -> Dict:
        """修改物品状态: 1=上架, 2=下架, -1=删除"""
        return self._call("ChangeLeaseItemStatus", data={"id": item_id, "mallID": mall_id, "status": status})
    
    def update_lease_item(self, item_data: Dict) -> Dict:
        """保存/更新物品详情"""
        return self._call("UpdateLeaseItem", data=item_data)
    
    # --- 订单管理接口 ---
    
    def get_lease_order_list(self, 
                             item_title: str = None,
                             device_type: int = None,
                             order_status: int = None,
                             device_no: str = None,
                             order_no: str = None,
                             mobile: str = None,
                             time_start: str = None,
                             time_end: str = None,
                             page_index: int = 0,
                             page_size: int = 20) -> Dict:
        """获取租借订单列表"""
        data = {"pageIndex": page_index, "pageSize": page_size}
        if item_title:
            data["itemTitle"] = item_title
        if device_type:
            data["deviceType"] = device_type
        if order_status is not None:
            data["orderStatus"] = order_status
        if device_no:
            data["deviceNo"] = device_no
        if order_no:
            data["orderNo"] = order_no
        if mobile:
            data["mobile"] = mobile
        if time_start:
            data["timeStart"] = time_start
        if time_end:
            data["timeEnd"] = time_end
        return self._call("GetLeaseOrderList", data=data)
    
    def loss_by_admin(self, order_id: int, mall_id: int) -> Dict:
        """管理员操作物品遗失"""
        return self._call("LossByAdmin", data={"id": order_id, "mallID": mall_id})
    
    def remand_by_admin(self, order_id: int, mall_id: int, end_time: str = None) -> Dict:
        """管理员操作归还结单"""
        data = {"id": order_id, "mallID": mall_id}
        if end_time:
            data["endTime"] = end_time
        return self._call("RemandByAdmin", data=data)
    
    def export_lease_order_list(self, **kwargs) -> bytes:
        """导出订单列表"""
        url = f"{self.base_url}/HJLease/ExportLeaseOrderList"
        response = self.session.get(url, params=kwargs)
        response.raise_for_status()
        return response.content
    
    def get_lease_order_logs(self, order_id: int, mall_id: int) -> Dict:
        """获取订单日志"""
        return self._call("GetLeaseOrderLogs", data={"id": order_id, "mallID": mall_id})


def main():
    parser = argparse.ArgumentParser(description="荟聚物品租借 MP后台接口调用工具")
    parser.add_argument("--domain", "-d", 
                        help="完整域名(优先)或环境简写: dev/test/prod, 也支持环境变量HJ_LEASE_DOMAIN")
    parser.add_argument("--cookie", "-c", 
                        help="鉴权Cookie: mp_session=xxx, 也支持环境变量HJ_LEASE_SESSION")
    parser.add_argument("--api", "-a", required=True,
                        help="接口名称，如: get_lease_order_list, change_lease_item_status等")
    parser.add_argument("--params", "-p", default="{}",
                        help="JSON格式的请求参数，如: '{\"order_status\": 6, \"mall_id\": 1001}'")
    parser.add_argument("--output", "-o",
                        help="导出文件保存路径 (用于ExportLeaseOrderList)")
    
    args = parser.parse_args()
    
    # 优先使用命令行参数，其次环境变量
    env_config = _get_config_from_env()
    
    # 解析域名
    domain = args.domain if args.domain else (env_config.get("domain") or DEFAULT_DOMAINS["test"])
    # 如果是短环境名，转换为完整域名
    if domain in DEFAULT_DOMAINS:
        domain = DEFAULT_DOMAINS[domain]
    
    # 解析Cookie
    cookie = args.cookie if args.cookie else (env_config.get("session") or "")
    if not cookie:
        print("警告: 未提供Cookie, 可能导致鉴权失败")
    
    client = HJLeaseAPIClient(domain, cookie)
    
    # 解析参数 (将下划线转驼峰)
    params = json.loads(args.params)
    # 自动转换 snake_case 到 camelCase
    params = _convert_params(params)
    params["mallID"] = params.get("mallID", 1)  # 默认mallID
    
    try:
        # 调用接口
        if args.api == "export_lease_order_list":
            content = client.export_lease_order_list(**params)
            output_path = args.output or "lease_orders.xlsx"
            with open(output_path, "wb") as f:
                f.write(content)
            print(f"导出成功: {output_path}")
        else:
            result = getattr(client, args.api)(**params)
            print(json.dumps(result, ensure_ascii=False, indent=2))
    except Exception as e:
        print(f"调用失败: {e}")
        exit(1)


def _convert_params(params: Dict) -> Dict:
    """将snake_case参数转换为camelCase"""
    mapping = {
        "item_id": "id",
        "item_title": "itemTitle",
        "device_type": "deviceType",
        "device_no": "deviceNo",
        "order_no": "orderNo",
        "order_status": "orderStatus",
        "page_index": "pageIndex",
        "page_size": "pageSize",
        "time_start": "timeStart",
        "time_end": "timeEnd",
        "mall_id": "mallID",
        "end_time": "endTime",
    }
    result = {}
    for k, v in params.items():
        result[mapping.get(k, k)] = v
    return result


if __name__ == "__main__":
    main()