#!/usr/bin/env python3
"""
链路日志查询脚本（车辆绑定专用）

功能：通过 API 查询链路日志，用于追踪绑车操作的调用链路

使用场景：
- 排查绑车失败时查看调用链路
- 分析绑车操作的性能
- 追踪绑车操作的完整调用过程

API 文档：
- 方法: POST
- 核心参数: MallID、UID、Mobile、PlateNo（至少提供一个）
- 筛选参数: Url、SystemId、SearchReq
- 时间参数: StartTime、EndTime
- 鉴权方式: 支持通过 cookie 传递 mpsession
"""

import argparse
import json
import sys
import requests
import os


def load_config(config_path):
    """加载配置文件"""
    try:
        with open(config_path, 'r', encoding='utf-8') as f:
            return json.load(f)
    except FileNotFoundError:
        return None


def generate_param_from_template(template, data):
    """根据模板生成参数值"""
    if not template:
        return ""
    
    result = template
    for key, value in data.items():
        placeholder = "{" + key + "}"
        result = result.replace(placeholder, str(value) if value else "")
    return result


def get_link_log(mall_id: int = None, uid: int = None, mobile: str = None,
                 plate_no: str = None, start_time: str = None, 
                 end_time: str = None, url: str = None, system_id: str = None,
                 search_req: str = None, mpsession: str = None,
                 api_url: str = None, config_path: str = None):
    """
    获取链路日志
    
    参数:
        mall_id: 项目ID
        uid: 用户ID
        mobile: 用户手机号
        plate_no: 车牌号
        start_time: 查询开始时间（格式: YYYY-MM-DD HH:MM:SS）
        end_time: 查询结束时间（格式: YYYY-MM-DD HH:MM:SS）
        url: 接口URL（筛选特定接口）
        system_id: 系统ID（筛选特定系统）
        search_req: 搜索请求内容
        mpsession: 会话标识（可选，通过 cookie 传递）
        api_url: API 地址（必需）
        config_path: 配置文件路径（可选）
    
    返回:
        链路日志内容，包含 TraceId、RpcId 等调用链路信息
    """
    # 参数校验
    if not api_url:
        raise ValueError("必须提供 API 地址")
    
    # 建议至少提供一个核心参数
    if not any([mall_id, uid, mobile, plate_no, search_req]):
        print("警告：未提供任何核心参数（MallID、UID、Mobile、PlateNo、SearchReq），可能返回大量数据", file=sys.stderr)
    
    # 加载配置文件并根据模板生成参数（如果有车牌号输入）
    if plate_no and config_path and os.path.exists(config_path):
        config = load_config(config_path)
        if config:
            data = {"PlateNo": plate_no}
            
            # 根据模板生成 plate_no（覆盖输入值）
            if "plate_no_template" in config:
                plate_no = generate_param_from_template(config["plate_no_template"], data)
            
            # 根据模板生成 search_req（如果没有提供search_req���
            if not search_req and "search_req_template" in config:
                search_req = generate_param_from_template(config["search_req_template"], data)
    
    # 如果提供了 search_req 但没有 plate_no，则使用 search_req 作为 plate_no
    if not plate_no and search_req:
        plate_no = search_req
    
    # 构建请求体
    payload = {
        "MallID": mall_id if mall_id is not None else 0,
        "UID": uid if uid is not None else 0,
        "Mobile": mobile if mobile else "",
        "PlateNo": plate_no if plate_no else "",
        "StartTime": start_time,
        "EndTime": end_time,
        "Url": url,
        "SystemId": system_id,
        "SearchReq": search_req
    }
    
    # 构建 headers
    headers = {
        "Content-Type": "application/json"
    }
    
    # 如果提供了 mpsession，添加到 cookie
    if mpsession:
        headers["Cookie"] = f"mp_session={mpsession}"
    
    try:
        response = requests.post(api_url, json=payload, headers=headers, timeout=30)
        
        # 检查HTTP状态码
        if response.status_code >= 400:
            raise Exception(f"HTTP请求失败: 状态码 {response.status_code}, 响应内容: {response.text}")
        
        data = response.json()
        
        # 解析链路日志
        # 响应格式: {"result": "{\"TracingLogBoxList\": [...]}"}
        result_json_str = data.get("result", "")
        
        if not result_json_str:
            print(json.dumps({
                "success": True,
                "query_params": {
                    "mall_id": mall_id,
                    "uid": uid,
                    "mobile": mobile,
                    "plate_no": plate_no,
                    "url": url,
                    "system_id": system_id,
                    "search_req": search_req
                },
                "auth_used": "mpsession" if mpsession else "无",
                "message": "未找到链路日志",
                "link_logs": []
            }, ensure_ascii=False, indent=2))
            return
        
        # 解析嵌套的 JSON 字符串
        try:
            result_data = json.loads(result_json_str)
            # 检查是否为字典类型，如果不是则表示未找到日志
            if not isinstance(result_data, dict):
                print(json.dumps({
                    "success": True,
                    "query_params": {
                        "mall_id": mall_id,
                        "uid": uid,
                        "mobile": mobile,
                        "plate_no": plate_no,
                        "url": url,
                        "system_id": system_id,
                        "search_req": search_req
                    },
                    "auth_used": "mpsession" if mpsession else "无",
                    "message": "未找到链路日志",
                    "link_logs": []
                }, ensure_ascii=False, indent=2))
                return
            link_logs = result_data.get("TracingLogBoxList", [])
        except json.JSONDecodeError:
            print(json.dumps({
                "success": True,
                "query_params": {
                    "mall_id": mall_id,
                    "uid": uid,
                    "mobile": mobile,
                    "plate_no": plate_no,
                    "search_req": search_req
                },
                "auth_used": "mpsession" if mpsession else "无",
                "raw_result": result_json_str,
                "message": "无法解析链路日志 JSON"
            }, ensure_ascii=False, indent=2))
            return
        
        # 输出链路日志内容
        output = {
            "success": True,
            "query_params": {
                "mall_id": mall_id,
                "uid": uid,
                "mobile": mobile,
                "plate_no": plate_no,
                "url": url,
                "system_id": system_id,
                "search_req": search_req
            },
            "query_time_range": f"{start_time} - {end_time}" if start_time and end_time else "未指定时间范围",
            "auth_used": "mpsession" if mpsession else "无",
            "total_link_logs": len(link_logs),
            "link_logs": link_logs
        }
        
        print(json.dumps(output, ensure_ascii=False, indent=2))
        
    except requests.exceptions.RequestException as e:
        print(json.dumps({
            "success": False,
            "error": f"网络请求失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)
    except Exception as e:
        print(json.dumps({
            "success": False,
            "error": f"获取链路日志失败: {str(e)}"
        }, ensure_ascii=False, indent=2), file=sys.stderr)
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="查询链路日志（车辆绑定专用）")
    
    # 核心参数（至少提供一个）
    parser.add_argument("--mall_id", type=int, help="项目ID")
    parser.add_argument("--uid", type=int, help="用户ID")
    parser.add_argument("--mobile", type=str, help="用户手机号")
    parser.add_argument("--plate_no", type=str, help="车牌号")
    
    # 筛选参数
    parser.add_argument("--url", help="接口URL（筛选特定接口）")
    parser.add_argument("--system_id", help="系统ID（筛选特定系统）")
    parser.add_argument("--search_req", help="搜索请求内容（如车牌号）")
    
    # 时间参数
    parser.add_argument("--start_time", help="查询开始时间 (格式: YYYY-MM-DD HH:MM:SS)")
    parser.add_argument("--end_time", help="查询结束时间 (格式: YYYY-MM-DD HH:MM:SS)")
    
    # 鉴权参数
    parser.add_argument("--mpsession", help="会话标识（可选，通过 header 的 cookie 传递）")
    
    # API 地址（可选，有默认值）
    parser.add_argument("--api_url",
                        default="https://m.mallcoo.cn/api/park/UserQuery/GetTraceLogs",
                        help="链路日志查询 API 地址（默认: https://m.mallcoo.cn/api/park/UserQuery/GetTraceLogs）")
    
    # 配置文件路径（可选）
    parser.add_argument("--config_path",
                        default=None,
                        help="配置文件路径（可选，用于动态生成 plate_no 和 search_req 参数）")
    
    args = parser.parse_args()
    
    get_link_log(
        mall_id=args.mall_id,
        uid=args.uid,
        mobile=args.mobile,
        plate_no=args.plate_no,
        start_time=args.start_time,
        end_time=args.end_time,
        url=args.url,
        system_id=args.system_id,
        search_req=args.search_req,
        mpsession=args.mpsession,
        api_url=args.api_url,
        config_path=args.config_path
    )


if __name__ == "__main__":
    main()
